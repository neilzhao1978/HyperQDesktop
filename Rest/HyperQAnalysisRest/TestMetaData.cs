using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using HyperQAnalysisRest.Settings;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	internal class TestMetaData
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestMetaData));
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
		private static readonly string AQUIRING_USER = "AQUIRING_USER";
		private static readonly string AQUIRING_INSTITUTE = "AQUIRING_INSTITUTE";
		private static readonly string ANALYZING_USER = "ANALYZING_USER";
		private static readonly string REFERRING_USER = "REFERRING_USER";
		private static readonly string EXECPROT = "EXECPROT";
		private static readonly string LOCATION = "LOCATION";
		private static readonly string STEPTYPE = "STEPTYPE";
		private static readonly string STARTDATETIME = "STARTDATETIME";
		private static readonly string IDU = "IDU";
		private static readonly string WAVEDATA = "WAVEDATA";
		private static readonly string EXTERNAL_REFERENCE = "EXTERNALREFERENCES";
		private readonly string _filePath;
		private FileStream _xmlStream;
		private XmlTextReader _textReader;
		private AnalysisTestInfo _testInfo;
		private PatientInfo _patientInfo;
		private ClinicInfo _clinicInfo;
		private string _ecgDataFile;
		private int _startTimeInFile;
		private static readonly int REST_TIME = 150;
		public string EcgDataFile => _ecgDataFile;
		public int StartTimeInFile => _startTimeInFile;

		public TestMetaData(string filePath, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			_filePath = filePath;
			_testInfo = testInfo;
			_patientInfo = patientInfo;
			_clinicInfo = clinicInfo;
		}

		private void OpenXmlReader()
		{
			CloseXmlReader();
			_xmlStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			_textReader = new XmlTextReader(_filePath, _xmlStream);
			_textReader.WhitespaceHandling = WhitespaceHandling.None;
		}

		private void CloseXmlReader()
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

		public bool ParsePatientData()
		{
			bool success = true;
			try
			{
				OpenXmlReader();
				_textReader.Read();
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (_textReader.Name.ToUpper().Equals(PATIENT_DATA))
					{
						ParsePatientInfo();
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

		public bool Parse(bool bSavedTest)
		{
			bool success = true;
			try
			{
				OpenXmlReader();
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
						if (bSavedTest)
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
				success = false;
			}
			finally
			{
				CloseXmlReader();
			}
			return success;
		}

		private void ParseFulFileName()
		{
			XmlNodeType nodeType = _textReader.NodeType;
			while (!_textReader.EOF && (!_textReader.Name.ToUpper().Equals(EVENT_DATA) || nodeType != XmlNodeType.EndElement))
			{
				while (!_textReader.EOF && !_textReader.Name.ToUpper().Equals(EXTERNAL_REFERENCE) && !_textReader.EOF)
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
				_ecgDataFile = _textReader.Value;
			}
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
					string timeText = string.Empty;
					DateTime birthDate = ParseDateTime(_textReader.Value, timeText);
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
						string weightValue = _textReader.Value;
						string weightUnit = string.Empty;
						while (!_textReader.Name.ToUpper().Equals(WEIGHT) && !_textReader.Name.ToUpper().Equals(UNIT))
						{
							_textReader.Read();
						}
						if (_textReader.Name.ToUpper().Equals(UNIT))
						{
							_textReader.Read();
							weightUnit = _textReader.Value;
						}
						_patientInfo.Weight = GetWeight(weightValue, weightUnit);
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
					string heightValue = _textReader.Value;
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
					_patientInfo.Height = GetHeight(heightValue, heightUnit);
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
				DateTime testDateTime = ParseDateTime(dateText, time);
				if (testDateTime != DateTime.MinValue)
				{
					_testInfo.Created = testDateTime;
					_testInfo.StartTime = testDateTime;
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

		private void ParseTestData()
		{
			List<EventData> events = new List<EventData>();
			XmlNodeType nodeType = _textReader.NodeType;
			while (!_textReader.EOF && (!_textReader.Name.ToUpper().Equals(EVENT_DATA) || nodeType != XmlNodeType.EndElement))
			{
				EventData eventData = new EventData();
				bool foundEvent = true;
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType == XmlNodeType.EndElement)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					if (_textReader.Name.ToUpper().Equals(EVENT_DATA) && nodeType == XmlNodeType.EndElement)
					{
						foundEvent = false;
						break;
					}
				}
				if (!foundEvent)
				{
					continue;
				}
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType != XmlNodeType.EndElement)
				{
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(OFFSET))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var offset))
						{
							offset /= 1000;
						}
						eventData._offset = offset;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(REASON))
					{
						_textReader.Read();
						eventData._reason = _textReader.Value;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(STEP))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var step))
						{
							eventData._step = step;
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
									_ecgDataFile = _textReader.Value;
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
				events.Add(eventData);
			}
			_startTimeInFile = _testInfo.StartStress - REST_TIME;
			_startTimeInFile = Math.Max(0, _startTimeInFile);
			_testInfo.StartTime = _testInfo.StartTime.AddSeconds(_startTimeInFile);
			_testInfo.EndTime = _testInfo.StartTime.AddSeconds(events.Last()._offset - _startTimeInFile);
			_testInfo.StartStress -= _startTimeInFile;
			_testInfo.StartRecovery -= _startTimeInFile;
		}

		private static DateTime ParseDateTime(string date, string time)
		{
			DateTime dateTime = DateTime.MinValue;
			bool minutesParsed = false;
			bool secondsParsed = false;
			if (date != string.Empty)
			{
				CultureInfo provider = new CultureInfo("en-ZA");
				DateTime parsedDate = default(DateTime);
				if (DateTime.TryParseExact(date, "yyyyMMdd", provider, DateTimeStyles.None, out parsedDate))
				{
					dateTime = parsedDate;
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
					dateTime = dateTime.AddHours(hours).AddMinutes(minutes).AddSeconds(seconds);
				}
				else
				{
					_log.Error("Problem in time format, cannot convert to time");
				}
			}
			return dateTime;
		}

		private static float GetWeight(string weightText, string unit)
		{
			float weight = 0f;
			if (float.TryParse(weightText, out var parsedWeight))
			{
				if (unit.ToUpper().Equals("KG"))
				{
					weight = parsedWeight;
				}
				else
				{
					weight = parsedWeight / 2.2046225f;
					Localization.WEIGHT_UNIT_KG = false;
				}
			}
			return weight;
		}

		private static float GetHeight(string heightText, string unit)
		{
			float height = 0f;
			if (float.TryParse(heightText, out var parsedHeight))
			{
				if (unit.ToUpper().Equals("CM"))
				{
					height = parsedHeight;
				}
				else
				{
					height = (float)((double)(parsedHeight * 100f) / 3.28084);
					Localization.HEIGHT_UNIT_CM = false;
				}
			}
			return height;
		}
	}
}
