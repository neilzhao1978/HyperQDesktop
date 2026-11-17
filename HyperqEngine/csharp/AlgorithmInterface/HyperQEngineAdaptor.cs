using System;
using System.Collections.Generic;
using HyperqEngine;

namespace AlgorithmInterface
{
    /// <summary>
    /// The HyperQ engine as the analyzers drive it (DataManager, HQHandler, BSPAppSettings), on the C# port in
    /// HyperqEngine instead of the native BSP_Engine_Algorithm.dll. Same singleton and calls as the original:
    /// <list type="bullet">
    /// <item>SetParam / GetParam: engine parameters by id (EngineSettings, SettingName2AlgorithmIdConverter);</item>
    /// <item>StartTest, then per 10 s SetData + GetAnalyzedData: the block engine (HyperqEngine.Engine);</item>
    /// <item>GetRelROI: the QRS window found so far;</item>
    /// <item>Stress: RecalcRCQWithNoiseRed (HF-QRS trend per lead) and RecalcRCQ (lead status, result code);</item>
    /// <item>Rest (after SetTestType(3)): CalcICMI per lead and GetICMIDiagnosis.</item>
    /// </list>
    /// Parameters start from the engine's snapshot for the test type (fixtures) and every SetParam value is kept
    /// over it, also across a change of test type, as the original's one configuration table.
    /// The ST analysis, arrhythmia detection and the live-acquisition helpers are not ported; their calls throw
    /// NotSupportedException (no analyzer path makes them).
    /// </summary>
    public class HyperQEngineAdaptor : IDisposable
    {
        private const int RestTestType = 3;           // DataManager.REST_TESTTYPE
        private const int MaxSegments = 1000;         // the original's buffers: at most 1000 blocks per trend

        private static HyperQEngineAdaptor _adaptor;

        private readonly Dictionary<int, float> _settings = new Dictionary<int, float>();   // SetParam values
        private bool _rest;
        private Dictionary<int, double> _params;      // current parameters (snapshot + settings); null = rebuild
        private Constants _constants;                 // HF filter, FFT and envelope tables of the current test type
        private Engine _engine;                       // the running test
        private float[][] _input = new float[Leads.Count][];
        private readonly float[] _mapNaN = new float[SegmentData.MapLength];
        private readonly SegmentData _segmentData = new SegmentData();
        private readonly RCQData _rcqData = new RCQData();
        private readonly RCQAvgECG _rcqAvgData = new RCQAvgECG();
        private int _icmiRoi0, _icmiRoi1;             // SetROI(qrs, false) of the last CalcICMI: GetICMIDiagnosis uses it
        private float _onset, _offset, _maxPredictedHR;
        private bool _isSuppressingPacemakerDetection;

        public static HyperQEngineAdaptor GetInstance()
        {
            if (_adaptor == null) _adaptor = new HyperQEngineAdaptor();
            return _adaptor;
        }

        private HyperQEngineAdaptor()
        {
            for (int i = 0; i < _mapNaN.Length; i++) _mapNaN[i] = float.NaN;
        }

        private Dictionary<int, double> Params
        {
            get
            {
                if (_params == null)
                {
                    var p = Fixtures.LoadFields(_rest ? Fixtures.RestParams : Fixtures.StressParams);
                    foreach (var kv in _settings) p[kv.Key] = kv.Value;
                    _params = p;
                    _constants = Fixtures.Constants(p, !_rest);
                }
                return _params;
            }
        }

        private Constants K
        {
            get
            {
                if (_params == null) { var unused = Params; }
                return _constants;
            }
        }

        private int PreR { get { return (int)Params[Param.PreR]; } }

        public int DecimationFactor { get { return (int)GetParam(Param.LongBeatStep); } }

        // ---- parameters ----

        public float GetParam(int key)
        {
            double value;
            return Params.TryGetValue(key, out value) ? (float)value : 0f;
        }

        public bool SetParam(int key, float value)
        {
            _settings[key] = value;
            if (_params != null) _params[key] = value;
            return true;
        }

        public unsafe bool SetParam(int key, bool* value)
        {
            return SetParam(key, *value ? 1f : 0f);
        }

        /// <summary>3 = Rest (ICMI engine and parameters); anything else = Stress.</summary>
        public void SetTestType(int type)
        {
            bool rest = type == RestTestType;
            if (rest != _rest) _params = null;
            _rest = rest;
        }

        // ---- the test: block analysis ----

        public void StartTest(bool isSuppressingPacemakerDetection)
        {
            _isSuppressingPacemakerDetection = isSuppressingPacemakerDetection;
            _engine = Engine.Build(new Dictionary<int, double>(Params), !_rest, !_rest);
            _segmentData.Reset();
            _segmentData.Init();
        }

        public void StartRecordingTest()
        {
            StartTest(_isSuppressingPacemakerDetection);
        }

        public void ResetAnalysisCalc()
        {
            StartTest(_isSuppressingPacemakerDetection);
        }

        public void StopTest()
        {
        }

        public void SetOnlineDisplay(bool value)
        {
        }

        /// <summary>Hands over the next samples (any number; GetAnalyzedData analyses whole 10 s blocks).</summary>
        public unsafe void SetData(ECGData ecg)
        {
            if (_engine == null) StartTest(_isSuppressingPacemakerDetection);
            int count = ecg.GetNumSamples();
            if (count <= 0) return;
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                if (_input[lead] == null || _input[lead].Length < count) _input[lead] = new float[count];
                float* source = ecg.GetLead(lead);
                float[] target = _input[lead];
                for (int i = 0; i < count; i++) target[i] = source[i];
            }
            _engine.Append(_input, count);
        }

        /// <summary>
        /// Analyses the next 10 s block. Null when no whole block has been handed over. A block without enough beats
        /// still gives data, as in the HyperqEngine generators: an empty average (0 beats), heart rate 0
        /// (EngineSettings.ES_INVALID_HR), and the long average and HQ map of the last block that had them.
        /// </summary>
        public unsafe SegmentData GetAnalyzedData()
        {
            BlockOut block;
            if (_engine == null || !_engine.TryAnalyzeNext(out block)) return null;
            SegmentData s = _segmentData;
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                float* ave = s.AveBuffer(lead);
                for (int i = 0; i < SegmentData.AveLength; i++) ave[i] = 0f;
                s.NumComplex[lead] = 0;
                if (block.HasSegs)
                {
                    SegOut seg = block.Segs[lead];
                    int n = Math.Min(seg.Cur.Length, SegmentData.AveLength);
                    for (int i = 0; i < n; i++) ave[i] = (float)seg.Cur[i];
                    s.NumComplex[lead] = seg.CurCount;
                    float* longAve = s.LongBuffer(lead);
                    int m = Math.Min(seg.LongA.Length, SegmentData.LongLength);
                    for (int i = 0; i < m; i++) longAve[i] = (float)seg.LongA[i];
                }
                // The per-block HF-QRS RMS is not computed: HQHandler.RecalcDataNoiseRedAlg replaces every value
                // with RecalcRCQWithNoiseRed's trend before anything is saved or judged.
                s.HqRms[lead] = float.NaN;
                s.HqNoise[lead] = float.NaN;
                // HQ map: the block's envelope over the QRS window, written over the previous one; NaN when the
                // window or the lead's average is not ready.
                if (block.HasHq)
                {
                    double[] hq = block.Hq[lead];
                    float* map = s.MapBuffer(lead);
                    if (hq != null && hq.Length > 0)
                    {
                        int n = Math.Min(hq.Length, SegmentData.MapLength);
                        for (int i = 0; i < n; i++) map[i] = (float)hq[i];
                    }
                    else s.FillMap(lead, float.NaN);
                }
            }
            s.HrVal = block.HasSegs ? (float)block.Hr : 0f;
            s.NoisyHrVal = block.HasSegs ? (float)block.NoisyHr : 0f;
            s.CountSegment();
            return s;
        }

        /// <summary>
        /// The QRS window relative to the R wave: 1 = confirmed, -1 = the ST averages' fallback window, 0 = none yet
        /// (<paramref name="ROI"/> is then left as it is).
        /// </summary>
        public unsafe int GetRelROI(int* ROI)
        {
            int state = RoiState();
            if (state != 0)
            {
                ROI[0] = _engine.Roi0 - PreR;
                ROI[1] = _engine.Roi1 - PreR;
            }
            return state;
        }

        /// <summary>As <see cref="GetRelROI"/>, as sample indices in the average beat.</summary>
        public unsafe int GetAbsROI(int* ROI)
        {
            int state = RoiState();
            if (state != 0)
            {
                ROI[0] = _engine.Roi0;
                ROI[1] = _engine.Roi1;
            }
            return state;
        }

        private int RoiState()
        {
            if (_engine == null) return 0;
            return _engine.RoiOk ? 1 : (_engine.RoiStOk ? -1 : 0);
        }

        public int GetPeakSingleECG()
        {
            return (int)GetParam(Param.PreR);
        }

        public int GetPeakLongECG()
        {
            return (int)((double)GetParam(Param.PreRLong) / (double)GetParam(Param.LongBeatStep));
        }

        // ---- Stress: HF-QRS trend and RCQ ----

        public void SetTestInfo(float onset, float offset, float maxPredictedHR)
        {
            _onset = onset;
            _offset = offset;
            _maxPredictedHR = (int)maxPredictedHR;
        }

        public unsafe void GetTestInfo(float* onset, float* offset)
        {
            *onset = _onset;
            *offset = _offset;
        }

        /// <summary><c>SetROI(qrs, false)</c>: a negative start means the window is relative to the R wave.</summary>
        private unsafe void AbsoluteRoi(int* qrs, out int roiStart, out int roiEnd)
        {
            bool relative = qrs[0] < 0;
            roiStart = relative ? qrs[0] + PreR : qrs[0];
            roiEnd = relative ? qrs[1] + PreR : qrs[1];
        }

        private List<double[]> Blocks(float[][] aveEcg, int count)
        {
            int beatLength = (int)Params[Param.BeatLength];
            var blocks = new List<double[]>(count);
            for (int b = 0; b < count; b++)
            {
                var beat = new double[beatLength];
                float[] source = aveEcg[b];
                int n = Math.Min(beatLength, source.Length);
                for (int i = 0; i < n; i++) beat[i] = source[i];
                blocks.Add(beat);
            }
            return blocks;
        }

        private static List<int> Counts(int[] numQRS, int count)
        {
            var counts = new List<int>(count);
            for (int b = 0; b < count; b++) counts.Add(numQRS[b]);
            return counts;
        }

        /// <summary>
        /// Stress, one lead: the noise-controlled HF-QRS RMS and noise of every block (<c>NoiseControledHQ</c>),
        /// in GetRMS / GetNoiseRMS.
        /// </summary>
        public unsafe RCQAvgECG RecalcRCQWithNoiseRed(float[][] aveEcg, int[] numQRS, int numSamples, int* qrs)
        {
            if (numSamples > MaxSegments) numSamples = MaxSegments;
            int roiStart, roiEnd;
            AbsoluteRoi(qrs, out roiStart, out roiEnd);
            IcmiStress.Seg[] segs = IcmiStress.Calculate(Blocks(aveEcg, numSamples), Counts(numQRS, numSamples), roiStart, roiEnd, Params, K);
            float* rms = _rcqAvgData.Rms;
            float* noise = _rcqAvgData.Noise;
            for (int i = 0; i < RCQAvgECG.TrendLength; i++)
            {
                bool has = i < segs.Length;
                rms[i] = has ? (float)segs[i].Rms : float.NaN;
                noise[i] = has ? (float)segs[i].Noise : float.NaN;
            }
            return _rcqAvgData;
        }

        /// <summary>
        /// Stress: per lead the largest HF-QRS drop in the analysis window and the lead status, and the patient's
        /// result code (<c>RecalcRCQ</c>, RCQ application type 101).
        /// </summary>
        public RCQData RecalcRCQ(float[][] rms, float[][] noiseRMS, float[] hr, int[] qrsPos, float onset, float offset, float targetHR, int numSamples)
        {
            if (numSamples > MaxSegments) numSamples = MaxSegments;
            var rmsIn = new double[Leads.Count][];
            var noiseIn = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                rmsIn[lead] = Trend(rms[lead], numSamples);
                noiseIn[lead] = Trend(noiseRMS[lead], numSamples);
            }
            var rcq = new Rcq(Params);
            rcq.Recalc(rmsIn, noiseIn, Trend(hr, numSamples), qrsPos, onset, offset, targetHR);
            RCQData r = _rcqData;
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                r.Diff[lead] = (float)rcq.Diff[lead];
                r.Rel[lead] = (float)rcq.Rel[lead];
                r.Status[lead] = rcq.Status[lead];
            }
            r.InterpretationType = rcq.Code;
            // Code -1: no valid analysis window. The original then returns before the per-lead pass, and the
            // drop positions and thresholds keep their previous values.
            if (rcq.Code != -1)
            {
                for (int lead = 0; lead < Leads.Count; lead++)
                {
                    r.MaxDiffInd[lead] = rcq.MaxDiffInd[lead];
                    r.MinDiffInd[lead] = rcq.MinDiffInd[lead];
                }
                r.InterpretationParam[0] = rcq.StartSeg;
                r.InterpretationParam[1] = rcq.EndSeg;
                r.InterpretationParam[2] = (float)rcq.MinRelUsed;
                r.MinRelReduction = (float)rcq.MinRelUsed;
                r.MinAbsReduction = (float)rcq.MinAbsUsed;
            }
            return r;
        }

        /// <summary>The first <paramref name="count"/> values; NaN past the end of a shorter array.</summary>
        private static double[] Trend(float[] values, int count)
        {
            var trend = new double[count];
            for (int i = 0; i < count; i++) trend[i] = values != null && i < values.Length ? values[i] : double.NaN;
            return trend;
        }

        public RCQData GetRCQ()
        {
            return _rcqData;
        }

        // ---- Rest: ICMI ----

        /// <summary>
        /// Rest, one lead: the beat-weighted average over the middle of the recording, its HF signal, envelope and
        /// RAZ (ICMI) values (<c>NoiseControledHQ</c> single-average path + <c>GetICMILead</c>).
        /// </summary>
        public unsafe RCQAvgECG CalcICMI(float[][] aveEcg, int[] numQRS, int numSamples, int* qrs, bool useSingleAvg, int lead)
        {
            if (numSamples > MaxSegments) numSamples = MaxSegments;
            AbsoluteRoi(qrs, out _icmiRoi0, out _icmiRoi1);
            Dictionary<int, double> F = Params;
            int beatLength = (int)F[Param.BeatLength];
            RestLeadResult result = null;
            if (numSamples > 0)
            {
                try
                {
                    double[] avgBeat = Icmi.BuildAvgSignal(Blocks(aveEcg, numSamples), Counts(numQRS, numSamples), beatLength,
                                                           Math.Min((int)F[Param.AverageBBlocks], BuildLeadData.MaxWindowBlocks));
                    result = Icmi.CalcLead(avgBeat, _icmiRoi0, _icmiRoi1, F, K);
                }
                catch (InvalidOperationException)
                {
                    result = null;                       // too few blocks for an average
                }
            }
            RCQAvgECG r = _rcqAvgData;
            float* hf = r.Hf;
            float* env = r.Env;
            if (result == null || !result.Valid)
            {
                for (int i = 0; i < RCQAvgECG.HfLength; i++) { hf[i] = float.NaN; env[i] = float.NaN; }
            }
            else
            {
                for (int i = 0; i < RCQAvgECG.HfLength; i++)
                {
                    hf[i] = i < result.Hf.Length ? (float)result.Hf[i] : 0f;
                    env[i] = 0f;
                }
                // Only the envelope inside the QRS window (less the trimmed edges) is copied, to the start.
                int edgeTrim = (int)F[Param.EnvelopeTrimMs];
                int envStart = _icmiRoi0 + edgeTrim - 1, envLength = _icmiRoi1 - _icmiRoi0 + 1 - edgeTrim * 2;
                double[] envelopeInRoi = Arr.Slice(result.Env, envStart, envStart + envLength);
                for (int i = 0; i < Math.Min(envelopeInRoi.Length, RCQAvgECG.HfLength); i++) env[i] = (float)envelopeInRoi[i];
            }
            double rel = result != null ? result.RelPct : double.NaN;
            r.RelICMI = (float)rel;
            r.AbsICMI = result != null ? (float)result.Abs : float.NaN;
            r.NoiseICMI = result != null ? (float)result.Noise : float.NaN;
            r.MinNoiseIndx = double.IsNaN(rel) ? -1 : 0;
            r.ICMIStatus = 0;                            // HQHandler.Save sets the lead status from the RAZ
            return r;
        }

        /// <summary>The Stress build's four-argument form (Rest uses the six-argument one).</summary>
        public unsafe RCQAvgECG CalcICMI(float[][] aveEcg, int[] numQRS, int numSamples, int* qrs)
        {
            return CalcICMI(aveEcg, numQRS, numSamples, qrs, true, 0);
        }

        /// <summary>Rest: the diagnosis code from the leads' RAZ (<c>ICMIDiag.GetDiag</c>), over the last CalcICMI's window.</summary>
        public int GetICMIDiagnosis(ICMIData[] icmiData, int age)
        {
            var raz = new double[icmiData.Length];
            for (int i = 0; i < icmiData.Length; i++) raz[i] = icmiData[i].GetRel();
            return Icmi.GetDiag(raz, _icmiRoi0, _icmiRoi1, age, Params);
        }

        public int GetICMIDiagnosisFinal(ICMIData[] icmiData, int age)
        {
            return GetICMIDiagnosis(icmiData, age);
        }

        /// <summary>The Stress build's form without the age (age 0).</summary>
        public int GetICMIDiagnosis(ICMIData[] icmiData)
        {
            return GetICMIDiagnosis(icmiData, 0);
        }

        public int GetICMIDiagnosisFinal(ICMIData[] icmiData)
        {
            return GetICMIDiagnosis(icmiData, 0);
        }

        // ---- not ported ----

        private static NotSupportedException NotPorted(string name)
        {
            return new NotSupportedException("HyperQEngineAdaptor." + name + " is not part of the HyperqEngine port");
        }

        public void GetProcessedData(ECGData ecg, int filters) { throw NotPorted("GetProcessedData"); }

        public unsafe void FilterData(float* ecg, int length, int filters, bool* pacemakerIndicator) { throw NotPorted("FilterData"); }

        public unsafe void FilterData(float* ecg, int length, int filters) { throw NotPorted("FilterData"); }

        public void FilterECGData(ECGData ecg, int filters) { throw NotPorted("FilterECGData"); }

        public STData RecalcST(float[][] stLevel, float[][] stSlope, float[][] stStd, short[][] stTWave, float onset, float offset, float targetHR, float peakHR, int numSamples, bool isRel)
        {
            throw NotPorted("RecalcST");
        }

        public unsafe SegmentData RepeatAnalysis(float* aveEcg, int* aveNumComplex, float noiseHR) { throw NotPorted("RepeatAnalysis"); }

        public unsafe void SetRelROI(int* ROI) { throw NotPorted("SetRelROI"); }

        public bool IsValidRestECG(int leadNum) { throw NotPorted("IsValidRestECG"); }

        public unsafe void BuildMultiCycleAveECG(float* aveECG, int numSamples, float* MultiCycle, int numSamplesMultiCycle) { throw NotPorted("BuildMultiCycleAveECG"); }

        public bool IsValidLead(int leadNum) { throw NotPorted("IsValidLead"); }

        public unsafe void GetLeadStatus(bool* status) { throw NotPorted("GetLeadStatus"); }

        public unsafe void PlayAudioSignal(float* data, int numSamples, int leadNum) { throw NotPorted("PlayAudioSignal"); }

        public void Dispose()
        {
            _segmentData.Dispose();
            _rcqAvgData.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
