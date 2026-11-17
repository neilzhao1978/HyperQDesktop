using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary>
    /// <c>PreProcess</c> data path (Python: pyhq.exact.preprocess + pipeline.run's two buffers).
    /// The detection buffer subtracts an F103-point streaming-median baseline, the averaging buffer does not;
    /// everything else (gain, power-line cancellation, saturation flags) is shared, so both come from one pass.
    /// </summary>
    internal sealed class Preprocess
    {
        private const double SatShare = 0.99;          // 99 % of SatMax counts as saturated
        private const double PowerLineLossRatio = 0.5;  // F145: SD after / before power-line removal below this
        private const double MinUnsaturatedShare = 0.8; // a lead with fewer usable samples in a block is dropped

        public sealed class Block
        {
            public double[][] Det;     // [lead][hist + B]  UpdateHistory(1): for detection, alignment, classification
            public double[][] Avg;     // [lead][hist + B]  UpdateHistory(0): for averaging
            public byte[][] Sat;       // [lead][hist + B]  1 = usable sample, 0 = saturated
        }

        private readonly int _sampleRate, _plFreq, _plHarmonics, _plWindow, _baselineLen, _blockLength, _history;
        private readonly double _gain, _satMax;
        private readonly bool _clearOnPowerLineLoss;            // F145: clear a lead's block when power-line removal took out most of it

        public Preprocess(IDictionary<int, double> F)
        {
            _sampleRate = (int)F[Param.SampleRate];
            _gain = F[Param.Gain];
            _satMax = F[Param.SatMax];
            _plFreq = (int)F[Param.PowerLineFreq];
            _plHarmonics = (int)F[Param.PowerLineHarmonics];
            _plWindow = (int)F[Param.PowerLineWindow];
            _baselineLen = (int)F[Param.BaselineMedianLength];
            _clearOnPowerLineLoss = F[Param.ClearLeadOnPowerLineLoss] != 0;
            _blockLength = _sampleRate * Units.BlockSeconds;
            _history = (int)F[Param.History];
        }

        public int BlockLength { get { return _blockLength; } }
        public int History { get { return _history; } }

        /// <summary>Cosine and sine tables of each power-line harmonic over one window.</summary>
        private static double[][] PowerlineTables(int sampleRate, int freq, int harmonics, int window, out double[][] sinTables)
        {
            var cosTables = new double[harmonics][];
            sinTables = new double[harmonics][];
            for (int i = 0; i < harmonics; i++)
            {
                int cycles = freq * (i + 1) * window / sampleRate;
                double omega = N.F(Math.PI * 2.0 * cycles / window);
                cosTables[i] = new double[window];
                sinTables[i] = new double[window];
                for (int j = 0; j < window; j++)
                {
                    double jd = (double)(float)j;
                    cosTables[i][j] = N.F(N.Cos(omega * jd));
                    sinTables[i][j] = N.F(N.Sin(omega * jd));
                }
            }
            return cosTables;
        }

        /// <summary>Per window: projects the signal on each harmonic's cosine and sine and subtracts that sinusoid.</summary>
        private static void ClearPowerline(double[] signal, double[][] cosTables, double[][] sinTables, int window)
        {
            int length = signal.Length;
            double windowF = N.F(window);
            for (int i = 0; i < length; i += window)
            {
                int count = Math.Min(window, length - i);
                for (int h = 0; h < cosTables.Length; h++)
                {
                    double[] cosT = cosTables[h], sinT = sinTables[h];
                    double cosProj = 0.0, sinProj = 0.0;
                    for (int k = 0; k < count; k++)
                    {
                        cosProj = N.F(cosProj + signal[i + k] * cosT[k]);
                        sinProj = N.F(sinProj + signal[i + k] * sinT[k]);
                    }
                    for (int k = 0; k < count; k++)
                    {
                        double fitted = 2.0 * (cosProj * cosT[k] + sinProj * sinT[k]) / windowF;
                        signal[i + k] = N.F(signal[i + k] - fitted);
                    }
                }
            }
        }

        // Incremental input: the analyzers hand over the recording 10 s at a time (SetData), HyperqAnalyze all at
        // once. Raw samples (x gain) and their median baseline are kept from the first sample the next block reads.
        private int _leadCount;
        private float[][] _raw, _baseline;
        private int _origin;                     // absolute sample index of _raw[l][0]
        private int _length;                     // samples held; the next sample's absolute index is _origin + _length
        private CMedian.Streamer[] _medians;     // per lead: the streaming median of the raw samples
        private int _nextBlock;
        private double[][] _prevDet, _prevAvg;   // the previous block, whose last History samples lead the next one
        private byte[][] _prevSat;
        private double[][] _cosTables, _sinTables;

        /// <summary>Samples received so far (per lead).</summary>
        public int SamplesReceived { get { return _origin + _length; } }

        private void Init(int leadCount)
        {
            _leadCount = leadCount;
            int capacity = 2 * _blockLength;
            _raw = new float[leadCount][];
            _baseline = new float[leadCount][];
            _medians = new CMedian.Streamer[leadCount];
            for (int l = 0; l < leadCount; l++)
            {
                _raw[l] = new float[capacity];
                _baseline[l] = new float[capacity];
                if (_baselineLen != 0) _medians[l] = new CMedian.Streamer(_baselineLen);
            }
            _cosTables = PowerlineTables(_sampleRate, _plFreq, _plHarmonics, _plWindow, out _sinTables);
        }

        /// <summary>Adds <paramref name="count"/> samples of every lead (float32 digits, before the gain).</summary>
        public void Append(float[][] data, int count)
        {
            if (count <= 0) return;
            if (_raw == null) Init(data.Length);
            int needed = _length + count;
            if (_raw[0].Length < needed)
            {
                int capacity = Math.Max(needed, 2 * _raw[0].Length);
                for (int l = 0; l < _leadCount; l++)
                {
                    Array.Resize(ref _raw[l], capacity);
                    Array.Resize(ref _baseline[l], capacity);
                }
            }
            double gain = N.F(_gain);
            int medianDelay = (_baselineLen - 1) / 2;   // the median is centred: its value belongs this many samples back
            int first = _origin + _length;               // absolute index of the first new sample
            int held = _length, origin = _origin;
            Workers.ForEach(_leadCount, l =>
            {
                float[] input = data[l], raw = _raw[l], baseline = _baseline[l];
                for (int t = 0; t < count; t++)
                {
                    float value = (float)((double)input[t] * gain);
                    raw[held + t] = value;
                    if (_baselineLen == 0) continue;
                    float median = _medians[l].Push(value);
                    int target = first + t - medianDelay;
                    if (target >= origin) baseline[target - origin] = median;
                }
            });
            _length += count;
        }

        /// <summary>Splits the 12-lead input (float32 digits) into processing blocks with history.</summary>
        public IEnumerable<Block> Run(float[][] data)
        {
            Append(data, data[0].Length);
            Block block;
            while (TryNext(out block)) yield return block;
        }

        /// <summary>The next processing block, once all of its samples have been received.</summary>
        public bool TryNext(out Block block)
        {
            block = null;
            int blockLength = _blockLength;
            if (_raw == null || (_nextBlock + 1) * blockLength > SamplesReceived) return false;
            int leadCount = _leadCount;
            int history = _history;
            int heldEnd = SamplesReceived;
            int medianDelay = (_baselineLen - 1) / 2;
            double satThreshold = N.F(SatShare * N.F(_satMax));
            double[][] cosTables = _cosTables, sinTables = _sinTables;
            int start = _nextBlock * blockLength - _sampleRate / 2;
            var result = new Block { Det = new double[leadCount][], Avg = new double[leadCount][], Sat = new byte[leadCount][] };
            var blockSat = new byte[leadCount][];
            var rawBlocks = new double[leadCount][];
            var baseBlocks = new double[leadCount][];
            Workers.ForEach(leadCount, l =>
            {
                var rawBlock = new double[blockLength];
                var baseBlock = new double[blockLength];
                for (int t = 0; t < blockLength; t++)
                {
                    int sampleIndex = start + t;
                    if (sampleIndex < 0) continue;
                    rawBlock[t] = _raw[l][sampleIndex - _origin];
                    // The last medianDelay samples received have no centred median yet (0, as at the end of the data).
                    if (_baselineLen != 0 && sampleIndex < heldEnd - medianDelay) baseBlock[t] = _baseline[l][sampleIndex - _origin];
                }
                var sat = new byte[blockLength];
                int unsaturated = 0;
                for (int t = 0; t < blockLength; t++)
                {
                    sat[t] = (byte)(Math.Abs(rawBlock[t]) <= satThreshold ? 1 : 0);
                    unsaturated += sat[t];
                }
                double meanBefore, sdBefore, meanAfter, sdAfter;
                Arr.MeanStd(rawBlock, out meanBefore, out sdBefore);
                ClearPowerline(rawBlock, cosTables, sinTables, _plWindow);
                Arr.MeanStd(rawBlock, out meanAfter, out sdAfter);
                double sdRatio = sdBefore != 0.0 ? sdAfter / sdBefore
                    : ((sdAfter == 0.0 || double.IsNaN(sdAfter)) ? double.NaN : double.PositiveInfinity);
                if ((_clearOnPowerLineLoss && sdRatio < PowerLineLossRatio) || unsaturated < MinUnsaturatedShare * blockLength)
                    for (int t = 0; t < blockLength; t++) sat[t] = 0;
                blockSat[l] = sat;
                rawBlocks[l] = rawBlock;
                baseBlocks[l] = baseBlock;
            });
            // III, aVR, aVL and aVF are derived from I and II, so they are usable only where both are.
            for (int t = 0; t < blockLength; t++)
            {
                byte bothLimbOk = (byte)(blockSat[0][t] & blockSat[1][t]);
                for (int l = Leads.III; l <= Leads.AVF && l < leadCount; l++) blockSat[l][t] &= bothLimbOk;
            }
            double[][] prevDetBlock = _prevDet, prevAvgBlock = _prevAvg;
            byte[][] prevSatBlock = _prevSat;
            Workers.ForEach(leadCount, l =>
            {
                var det = new double[history + blockLength];
                var avg = new double[history + blockLength];
                var sat = new byte[history + blockLength];
                if (prevDetBlock != null)
                {
                    int prevLength = prevDetBlock[l].Length;
                    Array.Copy(prevDetBlock[l], prevLength - history, det, 0, history);
                    Array.Copy(prevAvgBlock[l], prevLength - history, avg, 0, history);
                    Array.Copy(prevSatBlock[l], prevLength - history, sat, 0, history);
                }
                for (int t = 0; t < blockLength; t++)
                {
                    det[history + t] = N.F(rawBlocks[l][t] - baseBlocks[l][t]);
                    avg[history + t] = N.F(rawBlocks[l][t] - 0.0);
                    sat[history + t] = blockSat[l][t];
                }
                result.Det[l] = det;
                result.Avg[l] = avg;
                result.Sat[l] = sat;
            });
            _prevDet = result.Det;
            _prevAvg = result.Avg;
            _prevSat = result.Sat;
            _nextBlock++;
            Discard(_nextBlock * blockLength - _sampleRate / 2);
            block = result;
            return true;
        }

        /// <summary>Drops the samples before <paramref name="keepFrom"/> (absolute index): no later block reads them.</summary>
        private void Discard(int keepFrom)
        {
            int drop = keepFrom - _origin;
            if (drop <= 0) return;
            if (drop > _length) drop = _length;
            for (int l = 0; l < _leadCount; l++)
            {
                Array.Copy(_raw[l], drop, _raw[l], 0, _length - drop);
                Array.Copy(_baseline[l], drop, _baseline[l], 0, _length - drop);
                Array.Clear(_raw[l], _length - drop, drop);
                Array.Clear(_baseline[l], _length - drop, drop);
            }
            _origin += drop;
            _length -= drop;
        }
    }
}
