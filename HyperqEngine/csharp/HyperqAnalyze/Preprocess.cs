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

        /// <summary>Splits the 12-lead input (float32 digits) into processing blocks with history.</summary>
        public IEnumerable<Block> Run(float[][] data)
        {
            int leadCount = data.Length;
            int sampleCount = data[0].Length;
            double gain = N.F(_gain);
            var raw = new float[leadCount][];
            // Streaming median baseline, shifted back by half its length so it is centred.
            int medianDelay = (_baselineLen - 1) / 2;
            var baseline = new float[leadCount][];
            Workers.ForEach(leadCount, l =>
            {
                raw[l] = new float[sampleCount];
                for (int t = 0; t < sampleCount; t++) raw[l][t] = (float)((double)data[l][t] * gain);
                baseline[l] = new float[sampleCount];
                if (_baselineLen != 0)
                {
                    float[] median = CMedian.Stream(raw[l], _baselineLen);
                    Array.Copy(median, medianDelay, baseline[l], 0, sampleCount - medianDelay);
                }
            });
            double satThreshold = N.F(SatShare * N.F(_satMax));
            double[][] sinTables;
            double[][] cosTables = PowerlineTables(_sampleRate, _plFreq, _plHarmonics, _plWindow, out sinTables);
            int blockOffset = _sampleRate / 2;
            int blockLength = _blockLength;
            int history = _history;
            double[][] prevDet = null, prevAvg = null;
            byte[][] prevSat = null;
            for (int blockIndex = 0; (blockIndex + 1) * blockLength <= sampleCount; blockIndex++)
            {
                int start = blockIndex * blockLength - blockOffset;
                var block = new Block { Det = new double[leadCount][], Avg = new double[leadCount][], Sat = new byte[leadCount][] };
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
                        if (sampleIndex >= 0) { rawBlock[t] = raw[l][sampleIndex]; baseBlock[t] = baseline[l][sampleIndex]; }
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
                double[][] prevDetBlock = prevDet, prevAvgBlock = prevAvg;
                byte[][] prevSatBlock = prevSat;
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
                    block.Det[l] = det;
                    block.Avg[l] = avg;
                    block.Sat[l] = sat;
                });
                prevDet = block.Det;
                prevAvg = block.Avg;
                prevSat = block.Sat;
                yield return block;
            }
        }
    }
}
