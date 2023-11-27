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

    public class ExerciseEcgHandler : BaseDataHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ExerciseEcgHandler));
        private const int SEGMENT_DURATION_IN_SEC = 10;
        private const int TEMPLATE_LENGTH = 500;
        private ExerciseEcg _exerciseEcg;
        private int _nSegment;

        public ExerciseEcgHandler()
        {
            try
            {
                if (this._exerciseEcg == null)
                {
                    base.Init();
                    this._nSegment = 0;
                    this._exerciseEcg = new ExerciseEcg();
                    this._exerciseEcg.InitMngFields();
                    this._exerciseEcg.preExerciseEcg = new float[500];
                    this._exerciseEcg.intraExerciseEcg = new float[500];
                    this._exerciseEcg.postExerciseEcg = new float[500];
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
            }
        }

        private void AddData(SegmentData segmentData)
        {
            this._nSegment = segmentData.GetNumSegment();
            this.SaveExerciseData();
        }

        public unsafe void calculate_excercise_ecg_parameters()
        {
            try
            {
                DataManager instance = DataManager.GetInstance();
                int numOfSamples = instance.HQHandler.HQTrend.NumOfSamples;
                ArrayList allSingleAveData = instance.AveECGHandler.GetAllSingleAveData();
                if (allSingleAveData.Count > 0)
                {
                    int num = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
                    int num2 = EngineSettings.ES_SIZE_AVE_ECG;
                    float[][] numArray = new float[num][];
                    for (int i = 0; i < num; i++)
                    {
                        numArray[i] = new float[num2];
                    }
                    int[] numArray2 = new int[num];
                    int num3 = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
                    int num4 = 5;
                    int index = 0;
                    foreach (SingleAveECGData data1 in allSingleAveData)
                    {
                        float[] data = data1.Data;
                        int num16 = data.Length;
                        int[] numComplex = data1.NumComplex;
                        int num17 = 0;
                        for (int num18 = num4 * EngineSettings.ES_SIZE_AVE_ECG; num18 < num16; num18 += num3)
                        {
                            fixed (float* numRef = &(data[num18]))
                            {
                                Marshal.Copy((IntPtr) numRef, numArray[index], 0, EngineSettings.ES_SIZE_AVE_ECG);
                            }
                            numArray2[index] = numComplex[num4 + (num17 * BSPAppSettings.NUM_LEADS)];
                            index++;
                            num17++;
                        }
                    }
                    int startStress = TestManager.GetInstance().StartStress;
                    int num7 = (int) Math.Max(0.0, Math.Round((double) ((1.0 * startStress) / 10.0)));
                    int num8 = 0;
                    float[] numArray3 = new float[500];
                    for (int j = 0; j < 500; j++)
                    {
                        numArray3[j] = 0f;
                    }
                    for (int k = 0; k < num7; k++)
                    {
                        if (numArray2[k] > 0)
                        {
                            for (int num21 = 0; num21 < 500; num21++)
                            {
                                numArray3[num21] += numArray[k][num21];
                                num8++;
                            }
                        }
                    }
                    if (num8 != 0)
                    {
                        for (int num22 = 0; num22 < 500; num22++)
                        {
                            this._exerciseEcg.preExerciseEcg[num22] = numArray3[num22] / ((float) num8);
                        }
                    }
                    float[] hRData = DataManager.GetInstance().HRHandler.GetHRData();
                    int length = DataManager.GetInstance().HRHandler.GetHRData().Length;
                    float num10 = 0f;
                    int num11 = 0;
                    if (length > 0)
                    {
                        num10 = hRData[0];
                        num11 = 0;
                        for (int num23 = 0; num23 < length; num23++)
                        {
                            if (!double.IsNaN((double) hRData[num23]) && (hRData[num23] > num10))
                            {
                                num10 = hRData[num23];
                                num11 = num23;
                            }
                        }
                    }
                    num8 = 0;
                    int num12 = 2;
                    for (int m = 0; m < 500; m++)
                    {
                        numArray3[m] = 0f;
                    }
                    for (int n = num11 - num12; n < ((num11 + num12) + 1); n++)
                    {
                        if (numArray2[n] > 0)
                        {
                            for (int num26 = 0; num26 < 500; num26++)
                            {
                                numArray3[num26] += numArray[n][num26];
                                num8++;
                            }
                        }
                    }
                    if (num8 != 0)
                    {
                        for (int num27 = 0; num27 < 500; num27++)
                        {
                            this._exerciseEcg.intraExerciseEcg[num27] = numArray3[num27] / ((float) num8);
                        }
                    }
                    int startRecovery = TestManager.GetInstance().StartRecovery;
                    int num14 = (int) Math.Max(0.0, Math.Round((double) ((1.0 * startRecovery) / 10.0)));
                    if ((length - num14) >= 3)
                    {
                        float num28 = hRData[num14];
                        int num29 = 0;
                        for (int num30 = num14 + 1; num30 < length; num30++)
                        {
                            if (((!double.IsNaN((double) hRData[num30]) && (hRData[num30] >= 40f)) && ((hRData[num30] <= 220f) && (num14 != 0))) && (!double.IsNaN((double) num28) || (hRData[num30] < num28)))
                            {
                                num28 = hRData[num30];
                                num29 = num30;
                            }
                        }
                        for (int num31 = 0; num31 < 500; num31++)
                        {
                            this._exerciseEcg.postExerciseEcg[num31] = numArray[num29][num31];
                        }
                        this.SaveExerciseData();
                    }
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
            }
        }

        public ExerciseEcg GetExerciseEcgObj()
        {
            return this._exerciseEcg;
        }

        public override bool Load(string testID)
        {
            return true;
        }

        public override void Save()
        {
        }

        private void SaveExerciseData()
        {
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

        public ExerciseEcg ExerciseEcgObj
        {
            get
            {
                return this._exerciseEcg;
            }
            set
            {
                this._exerciseEcg = value;
            }
        }
    }
}

