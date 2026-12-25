using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;
using log4net;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>
	/// Reads everything the hospital ENS PostgreSQL database holds about the exam a recording
	/// belongs to (<see cref="EnsExamRecord"/>): visit numbers, department, bed, hospital,
	/// doctor, Edan's diagnosis and heart rate. The connection string is the
	/// ENS_CONNECTION_STRING line of Config\bsp.properties, in plain text (see
	/// <see cref="CONNECTION_KEY"/>); without it nothing is read from ENS.
	///
	/// The same reader as the Stress analyzer's (DAQInterface.Edan there); it sits in this exe's
	/// assembly for history - when the exe targeted net40 the net451 Npgsql could not go into a
	/// net40 DAQInterface. The main window opens its connection (<see cref="OpenAsync"/>) and
	/// keeps it until the window closes (<see cref="Close"/>); TestManager looks each test up
	/// on it as soon as the test is opened (<see cref="GetExamRecordAsync"/>), and the print
	/// plugin uses that result.
	/// </summary>
	public sealed class EnsDbReader
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EnsDbReader));

		/// <summary>
		/// The bsp.properties key enabling or disabling the local ENS PostgreSQL database:
		/// "0" (default) disables all ENS database connections; "1" or "true" enables them.
		/// </summary>
		public const string ENABLED_KEY = "ENS_DB_ENABLED";

		/// <summary>
		/// The bsp.properties key holding the ENS connection string, the value running to the end
		/// of the line: "ENS_CONNECTION_STRING Host=localhost;Port=5432;Database=ENS;Username=...;Password=...".
		/// </summary>
		public const string CONNECTION_KEY = "ENS_CONNECTION_STRING";

		/// <summary>
		/// The hospital name of last resort, a line of Configsp.properties (it was the
		/// "ensHospitalName" app setting until 2026-10-31, which is still read when the line is missing).
		/// </summary>
		public const string HOSPITAL_NAME_KEY = "HOSPITAL_NAME";

		// A lookup gives up quickly on an unreachable server: the test opens without ENS values
		// rather than the print dialog waiting half a minute for them.
		private const int LOOKUP_CONNECT_TIMEOUT_SECONDS = 5;
		private const int LOOKUP_COMMAND_TIMEOUT_SECONDS = 10;
		private const int KEEP_ALIVE_SECONDS = 60;
		private const int RECONNECT_BACKOFF_SECONDS = 10;

		// How far exam_date_time may be from the recording's time and still count as the same
		// exam. ENS stores the time the recording started, to the second; the margin only
		// absorbs rounding between the two programs.
		private const int SAME_EXAM_SECONDS = 120;

		// Every column the record is filled from; the WHERE / ORDER BY of each match step follows.
		private const string EXAM_SELECT = "SELECT em.exam_id, em.patient_id, em.exam_date_time, em.patient_source, em.visit_id, em.sickbed_no, " +
			"COALESCE(NULLIF(btrim(rd.dept_name), ''), NULLIF(btrim(em.req_dept_name), ''), '') AS department, " +
			"COALESCE(NULLIF(btrim(ut.user_name), ''), NULLIF(btrim(ur.user_name), ''), '') AS doctor, " +
			"em.req_physician, em.age, em.age_unit, em.body_height, em.body_weight, em.medicine_history, em.clin_diag, em.diag_result, em.heart_rate, " +
			"em.stress_project_name, em.stress_total_time, em.stress_exercise_total_time, em.stress_resting_hr, em.stress_hr_max, " +
			"em.stress_resting_sbp, em.stress_resting_dbp, em.stress_sbp_max, em.stress_dbp_max, em.stress_rpp_max, em.stress_stop_reason, " +
			"em.stress_st_max, em.stress_st_max_time, em.stress_st_min, em.stress_st_min_time, em.stress_st_change, em.stress_st_change_time, " +
			"em.stress_mets_max, em.stress_duke " +
			"FROM exam_master em " +
			"LEFT JOIN req_dept_dict rd ON rd.dept_code = em.req_dept " +
			"LEFT JOIN users ut ON ut.user_id = em.technician " +
			"LEFT JOIN users ur ON ur.user_id = em.reporter ";

		// patient_source_dict: 1 = Inpatient (住院), 2 = Outpatient (门诊), 3 = Physical Exam.
		public const string SOURCE_INPATIENT = EnsExamRecord.SOURCE_INPATIENT;
		public const string SOURCE_OUTPATIENT = EnsExamRecord.SOURCE_OUTPATIENT;

		// custom_title holds the workstation's custom report title lines (系统设置 → 自定义1/2) keyed by
		// code; code "1" is 自定义1, the hospital name's stand-in for a recording without a site name.
		// The workstation's 医院名称 itself is not stored in ENS (checked on a live server, 2026-10-31);
		// Edan writes it into each recording instead (EnsExamKey.SiteName).
		private const string HOSPITAL_TITLE_CODE = "1";

		// Mock values, used when the "ensMockVisitInfo" app setting is not "off". They let the panel
		// be reviewed without a reachable ENS server; "both" is a layout preview only, since a real
		// record is either outpatient or inpatient, never both.
		private const string MOCK_OUTPATIENT_NO = "MZ20260903001";
		private const string MOCK_INPATIENT_NO = "ZY20260903001";
		private const string MOCK_HOSPITAL_NAME = "示范人民医院";
		private const string MOCK_DEPARTMENT = "心血管内科门诊";
		private const string MOCK_BED_NO = "12";
		private const string MOCK_DOCTOR = "王医生";
		private const string MOCK_PROTOCOL = "女(30-70)";

		private static readonly EnsDbReader _instance = new EnsDbReader();

		private readonly bool _dbEnabled;

		private readonly string _connectionString;

		// _connectionString with the short lookup timeouts.
		private readonly string _lookupConnectionString;

		private readonly string _mockMode;

		private readonly string _configuredHospitalName;

		// The hospital name is installation-level rather than per-exam, so it is read once and reused.
		private string _cachedHospitalName;

		private bool _hospitalNameResolved;

		private readonly object _hospitalNameLock = new object();

		// The connection kept open while the main window is (OpenAsync / Close), guarded by
		// _connectionLock; _keepOpen says whether it outlives a single lookup.
		private NpgsqlConnection _connection;

		private readonly object _connectionLock = new object();

		private volatile bool _keepOpen;

		// When the last connect attempt failed; guarded by _connectionLock.
		private DateTime? _lastConnectFailure;

		public static EnsDbReader Instance => _instance;

		/// <summary>True when ENS_DB_ENABLED is explicitly enabled (1 / true) in bsp.properties.</summary>
		public bool IsDbEnabled => _dbEnabled;

		/// <summary>True once a connection has succeeded at least once.</summary>
		public bool IsAvailable { get; private set; }

		/// <summary>
		/// True between <see cref="OpenAsync"/> and <see cref="Close"/>: an analyzer main window is
		/// open and wants exam info. Code that also runs elsewhere - the launcher's in-process
		/// batch analysis - looks nothing up when this is false.
		/// </summary>
		public bool IsOpenForMainWindow => _keepOpen;

		/// <summary>
		/// "off" (default) queries the real database; "outpatient", "inpatient" or "both" return
		/// canned values instead. Read from the "ensMockVisitInfo" app setting.
		/// </summary>
		public bool IsMocked => _mockMode != "off";

		private EnsDbReader()
		{
			string propertiesFile = GetPropertiesFile();
			_dbEnabled = ParseBoolProperty(ReadProperty(propertiesFile, ENABLED_KEY), defaultValue: false);
			string connectionString = ReadProperty(propertiesFile, CONNECTION_KEY) ?? string.Empty;
			if (!_dbEnabled)
			{
				_log.Info("Local ENS database connection is disabled (" + ENABLED_KEY + "=0 by default in " + propertiesFile + ")");
				connectionString = string.Empty;
			}
			else if (connectionString.Length == 0)
			{
				_log.Warn("No " + CONNECTION_KEY + " in " + propertiesFile + "; exam information is not read from ENS");
			}
			else
			{
				LogConnectionTarget(connectionString, propertiesFile);
			}
			_connectionString = connectionString;
			_lookupConnectionString = connectionString;
			if (connectionString.Length > 0)
			{
				try
				{
					// No pooling: the reader keeps its own connection open while the main window
					// is, and closing it must really close it rather than park it in a pool.
					// KeepAlive sends a probe on an idle connection, so a dead one is noticed.
					NpgsqlConnectionStringBuilder builder = new NpgsqlConnectionStringBuilder(connectionString)
					{
						Timeout = LOOKUP_CONNECT_TIMEOUT_SECONDS,
						CommandTimeout = LOOKUP_COMMAND_TIMEOUT_SECONDS,
						Pooling = false,
						KeepAlive = KEEP_ALIVE_SECONDS
					};
					_lookupConnectionString = builder.ConnectionString;
				}
				catch (Exception ex)
				{
					_log.Warn("Could not set the ENS lookup timeouts; using the connection defaults", ex);
				}
			}
			_mockMode = ReadSetting("ensMockVisitInfo", "off").ToLowerInvariant();
			_configuredHospitalName = ReadProperty(propertiesFile, HOSPITAL_NAME_KEY) ?? ReadSetting("ensHospitalName", string.Empty);
			if (_mockMode != "off")
			{
				_log.Warn("ENS visit info is MOCKED (ensMockVisitInfo=" + _mockMode + "); the database is not queried");
			}
		}

		private static bool ParseBoolProperty(string value, bool defaultValue)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return defaultValue;
			}
			string trimmed = value.Trim();
			if (trimmed == "1" || string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(trimmed, "yes", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (trimmed == "0" || string.Equals(trimmed, "false", StringComparison.OrdinalIgnoreCase) || string.Equals(trimmed, "no", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return defaultValue;
		}

		// The analyzer's Config\bsp.properties, one folder above the exe's - the file
		// BSPAppSettings.GetPropFile reads and the settings window writes.
		private static string GetPropertiesFile()
		{
			return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "config", "bsp.properties"));
		}

		// The value of key in a bsp.properties file ("KEY value" lines, the value running to the
		// end of the line); null when the key, its value or the file is missing.
		private static string ReadProperty(string propertiesFile, string key)
		{
			try
			{
				if (!File.Exists(propertiesFile))
				{
					return null;
				}
				foreach (string line in File.ReadAllLines(propertiesFile))
				{
					string trimmed = line.Trim();
					int end = trimmed.IndexOfAny(new char[] { ' ', '\t' });
					if (end > 0 && string.Equals(trimmed.Substring(0, end), key, StringComparison.OrdinalIgnoreCase))
					{
						string value = trimmed.Substring(end).Trim();
						return value.Length == 0 ? null : value;
					}
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read " + key + " from " + propertiesFile, ex);
			}
			return null;
		}

		// Which server and database the string points at - never the password.
		private static void LogConnectionTarget(string connectionString, string propertiesFile)
		{
			try
			{
				NpgsqlConnectionStringBuilder builder = new NpgsqlConnectionStringBuilder(connectionString);
				_log.Info("ENS database " + builder.Host + ":" + builder.Port + "/" + builder.Database + " as " + builder.Username + " (" + CONNECTION_KEY + " in " + propertiesFile + ")");
			}
			catch (Exception ex)
			{
				_log.Error(CONNECTION_KEY + " in " + propertiesFile + " is not a valid connection string", ex);
			}
		}

		private static string ReadSetting(string key, string defaultValue)
		{
			try
			{
				string value = ConfigurationManager.AppSettings[key];
				return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
			}
			catch (Exception ex)
			{
				_log.Warn("Failed to read the " + key + " setting", ex);
				return defaultValue;
			}
		}

		/// <summary>
		/// Opens the connection the analyzer keeps for as long as its main window is open, on a
		/// worker thread so the window never waits for DNS / TCP / authentication. Called when
		/// the main window loads; <see cref="Close"/> ends it when the window closes. Every
		/// lookup in between runs on this one connection. Failures are logged; the next lookup
		/// tries to connect again.
		/// </summary>
		public Task OpenAsync()
		{
			_keepOpen = true;
			if (!_dbEnabled || string.IsNullOrEmpty(_connectionString) || IsMocked)
			{
				return Task.FromResult(0);
			}
			return Task.Run(delegate
			{
				lock (_connectionLock)
				{
					try
					{
						EnsureOpen();
					}
					catch (Exception ex)
					{
						IsAvailable = false;
						_log.Warn("ENS database not reachable; exam info will be looked up again when a test is opened", ex);
					}
				}
			});
		}

		/// <summary>
		/// Closes the kept connection; called when the main window closes. When a lookup is
		/// still using it, that lookup closes it as soon as it has finished, so closing the
		/// window never waits for the database.
		/// </summary>
		public void Close()
		{
			_keepOpen = false;
			if (Monitor.TryEnter(_connectionLock, TimeSpan.FromSeconds(2)))
			{
				try
				{
					CloseConnection();
				}
				finally
				{
					Monitor.Exit(_connectionLock);
				}
			}
		}

		// Runs work on the kept connection, one query at a time (an NpgsqlConnection serves a
		// single command). The connection is opened when needed; one that was already open but
		// has since dropped - server restart, network - fails on use, so it is reopened and the
		// work tried once more. Without a main window keeping it (_keepOpen false: a CLI, a test)
		// the connection lives only for this one call.
		private T RunOnConnection<T>(Func<NpgsqlConnection, T> work)
		{
			lock (_connectionLock)
			{
				try
				{
					bool reused = _connection != null && _connection.State == ConnectionState.Open;
					try
					{
						return work(EnsureOpen());
					}
					catch (Exception ex) when (reused && !(ex is PostgresException))
					{
						_log.Warn("ENS database connection lost; reconnecting", ex);
						CloseConnection();
						return work(EnsureOpen());
					}
				}
				finally
				{
					if (!_keepOpen)
					{
						CloseConnection();
					}
				}
			}
		}

		// The kept connection, opened first when there is none or it is no longer open.
		// Called with _connectionLock held.
		private NpgsqlConnection EnsureOpen()
		{
			if (_connection != null && _connection.State == ConnectionState.Open)
			{
				return _connection;
			}
			CloseConnection();
			// A server that just failed to answer is not asked again at once: without this,
			// each step of one lookup (exam, hospital name) and the window's own open would
			// each wait out the connect timeout in turn.
			if (_lastConnectFailure.HasValue && DateTime.Now - _lastConnectFailure.Value < TimeSpan.FromSeconds(RECONNECT_BACKOFF_SECONDS))
			{
				throw new InvalidOperationException("The ENS database was not reachable a moment ago; not retrying yet");
			}
			NpgsqlConnection connection = new NpgsqlConnection(_lookupConnectionString);
			try
			{
				OpenWithin(connection, TimeSpan.FromSeconds(LOOKUP_CONNECT_TIMEOUT_SECONDS));
			}
			catch
			{
				connection.Dispose();
				_lastConnectFailure = DateTime.Now;
				throw;
			}
			_lastConnectFailure = null;
			_connection = connection;
			IsAvailable = true;
			if (_keepOpen)
			{
				_log.Info("ENS database connection opened; kept until the main window closes");
			}
			return connection;
		}

		// Opens the connection, giving up after timeout. Npgsql 3.2.7's Timeout bounds only the
		// TCP connect: a server - or a proxy / VPN adapter in between - that accepts the
		// connection and then never answers the startup message keeps Open() reading for a
		// minute or more. So Open runs on a worker thread, and when it is not done in time the
		// connection is disposed, which closes the socket and ends the stuck read at once.
		private static void OpenWithin(NpgsqlConnection connection, TimeSpan timeout)
		{
			Task openTask = Task.Run(delegate
			{
				connection.Open();
			});
			bool finished;
			try
			{
				finished = openTask.Wait(timeout);
			}
			catch (AggregateException ex)
			{
				ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				throw;
			}
			if (!finished)
			{
				connection.Dispose();
				// The aborted Open fails with an exception of its own; observe it.
				openTask.ContinueWith(delegate(Task t)
				{
					_ = t.Exception;
				}, TaskContinuationOptions.OnlyOnFaulted);
				throw new TimeoutException("The ENS database did not answer within " + timeout.TotalSeconds + " s");
			}
		}

		// Called with _connectionLock held.
		private void CloseConnection()
		{
			if (_connection == null)
			{
				return;
			}
			try
			{
				_connection.Dispose();
			}
			catch (Exception ex)
			{
				_log.Warn("Closing the ENS database connection failed", ex);
			}
			_connection = null;
			_log.Debug("ENS database connection closed");
		}

		/// <summary>
		/// The Edan XML identifies a patient as "1.&lt;ensPatientId&gt;.&lt;yyyyMMdd&gt;.&lt;HHmmss&gt;"
		/// (e.g. "1.202608240000.20260824.083003"), while ENS stores the bare middle segment
		/// ("202608240000"). Returns that segment; ids not in the four-part form are passed through
		/// unchanged, so a site that writes the plain id still matches.
		///
		/// Also used to shorten the id for display, so that the patient panel shows the number the
		/// hospital knows rather than the whole four-part string.
		/// </summary>
		public static string ExtractEnsPatientId(string patientId)
		{
			if (string.IsNullOrWhiteSpace(patientId))
			{
				return string.Empty;
			}
			string[] segments = patientId.Split('.');
			if (segments.Length == 4 && segments[1].Length > 0)
			{
				return segments[1];
			}
			return patientId;
		}

		/// <summary>
		/// <see cref="GetExamRecord"/> on a worker thread, so opening a test never waits for the
		/// database. The task always completes with a record (never faults, never null).
		/// </summary>
		public Task<EnsExamRecord> GetExamRecordAsync(EnsExamKey key)
		{
			return Task.Run(() => GetExamRecord(key));
		}

		/// <summary>
		/// Finds the recording's exam in ENS and reads it whole. The match is tried strongest
		/// first, and the first step that finds a row wins:
		///   1. exam_id = the recording's timepointEvent code (exact);
		///   2. same patient id and exam_date_time within <see cref="SAME_EXAM_SECONDS"/> of the
		///      recording's time (as good as exact: one patient, one recording start);
		///   3. same patient id only - the exam nearest the recording's time, else the latest.
		///      Logged as a warning, since a patient id can hold several exams.
		/// The hospital name is filled even when no exam matches. Never returns null; when the
		/// database is unreachable the record comes back with <see cref="EnsExamRecord.Found"/> false.
		/// </summary>
		public EnsExamRecord GetExamRecord(EnsExamKey key)
		{
			if (IsMocked)
			{
				return CreateMockRecord(key);
			}
			EnsExamRecord record = new EnsExamRecord();
			bool databaseReached = _dbEnabled && !string.IsNullOrEmpty(_connectionString);
			if (databaseReached && key != null && !key.IsEmpty)
			{
				try
				{
					record = RunOnConnection(delegate(NpgsqlConnection connection)
					{
						EnsExamRecord exam = new EnsExamRecord();
						FindExam(connection, exam, key);
						return exam;
					});
				}
				catch (Exception ex)
				{
					record = new EnsExamRecord();
					databaseReached = false;
					_log.Error("Failed to read the ENS exam for " + key, ex);
				}
			}
			// 医院名称: the recording's own site name first (Edan writes its 医院名称 setting there;
			// ENS does not store it), then custom_title code 1, then the setting. The database
			// that just failed is not asked for it as well.
			string siteName = key?.SiteName ?? string.Empty;
			record.HospitalName = siteName.Length > 0 ? siteName : GetHospitalName(databaseReached);
			_log.Info("ENS lookup for " + key + ": " + record);
			return record;
		}

		/// <summary>
		/// Reads patient and exam metadata directly from the Edan .dat file associated with
		/// <paramref name="testFile"/> (.dat, companion .xml, or _bsp). Returns null if there is
		/// no associated Edan .dat file.
		/// </summary>
		public EnsExamRecord ReadFromDat(string testFile, EnsExamKey key)
		{
			string datFile = DAQInterface.Edan.EdanDatFile.FindDatFileForTest(testFile);
			if (datFile == null)
			{
				return null;
			}
			try
			{
				DAQInterface.Edan.EdanDatFile.DatMetadata meta = DAQInterface.Edan.EdanDatFile.ReadMetadata(datFile, strictStressPhases: false);
				EnsExamRecord record = new EnsExamRecord
				{
					MatchedBy = EnsExamMatch.DatFile,
					ExamId = meta.ExamId,
					PatientId = meta.PatientId,
					PatientSource = meta.PatientSource,
					VisitId = meta.VisitId,
					BedNo = meta.BedNo,
					Department = meta.RequestDepartment.Length > 0 ? meta.RequestDepartment : meta.PerformedDepartment,
					DiagnosisResult = meta.DiagnosisResult,
					HeartRate = meta.HeartRate,
					StressProtocol = meta.Phases?.Protocol ?? string.Empty,
					StressExerciseTime = (meta.Phases != null && meta.Phases.ExerciseSeconds > 0) ? meta.Phases.ExerciseSeconds.ToString(CultureInfo.InvariantCulture) : string.Empty
				};
				if (meta.TryGetExamDateTime(out DateTime examTime))
				{
					record.ExamTime = examTime;
				}
				if ((meta.AgeUnit.Length == 0 || string.Equals(meta.AgeUnit, "Y", StringComparison.OrdinalIgnoreCase)) && int.TryParse(meta.Age, NumberStyles.Integer, CultureInfo.InvariantCulture, out int ageYears) && ageYears > 0)
				{
					record.AgeYears = ageYears;
				}
				if (int.TryParse(meta.Stature, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height) && height > 0)
				{
					record.Height = height;
				}
				if (int.TryParse(meta.Weight, NumberStyles.Integer, CultureInfo.InvariantCulture, out int weight) && weight > 0)
				{
					record.Weight = weight;
				}
				string siteName = meta.InstitutionName.Length > 0 ? meta.InstitutionName : (key?.SiteName ?? string.Empty);
				record.HospitalName = siteName.Length > 0 ? siteName : _configuredHospitalName;
				_log.Info("Loaded exam info directly from .dat: " + record);
				return record;
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read exam metadata from " + datFile, ex);
				return null;
			}
		}

		/// <summary>
		/// Combines .dat metadata with an ENS database record, preferring non-empty patient/exam
		/// fields from the .dat file and filling any gaps from ENS.
		/// </summary>
		public static EnsExamRecord MergeDatWithEns(EnsExamRecord datExam, EnsExamRecord ensExam)
		{
			if (datExam == null)
			{
				return ensExam;
			}
			if (ensExam == null || !ensExam.Found)
			{
				if (ensExam != null && datExam.HospitalName.Length == 0 && ensExam.HospitalName.Length > 0)
				{
					datExam.HospitalName = ensExam.HospitalName;
				}
				return datExam;
			}
			return new EnsExamRecord
			{
				MatchedBy = datExam.MatchedBy,
				CachedAt = ensExam.CachedAt,
				ExamId = FirstNonEmpty(datExam.ExamId, ensExam.ExamId),
				PatientId = FirstNonEmpty(datExam.PatientId, ensExam.PatientId),
				ExamTime = datExam.ExamTime ?? ensExam.ExamTime,
				PatientSource = FirstNonEmpty(datExam.PatientSource, ensExam.PatientSource),
				VisitId = FirstNonEmpty(datExam.VisitId, ensExam.VisitId),
				BedNo = FirstNonEmpty(datExam.BedNo, ensExam.BedNo),
				Department = FirstNonEmpty(datExam.Department, ensExam.Department),
				HospitalName = FirstNonEmpty(datExam.HospitalName, ensExam.HospitalName),
				Doctor = FirstNonEmpty(datExam.Doctor, ensExam.Doctor),
				RequestingPhysician = FirstNonEmpty(datExam.RequestingPhysician, ensExam.RequestingPhysician),
				AgeYears = datExam.AgeYears > 0 ? datExam.AgeYears : ensExam.AgeYears,
				Height = datExam.Height > 0 ? datExam.Height : ensExam.Height,
				Weight = datExam.Weight > 0 ? datExam.Weight : ensExam.Weight,
				HeartRate = datExam.HeartRate > 0 ? datExam.HeartRate : ensExam.HeartRate,
				MedicineHistory = FirstNonEmpty(datExam.MedicineHistory, ensExam.MedicineHistory),
				ClinicalDiagnosis = FirstNonEmpty(datExam.ClinicalDiagnosis, ensExam.ClinicalDiagnosis),
				DiagnosisResult = FirstNonEmpty(datExam.DiagnosisResult, ensExam.DiagnosisResult),
				StressProtocol = FirstNonEmpty(datExam.StressProtocol, ensExam.StressProtocol),
				StressTotalTime = FirstNonEmpty(datExam.StressTotalTime, ensExam.StressTotalTime),
				StressExerciseTime = FirstNonEmpty(datExam.StressExerciseTime, ensExam.StressExerciseTime),
				RestingHr = FirstNonEmpty(datExam.RestingHr, ensExam.RestingHr),
				MaxHr = FirstNonEmpty(datExam.MaxHr, ensExam.MaxHr),
				RestingSbp = FirstNonEmpty(datExam.RestingSbp, ensExam.RestingSbp),
				RestingDbp = FirstNonEmpty(datExam.RestingDbp, ensExam.RestingDbp),
				MaxSbp = FirstNonEmpty(datExam.MaxSbp, ensExam.MaxSbp),
				MaxDbp = FirstNonEmpty(datExam.MaxDbp, ensExam.MaxDbp),
				MaxRpp = FirstNonEmpty(datExam.MaxRpp, ensExam.MaxRpp),
				StopReason = FirstNonEmpty(datExam.StopReason, ensExam.StopReason),
				StMax = FirstNonEmpty(datExam.StMax, ensExam.StMax),
				StMaxTime = FirstNonEmpty(datExam.StMaxTime, ensExam.StMaxTime),
				StMin = FirstNonEmpty(datExam.StMin, ensExam.StMin),
				StMinTime = FirstNonEmpty(datExam.StMinTime, ensExam.StMinTime),
				StChange = FirstNonEmpty(datExam.StChange, ensExam.StChange),
				StChangeTime = FirstNonEmpty(datExam.StChangeTime, ensExam.StChangeTime),
				MaxMets = FirstNonEmpty(datExam.MaxMets, ensExam.MaxMets),
				DukeScore = FirstNonEmpty(datExam.DukeScore, ensExam.DukeScore)
			};
		}

		private static string FirstNonEmpty(string primary, string fallback)
		{
			return !string.IsNullOrWhiteSpace(primary) ? primary : (fallback ?? string.Empty);
		}

		// The match steps of GetExamRecord, on an open connection; fills record when one finds a row.
		private static void FindExam(NpgsqlConnection connection, EnsExamRecord record, EnsExamKey key)
		{
			bool found = key.ExamId.Length > 0
				&& TryReadExam(connection, record, EnsExamMatch.ExamId, "WHERE em.exam_id = @examId LIMIT 1;", key);
			if (found && key.PatientId.Length > 0 && record.PatientId != key.PatientId && record.PatientId != key.RawPatientId)
			{
				_log.Warn("ENS exam '" + record.ExamId + "' belongs to patient id '" + record.PatientId + "', the recording says '" + key.PatientId + "'; the exam id is trusted");
			}
			if (!found && key.PatientId.Length > 0 && key.ExamTime.HasValue)
			{
				found = TryReadExam(connection, record, EnsExamMatch.PatientAndTime,
					"WHERE em.patient_id IN (@patientId, @rawPatientId) AND em.exam_date_time BETWEEN @fromTime AND @toTime " +
					"ORDER BY abs(extract(epoch FROM (em.exam_date_time - @examTime))) LIMIT 1;", key);
			}
			if (!found && key.PatientId.Length > 0)
			{
				found = TryReadExam(connection, record, EnsExamMatch.PatientOnly,
					"WHERE em.patient_id IN (@patientId, @rawPatientId) ORDER BY " +
					(key.ExamTime.HasValue ? "abs(extract(epoch FROM (em.exam_date_time - @examTime))) NULLS LAST, " : string.Empty) +
					"em.exam_date_time DESC NULLS LAST, em.req_date_time DESC NULLS LAST LIMIT 1;", key);
				if (found)
				{
					_log.Warn("ENS exam for " + key + " matched by patient id only (no exam id, no exam at that time); it may be another exam of the same patient");
				}
			}
		}

		// Runs EXAM_SELECT + whereClause and, when a row comes back, fills record from it.
		private static bool TryReadExam(NpgsqlConnection connection, EnsExamRecord record, EnsExamMatch match, string whereClause, EnsExamKey key)
		{
			using (NpgsqlCommand command = new NpgsqlCommand(EXAM_SELECT + whereClause, connection))
			{
				command.Parameters.AddWithValue("@examId", key.ExamId);
				command.Parameters.AddWithValue("@patientId", key.PatientId);
				command.Parameters.AddWithValue("@rawPatientId", key.RawPatientId.Length > 0 ? key.RawPatientId : key.PatientId);
				DateTime examTime = key.ExamTime ?? DateTime.MinValue;
				command.Parameters.AddWithValue("@examTime", examTime);
				command.Parameters.AddWithValue("@fromTime", examTime.AddSeconds(-SAME_EXAM_SECONDS));
				command.Parameters.AddWithValue("@toTime", examTime.AddSeconds(SAME_EXAM_SECONDS));
				using (NpgsqlDataReader reader = command.ExecuteReader())
				{
					if (!reader.Read())
					{
						return false;
					}
					record.MatchedBy = match;
					record.ExamId = Text(reader, "exam_id");
					record.PatientId = Text(reader, "patient_id");
					object examTimeValue = reader["exam_date_time"];
					record.ExamTime = examTimeValue is DateTime ? (DateTime?)(DateTime)examTimeValue : null;
					record.PatientSource = Text(reader, "patient_source");
					record.VisitId = Text(reader, "visit_id");
					record.BedNo = Text(reader, "sickbed_no");
					record.Department = Text(reader, "department");
					record.Doctor = Text(reader, "doctor");
					record.RequestingPhysician = Text(reader, "req_physician");
					string ageUnit = Text(reader, "age_unit");
					if (ageUnit.Length == 0 || ageUnit.Equals("Y", StringComparison.OrdinalIgnoreCase))
					{
						record.AgeYears = Number(reader, "age");
					}
					record.Height = Number(reader, "body_height");
					record.Weight = Number(reader, "body_weight");
					record.MedicineHistory = Text(reader, "medicine_history");
					record.ClinicalDiagnosis = Text(reader, "clin_diag");
					record.DiagnosisResult = Text(reader, "diag_result");
					record.HeartRate = Number(reader, "heart_rate");
					record.StressProtocol = Text(reader, "stress_project_name");
					record.StressTotalTime = Text(reader, "stress_total_time");
					record.StressExerciseTime = Text(reader, "stress_exercise_total_time");
					record.RestingHr = Text(reader, "stress_resting_hr");
					record.MaxHr = Text(reader, "stress_hr_max");
					record.RestingSbp = Text(reader, "stress_resting_sbp");
					record.RestingDbp = Text(reader, "stress_resting_dbp");
					record.MaxSbp = Text(reader, "stress_sbp_max");
					record.MaxDbp = Text(reader, "stress_dbp_max");
					record.MaxRpp = Text(reader, "stress_rpp_max");
					record.StopReason = Text(reader, "stress_stop_reason");
					record.StMax = Text(reader, "stress_st_max");
					record.StMaxTime = Text(reader, "stress_st_max_time");
					record.StMin = Text(reader, "stress_st_min");
					record.StMinTime = Text(reader, "stress_st_min_time");
					record.StChange = Text(reader, "stress_st_change");
					record.StChangeTime = Text(reader, "stress_st_change_time");
					record.MaxMets = Text(reader, "stress_mets_max");
					record.DukeScore = Text(reader, "stress_duke");
					return true;
				}
			}
		}

		private static string Text(NpgsqlDataReader reader, string column)
		{
			object value = reader[column];
			return value == null || value is DBNull ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
		}

		private static int Number(NpgsqlDataReader reader, string column)
		{
			int.TryParse(Text(reader, column), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number);
			return number;
		}

		// The "ensMockVisitInfo" preview: canned values, the database is not queried.
		private EnsExamRecord CreateMockRecord(EnsExamKey key)
		{
			EnsExamRecord record = new EnsExamRecord
			{
				MatchedBy = EnsExamMatch.Mock,
				ExamId = key?.ExamId ?? string.Empty,
				PatientId = key?.PatientId ?? string.Empty,
				ExamTime = key?.ExamTime,
				HospitalName = MOCK_HOSPITAL_NAME,
				Department = MOCK_DEPARTMENT,
				Doctor = MOCK_DOCTOR,
				StressProtocol = MOCK_PROTOCOL
			};
			if (_mockMode == "outpatient" || _mockMode == "both")
			{
				record.PatientSource = SOURCE_OUTPATIENT;
				record.VisitId = MOCK_OUTPATIENT_NO;
			}
			if (_mockMode == "inpatient" || _mockMode == "both")
			{
				// "both" is a layout preview only; a real record is one or the other.
				record.PatientSource = SOURCE_INPATIENT;
				record.VisitId = MOCK_INPATIENT_NO;
				record.BedNo = MOCK_BED_NO;
			}
			return record;
		}

		/// <summary>
		/// The hospital name for a recording without its own site name: custom_title code "1"
		/// (the workstation's 自定义1 line; ENS does not store its 医院名称 setting), else the
		/// HOSPITAL_NAME line of bsp.properties. Resolved once and cached, since it does not vary per exam -
		/// but only once the database has actually answered: while it is unreachable (or
		/// <paramref name="askDatabase"/> is false) the setting stands in and the database is
		/// asked again next time.
		/// </summary>
		public string GetHospitalName(bool askDatabase = true)
		{
			// Lookups run on worker threads; one resolves the name, the others wait for it.
			lock (_hospitalNameLock)
			{
				return ResolveHospitalName(askDatabase);
			}
		}

		private string ResolveHospitalName(bool askDatabase)
		{
			if (_hospitalNameResolved)
			{
				return _cachedHospitalName;
			}
			string hospitalName = string.Empty;
			bool answered = false;
			if (askDatabase && !string.IsNullOrEmpty(_connectionString))
			{
				try
				{
					hospitalName = RunOnConnection(delegate(NpgsqlConnection connection)
					{
						string query = "SELECT custom_title_name FROM custom_title WHERE custom_title_code = @code LIMIT 1;";
						using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
						{
							command.Parameters.AddWithValue("@code", HOSPITAL_TITLE_CODE);
							object result = command.ExecuteScalar();
							return (result != null && result != DBNull.Value) ? result.ToString().Trim() : string.Empty;
						}
					});
					answered = true;
				}
				catch (Exception ex)
				{
					_log.Error("Failed to read the ENS hospital name", ex);
				}
			}
			if (string.IsNullOrEmpty(hospitalName))
			{
				hospitalName = _configuredHospitalName;
				if (answered && !string.IsNullOrEmpty(hospitalName))
				{
					_log.Info("ENS has no custom_title entry; using the configured hospital name");
				}
			}
			if (answered)
			{
				_cachedHospitalName = hospitalName;
				_hospitalNameResolved = true;
			}
			return hospitalName;
		}
	}
}
