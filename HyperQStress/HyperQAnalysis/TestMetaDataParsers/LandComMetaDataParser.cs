using System;
using System.IO;
using System.Text;
using System.Xml;
using CommonUtils;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class LandComMetaDataParser : TestMetaDataParser
	{
		private class XmlEcgResults
		{
			public const string STAGES = "Stages";

			public const string EVENT = "Event";

			public const string TOTALSEC = "TotalSec";

			public const string PROTOCOL = "SchemesName";

			public const string DEVICE = "EcgBoxType";
		}

		public enum LandComXmlVersion
		{
			Acquisition,
			EcgResults
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(LandComMetaDataParser));

		private const string LANDCOM_ECF_FILENAME_EXTENSION = "ecg";

		public const string ID = "ID";

		public const string NAME = "Name";

		public const string WEIGHT = "Weight";

		public const string HEIGHT = "Height";

		public const string AGE = "Age";

		public const string RPT = "RPT";

		public const string PHASE = "phase";

		public const string LEADDATANUM = "leadDataNum";

		public const string RUNTIME = "runtime";

		public const string SEX = "Sex";

		public const string PATIENTSEX = "PatientSex";

		public const string PATIENTID = "PatientId";

		public const string PATIENTNAME = "PatientName";

		public const string PATIENTHEIGHT = "PatientHeight";

		public const string PATIENTWEIGHT = "PatientWeight";

		public const string BIRTHDATE = "PatientBirthDate";

		private LandComXmlVersion XmlVersion { get; set; }

		public LandComMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.LandCom;
			testInfo.TestDevice = base.Type.ToString();
			XmlVersion = (LandComXmlVersion)Enum.Parse(typeof(LandComXmlVersion), XmlHelper.GetRootElement(base.MetaDataFilename));
		}

		public override bool Parse(bool isSavedTest)
		{
			_testInfo.TestType = "Stress";
			_testInfo.TestDevice = "LandCom";
			DateTime creationTime = File.GetCreationTime(base.MetaDataFilename);
			_testInfo.StartTime = creationTime;
			_textReader = new XmlTextReader(base.MetaDataFilename);
			_textReader.WhitespaceHandling = WhitespaceHandling.None;
			XmlNodeType nodeType = _textReader.NodeType;
			base.EcgDataFile = base.MetaDataFilename.Substring(0, base.MetaDataFilename.Length - 3) + "ecg";
			bool result = true;
			try
			{
				ParsePatfile();
				if (XmlVersion == LandComXmlVersion.EcgResults)
				{
					_textReader.Read();
					while (_textReader.Read() && !_textReader.EOF)
					{
						nodeType = _textReader.NodeType;
						if (StringUtils.TextEquals(_textReader.Name, "Stages") && nodeType != XmlNodeType.EndElement)
						{
							ParseStages();
						}
						if (StringUtils.TextEquals(_textReader.Name, "SchemesName") && nodeType != XmlNodeType.EndElement)
						{
							_textReader.Read();
							_testInfo.Protocol = _textReader.Value;
						}
						if (StringUtils.TextEquals(_textReader.Name, "EcgBoxType") && nodeType != XmlNodeType.EndElement)
						{
							_textReader.Read();
							_testInfo.TestDevice = _textReader.Value;
						}
					}
				}
				else
				{
					while (_textReader.Read() && !_textReader.EOF)
					{
						if (StringUtils.TextEquals(_textReader.Name, "RPT"))
						{
							ParseStages();
						}
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			finally
			{
				if (_textReader != null)
				{
					_textReader.Close();
				}
			}
			return result;
		}

		private void ParsePatfile()
		{
			string baseURI = _textReader.BaseURI;
			string text = "file:///";
			string text2 = ".xml";
			int startIndex = baseURI.IndexOf(text) + text.Length;
			string path = baseURI.Substring(startIndex, baseURI.Length - (text2.Length + text.Length)) + ".pat";
			Encoding encoding = Encoding.GetEncoding(10008);
			string[] array = File.ReadAllLines(path, encoding);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IndexOf("ID") != -1)
				{
					array[i].IndexOf("ID");
					_patientInfo.Id = array[i].Substring("ID".Length + 1);
				}
				if (array[i].IndexOf("PatientId") != -1)
				{
					array[i].IndexOf("PatientId");
					_patientInfo.Id = array[i].Substring("PatientId".Length + 1);
				}
				if (array[i].IndexOf("Name") != -1)
				{
					array[i].IndexOf("Name");
					_patientInfo.FirstName = array[i].Substring("Name".Length + 1);
				}
				if (array[i].IndexOf("PatientName") != -1)
				{
					array[i].IndexOf("PatientName");
					_patientInfo.FirstName = array[i].Substring("PatientName".Length + 1);
				}
				if (array[i].IndexOf("Sex") != -1)
				{
					array[i].IndexOf("Sex");
					string text3 = array[i].Substring("Sex".Length + 1).ToLower();
					if (text3.Equals("male") || text3.Equals("男"))
					{
						_patientInfo.IsMale = true;
					}
					else
					{
						_patientInfo.IsMale = false;
					}
				}
				if (array[i].IndexOf("PatientSex") != -1)
				{
					array[i].IndexOf("PatientSex");
					string text4 = array[i].Substring("PatientSex".Length + 1).ToLower();
					if (text4.Equals("male") || text4.Equals("男"))
					{
						_patientInfo.IsMale = true;
					}
					else
					{
						_patientInfo.IsMale = false;
					}
				}
				if (array[i].IndexOf("Height") != -1)
				{
					array[i].IndexOf("Height");
					int result = 0;
					int.TryParse(array[i].Substring("Height".Length + 1), out result);
					_patientInfo.Height = result;
				}
				if (array[i].IndexOf("PatientHeight") != -1)
				{
					array[i].IndexOf("PatientHeight");
					int result2 = 0;
					int.TryParse(array[i].Substring("PatientHeight".Length + 1), out result2);
					_patientInfo.Height = result2;
				}
				if (array[i].IndexOf("Weight") != -1)
				{
					array[i].IndexOf("Weight");
					int result3 = 0;
					int.TryParse(array[i].Substring("Weight".Length + 1), out result3);
					_patientInfo.Weight = result3;
				}
				if (array[i].IndexOf("PatientWeight") != -1)
				{
					array[i].IndexOf("PatientWeight");
					int result4 = 0;
					int.TryParse(array[i].Substring("PatientWeight".Length + 1), out result4);
					_patientInfo.Weight = result4;
				}
				if (array[i].IndexOf("Age") != -1)
				{
					array[i].IndexOf("Age");
					int result5 = 0;
					int.TryParse(array[i].Substring("Age".Length + 1), out result5);
					_patientInfo.BirthDate = _testInfo.StartTime;
					_patientInfo.BirthDate = _patientInfo.BirthDate.AddYears(-result5);
				}
				if (array[i].IndexOf("PatientBirthDate") == -1)
				{
					continue;
				}
				int[] array2 = new int[3];
				int num = 0;
				array[i].IndexOf("PatientBirthDate");
				string text5 = array[i].Substring("PatientBirthDate".Length + 1);
				text5.IndexOf("/");
				int num2 = 0;
				for (int j = 0; j < text5.Length; j++)
				{
					if (text5[j] == '/')
					{
						int.TryParse(text5.Substring(num2, j - num2), out array2[num]);
						num2 = j + 1;
						num++;
					}
				}
				int.TryParse(text5.Substring(num2, text5.Length - num2), out array2[num]);
				_patientInfo.BirthDate = new DateTime(array2[0], array2[1], array2[2]);
			}
		}

		private void ParseStages()
		{
			float num = float.NaN;
			float num2 = float.NaN;
			bool flag = false;
			bool flag2 = false;
			XmlNodeType nodeType = _textReader.NodeType;
			if (XmlVersion == LandComXmlVersion.EcgResults)
			{
				while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "Stages")) && (!StringUtils.TextEquals(_textReader.Name, "Stages") || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					if (nodeType != XmlNodeType.Element || !StringUtils.TextEquals(_textReader.Name, "Event"))
					{
						continue;
					}
					while (!StringUtils.TextEquals(_textReader.Name, "TotalSec"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "TotalSec"))
					{
						continue;
					}
					_textReader.Read();
					float num3 = float.Parse(_textReader.Value);
					_testInfo.EndTime = _testInfo.StartTime;
					_testInfo.EndTime = _testInfo.EndTime.AddSeconds(num3);
					while (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						continue;
					}
					_textReader.Read();
					string value = _textReader.Value;
					if (value.IndexOf("Stand") == -1)
					{
						if (value.IndexOf("Exercise") != -1 && !flag)
						{
							num2 = num3;
							flag = true;
						}
						else if (value.IndexOf("Recovery") != -1 && !flag2)
						{
							num = num3;
							flag2 = true;
						}
					}
				}
			}
			else
			{
				while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "RPT")) && (!StringUtils.TextEquals(_textReader.Name, "RPT") || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					if (nodeType != XmlNodeType.Element || !StringUtils.TextEquals(_textReader.Name, "leadDataNum"))
					{
						continue;
					}
					while (!StringUtils.TextEquals(_textReader.Name, "runtime"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "runtime"))
					{
						continue;
					}
					float output = 0f;
					SearchDuration(out output);
					_testInfo.EndTime = _testInfo.StartTime;
					_testInfo.EndTime = _testInfo.EndTime.AddSeconds(output);
					while (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						continue;
					}
					_textReader.Read();
					string value2 = _textReader.Value;
					if (!value2[0].Equals('P'))
					{
						if (value2[0].Equals('E') && !flag)
						{
							num2 = output;
							flag = true;
						}
						else if (value2.IndexOf("Recovery") != -1 && !flag2)
						{
							num = output;
							flag2 = true;
						}
					}
				}
			}
			_testInfo.StartStress = (int)num2;
			_testInfo.StartRecovery = (int)num;
		}

		private bool SearchDuration(out float output)
		{
			output = 0f;
			_textReader.Read();
			string[] array = _textReader.Value.Split(':');
			if (array.Length == 3)
			{
				float num = float.Parse(array[0]);
				float num2 = float.Parse(array[1]);
				float num3 = float.Parse(array[2]);
				output = (num * 60f + num2) * 60f + num3;
				return true;
			}
			return false;
		}
	}
}
