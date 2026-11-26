using System;
using System.Collections.Generic;
#if !HEADLESS
using System.ComponentModel;
#endif
using System.Text;
using System.Threading;
#if !HEADLESS
using System.Windows.Forms;
#endif
using AlgorithmInterface;
using BSPResources;
using DAQInterface;
using DAQInterface.Edan;
using DAQInterface.Schiller;
using HyperQAnalysisRest.Events;
using HyperQAnalysisRest.Settings;
#if !HEADLESS
using HyperQAnalysisRest.UI.Dialogs;
#endif
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class DataManager
	{
		private static readonly ILog _log;
		private DAQDevice _ecgDevice;
		private DAQData _cardData;
		private TransformData _transf;
		private ECGData _ecgData;
		private int _countAlgData;
		private int _countProgress;
		private bool _cancelAnalysis;
		private readonly HyperQEngineAdaptor _hyperQEngine;
		private readonly HQHandler _hqHandler;
		private readonly AveECGHandler _aveECGHandler;
		private static int REST_TESTTYPE;
		private SegmentData _segmentData;
		private static DataManager _dataManager;
		private readonly LeadResultHandler _leadResultHandler;
		public HRHandler _hRHandler;

		public bool HiddenMode { get; set; }

		public HQHandler HQHandler => _hqHandler;
		public AveECGHandler AveECGHandler => _aveECGHandler;
		public HyperQEngineAdaptor HyperQEngine => _hyperQEngine;
		public DAQDevice EcgDevice => _ecgDevice;
		public LeadResultHandler LeadResults => _leadResultHandler;
		public SegmentData SegmentData => _segmentData;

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
			SetECGDevice(DAQDevice.DEVICE_TYPES.Schiller);
			_ecgData = new ECGData(_ecgDevice.SamplingRate * EngineSettings.ES_ANALYSIS_SEGMENT_DURATION);
			_hyperQEngine = HyperQEngineAdaptor.GetInstance();
			// The managed engine starts on its Stress parameter table; this process only does
			// Rest, so it switches to the Rest table at once, not only when an analysis starts.
			// Opening a saved test (Load) recalculates ICMI, the diagnosis and the age-adjusted
			// lead threshold (parameters 212, 220-222) and needs the Rest table too.
			_hyperQEngine.SetTestType(REST_TESTTYPE);
			_hqHandler = new HQHandler();
			_aveECGHandler = new AveECGHandler();
			_leadResultHandler = new LeadResultHandler();
			_hRHandler = new HRHandler();
			HiddenMode = false;
			BSPAppSettings.UpdateSettings();
		}

		public void Init()
		{
			_hqHandler.Init();
			_aveECGHandler.Init();
			_hRHandler.Init();
			_countProgress = 0;
			_cancelAnalysis = false;
		}

		public void SetDevice(DAQDevice.DEVICE_TYPES deviceType)
		{
			if (_ecgDevice == null || _ecgDevice.GetDeviceType() != deviceType)
			{
				SetECGDevice(deviceType);
				_ecgData = new ECGData(_ecgDevice.SamplingRate * EngineSettings.ES_ANALYSIS_SEGMENT_DURATION);
			}
		}

#if !HEADLESS
		public bool RunECGAnalysis(string patientFile, string ecgFile, int startTime, int numberOfTestsLeft)
		{
			bool success = true;
			try
			{
				_hyperQEngine.SetTestType(REST_TESTTYPE);
				_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, _ecgDevice.EnergyFactor);
				_hyperQEngine.SetParam(EngineSettings.ES_DO_CALC_ICMI, 1f);
				_hyperQEngine.StartTest(isSuppressingPacemakerDetection: false);
				_hyperQEngine.SetOnlineDisplay(value: false);
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
				{
					((SchillerECGInterface)_ecgDevice).FileName = ecgFile;
					((SchillerECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
				{
					((EdanECGInterface)_ecgDevice).FileName = ecgFile;
					((EdanECGInterface)_ecgDevice).StartTime = startTime;
				}
				success = _ecgDevice.StartDevice();
				Thread thread = new Thread(AnalysisWork);
				thread.Start();
				while (!thread.IsAlive)
				{
				}
				SetProgressWin(numberOfTestsLeft);
				Thread.Sleep(1);
				thread.Join();
				_ecgDevice.StopDevice();
				if (_cancelAnalysis)
				{
					success = false;
				}
				else
				{
					_hqHandler.RecalculateData(bStartTime: false);
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				success = false;
			}
			return success;
		}
#endif

		// Headless twin of RunECGAnalysis: identical engine setup and the same
		// AnalysisWork loop, but run on the calling thread instead of a worker
		// thread watched by ProgressWin/BackgroundWorker (which need
		// Program.MainWinHandle). The energy factor is passed in because the
		// caller owns the device.
		public bool RunECGAnalysisSync(string patientFile, string ecgFile, int startTime, float energyFactor)
		{
			bool success = true;
			try
			{
				_hyperQEngine.SetTestType(REST_TESTTYPE);
				_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, energyFactor);
				_hyperQEngine.SetParam(EngineSettings.ES_DO_CALC_ICMI, 1f);
				_hyperQEngine.StartTest(isSuppressingPacemakerDetection: false);
				_hyperQEngine.SetOnlineDisplay(value: false);
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Schiller)
				{
					((SchillerECGInterface)_ecgDevice).FileName = ecgFile;
					((SchillerECGInterface)_ecgDevice).StartTime = startTime;
				}
				if (_ecgDevice.GetDeviceType() == DAQDevice.DEVICE_TYPES.Edan)
				{
					((EdanECGInterface)_ecgDevice).FileName = ecgFile;
					((EdanECGInterface)_ecgDevice).StartTime = startTime;
				}
				success = _ecgDevice.StartDevice();
				AnalysisWork();
				_ecgDevice.StopDevice();
				if (_cancelAnalysis)
				{
					success = false;
				}
				else
				{
					_hqHandler.RecalculateData(bStartTime: false);
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				success = false;
			}
			return success;
		}

		public unsafe float* GetLongAveECGData(int lead)
		{
			if (_segmentData == null)
			{
				return null;
			}
			return _segmentData.GetLongAveECGData(lead);
		}

		public void Load(ref RestHQData restHQData, ref LongAveECGData longAveECGData, int[] qrs, RestTestHistory restTestHistory, bool bStartTime, ref List<LeadResult> leadResult)
		{
			_hyperQEngine.SetTestType(REST_TESTTYPE);   // see the constructor
			_hqHandler.Init();
			_hqHandler.CurrSettings =((restTestHistory == null) ? BSPAppSettings.GetCurrHistorySetting(-1) : restTestHistory);
			_hqHandler.RelQRSPos = qrs;
			_hqHandler.RestHQData = restHQData;
			_hqHandler.LongAveECGData = longAveECGData;
			_leadResultHandler.LeadResultsObj = leadResult;
			_hyperQEngine.SetParam(EngineSettings.ES_ENERGY_FACTOR, _ecgDevice.EnergyFactor);
			_hqHandler.RecalculateData(bStartTime);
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
					new ProgressWin(Texts.ProgressLabel, "", backgroundWorker, numberOfTestsLeft).ShowDialog(Program.MainWinHandle);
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
			int readCount = 0;
			int bytesRead = _ecgDevice.Read(ref _cardData);
			readCount++;
			new StringBuilder();
			while (bytesRead > 0 && !_cancelAnalysis)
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
				bytesRead = _ecgDevice.Read(ref _cardData);
				readCount++;
				if (readCount % 10 == 0)
				{
					readCount = readCount;
				}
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

		static DataManager()
		{
			_log = LogManager.GetLogger(typeof(DataManager));
			REST_TESTTYPE = 3;
		}

		public float HeartRate()
		{
			return _segmentData.GetHRVal();
		}
	}
}
