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
				int dataIndex = 0;
				for (int j = 0; j < _numVals; j++)
				{
					for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
					{
						if (valData != null)
						{
							_rmsVals[k][j] = valData[dataIndex];
						}
						if (noiseLevelData != null)
						{
							_rmsNoiseVals[k][j] = noiseLevelData[dataIndex];
						}
						dataIndex++;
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
			int averageHQ = (int)HyperQEngineAdaptor.GetInstance().GetParam(EngineSettings.ES_AVERAGE_HQ);
			_segmentShift = (int)Math.Floor((double)averageHQ / 2.0);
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
			float rmsValue = float.NaN;
			if (_rmsVals[lead].Length > index)
			{
				rmsValue = _rmsVals[lead][index];
			}
			return rmsValue;
		}

		public float GetRMSNoiseData(int lead, int index)
		{
			float noiseValue = float.NaN;
			if (_rmsNoiseVals != null && _rmsNoiseVals[lead].Length > index)
			{
				noiseValue = _rmsNoiseVals[lead][index];
			}
			return noiseValue;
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
			float diff = float.NaN;
			if (_rcqData != null)
			{
				diff = _rcqData.GetDiff(lead);
			}
			return diff;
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
			float rel = float.NaN;
			if (_rcqData != null)
			{
				rel = _rcqData.GetRel(lead);
				rel = (float.IsNaN(rel) ? 0f : (rel * 100f));
			}
			return rel;
		}

		public LEAD_STATUS GetRMSStatus(int lead)
		{
			LEAD_STATUS status = LEAD_STATUS.NA;
			if (_rcqData != null)
			{
				status = (LEAD_STATUS)_rcqData.GetLeadStatus(lead);
			}
			return status;
		}

		public override void Save()
		{
			lock (_hqTrend)
			{
				for (int i = 0; i < _numVals; i++)
				{
					int rowOffset = i * BSPAppSettings.NUM_LEADS;
					for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
					{
						_hqTrend.ValData[rowOffset + j] = _rmsVals[j][i];
						_hqTrend.NoiseLevelData[rowOffset + j] = _rmsNoiseVals[j][i];
					}
				}
				_hqTrend.NumOfSamples = _numVals;
				_hqTrend.MapDataNumSamples = _mapDataCount;
			}
		}

		private unsafe void AddData(ref SegmentData segData, bool initCurrIndex, bool save)
		{
			int mapSamplesToRead = GetMapSamplesToRead();
			int leadLength = _rmsVals[0].Length;
			if (leadLength < _numVals)
			{
				leadLength = Math.Max(2 * leadLength, _numVals);
			}
			int mapLength = _hqTrend.MapDataI.Length;
			if (mapSamplesToRead != 1 && mapLength < mapSamplesToRead * _numVals)
			{
				mapLength = Math.Max(2 * mapLength, mapSamplesToRead * _numVals);
			}
			ReallocateSpace(leadLength, mapLength);
			int targetIndex = _numVals - 1 - SegmentShift;
			if (segData == null)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					if (initCurrIndex)
					{
						_rmsVals[i][_numVals - 1] = float.NaN;
						_rmsNoiseVals[i][_numVals - 1] = float.NaN;
					}
					if (targetIndex >= 0)
					{
						_rmsVals[i][targetIndex] = float.NaN;
						_rmsNoiseVals[i][targetIndex] = float.NaN;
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
					if (targetIndex >= 0)
					{
						_rmsVals[j][targetIndex] = rMSData;
						_rmsNoiseVals[j][targetIndex] = noiseRMSData;
					}
				}
				if (mapSamplesToRead > 1)
				{
					int nextMapOffset = _mapDataCount * mapSamplesToRead;
					int targetMapOffset = targetIndex * mapSamplesToRead;
					for (int k = 0; k < mapSamplesToRead; k++)
					{
						if (targetIndex > 0)
						{
							_hqTrend.MapDataI[targetMapOffset + k] = segData.GetRMSMap(0)[k];
							_hqTrend.MapDataII[targetMapOffset + k] = segData.GetRMSMap(1)[k];
							_hqTrend.MapDataIII[targetMapOffset + k] = segData.GetRMSMap(2)[k];
							_hqTrend.MapDataaVR[targetMapOffset + k] = segData.GetRMSMap(3)[k];
							_hqTrend.MapDataaVL[targetMapOffset + k] = segData.GetRMSMap(4)[k];
							_hqTrend.MapDataaVF[targetMapOffset + k] = segData.GetRMSMap(5)[k];
							_hqTrend.MapDataV1[targetMapOffset + k] = segData.GetRMSMap(6)[k];
							_hqTrend.MapDataV2[targetMapOffset + k] = segData.GetRMSMap(7)[k];
							_hqTrend.MapDataV3[targetMapOffset + k] = segData.GetRMSMap(8)[k];
							_hqTrend.MapDataV4[targetMapOffset + k] = segData.GetRMSMap(9)[k];
							_hqTrend.MapDataV5[targetMapOffset + k] = segData.GetRMSMap(10)[k];
							_hqTrend.MapDataV6[targetMapOffset + k] = segData.GetRMSMap(11)[k];
						}
						if (initCurrIndex)
						{
							_hqTrend.MapDataI[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataII[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataIII[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataaVR[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataaVL[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataaVF[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV1[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV2[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV3[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV4[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV5[nextMapOffset + k] = float.NaN;
							_hqTrend.MapDataV6[nextMapOffset + k] = float.NaN;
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
			int numBlocks = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
			int aveEcgSize = EngineSettings.ES_SIZE_AVE_ECG;
			float[][] aveEcgBlocks = new float[numBlocks][];
			for (int i = 0; i < numBlocks; i++)
			{
				aveEcgBlocks[i] = new float[aveEcgSize];
			}
			int[] complexCounts = new int[numBlocks];
			int leadBlockStride = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
			for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
			{
				int blockIndex = 0;
				foreach (SingleAveECGData singleAveData in allSingleAveData)
				{
					float[] data = singleAveData.Data;
					int dataLength = data.Length;
					int[] numComplex = singleAveData.NumComplex;
					int segmentIndex = 0;
					for (int k = j * EngineSettings.ES_SIZE_AVE_ECG; k < dataLength; k += leadBlockStride)
					{
						fixed (float* dataPtr = &data[k])
						{
							Marshal.Copy((IntPtr)dataPtr, aveEcgBlocks[blockIndex], 0, EngineSettings.ES_SIZE_AVE_ECG);
						}
						complexCounts[blockIndex] = numComplex[j + segmentIndex * BSPAppSettings.NUM_LEADS];
						blockIndex++;
						segmentIndex++;
					}
				}
				AnalysisTestInfo analysisTestInfo = TestManager.GetInstance().AnalysisTestInfo;
				fixed (int* qrs = &(new int[2] { analysisTestInfo.QRSPos1, analysisTestInfo.QRSPos2 })[0])
				{
					RCQAvgECG rCQAvgECG = instance.HyperQEngine.RecalcRCQWithNoiseRed(aveEcgBlocks, complexCounts, blockIndex, qrs);
					float* rMS = rCQAvgECG.GetRMS();
					float* noiseRMS = rCQAvgECG.GetNoiseRMS();
					for (int l = 0; l < blockIndex; l++)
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
				int trendDataLength = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
				_hqTrend.ValData = new float[trendDataLength];
				_hqTrend.NoiseLevelData = new float[trendDataLength];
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
			int valDataLength = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
			if (_hqTrend.ValData == null || _hqTrend.ValData.Length != valDataLength)
			{
				_hqTrend.ValData = new float[valDataLength];
				_hqTrend.NoiseLevelData = new float[valDataLength];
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
			int dataIndex = 0;
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				float[] leadData = new float[BSPAppSettings.LONG_AVE_LEN];
				Marshal.Copy((IntPtr)DataManager.GetInstance().GetLongAveECGData(i), leadData, 0, BSPAppSettings.LONG_AVE_LEN);
				for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
				{
					_longAveECGData.Data[dataIndex] = leadData[j];
					dataIndex++;
				}
			}
		}

		private void ReallocateSpace(int lengthOfALead, int lengthOfAMap)
		{
			int currentLeadLength = _rmsVals[0].Length;
			int currentValLength = _hqTrend.ValData.Length;
			int currentMapLength = _hqTrend.MapDataI.Length;
			if (currentLeadLength < lengthOfALead)
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					Array.Resize(ref _rmsVals[i], lengthOfALead);
					Array.Resize(ref _rmsNoiseVals[i], lengthOfALead);
				}
			}
			int newValLength = BSPAppSettings.NUM_LEADS * lengthOfALead;
			if (currentValLength < newValLength)
			{
				float[] valData = _hqTrend.ValData;
				float[] noiseData = _hqTrend.NoiseLevelData;
				Array.Resize(ref valData, newValLength);
				Array.Resize(ref noiseData, newValLength);
				_hqTrend.ValData = valData;
				_hqTrend.NoiseLevelData = noiseData;
			}
			if (currentMapLength < lengthOfAMap)
			{
				float[] mapData = _hqTrend.MapDataI;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataI = mapData;
				mapData = _hqTrend.MapDataII;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataII = mapData;
				mapData = _hqTrend.MapDataIII;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataIII = mapData;
				mapData = _hqTrend.MapDataaVR;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataaVR = mapData;
				mapData = _hqTrend.MapDataaVL;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataaVL = mapData;
				mapData = _hqTrend.MapDataaVF;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataaVF = mapData;
				mapData = _hqTrend.MapDataV1;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV1 = mapData;
				mapData = _hqTrend.MapDataV2;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV2 = mapData;
				mapData = _hqTrend.MapDataV3;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV3 = mapData;
				mapData = _hqTrend.MapDataV4;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV4 = mapData;
				mapData = _hqTrend.MapDataV5;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV5 = mapData;
				mapData = _hqTrend.MapDataV6;
				Array.Resize(ref mapData, lengthOfAMap);
				_hqTrend.MapDataV6 = mapData;
			}
			if (currentLeadLength < lengthOfALead)
			{
				for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
				{
					for (int k = currentLeadLength; k < lengthOfALead; k++)
					{
						_rmsVals[j][k] = float.NaN;
						_rmsNoiseVals[j][k] = float.NaN;
					}
				}
			}
			if (currentMapLength < lengthOfAMap)
			{
				for (int l = currentMapLength; l < lengthOfAMap; l++)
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
			int[] qrsPos = new int[2]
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
				fixed (int* qrsPtr = &qrsPos[0])
				{
					_lastQRSResponse = DataManager.GetInstance().HyperQEngine.GetRelROI(qrsPtr);
					TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = *qrsPtr;
					TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = qrsPtr[1];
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
