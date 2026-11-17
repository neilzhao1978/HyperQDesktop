using System;

namespace AlgorithmInterface
{
    /// <summary>
    /// <see cref="HyperQEngineAdaptor.RecalcRCQ"/>'s result (the engine's RCQSummary): per lead the HF-QRS drop and
    /// the lead status, and the patient-level interpretation code. One object, overwritten by every call.
    /// </summary>
    public class RCQData : IDisposable
    {
        private const int LeadCount = 12;
        internal readonly float[] Diff = new float[LeadCount], Rel = new float[LeadCount];
        internal readonly int[] Status = new int[LeadCount];
        internal readonly int[] MaxDiffInd = new int[LeadCount], MinDiffInd = new int[LeadCount];
        internal readonly float[] InterpretationParam = { float.NaN, float.NaN, float.NaN };   // startSeg, endSeg, minRel
        internal int InterpretationType = -1;
        internal float MinRelReduction, MinAbsReduction;

        public float GetDiff(int lead) { return Diff[lead]; }

        public float GetRel(int lead) { return Rel[lead]; }

        public int GetLeadStatus(int lead) { return Status[lead]; }

        public int GetInterpretationType() { return InterpretationType; }

        public float GetInterpretationAdjParam() { return InterpretationParam[2]; }

        public int GetMaxDiffInd(int lead) { return MaxDiffInd[lead]; }

        public int GetMinDiffInd(int lead) { return MinDiffInd[lead]; }

        public float GetMinRelReduction() { return MinRelReduction; }

        public float GetMinAbsReduction() { return MinAbsReduction; }

        public void Dispose() { GC.SuppressFinalize(this); }
    }

    /// <summary>
    /// <see cref="HyperQEngineAdaptor.RecalcRCQWithNoiseRed"/>'s result (Stress: the HF-QRS RMS and noise trend of one
    /// lead) and <see cref="HyperQEngineAdaptor.CalcICMI(float[][], int[], int, int*, bool, int)"/>'s (Rest: one lead's
    /// HF signal, envelope and ICMI values). One object, overwritten by every call.
    /// </summary>
    public class RCQAvgECG : IDisposable
    {
        internal const int TrendLength = 1000;     // blocks
        internal const int HfLength = 500;

        private readonly NativeBuffer _rms = new NativeBuffer(TrendLength * sizeof(float));
        private readonly NativeBuffer _noise = new NativeBuffer(TrendLength * sizeof(float));
        private readonly NativeBuffer _icmiRel = new NativeBuffer(TrendLength * sizeof(float));
        private readonly NativeBuffer _hf = new NativeBuffer(HfLength * sizeof(float));
        private readonly NativeBuffer _icmiEnv = new NativeBuffer(HfLength * sizeof(float));
        internal float AbsICMI, RelICMI, NoiseICMI;
        internal int MinNoiseIndx, ICMIStatus;

        internal unsafe float* Rms { get { return (float*)_rms.Pointer; } }
        internal unsafe float* Noise { get { return (float*)_noise.Pointer; } }
        internal unsafe float* Hf { get { return (float*)_hf.Pointer; } }
        internal unsafe float* Env { get { return (float*)_icmiEnv.Pointer; } }

        public unsafe float* GetRMS() { return Rms; }

        public unsafe float* GetNoiseRMS() { return Noise; }

        public unsafe float* GetIcmiEnv() { return Env; }

        public unsafe float* GetHFData() { return Hf; }

        public unsafe float* GetIcmiRel() { return (float*)_icmiRel.Pointer; }

        public float GetRelICMI() { return RelICMI; }

        public float GetAbsICMI() { return AbsICMI; }

        public float GetICMINoise() { return NoiseICMI; }

        public int GetMinNoiseIndx() { return MinNoiseIndx; }

        public int GetICMIStatus() { return ICMIStatus; }

        public void Dispose()
        {
            _rms.Dispose();
            _noise.Dispose();
            _icmiRel.Dispose();
            _hf.Dispose();
            _icmiEnv.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>One lead's ICMI values (Rest): the analyzer fills them from <see cref="RCQAvgECG"/> and passes them to
    /// <see cref="HyperQEngineAdaptor.GetICMIDiagnosis(ICMIData[], int)"/>.</summary>
    public class ICMIData : IDisposable
    {
        private float _rel, _abs, _noise;
        private int _minNoiseIndx, _dClass;

        public float GetRel() { return _rel; }

        public void SetRel(float val) { _rel = val; }

        public float GetAbs() { return _abs; }

        public void SetAbs(float val) { _abs = val; }

        public float GetNoise() { return _noise; }

        public void SetNoise(float val) { _noise = val; }

        public int GetMinNoiseIndx() { return _minNoiseIndx; }

        public void SetMinNoiseIndx(int val) { _minNoiseIndx = val; }

        public int GetLeadStatus() { return _dClass; }

        public void SetLeadStatus(int val) { _dClass = val; }

        public void Dispose() { GC.SuppressFinalize(this); }
    }

    /// <summary>The ST diagnosis result. The ST analysis is not part of the port: neither analyzer asks for it.</summary>
    public class STData : IDisposable
    {
        private const int LeadCount = 12;
        private readonly int[][] _stChange = { new int[LeadCount], new int[LeadCount] };
        private readonly int[] _leadStatus = new int[LeadCount];

        public int[][] STChange { get { return _stChange; } }

        public new int GetType() { return 0; }

        public int GetLeadStatus(int lead) { return _leadStatus[lead]; }

        public int GetLead(int lead) { return _stChange[0][lead]; }

        public void Dispose() { GC.SuppressFinalize(this); }
    }
}
