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
	public class AveECGHandler : BaseDataHandler
	{
		public delegate void QRSPosEvent(int[] qrsPos, bool cancelDrag);
		private static readonly ILog _log = LogManager.GetLogger(typeof(AveECGHandler));
		public static int NUM_BLOCKS_BY_SINGLE_OBJECT = 30;
		public static int MIN_NUM_OF_SEGMENTS = 4;
		private readonly float[][] _aveData = new float[BSPAppSettings.NUM_LEADS][];
		private readonly int[] _numComplex = new int[BSPAppSettings.NUM_LEADS];
		private int _nSegment;
		private AveECGHeader _aveECGHeader;
		private int[] _relQRSPos = new int[2];
		private ArrayList _singleAvgData = new ArrayList();

		public bool IsValidNumberOfSegments
		{
			get
			{
				if (_singleAvgData == null || _singleAvgData.Count <= 0 || ((SingleAveECGData)_singleAvgData[0]).NumBlocks < MIN_NUM_OF_SEGMENTS)
				{
					if (_singleAvgData != null)
					{
						return _singleAvgData.Count == 0;
					}
					return false;
				}
				return true;
			}
		}

		public event QRSPosEvent OnQRSPosChange;

		public AveECGHandler()
		{
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				_aveData[i] = new float[EngineSettings.ES_SIZE_AVE_ECG];
			}
		}

		public override bool Init()
		{
			try
			{
				base.Init();
				InitAVEPersistence();
				_nSegment = 0;
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public override void Save()
		{
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is AnalyzedDataEvent)
			{
				AnalyzedDataEvent analyzedDataEvent = (AnalyzedDataEvent)e;
				if (analyzedDataEvent.SegmentData != null)
				{
					AddData(analyzedDataEvent.SegmentData);
				}
			}
		}

		private void AddData(SegmentData segmentData)
		{
			_nSegment = segmentData.GetNumSegment();
			SaveHeader();
			GetAveData(segmentData);
			SaveAveData();
		}

		private unsafe void GetAveData(SegmentData segmentData)
		{
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				Marshal.Copy((IntPtr)segmentData.GetAveECGData(i), _aveData[i], 0, EngineSettings.ES_SIZE_AVE_ECG);
				_numComplex[i] = segmentData.GetNumComplex(i);
			}
		}

		private void SaveHeader()
		{
			if (_aveECGHeader.IsNew)
			{
				_aveECGHeader.InitMngFields();
				_aveECGHeader.SinglePeakLocation = DataManager.GetInstance().HyperQEngine.GetPeakSingleECG();
				_aveECGHeader.SingleSamplesPerBlock = EngineSettings.ES_SIZE_AVE_ECG;
				_aveECGHeader.LongPeakLocation = DataManager.GetInstance().HyperQEngine.GetPeakLongECG();
				_aveECGHeader.LongSamplesPerBlock = EngineSettings.ES_SIZE_LONG_AVE_ECG;
				_aveECGHeader.ROIPos1 = EngineSettings.ES_INVALID_ROI;
				_aveECGHeader.ROIPos2 = EngineSettings.ES_INVALID_ROI;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					_aveECGHeader.RestIndex[i] = 0;
				}
				for (int j = 0; j < EngineSettings.ES_SIZE_LONG_AVE_ECG * BSPAppSettings.NUM_LEADS; j++)
				{
					_aveECGHeader.RestData[j] = float.NaN;
				}
				_aveECGHeader.IsNew = false;
			}
		}

		private void SaveAveData()
		{
			try
			{
				if (_nSegment % NUM_BLOCKS_BY_SINGLE_OBJECT == 1)
				{
					SingleAveECGData newSingleAveData = new SingleAveECGData();
					newSingleAveData.Data = new float[EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS * NUM_BLOCKS_BY_SINGLE_OBJECT];
					newSingleAveData.NumComplex = new int[BSPAppSettings.NUM_LEADS * NUM_BLOCKS_BY_SINGLE_OBJECT];
					newSingleAveData.InitMngFields();
					newSingleAveData.Row = (_nSegment - 1) / NUM_BLOCKS_BY_SINGLE_OBJECT + 1;
					_singleAvgData.Add(newSingleAveData);
				}
				SingleAveECGData currentSingleAveData = (SingleAveECGData)_singleAvgData[_singleAvgData.Count - 1];
				currentSingleAveData.NumBlocks = (_nSegment - 1) % NUM_BLOCKS_BY_SINGLE_OBJECT + 1;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					currentSingleAveData.NumComplex[i + (currentSingleAveData.NumBlocks - 1) * BSPAppSettings.NUM_LEADS] = _numComplex[i];
					Array.Copy(_aveData[i], 0, currentSingleAveData.Data, i * EngineSettings.ES_SIZE_AVE_ECG + (currentSingleAveData.NumBlocks - 1) * EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS, EngineSettings.ES_SIZE_AVE_ECG);
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public ArrayList GetAllSingleAveData()
		{
			return _singleAvgData;
		}

		private void InitAVEPersistence()
		{
			if (_aveECGHeader == null)
			{
				_aveECGHeader = new AveECGHeader();
				_aveECGHeader.RestData = new float[EngineSettings.ES_SIZE_LONG_AVE_ECG * BSPAppSettings.NUM_LEADS];
				_aveECGHeader.RestIndex = new int[BSPAppSettings.NUM_LEADS];
			}
			else
			{
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					for (int j = 0; j < EngineSettings.ES_SIZE_LONG_AVE_ECG; j++)
					{
						_aveECGHeader.RestData[EngineSettings.ES_SIZE_LONG_AVE_ECG * i + j] = float.NaN;
					}
				}
			}
			for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
			{
				_aveECGHeader.RestIndex[k] = 0;
			}
			_aveECGHeader.InitMngFields();
			_singleAvgData.Clear();
		}

		public void CancelQRSDrag()
		{
			if (this.OnQRSPosChange != null)
			{
				this.OnQRSPosChange(_relQRSPos, cancelDrag: true);
			}
		}
	}
}
