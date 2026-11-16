using System;

namespace HyperqEngine
{
    internal sealed class AvgParams
    {
        public int SampleRate;
        public int BeatLength;          // F14: samples in an average beat
        public int PreR;                // F15: samples before the R wave
        public int PreRLong;            // F17: samples before the R wave in the long (decimated) beat
        public int LongStep;            // F7: sample step of the long beat
        public int BaseLen, BaseOff;    // F82 / F83: baseline window length and its offset from the beat start
        public int WinA, WinB;          // F21 / F41 (max 59): blocks in the running averages A (ST) and B (HQ)
        public int MinA, MinB;          // F33 / F44: blocks with beats needed for average A / B
        public int MinCorrelatedLeads;  // F85: a beat is averaged only when this many leads match its shape
        public double MinBeatCorr;      // F13: ... and this lead's correlation is at least this
        public int MinBeatsPerBlock;    // F80: a block counts with this many averaged beats ...
        public double MinBeatShare;     // F81: ... or this share of its beats averaged
        public int History;             // F144
        public bool Fine;               // F190: fractional-sample alignment (FineAlign)
        public int LongLen = 375;
    }

    /// <summary>SegmentLeadDataStruct parts used by the port.</summary>
    internal sealed class SegOut
    {
        public double[] Cur;            // this block's average beat
        public bool CurOk;
        public int CurCount;            // beats in it
        public double[] AvgA;           // running average over WinA blocks (ST, fallback QRS window)
        public bool OkA;
        public double[] LongA;          // running average of the long beat over WinA blocks
        public double[] AvgB;           // running average over WinB blocks (HQ, QRS window)
        public bool OkB;
    }

    /// <summary><c>BuildLeadData</c> segment averaging, 60-block ring (Python: leadavg.BuildLeadData).</summary>
    internal sealed class BuildLeadData
    {
        public const int RingBlocks = 60;                         // block averages kept
        public const int MaxWindowBlocks = RingBlocks - 1;        // longest running average
        private readonly AvgParams p;
        private readonly double[][] ring = new double[RingBlocks][];       // per block: sum of its averaged beats
        private readonly double[][] longRing = new double[RingBlocks][];   // per block: average of its long beats
        private readonly double[] sumA, sumB, sumL;                // running sums over the last WinA / WinB blocks
        private readonly int[] blockOk = new int[RingBlocks];
        private readonly int[] blockBeats = new int[RingBlocks];
        private double lastBaseline;
        private int lastRw;

        public BuildLeadData(AvgParams prm)
        {
            p = prm;
            for (int i = 0; i < RingBlocks; i++) { ring[i] = new double[p.BeatLength]; longRing[i] = new double[p.LongLen]; }
            sumA = new double[p.BeatLength];
            sumB = new double[p.BeatLength];
            sumL = new double[p.LongLen];
        }

        /// <summary>Subtracts a baseline drawn as straight lines between the baseline levels of consecutive beats.</summary>
        private void RemoveBaseline(double[] ecg, int length, int[] rWaves)
        {
            int baseLead = p.PreR - p.BaseOff;
            double prevBaseline = lastBaseline;
            var anchors = new int[rWaves.Length + 1];
            anchors[0] = lastRw;
            var slope = new double[rWaves.Length];
            var intercept = new double[rWaves.Length];
            double baseLenF = N.F(p.BaseLen);
            for (int i = 0; i < rWaves.Length; i++)
            {
                int rWave = rWaves[i];
                double baseline = 0.0;
                for (int j = 0; j < p.BaseLen; j++) baseline = N.F(baseline + ecg[rWave - p.PreR + p.BaseOff + j]);
                baseline = N.F(baseline / baseLenF);
                slope[i] = N.F((baseline - prevBaseline) / N.F(rWave - anchors[i]));
                intercept[i] = N.F(prevBaseline - slope[i] * N.F(anchors[i] - baseLead));
                prevBaseline = baseline;
                anchors[i + 1] = rWave;
            }
            for (int i = 0; i < rWaves.Length; i++)
            {
                int j = Math.Max(0, anchors[i] - baseLead);
                int end = Math.Min(length, anchors[i + 1] - baseLead);
                while (j < end)
                {
                    ecg[j] = N.F(ecg[j] - (slope[i] * N.F(j) + intercept[i]));
                    j++;
                }
            }
            lastBaseline = prevBaseline;
            lastRw = rWaves[rWaves.Length - 1] - length + p.History / 2;
        }

        /// <summary>One beat (BeatLength samples around the R wave) minus its baseline level; null if cut or saturated.</summary>
        private double[] QrsForAvg(double[] ecg, int length, byte[] sat, int rWave)
        {
            if (rWave + (p.BeatLength - p.PreR) >= length || rWave - p.PreR < 0) return null;
            int unsaturated = 0;
            for (int i = rWave - p.PreR; i < rWave - p.PreR + p.BeatLength; i++) unsaturated += sat[i];
            if (unsaturated < p.BeatLength) return null;
            double baselineSum = 0.0;
            int baseStart = rWave - p.PreR + p.BaseOff;
            for (int i = baseStart; i < baseStart + p.BaseLen && i < ecg.Length; i++)
                if (!double.IsNaN(ecg[i])) baselineSum += ecg[i];
            double baseline = N.F(N.F(baselineSum) / N.F(p.BaseLen));
            var beat = new double[p.BeatLength];
            for (int i = 0; i < p.BeatLength; i++) beat[i] = N.F(ecg[rWave - p.PreR + i] - baseline);
            return beat;
        }

        /// <summary>The long beat: LongLen samples taken every LongStep samples, minus the baseline level.</summary>
        private double[] LongQrs(double[] ecg, int length, byte[] sat, int rWave)
        {
            int longLen = p.LongLen;
            if (rWave + (longLen - p.PreRLong) >= length || rWave - p.PreRLong < 0) return null;
            int unsaturated = 0;
            for (int i = rWave - p.PreRLong; i < rWave - p.PreRLong + longLen; i++) unsaturated += sat[i];
            if (unsaturated < longLen) return null;
            var beat = new double[longLen];
            for (int i = 0; i < longLen; i++) beat[i] = ecg[rWave - p.PreRLong + i * p.LongStep];
            double baseline = 0.0;
            for (int i = 0; i < p.BaseLen; i++) baseline = N.F(baseline + ecg[rWave + (p.BaseOff - p.PreR + i)]);
            baseline = N.F(baseline / N.F(p.BaseLen));
            for (int i = 0; i < longLen; i++) beat[i] = N.F(beat[i] - baseline);
            return beat;
        }

        /// <summary><c>BuildSegmentFromECG</c>: returns the number of beats averaged in this block.</summary>
        public int Build(double[] ecgIn, byte[] sat, int[] rWavesRaw, int[] correlatedLeads, double[] corr, double[] correction, int block)
        {
            int slot = block % RingBlocks;
            int length = ecgIn.Length;
            var rWaves = new int[rWavesRaw.Length];
            for (int i = 0; i < rWaves.Length; i++) rWaves[i] = N.Mod(rWavesRaw[i], length);
            var ecg = (double[])ecgIn.Clone();
            if (rWaves.Length > 0) RemoveBaseline(ecg, length, rWaves);
            ring[slot] = new double[p.BeatLength];
            longRing[slot] = new double[p.LongLen];
            int beats = 0, longBeats = 0;
            for (int i = 0; i < rWaves.Length - 1; i++)
            {
                if (correlatedLeads[i] < p.MinCorrelatedLeads || !(corr[i] >= 1.0 * p.MinBeatCorr)) continue;
                double[] beat = QrsForAvg(ecg, length, sat, rWaves[i]);
                if (beat != null)
                {
                    if (p.Fine) beat = Filters.FineAlign(beat, correction[i]);
                    double[] slotSum = ring[slot];
                    for (int k = 0; k < p.BeatLength; k++) slotSum[k] = N.F(slotSum[k] + beat[k]);
                    beats++;
                }
                beat = LongQrs(ecg, length, sat, rWaves[i]);
                if (beat != null)
                {
                    if (p.Fine) beat = Filters.FineAlign(beat, correction[i]);
                    double[] longSum = longRing[slot];
                    for (int k = 0; k < p.LongLen; k++) longSum[k] = N.F(longSum[k] + beat[k]);
                    longBeats++;
                }
            }
            int intervals = rWaves.Length - 1;
            double beatShare = intervals != 0 ? 1.0 * beats / intervals : double.NaN;
            if (beats >= p.MinBeatsPerBlock || beatShare >= p.MinBeatShare)
            {
                blockOk[slot] = 1;
                blockBeats[slot] = beats;
            }
            else
            {
                blockOk[slot] = 0;
                blockBeats[slot] = 0;
                ring[slot] = new double[p.BeatLength];
            }
            if (longBeats > 0 && blockOk[slot] == 1)
            {
                double longBeatsF = N.F(longBeats);
                double[] longSum = longRing[slot];
                for (int k = 0; k < p.LongLen; k++) longSum[k] = N.F(longSum[k] / longBeatsF);
            }
            else longRing[slot] = new double[p.LongLen];
            int leavingA = (slot - p.WinA + RingBlocks) % RingBlocks;
            int leavingB = (slot - p.WinB + RingBlocks) % RingBlocks;
            for (int k = 0; k < p.BeatLength; k++)
            {
                sumA[k] = N.F(sumA[k] + ring[slot][k] - ring[leavingA][k]);
                sumB[k] = N.F(sumB[k] + ring[slot][k] - ring[leavingB][k]);
            }
            for (int k = 0; k < p.LongLen; k++) sumL[k] = N.F(sumL[k] + longRing[slot][k] - longRing[leavingA][k]);
            return beats;
        }

        /// <summary><c>GetSegmentData(nSegment = block)</c>.</summary>
        public SegOut Segment(int block)
        {
            var result = new SegOut();
            int blocksA = 0, beatsA = 0;
            for (int i = 0; i < p.WinA; i++)
            {
                int slot = N.Mod(block - i + RingBlocks, RingBlocks);
                if (blockOk[slot] > 0) { beatsA += blockBeats[slot]; blocksA++; }
            }
            if (blocksA < p.MinA)
            {
                result.OkA = false;
                result.AvgA = Arr.Filled(p.BeatLength, double.NaN);
                result.LongA = Arr.Filled(p.LongLen, double.NaN);
            }
            else
            {
                result.OkA = true;
                double beatsF = N.F(beatsA), blocksF = N.F(blocksA);
                result.AvgA = new double[p.BeatLength];
                for (int k = 0; k < p.BeatLength; k++) result.AvgA[k] = N.F(sumA[k] / beatsF);
                result.LongA = new double[p.LongLen];
                for (int k = 0; k < p.LongLen; k++) result.LongA[k] = N.F(sumL[k] / blocksF);
            }
            int blocksB = 0, beatsB = 0;
            for (int i = 0; i < p.WinB; i++)
            {
                int slot = N.Mod(block - i + RingBlocks, RingBlocks);
                if (blockOk[slot] > 0) { beatsB += blockBeats[slot]; blocksB++; }
            }
            if (blocksB < p.MinB)
            {
                result.OkB = false;
                result.AvgB = Arr.Filled(p.BeatLength, double.NaN);
            }
            else
            {
                result.OkB = true;
                double beatsF = N.F(beatsB);
                result.AvgB = new double[p.BeatLength];
                for (int k = 0; k < p.BeatLength; k++) result.AvgB[k] = N.F(sumB[k] / beatsF);
            }
            int current = block % RingBlocks;
            if (blockOk[current] == 0)
            {
                result.Cur = new double[p.BeatLength];
                result.CurOk = false;
            }
            else
            {
                double countF = N.F(blockBeats[current]);
                result.Cur = new double[p.BeatLength];
                for (int k = 0; k < p.BeatLength; k++) result.Cur[k] = N.F(ring[current][k] / countF);
                result.CurOk = true;
            }
            result.CurCount = blockBeats[current];
            return result;
        }
    }
}
