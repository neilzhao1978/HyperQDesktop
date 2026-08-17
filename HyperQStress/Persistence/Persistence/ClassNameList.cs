using System.Collections.Generic;

namespace Persistence
{
	public class ClassNameList
	{
		private List<string> _classList;

		public List<string> ClassList => _classList;

		public ClassNameList()
		{
			_classList = new List<string>(34);
			_classList.Add("Persistence.DataObj.AnalysisTestInfo");
			_classList.Add("Persistence.DataObj.AveECGHeader");
			_classList.Add("Persistence.DataObj.BPTrend");
			_classList.Add("Persistence.DataObj.ClinicInfo");
			_classList.Add("Persistence.DataObj.EngineConfig");
			_classList.Add("Persistence.DataObj.Event");
			_classList.Add("Persistence.DataObj.FetalECGData");
			_classList.Add("Persistence.DataObj.HQTrend");
			_classList.Add("Persistence.DataObj.HRTrend");
			_classList.Add("Persistence.DataObj.LongAveECGData");
			_classList.Add("Persistence.DataObj.OptionCategory");
			_classList.Add("Persistence.DataObj.OptionItem");
			_classList.Add("Persistence.DataObj.PatientInfo");
			_classList.Add("Persistence.DataObj.PhysicianInfo");
			_classList.Add("Persistence.DataObj.PredefinedText");
			_classList.Add("Persistence.DataObj.ProtocolInfo");
			_classList.Add("Persistence.DataObj.ProtocolStage");
			_classList.Add("Persistence.DataObj.RawECGData");
			_classList.Add("Persistence.DataObj.RestHQData");
			_classList.Add("Persistence.DataObj.RestInfo");
			_classList.Add("Persistence.DataObj.RestTestHistory");
			_classList.Add("Persistence.DataObj.SingleAveECGData");
			_classList.Add("Persistence.DataObj.SiteInfo");
			_classList.Add("Persistence.DataObj.StageEvent");
			_classList.Add("Persistence.DataObj.StressTestHistory");
			_classList.Add("Persistence.DataObj.STTrend");
			_classList.Add("Persistence.DataObj.TechnicianInfo");
			_classList.Add("Persistence.DataObj.TestBackup");
			_classList.Add("Persistence.DataObj.TestInfo");
			_classList.Add("Persistence.DataObj.TestSummary");
			_classList.Add("Persistence.DataObj.UsrEvent");
			_classList.Add("Persistence.DataObj.UsrEventType");
			_classList.Add("Persistence.DataObj.ExerciseEcg");
			_classList.Add("Persistence.DataObj.LeadResult");
		}
	}
}
