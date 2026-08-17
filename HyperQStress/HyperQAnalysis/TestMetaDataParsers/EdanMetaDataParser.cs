using System;
using System.IO;
using System.Xml;
using CommonUtils;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class EdanMetaDataParser : TestMetaDataParser
	{
		private static readonly ILog _log;

		public float EnergyFactor { get; set; }

		public EdanMetaDataParser(string xmlFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(xmlFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Edan;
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
				int[] array = null;
				int result2 = 0;
				_testInfo.Protocol = GetProtocolName();
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (StringUtils.TextEquals(_textReader.Name, "id") && !flag)
					{
						_patientInfo.Id = _textReader.GetAttribute("extension");
						if (_patientInfo.Id.Length == 0)
						{
							_patientInfo.Id = _textReader.GetAttribute("root");
						}
						flag = true;
					}
					if (StringUtils.TextEquals(_textReader.Name, "componentOf"))
					{
						XmlNodeType nodeType = _textReader.NodeType;
						while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "componentOf"))
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (StringUtils.TextEquals(_textReader.Name, "subjectDemographicPerson") && (!(flag2 && flag3) || !flag4))
							{
								while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "subjectDemographicPerson"))
								{
									_textReader.Read();
									nodeType = _textReader.NodeType;
									if (StringUtils.TextEquals(_textReader.Name, "name") && !flag2)
									{
										_textReader.Read();
										_patientInfo.FirstName = _textReader.Value;
										flag2 = true;
									}
									if (StringUtils.TextEquals(_textReader.Name, "birthTime") && !flag3)
									{
										string attribute = _textReader.GetAttribute("value");
										if (attribute != null && attribute.Length == 14)
										{
											DateTime dateTime = new DateTime(int.Parse(attribute.Substring(0, 4)), int.Parse(attribute.Substring(4, 2)), int.Parse(attribute.Substring(6, 2)));
											TimeSpan timeSpan = new TimeSpan(int.Parse(attribute.Substring(8, 2)), int.Parse(attribute.Substring(10, 2)), int.Parse(attribute.Substring(12, 2)));
											_patientInfo.BirthDate = dateTime + timeSpan;
										}
										flag3 = true;
									}
									if (StringUtils.TextEquals(_textReader.Name, "age") && !flag7)
									{
										if (!int.TryParse(_textReader.GetAttribute("value"), out result2))
										{
											if (float.TryParse(_textReader.GetAttribute("value"), out var result3))
											{
												result2 = (int)result3;
												flag7 = true;
											}
										}
										else
										{
											flag7 = true;
										}
									}
									if (StringUtils.TextEquals(_textReader.Name, "weight") && !flag9)
									{
										int.TryParse(_textReader.GetAttribute("value"), out var result4);
										_patientInfo.Weight = result4;
									}
									if (StringUtils.TextEquals(_textReader.Name, "height") && !flag8)
									{
										int.TryParse(_textReader.GetAttribute("value"), out var result5);
										_patientInfo.Height = result5;
									}
									if (StringUtils.TextEquals(_textReader.Name, "administrativeGenderCode") && !flag4)
									{
										_patientInfo.IsMale = _textReader.GetAttribute("code") == "M";
										flag4 = true;
									}
								}
							}
							if (!StringUtils.TextEquals(_textReader.Name, "activityTime") || (flag5 && flag6))
							{
								continue;
							}
							while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "activityTime"))
							{
								_textReader.Read();
								nodeType = _textReader.NodeType;
								if (StringUtils.TextEquals(_textReader.Name, "low") && !flag5)
								{
									string attribute2 = _textReader.GetAttribute("value");
									if (attribute2 != null && attribute2.Length == 14)
									{
										DateTime dateTime2 = new DateTime(int.Parse(attribute2.Substring(0, 4)), int.Parse(attribute2.Substring(4, 2)), int.Parse(attribute2.Substring(6, 2)));
										TimeSpan timeSpan2 = new TimeSpan(int.Parse(attribute2.Substring(8, 2)), int.Parse(attribute2.Substring(10, 2)), int.Parse(attribute2.Substring(12, 2)));
										_testInfo.StartTime = dateTime2 + timeSpan2;
									}
									flag5 = true;
								}
								if (StringUtils.TextEquals(_textReader.Name, "high") && !flag6)
								{
									string attribute3 = _textReader.GetAttribute("value");
									if (attribute3 != null && attribute3.Length == 14)
									{
										DateTime dateTime3 = new DateTime(int.Parse(attribute3.Substring(0, 4)), int.Parse(attribute3.Substring(4, 2)), int.Parse(attribute3.Substring(6, 2)));
										TimeSpan timeSpan3 = new TimeSpan(int.Parse(attribute3.Substring(8, 2)), int.Parse(attribute3.Substring(10, 2)), int.Parse(attribute3.Substring(12, 2)));
										_testInfo.EndTime = dateTime3 + timeSpan3;
									}
									flag6 = true;
								}
							}
						}
					}
					if (!StringUtils.TextEquals(_textReader.Name, "component"))
					{
						continue;
					}
					XmlNodeType nodeType2 = _textReader.NodeType;
					while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "component"))
					{
						_textReader.Read();
						nodeType2 = _textReader.NodeType;
						if (!StringUtils.TextEquals(_textReader.Name, "series") || flag10)
						{
							continue;
						}
						while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "series"))
						{
							_textReader.Read();
							nodeType2 = _textReader.NodeType;
							if (!StringUtils.TextEquals(_textReader.Name, "effectiveTime") || flag10)
							{
								continue;
							}
							while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "effectiveTime"))
							{
								_textReader.Read();
								nodeType2 = _textReader.NodeType;
								if (!StringUtils.TextEquals(_textReader.Name, "exerciseTime") || flag10)
								{
									continue;
								}
								string attribute4 = _textReader.GetAttribute("value");
								if (attribute4 != null && attribute4.Trim().IndexOf(" ") > 0)
								{
									string[] array2 = attribute4.Trim().Split(' ');
									if (array2.Length > 1 && int.TryParse(array2[0], out var result6) && int.TryParse(array2[1], out var result7))
									{
										array = new int[2] { result6, result7 };
									}
								}
								flag10 = true;
							}
						}
					}
				}
				if (flag7 && result2 > 0)
				{
					_patientInfo.BirthDate = _testInfo.StartTime.AddYears(result2 * -1);
				}
				if (flag10 && array != null && array.Length > 1)
				{
					_testInfo.StartStress = array[0];
					_testInfo.StartRecovery = array[1];
				}
				else
				{
					_testInfo.StartStress = 0;
					_testInfo.StartRecovery = (int)(_testInfo.EndTime - _testInfo.StartTime).TotalSeconds;
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			return result;
		}

		static EdanMetaDataParser()
		{
			_log = LogManager.GetLogger(typeof(LandComMetaDataParser));
		}

		public static string GetProtocolName()
		{
			return BSPAppSettings.PROTOCOL_NAME;
		}
	}
}
