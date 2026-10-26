using System;
using System.Configuration;
using System.Threading;
using License;
using Npgsql;
using log4net;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>
	/// The set of ENS-sourced values shown on the patient info panel. Every property is a non-null
	/// string; a value that could not be resolved stays empty so the panel simply renders a blank.
	/// </summary>
	public sealed class EnsExamInfo
	{
		/// <summary>门诊号 — set only for an outpatient record.</summary>
		public string OutpatientNo { get; set; } = string.Empty;

		/// <summary>住院号 — set only for an inpatient record.</summary>
		public string InpatientNo { get; set; } = string.Empty;

		/// <summary>医院名称.</summary>
		public string HospitalName { get; set; } = string.Empty;

		/// <summary>申请科室.</summary>
		public string Department { get; set; } = string.Empty;

		/// <summary>病床号 (exam_master.sickbed_no) — normally set only for an inpatient record.</summary>
		public string BedNo { get; set; } = string.Empty;
	}

	/// <summary>
	/// Reads exam information (outpatient / inpatient number, hospital name, requesting department)
	/// from the hospital ENS PostgreSQL database. The connection string is stored AES-encrypted
	/// (License.StringCipher, "printplugin") so the database password is not exposed in a decompiled
	/// assembly.
	///
	/// Invoked from TestManager.Run and TestManager.Load, where the patient id is known.
	///
	/// Unlike the Stress analyzer, where the same reader sits in DAQInterface next to the other Edan
	/// device code, here it lives in the exe. That placement dates from when this exe targeted
	/// net40: Npgsql 3.2.7 is a net451 assembly, and a net40 DAQInterface carrying it would have been
	/// unresolved wholesale by its referencing projects (MSB3275), so the dependency had to stop at
	/// the exe. Since the net48 retarget (2026-09-23) Npgsql is an ordinary reference in
	/// HyperQAnalysisRest.csproj and the placement is just history.
	/// </summary>
	public sealed class EnsDbReader
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EnsDbReader));

		private const string _connectionCipher = "leuRsZVj1GTmcagqcTQNzLNTLTz5Q53+XFzUmtCGbCEEJv/pahbJWZsTg4ijc3rgpbIKJYg9OpnW/7jYVfSTFUCjxUdsGT1y+QS6FAxfGkAILjDbJcQ1BvdKo/HHwZVfyEI5mgXyML8chJbUJUUWgSx8zX66jvVvpBzmyv91CKi01v3Cl9dvQeMz477EuV24O/xX7p3afSITF8/bhGzQkw==";

		// patient_source_dict: 1 = Inpatient (住院), 2 = Outpatient (门诊), 3 = Physical Exam.
		public const string SOURCE_INPATIENT = "1";
		public const string SOURCE_OUTPATIENT = "2";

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

		private static readonly EnsDbReader _instance = new EnsDbReader();

		private readonly string _connectionString;

		private readonly string _mockMode;

		private readonly string _configuredHospitalName;

		// The hospital name is installation-level rather than per-exam, so it is read once and reused.
		private string _cachedHospitalName;

		private bool _hospitalNameResolved;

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
		internal static string ExtractEnsPatientId(string patientId)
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
		/// Resolves everything the patient info panel shows from ENS. A record is only ever an
		/// outpatient or an inpatient one, so at most one of the two numbers comes back set; the
		/// rest stay empty when the lookup fails or the database is unreachable. Never returns null.
		/// </summary>
		public EnsExamInfo GetExamInfo(string patientId)
		{
			EnsExamInfo examInfo = new EnsExamInfo();
			if (IsMocked)
			{
				if (_mockMode == "outpatient" || _mockMode == "both")
				{
					examInfo.OutpatientNo = MOCK_OUTPATIENT_NO;
				}
				if (_mockMode == "inpatient" || _mockMode == "both")
				{
					examInfo.InpatientNo = MOCK_INPATIENT_NO;
					examInfo.BedNo = MOCK_BED_NO;
				}
				examInfo.HospitalName = MOCK_HOSPITAL_NAME;
				examInfo.Department = MOCK_DEPARTMENT;
				return examInfo;
			}
			if (TryGetExamRow(patientId, out var patientSource, out var visitId, out var department, out var bedNo))
			{
				examInfo.BedNo = bedNo;
				if (patientSource == SOURCE_OUTPATIENT)
				{
					examInfo.OutpatientNo = visitId;
				}
				else if (patientSource == SOURCE_INPATIENT)
				{
					examInfo.InpatientNo = visitId;
				}
				examInfo.Department = department;
			}
			examInfo.HospitalName = GetHospitalName();
			return examInfo;
		}

		/// <summary>
		/// Looks up the most recent exam for the given patient id and returns its patient source
		/// code (<see cref="SOURCE_INPATIENT"/> / <see cref="SOURCE_OUTPATIENT"/> / ...), visit id
		/// (the 门诊号 for an outpatient, the 住院号 for an inpatient) and requesting department
		/// (申请科室). The department is resolved through req_dept_dict exactly as the ENS
		/// view_case_information view does, falling back to the denormalized req_dept_name column.
		/// The bed number (病床号) is exam_master.sickbed_no, trimmed.
		/// Returns false when the id is unknown or the database is unreachable.
		/// </summary>
		public bool TryGetExamRow(string patientId, out string patientSource, out string visitId, out string department, out string bedNo)
		{
			patientSource = string.Empty;
			visitId = string.Empty;
			department = string.Empty;
			bedNo = string.Empty;
			if (string.IsNullOrWhiteSpace(patientId) || string.IsNullOrEmpty(_connectionString))
			{
				return false;
			}
			try
			{
				using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
				{
					connection.Open();
					string query = "SELECT em.patient_source, em.visit_id, " +
						"COALESCE(NULLIF(btrim(rd.dept_name), ''), NULLIF(btrim(em.req_dept_name), ''), '') AS department, " +
						"COALESCE(btrim(em.sickbed_no), '') AS bed_no " +
						"FROM exam_master em " +
						"LEFT JOIN req_dept_dict rd ON rd.dept_code = em.req_dept " +
						"WHERE em.patient_id = @patientId OR em.patient_id = @ensPatientId " +
						"ORDER BY em.exam_date_time DESC NULLS LAST, em.req_date_time DESC NULLS LAST " +
						"LIMIT 1;";
					using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
					{
						command.Parameters.AddWithValue("@patientId", patientId);
						command.Parameters.AddWithValue("@ensPatientId", ExtractEnsPatientId(patientId));
						using (NpgsqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								if (!reader.IsDBNull(0))
								{
									patientSource = reader.GetString(0);
								}
								if (!reader.IsDBNull(1))
								{
									visitId = reader.GetString(1);
								}
								if (!reader.IsDBNull(2))
								{
									department = reader.GetString(2);
								}
								if (!reader.IsDBNull(3))
								{
									bedNo = reader.GetString(3);
								}
								return true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error("Failed to read ENS exam info for patient id '" + patientId + "'", ex);
			}
			return false;
		}

		/// <summary>
		/// The hospital name (医院名称), taken from custom_title code "1". Falls back to the
		/// "ensHospitalName" app setting when ENS has no title configured, which is the case on
		/// every instance seen so far. Resolved once and cached, since it does not vary per exam.
		/// </summary>
		public string GetHospitalName()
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
					using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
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
