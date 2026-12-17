using System;
using System.IO;
using CommonUtils;
using Newtonsoft.Json;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.TestMetaDataParsers
{
	internal class BeecardiaMetaDataParser : TestMetaDataParser
	{
		public class JsonData
		{
			public JsonHeader header;

			[JsonIgnore]
			public int[][] ecg;
			public JsonFooter footer;
		}

		public class JsonHeader
		{
			public string recordId { get; set; }

			public string deviceClass { get; set; }

			public int samplingRate { get; set; }

			public int electrodesPosition { get; set; }

			public int unitsPerMv { get; set; }
		}

		public class JsonFooter
		{
			public int numberOfLeads { get; set; }

			public int numberOfSamples { get; set; }

			public int[] stressTestSteps { get; set; }
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(LandComMetaDataParser));

		public float EnergyFactor { get; set; }

		public MetaData MetaData { get; set; }

		public BeecardiaMetaDataParser(string patientFilename, MetaData metadata, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
			: base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
		{
			base.Type = DeviceType.Beecardia;
			testInfo.TestDevice = base.Type.ToString();
			MetaData = metadata;
		}

		public override bool Parse(bool isSavedTest)
		{
			_testInfo.TestType = MetaData.TestProtocol.ToString();
			_testInfo.TestDevice = base.Type.ToString();
			DateTime creationTime = File.GetCreationTime(base.MetaDataFilename);
			_testInfo.StartTime = creationTime;
			bool parseSucceeded = true;
			try
			{
				using (StreamReader streamReader = new StreamReader(new FileStream(base.MetaDataFilename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
				{
					JsonData jsonData = JsonConvert.DeserializeObject<JsonData>(streamReader.ReadToEnd());
					base.EcgDataFile = base.MetaDataFilename;
					_testInfo.TestDevice = jsonData.header.deviceClass;
					_testInfo.EndTime = DateTime.Today;
					_testInfo.StartTime = DateTime.Today.AddSeconds(-(jsonData.footer.numberOfSamples / jsonData.header.samplingRate));
					if (jsonData.footer.stressTestSteps != null)
					{
						_testInfo.StartStress = jsonData.footer.stressTestSteps[0] / jsonData.header.samplingRate;
						_testInfo.StartRecovery = jsonData.footer.stressTestSteps[1] / jsonData.header.samplingRate;
					}
					else
					{
						_testInfo.StartStress = Math.Max(0, Math.Min(150, jsonData.footer.numberOfSamples / jsonData.header.samplingRate));
						_testInfo.StartRecovery = Math.Min(jsonData.footer.numberOfSamples / jsonData.header.samplingRate, Math.Max(jsonData.footer.numberOfSamples / jsonData.header.samplingRate - 20, _testInfo.StartStress + 20));
					}
					EnergyFactor = 1000f / (float)jsonData.header.unitsPerMv;
					_patientInfo.Id = MetaData.Id.ToString();
					_patientInfo.FirstName = MetaData.FirstName;
					_patientInfo.LastName = MetaData.LastName;
					_patientInfo.Height = MetaData.Height;
					_patientInfo.Weight = MetaData.Weight;
					_patientInfo.IsMale = MetaData.Gender == MetaData.GenderType.Male;
					_patientInfo.BirthDate = DateTime.Now.AddYears(-1 * MetaData.Age - 1);
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				parseSucceeded = false;
			}
			return parseSucceeded;
		}
	}
}
