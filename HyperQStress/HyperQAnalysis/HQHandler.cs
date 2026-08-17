using System;
using System.Collections;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using HyperQAnalysis.Events;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class HQHandler : BaseDataHandler
	{
		public enum RMS_SUMMARY
		{
			INDEX_NOT_AVAILABLE = 1,
			INDEX_NOT_AVAILABLE_HR_INCREASE,
			INDEX_NOT_AVAILABLE_REST_ECG,
			INDEX_NOT_AVAILABLE_RECOVERY_ECG,
			INDEX_NOT_AVAILABLE_HR_INADEQUATE,
			INDEX_NOT_AVAILABLE_HR_INADEQUATE2,
			INDEX_NOT_AVAILABLE_ECG_INSUFFICIENT,
			INDEX_AVAILABLE1,
			INDEX_AVAILABLE2,
			INDEX_AVAILABLE_NEGATIVE,
			INDEX_AVAILABLE_POSITIVE,
			INDEX_EQUIVOCAL,
			INDEX_NOT_AVAILABLE_INVALID_TIME_FRAME,
			INDEX_AVAILABLE,
			INDEX_SUSPECTED_ECG_INSUFFICIENT
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(HQHandler));

		private RCQData _rcqData;

		private int _summaryType;

		private int[] _qrsPos = new int[2];

		private int _qrsDuration = 1;

		private int _lastQRSResponse;

		private LongAveECGData _longAveECGData = new LongAveECGData();

		private int[] _editRelQRSPos = new int[2] { -1000, 0 };

		private int _segmentShift;

		private float _summaryAdjParam;

		private readonly float[][] _rmsVals = new float[BSPAppSettings.NUM_LEADS][];

		private readonly float[][] _rmsNoiseVals = new float[BSPAppSettings.NUM_LEADS][];

		private readonly int MAP_DATA_SIZE = 22500;

		private int _mapDataCount;

		private HQTrend _hqTrend;

		public float GetMinRelReduction => _rcqData.GetMinRelReduction();

		public float GetMinAbsReduction => _rcqData.GetMinAbsReduction();

		public HQTrend HQTrend
		{
			get
			{
				return _hqTrend;
			}
			set
			{
				_hqTrend = value;
				_numVals = _hqTrend.NumOfSamples;
				_mapDataCount = _hqTrend.MapDataNumSamples;
				if (_rmsVals[0] == null || _rmsVals[0].Length < _numVals)
				{
					for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
					{
						_rmsVals[i] = new float[_numVals];
						_rmsNoiseVals[i] = new float[_numVals];
					}
				}
				float[] valData = _hqTrend.ValData;
				float[] noiseLevelData = _hqTrend.NoiseLevelData;
				int num = 0;
				for (int j = 0; j < _numVals; j++)
				{
					for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
					{
						if (valData != null)
						{
							_rmsVals[k][j] = valData[num];
						}
						if (noiseLevelData != null)
						{
							_rmsNoiseVals[k][j] = noiseLevelData[num];
						}
						num++;
					}
				}
			}
		}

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

		public int SummaryType => _summaryType;

		public int SegmentShift => _segmentShift;

		public int[] QrsPos
		{
			get
			{
				return _qrsPos;
			}
			set
			{
				_qrsPos = value;
			}
		}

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

		public float SummaryAdjParam => _summaryAdjParam;

		public override bool Init()
		{
			base.Init();
			_rcqData = null;
			_summaryType = -1;
			_summaryAdjParam = 0f;
			_mapDataCount = 0;
			_qrsDuration = 1;
			_lastQRSResponse = 0;
			int num = (int)HyperQEngineAdaptor.GetInstance().GetParam(EngineSettings.ES_AVERAGE_HQ);
			_segmentShift = (int)Math.Floor((double)num / 2.0);
			ReinitializeSpace();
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
				SegmentData segData = ((AnalyzedDataEvent)e).SegmentData;
				AddData(ref segData, initCurrIndex: true, save: true);
			}
		}

		public override bool Load(string testID)
		{
			_lastQRSResponse = 1;
			return true;
		}

		public void RecalculateData()
		{
			RecalcDataNoiseRedAlg();
			DataManager instance = DataManager.GetInstance();
			HRHandler hRHandler = instance.HRHandler;
			float[] noisyHRData = hRHandler.GetNoisyHRData();
			int algTargetHR = hRHandler.GetAlgTargetHR();
			_qrsPos[0] = TestManager.GetInstance().AnalysisTestInfo.QRSPos1;
			_qrsPos[1] = TestManager.GetInstance().AnalysisTestInfo.QRSPos2;
			if (_editRelQRSPos[0] != -1000)
			{
				_qrsPos = _editRelQRSPos;
				TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = _qrsPos[0];
				TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = _qrsPos[1];
			}
			_rcqData = instance.HyperQEngine.RecalcRCQ(_rmsVals, _rmsNoiseVals, noisyHRData, _qrsPos, TestManager.GetInstance().StartStress, TestManager.GetInstance().StartRecovery, algTargetHR, _numVals);
			_summaryType = _rcqData.GetInterpretationType();
			_summaryAdjParam = _rcqData.GetInterpretationAdjParam();
			Save();
			HQDataEvent hQDataEvent = new HQDataEvent(_numVals, positiveLeads: false);
			hQDataEvent.ReCalc = true;
			EventsManager.GetInstance().Publish(hQDataEvent);
		}

		public float GetRMSData(int lead, int index)
		{
			float result = float.NaN;
			if (_rmsVals[lead].Length > index)
			{
				result = _rmsVals[lead][index];
			}
			return result;
		}

		public float GetRMSNoiseData(int lead, int index)
		{
			float result = float.NaN;
			if (_rmsNoiseVals != null && _rmsNoiseVals[lead].Length > index)
			{
				result = _rmsNoiseVals[lead][index];
			}
			return result;
		}

		public float[] GetMapData(int lead, out int numSamples, out int height)
		{
			numSamples = 1;
			height = 1;
			if (_hqTrend != null)
			{
				numSamples = _mapDataCount + 1;
				height = GetMapSamplesToRead();
				switch (lead)
				{
				case 0:
					return _hqTrend.MapDataI;
				case 1:
					return _hqTrend.MapDataII;
				case 2:
					return _hqTrend.MapDataIII;
				case 3:
					return _hqTrend.MapDataaVR;
				case 4:
					return _hqTrend.MapDataaVL;
				case 5:
					return _hqTrend.MapDataaVF;
				case 6:
					return _hqTrend.MapDataV1;
				case 7:
					return _hqTrend.MapDataV2;
				case 8:
					return _hqTrend.MapDataV3;
				case 9:
					return _hqTrend.MapDataV4;
				case 10:
					return _hqTrend.MapDataV5;
				case 11:
					return _hqTrend.MapDataV6;
				}
			}
			return new float[1];
		}

		public float[] GetRMSData(int lead)
		{
			return _rmsVals[lead];
		}

		public int GetNumSegments()
		{
			return _hqTrend.NumOfSamples;
		}

		public float[] GetRMSNoiseData(int lead)
		{
			return _rmsNoiseVals[lead];
		}

		public float GetRCQDiff(int lead)
		{
			float result = float.NaN;
			if (_rcqData != null)
			{
				result = _rcqData.GetDiff(lead);
			}
			return result;
		}

		public int GetRCQMaxInd(int lead)
		{
			return _rcqData.GetMaxDiffInd(lead);
		}

		public int GetRCQMinInd(int lead)
		{
			return _rcqData.GetMinDiffInd(lead);
		}

		public float GetRCQRel(int lead)
		{
			float result = float.NaN;
			if (_rcqData != null)
			{
				result = _rcqData.GetRel(lead);
				result = (float.IsNaN(result) ? 0f : (result * 100f));
			}
			return result;
		}

		public LEAD_STATUS GetRMSStatus(int lead)
		{
			LEAD_STATUS result = LEAD_STATUS.NA;
			if (_rcqData != null)
			{
				result = (LEAD_STATUS)_rcqData.GetLeadStatus(lead);
			}
			return result;
		}

		public override void Save()
		{
			lock (_hqTrend)
			{
				for (int i = 0; i < _numVals; i++)
				{
					int num = i * BSPAppSettings.NUM_LEADS;
					for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
					{
						_hqTrend.ValData[num + j] = _rmsVals[j][i];
						_hqTrend.NoiseLevelData[num + j] = _rmsNoiseVals[j][i];
					}
				}
				_hqTrend.NumOfSamples = _numVals;
				_hqTrend.MapDataNumSamples = _mapDataCount;
			}
		}

		private unsafe void AddData(ref SegmentData segData, bool initCurrIndex, bool save)
		{
			int mapSamplesToRead = GetMapSamplesToRead();
			int num = _rmsVals[0].Length;
			if (num < _numVals)
			{
				num = Math.Max(2 * num, _numVals);
			}
			int num2 = _hqTrend.MapDataI.Length;
			if (mapSamplesToRead != 1 && num2 < mapSamplesToRead * _numVals)
			{
				num2 = Math.Max(2 * num2, mapSamplesToRead * _numVals);
			}
			ReallocateSpace(num, num2);
			int num3 = _numVals - 1 - SegmentShift;
			if (segData == null)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					if (initCurrIndex)
					{
						_rmsVals[i][_numVals - 1] = float.NaN;
						_rmsNoiseVals[i][_numVals - 1] = float.NaN;
					}
					if (num3 >= 0)
					{
						_rmsVals[i][num3] = float.NaN;
						_rmsNoiseVals[i][num3] = float.NaN;
					}
				}
			}
			else
			{
				for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
				{
					float rMSData = segData.GetRMSData(j);
					float noiseRMSData = segData.GetNoiseRMSData(j);
					if (initCurrIndex)
					{
						_rmsVals[j][_numVals - 1] = float.NaN;
						_rmsNoiseVals[j][_numVals - 1] = float.NaN;
					}
					if (num3 >= 0)
					{
						_rmsVals[j][num3] = rMSData;
						_rmsNoiseVals[j][num3] = noiseRMSData;
					}
				}
				if (mapSamplesToRead > 1)
				{
					int num4 = _mapDataCount * mapSamplesToRead;
					int num5 = num3 * mapSamplesToRead;
					for (int k = 0; k < mapSamplesToRead; k++)
					{
						if (num3 > 0)
						{
							_hqTrend.MapDataI[num5 + k] = segData.GetRMSMap(0)[k];
							_hqTrend.MapDataII[num5 + k] = segData.GetRMSMap(1)[k];
							_hqTrend.MapDataIII[num5 + k] = segData.GetRMSMap(2)[k];
							_hqTrend.MapDataaVR[num5 + k] = segData.GetRMSMap(3)[k];
							_hqTrend.MapDataaVL[num5 + k] = segData.GetRMSMap(4)[k];
							_hqTrend.MapDataaVF[num5 + k] = segData.GetRMSMap(5)[k];
							_hqTrend.MapDataV1[num5 + k] = segData.GetRMSMap(6)[k];
							_hqTrend.MapDataV2[num5 + k] = segData.GetRMSMap(7)[k];
							_hqTrend.MapDataV3[num5 + k] = segData.GetRMSMap(8)[k];
							_hqTrend.MapDataV4[num5 + k] = segData.GetRMSMap(9)[k];
							_hqTrend.MapDataV5[num5 + k] = segData.GetRMSMap(10)[k];
							_hqTrend.MapDataV6[num5 + k] = segData.GetRMSMap(11)[k];
						}
						if (initCurrIndex)
						{
							_hqTrend.MapDataI[num4 + k] = float.NaN;
							_hqTrend.MapDataII[num4 + k] = float.NaN;
							_hqTrend.MapDataIII[num4 + k] = float.NaN;
							_hqTrend.MapDataaVR[num4 + k] = float.NaN;
							_hqTrend.MapDataaVL[num4 + k] = float.NaN;
							_hqTrend.MapDataaVF[num4 + k] = float.NaN;
							_hqTrend.MapDataV1[num4 + k] = float.NaN;
							_hqTrend.MapDataV2[num4 + k] = float.NaN;
							_hqTrend.MapDataV3[num4 + k] = float.NaN;
							_hqTrend.MapDataV4[num4 + k] = float.NaN;
							_hqTrend.MapDataV5[num4 + k] = float.NaN;
							_hqTrend.MapDataV6[num4 + k] = float.NaN;
						}
					}
				}
			}
			GetEngineQRSPosition();
			bool positiveLeads = IsPositive();
			HQDataEvent e = new HQDataEvent(_numVals, positiveLeads);
			EventsManager.GetInstance().Publish(e);
			_numVals++;
			_mapDataCount++;
		}

		private unsafe void RecalcDataNoiseRedAlg()
		{
			DataManager instance = DataManager.GetInstance();
			_ = new float[_hqTrend.NumOfSamples][];
			ArrayList allSingleAveData = instance.AveECGHandler.GetAllSingleAveData();
			int num = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
			int eS_SIZE_AVE_ECG = EngineSettings.ES_SIZE_AVE_ECG;
			float[][] array = new float[num][];
			for (int i = 0; i < num; i++)
			{
				array[i] = new float[eS_SIZE_AVE_ECG];
			}
			int[] array2 = new int[num];
			int num2 = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
			for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
			{
				int num3 = 0;
				foreach (SingleAveECGData item in allSingleAveData)
				{
					float[] data = item.Data;
					int num4 = data.Length;
					int[] numComplex = item.NumComplex;
					int num5 = 0;
					for (int k = j * EngineSettings.ES_SIZE_AVE_ECG; k < num4; k += num2)
					{
						fixed (float* ptr = &data[k])
						{
							Marshal.Copy((IntPtr)ptr, array[num3], 0, EngineSettings.ES_SIZE_AVE_ECG);
						}
						array2[num3] = numComplex[j + num5 * BSPAppSettings.NUM_LEADS];
						num3++;
						num5++;
					}
				}
				AnalysisTestInfo analysisTestInfo = TestManager.GetInstance().AnalysisTestInfo;
				fixed (int* qrs = &(new int[2] { analysisTestInfo.QRSPos1, analysisTestInfo.QRSPos2 })[0])
				{
					RCQAvgECG rCQAvgECG = instance.HyperQEngine.RecalcRCQWithNoiseRed(array, array2, num3, qrs);
					float* rMS = rCQAvgECG.GetRMS();
					float* noiseRMS = rCQAvgECG.GetNoiseRMS();
					for (int l = 0; l < num3; l++)
					{
						_rmsVals[j][l] = rMS[l];
						_rmsNoiseVals[j][l] = noiseRMS[l];
					}
				}
			}
		}

		private bool IsPositive()
		{
			return false;
		}

		private int GetMapSamplesToRead()
		{
			if (_qrsDuration == 1 && _lastQRSResponse == 1)
			{
				_qrsDuration = TestManager.GetInstance().GetQRSDuration();
				if (_qrsDuration < 1)
				{
					_qrsDuration = 1;
					_log.Debug("GetMapSamplesToRead: QRS duration not defined");
				}
			}
			return _qrsDuration;
		}

		private void ReinitializeSpace()
		{
			if (_hqTrend != null)
			{
				_hqTrend.NumOfSamples = 0;
				_hqTrend.MapDataNumSamples = 0;
			}
			else
			{
				_hqTrend = new HQTrend();
				int num = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
				_hqTrend.ValData = new float[num];
				_hqTrend.NoiseLevelData = new float[num];
				_hqTrend.MapDataI = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataII = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataIII = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVR = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVL = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVF = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV1 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV2 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV3 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV4 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV5 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV6 = new float[MAP_DATA_SIZE];
			}
			if (_rmsVals[0] == null || _rmsVals[0].Length != BaseDataHandler.MAX_DATA_LEN)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					_rmsVals[i] = new float[BaseDataHandler.MAX_DATA_LEN];
					_rmsNoiseVals[i] = new float[BaseDataHandler.MAX_DATA_LEN];
				}
			}
			int num2 = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
			if (_hqTrend.ValData == null || _hqTrend.ValData.Length != num2)
			{
				_hqTrend.ValData = new float[num2];
				_hqTrend.NoiseLevelData = new float[num2];
			}
			if (_hqTrend.MapDataI == null || _hqTrend.MapDataI.Length != MAP_DATA_SIZE)
			{
				_hqTrend.MapDataI = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataII = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataIII = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVR = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVL = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataaVF = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV1 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV2 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV3 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV4 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV5 = new float[MAP_DATA_SIZE];
				_hqTrend.MapDataV6 = new float[MAP_DATA_SIZE];
			}
			for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
			{
				for (int k = 0; k < BaseDataHandler.MAX_DATA_LEN; k++)
				{
					_rmsVals[j][k] = float.NaN;
					_rmsNoiseVals[j][k] = float.NaN;
				}
			}
			for (int l = 0; l < MAP_DATA_SIZE; l++)
			{
				_hqTrend.MapDataI[l] = float.NaN;
				_hqTrend.MapDataII[l] = float.NaN;
				_hqTrend.MapDataIII[l] = float.NaN;
				_hqTrend.MapDataaVR[l] = float.NaN;
				_hqTrend.MapDataaVL[l] = float.NaN;
				_hqTrend.MapDataaVF[l] = float.NaN;
				_hqTrend.MapDataV1[l] = float.NaN;
				_hqTrend.MapDataV2[l] = float.NaN;
				_hqTrend.MapDataV3[l] = float.NaN;
				_hqTrend.MapDataV4[l] = float.NaN;
				_hqTrend.MapDataV5[l] = float.NaN;
				_hqTrend.MapDataV6[l] = float.NaN;
			}
		}

		public unsafe void SaveLongAveECGData()
		{
			int num = 0;
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				float[] array = new float[BSPAppSettings.LONG_AVE_LEN];
				Marshal.Copy((IntPtr)DataManager.GetInstance().GetLongAveECGData(i), array, 0, BSPAppSettings.LONG_AVE_LEN);
				for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
				{
					_longAveECGData.Data[num] = array[j];
					num++;
				}
			}
		}

		private void ReallocateSpace(int lengthOfALead, int lengthOfAMap)
		{
			int num = _rmsVals[0].Length;
			int num2 = _hqTrend.ValData.Length;
			int num3 = _hqTrend.MapDataI.Length;
			if (num < lengthOfALead)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					Array.Resize(ref _rmsVals[i], lengthOfALead);
					Array.Resize(ref _rmsNoiseVals[i], lengthOfALead);
				}
			}
			int num4 = BSPAppSettings.NUM_LEADS * lengthOfALead;
			if (num2 < num4)
			{
				float[] array = _hqTrend.ValData;
				float[] array2 = _hqTrend.NoiseLevelData;
				Array.Resize(ref array, num4);
				Array.Resize(ref array2, num4);
				_hqTrend.ValData = array;
				_hqTrend.NoiseLevelData = array2;
			}
			if (num3 < lengthOfAMap)
			{
				float[] array3 = _hqTrend.MapDataI;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataI = array3;
				array3 = _hqTrend.MapDataII;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataII = array3;
				array3 = _hqTrend.MapDataIII;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataIII = array3;
				array3 = _hqTrend.MapDataaVR;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataaVR = array3;
				array3 = _hqTrend.MapDataaVL;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataaVL = array3;
				array3 = _hqTrend.MapDataaVF;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataaVF = array3;
				array3 = _hqTrend.MapDataV1;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV1 = array3;
				array3 = _hqTrend.MapDataV2;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV2 = array3;
				array3 = _hqTrend.MapDataV3;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV3 = array3;
				array3 = _hqTrend.MapDataV4;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV4 = array3;
				array3 = _hqTrend.MapDataV5;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV5 = array3;
				array3 = _hqTrend.MapDataV6;
				Array.Resize(ref array3, lengthOfAMap);
				_hqTrend.MapDataV6 = array3;
			}
			if (num < lengthOfALead)
			{
				for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
				{
					for (int k = num; k < lengthOfALead; k++)
					{
						_rmsVals[j][k] = float.NaN;
						_rmsNoiseVals[j][k] = float.NaN;
					}
				}
			}
			if (num3 < lengthOfAMap)
			{
				for (int l = num3; l < lengthOfAMap; l++)
				{
					_hqTrend.MapDataI[l] = float.NaN;
					_hqTrend.MapDataII[l] = float.NaN;
					_hqTrend.MapDataIII[l] = float.NaN;
					_hqTrend.MapDataaVR[l] = float.NaN;
					_hqTrend.MapDataaVL[l] = float.NaN;
					_hqTrend.MapDataaVF[l] = float.NaN;
					_hqTrend.MapDataV1[l] = float.NaN;
					_hqTrend.MapDataV2[l] = float.NaN;
					_hqTrend.MapDataV3[l] = float.NaN;
					_hqTrend.MapDataV4[l] = float.NaN;
					_hqTrend.MapDataV5[l] = float.NaN;
					_hqTrend.MapDataV6[l] = float.NaN;
				}
			}
		}

		private unsafe void GetEngineQRSPosition()
		{
			int[] array = new int[2]
			{
				TestManager.GetInstance().AnalysisTestInfo.QRSPos1,
				TestManager.GetInstance().AnalysisTestInfo.QRSPos2
			};
			if (_lastQRSResponse == 1)
			{
				return;
			}
			try
			{
				fixed (int* ptr = &array[0])
				{
					_lastQRSResponse = DataManager.GetInstance().HyperQEngine.GetRelROI(ptr);
					TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = *ptr;
					TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = ptr[1];
				}
			}
			catch (Exception message)
			{
				TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = EngineSettings.ES_INVALID_ROI;
				TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = EngineSettings.ES_INVALID_ROI;
				_lastQRSResponse = 0;
				_log.Error(message);
			}
		}
	}
}
