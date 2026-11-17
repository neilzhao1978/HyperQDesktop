using System;

namespace AlgorithmInterface
{
    /// <summary>
    /// One analysed 10 s block, as <see cref="HyperQEngineAdaptor.GetAnalyzedData"/> returns it. Like the original,
    /// one object is reused: every block overwrites the buffers, so a handler copies what it needs.
    /// </summary>
    public class SegmentData : IDisposable
    {
        internal const int LeadCount = 12;
        internal const int AveLength = 1000;      // EngineSettings.ES_SIZE_AVE_ECG; the engine fills the first 500
        internal const int LongLength = 375;      // EngineSettings.ES_SIZE_LONG_AVE_ECG
        internal const int MapLength = 500;       // per lead: the block's HQ envelope over the QRS window (Stress)
        private const int ArrhythmiaSlots = 10;

        private readonly NativeFloatArrays _aveECG = new NativeFloatArrays(LeadCount, AveLength);
        private readonly NativeFloatArrays _longECG = new NativeFloatArrays(LeadCount, LongLength);
        private readonly NativeFloatArrays _hqMap = new NativeFloatArrays(LeadCount, MapLength);
        private readonly NativeBuffer _arrhythmiaTime = new NativeBuffer(ArrhythmiaSlots * sizeof(int));
        private readonly NativeBuffer _arrhythmiaType = new NativeBuffer(ArrhythmiaSlots * sizeof(int));
        internal readonly int[] NumComplex = new int[LeadCount];
        internal readonly float[] HqRms = new float[LeadCount], HqNoise = new float[LeadCount];
        internal readonly float[] StAbs = new float[LeadCount], StRel = new float[LeadCount], StSlope = new float[LeadCount], StStd = new float[LeadCount];
        internal readonly short[] StTWave = new short[LeadCount];
        internal readonly int[] StChangeAbs = new int[LeadCount], StChangeRel = new int[LeadCount];
        internal float HrVal, NoisyHrVal;
        private int _numSegment;

        public unsafe SegmentData()
        {
            int* time = (int*)_arrhythmiaTime.Pointer;
            for (int i = 0; i < ArrhythmiaSlots; i++) time[i] = -1;     // no arrhythmia detection in the port
        }

        /// <summary>Called by StartTest: the block count starts again.</summary>
        public void Init()
        {
            _numSegment = 0;
        }

        /// <summary>A fresh test: the buffers start empty, as the original's zeroed segment structure.</summary>
        internal void Reset()
        {
            _aveECG.Clear();
            _longECG.Clear();
            _hqMap.Clear();
            Array.Clear(NumComplex, 0, LeadCount);
            HrVal = NoisyHrVal = 0f;
            _numSegment = 0;
        }

        internal unsafe float* AveBuffer(int lead) { return _aveECG[lead]; }
        internal unsafe float* LongBuffer(int lead) { return _longECG[lead]; }
        internal unsafe float* MapBuffer(int lead) { return _hqMap[lead]; }
        internal void FillMap(int lead, float value) { _hqMap.Fill(lead, value); }

        /// <summary>One more block loaded (the original's LoadData counts it).</summary>
        internal void CountSegment() { _numSegment++; }

        public unsafe float* GetAveECGData(int lead) { return _aveECG[lead]; }

        public int GetNumComplex(int lead) { return NumComplex[lead]; }

        public unsafe float* GetLongAveECGData(int lead) { return _longECG[lead]; }

        public float GetSTDataAbs(int lead) { return StAbs[lead]; }

        public float GetSTDataRel(int lead) { return StRel[lead]; }

        public float GetSTSlope(int lead) { return StSlope[lead]; }

        public short GetSTTWave(int lead) { return StTWave[lead]; }

        public float GetSTstd(int lead) { return StStd[lead]; }

        public int GetSTChangeAbs(int lead) { return StChangeAbs[lead]; }

        public int GetSTChangeRel(int lead) { return StChangeRel[lead]; }

        public float GetRMSData(int lead) { return HqRms[lead]; }

        public float GetNoiseRMSData(int lead) { return HqNoise[lead]; }

        public unsafe float* GetRMSMap(int lead) { return _hqMap[lead]; }

        public float GetHRVal() { return HrVal; }

        public float GetNoisyHRVal() { return NoisyHrVal; }

        public int GetNumSegment() { return _numSegment; }

        public void SetNumSegment(int num) { _numSegment = num; }

        public int GetTime() { return _numSegment * 10; }

        public unsafe int* ArrhythmiaDetect() { return (int*)_arrhythmiaTime.Pointer; }

        public unsafe int* ArrhythmiaType() { return (int*)_arrhythmiaType.Pointer; }

        public void Dispose()
        {
            _aveECG.Dispose();
            _longECG.Dispose();
            _hqMap.Dispose();
            _arrhythmiaTime.Dispose();
            _arrhythmiaType.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
