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
			if (DAQInterface.Edan.EdanDatFile.FindDatFile(base.MetaDataFilename) != null)
			{
				return ParseDatCompanion();
			}
			DateTime creationTime = File.GetCreationTime(base.MetaDataFilename);
			_testInfo.StartTime = creationTime;
			_testInfo.TestType = "Stress";
			bool parseSucceeded = true;
			try
			{
				OpenXmlReader();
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
				_testInfo.Protocol = GetProtocolName();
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
				if (exerciseTimeParsed && exerciseTimes != null && exerciseTimes.Length > 1)
				{
					_testInfo.StartStress = exerciseTimes[0];
					_testInfo.StartRecovery = exerciseTimes[1];
				}
				else
				{
					_testInfo.StartStress = 0;
					_testInfo.StartRecovery = (int)(_testInfo.EndTime - _testInfo.StartTime).TotalSeconds;
				}
				// Edan writes exerciseTime value="0 0" (or no exerciseTime at all) for a resting
				// recording. Label it Rest the way the Rest analyzer's EdanMetaData does, so the
				// stress analyzer's saved-test list leaves rest recordings to the rest analyzer.
				if (_testInfo.StartStress <= 0)
				{
					_testInfo.TestType = "Rest";
				}
				// The outpatient (门诊号) / inpatient (住院号) numbers, hospital name (医院名称) and
				// requesting department (申请科室) are not in the Edan XML; the print plugin looks
				// them up in the ENS database and hands them to TestManager (SetExamInfo).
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

		// Edan's own recording: the small <root> XML beside the encrypted <name>.dat (the samples,
		// DAQInterface.Edan.EdanDatFile). The test is filled in as the HL7 aECG export of the same
		// recording would fill it (the samples are identical):
		//   id         "1.<PatientID>.<yyyyMMdd>.<HHmmss>" of ExamDateTime, as the export's first id
		//   start/end  ExamDateTime, plus SamplingPeriod / SamplingFreq seconds (the export's low/high)
		//   patient    Name, Sex, Age (birth date = start - age, as for the export), Stature, Weight
		//   phases     from the .dat (EdanDatFile.ReadExercisePhases), the export's exerciseTime;
		//              a recording without an exercise phase is labelled Rest, as above
		//   protocol   the .dat's protocol name (e.g. 女(30-70)), else the XML's ProjectName, else the
		//              PROTOCOL setting. Unlike an export, this recording names its protocol.
		private bool ParseDatCompanion()
		{
			bool parseSucceeded = true;
			try
			{
				DAQInterface.Edan.EdanDatFile.ExercisePhases phases = DAQInterface.Edan.EdanDatFile.ReadExercisePhases(DAQInterface.Edan.EdanDatFile.FindDatFile(base.MetaDataFilename));
				XmlDocument doc = new XmlDocument();
				doc.XmlResolver = null;
				using (FileStream stream = new FileStream(base.MetaDataFilename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					doc.Load(stream);
				}
				DateTime startTime;
				if (!DateTime.TryParseExact(DatText(doc, "/root/ExamInfo/ExamDateTime"), "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startTime))
				{
					startTime = File.GetCreationTime(base.MetaDataFilename);
					_log.Warn("No ExamDateTime in " + base.MetaDataFilename + "; using the file time");
				}
				int durationSeconds = 0;
				int samplingPeriod;
				int samplingFreq;
				if (int.TryParse(DatText(doc, "/root/Waveform/SamplingPeriod"), out samplingPeriod) && int.TryParse(DatText(doc, "/root/Waveform/SamplingFreq"), out samplingFreq) && samplingFreq > 0)
				{
					durationSeconds = samplingPeriod / samplingFreq;
				}
				_patientInfo.Id = "1." + DatText(doc, "/root/PatientInfo/PatientID") + "." + startTime.ToString("yyyyMMdd") + "." + startTime.ToString("HHmmss");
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
				_testInfo.StartTime = startTime;
				_testInfo.EndTime = startTime.AddSeconds(durationSeconds);
				string protocol = (phases != null) ? phases.Protocol : string.Empty;
				if (string.IsNullOrEmpty(protocol))
				{
					protocol = DatText(doc, "/root/ParsingInfo/Stress/ProjectName");
				}
				_testInfo.Protocol = (protocol.Length > 0) ? protocol : GetProtocolName();
				if (phases != null && phases.StressOnsetSeconds > 0)
				{
					_testInfo.TestType = "Stress";
					_testInfo.StartStress = phases.StressOnsetSeconds;
					_testInfo.StartRecovery = phases.RecoveryStartSeconds;
					_log.Info("Edan .dat recording " + base.MetaDataFilename + ": exercise " + phases);
				}
				else
				{
					_testInfo.TestType = "Rest";
					_testInfo.StartStress = 0;
					_testInfo.StartRecovery = durationSeconds;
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

		private static string DatText(XmlDocument doc, string xpath)
		{
			XmlNode node = doc.SelectSingleNode(xpath);
			return (node == null) ? string.Empty : node.InnerText.Trim();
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
