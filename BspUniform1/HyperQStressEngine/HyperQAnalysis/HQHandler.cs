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

    public class HQHandler : BaseDataHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(HQHandler));
        private RCQData _rcqData;
        private int _summaryType;
        private int[] _qrsPos = new int[2];
        private int _qrsDuration = 1;
        private int _lastQRSResponse;
        private Persistence.DataObj.LongAveECGData _longAveECGData = new Persistence.DataObj.LongAveECGData();
        private int[] _editRelQRSPos;
        private int _segmentShift;
        private float _summaryAdjParam;
        private readonly float[][] _rmsVals;
        private readonly float[][] _rmsNoiseVals;
        private readonly int MAP_DATA_SIZE;
        private int _mapDataCount;
        private Persistence.DataObj.HQTrend _hqTrend;

        public HQHandler()
        {
            int[] numArray1 = new int[2];
            numArray1[0] = -1000;
            this._editRelQRSPos = numArray1;
            this._rmsVals = new float[BSPAppSettings.NUM_LEADS][];
            this._rmsNoiseVals = new float[BSPAppSettings.NUM_LEADS][];
            this.MAP_DATA_SIZE = 0x57e4;
        }

        private unsafe void AddData(ref SegmentData segData, bool initCurrIndex, bool save)
        {
            int mapSamplesToRead = this.GetMapSamplesToRead();
            int length = this._rmsVals[0].Length;
            if (length < base._numVals)
            {
                length = Math.Max(2 * length, base._numVals);
            }
            int lengthOfAMap = this._hqTrend.MapDataI.Length;
            if ((mapSamplesToRead != 1) && (lengthOfAMap < (mapSamplesToRead * base._numVals)))
            {
                lengthOfAMap = Math.Max((int) (2 * lengthOfAMap), (int) (mapSamplesToRead * base._numVals));
            }
            this.ReallocateSpace(length, lengthOfAMap);
            int index = (base._numVals - 1) - this.SegmentShift;
            if (segData == null)
            {
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    if (initCurrIndex)
                    {
                        this._rmsVals[i][base._numVals - 1] = float.NaN;
                        this._rmsNoiseVals[i][base._numVals - 1] = float.NaN;
                    }
                    if (index >= 0)
                    {
                        this._rmsVals[i][index] = float.NaN;
                        this._rmsNoiseVals[i][index] = float.NaN;
                    }
                }
            }
            else
            {
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    float rMSData = segData.GetRMSData(i);
                    float noiseRMSData = segData.GetNoiseRMSData(i);
                    if (initCurrIndex)
                    {
                        this._rmsVals[i][base._numVals - 1] = float.NaN;
                        this._rmsNoiseVals[i][base._numVals - 1] = float.NaN;
                    }
                    if (index >= 0)
                    {
                        this._rmsVals[i][index] = rMSData;
                        this._rmsNoiseVals[i][index] = noiseRMSData;
                    }
                }
                if (mapSamplesToRead > 1)
                {
                    int num9 = this._mapDataCount * mapSamplesToRead;
                    int num10 = index * mapSamplesToRead;
                    for (int j = 0; j < mapSamplesToRead; j++)
                    {
                        if (index > 0)
                        {
                            this._hqTrend.MapDataI[num10 + j] = segData.GetRMSMap(0)[j * 4];
                            this._hqTrend.MapDataII[num10 + j] = segData.GetRMSMap(1)[j * 4];
                            this._hqTrend.MapDataIII[num10 + j] = segData.GetRMSMap(2)[j * 4];
                            this._hqTrend.MapDataaVR[num10 + j] = segData.GetRMSMap(3)[j * 4];
                            this._hqTrend.MapDataaVL[num10 + j] = segData.GetRMSMap(4)[j * 4];
                            this._hqTrend.MapDataaVF[num10 + j] = segData.GetRMSMap(5)[j * 4];
                            this._hqTrend.MapDataV1[num10 + j] = segData.GetRMSMap(6)[j * 4];
                            this._hqTrend.MapDataV2[num10 + j] = segData.GetRMSMap(7)[j * 4];
                            this._hqTrend.MapDataV3[num10 + j] = segData.GetRMSMap(8)[j * 4];
                            this._hqTrend.MapDataV4[num10 + j] = segData.GetRMSMap(9)[j * 4];
                            this._hqTrend.MapDataV5[num10 + j] = segData.GetRMSMap(10)[j * 4];
                            this._hqTrend.MapDataV6[num10 + j] = segData.GetRMSMap(11)[j * 4];
                        }
                        if (initCurrIndex)
                        {
                            this._hqTrend.MapDataI[num9 + j] = float.NaN;
                            this._hqTrend.MapDataII[num9 + j] = float.NaN;
                            this._hqTrend.MapDataIII[num9 + j] = float.NaN;
                            this._hqTrend.MapDataaVR[num9 + j] = float.NaN;
                            this._hqTrend.MapDataaVL[num9 + j] = float.NaN;
                            this._hqTrend.MapDataaVF[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV1[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV2[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV3[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV4[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV5[num9 + j] = float.NaN;
                            this._hqTrend.MapDataV6[num9 + j] = float.NaN;
                        }
                    }
                }
            }
            this.GetEngineQRSPosition();
            bool positiveLeads = this.IsPositive();
            HQDataEvent e = new HQDataEvent(base._numVals, positiveLeads);
            EventsManager.GetInstance().Publish(e);
            base._numVals++;
            this._mapDataCount++;
        }

        private unsafe void GetEngineQRSPosition()
        {
            int[] numArray = new int[] { TestManager.GetInstance().AnalysisTestInfo.QRSPos1, TestManager.GetInstance().AnalysisTestInfo.QRSPos2 };
            if (this._lastQRSResponse != 1)
            {
                try
                {
                    fixed (int* numRef = numArray)
                    {
                        int* rOI = numRef;
                        this._lastQRSResponse = DataManager.GetInstance().HyperQEngine.GetRelROI(rOI);
                        TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = rOI[0];
                        TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = rOI[1];
                    }
                }
                catch (Exception exception)
                {
                    TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = EngineSettings.ES_INVALID_ROI;
                    TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = EngineSettings.ES_INVALID_ROI;
                    this._lastQRSResponse = 0;
                    _log.Error(exception);
                }
            }
        }

        public float[] GetMapData(int lead, out int numSamples, out int height)
        {
            numSamples = 1;
            height = 1;
            if (this._hqTrend != null)
            {
                numSamples = this._mapDataCount + 1;
                height = this.GetMapSamplesToRead();
                switch (lead)
                {
                    case 0:
                        return this._hqTrend.MapDataI;

                    case 1:
                        return this._hqTrend.MapDataII;

                    case 2:
                        return this._hqTrend.MapDataIII;

                    case 3:
                        return this._hqTrend.MapDataaVR;

                    case 4:
                        return this._hqTrend.MapDataaVL;

                    case 5:
                        return this._hqTrend.MapDataaVF;

                    case 6:
                        return this._hqTrend.MapDataV1;

                    case 7:
                        return this._hqTrend.MapDataV2;

                    case 8:
                        return this._hqTrend.MapDataV3;

                    case 9:
                        return this._hqTrend.MapDataV4;

                    case 10:
                        return this._hqTrend.MapDataV5;

                    case 11:
                        return this._hqTrend.MapDataV6;
                }
            }
            return new float[1];
        }

        private int GetMapSamplesToRead()
        {
            if ((this._qrsDuration == 1) && (this._lastQRSResponse == 1))
            {
                this._qrsDuration = TestManager.GetInstance().GetQRSDuration();
                if (this._qrsDuration < 1)
                {
                    this._qrsDuration = 1;
                    _log.Debug("GetMapSamplesToRead: QRS duration not defined");
                }
            }
            return this._qrsDuration;
        }

        public int GetNumSegments()
        {
            return this._hqTrend.NumOfSamples;
        }

        public float GetRCQDiff(int lead)
        {
            float naN = float.NaN;
            if (this._rcqData != null)
            {
                naN = this._rcqData.GetDiff(lead);
            }
            return naN;
        }

        public int GetRCQMaxInd(int lead)
        {
            return this._rcqData.GetMaxDiffInd(lead);
        }

        public int GetRCQMinInd(int lead)
        {
            return this._rcqData.GetMinDiffInd(lead);
        }

        public float GetRCQRel(int lead)
        {
            float naN = float.NaN;
            if (this._rcqData == null)
            {
                return naN;
            }
            naN = this._rcqData.GetRel(lead);
            if (!float.IsNaN(naN))
            {
                return (naN * 100f);
            }
            return 0f;
        }

        public float[] GetRMSData(int lead)
        {
            return this._rmsVals[lead];
        }

        public float GetRMSData(int lead, int index)
        {
            float naN = float.NaN;
            if (this._rmsVals[lead].Length > index)
            {
                naN = this._rmsVals[lead][index];
            }
            return naN;
        }

        public float[] GetRMSNoiseData(int lead)
        {
            return this._rmsNoiseVals[lead];
        }

        public float GetRMSNoiseData(int lead, int index)
        {
            float naN = float.NaN;
            if ((this._rmsNoiseVals != null) && (this._rmsNoiseVals[lead].Length > index))
            {
                naN = this._rmsNoiseVals[lead][index];
            }
            return naN;
        }

        public BaseDataHandler.LEAD_STATUS GetRMSStatus(int lead)
        {
            BaseDataHandler.LEAD_STATUS nA = BaseDataHandler.LEAD_STATUS.NA;
            if (this._rcqData != null)
            {
                nA = (BaseDataHandler.LEAD_STATUS) this._rcqData.GetLeadStatus(lead);
            }
            return nA;
        }

        public override bool Init()
        {
            base.Init();
            this._rcqData = null;
            this._summaryType = -1;
            this._summaryAdjParam = 0f;
            this._mapDataCount = 0;
            this._qrsDuration = 1;
            this._lastQRSResponse = 0;
            int param = (int) HyperQEngineAdaptor.GetInstance().GetParam(EngineSettings.ES_AVERAGE_HQ);
            this._segmentShift = (int) Math.Floor((double) (((double) param) / 2.0));
            this.ReinitializeSpace();
            if (this._longAveECGData == null)
            {
                this._longAveECGData = new Persistence.DataObj.LongAveECGData();
            }
            this._longAveECGData.Data = new float[BSPAppSettings.NUM_LEADS * BSPAppSettings.LONG_AVE_LEN];
            return true;
        }

        private bool IsPositive()
        {
            return false;
        }

        public override bool Load(string testID)
        {
            this._lastQRSResponse = 1;
            return true;
        }

        private void ReallocateSpace(int lengthOfALead, int lengthOfAMap)
        {
            int length = this._rmsVals[0].Length;
            int num2 = this._hqTrend.ValData.Length;
            int num3 = this._hqTrend.MapDataI.Length;
            if (length < lengthOfALead)
            {
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    Array.Resize<float>(ref this._rmsVals[i], lengthOfALead);
                    Array.Resize<float>(ref this._rmsNoiseVals[i], lengthOfALead);
                }
            }
            int newSize = BSPAppSettings.NUM_LEADS * lengthOfALead;
            if (num2 < newSize)
            {
                float[] valData = this._hqTrend.ValData;
                float[] noiseLevelData = this._hqTrend.NoiseLevelData;
                Array.Resize<float>(ref valData, newSize);
                Array.Resize<float>(ref noiseLevelData, newSize);
                this._hqTrend.ValData = valData;
                this._hqTrend.NoiseLevelData = noiseLevelData;
            }
            if (num3 < lengthOfAMap)
            {
                float[] mapDataI = this._hqTrend.MapDataI;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataI = mapDataI;
                mapDataI = this._hqTrend.MapDataII;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataII = mapDataI;
                mapDataI = this._hqTrend.MapDataIII;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataIII = mapDataI;
                mapDataI = this._hqTrend.MapDataaVR;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataaVR = mapDataI;
                mapDataI = this._hqTrend.MapDataaVL;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataaVL = mapDataI;
                mapDataI = this._hqTrend.MapDataaVF;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataaVF = mapDataI;
                mapDataI = this._hqTrend.MapDataV1;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV1 = mapDataI;
                mapDataI = this._hqTrend.MapDataV2;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV2 = mapDataI;
                mapDataI = this._hqTrend.MapDataV3;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV3 = mapDataI;
                mapDataI = this._hqTrend.MapDataV4;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV4 = mapDataI;
                mapDataI = this._hqTrend.MapDataV5;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV5 = mapDataI;
                mapDataI = this._hqTrend.MapDataV6;
                Array.Resize<float>(ref mapDataI, lengthOfAMap);
                this._hqTrend.MapDataV6 = mapDataI;
            }
            if (length < lengthOfALead)
            {
                for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
                {
                    for (int j = length; j < lengthOfALead; j++)
                    {
                        this._rmsVals[i][j] = float.NaN;
                        this._rmsNoiseVals[i][j] = float.NaN;
                    }
                }
            }
            if (num3 < lengthOfAMap)
            {
                for (int i = num3; i < lengthOfAMap; i++)
                {
                    this._hqTrend.MapDataI[i] = float.NaN;
                    this._hqTrend.MapDataII[i] = float.NaN;
                    this._hqTrend.MapDataIII[i] = float.NaN;
                    this._hqTrend.MapDataaVR[i] = float.NaN;
                    this._hqTrend.MapDataaVL[i] = float.NaN;
                    this._hqTrend.MapDataaVF[i] = float.NaN;
                    this._hqTrend.MapDataV1[i] = float.NaN;
                    this._hqTrend.MapDataV2[i] = float.NaN;
                    this._hqTrend.MapDataV3[i] = float.NaN;
                    this._hqTrend.MapDataV4[i] = float.NaN;
                    this._hqTrend.MapDataV5[i] = float.NaN;
                    this._hqTrend.MapDataV6[i] = float.NaN;
                }
            }
        }

        private unsafe void RecalcDataNoiseRedAlg()
        {
            DataManager instance = DataManager.GetInstance();
            float[][] singleArrayArray1 = new float[this._hqTrend.NumOfSamples][];
            ArrayList allSingleAveData = instance.AveECGHandler.GetAllSingleAveData();
            int num = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
            int num2 = EngineSettings.ES_SIZE_AVE_ECG;
            float[][] aveEcg = new float[num][];
            for (int i = 0; i < num; i++)
            {
                aveEcg[i] = new float[num2];
            }
            int[] numQRS = new int[num];
            int num3 = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
            for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
            {
                int index = 0;
                foreach (SingleAveECGData data1 in allSingleAveData)
                {
                    float[] data = data1.Data;
                    int length = data.Length;
                    int[] numComplex = data1.NumComplex;
                    int num8 = 0;
                    for (int k = j * EngineSettings.ES_SIZE_AVE_ECG; k < length; k += num3)
                    {
                        fixed (float* numRef = &(data[k]))
                        {
                            Marshal.Copy((IntPtr) numRef, aveEcg[index], 0, EngineSettings.ES_SIZE_AVE_ECG);
                        }
                        numQRS[index] = numComplex[j + (num8 * BSPAppSettings.NUM_LEADS)];
                        index++;
                        num8++;
                    }
                }
                AnalysisTestInfo analysisTestInfo = TestManager.GetInstance().AnalysisTestInfo;
                int[] numArray1 = new int[] { analysisTestInfo.QRSPos1, analysisTestInfo.QRSPos2 };
                fixed (int* numRef2 = numArray1)
                {
                    int* qrs = numRef2;
                    RCQAvgECG gecg1 = instance.HyperQEngine.RecalcRCQWithNoiseRed(aveEcg, numQRS, index, qrs);
                    float* rMS = gecg1.GetRMS();
                    float* noiseRMS = gecg1.GetNoiseRMS();
                    for (int k = 0; k < index; k++)
                    {
                        this._rmsVals[j][k] = rMS[k * 4];
                        this._rmsNoiseVals[j][k] = noiseRMS[k * 4];
                    }
                }
            }
        }

        public void RecalculateData()
        {
            this.RecalcDataNoiseRedAlg();
            DataManager instance = DataManager.GetInstance();
            HRHandler hRHandler = instance.HRHandler;
            float[] noisyHRData = hRHandler.GetNoisyHRData();
            int algTargetHR = hRHandler.GetAlgTargetHR();
            this._qrsPos[0] = TestManager.GetInstance().AnalysisTestInfo.QRSPos1;
            this._qrsPos[1] = TestManager.GetInstance().AnalysisTestInfo.QRSPos2;
            if (this._editRelQRSPos[0] != -1000)
            {
                this._qrsPos = this._editRelQRSPos;
                TestManager.GetInstance().AnalysisTestInfo.QRSPos1 = this._qrsPos[0];
                TestManager.GetInstance().AnalysisTestInfo.QRSPos2 = this._qrsPos[1];
            }
            this._rcqData = instance.HyperQEngine.RecalcRCQ(this._rmsVals, this._rmsNoiseVals, noisyHRData, this._qrsPos, (float) TestManager.GetInstance().StartStress, (float) TestManager.GetInstance().StartRecovery, (float) algTargetHR, base._numVals);
            this._summaryType = this._rcqData.GetInterpretationType();
            this._summaryAdjParam = this._rcqData.GetInterpretationAdjParam();
            this.Save();
            HQDataEvent e = new HQDataEvent(base._numVals, false) {
                ReCalc = true
            };
            EventsManager.GetInstance().Publish(e);
        }

        private void ReinitializeSpace()
        {
            if (this._hqTrend != null)
            {
                this._hqTrend.NumOfSamples = 0;
                this._hqTrend.MapDataNumSamples = 0;
            }
            else
            {
                this._hqTrend = new Persistence.DataObj.HQTrend();
                int num2 = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
                this._hqTrend.ValData = new float[num2];
                this._hqTrend.NoiseLevelData = new float[num2];
                this._hqTrend.MapDataI = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataII = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataIII = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVR = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVL = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVF = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV1 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV2 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV3 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV4 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV5 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV6 = new float[this.MAP_DATA_SIZE];
            }
            if ((this._rmsVals[0] == null) || (this._rmsVals[0].Length != BaseDataHandler.MAX_DATA_LEN))
            {
                for (int k = 0; k < BSPAppSettings.NUM_LEADS; k++)
                {
                    this._rmsVals[k] = new float[BaseDataHandler.MAX_DATA_LEN];
                    this._rmsNoiseVals[k] = new float[BaseDataHandler.MAX_DATA_LEN];
                }
            }
            int num = BSPAppSettings.NUM_LEADS * BaseDataHandler.MAX_DATA_LEN;
            if ((this._hqTrend.ValData == null) || (this._hqTrend.ValData.Length != num))
            {
                this._hqTrend.ValData = new float[num];
                this._hqTrend.NoiseLevelData = new float[num];
            }
            if ((this._hqTrend.MapDataI == null) || (this._hqTrend.MapDataI.Length != this.MAP_DATA_SIZE))
            {
                this._hqTrend.MapDataI = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataII = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataIII = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVR = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVL = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataaVF = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV1 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV2 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV3 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV4 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV5 = new float[this.MAP_DATA_SIZE];
                this._hqTrend.MapDataV6 = new float[this.MAP_DATA_SIZE];
            }
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                for (int k = 0; k < BaseDataHandler.MAX_DATA_LEN; k++)
                {
                    this._rmsVals[i][k] = float.NaN;
                    this._rmsNoiseVals[i][k] = float.NaN;
                }
            }
            for (int j = 0; j < this.MAP_DATA_SIZE; j++)
            {
                this._hqTrend.MapDataI[j] = float.NaN;
                this._hqTrend.MapDataII[j] = float.NaN;
                this._hqTrend.MapDataIII[j] = float.NaN;
                this._hqTrend.MapDataaVR[j] = float.NaN;
                this._hqTrend.MapDataaVL[j] = float.NaN;
                this._hqTrend.MapDataaVF[j] = float.NaN;
                this._hqTrend.MapDataV1[j] = float.NaN;
                this._hqTrend.MapDataV2[j] = float.NaN;
                this._hqTrend.MapDataV3[j] = float.NaN;
                this._hqTrend.MapDataV4[j] = float.NaN;
                this._hqTrend.MapDataV5[j] = float.NaN;
                this._hqTrend.MapDataV6[j] = float.NaN;
            }
        }

        public override void Save()
        {
            Persistence.DataObj.HQTrend trend = this._hqTrend;
            lock (trend)
            {
                for (int i = 0; i < base._numVals; i++)
                {
                    int num2 = i * BSPAppSettings.NUM_LEADS;
                    for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
                    {
                        this._hqTrend.ValData[num2 + j] = this._rmsVals[j][i];
                        this._hqTrend.NoiseLevelData[num2 + j] = this._rmsNoiseVals[j][i];
                    }
                }
                this._hqTrend.NumOfSamples = base._numVals;
                this._hqTrend.MapDataNumSamples = this._mapDataCount;
            }
        }

        public unsafe void SaveLongAveECGData()
        {
            int index = 0;
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                float[] destination = new float[BSPAppSettings.LONG_AVE_LEN];
                Marshal.Copy((IntPtr) DataManager.GetInstance().GetLongAveECGData(i), destination, 0, BSPAppSettings.LONG_AVE_LEN);
                for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
                {
                    this._longAveECGData.Data[index] = destination[j];
                    index++;
                }
            }
        }

        public override void UpdateData(BaseEvent e)
        {
            if (e is AnalyzedDataEvent)
            {
                SegmentData segmentData = ((AnalyzedDataEvent) e).SegmentData;
                this.AddData(ref segmentData, true, true);
            }
        }

        public float GetMinRelReduction
        {
            get
            {
                return this._rcqData.GetMinRelReduction();
            }
        }

        public float GetMinAbsReduction
        {
            get
            {
                return this._rcqData.GetMinAbsReduction();
            }
        }

        public Persistence.DataObj.HQTrend HQTrend
        {
            get
            {
                return this._hqTrend;
            }
            set
            {
                this._hqTrend = value;
                base._numVals = this._hqTrend.NumOfSamples;
                this._mapDataCount = this._hqTrend.MapDataNumSamples;
                if ((this._rmsVals[0] == null) || (this._rmsVals[0].Length < base._numVals))
                {
                    for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
                    {
                        this._rmsVals[j] = new float[base._numVals];
                        this._rmsNoiseVals[j] = new float[base._numVals];
                    }
                }
                float[] valData = this._hqTrend.ValData;
                float[] noiseLevelData = this._hqTrend.NoiseLevelData;
                int index = 0;
                for (int i = 0; i < base._numVals; i++)
                {
                    for (int j = 0; j < BSPAppSettings.NUM_LEADS; j++)
                    {
                        if (valData != null)
                        {
                            this._rmsVals[j][i] = valData[index];
                        }
                        if (noiseLevelData != null)
                        {
                            this._rmsNoiseVals[j][i] = noiseLevelData[index];
                        }
                        index++;
                    }
                }
            }
        }

        public int[] EditRelQRSPos
        {
            get
            {
                return this._editRelQRSPos;
            }
            set
            {
                this._editRelQRSPos = value;
            }
        }

        public int SummaryType
        {
            get
            {
                return this._summaryType;
            }
        }

        public int SegmentShift
        {
            get
            {
                return this._segmentShift;
            }
        }

        public int[] QrsPos
        {
            get
            {
                return this._qrsPos;
            }
            set
            {
                this._qrsPos = value;
            }
        }

        public Persistence.DataObj.LongAveECGData LongAveECGData
        {
            get
            {
                return this._longAveECGData;
            }
            set
            {
                this._longAveECGData = value;
            }
        }

        public Persistence.DataObj.LongAveECGData LongAveECGDataObj
        {
            get
            {
                return this._longAveECGData;
            }
            set
            {
                this._longAveECGData = value;
            }
        }

        public float SummaryAdjParam
        {
            get
            {
                return this._summaryAdjParam;
            }
        }

        public enum RMS_SUMMARY
        {
            INDEX_NOT_AVAILABLE = 1,
            INDEX_NOT_AVAILABLE_HR_INCREASE = 2,
            INDEX_NOT_AVAILABLE_REST_ECG = 3,
            INDEX_NOT_AVAILABLE_RECOVERY_ECG = 4,
            INDEX_NOT_AVAILABLE_HR_INADEQUATE = 5,
            INDEX_NOT_AVAILABLE_HR_INADEQUATE2 = 6,
            INDEX_NOT_AVAILABLE_ECG_INSUFFICIENT = 7,
            INDEX_AVAILABLE1 = 8,
            INDEX_AVAILABLE2 = 9,
            INDEX_AVAILABLE_NEGATIVE = 10,
            INDEX_AVAILABLE_POSITIVE = 11,
            INDEX_EQUIVOCAL = 12,
            INDEX_NOT_AVAILABLE_INVALID_TIME_FRAME = 13,
            INDEX_AVAILABLE = 14,
            INDEX_SUSPECTED_ECG_INSUFFICIENT = 15
        }
    }
}

