using System;
using System.IO;
using System.Xml;
using CommonUtils;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	// Token: 0x02000037 RID: 55
	 class EdanMetaDataParser : TestMetaDataParser
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0001F7C6 File Offset: 0x0001D9C6
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0001F7CE File Offset: 0x0001D9CE
		public float EnergyFactor { get; set; }

		// Token: 0x06000317 RID: 791 RVA: 0x0001F7D8 File Offset: 0x0001D9D8
		public EdanMetaDataParser(string xmlFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo) : base(xmlFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Edan;
			testInfo.TestDevice = base.Type.ToString();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001F814 File Offset: 0x0001DA14
		public override bool Parse(bool isSavedTest)
		{
			this._testInfo.TestDevice = base.Type.ToString();
			DateTime creation = File.GetCreationTime(base.MetaDataFilename);
			this._testInfo.StartTime = creation;
			this._testInfo.TestType = "Stress";
			bool parsedOk = true;
			try
			{
				this._textReader = new XmlTextReader(base.MetaDataFilename);
				this._textReader.WhitespaceHandling = WhitespaceHandling.None;
				this._textReader.Read();
				bool gotID = false;
				bool gotName = false;
				bool gotbirthDate = false;
				bool gotGender = false;
				bool gotStartDate = false;
				bool gotEndDate = false;
				bool gotAge = false;
				bool gotHeight = false;
				bool gotWeight = false;
				bool gotExerciseTime = false;
				int[] exerciseTimes = null;
				int age = 0;
				this._testInfo.Protocol = "BRUCE";
				while (this._textReader.Read() && !this._textReader.EOF)
				{
					this._textReader.MoveToElement();
					if (StringUtils.TextEquals(this._textReader.Name, "id") & !gotID)
					{
						this._patientInfo.Id = this._textReader.GetAttribute("extension");
						gotID = true;
					}
					if (StringUtils.TextEquals(this._textReader.Name, "componentOf"))
					{
						XmlNodeType nodeType = this._textReader.NodeType;
						while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "componentOf"))
						{
							this._textReader.Read();
							nodeType = this._textReader.NodeType;
							if (StringUtils.TextEquals(this._textReader.Name, "subjectDemographicPerson"))
							{
								if (gotName && gotbirthDate)
								{
									if (gotGender)
									{
										goto IL_3C9;
									}
								}
								while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "subjectDemographicPerson"))
								{
									this._textReader.Read();
									nodeType = this._textReader.NodeType;
									if (StringUtils.TextEquals(this._textReader.Name, "name") && !gotName)
									{
										this._textReader.Read();
										this._patientInfo.FirstName = this._textReader.Value;
										gotName = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "birthTime") && !gotbirthDate)
									{
										string birthDateString = this._textReader.GetAttribute("value");
										if (birthDateString != null && birthDateString.Length == 14)
										{
											DateTime birthDate = new DateTime(int.Parse(birthDateString.Substring(0, 4)), int.Parse(birthDateString.Substring(4, 2)), int.Parse(birthDateString.Substring(6, 2)));
											TimeSpan ts = new TimeSpan(int.Parse(birthDateString.Substring(8, 2)), int.Parse(birthDateString.Substring(10, 2)), int.Parse(birthDateString.Substring(12, 2)));
											this._patientInfo.BirthDate = birthDate + ts;
										}
										gotbirthDate = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "age") && !gotAge)
									{
										if (!int.TryParse(this._textReader.GetAttribute("value"), out age))
										{
											float agef;
											if (float.TryParse(this._textReader.GetAttribute("value"), out agef))
											{
												age = (int)agef;
												gotAge = true;
											}
										}
										else
										{
											gotAge = true;
										}
									}
									if (StringUtils.TextEquals(this._textReader.Name, "weight") && !gotWeight)
									{
										int weight;
										int.TryParse(this._textReader.GetAttribute("value"), out weight);
										this._patientInfo.Weight = (float)weight;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "height") && !gotHeight)
									{
										int height;
										int.TryParse(this._textReader.GetAttribute("value"), out height);
										this._patientInfo.Height = (float)height;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "administrativeGenderCode") && !gotGender)
									{
										this._patientInfo.IsMale = (this._textReader.GetAttribute("code") == "M");
										gotGender = true;
									}
								}
							}
							IL_3C9:
							if (StringUtils.TextEquals(this._textReader.Name, "activityTime"))
							{
								if (gotStartDate)
								{
									if (gotEndDate)
									{
										continue;
									}
								}
								while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "activityTime"))
								{
									this._textReader.Read();
									nodeType = this._textReader.NodeType;
									if (StringUtils.TextEquals(this._textReader.Name, "low") && !gotStartDate)
									{
										string startDateString = this._textReader.GetAttribute("value");
										if (startDateString != null && startDateString.Length == 14)
										{
											DateTime startDate = new DateTime(int.Parse(startDateString.Substring(0, 4)), int.Parse(startDateString.Substring(4, 2)), int.Parse(startDateString.Substring(6, 2)));
											TimeSpan ts2 = new TimeSpan(int.Parse(startDateString.Substring(8, 2)), int.Parse(startDateString.Substring(10, 2)), int.Parse(startDateString.Substring(12, 2)));
											this._testInfo.StartTime = startDate + ts2;
										}
										gotStartDate = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "high") && !gotEndDate)
									{
										string endDateString = this._textReader.GetAttribute("value");
										if (endDateString != null && endDateString.Length == 14)
										{
											DateTime endDate = new DateTime(int.Parse(endDateString.Substring(0, 4)), int.Parse(endDateString.Substring(4, 2)), int.Parse(endDateString.Substring(6, 2)));
											TimeSpan ts3 = new TimeSpan(int.Parse(endDateString.Substring(8, 2)), int.Parse(endDateString.Substring(10, 2)), int.Parse(endDateString.Substring(12, 2)));
											this._testInfo.EndTime = endDate + ts3;
										}
										gotEndDate = true;
									}
								}
							}
						}
					}
					if (StringUtils.TextEquals(this._textReader.Name, "component"))
					{
						XmlNodeType nodeType2 = this._textReader.NodeType;
						while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "component"))
						{
							this._textReader.Read();
							nodeType2 = this._textReader.NodeType;
							if (StringUtils.TextEquals(this._textReader.Name, "series") && !gotExerciseTime)
							{
								while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "series"))
								{
									this._textReader.Read();
									nodeType2 = this._textReader.NodeType;
									if (StringUtils.TextEquals(this._textReader.Name, "effectiveTime") && !gotExerciseTime)
									{
										while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "effectiveTime"))
										{
											this._textReader.Read();
											nodeType2 = this._textReader.NodeType;
											if (StringUtils.TextEquals(this._textReader.Name, "exerciseTime") && !gotExerciseTime)
											{
												string effectiveTime = this._textReader.GetAttribute("value");
												if (effectiveTime != null && effectiveTime.Trim().IndexOf(" ") > 0)
												{
													string[] timesStrings = effectiveTime.Trim().Split(new char[]
													{
														' '
													});
													int startTime;
													int endTime;
													if (timesStrings.Length > 1 && int.TryParse(timesStrings[0], out startTime) && int.TryParse(timesStrings[1], out endTime))
													{
														exerciseTimes = new int[]
														{
															startTime,
															endTime
														};
													}
												}
												gotExerciseTime = true;
											}
										}
									}
								}
							}
						}
					}
				}
				if (gotAge && age > 0)
				{
					this._patientInfo.BirthDate = this._testInfo.StartTime.AddYears(age * -1);
				}
				if (gotExerciseTime && exerciseTimes != null && exerciseTimes.Length > 1)
				{
					this._testInfo.StartStress = exerciseTimes[0];
					this._testInfo.StartRecovery = exerciseTimes[1];
				}
				else
				{
					this._testInfo.StartStress = 0;
					this._testInfo.StartRecovery = (int)(this._testInfo.EndTime - this._testInfo.StartTime).TotalSeconds;
				}
			}
			catch (Exception e)
			{
				EdanMetaDataParser._log.Error(e);
				parsedOk = false;
			}
			return parsedOk;
		}

		// Token: 0x040001F1 RID: 497
		private static readonly ILog _log = LogManager.GetLogger(typeof(BeecardiaMetaDataParser));
	}
}
