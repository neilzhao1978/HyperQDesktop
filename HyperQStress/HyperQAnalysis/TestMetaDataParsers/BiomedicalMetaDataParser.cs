using System;
using System.IO;
using System.Xml;
using CommonUtils;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class BiomedicalMetaDataParser : TestMetaDataParser
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LandComMetaDataParser));

		public float EnergyFactor { get; set; }

		public BiomedicalMetaDataParser(string xmlFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(xmlFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Biomedical;
			testInfo.TestDevice = base.Type.ToString();
		}

		public override bool Parse(bool isSavedTest)
		{
			_testInfo.TestDevice = base.Type.ToString();
			DateTime creationTime = File.GetCreationTime(base.MetaDataFilename);
			_testInfo.StartTime = creationTime;
			_testInfo.TestType = "Stress";
			bool result = true;
			try
			{
				_textReader = new XmlTextReader(base.MetaDataFilename);
				_textReader.WhitespaceHandling = WhitespaceHandling.None;
				_textReader.Read();
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				bool flag6 = false;
				bool flag7 = false;
				bool flag8 = false;
				bool flag9 = false;
				bool flag10 = false;
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (StringUtils.TextEquals(_textReader.Name, "component"))
					{
						XmlNodeType nodeType = _textReader.NodeType;
						while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "component"))
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (StringUtils.TextEquals(_textReader.Name, "low") && !flag)
							{
								string attribute = _textReader.GetAttribute("value");
								DateTime dateTime = new DateTime(int.Parse(attribute.Substring(0, 4)), int.Parse(attribute.Substring(4, 2)), int.Parse(attribute.Substring(6, 2)));
								TimeSpan timeSpan = new TimeSpan(int.Parse(attribute.Substring(8, 2)), int.Parse(attribute.Substring(10, 2)), int.Parse(attribute.Substring(12, 2)));
								_testInfo.StartTime = dateTime.Date + timeSpan;
								flag = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "high") && !flag2)
							{
								string attribute2 = _textReader.GetAttribute("value");
								DateTime dateTime2 = new DateTime(int.Parse(attribute2.Substring(0, 4)), int.Parse(attribute2.Substring(4, 2)), int.Parse(attribute2.Substring(6, 2)));
								TimeSpan timeSpan2 = new TimeSpan(int.Parse(attribute2.Substring(8, 2)), int.Parse(attribute2.Substring(10, 2)), int.Parse(attribute2.Substring(12, 2)));
								_testInfo.EndTime = dateTime2.Date + timeSpan2;
								flag2 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "exerciseTime") && !flag3)
							{
								string[] array = _textReader.GetAttribute("value").Split(' ');
								_testInfo.StartStress = int.Parse(array[0]);
								_testInfo.StartRecovery = int.Parse(array[1]);
								flag3 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "manufacturerModelName") && nodeType != XmlNodeType.EndElement)
							{
								_textReader.Read();
								_testInfo.TestDevice = _textReader.Value;
							}
						}
					}
					if (!StringUtils.TextEquals(_textReader.Name, "timepointEvent"))
					{
						continue;
					}
					XmlNodeType nodeType2 = _textReader.NodeType;
					while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "timepointEvent"))
					{
						_textReader.Read();
						nodeType2 = _textReader.NodeType;
						if (!StringUtils.TextEquals(_textReader.Name, "subject") || flag)
						{
							continue;
						}
						while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "subject"))
						{
							_textReader.Read();
							nodeType2 = _textReader.NodeType;
							if (StringUtils.TextEquals(_textReader.Name, "id") && !flag5)
							{
								_patientInfo.Id = _textReader.GetAttribute("extension");
								flag5 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "name") && !flag7)
							{
								_textReader.Read();
								_patientInfo.FirstName = _textReader.Value;
								flag7 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "administrativeGenderCode") && !flag4)
							{
								if (StringUtils.TextEquals(_textReader.GetAttribute("code"), "F"))
								{
									_patientInfo.IsMale = false;
									flag4 = true;
								}
								else
								{
									_patientInfo.IsMale = true;
									flag4 = true;
								}
							}
							if (StringUtils.TextEquals(_textReader.Name, "birthTime") && !flag6)
							{
								string attribute3 = _textReader.GetAttribute("value");
								DateTime dateTime3 = new DateTime(int.Parse(attribute3.Substring(0, 4)), int.Parse(attribute3.Substring(4, 2)), int.Parse(attribute3.Substring(6, 2)));
								_patientInfo.BirthDate = dateTime3.Date;
								flag6 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "height") && !flag8)
							{
								string attribute4 = _textReader.GetAttribute("value");
								_patientInfo.Height = float.Parse(attribute4);
								flag8 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "weight") && !flag9)
							{
								string attribute5 = _textReader.GetAttribute("value");
								_patientInfo.Weight = float.Parse(attribute5);
								flag9 = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "protocol") && !flag10)
							{
								_testInfo.Protocol = _textReader.GetAttribute("value");
								flag10 = true;
							}
						}
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			return result;
		}
	}
}
