namespace HyperQAnalysis
{
    using CommonUtils;
    using HyperQAnalysis.TestMetaDataParsers;
    using log4net;
    using Persistence.DataObj;
    using System;

     class TestMetaData
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(TestMetaData));
        private TestMetaDataParser _parser;

        public TestMetaData(string patientFilename, ref AnalysisTestInfo testInfo, ref Persistence.DataObj.PatientInfo patientInfo, ref ClinicInfo clinicInfo)
        {
            switch (Devices.GetDeviceTypeFromXml(patientFilename))
            {
                case CommonUtils.DeviceType.Schiller:
                    this._parser = new SchillerMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
                    return;

                case CommonUtils.DeviceType.Biomedical:
                    this._parser = new BiomedicalMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
                    return;

                case CommonUtils.DeviceType.Edan:
                    this._parser = new EdanMetaDataParser(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
                    break;
            }
        }

        public TestMetaData(string patientFilename, MetaData metadata, ref AnalysisTestInfo testInfo, ref Persistence.DataObj.PatientInfo patientInfo, ref ClinicInfo clinicInfo)
        {
            this._parser = new BeecardiaMetaDataParser(patientFilename, metadata, ref testInfo, ref patientInfo, ref clinicInfo);
        }

        public bool Parse(bool isSavedTest)
        {
            return ((this._parser != null) && this._parser.Parse(isSavedTest));
        }

        public CommonUtils.DeviceType DeviceType
        {
            get
            {
                return this._parser.Type;
            }
        }

        public string MetaDataFilename
        {
            get
            {
                return this._parser.MetaDataFilename;
            }
        }

        public string EcgDataFile
        {
            get
            {
                return this._parser.EcgDataFile;
            }
        }

        public float EnergyFactor
        {
            get
            {
                if (this._parser is BeecardiaMetaDataParser)
                {
                    return ((BeecardiaMetaDataParser) this._parser).EnergyFactor;
                }
                return 1f;
            }
        }

        public int StartTimeInFile
        {
            get
            {
                return this._parser.StartTimeInFile;
            }
        }
    }
}

