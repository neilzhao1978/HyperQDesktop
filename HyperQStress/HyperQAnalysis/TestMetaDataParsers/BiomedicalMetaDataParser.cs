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
			bool success = true;
			try
			{
				OpenXmlReader();
				_textReader.WhitespaceHandling = WhitespaceHandling.None;
				_textReader.Read();
				bool startTimeParsed = false;
				bool endTimeParsed = false;
				bool exerciseTimeParsed = false;
				bool genderParsed = false;
				bool idParsed = false;
				bool birthDateParsed = false;
				bool nameParsed = false;
				bool heightParsed = false;
				bool weightParsed = false;
				bool protocolParsed = false;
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
							if (StringUtils.TextEquals(_textReader.Name, "low") && !startTimeParsed)
							{
								string startTimeValue = _textReader.GetAttribute("value");
								DateTime startDate = new DateTime(int.Parse(startTimeValue.Substring(0, 4)), int.Parse(startTimeValue.Substring(4, 2)), int.Parse(startTimeValue.Substring(6, 2)));
								TimeSpan startTimeOfDay = new TimeSpan(int.Parse(startTimeValue.Substring(8, 2)), int.Parse(startTimeValue.Substring(10, 2)), int.Parse(startTimeValue.Substring(12, 2)));
								_testInfo.StartTime = startDate.Date + startTimeOfDay;
								startTimeParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "high") && !endTimeParsed)
							{
								string endTimeValue = _textReader.GetAttribute("value");
								DateTime endDate = new DateTime(int.Parse(endTimeValue.Substring(0, 4)), int.Parse(endTimeValue.Substring(4, 2)), int.Parse(endTimeValue.Substring(6, 2)));
								TimeSpan endTimeOfDay = new TimeSpan(int.Parse(endTimeValue.Substring(8, 2)), int.Parse(endTimeValue.Substring(10, 2)), int.Parse(endTimeValue.Substring(12, 2)));
								_testInfo.EndTime = endDate.Date + endTimeOfDay;
								endTimeParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "exerciseTime") && !exerciseTimeParsed)
							{
								string[] exerciseTimes = _textReader.GetAttribute("value").Split(' ');
								_testInfo.StartStress = int.Parse(exerciseTimes[0]);
								_testInfo.StartRecovery = int.Parse(exerciseTimes[1]);
								exerciseTimeParsed = true;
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
					XmlNodeType eventNodeType = _textReader.NodeType;
					while (eventNodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "timepointEvent"))
					{
						_textReader.Read();
						eventNodeType = _textReader.NodeType;
						if (!StringUtils.TextEquals(_textReader.Name, "subject") || startTimeParsed)
						{
							continue;
						}
						while (eventNodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "subject"))
						{
							_textReader.Read();
							eventNodeType = _textReader.NodeType;
							if (StringUtils.TextEquals(_textReader.Name, "id") && !idParsed)
							{
								_patientInfo.Id = _textReader.GetAttribute("extension");
								idParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "name") && !nameParsed)
							{
								_textReader.Read();
								_patientInfo.FirstName = _textReader.Value;
								nameParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "administrativeGenderCode") && !genderParsed)
							{
								if (StringUtils.TextEquals(_textReader.GetAttribute("code"), "F"))
								{
									_patientInfo.IsMale = false;
									genderParsed = true;
								}
								else
								{
									_patientInfo.IsMale = true;
									genderParsed = true;
								}
							}
							if (StringUtils.TextEquals(_textReader.Name, "birthTime") && !birthDateParsed)
							{
								string birthTimeValue = _textReader.GetAttribute("value");
								DateTime birthDate = new DateTime(int.Parse(birthTimeValue.Substring(0, 4)), int.Parse(birthTimeValue.Substring(4, 2)), int.Parse(birthTimeValue.Substring(6, 2)));
								_patientInfo.BirthDate = birthDate.Date;
								birthDateParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "height") && !heightParsed)
							{
								string heightValue = _textReader.GetAttribute("value");
								_patientInfo.Height = float.Parse(heightValue);
								heightParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "weight") && !weightParsed)
							{
								string weightValue = _textReader.GetAttribute("value");
								_patientInfo.Weight = float.Parse(weightValue);
								weightParsed = true;
							}
							if (StringUtils.TextEquals(_textReader.Name, "protocol") && !protocolParsed)
							{
								_testInfo.Protocol = _textReader.GetAttribute("value");
								protocolParsed = true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				success = false;
			}
			finally
			{
				CloseXmlReader();
			}
			return success;
		}
	}
}
