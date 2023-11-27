using System;
using System.IO;
using System.Xml;
using CommonUtils;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	// Token: 0x02000036 RID: 54
	 class BiomedicalMetaDataParser : TestMetaDataParser
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0001F12A File Offset: 0x0001D32A
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0001F132 File Offset: 0x0001D332
		public float EnergyFactor { get; set; }

		// Token: 0x06000312 RID: 786 RVA: 0x0001F13C File Offset: 0x0001D33C
		public BiomedicalMetaDataParser(string xmlFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo) : base(xmlFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Biomedical;
			testInfo.TestDevice = base.Type.ToString();
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0001F178 File Offset: 0x0001D378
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
				bool gotStartDate = false;
				bool gotEndDate = false;
				bool gotStressMarkers = false;
				bool gotGender = false;
				bool gotID = false;
				bool gotbirthDate = false;
				bool gotName = false;
				bool gotHeight = false;
				bool gotWeight = false;
				bool gotProtocol = false;
				while (this._textReader.Read() && !this._textReader.EOF)
				{
					this._textReader.MoveToElement();
					if (StringUtils.TextEquals(this._textReader.Name, "component"))
					{
						XmlNodeType nodeType = this._textReader.NodeType;
						while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "component"))
						{
							this._textReader.Read();
							nodeType = this._textReader.NodeType;
							if (StringUtils.TextEquals(this._textReader.Name, "low") && !gotStartDate)
							{
								string startTimeString = this._textReader.GetAttribute("value");
								DateTime startTime = new DateTime(int.Parse(startTimeString.Substring(0, 4)), int.Parse(startTimeString.Substring(4, 2)), int.Parse(startTimeString.Substring(6, 2)));
								TimeSpan ts = new TimeSpan(int.Parse(startTimeString.Substring(8, 2)), int.Parse(startTimeString.Substring(10, 2)), int.Parse(startTimeString.Substring(12, 2)));
								this._testInfo.StartTime = startTime.Date + ts;
								gotStartDate = true;
							}
							if (StringUtils.TextEquals(this._textReader.Name, "high") && !gotEndDate)
							{
								string endTimeString = this._textReader.GetAttribute("value");
								DateTime endTime = new DateTime(int.Parse(endTimeString.Substring(0, 4)), int.Parse(endTimeString.Substring(4, 2)), int.Parse(endTimeString.Substring(6, 2)));
								TimeSpan te = new TimeSpan(int.Parse(endTimeString.Substring(8, 2)), int.Parse(endTimeString.Substring(10, 2)), int.Parse(endTimeString.Substring(12, 2)));
								this._testInfo.EndTime = endTime.Date + te;
								gotEndDate = true;
							}
							if (StringUtils.TextEquals(this._textReader.Name, "exerciseTime") && !gotStressMarkers)
							{
								string[] stressMarkers = this._textReader.GetAttribute("value").Split(new char[]
								{
									' '
								});
								this._testInfo.StartStress = int.Parse(stressMarkers[0]);
								this._testInfo.StartRecovery = int.Parse(stressMarkers[1]);
								gotStressMarkers = true;
							}
							if (StringUtils.TextEquals(this._textReader.Name, "manufacturerModelName") && nodeType != XmlNodeType.EndElement)
							{
								this._textReader.Read();
								this._testInfo.TestDevice = this._textReader.Value;
							}
						}
					}
					if (StringUtils.TextEquals(this._textReader.Name, "timepointEvent"))
					{
						XmlNodeType nodeType2 = this._textReader.NodeType;
						while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "timepointEvent"))
						{
							this._textReader.Read();
							nodeType2 = this._textReader.NodeType;
							if (StringUtils.TextEquals(this._textReader.Name, "subject") && !gotStartDate)
							{
								while (nodeType2 != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "subject"))
								{
									this._textReader.Read();
									nodeType2 = this._textReader.NodeType;
									if (StringUtils.TextEquals(this._textReader.Name, "id") && !gotID)
									{
										this._patientInfo.Id = this._textReader.GetAttribute("extension");
										gotID = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "name") && !gotName)
									{
										this._textReader.Read();
										this._patientInfo.FirstName = this._textReader.Value;
										gotName = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "administrativeGenderCode") && !gotGender)
									{
										if (StringUtils.TextEquals(this._textReader.GetAttribute("code"), "F"))
										{
											this._patientInfo.IsMale = false;
											gotGender = true;
										}
										else
										{
											this._patientInfo.IsMale = true;
											gotGender = true;
										}
									}
									if (StringUtils.TextEquals(this._textReader.Name, "birthTime") && !gotbirthDate)
									{
										string bDayString = this._textReader.GetAttribute("value");
										DateTime bDayDate = new DateTime(int.Parse(bDayString.Substring(0, 4)), int.Parse(bDayString.Substring(4, 2)), int.Parse(bDayString.Substring(6, 2)));
										this._patientInfo.BirthDate = bDayDate.Date;
										gotbirthDate = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "height") && !gotHeight)
									{
										string heightString = this._textReader.GetAttribute("value");
										this._patientInfo.Height = float.Parse(heightString);
										gotHeight = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "weight") && !gotWeight)
									{
										string weightString = this._textReader.GetAttribute("value");
										this._patientInfo.Weight = float.Parse(weightString);
										gotWeight = true;
									}
									if (StringUtils.TextEquals(this._textReader.Name, "protocol") && !gotProtocol)
									{
										this._testInfo.Protocol = this._textReader.GetAttribute("value");
										gotProtocol = true;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception e)
			{
				BiomedicalMetaDataParser._log.Error(e);
				parsedOk = false;
			}
			return parsedOk;
		}

		// Token: 0x040001EF RID: 495
		private static readonly ILog _log = LogManager.GetLogger(typeof(BeecardiaMetaDataParser));
	}
}
