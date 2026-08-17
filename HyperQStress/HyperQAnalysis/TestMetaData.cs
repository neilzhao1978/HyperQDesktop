using CommonUtils;
using HyperQAnalysis.TestMetaDataParsers;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class TestMetaData
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestMetaData));

		private TestMetaDataParser _parser;

		public DeviceType DeviceType => _parser.Type;

		public string MetaDataFilename => _parser.MetaDataFilename;

		public string EcgDataFile => _parser.EcgDataFile;

		public float EnergyFactor
		{
			get
			{
				if (_parser is BeecardiaMetaDataParser)
				{
					return ((BeecardiaMetaDataParser)_parser).EnergyFactor;
				}
				return 1f;
			}
		}

		public int StartTimeInFile => _parser.StartTimeInFile;

		public TestMetaData(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			switch (Devices.GetDeviceTypeFromXml(patientFilename))
			{
			case DeviceType.Schiller:
				_parser = new SchillerMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			case DeviceType.GE:
				_parser = new GEMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			case DeviceType.Norav:
				_parser = new NoravMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			case DeviceType.LandCom:
				_parser = new LandComMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			case DeviceType.Biomedical:
				_parser = new BiomedicalMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			case DeviceType.Edan:
				_parser = new EdanMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				break;
			}
		}

		public TestMetaData(string patientFilename, MetaData metadata, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			_parser = new BeecardiaMetaDataParser(patientFilename, metadata, ref testInfo, ref patientInfo, ref clinicInfo);
		}

		public bool Parse(bool isSavedTest)
		{
			if (_parser != null)
			{
				return _parser.Parse(isSavedTest);
			}
			return false;
		}
	}
}
