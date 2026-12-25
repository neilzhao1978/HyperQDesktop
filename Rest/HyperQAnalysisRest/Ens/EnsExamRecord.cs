using System;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>How an ENS exam row was tied to the recording; see <see cref="EnsExamKey"/>.</summary>
	public enum EnsExamMatch
	{
		/// <summary>No row found, or the database was not reachable.</summary>
		None,
		/// <summary>exam_master.exam_id equals the recording's timepointEvent code. Exact.</summary>
		ExamId,
		/// <summary>Same patient id and an exam time within a couple of minutes. Reliable.</summary>
		PatientAndTime,
		/// <summary>Same patient id only; the nearest (or latest) of that patient's exams. A guess.</summary>
		PatientOnly,
		/// <summary>Canned values from the "ensMockVisitInfo" setting; the database is not queried.</summary>
		Mock,
		/// <summary>Patient and exam metadata read directly from the Edan .dat recording file.</summary>
		DatFile
	}

	/// <summary>
	/// Everything ENS holds about one exam that the analyzer or its report can use. Every
	/// string is non-null and trimmed; a value the database does not have stays empty, so a
	/// caller can show it as a blank. Numbers ENS keeps as text (the stress block) are kept as
	/// the text, unparsed.
	/// </summary>
	public sealed class EnsExamRecord
	{
		// patient_source_dict: 1 = Inpatient (住院), 2 = Outpatient (门诊), 3 = Physical Exam.
		public const string SOURCE_INPATIENT = "1";
		public const string SOURCE_OUTPATIENT = "2";

		public EnsExamMatch MatchedBy { get; set; } = EnsExamMatch.None;

		public bool Found => MatchedBy != EnsExamMatch.None;

		/// <summary>
		/// When the record was saved in the test's _bsp file, for a record read back from there
		/// (<see cref="EnsExamCache"/>); null for one that came straight from the database.
		/// </summary>
		public DateTime? CachedAt { get; set; }

		// --- identification -------------------------------------------------------------
		public string ExamId { get; set; } = string.Empty;

		public string PatientId { get; set; } = string.Empty;

		/// <summary>exam_master.exam_date_time (检查时间).</summary>
		public DateTime? ExamTime { get; set; }

		// --- visit ---------------------------------------------------------------------
		/// <summary>patient_source: <see cref="SOURCE_INPATIENT"/>, <see cref="SOURCE_OUTPATIENT"/>, ...</summary>
		public string PatientSource { get; set; } = string.Empty;

		/// <summary>visit_id: the 门诊号 of an outpatient, the 住院号 of an inpatient.</summary>
		public string VisitId { get; set; } = string.Empty;

		/// <summary>门诊号 - set only for an outpatient record.</summary>
		public string OutpatientNo => PatientSource == SOURCE_OUTPATIENT ? VisitId : string.Empty;

		/// <summary>住院号 - set only for an inpatient record.</summary>
		public string InpatientNo => PatientSource == SOURCE_INPATIENT ? VisitId : string.Empty;

		/// <summary>病床号 (sickbed_no).</summary>
		public string BedNo { get; set; } = string.Empty;

		/// <summary>申请科室: req_dept_dict.dept_name, else req_dept_name.</summary>
		public string Department { get; set; } = string.Empty;

		/// <summary>医院名称: the recording's site name, else custom_title code 1, else HOSPITAL_NAME in bsp.properties.</summary>
		public string HospitalName { get; set; } = string.Empty;

		/// <summary>检查医生: the name (users.user_name) of the technician, else of the reporter.</summary>
		public string Doctor { get; set; } = string.Empty;

		/// <summary>申请医生 (req_physician).</summary>
		public string RequestingPhysician { get; set; } = string.Empty;

		// --- patient (fallbacks for what the recording lacks) ----------------------------
		/// <summary>Age in years, 0 when unknown or recorded in another unit.</summary>
		public int AgeYears { get; set; }

		/// <summary>body_height in cm, 0 when unknown.</summary>
		public int Height { get; set; }

		/// <summary>body_weight in kg, 0 when unknown.</summary>
		public int Weight { get; set; }

		/// <summary>medicine_history (用药史).</summary>
		public string MedicineHistory { get; set; } = string.Empty;

		/// <summary>clin_diag (临床诊断).</summary>
		public string ClinicalDiagnosis { get; set; } = string.Empty;

		/// <summary>diag_result (诊断结果) of the Edan report - the 常规心电图报告 of a rest ECG.</summary>
		public string DiagnosisResult { get; set; } = string.Empty;

		/// <summary>heart_rate measured by Edan, beats per minute; 0 when unknown.</summary>
		public int HeartRate { get; set; }

		// --- the Edan stress test (exam_master.stress_*) ---------------------------------
		/// <summary>stress_project_name (运动方案), e.g. "女(30-70)".</summary>
		public string StressProtocol { get; set; } = string.Empty;

		/// <summary>stress_total_time, seconds.</summary>
		public string StressTotalTime { get; set; } = string.Empty;

		/// <summary>stress_exercise_total_time (运动时间), seconds.</summary>
		public string StressExerciseTime { get; set; } = string.Empty;

		public string RestingHr { get; set; } = string.Empty;

		public string MaxHr { get; set; } = string.Empty;

		public string RestingSbp { get; set; } = string.Empty;

		public string RestingDbp { get; set; } = string.Empty;

		public string MaxSbp { get; set; } = string.Empty;

		public string MaxDbp { get; set; } = string.Empty;

		public string MaxRpp { get; set; } = string.Empty;

		/// <summary>stress_stop_reason (终止原因), e.g. "达到目标心率".</summary>
		public string StopReason { get; set; } = string.Empty;

		public string StMax { get; set; } = string.Empty;

		public string StMaxTime { get; set; } = string.Empty;

		public string StMin { get; set; } = string.Empty;

		public string StMinTime { get; set; } = string.Empty;

		public string StChange { get; set; } = string.Empty;

		public string StChangeTime { get; set; } = string.Empty;

		public string MaxMets { get; set; } = string.Empty;

		public string DukeScore { get; set; } = string.Empty;

		public override string ToString()
		{
			if (!Found)
			{
				return "no ENS exam";
			}
			return "ENS exam '" + ExamId + "' (matched by " + MatchedBy + "): patient '" + PatientId + "', time " + (ExamTime.HasValue ? ExamTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "-")
				+ ", outpatient='" + OutpatientNo + "', inpatient='" + InpatientNo + "', bed='" + BedNo + "', department='" + Department
				+ "', hospital='" + HospitalName + "', doctor='" + Doctor + "', heart rate=" + HeartRate + ", diagnosis " + DiagnosisResult.Length + " chars";
		}
	}
}
