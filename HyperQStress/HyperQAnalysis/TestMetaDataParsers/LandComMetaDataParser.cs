using System;
using System.Collections.Generic;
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
			base.EcgDataFile = base.MetaDataFilename.Substring(0, base.MetaDataFilename.Length - 3) + "ecg";
			bool parseSucceeded = true;
			try
			{
				OpenXmlReader();
				_textReader.WhitespaceHandling = WhitespaceHandling.None;
				XmlNodeType nodeType = _textReader.NodeType;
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
			catch (Exception ex)
			{
				_log.Error(ex);
				parseSucceeded = false;
			}
			finally
			{
				CloseXmlReader();
			}
			return parseSucceeded;
		}

		private void ParsePatfile()
		{
			string patFilePath = Path.ChangeExtension(base.MetaDataFilename, ".pat");
			Encoding patEncoding = Encoding.GetEncoding(10008);
			List<string> patLineList = new List<string>();
			using (FileStream patStream = new FileStream(patFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (StreamReader patReader = new StreamReader(patStream, patEncoding))
			{
				string line;
				while ((line = patReader.ReadLine()) != null)
				{
					patLineList.Add(line);
				}
			}
			string[] patLines = patLineList.ToArray();
			for (int i = 0; i < patLines.Length; i++)
			{
				if (patLines[i].IndexOf("ID") != -1)
				{
					patLines[i].IndexOf("ID");
					_patientInfo.Id = patLines[i].Substring("ID".Length + 1);
				}
				if (patLines[i].IndexOf("PatientId") != -1)
				{
					patLines[i].IndexOf("PatientId");
					_patientInfo.Id = patLines[i].Substring("PatientId".Length + 1);
				}
				if (patLines[i].IndexOf("Name") != -1)
				{
					patLines[i].IndexOf("Name");
					_patientInfo.FirstName = patLines[i].Substring("Name".Length + 1);
				}
				if (patLines[i].IndexOf("PatientName") != -1)
				{
					patLines[i].IndexOf("PatientName");
					_patientInfo.FirstName = patLines[i].Substring("PatientName".Length + 1);
				}
				if (patLines[i].IndexOf("Sex") != -1)
				{
					patLines[i].IndexOf("Sex");
					string sexText = patLines[i].Substring("Sex".Length + 1).ToLower();
					if (sexText.Equals("male") || sexText.Equals("男"))
					{
						_patientInfo.IsMale = true;
					}
					else
					{
						_patientInfo.IsMale = false;
					}
				}
				if (patLines[i].IndexOf("PatientSex") != -1)
				{
					patLines[i].IndexOf("PatientSex");
					string patientSexText = patLines[i].Substring("PatientSex".Length + 1).ToLower();
					if (patientSexText.Equals("male") || patientSexText.Equals("男"))
					{
						_patientInfo.IsMale = true;
					}
					else
					{
						_patientInfo.IsMale = false;
					}
				}
				if (patLines[i].IndexOf("Height") != -1)
				{
					patLines[i].IndexOf("Height");
					int heightValue = 0;
					int.TryParse(patLines[i].Substring("Height".Length + 1), out heightValue);
					_patientInfo.Height = heightValue;
				}
				if (patLines[i].IndexOf("PatientHeight") != -1)
				{
					patLines[i].IndexOf("PatientHeight");
					int patientHeightValue = 0;
					int.TryParse(patLines[i].Substring("PatientHeight".Length + 1), out patientHeightValue);
					_patientInfo.Height = patientHeightValue;
				}
				if (patLines[i].IndexOf("Weight") != -1)
				{
					patLines[i].IndexOf("Weight");
					int weightValue = 0;
					int.TryParse(patLines[i].Substring("Weight".Length + 1), out weightValue);
					_patientInfo.Weight = weightValue;
				}
				if (patLines[i].IndexOf("PatientWeight") != -1)
				{
					patLines[i].IndexOf("PatientWeight");
					int patientWeightValue = 0;
					int.TryParse(patLines[i].Substring("PatientWeight".Length + 1), out patientWeightValue);
					_patientInfo.Weight = patientWeightValue;
				}
				if (patLines[i].IndexOf("Age") != -1)
				{
					patLines[i].IndexOf("Age");
					int ageYears = 0;
					int.TryParse(patLines[i].Substring("Age".Length + 1), out ageYears);
					_patientInfo.BirthDate = _testInfo.StartTime;
					_patientInfo.BirthDate = _patientInfo.BirthDate.AddYears(-ageYears);
				}
				if (patLines[i].IndexOf("PatientBirthDate") == -1)
				{
					continue;
				}
				int[] birthDateParts = new int[3];
				int partIndex = 0;
				patLines[i].IndexOf("PatientBirthDate");
				string birthDateText = patLines[i].Substring("PatientBirthDate".Length + 1);
				birthDateText.IndexOf("/");
				int segmentStart = 0;
				for (int j = 0; j < birthDateText.Length; j++)
				{
					if (birthDateText[j] == '/')
					{
						int.TryParse(birthDateText.Substring(segmentStart, j - segmentStart), out birthDateParts[partIndex]);
						segmentStart = j + 1;
						partIndex++;
					}
				}
				int.TryParse(birthDateText.Substring(segmentStart, birthDateText.Length - segmentStart), out birthDateParts[partIndex]);
				_patientInfo.BirthDate = new DateTime(birthDateParts[0], birthDateParts[1], birthDateParts[2]);
			}
		}

		private void ParseStages()
		{
			float recoveryStartSec = float.NaN;
			float stressStartSec = float.NaN;
			bool exerciseFound = false;
			bool recoveryFound = false;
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
					float totalSec = float.Parse(_textReader.Value);
					_testInfo.EndTime = _testInfo.StartTime;
					_testInfo.EndTime = _testInfo.EndTime.AddSeconds(totalSec);
					while (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						continue;
					}
					_textReader.Read();
					string phaseText = _textReader.Value;
					if (phaseText.IndexOf("Stand") == -1)
					{
						if (phaseText.IndexOf("Exercise") != -1 && !exerciseFound)
						{
							stressStartSec = totalSec;
							exerciseFound = true;
						}
						else if (phaseText.IndexOf("Recovery") != -1 && !recoveryFound)
						{
							recoveryStartSec = totalSec;
							recoveryFound = true;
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
					float runtimeSec = 0f;
					SearchDuration(out runtimeSec);
					_testInfo.EndTime = _testInfo.StartTime;
					_testInfo.EndTime = _testInfo.EndTime.AddSeconds(runtimeSec);
					while (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						_textReader.Read();
					}
					if (!StringUtils.TextEquals(_textReader.Name, "phase"))
					{
						continue;
					}
					_textReader.Read();
					string runtimePhaseText = _textReader.Value;
					if (!runtimePhaseText[0].Equals('P'))
					{
						if (runtimePhaseText[0].Equals('E') && !exerciseFound)
						{
							stressStartSec = runtimeSec;
							exerciseFound = true;
						}
						else if (runtimePhaseText.IndexOf("Recovery") != -1 && !recoveryFound)
						{
							recoveryStartSec = runtimeSec;
							recoveryFound = true;
						}
					}
				}
			}
			_testInfo.StartStress = (int)stressStartSec;
			_testInfo.StartRecovery = (int)recoveryStartSec;
		}

		private bool SearchDuration(out float output)
		{
			output = 0f;
			_textReader.Read();
			string[] timeParts = _textReader.Value.Split(':');
			if (timeParts.Length == 3)
			{
				float hours = float.Parse(timeParts[0]);
				float minutes = float.Parse(timeParts[1]);
				float seconds = float.Parse(timeParts[2]);
				output = (hours * 60f + minutes) * 60f + seconds;
				return true;
			}
			return false;
		}
	}
}
