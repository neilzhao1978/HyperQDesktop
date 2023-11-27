namespace HyperQAnalysis.TestMetaDataParsers
{
    using CommonUtils;
    using log4net;
    using Newtonsoft.Json;
    using Persistence.DataObj;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

     class BeecardiaMetaDataParser : TestMetaDataParser
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(BeecardiaMetaDataParser));

        public BeecardiaMetaDataParser(string patientFilename, HyperQAnalysis.TestMetaDataParsers.MetaData metadata, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo) : base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
        {
            base.Type = DeviceType.Beecardia;
            testInfo.TestDevice = base.Type.ToString();
            this.MetaData = metadata;
        }

        public override bool Parse(bool isSavedTest)
        {
            base._testInfo.TestType = this.MetaData.TestProtocol.ToString();
            base._testInfo.TestDevice = base.Type.ToString();
            DateTime creationTime = File.GetCreationTime(base.MetaDataFilename);
            base._testInfo.StartTime = creationTime;
            bool flag = true;
            try
            {
                using (StreamReader reader = new StreamReader(File.Open(base.MetaDataFilename, FileMode.Open)))
                {
                    JsonData data = JsonConvert.DeserializeObject<JsonData>(reader.ReadToEnd());
                    base.EcgDataFile = base.MetaDataFilename;
                    base._testInfo.TestDevice = data.header.deviceClass;
                    base._testInfo.EndTime = DateTime.Today;
                    base._testInfo.StartTime = DateTime.Today.AddSeconds((double) -(data.footer.numberOfSamples / data.header.samplingRate));
                    if (data.footer.stressTestSteps != null)
                    {
                        base._testInfo.StartStress = data.footer.stressTestSteps[0] / data.header.samplingRate;
                        base._testInfo.StartRecovery = data.footer.stressTestSteps[1] / data.header.samplingRate;
                    }
                    else
                    {
                        base._testInfo.StartStress = Math.Max(0, Math.Min(150, data.footer.numberOfSamples / data.header.samplingRate));
                        base._testInfo.StartRecovery = Math.Min(data.footer.numberOfSamples / data.header.samplingRate, Math.Max((int) ((data.footer.numberOfSamples / data.header.samplingRate) - 20), (int) (base._testInfo.StartStress + 20)));
                    }
                    this.EnergyFactor = 1000f / ((float) data.header.unitsPerMv);
                    base._patientInfo.Id = this.MetaData.Id.ToString();
                    base._patientInfo.FirstName = this.MetaData.FirstName;
                    base._patientInfo.LastName = this.MetaData.LastName;
                    base._patientInfo.Height = this.MetaData.Height;
                    base._patientInfo.Weight = this.MetaData.Weight;
                    base._patientInfo.IsMale = this.MetaData.Gender == HyperQAnalysis.TestMetaDataParsers.MetaData.GenderType.Male;
                    base._patientInfo.BirthDate = DateTime.Now.AddYears((-1 * this.MetaData.Age) - 1);
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                flag = false;
            }
            return flag;
        }

        public float EnergyFactor { get; set; }

        public HyperQAnalysis.TestMetaDataParsers.MetaData MetaData { get; set; }

        public class JsonData
        {
            public BeecardiaMetaDataParser.JsonHeader header;
            [JsonIgnore]
            public int[][] ecg;
            public BeecardiaMetaDataParser.JsonFooter footer;
        }

        public class JsonFooter
        {
            public int numberOfLeads { get; set; }

            public int numberOfSamples { get; set; }

            public int[] stressTestSteps { get; set; }
        }

        public class JsonHeader
        {
            public string recordId { get; set; }

            public string deviceClass { get; set; }

            public int samplingRate { get; set; }

            public int electrodesPosition { get; set; }

            public int unitsPerMv { get; set; }
        }
    }
}

