using System.IO;
using System.Xml;
using CommonUtils;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal abstract class TestMetaDataParser
	{
		private FileStream _xmlStream;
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

		protected XmlTextReader OpenXmlReader()
		{
			CloseXmlReader();
			_xmlStream = new FileStream(MetaDataFilename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			_textReader = new XmlTextReader(MetaDataFilename, _xmlStream);
			return _textReader;
		}

		protected void CloseXmlReader()
		{
			if (_textReader != null)
			{
				_textReader.Close();
				_textReader = null;
			}
			if (_xmlStream != null)
			{
				_xmlStream.Dispose();
				_xmlStream = null;
			}
		}

		public abstract bool Parse(bool isSavedTest);
	}
}
