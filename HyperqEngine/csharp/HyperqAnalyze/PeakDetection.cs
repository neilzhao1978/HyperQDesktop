using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>PeakDetection</c> threshold state, one per lead, kept across blocks (Python: peakdet.ThresholdState).</summary>
    internal sealed class ThresholdState
    {
        public readonly int Nring;
        public readonly double K;
        public readonly int Warmup;
        public double[] Ring;
        public int Pos;
        public double Sum, Sq, Thr;
        public bool Inited;
        public int Cand;

        public ThresholdState(int n, double k, int warmup)
        {
            Nring = n; K = k; Warmup = warmup;
            Ring = new double[0];
        }

        public int Init(double[] buf)
        {
            if (Inited) return 1;
            Sum = 0.0;
            Sq = 0.0;
            Ring = new double[Nring];
            for (int i = 0; i < Nring; i++)
            {
                double v = buf[i];
                Ring[i] = v;
                Sum = N.F(Sum + 1.0 * v);
                Sq = N.F(Sq + 1.0 * v * v);
            }
            Inited = true;
            return Nring;
        }
    }

    internal sealed class PeakParams
    {
        public int F1, F91, F92, F106, F144, F104;
        public double F5, F107, F105;
    }

    /// <summary><c>PeakDetection.DetectQRSComplexes</c> and <c>HeartRate.ChkCoincident / DeleteShortRR</c>.</summary>
    internal static class PeakDetection
    {
        public static List<int> Detect(double[] ecg, byte[] sat, PeakParams p, ThresholdState st, double[] emgNum, double[] emgDen)
        {
            int n = ecg.Length;
            double[] buf = CMedian.SubtractMedian(ecg, p.F106);
            buf = CMedian.MedianFilter(buf, 13);
            buf = Filters.FiltFilt(emgNum, emgDen, buf);
            for (int t = 0; t < buf.Length; t++) buf[t] = Math.Abs(buf[t]);
            int i0 = st.Init(buf);

            var r = new List<int>();
            double last = 0.0;
            int cand = 0;
            double nf = N.F(st.Nring);
            double nm1 = N.F(st.Nring - 1);
            double floor = p.F107, f5 = p.F5, k = st.K;
            int pos = st.Pos;
            double[] ring = st.Ring;
            int nring = st.Nring;
            int i = i0;
            while (i < n - 1)
            {
                double cur = buf[i];
                double s = st.Sum, q = st.Sq;
                double var = q - s * s / nf;
                if (var > 0.0) st.Thr = N.F(s / nf + k * Math.Sqrt((q - s * s / nf) / nm1));
                double thr = st.Thr;
                if (Math.Abs(ecg[i]) > floor && Math.Abs(cur) > floor / 2.0 && cur < f5 && cur > thr
                    && cur >= buf[i - 1] && cur >= buf[i + 1])
                {
                    cand++;
                    int lo = Math.Max(0, i - 10);
                    int hi = i + 10 < n ? i + 10 : n;
                    int ns = 0;
                    for (int t = lo; t < hi; t++) ns += sat[t];
                    if (ns < hi - lo) { i++; continue; }
                    if (r.Count == 0)
                    {
                        r.Add(i);
                        last = cur;
                    }
                    else
                    {
                        int d = i - r[r.Count - 1];
                        if (d < p.F91)
                        {
                            if (cur > last) { r[r.Count - 1] = i; last = cur; }
                            cand--;
                        }
                        else if (d < p.F92)
                        {
                            if (last / cur < 0.5) { r[r.Count - 1] = i; last = cur; }
                            else if (cur / last > 0.75) { r.Add(i); last = cur; }
                        }
                        else if (cur / last > 0.3 || d > p.F1)
                        {
                            r.Add(i);
                            last = cur;
                        }
                    }
                }
                if (i > st.Warmup / 2)
                {
                    double old = ring[pos];
                    ring[pos] = cur;
                    pos = (pos + 1) % nring;
                    st.Sum = N.F(st.Sum - old + cur);
                    st.Sq = N.F(st.Sq - old * old + cur * cur);
                }
                i++;
            }
            st.Pos = pos;
            st.Cand = cand;
            return r;
        }

        /// <summary><c>HeartRate.ChkCoincident</c>; state = {last, rr} kept across calls.</summary>
        public static List<int> ChkCoincident(List<int> peaks, int validDistance, int minNum, int[] state)
        {
            var o = new List<int>();
            int i = 0, n = peaks.Count;
            while (i < n)
            {
                int first = peaks[i];
                long total = first;
                int cnt = 1;
                i++;
                while (i < n && peaks[i] - first <= validDistance)
                {
                    total += peaks[i];
                    cnt++;
                    i++;
                }
                int mean = (int)((double)total / cnt);
                if (cnt < minNum)
                {
                    if (mean - state[0] <= state[1] - N.FloorDiv(validDistance, 2)) continue;
                    if (cnt < Math.Max(2, minNum - 2)) continue;
                }
                o.Add(mean);
                state[1] = mean - state[0];
                state[0] = mean;
            }
            return o;
        }

        /// <summary><c>HeartRate.DeleteShortRR</c>.</summary>
        public static List<int> DeleteShortRR(List<int> peaks, int minRR)
        {
            var o = new List<int>();
            if (peaks.Count == 0) return o;
            o.Add(peaks[0]);
            for (int j = 1; j < peaks.Count; j++)
            {
                int p = peaks[j];
                if (p - o[o.Count - 1] > minRR) o.Add(p);
                else o[o.Count - 1] = (int)(0.5 * (p + o[o.Count - 1]));
            }
            return o;
        }
    }
}
