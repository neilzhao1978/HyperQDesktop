using System;
using System.IO;
using System.Xml;
using CommonUtils;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysisRest
{
	// Parser for Edan FDA-XML (HL7 aECG) test files, ported from the Stress
	// analyzer's EdanMetaDataParser and adapted to this analyzer's semantics:
	// the same single XML file carries both the patient metadata and the
	// waveform data (read by DAQInterface.Edan.EdanECGInterface). Like the
	// Schiller path in TestMetaData, a recording that contains an exercise
	// phase is analyzed from REST_TIME seconds before the stress onset.
	internal class EdanMetaData
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EdanMetaData));

		private static readonly int REST_TIME = 150;

		private FileStream _xmlStream;

		private XmlTextReader _textReader;

		private readonly string _filePath;

		private AnalysisTestInfo _testInfo;

		private PatientInfo _patientInfo;

		private ClinicInfo _clinicInfo;

		private int _startTimeInFile;

		public int StartTimeInFile => _startTimeInFile;

		public EdanMetaData(string filePath, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			_filePath = filePath;
			_testInfo = testInfo;
			_patientInfo = patientInfo;
			_clinicInfo = clinicInfo;
		}

		// An Edan test file is an HL7 aECG document with an AnnotatedECG root;
		// Schiller patient files have a different root element.
		public static bool IsEdanFile(string filePath)
		{
			// Edan's own recording: <name>.xml (root element <root>) with the samples in <name>.dat.
			if (IsEdanDatRecording(filePath))
			{
				return true;
			}
			try
			{
				using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (XmlTextReader reader = new XmlTextReader(stream))
				{
					reader.WhitespaceHandling = WhitespaceHandling.None;
					while (reader.Read())
					{
						if (reader.NodeType == XmlNodeType.Element)
						{
							return StringUtils.TextEquals(reader.Name, "AnnotatedECG");
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return false;
		}

		// The XML Edan writes beside its encrypted .dat recording (DAQInterface.Edan.EdanDatFile).
		public static bool IsEdanDatRecording(string filePath)
		{
			return DAQInterface.Edan.EdanDatFile.FindDatFile(filePath) != null;
		}

		public bool Parse()
		{
			if (IsEdanDatRecording(_filePath))
			{
				return ParseDatCompanion();
			}
			_testInfo.StartTime = System.IO.File.GetCreationTime(_filePath);
			_testInfo.TestType = "Rest";
			bool parseSucceeded = true;
			try
			{
				_xmlStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				_textReader = new XmlTextReader(_filePath, _xmlStream);
				_textReader.WhitespaceHandling = WhitespaceHandling.None;
				_textReader.Read();
				bool idParsed = false;
				bool nameParsed = false;
				bool birthDateParsed = false;
				bool genderParsed = false;
				bool startTimeParsed = false;
				bool endTimeParsed = false;
				bool ageParsed = false;
				bool heightParsed = false;
				bool weightParsed = false;
				bool exerciseTimeParsed = false;
				int[] exerciseTimes = null;
				int ageYears = 0;
				while (_textReader.Read() && !_textReader.EOF)
				{
					_textReader.MoveToElement();
					if (StringUtils.TextEquals(_textReader.Name, "id") && !idParsed)
					{
						_patientInfo.Id = _textReader.GetAttribute("extension");
						if (_patientInfo.Id.Length == 0)
						{
							_patientInfo.Id = _textReader.GetAttribute("root");
						}
						idParsed = true;
					}
					if (StringUtils.TextEquals(_textReader.Name, "componentOf"))
					{
						XmlNodeType nodeType = _textReader.NodeType;
						while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "componentOf"))
						{
							_textReader.Read();
							nodeType = _textReader.NodeType;
							if (StringUtils.TextEquals(_textReader.Name, "subjectDemographicPerson") && (!(nameParsed && birthDateParsed) || !genderParsed))
							{
								while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "subjectDemographicPerson"))
								{
									_textReader.Read();
									nodeType = _textReader.NodeType;
									if (StringUtils.TextEquals(_textReader.Name, "name") && !nameParsed)
									{
										_textReader.Read();
										_patientInfo.FirstName = _textReader.Value;
										nameParsed = true;
									}
									if (StringUtils.TextEquals(_textReader.Name, "birthTime") && !birthDateParsed)
									{
										string birthTimeValue = _textReader.GetAttribute("value");
										if (birthTimeValue != null && birthTimeValue.Length == 14)
										{
											DateTime birthDate = new DateTime(int.Parse(birthTimeValue.Substring(0, 4)), int.Parse(birthTimeValue.Substring(4, 2)), int.Parse(birthTimeValue.Substring(6, 2)));
											TimeSpan birthTimeOfDay = new TimeSpan(int.Parse(birthTimeValue.Substring(8, 2)), int.Parse(birthTimeValue.Substring(10, 2)), int.Parse(birthTimeValue.Substring(12, 2)));
											_patientInfo.BirthDate = birthDate + birthTimeOfDay;
										}
										birthDateParsed = true;
									}
									if (StringUtils.TextEquals(_textReader.Name, "age") && !ageParsed)
									{
										if (!int.TryParse(_textReader.GetAttribute("value"), out ageYears))
										{
											if (float.TryParse(_textReader.GetAttribute("value"), out var ageFloat))
											{
												ageYears = (int)ageFloat;
												ageParsed = true;
											}
										}
										else
										{
											ageParsed = true;
										}
									}
									if (StringUtils.TextEquals(_textReader.Name, "weight") && !weightParsed)
									{
										int.TryParse(_textReader.GetAttribute("value"), out var weightValue);
										_patientInfo.Weight = weightValue;
									}
									if (StringUtils.TextEquals(_textReader.Name, "height") && !heightParsed)
									{
										int.TryParse(_textReader.GetAttribute("value"), out var heightValue);
										_patientInfo.Height = heightValue;
									}
									if (StringUtils.TextEquals(_textReader.Name, "administrativeGenderCode") && !genderParsed)
									{
										_patientInfo.IsMale = _textReader.GetAttribute("code") == "M";
										genderParsed = true;
									}
								}
							}
							if (!StringUtils.TextEquals(_textReader.Name, "activityTime") || (startTimeParsed && endTimeParsed))
							{
								continue;
							}
							while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "activityTime"))
							{
								_textReader.Read();
								nodeType = _textReader.NodeType;
								if (StringUtils.TextEquals(_textReader.Name, "low") && !startTimeParsed)
								{
									string lowTimeValue = _textReader.GetAttribute("value");
									if (lowTimeValue != null && lowTimeValue.Length == 14)
									{
										DateTime startDate = new DateTime(int.Parse(lowTimeValue.Substring(0, 4)), int.Parse(lowTimeValue.Substring(4, 2)), int.Parse(lowTimeValue.Substring(6, 2)));
										TimeSpan startTimeOfDay = new TimeSpan(int.Parse(lowTimeValue.Substring(8, 2)), int.Parse(lowTimeValue.Substring(10, 2)), int.Parse(lowTimeValue.Substring(12, 2)));
										_testInfo.StartTime = startDate + startTimeOfDay;
									}
									startTimeParsed = true;
								}
								if (StringUtils.TextEquals(_textReader.Name, "high") && !endTimeParsed)
								{
									string highTimeValue = _textReader.GetAttribute("value");
									if (highTimeValue != null && highTimeValue.Length == 14)
									{
										DateTime endDate = new DateTime(int.Parse(highTimeValue.Substring(0, 4)), int.Parse(highTimeValue.Substring(4, 2)), int.Parse(highTimeValue.Substring(6, 2)));
										TimeSpan endTimeOfDay = new TimeSpan(int.Parse(highTimeValue.Substring(8, 2)), int.Parse(highTimeValue.Substring(10, 2)), int.Parse(highTimeValue.Substring(12, 2)));
										_testInfo.EndTime = endDate + endTimeOfDay;
									}
									endTimeParsed = true;
								}
							}
						}
					}
					if (!StringUtils.TextEquals(_textReader.Name, "component"))
					{
						continue;
					}
					XmlNodeType componentNodeType = _textReader.NodeType;
					while (componentNodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "component"))
					{
						_textReader.Read();
						componentNodeType = _textReader.NodeType;
						if (!StringUtils.TextEquals(_textReader.Name, "series") || exerciseTimeParsed)
						{
							continue;
						}
						while (componentNodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "series"))
						{
							_textReader.Read();
							componentNodeType = _textReader.NodeType;
							if (!StringUtils.TextEquals(_textReader.Name, "effectiveTime") || exerciseTimeParsed)
							{
								continue;
							}
							while (componentNodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "effectiveTime"))
							{
								_textReader.Read();
								componentNodeType = _textReader.NodeType;
								if (!StringUtils.TextEquals(_textReader.Name, "exerciseTime") || exerciseTimeParsed)
								{
									continue;
								}
								string exerciseTimeValue = _textReader.GetAttribute("value");
								if (exerciseTimeValue != null && exerciseTimeValue.Trim().IndexOf(" ") > 0)
								{
									string[] exerciseTimeParts = exerciseTimeValue.Trim().Split(' ');
									if (exerciseTimeParts.Length > 1 && int.TryParse(exerciseTimeParts[0], out var stressStartSec) && int.TryParse(exerciseTimeParts[1], out var recoveryStartSec))
									{
										exerciseTimes = new int[2] { stressStartSec, recoveryStartSec };
									}
								}
								exerciseTimeParsed = true;
							}
						}
					}
				}
				if (ageParsed && ageYears > 0)
				{
					_patientInfo.BirthDate = _testInfo.StartTime.AddYears(ageYears * -1);
				}
				// Rest recordings may carry exerciseTime value="0 0" -- a stress
				// onset of 0 means there is no exercise phase in the file.
				if (exerciseTimeParsed && exerciseTimes != null && exerciseTimes.Length > 1 && exerciseTimes[0] > 0)
				{
					// Exercise recording: analyze the resting window that starts
					// REST_TIME seconds before the stress onset, mirroring
					// TestMetaData.ParseTestData for Schiller files.
					_testInfo.TestType = "Stress";
					_testInfo.StartStress = exerciseTimes[0];
					_testInfo.StartRecovery = exerciseTimes[1];
					_startTimeInFile = _testInfo.StartStress - REST_TIME;
					_startTimeInFile = Math.Max(0, _startTimeInFile);
					_testInfo.StartTime = _testInfo.StartTime.AddSeconds(_startTimeInFile);
					_testInfo.StartStress -= _startTimeInFile;
					_testInfo.StartRecovery -= _startTimeInFile;
				}
				else
				{
					_startTimeInFile = 0;
					_testInfo.StartStress = 0;
					_testInfo.StartRecovery = (int)(_testInfo.EndTime - _testInfo.StartTime).TotalSeconds;
				}
				_testInfo.Created = _testInfo.StartTime;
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
					_textReader = null;
				}
				if (_xmlStream != null)
				{
					_xmlStream.Dispose();
					_xmlStream = null;
				}
			}
			return parseSucceeded;
		}

		// The <root> XML of an Edan .dat recording, filled in so the test matches what the HL7 aECG
		// export of the same recording gives (the samples are identical, see EdanDatFile):
		//   id         "1.<PatientID>.<yyyyMMdd>.<HHmmss>" of ExamDateTime, as the export's first id
		//              (EnsExamKey and the Edan id checks read the exam time from it)
		//   start/end  ExamDateTime, plus SamplingPeriod / SamplingFreq seconds (the export's low/high)
		//   patient    Name, Sex, Age (birth date = start - age, as for the export), Stature, Weight
		//   phases     a stress recording's exercise phases come from the .dat (EdanDatFile.ReadExercisePhases)
		//              and are used like the export's exerciseTime
		private bool ParseDatCompanion()
		{
			try
			{
				XmlDocument doc = new XmlDocument();
				doc.XmlResolver = null;
				using (FileStream stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					doc.Load(stream);
				}
				DAQInterface.Edan.EdanDatFile.ExercisePhases phases = DAQInterface.Edan.EdanDatFile.ReadExercisePhases(DAQInterface.Edan.EdanDatFile.FindDatFile(_filePath));
				DateTime startTime;
				if (!DateTime.TryParseExact(DatText(doc, "/root/ExamInfo/ExamDateTime"), "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startTime))
				{
					startTime = System.IO.File.GetCreationTime(_filePath);
					_log.Warn("No ExamDateTime in " + _filePath + "; using the file time");
				}
				int durationSeconds = 0;
				int samplingPeriod;
				int samplingFreq;
				if (int.TryParse(DatText(doc, "/root/Waveform/SamplingPeriod"), out samplingPeriod) && int.TryParse(DatText(doc, "/root/Waveform/SamplingFreq"), out samplingFreq) && samplingFreq > 0)
				{
					durationSeconds = samplingPeriod / samplingFreq;
				}
				string patientId = DatText(doc, "/root/PatientInfo/PatientID");
				_patientInfo.Id = "1." + patientId + "." + startTime.ToString("yyyyMMdd") + "." + startTime.ToString("HHmmss");
				_patientInfo.FirstName = DatText(doc, "/root/PatientInfo/Name");
				_patientInfo.IsMale = DatText(doc, "/root/PatientInfo/Sex") == "M";
				int height;
				if (int.TryParse(DatText(doc, "/root/ExamInfo/Stature"), out height))
				{
					_patientInfo.Height = height;
				}
				int weight;
				if (int.TryParse(DatText(doc, "/root/ExamInfo/Weight"), out weight))
				{
					_patientInfo.Weight = weight;
				}
				int ageYears;
				string ageUnit = DatText(doc, "/root/ExamInfo/AgeUnit");
				if (int.TryParse(DatText(doc, "/root/ExamInfo/Age"), out ageYears) && ageYears > 0 && (ageUnit.Length == 0 || ageUnit == "Y"))
				{
					_patientInfo.BirthDate = startTime.AddYears(ageYears * -1);
				}
				else
				{
					DateTime birthDate;
					if (DateTime.TryParse(DatText(doc, "/root/PatientInfo/BirthDate"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out birthDate))
					{
						_patientInfo.BirthDate = birthDate;
					}
				}
				_testInfo.TestType = "Rest";
				_testInfo.StartTime = startTime;
				_testInfo.EndTime = startTime.AddSeconds(durationSeconds);
				if (phases != null && phases.StressOnsetSeconds > 0)
				{
					// As Parse does for an export with a stress onset: the resting window before it.
					_testInfo.TestType = "Stress";
					_testInfo.StartStress = phases.StressOnsetSeconds;
					_testInfo.StartRecovery = phases.RecoveryStartSeconds;
					_startTimeInFile = _testInfo.StartStress - REST_TIME;
					_startTimeInFile = Math.Max(0, _startTimeInFile);
					_testInfo.StartTime = _testInfo.StartTime.AddSeconds(_startTimeInFile);
					_testInfo.StartStress -= _startTimeInFile;
					_testInfo.StartRecovery -= _startTimeInFile;
				}
				else
				{
					_startTimeInFile = 0;
					_testInfo.StartStress = 0;
					_testInfo.StartRecovery = durationSeconds;
				}
				_testInfo.Created = _testInfo.StartTime;
				return true;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				return false;
			}
		}

		private static string DatText(XmlDocument doc, string xpath)
		{
			XmlNode node = doc.SelectSingleNode(xpath);
			return (node == null) ? string.Empty : node.InnerText.Trim();
		}
	}
}
