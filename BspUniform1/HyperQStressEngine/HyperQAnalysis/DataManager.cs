namespace HyperQAnalysis
{
    using AlgorithmInterface;
    using BSPResources;
    using CommonUtils;
    using DAQInterface;
    using DAQInterface.Beecardia;
    using DAQInterface.Biomedical;
    using DAQInterface.Edan;
    using DAQInterface.GE;
    using DAQInterface.LandCom;
    using DAQInterface.NoravReader;
    using DAQInterface.Schiller;
    using HyperQAnalysis.Events;
    using HyperQAnalysis.Settings;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public class DataManager
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(DataManager));
        private DAQDevice _ecgDevice;
        private DAQData _cardData;
        private TransformData _transf;
        private ECGData _ecgData;
        private int _countAlgData;
        private int _countProgress;
        private bool _cancelAnalysis;
        private readonly HyperQEngineAdaptor _hyperQEngine = HyperQEngineAdaptor.GetInstance();
        private readonly HyperQAnalysis.HQHandler _hqHandler = new HyperQAnalysis.HQHandler();
        private readonly HyperQAnalysis.HRHandler _hrHandler = new HyperQAnalysis.HRHandler();
        private readonly HyperQAnalysis.AveECGHandler _aveECGHandler = new HyperQAnalysis.AveECGHandler();
        private readonly ExerciseEcgHandler _exerciseEcgHandler = new ExerciseEcgHandler();
        private readonly LeadResultHandler _leadResultHandler = new LeadResultHandler();
        private SegmentData _segmentData;
        private static DataManager _dataManager;

        private DataManager()
        {
            this.HiddenMode = false;
            BSPAppSettings.UpdateSettings();
        }

        private void AnalysisWork()
        {
            int num = this._ecgDevice.Read(ref this._cardData);
            while ((num > 0) && !this._cancelAnalysis)
            {
                this._transf.Convert(this._cardData, ref this._ecgData);
                this._hyperQEngine.SetData(this._ecgData);
                int numSamples = this._ecgData.GetNumSamples();
                this._countAlgData += numSamples;
                if (this._countAlgData >= (EngineSettings.ES_ANALYSIS_SEGMENT_DURATION * this._ecgDevice.SamplingRate))
                {
                    this._countAlgData = 0;
                    this.RunEngineAnalysis();
                }
                num = this._ecgDevice.Read(ref this._cardData);
                this._countProgress += EngineSettings.ES_ANALYSIS_SEGMENT_DURATION;
            }
            this._countProgress = TestManager.GetInstance().TestDuration;
        }

        public static DataManager GetInstance()
        {
            if (_dataManager == null)
            {
                _dataManager = new DataManager();
            }
            return _dataManager;
        }

        public unsafe float* GetLongAveECGData(int lead)
        {
            return this._segmentData.GetLongAveECGData(lead);
        }

        public void Init(DeviceType deviceType)
        {
            this._hqHandler.Init();
            this._hrHandler.Init();
            this._aveECGHandler.Init();
            this._countProgress = 0;
            this._cancelAnalysis = false;
            this.SetDevice(DAQDevice.FromDeviceType(deviceType));
        }

        public void Load(ref HQTrend hqTrend, ref HRTrend hrTrend, ref LongAveECGData longAveECGData, ref ExerciseEcg hExerciceEcg, ref List<LeadResult> hLeadResults)
        {
            this._hqHandler.Load("");
            this._hrHandler.Load("");
            this._hqHandler.HQTrend = hqTrend;
            this._hrHandler.HRTrend = hrTrend;
            this._hqHandler.LongAveECGData = longAveECGData;
            this._hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, this._ecgDevice.EnergyFactor);
            this._exerciseEcgHandler.ExerciseEcgObj = hExerciceEcg;
            this._leadResultHandler.LeadResultsObj = hLeadResults;
            this.RepeatAnalysis();
        }



        private void RepeatAnalysis()
        {
            int algTargetHR = GetInstance().HRHandler.GetAlgTargetHR();
            this._hyperQEngine.SetTestInfo((float) TestManager.GetInstance().StartStress, (float) TestManager.GetInstance().StartRecovery, (float) algTargetHR);
            this._hqHandler.RecalculateData();
        }

        public bool RunECGAnalysis(string patientFile, string ecgFile, int startTime, int numberOfTestsLeft)
        {
            this.InitFailed = false;
            bool flag = true;
            try
            {
                this._hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, this._ecgDevice.EnergyFactor);
                this._hyperQEngine.StartTest(this._ecgDevice.HasPacemakerDetector);
                this._hyperQEngine.SetOnlineDisplay(false);
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
                {
                    ((SchillerECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((SchillerECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.GE)
                {
                    ((GEECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((GEECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Norav)
                {
                    ((NoravECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((NoravECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.LandCom)
                {
                    ((LandComECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((LandComECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Beecardia)
                {
                    ((BeecardiaECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((BeecardiaECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Biomedical)
                {
                    ((BiomedicalECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((BiomedicalECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
                {
                    ((EdanECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((EdanECGInterface) this._ecgDevice).StartTime = startTime;
                }
                flag = this._ecgDevice.StartDevice();
                if (!flag)
                {
                    this.InitFailed = true;
                    return flag;
                }
                Thread thread = new Thread(new ThreadStart(this.AnalysisWork));
                thread.Start();
                while (!thread.IsAlive)
                {
                }
                Thread.Sleep(1);
                thread.Join();
                this._ecgDevice.StopDevice();
                this._aveECGHandler.Foo();
                if (this._cancelAnalysis)
                {
                    return false;
                }
                this.RepeatAnalysis();
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                flag = false;
            }
            return flag;
        }

        public bool RunECGAnalysisSync(string patientFile, string ecgFile, int startTime, float energyFactor)
        {
            this.InitFailed = false;
            bool flag = true;
            try
            {
                this._hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, energyFactor);
                this._hyperQEngine.StartTest(this._ecgDevice.HasPacemakerDetector);
                this._hyperQEngine.SetOnlineDisplay(false);
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
                {
                    ((SchillerECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((SchillerECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.GE)
                {
                    ((GEECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((GEECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Norav)
                {
                    ((NoravECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((NoravECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.LandCom)
                {
                    ((LandComECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((LandComECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Beecardia)
                {
                    ((BeecardiaECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((BeecardiaECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Biomedical)
                {
                    ((BiomedicalECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((BiomedicalECGInterface) this._ecgDevice).StartTime = startTime;
                }
                if (this._ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
                {
                    ((EdanECGInterface) this._ecgDevice).FileName = ecgFile;
                    ((EdanECGInterface) this._ecgDevice).StartTime = startTime;
                }
                flag = this._ecgDevice.StartDevice();
                if (!flag)
                {
                    this.InitFailed = true;
                    return flag;
                }
                this.AnalysisWork();
                this._ecgDevice.StopDevice();
                this._aveECGHandler.Foo();
                if (this._cancelAnalysis)
                {
                    return false;
                }
                this.RepeatAnalysis();
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                flag = false;
            }
            return flag;
        }

        private void RunEngineAnalysis()
        {
            try
            {
                this._segmentData = this._hyperQEngine.GetAnalyzedData();
                if (this._segmentData == null)
                {
                    _log.Debug("DataManager --- No Segment Data");
                }
                AnalyzedDataEvent e = new AnalyzedDataEvent(ref this._segmentData);
                EventsManager.GetInstance().Publish(e);
            }
            catch (Exception exception)
            {
                _log.Error(exception);
            }
        }

        public void SetDevice(DAQDevice.DEVICE_TYPES deviceType)
        {
            if ((this._ecgDevice == null) || (this._ecgDevice.GetDeviceType() != deviceType))
            {
                this.SetECGDevice(deviceType);
                this._ecgData = new ECGData(this._ecgDevice.SamplingRate * EngineSettings.ES_ANALYSIS_SEGMENT_DURATION);
                this._hyperQEngine.StartTest(this._ecgDevice.HasPacemakerDetector);
            }
        }

        private void SetECGDevice(DAQDevice.DEVICE_TYPES daqDevice)
        {
            if ((this._ecgDevice == null) || (this._ecgDevice.GetDeviceType() != daqDevice))
            {
                this._ecgDevice = null;
                double accessRate = 0.1;
                int bncMode = -1;
                this._ecgDevice = DAQDevice.CreateDAQDevice(daqDevice, accessRate, bncMode);
                this._transf = this._ecgDevice.GetTransfrom();
                this._cardData = this._ecgDevice.CreateDataObject(this._ecgDevice.RefreshBufferSize);
            }
        }


        public bool HiddenMode { get; set; }

        public HyperQAnalysis.HQHandler HQHandler
        {
            get
            {
                return this._hqHandler;
            }
        }

        public HyperQAnalysis.HRHandler HRHandler
        {
            get
            {
                return this._hrHandler;
            }
        }

        public HyperQAnalysis.AveECGHandler AveECGHandler
        {
            get
            {
                return this._aveECGHandler;
            }
        }

        public HyperQEngineAdaptor HyperQEngine
        {
            get
            {
                return this._hyperQEngine;
            }
        }

        public ExerciseEcgHandler ExerciseECG
        {
            get
            {
                return this._exerciseEcgHandler;
            }
        }

        public LeadResultHandler LeadResults
        {
            get
            {
                return this._leadResultHandler;
            }
        }

        public DAQDevice EcgDevice
        {
            get
            {
                return this._ecgDevice;
            }
        }

        public bool InitFailed { get; private set; }
    }
}

