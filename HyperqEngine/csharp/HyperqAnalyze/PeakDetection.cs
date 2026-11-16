using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary>
    /// <c>PeakDetection</c> threshold state, one per lead, kept across blocks (Python: peakdet.ThresholdState): a ring
    /// of recent detection-signal values whose mean + SdFactor × SD is the peak threshold.
    /// </summary>
    internal sealed class ThresholdState
    {
        public readonly int RingLength;
        public readonly double SdFactor;
        public readonly int Warmup;
        public double[] Ring;
        public int Pos;
        public double Sum, SumSq, Threshold;
        public bool Inited;
        public int Candidates;              // peak candidates seen in the last block

        public ThresholdState(int ringLength, double sdFactor, int warmup)
        {
            RingLength = ringLength; SdFactor = sdFactor; Warmup = warmup;
            Ring = new double[0];
        }

        public int Init(double[] signal)
        {
            if (Inited) return 1;
            Sum = 0.0;
            SumSq = 0.0;
            Ring = new double[RingLength];
            for (int i = 0; i < RingLength; i++)
            {
                double v = signal[i];
                Ring[i] = v;
                Sum = N.F(Sum + 1.0 * v);
                SumSq = N.F(SumSq + 1.0 * v * v);
            }
            Inited = true;
            return RingLength;
        }
    }

    internal sealed class PeakParams
    {
        public int SampleRate;          // F1
        public int MinRr;               // F91: closer peaks are one beat (the larger wins)
        public int ShortRr;             // F92: below this a new peak must be at least 0.75 of the last
        public int BaselineLen;         // F106: median baseline removed before detection
        public int History;             // F144
        public int RingLength;          // F104
        public double SatMax;           // F5: values at or above this are not peaks
        public double AmplitudeFloor;   // F107: min amplitude of a peak
        public double SdFactor;         // F105
    }

    /// <summary><c>PeakDetection.DetectQRSComplexes</c> and <c>HeartRate.ChkCoincident / DeleteShortRR</c>.</summary>
    internal static class PeakDetection
    {
        private const int SmoothMedianWidth = 13;     // median filter of the detection signal
        private const int SatCheckHalfWidth = 10;     // samples each side of a peak that must not be saturated
        private const double ReplaceRatio = 0.5;      // within ShortRr a peak over twice the last replaces it
        private const double ShortRrMinRatio = 0.75;  // within ShortRr a new beat must be 0.75 of the last
        private const double MinPeakRatio = 0.3;      // beyond ShortRr a new beat must be 0.3 of the last

        /// <summary>R-wave positions in one lead's block.</summary>
        public static List<int> Detect(double[] ecg, byte[] sat, PeakParams p, ThresholdState st, double[] emgNum, double[] emgDen)
        {
            int length = ecg.Length;
            // Detection signal: baseline removed, 13-point median, EMG filter, absolute value.
            double[] signal = CMedian.SubtractMedian(ecg, p.BaselineLen);
            signal = CMedian.MedianFilter(signal, SmoothMedianWidth);
            signal = Filters.FiltFilt(emgNum, emgDen, signal);
            for (int t = 0; t < signal.Length; t++) signal[t] = Math.Abs(signal[t]);
            int start = st.Init(signal);

            var peaks = new List<int>();
            double lastPeakValue = 0.0;
            int candidates = 0;
            double ringLengthF = N.F(st.RingLength);
            double ringLengthMinus1 = N.F(st.RingLength - 1);
            double amplitudeFloor = p.AmplitudeFloor, satMax = p.SatMax, sdFactor = st.SdFactor;
            int pos = st.Pos;
            double[] ring = st.Ring;
            int ringLength = st.RingLength;
            int i = start;
            while (i < length - 1)
            {
                double value = signal[i];
                double sum = st.Sum, sumSq = st.SumSq;
                double variance = sumSq - sum * sum / ringLengthF;
                if (variance > 0.0) st.Threshold = N.F(sum / ringLengthF + sdFactor * Math.Sqrt((sumSq - sum * sum / ringLengthF) / ringLengthMinus1));
                double threshold = st.Threshold;
                if (Math.Abs(ecg[i]) > amplitudeFloor && Math.Abs(value) > amplitudeFloor / 2.0 && value < satMax && value > threshold
                    && value >= signal[i - 1] && value >= signal[i + 1])
                {
                    candidates++;
                    int lo = Math.Max(0, i - SatCheckHalfWidth);
                    int hi = i + SatCheckHalfWidth < length ? i + SatCheckHalfWidth : length;
                    int unsaturated = 0;
                    for (int t = lo; t < hi; t++) unsaturated += sat[t];
                    if (unsaturated < hi - lo) { i++; continue; }
                    if (peaks.Count == 0)
                    {
                        peaks.Add(i);
                        lastPeakValue = value;
                    }
                    else
                    {
                        int distance = i - peaks[peaks.Count - 1];
                        if (distance < p.MinRr)
                        {
                            if (value > lastPeakValue) { peaks[peaks.Count - 1] = i; lastPeakValue = value; }
                            candidates--;
                        }
                        else if (distance < p.ShortRr)
                        {
                            if (lastPeakValue / value < ReplaceRatio) { peaks[peaks.Count - 1] = i; lastPeakValue = value; }
                            else if (value / lastPeakValue > ShortRrMinRatio) { peaks.Add(i); lastPeakValue = value; }
                        }
                        else if (value / lastPeakValue > MinPeakRatio || distance > p.SampleRate)
                        {
                            peaks.Add(i);
                            lastPeakValue = value;
                        }
                    }
                }
                if (i > st.Warmup / 2)
                {
                    double oldest = ring[pos];
                    ring[pos] = value;
                    pos = (pos + 1) % ringLength;
                    st.Sum = N.F(st.Sum - oldest + value);
                    st.SumSq = N.F(st.SumSq - oldest * oldest + value * value);
                }
                i++;
            }
            st.Pos = pos;
            st.Candidates = candidates;
            return peaks;
        }

        /// <summary>
        /// <c>HeartRate.ChkCoincident</c>: groups the 12 leads' peaks lying within <paramref name="validDistance"/>
        /// and keeps the group's mean when enough leads saw it. state = {last beat, last RR}, kept across calls.
        /// </summary>
        public static List<int> ChkCoincident(List<int> peaks, int validDistance, int minNum, int[] state)
        {
            var merged = new List<int>();
            int i = 0, peakCount = peaks.Count;
            while (i < peakCount)
            {
                int first = peaks[i];
                long total = first;
                int leadCount = 1;
                i++;
                while (i < peakCount && peaks[i] - first <= validDistance)
                {
                    total += peaks[i];
                    leadCount++;
                    i++;
                }
                int mean = (int)((double)total / leadCount);
                if (leadCount < minNum)
                {
                    if (mean - state[0] <= state[1] - N.FloorDiv(validDistance, 2)) continue;
                    if (leadCount < Math.Max(2, minNum - 2)) continue;
                }
                merged.Add(mean);
                state[1] = mean - state[0];
                state[0] = mean;
            }
            return merged;
        }

        /// <summary><c>HeartRate.DeleteShortRR</c>: two beats closer than <paramref name="minRR"/> become one, at their midpoint.</summary>
        public static List<int> DeleteShortRR(List<int> peaks, int minRR)
        {
            var kept = new List<int>();
            if (peaks.Count == 0) return kept;
            kept.Add(peaks[0]);
            for (int j = 1; j < peaks.Count; j++)
            {
                int peak = peaks[j];
                if (peak - kept[kept.Count - 1] > minRR) kept.Add(peak);
                else kept[kept.Count - 1] = (int)(0.5 * (peak + kept[kept.Count - 1]));
            }
            return kept;
        }
    }
}
