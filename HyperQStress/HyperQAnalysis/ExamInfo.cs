namespace HyperQAnalysis
{
	/// <summary>
	/// The exam information (医院名称 / 申请科室 / 门诊号 / 住院号 / 病床号 / 运动方案) of the open
	/// test as the print plugin settled it: read from the ENS database there, then possibly
	/// edited on its form. The analyzer itself never connects to ENS; it shows these values in
	/// the patient panel and on the printout once the plugin has published them
	/// (<see cref="TestManager.SetExamInfo"/>). Every property is a non-null, trimmed string.
	/// </summary>
	public sealed class ExamInfo
	{
		private string _hospitalName = string.Empty;
		private string _department = string.Empty;
		private string _outpatientNo = string.Empty;
		private string _inpatientNo = string.Empty;
		private string _bedNo = string.Empty;
		private string _protocol = string.Empty;

		public string HospitalName
		{
			get { return _hospitalName; }
			set { _hospitalName = Clean(value); }
		}

		public string Department
		{
			get { return _department; }
			set { _department = Clean(value); }
		}

		public string OutpatientNo
		{
			get { return _outpatientNo; }
			set { _outpatientNo = Clean(value); }
		}

		public string InpatientNo
		{
			get { return _inpatientNo; }
			set { _inpatientNo = Clean(value); }
		}

		public string BedNo
		{
			get { return _bedNo; }
			set { _bedNo = Clean(value); }
		}

		/// <summary>运动方案; empty when the plugin has none, and the recording's own protocol is shown instead.</summary>
		public string Protocol
		{
			get { return _protocol; }
			set { _protocol = Clean(value); }
		}

		public override string ToString()
		{
			return "hospital='" + HospitalName + "', department='" + Department + "', outpatient='" + OutpatientNo + "', inpatient='" + InpatientNo + "', bed='" + BedNo + "', protocol='" + Protocol + "'";
		}

		private static string Clean(string value)
		{
			return (value ?? string.Empty).Trim();
		}
	}
}
