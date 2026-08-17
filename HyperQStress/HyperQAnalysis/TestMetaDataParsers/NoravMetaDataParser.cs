using System;
using System.Xml;
using CommonUtils;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class NoravMetaDataParser : TestMetaDataParser
	{
		public enum Stage
		{
			Rest,
			Exercise,
			Recovery,
			Unknown
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(GEMetaDataParser));
		private static readonly string TEST_TYPE = "ObservationType";
		private static readonly string TEST_TYPE_STRESS = "StressTest";
		private static readonly string TEST_START_TIME = "ObservationDateTime";
		private static readonly string TEST_END_TIME = "ObservationEndDateTime";
		private static readonly string HOUR = "Hour";
		private static readonly string MINUTE = "Minute";
		private static readonly string SECOND = "Second";
		private static readonly string DAY = "Day";
		private static readonly string MONTH = "Month";
		private static readonly string YEAR = "Year";
		private static readonly string PATIENT_INFO = "PatientInfo";
		private static readonly string ID = "PID";
		private static readonly string NAME = "Name";
		private static readonly string FIRST_NAME = "GivenName";
		private static readonly string FAMILY_NAME = "FamilyName";
		private static readonly string GENDER = "Gender";
		private static readonly string MALE = "MALE";
		private static readonly string WEIGHT = "Weight";
		private static readonly string HEIGHT = "Height";
		private static readonly string UNITS = "units";
		private static readonly string AGE = "Age";
		private static readonly string BIRTH_DATE = "BirthDateTime";
		private static readonly string PROTOCOL = "Protocol";
		private static readonly string PROTOCOL_NAME = "ProtocolName";
		private static readonly string PHASE = "Phase";
		private static readonly string PHASE_NAME = "PhaseName";
		private static readonly string PHASE_DURATION = "PhaseName";
		private static readonly string DEVICE_INFO = "DeviceInfo";
		private static readonly string DEVICE = "Desc";

		public static Stage TranslateStage(string name)
		{
			switch (name.ToLower())
			{
			case "lepo":
			case "rest":
				return Stage.Rest;
			case "pretest":
				return Stage.Rest;
			case "rasitus":
			case "exercise":
				return Stage.Exercise;
			case "palautus":
			case "recovery":
				return Stage.Recovery;
			default:
				return Stage.Unknown;
			}
		}

		public NoravMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Norav;
			testInfo.TestDevice = base.Type.ToString();
		}

		public override bool Parse(bool isSavedTest)
		{
			_textReader = new XmlTextReader(base.MetaDataFilename);
			_textReader.WhitespaceHandling = WhitespaceHandling.None;
			bool parseSucceeded = true;
			bool startTimeFound = false;
			bool endTimeFound = false;
			try
			{
				_textReader.Read();
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (StringUtils.TextEquals(_textReader.Name, PATIENT_INFO))
					{
						ParsePatientInfo();
					}
					if (StringUtils.TextEquals(_textReader.Name, TEST_TYPE))
					{
						_textReader.Read();
						if (StringUtils.TextEquals(_textReader.Value, TEST_TYPE_STRESS))
						{
							_testInfo.TestType = "Stress";
						}
					}
					if (StringUtils.TextEquals(_textReader.Name, DEVICE_INFO))
					{
						XmlNodeType nodeType = _textReader.NodeType;
						while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, DEVICE_INFO)) && (!StringUtils.TextEquals(_textReader.Name, DEVICE_INFO) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (nodeType == XmlNodeType.Element && StringUtils.TextEquals(_textReader.Name, DEVICE))
							{
								_textReader.Read();
								_testInfo.TestDevice = _textReader.Value;
							}
						}
					}
					if (!startTimeFound && SearchFullDateTime(TEST_START_TIME, out var parsedTime))
					{
						startTimeFound = true;
						_testInfo.StartTime = parsedTime;
					}
					if (!endTimeFound && SearchFullDateTime(TEST_END_TIME, out parsedTime))
					{
						endTimeFound = true;
						_testInfo.EndTime = parsedTime;
					}
					if (StringUtils.TextEquals(_textReader.Name, PROTOCOL))
					{
						ParseStages();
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
			while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, PATIENT_INFO)) && (!StringUtils.TextEquals(_textReader.Name, PATIENT_INFO) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
			{
				_textReader.Read();
				nodeType = _textReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					continue;
				}
				if (StringUtils.TextEquals(_textReader.Name, ID))
				{
					_textReader.Read();
					_patientInfo.Id = _textReader.Value;
				}
				if (StringUtils.TextEquals(_textReader.Name, NAME))
				{
					_textReader.Read();
					XmlNodeType nameNodeType = _textReader.NodeType;
					while (!StringUtils.TextEquals(_textReader.Name, NAME))
					{
						if (nameNodeType != XmlNodeType.EndElement && StringUtils.TextEquals(_textReader.Name, FIRST_NAME))
						{
							_textReader.Read();
							nameNodeType = _textReader.NodeType;
							_patientInfo.FirstName = _textReader.Value;
						}
						else if (nameNodeType != XmlNodeType.EndElement && StringUtils.TextEquals(_textReader.Name, FAMILY_NAME))
						{
							_textReader.Read();
							nameNodeType = _textReader.NodeType;
							_patientInfo.LastName = _textReader.Value;
						}
						else
						{
							_textReader.Read();
							nameNodeType = _textReader.NodeType;
						}
					}
				}
				if (StringUtils.TextEquals(_textReader.Name, GENDER))
				{
					_textReader.Read();
					_patientInfo.IsMale = _textReader.Value.Equals(MALE);
				}
				if (StringUtils.TextEquals(_textReader.Name, WEIGHT))
				{
					string weightUnits = _textReader.GetAttribute(UNITS);
					_textReader.Read();
					string weightText = _textReader.Value;
					_patientInfo.Weight = GetWeight(weightText, weightUnits);
				}
				if (StringUtils.TextEquals(_textReader.Name, HEIGHT))
				{
					string heightUnits = _textReader.GetAttribute(UNITS);
					_textReader.Read();
					string heightText = _textReader.Value;
					_patientInfo.Height = GetHeight(heightText, heightUnits);
				}
				bool birthDateFound = false;
				if (SearchDate(BIRTH_DATE, out var birthDate))
				{
					_patientInfo.BirthDate = birthDate;
					birthDateFound = true;
				}
				if (StringUtils.TextEquals(_textReader.Name, AGE) && birthDateFound)
				{
					_textReader.Read();
					string ageText = _textReader.Value;
					int ageYears = 0;
					int.TryParse(ageText, out ageYears);
					_patientInfo.BirthDate = _testInfo.StartTime;
					_patientInfo.BirthDate = _patientInfo.BirthDate.AddYears(-ageYears);
				}
			}
		}

		private void ParseStages()
		{
			float exerciseDuration = float.NaN;
			float restDuration = float.NaN;
			XmlNodeType nodeType = _textReader.NodeType;
			while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, PROTOCOL)) && (!StringUtils.TextEquals(_textReader.Name, PROTOCOL) || nodeType != XmlNodeType.EndElement) && !_textReader.EOF)
			{
				_textReader.Read();
				nodeType = _textReader.NodeType;
				if (nodeType != XmlNodeType.Element || !StringUtils.TextEquals(_textReader.Name, PHASE))
				{
					continue;
				}
				if (string.IsNullOrEmpty(_testInfo.Protocol))
				{
					while (!StringUtils.TextEquals(_textReader.Name, PROTOCOL_NAME))
					{
						_textReader.Read();
					}
					if (StringUtils.TextEquals(_textReader.Name, PROTOCOL_NAME))
					{
						_textReader.Read();
						_testInfo.Protocol = _textReader.Value;
					}
				}
				while (!StringUtils.TextEquals(_textReader.Name, PHASE_NAME))
				{
					_textReader.Read();
				}
				if (!StringUtils.TextEquals(_textReader.Name, PHASE_NAME))
				{
					continue;
				}
				_textReader.Read();
				if (TranslateStage(_textReader.Value) == Stage.Rest)
				{
					while (!StringUtils.TextEquals(_textReader.Name, PHASE_DURATION))
					{
						_textReader.Read();
					}
					if (StringUtils.TextEquals(_textReader.Name, PHASE_DURATION))
					{
						SearchDuration(out restDuration);
					}
				}
				else if (TranslateStage(_textReader.Value) == Stage.Exercise)
				{
					while (!StringUtils.TextEquals(_textReader.Name, PHASE_DURATION))
					{
						_textReader.Read();
					}
					if (StringUtils.TextEquals(_textReader.Name, PHASE_DURATION))
					{
						SearchDuration(out exerciseDuration);
					}
				}
			}
			_testInfo.StartStress = (int)restDuration;
			_testInfo.StartRecovery = (int)(exerciseDuration + restDuration);
		}

		private bool SearchDuration(out float output)
		{
			output = 0f;
			while (!StringUtils.TextEquals(_textReader.Name, MINUTE))
			{
				_textReader.Read();
			}
			if (StringUtils.TextEquals(_textReader.Name, MINUTE))
			{
				_textReader.Read();
				output += 60f * float.Parse(_textReader.Value);
				while (!StringUtils.TextEquals(_textReader.Name, SECOND))
				{
					_textReader.Read();
				}
				if (StringUtils.TextEquals(_textReader.Name, SECOND))
				{
					_textReader.Read();
					output += float.Parse(_textReader.Value);
					return true;
				}
			}
			return false;
		}

		private bool SearchDate(string elementName, out DateTime output)
		{
			output = DateTime.Now;
			if (StringUtils.TextEquals(_textReader.Name, elementName))
			{
				_textReader.Read();
				while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, DAY))
				{
					_textReader.Read();
				}
				if (StringUtils.TextEquals(_textReader.Name, DAY))
				{
					_textReader.Read();
					int day = int.Parse(_textReader.Value);
					if (day > 0)
					{
						while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, MONTH))
						{
							_textReader.Read();
						}
						if (StringUtils.TextEquals(_textReader.Name, MONTH))
						{
							_textReader.Read();
							int month = int.Parse(_textReader.Value);
							if (month > 0)
							{
								while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, YEAR))
								{
									_textReader.Read();
								}
								if (StringUtils.TextEquals(_textReader.Name, YEAR))
								{
									_textReader.Read();
									int year = int.Parse(_textReader.Value);
									if (year > 0)
									{
										output = new DateTime(year, month, day);
										return true;
									}
								}
							}
						}
					}
				}
			}
			return false;
		}

		private bool SearchFullDateTime(string elementName, out DateTime output)
		{
			output = DateTime.Now;
			if (StringUtils.TextEquals(_textReader.Name, elementName))
			{
				_textReader.Read();
				while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, HOUR))
				{
					_textReader.Read();
				}
				if (StringUtils.TextEquals(_textReader.Name, HOUR))
				{
					_textReader.Read();
					int hour = int.Parse(_textReader.Value);
					while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, MINUTE))
					{
						_textReader.Read();
					}
					if (StringUtils.TextEquals(_textReader.Name, MINUTE))
					{
						_textReader.Read();
						int minute = int.Parse(_textReader.Value);
						while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, SECOND))
						{
							_textReader.Read();
						}
						if (StringUtils.TextEquals(_textReader.Name, SECOND))
						{
							_textReader.Read();
							int second = int.Parse(_textReader.Value);
							while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, DAY))
							{
								_textReader.Read();
							}
							if (StringUtils.TextEquals(_textReader.Name, DAY))
							{
								_textReader.Read();
								int day = int.Parse(_textReader.Value);
								while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, MONTH))
								{
									_textReader.Read();
								}
								if (StringUtils.TextEquals(_textReader.Name, MONTH))
								{
									_textReader.Read();
									int month = int.Parse(_textReader.Value);
									while (!StringUtils.TextEquals(_textReader.Name, elementName) && !StringUtils.TextEquals(_textReader.Name, YEAR))
									{
										_textReader.Read();
									}
									if (StringUtils.TextEquals(_textReader.Name, YEAR))
									{
										_textReader.Read();
										output = new DateTime(int.Parse(_textReader.Value), month, day, hour, minute, second);
										return true;
									}
								}
							}
						}
					}
				}
			}
			return false;
		}

		private static float GetWeight(string val, string units)
		{
			float weightKg = 0f;
			if (float.TryParse(val, out var parsedWeight))
			{
				weightKg = ((!units.ToUpper().Equals("KILOGRAMS")) ? (parsedWeight / 2.2046225f) : parsedWeight);
			}
			return weightKg;
		}

		private static float GetHeight(string val, string units)
		{
			float heightCm = 0f;
			if (float.TryParse(val, out var parsedHeight))
			{
				if (units.ToUpper().Equals("CENTIMETERS"))
				{
					heightCm = parsedHeight;
				}
				else if (units.ToUpper().Equals("INCHES"))
				{
					heightCm = (float)((double)parsedHeight * 2.54);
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
