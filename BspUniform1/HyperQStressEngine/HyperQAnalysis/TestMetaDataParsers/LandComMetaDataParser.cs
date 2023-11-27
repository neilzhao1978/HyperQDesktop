using System;
using System.IO;
using System.Text;
using System.Xml;
using CommonUtils;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	// Token: 0x02000039 RID: 57
	 class LandComMetaDataParser : TestMetaDataParser
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00020E97 File Offset: 0x0001F097
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00020E9F File Offset: 0x0001F09F
		private LandComMetaDataParser.LandComXmlVersion XmlVersion { get; set; }

		// Token: 0x06000327 RID: 807 RVA: 0x00020EA8 File Offset: 0x0001F0A8
		public LandComMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo) : base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.LandCom;
			testInfo.TestDevice = base.Type.ToString();
			this.XmlVersion = (LandComMetaDataParser.LandComXmlVersion)Enum.Parse(typeof(LandComMetaDataParser.LandComXmlVersion), XmlHelper.GetRootElement(base.MetaDataFilename));
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00020F08 File Offset: 0x0001F108
		public override bool Parse(bool isSavedTest)
		{
			this._testInfo.TestType = "Stress";
			this._testInfo.TestDevice = "LandCom";
			DateTime creation = File.GetCreationTime(base.MetaDataFilename);
			this._testInfo.StartTime = creation;
			this._textReader = new XmlTextReader(base.MetaDataFilename);
			this._textReader.WhitespaceHandling = WhitespaceHandling.None;
			XmlNodeType nodeType = this._textReader.NodeType;
			base.EcgDataFile = base.MetaDataFilename.Substring(0, base.MetaDataFilename.Length - 3) + "ecg";
			bool parsedOk = true;
			try
			{
				this.ParsePatfile();
				if (this.XmlVersion == LandComMetaDataParser.LandComXmlVersion.EcgResults)
				{
					this._textReader.Read();
					while (this._textReader.Read())
					{
						if (this._textReader.EOF)
						{
							break;
						}
						nodeType = this._textReader.NodeType;
						if (StringUtils.TextEquals(this._textReader.Name, "Stages") && nodeType != XmlNodeType.EndElement)
						{
							this.ParseStages();
						}
						if (StringUtils.TextEquals(this._textReader.Name, "SchemesName") && nodeType != XmlNodeType.EndElement)
						{
							this._textReader.Read();
							this._testInfo.Protocol = this._textReader.Value;
						}
						if (StringUtils.TextEquals(this._textReader.Name, "EcgBoxType") && nodeType != XmlNodeType.EndElement)
						{
							this._textReader.Read();
							this._testInfo.TestDevice = this._textReader.Value;
						}
					}
				}
				else
				{
					while (this._textReader.Read() && !this._textReader.EOF)
					{
						if (StringUtils.TextEquals(this._textReader.Name, "RPT"))
						{
							this.ParseStages();
						}
					}
				}
			}
			catch (Exception e)
			{
				LandComMetaDataParser._log.Error(e);
				parsedOk = false;
			}
			finally
			{
				if (this._textReader != null)
				{
					this._textReader.Close();
				}
			}
			return parsedOk;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00021120 File Offset: 0x0001F320
		private void ParsePatfile()
		{
			string xmlPath = this._textReader.BaseURI;
			string prefix = "file:///";
			string suffix = ".xml";
			int IndStart = xmlPath.IndexOf(prefix) + prefix.Length;
			string path = xmlPath.Substring(IndStart, xmlPath.Length - (suffix.Length + prefix.Length)) + ".pat";
			Encoding e = Encoding.GetEncoding(10008);
			string[] lines = File.ReadAllLines(path, e);
			for (int patInd = 0; patInd < lines.Length; patInd++)
			{
				if (lines[patInd].IndexOf("ID") != -1)
				{
					lines[patInd].IndexOf("ID");
					this._patientInfo.Id = lines[patInd].Substring("ID".Length + 1);
				}
				if (lines[patInd].IndexOf("PatientId") != -1)
				{
					lines[patInd].IndexOf("PatientId");
					this._patientInfo.Id = lines[patInd].Substring("PatientId".Length + 1);
				}
				if (lines[patInd].IndexOf("Name") != -1)
				{
					lines[patInd].IndexOf("Name");
					this._patientInfo.FirstName = lines[patInd].Substring("Name".Length + 1);
				}
				if (lines[patInd].IndexOf("PatientName") != -1)
				{
					lines[patInd].IndexOf("PatientName");
					this._patientInfo.FirstName = lines[patInd].Substring("PatientName".Length + 1);
				}
				if (lines[patInd].IndexOf("Sex") != -1)
				{
					lines[patInd].IndexOf("Sex");
					string sex = lines[patInd].Substring("Sex".Length + 1).ToLower();
					if (sex.Equals("male") || sex.Equals("男"))
					{
						this._patientInfo.IsMale = true;
					}
					else
					{
						this._patientInfo.IsMale = false;
					}
				}
				if (lines[patInd].IndexOf("PatientSex") != -1)
				{
					lines[patInd].IndexOf("PatientSex");
					string sex2 = lines[patInd].Substring("PatientSex".Length + 1).ToLower();
					if (sex2.Equals("male") || sex2.Equals("男"))
					{
						this._patientInfo.IsMale = true;
					}
					else
					{
						this._patientInfo.IsMale = false;
					}
				}
				if (lines[patInd].IndexOf("Height") != -1)
				{
					lines[patInd].IndexOf("Height");
					int height = 0;
					int.TryParse(lines[patInd].Substring("Height".Length + 1), out height);
					this._patientInfo.Height = (float)height;
				}
				if (lines[patInd].IndexOf("PatientHeight") != -1)
				{
					lines[patInd].IndexOf("PatientHeight");
					int height2 = 0;
					int.TryParse(lines[patInd].Substring("PatientHeight".Length + 1), out height2);
					this._patientInfo.Height = (float)height2;
				}
				if (lines[patInd].IndexOf("Weight") != -1)
				{
					lines[patInd].IndexOf("Weight");
					int weight = 0;
					int.TryParse(lines[patInd].Substring("Weight".Length + 1), out weight);
					this._patientInfo.Weight = (float)weight;
				}
				if (lines[patInd].IndexOf("PatientWeight") != -1)
				{
					lines[patInd].IndexOf("PatientWeight");
					int weight2 = 0;
					int.TryParse(lines[patInd].Substring("PatientWeight".Length + 1), out weight2);
					this._patientInfo.Weight = (float)weight2;
				}
				if (lines[patInd].IndexOf("Age") != -1)
				{
					lines[patInd].IndexOf("Age");
					int ageInt = 0;
					int.TryParse(lines[patInd].Substring("Age".Length + 1), out ageInt);
					this._patientInfo.BirthDate = this._testInfo.StartTime;
					this._patientInfo.BirthDate = this._patientInfo.BirthDate.AddYears(-ageInt);
				}
				if (lines[patInd].IndexOf("PatientBirthDate") != -1)
				{
					int[] times = new int[3];
					int kk = 0;
					lines[patInd].IndexOf("PatientBirthDate");
					string bdate = lines[patInd].Substring("PatientBirthDate".Length + 1);
					bdate.IndexOf("/");
					int startInd = 0;
					for (int ii = 0; ii < bdate.Length; ii++)
					{
						if (bdate[ii] == '/')
						{
							int.TryParse(bdate.Substring(startInd, ii - startInd), out times[kk]);
							startInd = ii + 1;
							kk++;
						}
					}
					int.TryParse(bdate.Substring(startInd, bdate.Length - startInd), out times[kk]);
					this._patientInfo.BirthDate = new DateTime(times[0], times[1], times[2]);
				}
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00021640 File Offset: 0x0001F840
		private void ParseStages()
		{
			float exerciseDuration = float.NaN;
			float restDuration = float.NaN;
			bool ExerciseStart = false;
			bool RecoveryStart = false;
			XmlNodeType nodeType = this._textReader.NodeType;
			if (this.XmlVersion == LandComMetaDataParser.LandComXmlVersion.EcgResults)
			{
				while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "Stages")) && (!StringUtils.TextEquals(this._textReader.Name, "Stages") || nodeType != XmlNodeType.EndElement))
				{
					if (this._textReader.EOF)
					{
						break;
					}
					this._textReader.Read();
					nodeType = this._textReader.NodeType;
					if (nodeType == XmlNodeType.Element && StringUtils.TextEquals(this._textReader.Name, "Event"))
					{
						while (!StringUtils.TextEquals(this._textReader.Name, "TotalSec"))
						{
							this._textReader.Read();
						}
						if (StringUtils.TextEquals(this._textReader.Name, "TotalSec"))
						{
							this._textReader.Read();
							float phaseDur = float.Parse(this._textReader.Value);
							this._testInfo.EndTime = this._testInfo.StartTime;
							this._testInfo.EndTime = this._testInfo.EndTime.AddSeconds((double)phaseDur);
							while (!StringUtils.TextEquals(this._textReader.Name, "phase"))
							{
								this._textReader.Read();
							}
							if (StringUtils.TextEquals(this._textReader.Name, "phase"))
							{
								this._textReader.Read();
								string phaseInitial = this._textReader.Value;
								if (phaseInitial.IndexOf("Stand") == -1)
								{
									if (phaseInitial.IndexOf("Exercise") != -1 && !ExerciseStart)
									{
										restDuration = phaseDur;
										ExerciseStart = true;
									}
									else if (phaseInitial.IndexOf("Recovery") != -1 && !RecoveryStart)
									{
										exerciseDuration = phaseDur;
										RecoveryStart = true;
									}
								}
							}
						}
					}
				}
			}
			else
			{
				while ((nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(this._textReader.Name, "RPT")) && (!StringUtils.TextEquals(this._textReader.Name, "RPT") || nodeType != XmlNodeType.EndElement) && !this._textReader.EOF)
				{
					this._textReader.Read();
					nodeType = this._textReader.NodeType;
					if (nodeType == XmlNodeType.Element && StringUtils.TextEquals(this._textReader.Name, "leadDataNum"))
					{
						while (!StringUtils.TextEquals(this._textReader.Name, "runtime"))
						{
							this._textReader.Read();
						}
						if (StringUtils.TextEquals(this._textReader.Name, "runtime"))
						{
							float phaseDur2 = 0f;
							this.SearchDuration(out phaseDur2);
							this._testInfo.EndTime = this._testInfo.StartTime;
							this._testInfo.EndTime = this._testInfo.EndTime.AddSeconds((double)phaseDur2);
							while (!StringUtils.TextEquals(this._textReader.Name, "phase"))
							{
								this._textReader.Read();
							}
							if (StringUtils.TextEquals(this._textReader.Name, "phase"))
							{
								this._textReader.Read();
								string phaseInitial2 = this._textReader.Value;
								if (!phaseInitial2[0].Equals('P'))
								{
									if (phaseInitial2[0].Equals('E') && !ExerciseStart)
									{
										restDuration = phaseDur2;
										ExerciseStart = true;
									}
									else if (phaseInitial2.IndexOf("Recovery") != -1 && !RecoveryStart)
									{
										exerciseDuration = phaseDur2;
										RecoveryStart = true;
									}
								}
							}
						}
					}
				}
			}
			this._testInfo.StartStress = (int)restDuration;
			this._testInfo.StartRecovery = (int)exerciseDuration;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000219FC File Offset: 0x0001FBFC
		private bool SearchDuration(out float output)
		{
			output = 0f;
			this._textReader.Read();
			string[] TimeElements = this._textReader.Value.Split(new char[]
			{
				':'
			});
			if (TimeElements.Length == 3)
			{
				float Hours = float.Parse(TimeElements[0]);
				float Minutes = float.Parse(TimeElements[1]);
				float Seconds = float.Parse(TimeElements[2]);
				output = (Hours * 60f + Minutes) * 60f + Seconds;
				return true;
			}
			return false;
		}

		// Token: 0x0400020D RID: 525
		private static readonly ILog _log = LogManager.GetLogger(typeof(LandComMetaDataParser));

		// Token: 0x0400020E RID: 526
		private const string LANDCOM_ECF_FILENAME_EXTENSION = "ecg";

		// Token: 0x04000210 RID: 528
		public const string ID = "ID";

		// Token: 0x04000211 RID: 529
		public const string NAME = "Name";

		// Token: 0x04000212 RID: 530
		public const string WEIGHT = "Weight";

		// Token: 0x04000213 RID: 531
		public const string HEIGHT = "Height";

		// Token: 0x04000214 RID: 532
		public const string AGE = "Age";

		// Token: 0x04000215 RID: 533
		public const string RPT = "RPT";

		// Token: 0x04000216 RID: 534
		public const string PHASE = "phase";

		// Token: 0x04000217 RID: 535
		public const string LEADDATANUM = "leadDataNum";

		// Token: 0x04000218 RID: 536
		public const string RUNTIME = "runtime";

		// Token: 0x04000219 RID: 537
		public const string SEX = "Sex";

		// Token: 0x0400021A RID: 538
		public const string PATIENTSEX = "PatientSex";

		// Token: 0x0400021B RID: 539
		public const string PATIENTID = "PatientId";

		// Token: 0x0400021C RID: 540
		public const string PATIENTNAME = "PatientName";

		// Token: 0x0400021D RID: 541
		public const string PATIENTHEIGHT = "PatientHeight";

		// Token: 0x0400021E RID: 542
		public const string PATIENTWEIGHT = "PatientWeight";

		// Token: 0x0400021F RID: 543
		public const string BIRTHDATE = "PatientBirthDate";

		// Token: 0x02000075 RID: 117
		private class XmlEcgResults
		{
			// Token: 0x04000366 RID: 870
			public const string STAGES = "Stages";

			// Token: 0x04000367 RID: 871
			public const string EVENT = "Event";

			// Token: 0x04000368 RID: 872
			public const string TOTALSEC = "TotalSec";

			// Token: 0x04000369 RID: 873
			public const string PROTOCOL = "SchemesName";

			// Token: 0x0400036A RID: 874
			public const string DEVICE = "EcgBoxType";
		}

		// Token: 0x02000076 RID: 118
		public enum LandComXmlVersion
		{
			// Token: 0x0400036C RID: 876
			Acquisition,
			// Token: 0x0400036D RID: 877
			EcgResults
		}
	}
}
