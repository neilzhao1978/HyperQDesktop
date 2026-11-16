using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>HeartRate.CalcHeartRate</c> (state: last beat position − block length).</summary>
    internal sealed class HeartRate
    {
        private readonly int fs, blk;
        private readonly double cv, f1, f2;
        private int prev;

        public HeartRate(IDictionary<int, double> F)
        {
            fs = (int)F[1];
            cv = N.F(F[134]);
            f1 = N.F(F[135]);
            f2 = N.F(F[136]);
            blk = fs * 10;
        }

        public void Calc(int[] rws, int[] cls, out double hr, out double noisy)
        {
            int n = rws.Length;
            double rrmax = N.F(60.0 / f2);
            var pts = new List<int> { prev };
            for (int i = 0; i < n; i++) if (cls[i] != -1) pts.Add(rws[i]);
            if (1.0 * pts.Count / n < 0.25) pts = new List<int>(rws);
            prev = pts[pts.Count - 1] - blk;
            int k = 0;
            double s = 0.0, q = 0.0;
            for (int i = 1; i < pts.Count; i++)
            {
                double v = N.F(1.0 * (pts[i] - pts[i - 1]) / fs);
                if (v <= rrmax)
                {
                    s = N.F(s + v);
                    q = N.F(q + v * v);
                    k++;
                }
            }
            double mean, h, sd;
            if (k > 1)
            {
                mean = N.F(1.0 * s / k);
                h = N.F(60.0 / mean);
                sd = N.F(1.0 / (k - 1) * (q - 1.0 * s * s / k));
                sd = sd > 0.0 ? N.F(Math.Sqrt(sd)) : 0.0;
            }
            else { h = 0.0; mean = 0.0; sd = 0.0; }
            if (h <= f2) { hr = 0.0; noisy = 0.0; return; }
            noisy = h;
            double ratio = mean != 0.0 ? sd / mean : double.NaN;
            if (ratio > cv || sd > 2.0 / f1) { hr = 0.0; return; }
            hr = h;
        }
    }

    /// <summary>Stress engine S7: <c>NoiseControledHQ</c> → <c>AvgEcg_noise.Calculate</c> (Python: icmi_stress).</summary>
    internal static class IcmiStress
    {
        public struct Seg
        {
            public double Rms, Noise, Rel, Abs;
        }

        /// <summary><c>CalcHQValues(…, &amp;iCMIData)</c>: (roi rms, tail, rel, abs).</summary>
        private static void HqIcmi(double[] x, int r0, int r1, IDictionary<int, double> F, Constants K,
                                   out double rms, out double tail, out double rel, out double ab)
        {
            if (r0 == 0 || r1 == 0) { rms = tail = rel = ab = double.NaN; return; }
            double[] hf = Icmi.HfFilter(x, K);
            double acc = 0.0;
            for (int i = r0; i < r1; i++) acc = N.F(acc + hf[i] * hf[i]);
            int n86 = (int)F[86], n88 = (int)F[88];
            double acc2 = Icmi.TailSumSq(hf, r1, n86, n88);
            rms = N.F(Math.Sqrt(1.0 * acc / (r1 - r0)));
            tail = N.F(Math.Sqrt(1.0 * acc2 / n86));
            int off = (int)F[208];
            if (off != 0) off *= (int)(F[1] / 1000.0);
            double[] env = Icmi.HilbertAbs(hf, K);
            double[] s = Arr.Slice(env, r0 + off, r0 + off + (r1 - r0 + 1 - off * 2));
            rel = Icmi.EstimateRaz(s, 0.0, F[202] != 0, true, out ab);
        }

        /// <summary><c>AvgEcg_noise.Calculate</c>.</summary>
        public static Seg[] Calculate(List<double[]> curs, List<int> cnts, int r0, int r1, IDictionary<int, double> F, Constants K)
        {
            int n = curs.Count;
            int L = (int)F[14];
            int half = (int)(0.5 * (int)F[192]);
            int need = (int)F[191];
            double thr = N.F(F[193]);
            double f194 = N.F(F[194]);
            double f195 = N.F(F[195]);
            var o = new Seg[n];
            for (int i = 0; i < n; i++)
            {
                var res = new Seg { Rms = double.NaN, Noise = double.NaN, Rel = double.NaN, Abs = double.NaN };
                var acc = new double[L];
                Array.Copy(curs[i], acc, L);
                int n2 = cnts[i] > 0 ? 1 : 0;
                int n3 = 0;
                bool cached = false;                           // hq of the unchanged window is reused (pure function)
                double hRms = 0, hTail = 0, hRel = 0, hAbs = 0;
                for (int m = 1; m < half; m++)
                {
                    if (i + m < n && i - m >= 0)
                    {
                        if (cnts[i + m] > 0)
                        {
                            double[] c = curs[i + m];
                            for (int k = 0; k < L; k++) acc[k] = N.F(acc[k] + c[k]);
                            n2++;
                            cached = false;
                        }
                        else n3++;
                        if (cnts[i - m] > 0)
                        {
                            double[] c = curs[i - m];
                            for (int k = 0; k < L; k++) acc[k] = N.F(acc[k] + c[k]);
                            n2++;
                            cached = false;
                        }
                        else n3++;
                    }
                    double frac = (n2 + n3) != 0 ? 1.0 * n2 / (n2 + n3) : double.NaN;
                    if (n2 < need || !(frac > 0.7)) continue;
                    if (!cached)
                    {
                        HqIcmi(acc, r0, r1, F, K, out hRms, out hTail, out hRel, out hAbs);
                        cached = true;
                    }
                    if (!(1.0 * hTail / n2 < thr)) continue;
                    res.Rms = N.F(1.0 * hRms / n2);
                    res.Noise = N.F(1.0 * hTail / n2);
                    res.Rel = hRel;
                    res.Abs = N.F(1.0 * hAbs / n2);
                    break;
                }
                if (f194 != 0.0 && double.IsNaN(res.Rms))
                {
                    double q0, q1, q2, q3;
                    HqIcmi(acc, r0, r1, F, K, out q0, out q1, out q2, out q3);
                    double r7 = n2 != 0 ? N.F(1.0 * q0 / n2) : double.NaN;
                    double r8 = n2 != 0 ? N.F(1.0 * q1 / n2) : double.NaN;
                    double r9 = r8 != 0.0 ? N.F(r7 / r8) : double.NaN;
                    double frac = (n2 + n3) != 0 ? 1.0 * n2 / (n2 + n3) : double.NaN;
                    if (r9 >= f195 && frac > 0.25 && 1.0 < r7 && r7 < 10.0 && 0.1 < r8 && r8 < 1.5)
                    {
                        res.Rms = r7;
                        res.Noise = r8;
                    }
                }
                o[i] = res;
            }
            return o;
        }

        /// <summary><c>CalcHQ.CalcHQValues(…, retICMI = null)</c> envelope over [roi0, roi1) (the per-block HQ map).</summary>
        public static double[] HqEnvelope(double[] avg, int r0, int r1, Constants K)
        {
            if (r0 == 0 || r1 == 0) return new double[0];
            double[] hf = Icmi.HfFilter(avg, K);
            var sq = new double[hf.Length];
            for (int i = 0; i < hf.Length; i++) sq[i] = N.F(hf[i] * hf[i]);
            double[] env = Filters.FirNoPhase(K.EnvFir, sq);
            var hq = new double[r1 - r0];
            for (int i = r0; i < r1; i++) hq[i - r0] = env[i] >= 0 ? N.F(Math.Sqrt(env[i])) : double.NaN;
            return hq;
        }
    }

    /// <summary><c>BspAlgorithm.RecalcRCQ</c>, RCQ application type 101, Stress variant (Python: pyhq.exact.rcq).</summary>
    internal sealed class Rcq
    {
        private readonly IDictionary<int, double> F;
        private double f26, f17, f18, f19, f20;
        private readonly int i21, i22;
        private readonly bool b92, b132, b133;
        private readonly double f30, f31, f32;
        private int i2, i3, i4, i7, n;
        private double onset, offset, mphr;
        private double[][] rms, noise;
        private int[] qrs;
        public double[] Diff = new double[12], Rel = new double[12];
        private readonly double[] nan = new double[12], snr = new double[12];
        private readonly int[] flag = new int[12];
        public int[] Status = new int[12];
        public int Code = -1;

        public Rcq(IDictionary<int, double> f)
        {
            F = f;
            f26 = N.F(F[115]);
            f17 = N.F(F[63]);
            f18 = N.F(F[62]);
            f19 = N.F(F[61]);
            f20 = N.F(F[69]);
            i21 = (int)F[67];
            i22 = (int)F[68];
            b92 = F[70] != 0;
            b132 = F[46] != 0;
            b133 = F[47] != 0;
            f30 = N.F(F[157]);
            f31 = N.F(F[158]);
            f32 = N.F(F[159]);
        }

        /// <summary><c>Math&lt;T&gt;.round</c>: x − floor(x) ≥ 0.5 → ceil; NaN/inf → int.MinValue.</summary>
        private static int Rnd(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return int.MinValue;
            return x - Math.Floor(x) >= 0.5 ? (int)Math.Ceiling(x) : (int)Math.Floor(x);
        }

        private static double MedianF(double[] x)
        {
            var a = (double[])x.Clone();
            Icmi.EngineSort(a, null);
            return a[a.Length / 2];
        }

        private double TargetHr(double[] hr)
        {
            int k = (int)Math.Floor(N.F(1.0 * onset / 10.0));
            double s = 0.0;
            int c = 0;
            for (int i = 0; i < k; i++)
            {
                if (!double.IsNaN(hr[i]) && hr[i] > 0.0) { s = N.F(s + hr[i]); c++; }
            }
            if (c == 0) return 0.0;
            double rest = N.F(1.0 * s / c);
            double r = N.F(F[54]);
            if (r > 1.0) r = N.F(r / 100.0);
            return N.F(rest + r * N.F(mphr - rest));
        }

        private bool TimeFrame(double[] hr, int shift)
        {
            int f51 = (int)F[51], f52 = (int)F[52];
            int w = 5;
            double tol = N.F(5.0);
            if (onset < 0.0) return false;
            int rOn = Rnd(1.0 * onset / 10.0);
            i4 = Math.Max(0, rOn + shift);
            i2 = Math.Max(0, Rnd(1.0 * (onset + N.F(f51)) / 10.0) + shift);
            int n7;
            if (offset < onset)
            {
                i3 = n;
                n7 = n;
            }
            else
            {
                int n8 = Rnd(N.F(1.0 * (offset + N.F(f52)) / 10.0));
                i3 = n8 + shift >= n ? n : n8 + shift;
                int rOff = Rnd(1.0 * offset / 10.0);
                n7 = rOff >= n ? n : rOff;
            }
            if (mphr > 0.0 && i22 != 0)
            {
                double thr = TargetHr(hr);
                if (thr > 0.0)
                {
                    int n11 = i2 <= rOn + shift ? rOn + shift : i2;
                    int n12 = n11;
                    bool found = false;
                    int lo = w / 2 <= n11 ? n11 : w / 2;
                    int hi = n7 >= n - w / 2 ? n - w / 2 : n7;
                    for (int i = lo; i < hi; i++)
                    {
                        if (found) break;
                        double med = MedianF(Arr.Slice(hr, i - w / 2, i - w / 2 + w));
                        double v = !(Math.Abs(N.F(hr[i] - med)) > tol) ? hr[i] : med;
                        if (v < thr || double.IsNaN(v)) n12 = i;
                        else found = true;
                    }
                    if (n12 == n7 - 1) n12++;
                    int lim = n12 + shift + N.FloorDiv(f52, 10);
                    i3 = lim >= i3 ? i3 : lim;
                }
            }
            return i3 - i2 >= 2;
        }

        private bool ValidTf() { return i3 - i2 >= 2; }

        private void RelThreshold(double[] hr)
        {
            if (mphr > 0.0 && i21 > 0)
            {
                double mx; int k;
                Arr.MaxArrOk(hr, out mx, out k);
                double r = mx / (0.85 * mphr);
                double v = !(40.0 > f18 * r * r) ? f18 * r * r : 40.0;
                double n5 = N.F(v);
                f18 = !(f18 < n5) ? n5 : f18;
                f26 = !(f26 < 0.800000011920929) ? 0.8 : f26;
            }
            double f62 = N.F(F[62]);
            if (mphr > 0.0 && 0.0 < f30 && f30 < 120.0 && f31 >= f62)
            {
                double v6 = N.F(220.0 - mphr - f30);
                f18 = N.F(f18 - (f31 - f62) * (1.0 / (1.0 + N.Exp((0.0 - f32) * v6)) - 1.0));
            }
        }

        private double[] Snr(int l)
        {
            double[] r = rms[l], no = noise[l];
            var o = new double[n];
            for (int i = 0; i < n; i++)
            {
                if (no[i] != 0.0) o[i] = N.F(r[i] / no[i]);
                else o[i] = (r[i] == 0.0 || double.IsNaN(r[i])) ? double.NaN
                           : (r[i] > 0 ? double.PositiveInfinity : double.NegativeInfinity);
                if (no[i] > f20) r[i] = double.NaN;
                if (b92)
                {
                    double d = r[i] - no[i];
                    r[i] = N.F(0.01 > d ? 0.01 : d);
                }
            }
            return o;
        }

        private double[] DiffArr(int l, int shift, out int[] idx)
        {
            var rr = new double[n + 1];
            Array.Copy(rms[l], rr, n);
            rr[n] = double.NaN;                               // rms[n]: no on-line value → NaN
            int bse = shift - i7 + (int)Math.Floor(onset / 10.0);
            var diff = new List<double>();
            var ix = new List<int>();
            for (int i = i2; i < i3; i++)
            {
                int n3 = i <= bse ? bse : i;
                double[] seg = Arr.Slice(rr, n3, i3 + 1);
                double mn; int k;
                if (Arr.MinArrOk(seg, out mn, out k))
                {
                    diff.Add(N.F(rr[i] - mn));
                    ix.Add(n3 + k);
                }
                else
                {
                    diff.Add(0.0);
                    ix.Add(-1);
                }
            }
            idx = ix.ToArray();
            return diff.ToArray();
        }

        private void PerLead(int shift)
        {
            for (int l = 0; l < 12; l++)
            {
                double[] sn = Snr(l);
                int[] idx;
                double[] diff = DiffArr(l, shift, out idx);
                double mv; int k;
                if (Arr.MaxArrOk(diff, out mv, out k))
                {
                    double top = rms[l][i2 + k];
                    double bot = N.F(top - diff[k]);
                    Diff[l] = N.F(top - bot);
                    Rel[l] = N.F(1.0 - bot / top);
                }
                else
                {
                    Diff[l] = 0.0;
                    Rel[l] = 0.0;
                }
                int cnt = 0;
                for (int i = i2; i < i3; i++) if (double.IsNaN(rms[l][i])) cnt++;
                nan[l] = N.F(1.0 * cnt / (i3 - i2 + 1));
                double v; int k2;
                if (!Arr.MaxArrOk(Arr.Slice(sn, 0, i3), out v, out k2)) v = double.NaN;
                if (double.IsNaN(v) || i2 < 2)
                {
                    v = double.NaN;
                    for (int i = 0; i < i3; i++) if (!double.IsNaN(sn[i])) { v = sn[i]; break; }
                }
                snr[l] = v;
            }
        }

        private void CalcStatus()
        {
            double f42 = N.F(F[42]);
            for (int l = 0; l < 12; l++)
            {
                if (ValidTf())
                {
                    flag[l] = N.F(Rnd(Diff[l] * 10.0)) >= 10.0 * f17 ? 1 : 0;
                    if (double.IsNaN(snr[l])) Status[l] = -1;
                    else if (snr[l] >= f19 && N.F(Rnd(Rel[l] * 100.0)) >= f18 && flag[l] == 1) Status[l] = 1;
                    else if (snr[l] < f19 || nan[l] > f42)
                        Status[l] = (b133 && l >= 2 && l <= 5) ? 0 : -1;
                    else Status[l] = 0;
                }
                else Status[l] = 0;
            }
        }

        private void Interpret(double[] hr)
        {
            int i112 = (int)F[112], i113 = (int)F[113], i114 = (int)F[114];
            double f111 = N.F(F[111]);
            int i53 = (int)F[53], i64 = (int)F[64], i65 = (int)F[65];
            Code = -1;
            int s8 = (int)Math.Floor(N.F(1.0 * onset / 10.0));
            int s9 = (int)Math.Floor(N.F(1.0 * offset / 10.0));
            bool fl = onset >= N.F(i112);
            bool fl2 = N.F(n * 10) - offset >= N.F(i113);
            int n10 = 0, neg = 0;
            for (int l = 0; l < 12; l++)
            {
                if (Status[l] == 1) n10++;
                if (Status[l] == -1 || Status[l] == -2) neg++;
            }
            if (!ValidTf()) { Code = 13; return; }
            if (offset - onset < N.F(i114)) { Code = 6; return; }
            if (qrs[1] - qrs[0] + 1 > i53) { Code = 1; return; }
            if (n10 >= i64) { Code = 11; return; }
            double[] filt = 5 > n ? (double[])hr.Clone() : CMedian.MedianFilter(hr, 5);
            for (int j = 0; j < n; j++)
            {
                if (Math.Abs(N.F(filt[j] - hr[j])) < 10.0)
                {
                    filt[j] = hr[j];
                    if (filt[j] == 0.0) filt[j] = double.NaN;
                }
            }
            double v12, v14; int k;
            bool ok1 = Arr.MaxArrOk(Arr.Slice(filt, s8, s9 + 1), out v12, out k);
            bool ok2 = Arr.MinArrOk(Arr.Slice(filt, 0, s8), out v14, out k);
            if (ok1 && ok2 && (v12 <= v14 * (1.0 + f111) || v12 < f26 * mphr)) { Code = 2; return; }
            if (!fl) { Code = 3; return; }
            if (!fl2) { Code = 4; return; }
            if (n10 > i65) { Code = 12; return; }
            if (n10 > 0 && n10 + neg > i65) { Code = 7; return; }
            if (n10 == 0 && n10 + neg > i65 + 1) { Code = 7; return; }
            Code = 10;
        }

        private void Interpolate()
        {
            for (int l = 0; l < 12; l++)
            {
                if (!(nan[l] < 0.5)) continue;
                var xs = new List<double>();
                var ys = new List<double>();
                int a = -1, b = -1;
                for (int k = 0; k < n; k++)
                {
                    if (!double.IsNaN(rms[l][k]))
                    {
                        if (a == -1) a = k;
                        b = k;
                        xs.Add(k);
                        ys.Add(rms[l][k]);
                    }
                }
                if (b - a <= 4) continue;
                bool jump = false;
                for (int i = 1; i < ys.Count; i++)
                    if (ys[i] - ys[i - 1] > 1.0 || ys[i] - ys[i - 1] < -2.0) { jump = true; break; }
                if (jump) continue;
                var xi = new double[b - a];
                for (int i = 0; i < xi.Length; i++) xi[i] = a + i;
                double[] yi = PcInterp(xs.ToArray(), ys.ToArray(), xi);
                double mn; int km;
                Arr.MinArrOk(yi, out mn, out km);
                if (mn > 0.0)
                    for (int m = a; m < b; m++) rms[l][m] = yi[m - a];
            }
        }

        private static double[] PcInterp(double[] x, double[] y, double[] xi)
        {
            int n = x.Length, m = xi.Length;
            double[] yi = Arr.Filled(m, double.NaN);
            int i = 0;
            while (i < m && xi[i] <= x[0]) i++;
            for (int j = 1; j < n; j++)
            {
                while (i < m && xi[i] <= x[j])
                {
                    int k = j - 1;
                    if (k == 0) k = 1;
                    if (k > n - 3) k = n - 3;
                    double a = x[k - 1], b = x[k], c = x[k + 1], d = x[k + 2];
                    double q = xi[i];
                    double n6 = N.F((a - b) * (a - c) * (a - d));
                    double n7 = N.F((b - a) * (b - c) * (b - d));
                    double n8 = N.F((c - a) * (c - b) * (c - d));
                    double n9 = N.F((d - a) * (d - b) * (d - c));
                    double n10 = N.F((q - b) * (q - c) * (q - d));
                    double n11 = N.F((q - a) * (q - c) * (q - d));
                    double n12 = N.F((q - a) * (q - b) * (q - d));
                    double n13 = N.F((q - a) * (q - b) * (q - c));
                    yi[i] = N.F(y[k - 1] * n10 / n6 + y[k] * n11 / n7 + y[k + 1] * n12 / n8 + y[k + 2] * n13 / n9);
                    i++;
                }
            }
            return yi;
        }

        /// <summary>RecalcRCQ(rms, noise, hr, qrs, onset, offset, mphr) for the Stress engine.</summary>
        public void Recalc(double[][] rmsIn, double[][] noiseIn, double[] hrIn, int[] qrsIn, double onsetIn, double offsetIn, double mphrIn)
        {
            n = hrIn.Length;
            rms = new double[12][];
            noise = new double[12][];
            for (int l = 0; l < 12; l++)
            {
                rms[l] = new double[n];
                noise[l] = new double[n];
                for (int i = 0; i < n; i++) { rms[l][i] = N.F(rmsIn[l][i]); noise[l][i] = N.F(noiseIn[l][i]); }
            }
            var hr = new double[n];
            for (int i = 0; i < n; i++) hr[i] = N.F(hrIn[i]);
            qrs = new[] { qrsIn[0], qrsIn[1] };
            onset = N.F(onsetIn);
            offset = N.F(offsetIn);
            mphr = N.F(mphrIn);
            i7 = (int)Math.Floor((int)F[41] / 2.0);
            Code = -1;
            if (!TimeFrame(hr, 0)) return;
            RelThreshold(hr);
            PerLead(i7);
            CalcStatus();
            Interpret(hr);
            if (Code == 7)
            {
                Interpolate();
                PerLead(i7);
                CalcStatus();
                Interpret(hr);
            }
            else if (Code == 2 && b132)
                throw new NotSupportedException("ExtendTimeFrame (F46 != 0) is not ported");
        }
    }
}
