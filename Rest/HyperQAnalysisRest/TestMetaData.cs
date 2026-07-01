using System;
using System.Collections.Generic;
using System.Globalization;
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
			_textReader = new XmlTextReader(filePath);
			_textReader.WhitespaceHandling = WhitespaceHandling.None;
			_testInfo = testInfo;
			_patientInfo = patientInfo;
			_clinicInfo = clinicInfo;
		}

		public bool ParsePatientData()
		{
			bool result = true;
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

		public bool Parse(bool bSavedTest)
		{
			bool result = true;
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
					string empty = string.Empty;
					DateTime dateTime = ParseDateTime(_textReader.Value, empty);
					if (dateTime != DateTime.MinValue)
					{
						_patientInfo.BirthDate = dateTime;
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
						string value = _textReader.Value;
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
						_patientInfo.Weight = GetWeight(value, unit);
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
					string value2 = _textReader.Value;
					string unit2 = string.Empty;
					while (!_textReader.Name.ToUpper().Equals(HEIGHT) && !_textReader.Name.ToUpper().Equals(UNIT))
					{
						_textReader.Read();
					}
					if (_textReader.Name.ToUpper().Equals(UNIT))
					{
						_textReader.Read();
						unit2 = _textReader.Value;
					}
					_patientInfo.Height = GetHeight(value2, unit2);
				}
				else
				{
					_log.Error("problem in patient height format, cannot convert to float");
				}
			}
		}

		private void ParseTestInfo()
		{
			string empty = string.Empty;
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
				empty = _textReader.Value;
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
				DateTime dateTime = ParseDateTime(empty, time);
				if (dateTime != DateTime.MinValue)
				{
					_testInfo.Created = dateTime;
					_testInfo.StartTime = dateTime;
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
			List<EventData> list = new List<EventData>();
			XmlNodeType nodeType = _textReader.NodeType;
			while (!_textReader.EOF && (!_textReader.Name.ToUpper().Equals(EVENT_DATA) || nodeType != XmlNodeType.EndElement))
			{
				EventData eventData = new EventData();
				bool flag = true;
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType == XmlNodeType.EndElement)
				{
					_textReader.Read();
					nodeType = _textReader.NodeType;
					if (_textReader.Name.ToUpper().Equals(EVENT_DATA) && nodeType == XmlNodeType.EndElement)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
				while (!_textReader.Name.ToUpper().Equals(EVENT) || nodeType != XmlNodeType.EndElement)
				{
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(OFFSET))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var result))
						{
							result /= 1000;
						}
						eventData._offset = result;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(REASON))
					{
						_textReader.Read();
						eventData._reason = _textReader.Value;
					}
					if (nodeType != XmlNodeType.EndElement && _textReader.Name.ToUpper().Equals(STEP))
					{
						_textReader.Read();
						if (int.TryParse(_textReader.Value, out var result2))
						{
							eventData._step = result2;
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
				list.Add(eventData);
			}
			_startTimeInFile = _testInfo.StartStress - REST_TIME;
			_startTimeInFile = Math.Max(0, _startTimeInFile);
			_testInfo.StartTime = _testInfo.StartTime.AddSeconds(_startTimeInFile);
			_testInfo.EndTime = _testInfo.StartTime.AddSeconds(list.Last()._offset - _startTimeInFile);
			_testInfo.StartStress -= _startTimeInFile;
			_testInfo.StartRecovery -= _startTimeInFile;
		}

		private static DateTime ParseDateTime(string date, string time)
		{
			DateTime result = DateTime.MinValue;
			bool flag = false;
			bool flag2 = false;
			if (date != string.Empty)
			{
				CultureInfo provider = new CultureInfo("en-ZA");
				DateTime result2 = default(DateTime);
				if (DateTime.TryParseExact(date, "yyyyMMdd", provider, DateTimeStyles.None, out result2))
				{
					result = result2;
				}
				else
				{
					_log.Error("Problem in date format, cannot convert to date");
				}
			}
			if (time != string.Empty)
			{
				int result3;
				bool num = int.TryParse(time.Substring(0, 2), out result3);
				flag = int.TryParse(time.Substring(2, 2), out var result4);
				flag2 = int.TryParse(time.Substring(4, 2), out var result5);
				if (num && flag && flag2)
				{
					result = result.AddHours(result3).AddMinutes(result4).AddSeconds(result5);
				}
				else
				{
					_log.Error("Problem in time format, cannot convert to time");
				}
			}
			return result;
		}

		private static float GetWeight(string val, string unit)
		{
			float result = 0f;
			if (float.TryParse(val, out var result2))
			{
				if (unit.ToUpper().Equals("KG"))
				{
					result = result2;
				}
				else
				{
					result = result2 / 2.2046225f;
					Localization.WEIGHT_UNIT_KG = false;
				}
			}
			return result;
		}

		private static float GetHeight(string val, string unit)
		{
			float result = 0f;
			if (float.TryParse(val, out var result2))
			{
				if (unit.ToUpper().Equals("CM"))
				{
					result = result2;
				}
				else
				{
					result = (float)((double)(result2 * 100f) / 3.28084);
					Localization.HEIGHT_UNIT_CM = false;
				}
			}
			return result;
		}
	}
}
