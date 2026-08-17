using System.Xml;
using CommonUtils;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal abstract class TestMetaDataParser
	{
		protected XmlTextReader _textReader;

		protected AnalysisTestInfo _testInfo;

		protected PatientInfo _patientInfo;

		protected ClinicInfo _clinicInfo;

		public DeviceType Type { get; protected set; }

		public int StartTimeInFile { get; protected set; }

		public string MetaDataFilename { get; protected set; }

		public string EcgDataFile { get; protected set; }

		protected TestMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			_testInfo = testInfo;
			_patientInfo = patientInfo;
			_clinicInfo = clinicInfo;
			MetaDataFilename = patientFilename;
		}

		public abstract bool Parse(bool isSavedTest);
	}
}
