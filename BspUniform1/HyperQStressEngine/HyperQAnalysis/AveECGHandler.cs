namespace HyperQAnalysis
{
    using AlgorithmInterface;
    using HyperQAnalysis.Events;
    using HyperQAnalysis.Settings;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections;
    using System.Runtime.InteropServices;

    public class AveECGHandler : BaseDataHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(AveECGHandler));
        public static int NUM_BLOCKS_BY_SINGLE_OBJECT = 30;
        private readonly float[][] _aveData = new float[BSPAppSettings.NUM_LEADS][];
        private readonly int[] _numComplex = new int[BSPAppSettings.NUM_LEADS];
        private int _nSegment;
        private AveECGHeader _aveECGHeader;
        private int[] _relQRSPos = new int[2];
        private ArrayList _singleAvgData = new ArrayList();

        public AveECGHandler()
        {
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                this._aveData[i] = new float[EngineSettings.ES_SIZE_AVE_ECG];
            }
        }

        private void AddData(SegmentData segmentData)
        {
            this._nSegment = segmentData.GetNumSegment();
            this.SaveHeader();
            this.GetAveData(segmentData);
            this.SaveAveData();
        }

        public void Foo()
        {
            float single1 = this._aveData[0][0];
        }

        public ArrayList GetAllSingleAveData()
        {
            return this._singleAvgData;
        }

        private unsafe void GetAveData(SegmentData segmentData)
        {
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                Marshal.Copy((IntPtr) segmentData.GetAveECGData(i), this._aveData[i], 0, EngineSettings.ES_SIZE_AVE_ECG);
                this._numComplex[i] = segmentData.GetNumComplex(i);
            }
        }

        public override bool Init()
        {
            try
            {
                base.Init();
                this.InitAVEPersistence();
                this._nSegment = 0;
                return true;
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                return false;
            }
        }

        private void InitAVEPersistence()
        {
            if (this._aveECGHeader == null)
            {
                this._aveECGHeader = new AveECGHeader();
                this._aveECGHeader.RestData = new float[EngineSettings.ES_SIZE_LONG_AVE_ECG * BSPAppSettings.NUM_LEADS];
                this._aveECGHeader.RestIndex = new int[BSPAppSettings.NUM_LEADS];
            }
            else
            {
                for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
                {
                    for (int k = 0; k < EngineSettings.ES_SIZE_LONG_AVE_ECG; k++)
                    {
                        this._aveECGHeader.RestData[(EngineSettings.ES_SIZE_LONG_AVE_ECG * j) + k] = float.NaN;
                    }
                }
            }
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                this._aveECGHeader.RestIndex[i] = 0;
            }
            this._aveECGHeader.InitMngFields();
            this._singleAvgData.Clear();
        }

        public override bool Load(string testID)
        {
            return true;
        }

        public override void Save()
        {
        }

        private void SaveAveData()
        {
            try
            {
                if ((this._nSegment % NUM_BLOCKS_BY_SINGLE_OBJECT) == 1)
                {
                    SingleAveECGData data2 = new SingleAveECGData {
                        Data = new float[(EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS) * NUM_BLOCKS_BY_SINGLE_OBJECT],
                        NumComplex = new int[BSPAppSettings.NUM_LEADS * NUM_BLOCKS_BY_SINGLE_OBJECT]
                    };
                    data2.InitMngFields();
                    data2.Row = ((this._nSegment - 1) / NUM_BLOCKS_BY_SINGLE_OBJECT) + 1;
                    this._singleAvgData.Add(data2);
                }
                SingleAveECGData data = (SingleAveECGData) this._singleAvgData[this._singleAvgData.Count - 1];
                data.NumBlocks = ((this._nSegment - 1) % NUM_BLOCKS_BY_SINGLE_OBJECT) + 1;
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    data.NumComplex[i + ((data.NumBlocks - 1) * BSPAppSettings.NUM_LEADS)] = this._numComplex[i];
                    Array.Copy(this._aveData[i], 0, data.Data, (i * EngineSettings.ES_SIZE_AVE_ECG) + (((data.NumBlocks - 1) * EngineSettings.ES_SIZE_AVE_ECG) * BSPAppSettings.NUM_LEADS), EngineSettings.ES_SIZE_AVE_ECG);
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
            }
        }

        private void SaveHeader()
        {
            if (this._aveECGHeader.IsNew)
            {
                this._aveECGHeader.InitMngFields();
                this._aveECGHeader.SinglePeakLocation = DataManager.GetInstance().HyperQEngine.GetPeakSingleECG();
                this._aveECGHeader.SingleSamplesPerBlock = EngineSettings.ES_SIZE_AVE_ECG;
                this._aveECGHeader.LongPeakLocation = DataManager.GetInstance().HyperQEngine.GetPeakLongECG();
                this._aveECGHeader.LongSamplesPerBlock = EngineSettings.ES_SIZE_LONG_AVE_ECG;
                this._aveECGHeader.ROIPos1 = EngineSettings.ES_INVALID_ROI;
                this._aveECGHeader.ROIPos2 = EngineSettings.ES_INVALID_ROI;
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    this._aveECGHeader.RestIndex[i] = 0;
                }
                for (int j = 0; j < (EngineSettings.ES_SIZE_LONG_AVE_ECG * BSPAppSettings.NUM_LEADS); j++)
                {
                    this._aveECGHeader.RestData[j] = float.NaN;
                }
                this._aveECGHeader.IsNew = false;
            }
        }

        public override void UpdateData(BaseEvent e)
        {
            if (e is AnalyzedDataEvent)
            {
                AnalyzedDataEvent event2 = (AnalyzedDataEvent) e;
                if (event2.SegmentData != null)
                {
                    this.AddData(event2.SegmentData);
                }
            }
        }
    }
}

