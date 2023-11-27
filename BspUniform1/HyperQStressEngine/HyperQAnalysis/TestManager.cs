namespace HyperQAnalysis
{
    using CommonUtils;
    using HyperQAnalysis.Settings;
    using HyperQAnalysis.TestMetaDataParsers;
    using License;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;

    public class TestManager
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(TestManager));
        private static TestManager _testManager;
        private Persistence.DataObj.PatientInfo _patientInfo;
        private Persistence.DataObj.AnalysisTestInfo _testInfo;
        private Persistence.DataObj.ClinicInfo _clinicInfo;
        private TestMetaData metadata;
        private bool parseStatus;
        private bool printRMSToFile;
        private int _startStress;

        public static TestManager GetInstance()
        {
            if (_testManager == null)
            {
                _testManager = new TestManager();
            }
            return _testManager;
        }

        public int GetPatientAge()
        {
            return DateUtils.GetAge(this._patientInfo.BirthDate, this._testInfo.StartTime);
        }

        public int GetQRSDuration()
        {
            return (((this._testInfo.QRSPos2 - this._testInfo.QRSPos1) * 0x3e8) / DataManager.GetInstance().EcgDevice.SamplingRate);
        }
        
        public void Load(string patientDatFile, bool isHistory)
        {
            HQTrend trend;
            HRTrend trend2;
            LongAveECGData data;
            List<StressTestHistory> list;
            ExerciseEcg ecg;
            DataManager.GetInstance().ToString();
            DataManager.GetInstance().Init(this.DeviceType);
            List<LeadResult> leadResults = new List<LeadResult>();
            StoreTests.Load(patientDatFile, out this._testInfo, out this._patientInfo, out this._clinicInfo, out trend, out trend2, out data, out list, out ecg, out leadResults);
            if (this.printRMSToFile)
            {
                this.SaveHQTrend(patientDatFile, trend);
            }
            if (!isHistory)
            {
                if ((list.Count == 0) && (this._testInfo != null))
                {
                    list.Add(BSPAppSettings.GetEmptyHistorySetting(1, this._testInfo.Created));
                }
                list.Add(BSPAppSettings.GetCurrHistorySetting(list[list.Count - 1].Index + 1));
                string bspFile = string.Empty;
                StoreTests.Save(ref this._testInfo, ref this._patientInfo, ref this._clinicInfo, ref trend, ref trend2, patientDatFile, list, data, ecg, leadResults, out bspFile);
            }
            DataManager.GetInstance().Load(ref trend, ref trend2, ref data, ref ecg, ref leadResults);
        }

        public ParseStatus PrepareMetaData(string patientMetaFile)
        {
            this._testInfo = new Persistence.DataObj.AnalysisTestInfo();
            this._patientInfo = new Persistence.DataObj.PatientInfo();
            this._clinicInfo = new Persistence.DataObj.ClinicInfo();
            this.metadata = new TestMetaData(patientMetaFile, ref this._testInfo, ref this._patientInfo, ref this._clinicInfo);
            this.parseStatus = this.metadata.Parse(false);
            if (!this.parseStatus)
            {
                return ParseStatus.ParseError;
            }
            TimeSpan span = (TimeSpan) (this._testInfo.EndTime - this._testInfo.StartTime);
            if (span.TotalMinutes > 60.0)
            {
                this.parseStatus = false;
                return ParseStatus.FileTooLong;
            }
            return ParseStatus.Success;
        }

        public bool Run(string patientMetaFile, string ecgFile, List<StressTestHistory> stressTestHistorys, int numberOfTestsLeft, out string bspFile)
        {
            bspFile = string.Empty;
            if (stressTestHistorys == null)
            {
                stressTestHistorys = new List<StressTestHistory>();
            }
            if (this.parseStatus)
            {
                DataManager.GetInstance().Init(this.metadata.DeviceType);
                bool flag = DataManager.GetInstance().RunECGAnalysis(patientMetaFile, ecgFile, this.metadata.StartTimeInFile, numberOfTestsLeft);
                if (flag)
                {
                    HQTrend hQTrend = DataManager.GetInstance().HQHandler.HQTrend;
                    HRTrend hRTrend = DataManager.GetInstance().HRHandler.HRTrend;
                    DataManager.GetInstance().HQHandler.SaveLongAveECGData();
                    DataManager.GetInstance().ExerciseECG.calculate_excercise_ecg_parameters();
                    DataManager.GetInstance().LeadResults.update_lead_results();
                    if (this.printRMSToFile)
                    {
                        this.SaveHQTrend(ecgFile, hQTrend);
                    }
                    stressTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(0));
                    flag = StoreTests.Save(ref this._testInfo, 
                        ref this._patientInfo, 
                        ref this._clinicInfo, 
                        ref hQTrend, 
                        ref hRTrend, 
                        patientMetaFile, 
                        stressTestHistorys, 
                        DataManager.GetInstance().HQHandler.LongAveECGDataObj, 
                        DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj(), 
                        DataManager.GetInstance().LeadResults.GetLeadResultObj(), 
                        out bspFile);
                }
                return flag;
            }
            _log.Error("Failed to parse the meta data file");
            return false;
        }

        public bool RunSync(string patientMetaFile, string ecgFile, MetaData metaData, out string bspFile)
        {
            bspFile = string.Empty;
            this._testInfo = new Persistence.DataObj.AnalysisTestInfo();
            this._patientInfo = new Persistence.DataObj.PatientInfo();
            this._clinicInfo = new Persistence.DataObj.ClinicInfo();
            TestMetaData data = new TestMetaData(patientMetaFile, metaData, ref this._testInfo, ref this._patientInfo, ref this._clinicInfo);
            bool flag = data.Parse(false);
            if (flag)
            {
                DataManager.GetInstance().Init(data.DeviceType);
                flag = DataManager.GetInstance().RunECGAnalysisSync(patientMetaFile, ecgFile, data.StartTimeInFile, data.EnergyFactor);
                if (!flag)
                {
                    return flag;
                }
                HQTrend hQTrend = DataManager.GetInstance().HQHandler.HQTrend;
                HRTrend hRTrend = DataManager.GetInstance().HRHandler.HRTrend;
                DataManager.GetInstance().HQHandler.SaveLongAveECGData();
                DataManager.GetInstance().ExerciseECG.calculate_excercise_ecg_parameters();
                DataManager.GetInstance().LeadResults.update_lead_results();
                if (this.printRMSToFile)
                {
                    this.SaveHQTrend(ecgFile, hQTrend);
                }
                return StoreTests.Save(ref this._testInfo, ref this._patientInfo, ref this._clinicInfo, ref hQTrend, ref hRTrend, patientMetaFile, new List<StressTestHistory>(), DataManager.GetInstance().HQHandler.LongAveECGDataObj, DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj(), DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
            }
            _log.Error("Failed to parse the meta data file");
            return flag;
        }

        public void SaveHQTrend(string patientDatFile, HQTrend hqTrend)
        {
            if (hqTrend != null)
            {
                string[] strArray = new string[12];
                for (int i = 0; i < 12; i++)
                {
                    strArray[i] = "";
                }
                for (int j = 0; j < (hqTrend.NumOfSamples * 12); j++)
                {
                    strArray[j % 12] = strArray[j % 12] + hqTrend.ValData[j].ToString() + ",";
                }
                StringBuilder builder = new StringBuilder();
                for (int k = 0; k < 12; k++)
                {
                    char[] trimChars = new char[] { ',' };
                    builder.AppendLine(strArray[k].Trim(trimChars));
                }
                File.WriteAllText(Path.Combine(patientDatFile.Substring(0, patientDatFile.LastIndexOf('\\') + 1), "RMS-" + patientDatFile.Substring(patientDatFile.LastIndexOf('\\') + 1) + ".csv"), builder.ToString());
            }
        }

        public void SetEditQRSDuration(int[] qrsPos)
        {
            DataManager.GetInstance().HQHandler.EditRelQRSPos = qrsPos;
        }

        public void UpdatePatientData(string patientDatFile)
        {
            Persistence.DataObj.AnalysisTestInfo testInfo = new Persistence.DataObj.AnalysisTestInfo();
            Persistence.DataObj.PatientInfo patientInfo = new Persistence.DataObj.PatientInfo();
            Persistence.DataObj.ClinicInfo clinicInfo = new Persistence.DataObj.ClinicInfo();
            if (new TestMetaData(patientDatFile.Replace("_bsp", ".xml"), ref testInfo, ref patientInfo, ref clinicInfo).Parse(false))
            {
                HQTrend trend;
                HRTrend trend2;
                LongAveECGData data;
                List<StressTestHistory> list;
                ExerciseEcg ecg;
                List<LeadResult> list2;
                string str;
                StoreTests.Load(patientDatFile, out this._testInfo, out this._patientInfo, out this._clinicInfo, out trend, out trend2, out data, out list, out ecg, out list2);
                if (this.AnalysisTestInfo != null)
                {
                    this.AnalysisTestInfo.TestDevice = testInfo.TestDevice;
                }
                this._patientInfo.FirstName = patientInfo.FirstName;
                this._patientInfo.LastName = patientInfo.LastName;
                this._patientInfo.BirthDate = patientInfo.BirthDate;
                this._patientInfo.IsMale = patientInfo.IsMale;
                this._patientInfo.Weight = patientInfo.Weight;
                this._patientInfo.Height = patientInfo.Height;
                StoreTests.Save(ref this._testInfo, ref this._patientInfo, ref this._clinicInfo, ref trend, ref trend2, patientDatFile, list, data, ecg, list2, out str);
                this._testInfo.TestDevice = testInfo.TestDevice;
                this.UpdatePatientFile();
            }
        }

        public void UpdatePatientFile()
        {
            IEnumerator enumerator = new MatchFiles(BSPAppSettings.GetCurrentFilesDirectory(), false).GetAllPatients().GetEnumerator();
            {
                while (enumerator.MoveNext())
                {
                    char[] separator = new char[] { ',' };
                    string[] strArray = ((string) enumerator.Current).Split(separator);
                    if ((strArray[0] == this._patientInfo.Id) && ((strArray[1] != this._patientInfo.FirstName) || (strArray[2] != this._patientInfo.LastName)))
                    {
                        new MatchFiles(BSPAppSettings.GetCurrentFilesDirectory(), true);
                        return;
                    }
                }
            }
        }

        public Persistence.DataObj.ClinicInfo ClinicInfo
        {
            get
            {
                return this._clinicInfo;
            }
        }

        public CommonUtils.DeviceType DeviceType { get; set; }

        public Persistence.DataObj.PatientInfo PatientInfo
        {
            get
            {
                return this._patientInfo;
            }
        }

        public Persistence.DataObj.AnalysisTestInfo AnalysisTestInfo
        {
            get
            {
                return this._testInfo;
            }
        }

        public int StartStress
        {
            get
            {
                return this._testInfo.StartStress;
            }
            set
            {
                this._startStress = value;
            }
        }

        public int StartRecovery
        {
            get
            {
                return this._testInfo.StartRecovery;
            }
        }

        public int TestDuration
        {
            get
            {
                return DateUtils.TimeDiffInSec(this._testInfo.StartTime, this._testInfo.EndTime);
            }
        }

        public string TestProtocol
        {
            get
            {
                return this._testInfo.Protocol;
            }
        }

        public enum ParseStatus
        {
            Success,
            FileTooLong,
            ParseError
        }

        public enum TestStage
        {
            Rest,
            Stress,
            Recovery,
            None
        }
    }
}

