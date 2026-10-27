using System;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using License;
using Npgsql;
using log4net;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>
	/// Reads everything the hospital ENS PostgreSQL database holds about the exam a recording
	/// belongs to (<see cref="EnsExamRecord"/>): visit numbers, department, bed, hospital,
	/// doctor, Edan's diagnosis and heart rate. The connection string is stored AES-encrypted
	/// (License.StringCipher, "printplugin") so the database password is not exposed in a
	/// decompiled assembly.
	///
	/// The same reader as the Stress analyzer's (DAQInterface.Edan there). It sits in this exe's
	/// assembly for history - when the exe targeted net40 the net451 Npgsql could not go into a
	/// net40 DAQInterface - but the analyzer itself never calls it: only the print plugin does.
	/// Its form looks the exam up when it opens (<see cref="GetExamRecordAsync"/>) and publishes
	/// the result to the analyzer (TestManager.SetExamInfo), whose patient panel and printout
	/// then show it.
	/// </summary>
	public sealed class EnsDbReader
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EnsDbReader));

		private const string _connectionCipher = "leuRsZVj1GTmcagqcTQNzLNTLTz5Q53+XFzUmtCGbCEEJv/pahbJWZsTg4ijc3rgpbIKJYg9OpnW/7jYVfSTFUCjxUdsGT1y+QS6FAxfGkAILjDbJcQ1BvdKo/HHwZVfyEI5mgXyML8chJbUJUUWgSx8zX66jvVvpBzmyv91CKi01v3Cl9dvQeMz477EuV24O/xX7p3afSITF8/bhGzQkw==";

		// A lookup gives up quickly on an unreachable server: the test opens without ENS values
		// rather than the print dialog waiting half a minute for them.
		private const int LOOKUP_CONNECT_TIMEOUT_SECONDS = 5;
		private const int LOOKUP_COMMAND_TIMEOUT_SECONDS = 10;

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

		// custom_title holds the report title lines keyed by a single character; code "1" is the
		// hospital name. The table exists in every ENS instance seen so far but is unpopulated in
		// both the shipped dump and the local server, hence the "ensHospitalName" config fallback.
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

		private readonly string _connectionString;

		// _connectionString with the short lookup timeouts.
		private readonly string _lookupConnectionString;

		private readonly string _mockMode;

		private readonly string _configuredHospitalName;

		// The hospital name is installation-level rather than per-exam, so it is read once and reused.
		private string _cachedHospitalName;

		private bool _hospitalNameResolved;

		private readonly object _hospitalNameLock = new object();

		public static EnsDbReader Instance => _instance;

		/// <summary>True once a background connection has succeeded at least once.</summary>
		public bool IsAvailable { get; private set; }

		/// <summary>
		/// "off" (default) queries the real database; "outpatient", "inpatient" or "both" return
		/// canned values instead. Read from the "ensMockVisitInfo" app setting.
		/// </summary>
		public bool IsMocked => _mockMode != "off";

		private EnsDbReader()
		{
			string connectionString;
			try
			{
				connectionString = StringCipher.Decrypt(_connectionCipher, "printplugin");
			}
			catch (Exception ex)
			{
				_log.Error("Failed to decrypt ENS connection string", ex);
				connectionString = string.Empty;
			}
			_connectionString = connectionString;
			_lookupConnectionString = connectionString;
			if (connectionString.Length > 0)
			{
				try
				{
					NpgsqlConnectionStringBuilder builder = new NpgsqlConnectionStringBuilder(connectionString)
					{
						Timeout = LOOKUP_CONNECT_TIMEOUT_SECONDS,
						CommandTimeout = LOOKUP_COMMAND_TIMEOUT_SECONDS
					};
					_lookupConnectionString = builder.ConnectionString;
				}
				catch (Exception ex)
				{
					_log.Warn("Could not set the ENS lookup timeouts; using the connection defaults", ex);
				}
			}
			_mockMode = ReadSetting("ensMockVisitInfo", "off").ToLowerInvariant();
			_configuredHospitalName = ReadSetting("ensHospitalName", string.Empty);
			if (_mockMode != "off")
			{
				_log.Warn("ENS visit info is MOCKED (ensMockVisitInfo=" + _mockMode + "); the database is not queried");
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
		/// Opens the ENS connection on a background thread so the first query is fast and the
		/// main window is never blocked by DNS / TCP / auth latency at launch. Safe to call once
		/// at startup; failures are logged and leave <see cref="IsAvailable"/> false.
		/// </summary>
		public void BeginWarmUp()
		{
			if (string.IsNullOrEmpty(_connectionString) || IsMocked)
			{
				return;
			}
			Thread warmUpThread = new Thread(WarmUp)
			{
				IsBackground = true,
				Name = "EnsDbWarmUp"
			};
			warmUpThread.Start();
		}

		private void WarmUp()
		{
			try
			{
				using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
				{
					connection.Open();
				}
				IsAvailable = true;
				_log.Info("ENS database connection warmed up successfully");
			}
			catch (Exception ex)
			{
				IsAvailable = false;
				_log.Warn("ENS database connection warm-up failed; visit info will be unavailable", ex);
			}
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
			if (key != null && !key.IsEmpty && !string.IsNullOrEmpty(_connectionString))
			{
				try
				{
					using (NpgsqlConnection connection = new NpgsqlConnection(_lookupConnectionString))
					{
						connection.Open();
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
				}
				catch (Exception ex)
				{
					record = new EnsExamRecord();
					_log.Error("Failed to read the ENS exam for " + key, ex);
				}
			}
			string hospitalName = GetHospitalName();
			if (hospitalName.Length == 0 && key != null && key.SiteName.Length > 0)
			{
				hospitalName = key.SiteName;
				_log.Info("No hospital name in ENS or the settings; using the recording's site name");
			}
			record.HospitalName = hospitalName;
			_log.Info("ENS lookup for " + key + ": " + record);
			return record;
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
		/// The hospital name (医院名称), taken from custom_title code "1". Falls back to the
		/// "ensHospitalName" app setting when ENS has no title configured, which is the case on
		/// every instance seen so far. Resolved once and cached, since it does not vary per exam.
		/// </summary>
		public string GetHospitalName()
		{
			// Lookups run on worker threads; one resolves the name, the others wait for it.
			lock (_hospitalNameLock)
			{
				return ResolveHospitalName();
			}
		}

		private string ResolveHospitalName()
		{
			if (_hospitalNameResolved)
			{
				return _cachedHospitalName;
			}
			string hospitalName = string.Empty;
			if (!string.IsNullOrEmpty(_connectionString))
			{
				try
				{
					using (NpgsqlConnection connection = new NpgsqlConnection(_lookupConnectionString))
					{
						connection.Open();
						string query = "SELECT custom_title_name FROM custom_title WHERE custom_title_code = @code LIMIT 1;";
						using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
						{
							command.Parameters.AddWithValue("@code", HOSPITAL_TITLE_CODE);
							object result = command.ExecuteScalar();
							if (result != null && result != DBNull.Value)
							{
								hospitalName = result.ToString().Trim();
							}
						}
					}
				}
				catch (Exception ex)
				{
					_log.Error("Failed to read the ENS hospital name", ex);
				}
			}
			if (string.IsNullOrEmpty(hospitalName))
			{
				hospitalName = _configuredHospitalName;
				if (!string.IsNullOrEmpty(hospitalName))
				{
					_log.Info("ENS has no custom_title entry; using the configured hospital name");
				}
			}
			_cachedHospitalName = hospitalName;
			_hospitalNameResolved = true;
			return hospitalName;
		}
	}
}
