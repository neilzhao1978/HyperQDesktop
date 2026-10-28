using BSPResources;

namespace HyperQAnalysisRest
{
	// Captions for the ENS-sourced exam fields (门诊号 / 住院号 / 医院名称 / 申请科室).
	//
	// The Stress analyzer keeps these on BSPResources.Texts, but here BSPResources is a vendored
	// binary rather than a project, so they live in the exe instead and go straight to the same
	// resource lookup. The .lang files carry no entries for these keys yet, so every caption falls
	// back to its Chinese default until they are added to Resources.en.lang / Resources.cn.lang.
	internal static class EnsTexts
	{
		public static string PatientName => ResourceManager.GetValue("PatientName", "姓名");
		public static string ExaminationTime => ResourceManager.GetValue("ExaminationTime", "检查日期");
		public static string ExaminationResult => ResourceManager.GetValue("ExaminationResult", "检查结果");
		public static string BedNo => ResourceManager.GetValue("BedNo", "病床号");
		public static string HeartRate => ResourceManager.GetValue("HeartRate", "心率");
		public static string HfQrsDuration => ResourceManager.GetValue("HfQrsDuration", "高频QRS时限");
		public static string OutpatientNo => ResourceManager.GetValue("OutpatientNo", "门诊号");

		public static string InpatientNo => ResourceManager.GetValue("InpatientNo", "住院号");

		public static string HospitalName => ResourceManager.GetValue("HospitalName", "医院名称");

		public static string Department => ResourceManager.GetValue("Department", "申请科室");
	}
}
