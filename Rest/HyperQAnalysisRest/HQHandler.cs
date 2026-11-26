using System;
using System.Collections;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using HyperQAnalysisRest.Events;
using HyperQAnalysisRest.Settings;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class HQHandler : BaseDataHandler
	{
		public enum RMS_SUMMARY
		{
			INDEX_NOT_FINAL_REP = 0,
			INDEX_NOT_AVAILABLE_INSUFFICIENT_ECG_DATA = 2,
			INDEX_NOT_AVAILABLE_INSUFFICIENT_SIGNAL_QUALITY = 7,
			INDEX_NOT_AVAILABLE_WIDE_QRS_DURATION = 1,
			INDEX_AVAILABLE_NEGATIVE = 10,
			INDEX_AVAILABLE_POSITIVE = 11
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(HQHandler));
		public static readonly int HF_DATA_LEN = 500;
		public static readonly int QRS_MAX_LEN = 300;
		public static readonly int QRS_OFFSET = 100;
		private RestHQData _restHQData = new RestHQData();
		private LongAveECGData _longAveECGData = new LongAveECGData();
		private int _lastQRSResponse;
		private int[] _relQRSPos = new int[2];
		private int[] _editRelQRSPos = new int[2] { -1000, 0 };
		private static readonly int _REST_ANALYSIS_COUNT = 6;
		private int _countPerRestAnalysis;
		private RestTestHistory _currSettings;
		private bool _finalRep;
		private int _diagCode;
		private readonly float[][] _HFVals = new float[BSPAppSettings.NUM_LEADS][];
		private readonly float[][] _EnvVals = new float[BSPAppSettings.NUM_LEADS][];
		private ICMIData[] _icmiData = new ICMIData[BSPAppSettings.NUM_LEADS];
		private float[] _tmpHFLeadData = new float[HF_DATA_LEN];
		private float[] _tmpEnvLeadData = new float[HF_DATA_LEN];

		public RestTestHistory CurrSettings
		{
			get
			{
				return _currSettings;
			}
			set
			{
				_currSettings = value;
			}
		}

		public RestHQData RestHQDataObj
		{
			get
			{
				return _restHQData;
			}
			set
			{
				_restHQData = value;
			}
		}

		public LongAveECGData LongAveECGDataObj
		{
			get
			{
				return _longAveECGData;
			}
			set
			{
				_longAveECGData = value;
			}
		}

		public bool FinalRep => _finalRep;

		public int[] EditRelQRSPos
		{
			get
			{
				return _editRelQRSPos;
			}
			set
			{
				_editRelQRSPos = value;
			}
		}

		public int[] RelQRSPos
		{
			get
			{
				return _relQRSPos;
			}
			set
			{
				_relQRSPos = value;
			}
		}

		public RMS_SUMMARY Summary { get; set; }

		public LongAveECGData LongAveECGData
		{
			get
			{
				return _longAveECGData;
			}
			set
			{
				_longAveECGData = value;
			}
		}

		public RestHQData RestHQData
		{
			get
			{
				return _restHQData;
			}
			set
			{
				_restHQData = value;
				_ = HF_DATA_LEN;
				_ = BSPAppSettings.NUM_LEADS;
				int flatIndex = 0;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					for (int j = 0; j < HF_DATA_LEN; j++)
					{
						_HFVals[i][j] = _restHQData.ECGHFData[flatIndex];
						_EnvVals[i][j] = _restHQData.EnvelopeData[flatIndex];
						flatIndex++;
					}
				}
				_numVals = _restHQData.NumOfSamples;
				int positiveLeadCount = 0;
				for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
				{
					ICMIData icmiData = _icmiData[k];
					icmiData.SetAbs(_restHQData.ICMIAbsData[k]);
					icmiData.SetRel(_restHQData.ICMIRelData[k]);
					icmiData.SetNoise(_restHQData.ICMINoiseData[k]);
					icmiData.SetMinNoiseIndx(_restHQData.ICMIMinNoiseIndx[k]);
					_restHQData.ICMIClassType[k] = 0;
					float leadThreshold = GetNewThreshold(_currSettings.RazThreshold);
					if (_restHQData.ICMIRelData[k] >= leadThreshold)
					{
						_restHQData.ICMIClassType[k] = 1;
						positiveLeadCount++;
					}
					else if (_restHQData.ICMIRelData[k] >= BSPAppSettings.HQ_Borderline)
					{
						_restHQData.ICMIClassType[k] = 2;
					}
					icmiData.SetLeadStatus(_restHQData.ICMIClassType[k]);
				}
				if (_relQRSPos[1] - _relQRSPos[0] > _currSettings.MaxQRS)
				{
					_restHQData.ICMIDiagCode = 1;
				}
				else if (_restHQData.ICMIDiagCode == 11 && positiveLeadCount < _currSettings.MinPositiveLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_NEGATIVE;
				}
				else if (_restHQData.ICMIDiagCode == 10 && positiveLeadCount >= _currSettings.MinPositiveLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE;
				}
				else if (_restHQData.ICMIDiagCode == 7 && positiveLeadCount >= BSPAppSettings.HQ_MinPosLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE;
				}
				else
				{
					Summary = (RMS_SUMMARY)Enum.Parse(typeof(RMS_SUMMARY), _restHQData.ICMIDiagCode.ToString());
				}
			}
		}

		public override bool Init()
		{
			base.Init();
			_numVals = 0;
			_countPerRestAnalysis = 0;
			_lastQRSResponse = 0;
			_finalRep = false;
			_diagCode = 0;
			if (_HFVals[0] == null || _HFVals[0].Length != HF_DATA_LEN)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					_HFVals[i] = new float[HF_DATA_LEN];
					_EnvVals[i] = new float[HF_DATA_LEN];
				}
			}
			for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
			{
				for (int k = 0; k < HF_DATA_LEN; k++)
				{
					_HFVals[j][k] = float.NaN;
					_EnvVals[j][k] = float.NaN;
				}
			}
			for (int l = 0; l < HF_DATA_LEN; l++)
			{
				_tmpHFLeadData[l] = float.NaN;
				_tmpEnvLeadData[l] = float.NaN;
			}
			for (int m = 0; m < BSPAppSettings.NUM_LEADS; m++)
			{
				_icmiData[m] = new ICMIData();
			}
			_restHQData.ECGHFData = new float[BSPAppSettings.NUM_LEADS * HF_DATA_LEN];
			_restHQData.EnvelopeData = new float[BSPAppSettings.NUM_LEADS * HF_DATA_LEN];
			_restHQData.RAZData = new float[BSPAppSettings.NUM_LEADS * HF_DATA_LEN];
			_restHQData.ICMIRelData = new float[BSPAppSettings.NUM_LEADS];
			_restHQData.ICMIAbsData = new float[BSPAppSettings.NUM_LEADS];
			_restHQData.ICMINoiseData = new float[BSPAppSettings.NUM_LEADS];
			_restHQData.ICMIMinNoiseIndx = new int[BSPAppSettings.NUM_LEADS];
			_restHQData.ICMIClassType = new int[BSPAppSettings.NUM_LEADS];
			if (_longAveECGData == null)
			{
				_longAveECGData = new LongAveECGData();
			}
			_longAveECGData.Data = new float[BSPAppSettings.NUM_LEADS * BSPAppSettings.LONG_AVE_LEN];
			return true;
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is AnalyzedDataEvent)
			{
				_ = ((AnalyzedDataEvent)e).SegmentData;
				AddData(initCurrIndex: true, save: true);
			}
		}

		public void RecalculateData(bool bStartTime)
		{
			if (DataManager.GetInstance().AveECGHandler.IsValidNumberOfSegments)
			{
				CalcICMIAlg();
				HQDataEvent hQDataEvent = new HQDataEvent(107, positiveLeads: false);
				hQDataEvent.ReCalc = bStartTime;
				EventsManager.GetInstance().Publish(hQDataEvent);
			}
			else
			{
				_diagCode = 2;
				Summary = RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_ECG_DATA;
			}
		}

		public unsafe bool CalcICMIAlg()
		{
			DataManager dataManager = DataManager.GetInstance();
			ArrayList allSingleAveData = dataManager.AveECGHandler.GetAllSingleAveData();
			if (allSingleAveData.Count == 0)
			{
				return false;
			}
			int segmentCount = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
			int aveECGSize = EngineSettings.ES_SIZE_AVE_ECG;
			float[][] aveECGBuffers = new float[segmentCount][];
			for (int i = 0; i < segmentCount; i++)
			{
				aveECGBuffers[i] = new float[aveECGSize];
			}
			int[] complexCounts = new int[segmentCount];
			int leadStride = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
			if (_editRelQRSPos[0] != -1000)
			{
				_relQRSPos = _editRelQRSPos;
			}
			for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
			{
				int segmentIndex = 0;
				int blockCount = 0;
				foreach (SingleAveECGData singleAveData in allSingleAveData)
				{
					float[] data = singleAveData.Data;
					int dataLength = data.Length;
					blockCount += singleAveData.NumBlocks;
					int[] numComplex = singleAveData.NumComplex;
					int blockIndex = 0;
					for (int k = j * EngineSettings.ES_SIZE_AVE_ECG; k < dataLength; k += leadStride)
					{
						fixed (float* ptr = &data[k])
						{
							Marshal.Copy((IntPtr)ptr, aveECGBuffers[segmentIndex], 0, EngineSettings.ES_SIZE_AVE_ECG);
						}
						complexCounts[segmentIndex] = numComplex[j + blockIndex * BSPAppSettings.NUM_LEADS];
						segmentIndex++;
						blockIndex++;
					}
				}
				fixed (int* qrs = &_relQRSPos[0])
				{
					RCQAvgECG rcqResult = dataManager.HyperQEngine.CalcICMI(aveECGBuffers, complexCounts, blockCount, qrs, useSingleAvg: true, j);
					float* hFData = rcqResult.GetHFData();
					float* icmiEnv = rcqResult.GetIcmiEnv();
					for (int l = 0; l < HF_DATA_LEN; l++)
					{
						_HFVals[j][l] = hFData[l];
						_EnvVals[j][l] = icmiEnv[l];
					}
					_icmiData[j].SetAbs(rcqResult.GetAbsICMI());
					_icmiData[j].SetRel(rcqResult.GetRelICMI());
					_icmiData[j].SetNoise(rcqResult.GetICMINoise());
					_icmiData[j].SetMinNoiseIndx(rcqResult.GetMinNoiseIndx());
					_icmiData[j].SetLeadStatus(rcqResult.GetICMIStatus());
					if (BSPAppSettings.UseCustomICMI)
					{
						_icmiData[j].SetRel(CalcRelICMIFromEnvelope(j, _EnvVals[j], GetRQI()));
					}
				}
			}
			GetICMIDiagnosis();
			return false;
		}

		// Custom relative-ICMI: the PrintPlugin self-developed index ("自研指数")
		// Invoked once per lead from CalcICMIAlg (only when USE_CUSTOM_ICMI is true),
		// AFTER the native engine has populated the default ICMI. The value returned
		// here replaces the engine's relative ICMI - i.e. the number the
		// threshold/borderline coloring and the P/N diagnosis are based on.
		//
		// envData : the lead's envelope, HF_DATA_LEN (500) samples. Positions outside
		//           the valid QRS window hold float.NaN.
		// rqi     : { start, end } sample indices of the valid window inside envData
		//           (from GetRQI); rqi[0] == 0 means there is no valid window.
		private float CalcRelICMIFromEnvelope(int lead, float[] envData, int[] rqi)
		{
			return SelfDevIndex.Compute(GetEnvData(lead));
		}

		public int GetICMIDiagnosis()
		{
			_diagCode = DataManager.GetInstance().HyperQEngine.GetICMIDiagnosis(_icmiData, TestManager.GetInstance().GetPatientAge());
			return _diagCode;
		}

		public float[] GetHFData(int lead)
		{
			if (_numVals > 0)
			{
				_icmiData[lead].GetMinNoiseIndx();
				_ = 0;
				for (int i = 0; i < HF_DATA_LEN; i++)
				{
					_tmpHFLeadData[i] = _HFVals[lead][i];
				}
			}
			return _tmpHFLeadData;
		}

		public float[] GetEnvData(int lead)
		{
			if (_numVals > 0)
			{
				_icmiData[lead].GetMinNoiseIndx();
				_ = 0;
				for (int i = 0; i < HF_DATA_LEN; i++)
				{
					float envValue = _EnvVals[lead][i];
					if (envValue > 100f || envValue < -100f)
					{
						envValue = 0f;
					}
					_tmpEnvLeadData[i] = envValue;
				}
			}
			return _tmpEnvLeadData;
		}

		public int[] GetRQI()
		{
			int[] rqi = new int[2];
			if (_relQRSPos[0] != 0)
			{
				rqi[0] = 200 + _relQRSPos[0];
				rqi[1] = 200 + _relQRSPos[1];
			}
			return rqi;
		}

		public float GetRelICMI(int lead)
		{
			return _icmiData[lead].GetRel();
		}

		public int GetStatusICMI(int lead)
		{
			GetCurrStatus(4);
			return _icmiData[lead].GetLeadStatus();
		}

		public unsafe void SaveLongAveECGData()
		{
			int flatIndex = 0;
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				float[] leadData = new float[BSPAppSettings.LONG_AVE_LEN];
				float* longAvePtr = DataManager.GetInstance().GetLongAveECGData(i);
				if (longAvePtr != null)
				{
					Marshal.Copy((IntPtr)longAvePtr, leadData, 0, BSPAppSettings.LONG_AVE_LEN);
				}
				for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
				{
					_longAveECGData.Data[flatIndex] = leadData[j];
					flatIndex++;
				}
			}
		}

		public override void Save()
		{
			GetCurrStatus(4);
			lock (_restHQData)
			{
				_ = HF_DATA_LEN;
				_ = BSPAppSettings.NUM_LEADS;
				int flatIndex = 0;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					for (int j = 0; j < HF_DATA_LEN; j++)
					{
						_restHQData.ECGHFData[flatIndex] = _HFVals[i][j];
						_restHQData.EnvelopeData[flatIndex] = _EnvVals[i][j];
						flatIndex++;
					}
				}
				_restHQData.NumOfSamples = _numVals;
				_restHQData.ICMIDiagCode = _diagCode;
				int positiveLeadCount = 0;
				for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
				{
					ICMIData icmiData = _icmiData[k];
					_restHQData.ICMIAbsData[k] = icmiData.GetAbs();
					_restHQData.ICMIRelData[k] = icmiData.GetRel();
					_restHQData.ICMINoiseData[k] = icmiData.GetNoise();
					_restHQData.ICMIMinNoiseIndx[k] = icmiData.GetMinNoiseIndx();
					_restHQData.ICMIClassType[k] = 0;
					float leadThreshold = GetNewThreshold(BSPAppSettings.HQ_RAZThreshold);
					if (_restHQData.ICMIRelData[k] >= leadThreshold)
					{
						_restHQData.ICMIClassType[k] = 1;
						positiveLeadCount++;
					}
					else if (_restHQData.ICMIRelData[k] >= BSPAppSettings.HQ_Borderline)
					{
						_restHQData.ICMIClassType[k] = 2;
					}
					icmiData.SetLeadStatus(_restHQData.ICMIClassType[k]);
				}
				if (_restHQData.ICMIDiagCode == 11 && positiveLeadCount < BSPAppSettings.HQ_MinPosLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_NEGATIVE;
				}
				else if (_restHQData.ICMIDiagCode == 10 && positiveLeadCount >= BSPAppSettings.HQ_MinPosLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE;
				}
				else if (_restHQData.ICMIDiagCode == 7 && positiveLeadCount >= BSPAppSettings.HQ_MinPosLeads)
				{
					Summary = RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE;
				}
				else
				{
					Summary = (RMS_SUMMARY)Enum.Parse(typeof(RMS_SUMMARY), _restHQData.ICMIDiagCode.ToString());
				}
			}
		}

		// Logged once per run: the age curve could not be computed and the plain threshold was used.
		private static bool _thresholdFallbackLogged;

		private float TryGetParam(int key, int defaultVal)
		{
			try
			{
				// The managed engine answers NaN, not an exception, for a parameter its current
				// table lacks (the Stress table has no 220-222): use the default then as well.
				float value = HyperQEngineAdaptor.GetInstance().GetParam(key);
				if (float.IsNaN(value) || float.IsInfinity(value))
				{
					LogThresholdFallback("engine parameter " + key + " is " + value + ", using " + defaultVal);
					return defaultVal;
				}
				return value;
			}
			catch
			{
				return defaultVal;
			}
		}

		private float GetNewThreshold(float razThreshold)
		{
			float steepness = TryGetParam(222, 10);
			float highThreshlod = TryGetParam(221, 12);
			float transitonAga = 1; // TryGetParam(220, 45);
			int patientAge = TestManager.GetInstance().GetPatientAge();
			float threshold = Math.Max(highThreshlod - (highThreshlod - razThreshold) / (1f + (float)Math.Exp(steepness * (transitonAga - (float)patientAge))), razThreshold);
			// Math.Max passes a NaN through, and "rel >= NaN" is false for every lead, which made
			// every 一级关注 lead a 二级关注 one (orange, never red) on a reopened test.
			if (float.IsNaN(threshold) || float.IsInfinity(threshold))
			{
				LogThresholdFallback("age-adjusted threshold is " + threshold + ", using HQ_RAZ_THRESHOLD " + razThreshold);
				return razThreshold;
			}
			return threshold;
		}

		private static void LogThresholdFallback(string message)
		{
			if (!_thresholdFallbackLogged)
			{
				_thresholdFallbackLogged = true;
				_log.Warn("Lead threshold: " + message + " (logged once)");
			}
		}

		public LEAD_STATUS GetLeadStatus(int lead)
		{
			int currStatus = GetCurrStatus(lead);
			if (currStatus > -1)
			{
				return (LEAD_STATUS)currStatus;
			}
			return LEAD_STATUS.NA;
		}

		public int GetCurrStatus(int lead)
		{
			return _icmiData[lead].GetLeadStatus();
		}

		private void AddData(bool initCurrIndex, bool save)
		{
			if (_lastQRSResponse != 1)
			{
				GetEngineQRSPosition();
			}
			if (_lastQRSResponse == 1 && _countPerRestAnalysis >= _REST_ANALYSIS_COUNT)
			{
				_countPerRestAnalysis = 0;
				_numVals++;
			}
			_countPerRestAnalysis++;
		}

		private unsafe void GetEngineQRSPosition()
		{
			_relQRSPos[0] = 0;
			_relQRSPos[1] = 0;
			if (_lastQRSResponse == 1)
			{
				return;
			}
			try
			{
				fixed (int* ptr = &_relQRSPos[0])
				{
					int originalPos = *ptr;
					_lastQRSResponse = DataManager.GetInstance().HyperQEngine.GetRelROI(ptr);
					if (*ptr != originalPos && *ptr != 0)
					{
						*ptr = *ptr;
					}
				}
			}
			catch (Exception ex)
			{
				_lastQRSResponse = 0;
				_log.Error(ex);
			}
		}
	}
}
