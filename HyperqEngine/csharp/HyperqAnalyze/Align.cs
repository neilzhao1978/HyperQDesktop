using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>XCorr</c> helpers (Python: align.sum_xy / max_correlation / comp_correlation).</summary>
    internal static class XCorr
    {
        public static double SumXY(double[] x, double[] y, int n)
        {
            double s = 0.0;
            for (int i = 0; i < n; i++) s = N.F(s + x[i] * y[i]);
            return s;
        }

        /// <summary><c>XCorr.MaxCorrelation</c> → (maxCor, maxInd).</summary>
        public static double MaxCorrelation(double[] X, double[] Y, int n, int shift, out int bi)
        {
            double a = SumXY(X, X, n);
            double b = SumXY(Y, Y, n);
            int m = 2 * n - 1;
            double norm = N.F(Math.Sqrt(a * b) / (m + 1) * m);
            bi = 0;
            if (norm < 1e-08) return 0.0;
            double best = 0.0;
            int i = shift;
            while (i < n)
            {
                double s = 0.0;
                int off = n - 1 - i;
                for (int j = 0; j < i + 1; j++) s = N.F(s + X[j] * Y[off + j]);
                if (s > best) { best = s; bi = i; }
                i++;
            }
            while (i < m - shift * 2)
            {
                double s = 0.0;
                int off = i - n + 1;
                for (int j = 0; j < m - i; j++) s = N.F(s + X[off + j] * Y[j]);
                if (s > best) { best = s; bi = i; }
                i++;
            }
            return N.F(best / norm);
        }

        public static double MaxCorrelation(double[] X, double[] Y, int n, int shift = 0)
        {
            int bi;
            return MaxCorrelation(X, Y, n, shift, out bi);
        }

        /// <summary><c>XCorr.comp_correlation</c>; null when norm &lt; 1e-8 (the engine leaves CorrArr untouched).</summary>
        public static double[] CompCorrelation(double[] X, int lx, double[] Y, int ly, int lcorr, int minDist)
        {
            double a = SumXY(X, X, lx);
            double b = SumXY(Y, Y, ly);
            double norm = N.F(Math.Sqrt(a * b) / (lcorr + 1) * lcorr);
            if (norm < 1e-08) return null;
            var o = new List<double>(lcorr);
            int c = 0;
            int i = ly + minDist;
            while (i < ly)
            {
                double s = 0.0;
                for (int j = 0; j < i + 1; j++) s = N.F(s + X[j] * Y[ly - 1 - i + j]);
                o.Add(N.F(1.0 * s / norm));
                c++;
                i++;
            }
            while (i < lx && c < lcorr)
            {
                double s = 0.0;
                int k = 0;
                for (int j = i - ly; j < i; j++) { s = N.F(s + X[j] * Y[k]); k++; }
                o.Add(N.F(1.0 * s / norm));
                c++;
                i++;
            }
            while (c < lcorr)
            {
                double s = 0.0;
                for (int j = 0; j < ly + lx - i - 1; j++) s = N.F(s + X[i - ly + j + 1] * Y[j]);
                o.Add(N.F(1.0 * s / norm));
                c++;
                i++;
            }
            return o.ToArray();
        }
    }

    internal sealed class AlignParams
    {
        public int Fs, PlFreq, Hist, QrsLen;
        public double ThrFirst, ThrUpdate, AlignedThr;
        public bool Fine;
        public int[] Leads;
        public double[] Num, Den;
    }

    /// <summary><c>PeakAlignment</c> (state kept across blocks).</summary>
    internal sealed class PeakAlignment
    {
        public readonly AlignParams P;
        private readonly int L, h, lcorr;
        private readonly double[][] templates;
        private double[] tsum;
        private double[] qrs;
        private double[] corr;
        private int count;
        private bool found;
        private double[] data;
        private int n;
        private readonly int[] faOff = new int[5];
        private readonly double[] faA = new double[5], faB = new double[5];

        public PeakAlignment(AlignParams p)
        {
            P = p;
            L = p.QrsLen;
            h = (L - 1) / 2;
            lcorr = 2 * L - 1;
            templates = new double[100][];
            for (int i = 0; i < 100; i++) templates[i] = new double[L];
            tsum = new double[L];
            qrs = new double[L];
            corr = new double[lcorr];
            double n2 = 0.0, n3 = 0.0;
            for (int i = 0; i < 5; i++)
            {
                double v = N.F(1.0 * (i - 2));
                n2 = N.F(n2 + v * v);
                n3 = N.F(n3 + v * v * v * v);
            }
            double n5 = N.F((5.0 * n3 - n2 * n2) / n2);
            for (int i = 0; i < 5; i++)
            {
                double v = N.F(1.0 * (i - 2));
                faOff[i] = (int)v;
                faA[i] = N.F(n5 * v);
                faB[i] = N.F(2.0 * (5.0 * (v * v) - n2));
            }
        }

        public void SetData(double[] ecg)
        {
            n = ecg.Length;
            data = Filters.FiltFilt(P.Num, P.Den, ecg);
        }

        private bool GetQrs(byte[] sat, int rwave)
        {
            rwave = N.Mod(rwave, n);
            if (rwave - h + L >= n || rwave - h < 0) return false;
            int s = 0;
            for (int i = rwave - h; i < rwave - h + L; i++) s += sat[i];
            if (s < L) return false;
            qrs = new double[L];
            Array.Copy(data, rwave - h, qrs, 0, L);
            return true;
        }

        private bool CheckFirst()
        {
            double mean, sd;
            Arr.MeanStd(qrs, out mean, out sd);
            var idx = new List<int>();
            for (int i = 1; i < L - 1; i++)
                if (qrs[i] > qrs[i - 1] && qrs[i] > qrs[i + 1] && qrs[i] > mean + sd) idx.Add(i);
            double acc = 0.0;
            for (int j = 1; j < idx.Count; j++)
                acc = N.F(acc + N.F(1.0 * (idx[j] - idx[j - 1]) / (idx.Count - 1)));
            double f = acc != 0.0 ? N.F(1.0 * P.Fs / acc) : double.PositiveInfinity;
            if (idx.Count + 2 > (int)(1.0 * L * P.PlFreq / P.Fs) && Math.Abs(f - P.PlFreq) < 10.0) return false;
            return true;
        }

        private bool FindFirst(byte[] sat, ref int rw)
        {
            if (!GetQrs(sat, rw)) return false;
            double v;
            int k;
            double mn, mx;
            int mi, xi;
            Arr.MinArr(qrs, out mn, out mi);
            Arr.MaxArr(qrs, out mx, out xi);
            if (Math.Abs(mn) > Math.Abs(mx)) { v = mn; k = mi; } else { v = mx; k = xi; }
            if (!GetQrs(sat, rw + k - h)) return false;
            rw = rw + k - h;
            templates[count % 10] = (double[])qrs.Clone();
            count++;
            if (count >= 10)
            {
                int ok = 0;
                for (int i = 0; i < 10; i++)
                    if (XCorr.MaxCorrelation(templates[i], qrs, L) > P.ThrFirst) ok++;
                if (ok >= 8 && CheckFirst())
                {
                    templates[0] = (double[])qrs.Clone();
                    return true;
                }
            }
            return false;
        }

        public bool DetectFirst(byte[] sat, ref int rw)
        {
            if (!found) found = FindFirst(sat, ref rw);
            else if (GetQrs(sat, rw))
            {
                int k;
                double c = XCorr.MaxCorrelation(templates[0], qrs, L, 0, out k);
                k -= L;
                if (Math.Abs(k) < L / 2.0) rw -= k;
                if (c > P.ThrFirst) templates[0] = (double[])qrs.Clone();
            }
            return found;
        }

        public void SetFirst(byte[] sat, int rwave)
        {
            GetQrs(sat, rwave);
            for (int i = 0; i < 100; i++) templates[i] = (double[])qrs.Clone();
            double hundred = N.F(100.0);
            tsum = new double[L];
            for (int i = 0; i < L; i++) tsum[i] = N.F(hundred * qrs[i]);
            count = 1;
        }

        private static double PyIndex(double[] a, int j)
        {
            if (j < 0) j += a.Length;
            return a[j];
        }

        private double FineAlignment(double[] c, int k)
        {
            if (!P.Fine) return 0.0;
            double a = 0.0, b = 0.0;
            for (int i = 0; i < 5; i++)
            {
                int j = k + faOff[i];
                a = N.F(a + faA[i] * PyIndex(c, j));
                b = N.F(b + faB[i] * PyIndex(c, j));
            }
            return b == 0.0 ? 0.0 : N.F(a / b);
        }

        /// <summary>Returns (Correction, CorrVal) and moves rw.</summary>
        public void Align(byte[] sat, ref int rw, out double correction, out double value)
        {
            correction = 0.0;
            value = 0.0;
            if (!GetQrs(sat, rw)) return;
            double[] c = XCorr.CompCorrelation(tsum, L, qrs, L, lcorr, -L);
            if (c != null) corr = c;
            double v;
            int k;
            Arr.MaxArr(corr, out v, out k);
            double fix = FineAlignment(corr, k);
            k -= L;
            if (Math.Abs(k) < L / 2.0) rw -= k;
            else v = 0.0;
            correction = fix;
            value = v;
        }

        public void UpdateTemplate(byte[] sat, int rwave, double correction)
        {
            count %= 100;
            if (!GetQrs(sat, rwave)) return;
            if (P.Fine) qrs = Filters.FineAlign(qrs, correction);
            double c = XCorr.MaxCorrelation(tsum, qrs, L);
            if (c > P.ThrUpdate)
            {
                double[] old = templates[count];
                templates[count] = (double[])qrs.Clone();
                var ns = new double[L];
                for (int i = 0; i < L; i++) ns[i] = N.F(tsum[i] + qrs[i] - old[i]);
                tsum = ns;
                count = (count + 1) % 100;
            }
        }
    }

    /// <summary><c>BspAlgorithm.AlignComplexes</c> state.</summary>
    internal sealed class AlignState
    {
        public PeakAlignment[] Pas;
        public bool First;
        public int Total;
        public int Head;
        public readonly double[] CorrRing = new double[1000];

        /// <summary>Rewrites rwaves in place and returns the Aligned flags.</summary>
        public int[] AlignComplexes(double[][] bufs, byte[][] sats, int[] rwaves)
        {
            AlignParams p = Pas[0].P;
            for (int i = 0; i < Pas.Length; i++) Pas[i].SetData(bufs[p.Leads[i]]);
            var aligned = new int[rwaves.Length];
            for (int j = 0; j < rwaves.Length; j++)
            {
                if (!First)
                {
                    long tot = 0;
                    int cnt = 0;
                    for (int i = 0; i < Pas.Length; i++)
                    {
                        int rw = rwaves[j];
                        if (Pas[i].DetectFirst(sats[p.Leads[i]], ref rw)) { tot += rw; cnt++; }
                    }
                    if (cnt >= 3)
                    {
                        int t = (int)((double)tot / cnt);
                        First = true;
                        for (int i = 0; i < Pas.Length; i++) Pas[i].SetFirst(sats[p.Leads[i]], t);
                    }
                }
                if (!First) continue;
                var pos = new int[Pas.Length];
                var cor = new double[Pas.Length];
                var val = new double[Pas.Length];
                for (int i = 0; i < Pas.Length; i++)
                {
                    int rw = rwaves[j];
                    double c, v;
                    Pas[i].Align(sats[p.Leads[i]], ref rw, out c, out v);
                    pos[i] = rw;
                    cor[i] = c;
                    val[i] = v;
                }
                double vm;
                int km;
                Arr.MaxArr(val, out vm, out km);
                rwaves[j] = pos[km];
                int slot = (Head + j) % 1000;
                if (vm > p.AlignedThr)
                {
                    aligned[j] = 1;
                    for (int i = 0; i < Pas.Length; i++) Pas[i].UpdateTemplate(sats[p.Leads[i]], rwaves[j], cor[km]);
                    CorrRing[slot] = cor[km];
                }
                else
                {
                    CorrRing[slot] = 0.0;
                }
                Total++;
            }
            return aligned;
        }
    }
}
