using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using CommonUtils;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class SchillerMetaDataParser : TestMetaDataParser
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(SchillerMetaDataParser));
		private static readonly string PATIENT_DATA = "PATDATA";
		private static readonly string ID = "ID";
		private static readonly string LAST_NAME = "LASTNAME";
		private static readonly string FIRST_NAME = "FIRSTNAME";
		private static readonly string BIRTH_DATE = "BIRTHDATE";
		private static readonly string GENDER = "GENDER";
		private static readonly string FEMALE = "FEMALE";
		private static readonly string VALUE = "VALUE";
		private static readonly string NAME = "NAME";
		private static readonly string WEIGHT = "WEIGHT";
		private static readonly string HEIGHT = "HEIGHT";
		private static readonly string UNIT = "UNIT";
		private static readonly string EXAM_DESCRIPTION = "EXAMDESCRIPT";
		private static readonly string DATE = "DATE";
		private static readonly string TIME = "TIME";
		private static readonly string EVENT_DATA = "EVENTDATA";
		private static readonly string EVENT = "EVENT";
		private static readonly string OFFSET = "OFFSET";
		private static readonly string ANNOTATION_GLOBAL = "ANNOTATION_GLOBAL";
		private static readonly string STRESS = "STRESS";
		private static readonly string RECOVERY = "RECOVERY";
		private static readonly string REASON = "REASON";
		private static readonly string STEP = "STEP";
		private static readonly string AQUIRING_INSTITUTE = "AQUIRING_INSTITUTE";
		private static readonly string ANALYZING_USER = "ANALYZING_USER";
		private static readonly string EXECPROT = "EXECPROT";
		private static readonly string LOCATION = "LOCATION";
		private static readonly string STEPTYPE = "STEPTYPE";
		private static readonly string STARTDATETIME = "STARTDATETIME";
		private static readonly string IDU = "IDU";
		private static readonly string WAVEDATA = "WAVEDATA";
		private static readonly string EXTERNAL_REFERENCE = "EXTERNALREFERENCES";
		private static readonly int REST_TIME = 150;

		public SchillerMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Schiller;
			testInfo.TestDevice = base.Type.ToString();
		}

		public override bool Parse(bool isSavedTest)
		{
			_textReader = new XmlTextReader(base.MetaDataFilename);
			_textReader.WhitespaceHandling = WhitespaceHandling.None;
			bool parseSucceeded = true;
			try
			{
				_textReader.Read();
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (_textReader.Name.ToUpper().Equals(PATIENT_DATA))
					{
						ParsePatientInfo();
					}
					XmlNodeType nodeType = _textReader.NodeType;
					if (_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) && nodeType != XmlNodeType.EndElement)
					{
						ParseTestInfo();
					}
					nodeType = _textReader.NodeType;
					if (_textReader.Name.ToUpper().Equals(EVENT_DATA) && nodeType != XmlNodeType.EndElement)
					{
						if (isSavedTest)
						{
							ParseFulFileName();
						}
						else
						{
							ParseTestData();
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
				if (_textReader != null)
				{
					_textReader.Close();
				}
			}
			return parseSucceeded;
		}

		private void ParsePatientInfo()
		{
			XmlNodeType nodeType = _textReader.NodeType;
			while ((nodeType != XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(PATIENT_DATA)) && (!_textReader.Name.ToUpper().Equals(PATIENT_DATA) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
			{
				_textReader.Read();
				nodeType = _textReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					continue;
				}
				if (_textReader.Name.ToUpper().Equals(ID))
				{
					_textReader.Read();
					_patientInfo.Id = _textReader.Value;
				}
				if (_textReader.Name.ToUpper().Equals(LAST_NAME))
				{
					_textReader.Read();
					_patientInfo.LastName = _textReader.Value;
				}
				if (_textReader.Name.ToUpper().Equals(FIRST_NAME))
				{
					_textReader.Read();
					_patientInfo.FirstName = _textReader.Value;
				}
				if (_textReader.Name.ToUpper().Equals(BIRTH_DATE))
				{
					_textReader.Read();
					_ = string.Empty;
					string emptyTimeText = string.Empty;
					DateTime birthDate = ParseDateTime(_textReader.Value, emptyTimeText);
					if (birthDate != DateTime.MinValue)
					{
						_patientInfo.BirthDate = birthDate;
					}
				}
				if (_textReader.Name.ToUpper().Equals(GENDER))
				{
					_textReader.Read();
					if (_textReader.Value.Equals(FEMALE))
					{
						_patientInfo.IsMale = false;
					}
					else
					{
						_patientInfo.IsMale = true;
					}
				}
				if (_textReader.Name.ToUpper().Equals(WEIGHT))
				{
					_textReader.Read();
					while (!_textReader.Name.ToUpper().Equals(WEIGHT) && !_textReader.Name.ToUpper().Equals(VALUE))
					{
						_textReader.Read();
					}
					if (_textReader.Name.ToUpper().Equals(VALUE))
					{
						_textReader.Read();
						string weightText = _textReader.Value;
						string unit = string.Empty;
						while (!_textReader.Name.ToUpper().Equals(WEIGHT) && !_textReader.Name.ToUpper().Equals(UNIT))
						{
							_textReader.Read();
						}
						if (_textReader.Name.ToUpper().Equals(UNIT))
						{
							_textReader.Read();
							unit = _textReader.Value;
						}
						_patientInfo.Weight = GetWeight(weightText, unit);
					}
				}
				if (!_textReader.Name.ToUpper().Equals(HEIGHT))
				{
					continue;
				}
				_textReader.Read();
				while (!_textReader.Name.ToUpper().Equals(HEIGHT) && !_textReader.Name.ToUpper().Equals(VALUE))
				{
					_textReader.Read();
				}
				if (_textReader.Name.ToUpper().Equals(VALUE))
				{
					_textReader.Read();
					string heightText = _textReader.Value;
					string heightUnit = string.Empty;
					while (!_textReader.Name.ToUpper().Equals(HEIGHT) && !_textReader.Name.ToUpper().Equals(UNIT))
					{
						_textReader.Read();
					}
					if (_textReader.Name.ToUpper().Equals(UNIT))
					{
						_textReader.Read();
						heightUnit = _textReader.Value;
					}
					_patientInfo.Height = GetHeight(heightText, heightUnit);
				}
				else
				{
					_log.Error("problem in patient height format, cannot convert to float");
				}
			}
		}

		private void ParseTestInfo()
		{
			string dateText = string.Empty;
			string time = string.Empty;
			_testInfo.TestType = "Rest";
			_textReader.Read();
			XmlNodeType nodeType = _textReader.NodeType;
			while ((!_textReader.Name.ToUpper().Equals(DATE) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(STARTDATETIME) || nodeType != XmlNodeType.EndElement || _textReader.EOF))
			{
				_textReader.Read();
			}
			if (_textReader.Name.ToUpper().Equals(DATE) && nodeType != XmlNodeType.EndElement)
			{
				_textReader.Read();
				dateText = _textReader.Value;
				_textReader.Read();
				nodeType = _textReader.NodeType;
				while ((!_textReader.Name.ToUpper().Equals(TIME) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(STARTDATETIME) || nodeType != XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
				}
				if (_textReader.Name.ToUpper().Equals(TIME) && nodeType != XmlNodeType.EndElement)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					time = _textReader.Value;
				}
				DateTime startDateTime = ParseDateTime(dateText, time);
				if (startDateTime != DateTime.MinValue)
				{
					_testInfo.Created = startDateTime;
					_testInfo.StartTime = startDateTime;
				}
			}
			while ((!_textReader.Name.ToUpper().Equals(LOCATION) || nodeType == XmlNodeType.EndElement) && !_textReader.EOF && (!_textReader.Name.ToUpper().Equals(IDU) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement))
			{
				_textReader.Read();
				if (_textReader.Value == "EXERCISE_ECG")
				{
					_testInfo.TestType = "Stress";
				}
				nodeType = _textReader.NodeType;
			}
			if (_textReader.Name.ToUpper().Equals(LOCATION) && nodeType != XmlNodeType.EndElement)
			{
				while ((!_textReader.Name.ToUpper().Equals(ID) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(LOCATION) || nodeType != XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
				}
				if (_textReader.Name.ToUpper().Equals(ID) && nodeType != XmlNodeType.EndElement)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					_clinicInfo.Address = _textReader.Value;
				}
			}
			while ((!_textReader.Name.ToUpper().Equals(IDU) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
			{
				_textReader.Read();
				nodeType = _textReader.NodeType;
			}
			if (!_textReader.Name.ToUpper().Equals(IDU) || nodeType == XmlNodeType.EndElement)
			{
				return;
			}
			while ((!_textReader.Name.ToUpper().Equals(IDU) || nodeType != XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
			{
				_textReader.Read();
				nodeType = _textReader.NodeType;
				if (_textReader.Name.ToUpper().Equals(AQUIRING_INSTITUTE) && nodeType != XmlNodeType.EndElement)
				{
					while ((!_textReader.Name.ToUpper().Equals(ID) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(IDU) || nodeType != XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
					{
						_textReader.Read();
						nodeType = _textReader.NodeType;
					}
					if (_textReader.Name.ToUpper().Equals(ID) && nodeType != XmlNodeType.EndElement)
					{
						_textReader.Read();
						nodeType = _textReader.NodeType;
						_clinicInfo.Name = _textReader.Value;
					}
				}
				if (_textReader.Name.ToUpper().Equals(ANALYZING_USER) && nodeType != XmlNodeType.EndElement)
				{
					_textReader.Read();
					while ((!_textReader.Name.ToUpper().Equals(ID) || nodeType == XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(IDU) || nodeType != XmlNodeType.EndElement) && (!_textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
					{
						_textReader.Read();
						nodeType = _textReader.NodeType;
					}
					if (_textReader.Name.ToUpper().Equals(ID) && nodeType != XmlNodeType.EndElement)
					{
						_textReader.Read();
						nodeType = _textReader.NodeType;
						_clinicInfo.PhysicianFirstName = _textReader.Value;
					}
				}
			}
		}

		private void ParseFulFileName()
		{
			XmlNodeType nodeType = _textReader.NodeType;
			while (!_textReader.EOF && (!_textReader.Name.ToUpper().Equals(EVENT_DATA) || nodeType != XmlNodeType.EndElement))
			{
				while (!_textReader.Name.ToUpper().Equals(EXTERNAL_REFERENCE) && !_textReader.EOF)
				{
					_textReader.Read();
				}
				_textReader.Read();
				if (!_textReader.Name.ToUpper().Equals(WAVEDATA) || _textReader.EOF)
				{
					break;
				}
			}
			if (!_textReader.EOF)
			{
				base.EcgDataFile = _textReader.Value;
			}
		}

		private void ParseTestData()
		{
			List<EventData> eventList = new List<EventData>();
			XmlNodeType nodeType = _textReader.NodeType;
			while (!_textReader.EOF && (!_textReader.Name.ToUpper().Equals(EVENT_DATA) || nodeType != XmlNodeType.EndElement))
			{
				EventData eventData = new EventData();
				bool eventFound = true;
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType == XmlNodeType.EndElement)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					if (_textReader.Name.ToUpper().Equals(EVENT_DATA) && nodeType == XmlNodeType.EndElement)
					{
						eventFound = false;
						break;
					}
				}
				if (!eventFound)
				{
					continue;
				}
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType != XmlNodeType.EndElement)
				{
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(OFFSET))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var offsetSec))
						{
							offsetSec /= 1000;
						}
						eventData._offset = offsetSec;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(REASON))
					{
						_textReader.Read();
						eventData._reason = _textReader.Value;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(STEP))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var stepNumber))
						{
							eventData._step = stepNumber;
						}
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(WAVEDATA))
					{
						while (nodeType != XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(WAVEDATA))
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(EXTERNAL_REFERENCE))
							{
								_textReader.Read();
								nodeType = _textReader.NodeType;
								if (_textReader.Value != null && _textReader.Value.Length > 0)
								{
									base.EcgDataFile = _textReader.Value;
								}
							}
						}
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(ANNOTATION_GLOBAL))
					{
						while (nodeType != XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(ANNOTATION_GLOBAL))
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (nodeType == XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(NAME))
							{
								continue;
							}
							_textReader.Read();
							if (_textReader.Value.ToUpper().Equals(EXECPROT))
							{
								while ((nodeType == XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(VALUE)) && !_textReader.EOF)
								{
									_textReader.Read();
									nodeType = _textReader.NodeType;
								}
								if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(VALUE))
								{
									_textReader.Read();
									_testInfo.Protocol = _textReader.Value;
								}
							}
							else if (_textReader.Value.ToUpper().Equals(STEPTYPE))
							{
								while ((nodeType == XmlNodeType.EndElement || !_textReader.Name.ToUpper().Equals(VALUE)) && !_textReader.EOF)
								{
									_textReader.Read();
									nodeType = _textReader.NodeType;
								}
								if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(VALUE))
								{
									_textReader.Read();
									eventData._stepType = _textReader.Value;
								}
							}
						}
					}
					if (_textReader.Name.ToUpper().Equals(EVENT_DATA) && nodeType == XmlNodeType.EndElement)
					{
						break;
					}
					_textReader.Read();
					nodeType = _textReader.NodeType;
				}
				eventList.Add(eventData);
			}
			bool stressFound = false;
			bool recoveryFound = false;
			for (int i = 0; i < eventList.Count; i++)
			{
				EventData currentEvent = eventList[i];
				if (!stressFound && currentEvent._stepType.ToUpper().Equals(STRESS))
				{
					_testInfo.StartStress = currentEvent._offset;
					stressFound = true;
				}
				if (!recoveryFound && currentEvent._stepType.ToUpper().Equals(RECOVERY))
				{
					_testInfo.StartRecovery = currentEvent._offset;
					recoveryFound = true;
				}
			}
			base.StartTimeInFile = _testInfo.StartStress - REST_TIME;
			base.StartTimeInFile = Math.Max(0, base.StartTimeInFile);
			_testInfo.StartTime = _testInfo.StartTime.AddSeconds(base.StartTimeInFile);
			_testInfo.EndTime = _testInfo.StartTime.AddSeconds(eventList.Last()._offset - base.StartTimeInFile);
			_testInfo.StartStress -= base.StartTimeInFile;
			_testInfo.StartRecovery -= base.StartTimeInFile;
		}

		private static DateTime ParseDateTime(string date, string time)
		{
			DateTime parsedDateTime = DateTime.MinValue;
			bool minutesParsed = false;
			bool secondsParsed = false;
			if (date != string.Empty)
			{
				CultureInfo culture = new CultureInfo("en-ZA");
				DateTime parsedDate = default(DateTime);
				if (DateTime.TryParseExact(date, "yyyyMMdd", culture, DateTimeStyles.None, out parsedDate))
				{
					parsedDateTime = parsedDate;
				}
				else
				{
					_log.Error("Problem in date format, cannot convert to date");
				}
			}
			if (time != string.Empty)
			{
				int hours;
				bool hoursParsed = int.TryParse(time.Substring(0, 2), out hours);
				minutesParsed = int.TryParse(time.Substring(2, 2), out var minutes);
				secondsParsed = int.TryParse(time.Substring(4, 2), out var seconds);
				if (hoursParsed && minutesParsed && secondsParsed)
				{
					parsedDateTime = parsedDateTime.AddHours(hours).AddMinutes(minutes).AddSeconds(seconds);
				}
				else
				{
					_log.Error("Problem in time format, cannot convert to time");
				}
			}
			return parsedDateTime;
		}

		private static float GetWeight(string val, string unit)
		{
			float weightKg = 0f;
			if (float.TryParse(val, out var parsedWeight))
			{
				if (unit.ToUpper().Equals("KG"))
				{
					weightKg = parsedWeight;
				}
				else
				{
					weightKg = parsedWeight / 2.2046225f;
					Localization.WEIGHT_UNIT_KG = false;
				}
			}
			return weightKg;
		}

		private static float GetHeight(string val, string unit)
		{
			float heightCm = 0f;
			if (float.TryParse(val, out var parsedHeight))
			{
				if (unit.ToUpper().Equals("CM"))
				{
					heightCm = parsedHeight;
				}
				else
				{
					heightCm = (float)((double)(parsedHeight * 100f) / 3.28084);
					Localization.HEIGHT_UNIT_CM = false;
				}
			}
			return heightCm;
		}
	}
}
