using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>FFT_Data</c> (DIF butterflies + bit-reversal), double arithmetic.</summary>
    internal sealed class Fft
    {
        private readonly int n, stages;
        private readonly double[] c, s;
        private readonly int[] rev;

        public Fft(int size, double[] cosT, double[] sinT)
        {
            n = size;
            stages = 1;
            int k = 2;
            while (k < n + 1 && k != n) { stages++; k *= 2; }
            int half = n / 2;
            if (cosT != null) { c = cosT; s = sinT; }
            else
            {
                c = new double[half];
                s = new double[half];
                for (int i = 0; i < half; i++)
                {
                    c[i] = N.Cos(Math.PI * 2.0 * i / n);
                    s[i] = N.Sin(Math.PI * 2.0 * i / n);
                }
            }
            rev = new int[n];
            int m = 1, step = half;
            while (m < n)
            {
                for (int j = m; j < 2 * m; j++) rev[j] = rev[j - m] + step;
                m *= 2;
                step /= 2;
            }
        }

        public void Run(double[] xr, double[] xi, bool inverse, out double[] outRe, out double[] outIm)
        {
            var re = new double[n];
            var im = new double[n];
            Array.Copy(xr, re, Math.Min(xr.Length, n));
            if (xi != null) Array.Copy(xi, im, Math.Min(xi.Length, n));
            int num = n;
            int tw = 1;
            for (int st = 0; st < stages; st++)
            {
                num /= 2;
                int j = 0;
                while (j < n)
                {
                    for (int k = 0; k < num; k++)
                    {
                        int t = k * tw;
                        double dr = re[j] - re[j + num];
                        double di = im[j] - im[j + num];
                        double a, b;
                        if (!inverse)
                        {
                            a = dr * c[t] - di * s[t];
                            b = dr * s[t] + di * c[t];
                        }
                        else
                        {
                            a = dr * c[t] + di * s[t];
                            b = (0.0 - dr) * s[t] + di * c[t];
                        }
                        re[j] = re[j] + re[j + num];
                        im[j] = im[j] + im[j + num];
                        re[j + num] = a;
                        im[j + num] = b;
                        j++;
                    }
                    j += num;
                }
                tw = tw + tw;
            }
            outRe = new double[n];
            outIm = new double[n];
            for (int i = 0; i < n; i++) { outRe[i] = re[rev[i]]; outIm[i] = im[rev[i]]; }
        }
    }

    /// <summary>S7 constant tables (runtime dump for FFT twiddles, FFT weights and envelope FIR; Hilbert IIR computed).</summary>
    internal sealed class Constants
    {
        public double[] FftCos, FftSin, HqWeight, EnvFir, HilNum, HilDen;
        private Fft _fft;

        public Fft Fft512
        {
            get { return _fft ?? (_fft = new Fft(HqWeight.Length, FftCos, FftSin)); }
        }
    }

    internal sealed class RestLeadResult
    {
        public double RelPct, Abs, Noise, RoiRms, Tail;
        public bool Valid;
        public double[] Hf, Env;
    }

    /// <summary>ICMI path: HF filter, Hilbert envelope, EstimateRAZ, Rest CalcICMI and GetDiag (Python: pyhq.exact.icmi).</summary>
    internal static class Icmi
    {
        /// <summary><c>Math&lt;float&gt;.Sort</c>: Hoare quicksort (pivot in the middle), optionally permuting order.</summary>
        public static void EngineSort(double[] arr, int[] order)
        {
            if (arr.Length > 0) SortRec(arr, order, 0, arr.Length - 1);
        }

        private static void SortRec(double[] arr, int[] order, int l, int r)
        {
            int i = l, j = r;
            double piv = arr[(l + r) / 2];
            while (true)
            {
                if (arr[i] < piv && i < r) { i++; continue; }
                while (piv < arr[j] && j > l) j--;
                if (i <= j)
                {
                    double t = arr[i]; arr[i] = arr[j]; arr[j] = t;
                    if (order != null) { int o = order[i]; order[i] = order[j]; order[j] = o; }
                    i++; j--;
                }
                if (i > j) break;
            }
            if (l < j) SortRec(arr, order, l, j);
            if (i < r) SortRec(arr, order, i, r);
        }

        public static List<int> FindMaxima(double[] s, bool useEdge, int limit, out int num)
        {
            var o = new List<int>();
            num = 0;
            int n = s.Length;
            if (useEdge && s[0] > s[1]) { o.Add(0); num++; }
            for (int i = 1; i < n - 1; i++)
            {
                if ((s[i] > s[i - 1] && s[i] >= s[i + 1]) || (s[i] >= s[i - 1] && s[i] > s[i + 1]))
                {
                    if (num < limit) o.Add(i);
                    num++;
                }
            }
            if (useEdge && s[n - 1] > s[n - 2]) { o.Add(n - 1); num++; }
            if (num > o.Count) throw new InvalidOperationException("FindMaxima: more maxima than sLen/2 (candidate UB-4)");
            return o;
        }

        public static int Cross(double[] s, int p, bool forward)
        {
            int n = s.Length;
            if (forward)
            {
                if (p < n - 1)
                {
                    double v = s[p];
                    // seg = s[p+1:], i over range(len(seg)-1)
                    int segLen = n - (p + 1);
                    for (int i = 0; i < segLen - 1; i++)
                    {
                        double a = s[p + 1 + i], b = s[p + 2 + i];
                        if ((a > v && b < v) || (a < v && b > v)) return i + p + 1;
                    }
                }
                return -1;
            }
            if (p > 0)
            {
                double v = s[p];
                int k = p - 1;
                while (k > 0)
                {
                    if ((s[k] > v && s[k - 1] < v) || (s[k] < v && s[k - 1] > v)) return k;
                    k--;
                }
            }
            return -1;
        }

        /// <summary>Rest <c>CalcICMI.EstimateRAZ</c>: (rel, abs); reading s[−1] gives NaN.</summary>
        public static double EstimateRaz(double[] s, double f4, bool useEdge, bool stress, out double abs)
        {
            int n = s.Length;
            int num2;
            List<int> ptrL = FindMaxima(s, useEdge, n / 2, out num2);
            int[] ptr = ptrL.ToArray();
            var vals = new double[num2];
            for (int i = 0; i < num2; i++) vals[i] = s[ptr[i]];
            var order = new int[num2];
            for (int i = 0; i < num2; i++) order[i] = i;
            EngineSort(vals, order);
            double tot = 0.0, mx = 0.0;
            for (int ii = num2 - 1; ii > -1; ii--)
            {
                int p5 = ptr[order[ii]];
                if (p5 == -1) continue;
                int p6 = Cross(s, p5, true);
                int p7 = Cross(s, p5, false);
                if (p6 != -1)
                {
                    int j = order[ii] + 1;
                    while (j < num2 && ptr[j] < p6) { ptr[j] = -1; j++; }
                    bool skip = false;
                    if (!stress)
                    {
                        int k8 = 0;
                        for (int k = 0; k < num2; k++) if (p5 == ptr[k]) { k8 = k; break; }
                        double r = 0.0;
                        if (k8 < num2 - 1)
                        {
                            int pi = ptr[k8 + 1];
                            r = N.F(s[p5] / (pi < 0 ? double.NaN : s[pi]));
                        }
                        if (r < f4) skip = true;      // C# `continue`: the backward branch is skipped too
                    }
                    if (skip) continue;
                    double top = s[p5] > s[p6] ? s[p5] : s[p6];
                    double a = N.F(N.F(p6 - p5 + 1) * top);
                    for (int l = p5; l < p6 + 1; l++) a = N.F(a - s[l]);
                    tot = N.F(tot + a);
                    mx = !(mx > a) ? a : mx;
                }
                if (p7 == -1) continue;
                {
                    int j = order[ii] - 1;
                    while (j >= 0 && ptr[j] > p7) { ptr[j] = -1; j--; }
                    bool use = true;
                    if (!stress)
                    {
                        int k14 = 0;
                        for (int m = 0; m < num2; m++) if (p5 == ptr[m]) { k14 = m; break; }
                        double r = 0.0;
                        if (k14 > 0)
                        {
                            int pi = ptr[k14 - 1];
                            r = N.F(s[p5] / (pi < 0 ? double.NaN : s[pi]));
                        }
                        use = !(r < f4);
                    }
                    if (use)
                    {
                        double top = s[p5] > s[p7] ? s[p5] : s[p7];
                        double a = N.F(N.F(p5 - p7 + 1) * top);
                        for (int l = p7; l < p5 + 1; l++) a = N.F(a - s[l]);
                        tot = N.F(tot + a);
                        mx = !(mx > a) ? a : mx;
                    }
                }
            }
            double ssum = 0.0;
            foreach (double v in s) ssum = N.F(ssum + v);
            abs = tot;
            return N.F(tot / ssum);
        }

        /// <summary><c>CalcHQ.CompFFTFilter</c>.</summary>
        public static double[] HfFilter(double[] x, Constants K)
        {
            int n = K.HqWeight.Length;
            Fft fft = K.Fft512;
            double[] re, im;
            fft.Run(x, null, false, out re, out im);
            var a = new double[n];
            var b = new double[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = N.F(re[i] * K.HqWeight[i]);
                b[i] = N.F(im[i] * K.HqWeight[i]);
            }
            double[] re2, im2;
            fft.Run(a, b, true, out re2, out im2);
            var o = new double[x.Length];
            for (int i = 0; i < x.Length; i++) o[i] = N.F(re2[i]);
            return o;
        }

        /// <summary><c>Hilbert.CalcHilbert</c> + <c>GetAbs</c> + low-pass filtfilt.</summary>
        public static double[] HilbertAbs(double[] x, Constants K)
        {
            int nx = x.Length;
            int n = 1;
            while (n < nx) n *= 2;
            Fft fft = n == K.FftCos.Length * 2 ? K.Fft512 : new Fft(n, null, null);
            double[] re, im;
            fft.Run(x, null, false, out re, out im);
            var h = new double[n];
            h[0] = 1.0;
            int m;
            if ((nx / 2) * 2 == nx) { m = nx / 2; h[m] = 1.0; }
            else { m = (nx + 1) / 2 - 1; h[m] = 2.0; }
            for (int i = 1; i < m; i++) h[i] = 2.0;
            var a = new double[n];
            var b = new double[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = N.F(N.F(re[i]) * h[i]);
                b[i] = N.F(N.F(im[i]) * h[i]);
            }
            double[] re2, im2;
            fft.Run(a, b, true, out re2, out im2);
            double nf = N.F(n);
            var o = new double[nx];
            for (int i = 0; i < nx; i++)
            {
                double ar = N.F(N.F(re2[i]) / nf);
                double ai = N.F(N.F(im2[i]) / nf);
                o[i] = N.F(Math.Sqrt(ar * ar + ai * ai));
            }
            if (K.HilNum.Length > 0) o = Filters.FiltFilt(K.HilNum, K.HilDen, o);
            return o;
        }

        /// <summary>UB-7 tail window of <c>CalcHQValues</c> (heap mode: 12 zeros after the buffer, then NaN).</summary>
        public static double TailSumSq(double[] hf, int r1, int n86, int n88)
        {
            int lo = n88 + r1, n = hf.Length;
            double acc2 = 0.0;
            for (int i = lo; i < lo + n86; i++)
            {
                double v;
                if (i < n) v = hf[i];
                else if (i - n < 12) v = 0.0;
                else v = double.NaN;
                acc2 = N.F(acc2 + v * v);
            }
            return acc2;
        }

        /// <summary>HQHandler.CalcICMIAlg input: the F41-window average of the middle block (BuildAvgSignal).</summary>
        public static double[] BuildAvgSignal(List<double[]> curs, List<int> cnts, int beat, int winB)
        {
            int n = curs.Count;
            var seg = new double[60][];
            for (int i = 0; i < 60; i++) seg[i] = new double[beat];
            var sumB = new double[beat];
            var ok = new int[60];
            var cnt = new int[60];
            int num4 = n / 2 - 1;
            int num8 = (int)Math.Floor(n / 2.0);
            int target = N.Mod(num4 + num8, n);           // the block whose output lands in store[num4]
            if (num4 < 0) throw new InvalidOperationException("BuildAvgSignal: too few blocks");
            double[] result = null;
            for (int k = 0; k <= target; k++)
            {
                int b = k % 60;
                int nr = cnts[k];
                ok[b] = nr > 0 ? 1 : 0;
                cnt[b] = nr;
                double nf = N.F(nr);
                var sb = new double[beat];
                for (int i = 0; i < beat; i++) sb[i] = N.F(curs[k][i] * nf);
                seg[b] = sb;
                int b3 = (b - winB + 60) % 60;
                for (int j = 0; j < beat; j++) sumB[j] = N.F(sumB[j] + seg[b][j] - seg[b3][j]);
                if (k == target)
                {
                    int qb = 0;
                    for (int i = 0; i < winB; i++)
                    {
                        int kk = N.Mod(k - i + 60, 60);
                        if (ok[kk] > 0) qb += cnt[kk];
                    }
                    double q = N.F(qb);
                    result = new double[beat];
                    for (int i = 0; i < beat; i++) result[i] = N.F(sumB[i] / q);
                }
            }
            return result;
        }

        /// <summary>Rest CalcICMI single-average path for one lead.</summary>
        public static RestLeadResult CalcLead(double[] avg, int r0, int r1, IDictionary<int, double> F, Constants K)
        {
            var res = new RestLeadResult { RelPct = double.NaN, Abs = double.NaN, Noise = double.NaN, Hf = new double[0], Env = new double[0] };
            if (r0 == 0 || r1 == 0) return res;
            double[] hf = HfFilter(avg, K);
            double acc = 0.0;
            for (int i = r0; i < r1; i++) acc = N.F(acc + hf[i] * hf[i]);
            int n86 = (int)F[86], n88 = (int)F[88];
            double acc2 = TailSumSq(hf, r1, n86, n88);
            double roiRms = N.F(Math.Sqrt(1.0 * acc / (r1 - r0)));
            double tail = N.F(Math.Sqrt(1.0 * acc2 / n86));
            int off = (int)F[208];
            if (off != 0) off *= (int)(F[1] / 1000.0);
            int start = r0 + off - 1;
            int length = r1 - r0 + 1 - off * 2;
            double[] env = HilbertAbs(hf, K);
            double[] s = Arr.Slice(env, start, start + length);
            double ab;
            double rel = EstimateRaz(s, F[219], F[202] != 0, false, out ab);
            double ratio = tail != 0.0 ? N.F(roiRms / tail) : double.PositiveInfinity;
            bool valid = tail < F[193] && ratio > F[204] && roiRms > F[205];
            res.RoiRms = roiRms;
            res.Tail = tail;
            res.Hf = hf;
            res.Env = env;
            if (!valid) return res;
            res.Valid = true;
            bool flag = tail < F[203] && N.F(roiRms / tail) > F[204] && roiRms >= F[205] && !double.IsNaN(rel);
            if (!flag) return res;
            res.RelPct = N.F(100.0 * rel);
            res.Abs = ab;
            res.Noise = tail;
            return res;
        }

        /// <summary><c>ICMIDiag.GetDiag</c> (Rest, age correction).</summary>
        public static int GetDiag(double[] rels, int r0, int r1, int age, IDictionary<int, double> F)
        {
            int i20 = (int)F[220], i21 = (int)F[221], i22 = (int)F[222];
            double thr = N.F(i21 - (N.F(i21) - N.F(F[212])) / (1.0 + N.Exp(-i22 * (age - i20))));
            int pos = 0, valid = 0;
            foreach (double r in rels)
            {
                if (double.IsNaN(r)) continue;
                valid++;
                if (r >= thr) pos++;
            }
            int width = r1 - r0 + 1;
            if (width > (int)F[53]) return 1;
            if (pos >= (int)F[214]) return 11;
            if (valid < (int)F[216]) return 7;
            if (pos > (int)F[215]) return 12;
            return 10;
        }
    }
}
