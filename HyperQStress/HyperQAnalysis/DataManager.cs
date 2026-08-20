using System;
using System.Collections.Generic;
#if !HEADLESS
using System.ComponentModel;
#endif
using System.Threading;
#if !HEADLESS
using System.Windows.Forms;
#endif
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
#if !HEADLESS
using HyperQAnalysis.UI.Dialogs;
#endif
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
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
		private readonly HyperQEngineAdaptor _hyperQEngine;
		private readonly HQHandler _hqHandler;
		private readonly HRHandler _hrHandler;
		private readonly AveECGHandler _aveECGHandler;
		private readonly ExerciseEcgHandler _exerciseEcgHandler;
		private readonly LeadResultHandler _leadResultHandler;
		private SegmentData _segmentData;
		private static DataManager _dataManager;

		public bool HiddenMode { get; set; }

		public HQHandler HQHandler => _hqHandler;
		public HRHandler HRHandler => _hrHandler;
		public AveECGHandler AveECGHandler => _aveECGHandler;
		public HyperQEngineAdaptor HyperQEngine => _hyperQEngine;
		public ExerciseEcgHandler ExerciseECG => _exerciseEcgHandler;
		public LeadResultHandler LeadResults => _leadResultHandler;
		public DAQDevice EcgDevice => _ecgDevice;

		public bool InitFailed { get; private set; }

		public static DataManager GetInstance()
		{
			if (_dataManager == null)
			{
				_dataManager = new DataManager();
			}
			return _dataManager;
		}

		private DataManager()
		{
			_hyperQEngine = HyperQEngineAdaptor.GetInstance();
			_hqHandler = new HQHandler();
			_hrHandler = new HRHandler();
			_aveECGHandler = new AveECGHandler();
			_exerciseEcgHandler = new ExerciseEcgHandler();
			_leadResultHandler = new LeadResultHandler();
			HiddenMode = false;
			BSPAppSettings.UpdateSettings();
		}

		public void Init(DeviceType deviceType)
		{
			_hqHandler.Init();
			_hrHandler.Init();
			_aveECGHandler.Init();
			_countProgress = 0;
			_cancelAnalysis = false;
			SetDevice(DAQDevice.FromDeviceType(deviceType));
		}

		public void SetDevice(DAQDevice.DEVICE_TYPES deviceType)
		{
			if (_ecgDevice == null || _ecgDevice.GetDeviceType() != deviceType)
			{
				SetECGDevice(deviceType);
				_ecgData = new ECGData(_ecgDevice.SamplingRate * EngineSettings.ES_ANALYSIS_SEGMENT_DURATION);
				_hyperQEngine.StartTest(_ecgDevice.HasPacemakerDetector);
			}
		}

		public unsafe float* GetLongAveECGData(int lead)
		{
			return _segmentData.GetLongAveECGData(lead);
		}

#if !HEADLESS
		public bool RunECGAnalysis(string patientFile, string ecgFile, int startTime, int numberOfTestsLeft)
		{
			InitFailed = false;
			bool analysisSucceeded = true;
			try
			{
				_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, _ecgDevice.EnergyFactor);
				_hyperQEngine.StartTest(_ecgDevice.HasPacemakerDetector);
				_hyperQEngine.SetOnlineDisplay(value: false);
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
				{
					((SchillerECGInterface)_ecgDevice).FileName = ecgFile;
					((SchillerECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.GE)
				{
					((GEECGInterface)_ecgDevice).FileName = ecgFile;
					((GEECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Norav)
				{
					((NoravECGInterface)_ecgDevice).FileName = ecgFile;
					((NoravECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.LandCom)
				{
					((LandComECGInterface)_ecgDevice).FileName = ecgFile;
					((LandComECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Beecardia)
				{
					((BeecardiaECGInterface)_ecgDevice).FileName = ecgFile;
					((BeecardiaECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Biomedical)
				{
					((BiomedicalECGInterface)_ecgDevice).FileName = ecgFile;
					((BiomedicalECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
				{
					((EdanECGInterface)_ecgDevice).FileName = ecgFile;
					((EdanECGInterface)_ecgDevice).StartTime = startTime;
				}
				analysisSucceeded = _ecgDevice.StartDevice();
				if (!analysisSucceeded)
				{
					InitFailed = true;
					return analysisSucceeded;
				}
				Thread thread = new Thread(AnalysisWork);
				thread.Start();
				while (!thread.IsAlive)
				{
				}
				SetProgressWin(numberOfTestsLeft);
				Thread.Sleep(1);
				thread.Join();
				_ecgDevice.StopDevice();
				_aveECGHandler.Foo();
				if (_cancelAnalysis)
				{
					analysisSucceeded = false;
				}
				else
				{
					RepeatAnalysis();
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				analysisSucceeded = false;
			}
			return analysisSucceeded;
		}
#endif

		public bool RunECGAnalysisSync(string patientFile, string ecgFile, int startTime, float energyFactor)
		{
			InitFailed = false;
			bool analysisSucceeded = true;
			try
			{
				_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, energyFactor);
				_hyperQEngine.StartTest(_ecgDevice.HasPacemakerDetector);
				_hyperQEngine.SetOnlineDisplay(value: false);
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
				{
					((SchillerECGInterface)_ecgDevice).FileName = ecgFile;
					((SchillerECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.GE)
				{
					((GEECGInterface)_ecgDevice).FileName = ecgFile;
					((GEECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Norav)
				{
					((NoravECGInterface)_ecgDevice).FileName = ecgFile;
					((NoravECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.LandCom)
				{
					((LandComECGInterface)_ecgDevice).FileName = ecgFile;
					((LandComECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Beecardia)
				{
					((BeecardiaECGInterface)_ecgDevice).FileName = ecgFile;
					((BeecardiaECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Biomedical)
				{
					((BiomedicalECGInterface)_ecgDevice).FileName = ecgFile;
					((BiomedicalECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
				{
					((EdanECGInterface)_ecgDevice).FileName = ecgFile;
					((EdanECGInterface)_ecgDevice).StartTime = startTime;
				}
				analysisSucceeded = _ecgDevice.StartDevice();
				if (!analysisSucceeded)
				{
					InitFailed = true;
					return analysisSucceeded;
				}
				AnalysisWork();
				_ecgDevice.StopDevice();
				_aveECGHandler.Foo();
				if (_cancelAnalysis)
				{
					analysisSucceeded = false;
				}
				else
				{
					RepeatAnalysis();
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				analysisSucceeded = false;
			}
			return analysisSucceeded;
		}

		public void Load(ref HQTrend hqTrend, ref HRTrend hrTrend, ref LongAveECGData longAveECGData, ref ExerciseEcg hExerciceEcg, ref List<LeadResult> hLeadResults)
		{
			_hqHandler.Load("");
			_hrHandler.Load("");
			_hqHandler.HQTrend = hqTrend;
			_hrHandler.HRTrend = hrTrend;
			_hqHandler.LongAveECGData = longAveECGData;
			_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, _ecgDevice.EnergyFactor);
			_exerciseEcgHandler.ExerciseEcgObj = hExerciceEcg;
			_leadResultHandler.LeadResultsObj = hLeadResults;
			RepeatAnalysis();
		}

		private void RepeatAnalysis()
		{
			int algTargetHR = GetInstance().HRHandler.GetAlgTargetHR();
			_hyperQEngine.SetTestInfo(TestManager.GetInstance().StartStress, TestManager.GetInstance().StartRecovery, algTargetHR);
			_hqHandler.RecalculateData();
		}

#if !HEADLESS
		private void SetProgressWin(int numberOfTestsLeft)
		{
			Program.MainWinHandle.Invoke((MethodInvoker)delegate
			{
				BackgroundWorker backgroundWorker = new BackgroundWorker();
				backgroundWorker.DoWork += ProgressMonitor;
				backgroundWorker.WorkerReportsProgress = true;
				backgroundWorker.WorkerSupportsCancellation = true;
				if (!backgroundWorker.IsBusy)
				{
					int testDuration = TestManager.GetInstance().TestDuration;
					backgroundWorker.RunWorkerAsync(testDuration);
				}
				if (!HiddenMode)
				{
					new ProgressWin(Texts.DataLoading, "", backgroundWorker, numberOfTestsLeft).ShowDialog(Program.MainWinHandle);
				}
			});
		}

		private void ProgressMonitor(object sender, DoWorkEventArgs args)
		{
			_ = (int)args.Argument;
			BackgroundWorker backgroundWorker = sender as BackgroundWorker;
			int testDuration = TestManager.GetInstance().TestDuration;
			while (_countProgress < testDuration - EngineSettings.ES_ANALYSIS_SEGMENT_DURATION)
			{
				if (backgroundWorker.CancellationPending)
				{
					_cancelAnalysis = true;
					break;
				}
				_ = EngineSettings.ES_ANALYSIS_SEGMENT_DURATION;
				_ = _ecgDevice.SamplingRate;
				int percentProgress = _countProgress * 100 / testDuration;
				backgroundWorker.ReportProgress(percentProgress, "");
				Thread.Sleep(1000);
			}
		}
#endif

		private void AnalysisWork()
		{
			int samplesRead = _ecgDevice.Read(ref _cardData);
			while (samplesRead > 0 && !_cancelAnalysis)
			{
				_transf.Convert(_cardData, ref _ecgData);
				_hyperQEngine.SetData(_ecgData);
				int numSamples = _ecgData.GetNumSamples();
				_countAlgData += numSamples;
				if (_countAlgData >= EngineSettings.ES_ANALYSIS_SEGMENT_DURATION * _ecgDevice.SamplingRate)
				{
					_countAlgData = 0;
					RunEngineAnalysis();
				}
				samplesRead = _ecgDevice.Read(ref _cardData);
				_countProgress += EngineSettings.ES_ANALYSIS_SEGMENT_DURATION;
			}
			_countProgress = TestManager.GetInstance().TestDuration;
		}

		private void SetECGDevice(DAQDevice.DEVICE_TYPES daqDevice)
		{
			if (_ecgDevice == null || _ecgDevice.GetDeviceType() != daqDevice)
			{
				_ecgDevice = null;
				double accessRate = 0.1;
				int bncMode = -1;
				_ecgDevice = DAQDevice.CreateDAQDevice(daqDevice, accessRate, bncMode);
				_transf = _ecgDevice.GetTransfrom();
				_cardData = _ecgDevice.CreateDataObject(_ecgDevice.RefreshBufferSize);
			}
		}

		private void RunEngineAnalysis()
		{
			try
			{
				_segmentData = _hyperQEngine.GetAnalyzedData();
				if (_segmentData == null)
				{
					_log.Debug("DataManager --- No Segment Data");
				}
				AnalyzedDataEvent e = new AnalyzedDataEvent(ref _segmentData);
				EventsManager.GetInstance().Publish(e);
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}
	}
}
