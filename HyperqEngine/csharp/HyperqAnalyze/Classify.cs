using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    internal sealed class ExParams
    {
        public int Fs, F80, F53, ArrLen, QrsLen;
        public double F13, F18, F20, F81;
        public double[] Num, Den;
        public RoiParams Roi;
    }

    /// <summary><c>ExamineComplexes</c> per-lead beat classification (Python: classify.ExamineComplexes).</summary>
    internal sealed class ExamineComplexes
    {
        private readonly ExParams p;
        private readonly int L, h;
        private const int NTPL = 10;
        private const int NEED = NTPL - 2;
        public int Roi0, Roi1;
        private readonly List<double[]> arrTpl = new List<double[]>();
        private readonly List<bool> arrAligned = new List<bool>();
        public int LastRw;
        private double[] ac;

        private double[][] tpl;
        private double[] tsum;
        private int cnt;
        private bool found, ready;
        private int calls, foundAt;

        private byte[] sat;
        private double[] corr;
        private double[] data;
        private int n;
        private double[] qrs;

        public ExamineComplexes(ExParams prm)
        {
            p = prm;
            L = prm.QrsLen;
            h = (L - 1) / 2;
            ac = new double[2 * L - 1];
            Reset();
        }

        private void Reset()
        {
            tpl = new double[NTPL][];
            for (int i = 0; i < NTPL; i++) tpl[i] = new double[L];
            tsum = new double[L];
            cnt = 0;
            found = false;
            ready = false;
            calls = 0;
            foundAt = -1;
        }

        private double[] GetQrs(int rw, int ns, int shift = -1)
        {
            int off = shift < 0 ? h : shift;
            if (rw + ns - off >= n || rw - h < 0) return null;
            if (rw - off < 0) return null;                   // Python slice would be empty → sat sum 0 < ns
            int s = 0;
            for (int i = rw - off; i < rw - off + ns; i++) s += sat[i];
            if (s < ns) return null;
            var q = new double[ns];
            Array.Copy(data, rw - off, q, 0, ns);
            return q;
        }

        private bool IsReady()
        {
            if (cnt >= NTPL) ready = true;
            return ready;
        }

        /// <summary><c>XCorr.comp_zero_correlation</c>.</summary>
        public static double ZeroCorr(double[] X, double[] Y, int n)
        {
            double a = 0, b = 0, c = 0, d = 0, e = 0;
            for (int i = 0; i < n; i++)
            {
                double x = X[i], y = Y[i];
                a = N.F(a + x);
                b = N.F(b + x * x);
                c = N.F(c + y);
                d = N.F(d + y * y);
                e = N.F(e + x * y);
            }
            double nf = N.F(n);
            double prod = (nf * b - a * a) * (nf * d - c * c);
            double den = prod >= 0.0 ? N.F(Math.Sqrt(prod)) : double.NaN;
            if (den < 1e-08) return 0.0;
            return N.F((nf * e - a * c) / den);
        }

        private static double FRange(double[] x)
        {
            double mn, mx; int i;
            Arr.MinArr(x, out mn, out i);
            Arr.MaxArr(x, out mx, out i);
            return N.F(mx - mn);
        }

        private bool FindFirst(int[] rws, int[] aligned)
        {
            for (int i = 0; i < rws.Length; i++)
            {
                if (aligned[i] != 1) continue;
                double[] q = GetQrs(rws[i], L);
                if (q == null) continue;
                tpl[cnt % NTPL] = q;
                cnt++;
                if (cnt < NTPL) continue;
                int ok = 0;
                for (int j = 0; j < NTPL; j++) if (ZeroCorr(tpl[j], q, L) > p.F18) ok++;
                if (ok >= NEED)
                {
                    tpl[0] = (double[])q.Clone();
                    tsum = (double[])q.Clone();
                    cnt = 1;
                    foundAt = calls;
                    return true;
                }
            }
            return false;
        }

        private void BuildTemplate(int rw)
        {
            double[] q = GetQrs(rw, L);
            if (q == null) return;
            if (ZeroCorr(tsum, q, L) > p.F18)
            {
                tpl[cnt] = q;
                var ns = new double[L];
                for (int i = 0; i < L; i++) ns[i] = N.F(tsum[i] + q[i]);
                tsum = ns;
                cnt++;
            }
        }

        private double[] AutoCorr(double[] x)
        {
            double[] c = XCorr.CompCorrelation(x, L, x, L, 2 * L - 1, -L);
            if (c != null)
            {
                var na = new double[Math.Max(c.Length, ac.Length)];
                Array.Copy(c, na, c.Length);
                for (int i = c.Length; i < ac.Length; i++) na[i] = ac[i];
                ac = na;
            }
            return ac;
        }

        private static int AutoCorrWidth(double[] c, int first, int length)
        {
            int k = first;
            while (k > 0 && c[k] > 0.5) k--;
            int lo = k;
            k = first;
            while (k < length - 1 && c[k] > 0.5) k++;
            return k - lo;
        }

        private bool CheckArrhythmia(int rw, int offset, bool isAligned)
        {
            int shift = (int)(0.4 * p.ArrLen);
            double[] w = GetQrs(rw, p.ArrLen, shift);
            if (w == null) return false;
            for (int i = 0; i < arrTpl.Count; i++)
            {
                double c0 = (!isAligned || !arrAligned[i]) ? XCorr.MaxCorrelation(w, arrTpl[i], p.ArrLen, 0)
                                                           : ZeroCorr(w, arrTpl[i], p.ArrLen);
                if (c0 > p.F18) return true;
            }
            double r3 = N.F(FRange(tsum) / N.F(NTPL));
            double r4 = FRange(qrs);
            int q0 = 0, q1 = 0;
            if (p.Roi != null) Roi.GetLeadRoi(p.Roi, w, out q0, out q1);
            if (q0 == 0 || q1 == 0) { q1 = 0; q0 = q1; }
            if (offset >= 0 && rw + offset - LastRw < p.Fs * 2)
            {
                double rr = r4 / r3;
                double c = isAligned ? ZeroCorr(tsum, qrs, L) : XCorr.MaxCorrelation(tsum, qrs, L, 0);
                if (!isAligned && c > p.F18 && rr < 1.2 && rr > 0.83) return false;
                double mtmp, s6, s7;
                Arr.MeanStd(tsum, out mtmp, out s6);
                s6 = N.F(s6 / N.F(NTPL));
                Arr.MeanStd(qrs, out mtmp, out s7);
                double n8 = N.F(1.0 * r4 / s7);
                double[] a1 = AutoCorr(qrs);
                int w9 = AutoCorrWidth(a1, L, 2 * L - 1);
                double[] a2 = AutoCorr(tsum);
                int w10 = AutoCorrWidth(a2, L, 2 * L - 1);
                int d11 = Roi1 - Roi0;
                int d12 = q1 - q0;
                double ratio = 1.0 * s7 / s6;
                if (!isAligned && 0.9 < ratio && ratio < 1.1) return false;
                if (isAligned && c > 0.5 && ((0.8 < ratio && ratio < 1.2) || (d12 > 0 && d11 > 0 && 0.8 * d11 > d12)
                                             || (rr < 1.2 && rr > 0.8)))
                    return false;
                if ((ratio > 0.2 || n8 > 2.0) && (rr > 1.25 || rr < 0.8 || c < p.F18)
                    && (ratio > 1.2 || ratio < 0.8 || c < 0.2)
                    && ((w9 > 0.75 * w10 && w9 > 30) || w9 >= 40) && c < 0.8)
                {
                    LastRw = rw + offset;
                    return true;
                }
            }
            return false;
        }

        private void CheckComplexes(int[] rws, int[] aligned, int offset)
        {
            cnt %= NTPL;
            for (int i = 0; i < rws.Length; i++)
            {
                int rw = rws[i];
                double[] q = GetQrs(rw, L);
                if (q == null) continue;
                qrs = q;
                if (aligned[i] == 1)
                {
                    double c = ZeroCorr(tsum, q, L);
                    corr[i] = c;
                    if (c > p.F20)
                    {
                        double[] old = tpl[cnt];
                        var ns = new double[L];
                        for (int k = 0; k < L; k++) ns[k] = N.F(tsum[k] + (q[k] - old[k]));
                        tsum = ns;
                        tpl[cnt] = q;
                        cnt = (cnt + 1) % NTPL;
                        LastRw = rw + offset;
                    }
                    else if (CheckArrhythmia(rw, offset, true)) corr[i] = -100.0;
                }
                else if (CheckArrhythmia(rw, offset, false)) corr[i] = -100.0;
                else corr[i] = ZeroCorr(tsum, q, L);
            }
        }

        public double[] Analyze(double[] ecg, byte[] satIn, int[] rws, int[] aligned, int offset)
        {
            calls++;
            sat = satIn;
            corr = new double[rws.Length];
            data = Filters.FiltFilt(p.Num, p.Den, ecg);
            n = ecg.Length;
            qrs = new double[L];
            if (!found) found = FindFirst(rws, aligned);
            if (!found) return corr;
            for (int i = 0; i < rws.Length; i++)
            {
                if (IsReady()) break;
                if (aligned[i] == 1) BuildTemplate(rws[i]);
            }
            if (!IsReady())
            {
                if (calls - foundAt > 2) Reset();
            }
            else CheckComplexes(rws, aligned, offset);
            return corr;
        }

        public void SetArrhythmia(int rw, bool isAligned)
        {
            if (arrTpl.Count >= 5) return;
            double[] w = GetQrs(rw, p.ArrLen, (int)(0.4 * p.ArrLen));
            if (w == null) return;
            for (int i = 0; i < arrTpl.Count; i++)
            {
                double c = (!isAligned || !arrAligned[i]) ? XCorr.MaxCorrelation(w, arrTpl[i], p.ArrLen, p.ArrLen - 30)
                                                          : ZeroCorr(w, arrTpl[i], p.ArrLen);
                if (c > 0.8) return;
            }
            arrTpl.Add(w);
            arrAligned.Add(isAligned);
        }
    }

    /// <summary><c>BspAlgorithm.BuildCorrelationMatrix</c> and its cross-block state.</summary>
    internal sealed class CorrState
    {
        public ExamineComplexes[] Ex;
        public int Fs;
        public double F12;
        public int F85;
        public int NAligned;
        public double RAligned;
        public int NArr;
        public readonly int[] SegCount = new int[12];
        public readonly int[] ArrCount = new int[12];
        private List<int> arrPos = new List<int>();
        private List<int> arrType = new List<int>();

        private static void IntMeanStd(List<int> x, int start, int count, out double mean, out double std)
        {
            int n = count;
            if (n <= 0) { mean = double.NaN; std = double.NaN; return; }
            double s = 0.0, q = 0.0;
            for (int i = start; i < start + count; i++)
            {
                int v = x[i];
                s += v;
                q += (double)(v * v);
            }
            mean = N.F(1.0 * s / n);
            double k = n > 1 ? 1.0 / (n - 1) : double.PositiveInfinity;
            double t = q - s * s / n;
            double vv = (double.IsInfinity(k) && t == 0.0) ? double.NaN : k * t;
            double var = N.F(vv);
            std = var > 0.0 ? N.F(Math.Sqrt(var)) : 0.0;
        }

        private static int MedRR(int[] rws, int[] aligned, int fs)
        {
            int n = rws.Length;
            int last = -1;
            var rr = new List<int>();
            for (int i = 1; i < n; i++)
            {
                if (aligned[i] > 0 || (last > 0 && rws[i] - last > fs / 2))
                {
                    if (last > 0) rr.Add(rws[i] - last);
                    last = rws[i];
                }
            }
            int fallback = (int)(1.0 * (rws[n - 1] - rws[0]) / (n - 1));
            int m = rr.Count;
            if (m > 5 && m > 0.6 * n)
            {
                rr.Sort();
                int med = rr[(int)(0.5 * m)];
                int close = 0;
                foreach (int v in rr) if (Math.Abs(v - med) < 50) close++;
                double mean, sd;
                IntMeanStd(rr, 1, Math.Max(0, m - 2), out mean, out sd);
                if (m - close > 3 && (sd / mean > 0.2 || (m < 0.7 * (n - 1) && m < 10))) return fallback;
                return med;
            }
            return fallback;
        }

        private bool ValidLead(int lead, double[] corr, int n, int cand)
        {
            if (n > 0)
            {
                int bad = 0;
                for (int i = 0; i < n; i++) if (corr[i] < 0.7 && corr[i] != -100.0) bad++;
                if (bad > 8 || 1.0 * bad / n > 0.5) return false;
                int b = 1.0 * cand / n > 2.5 ? -1 : 0;
                if (b < 0) return false;
            }
            return (NAligned > 5 && RAligned > 0.4 && (SegCount[lead] + ArrCount[lead]) > 0.5 * NAligned)
                   || (NAligned == 0 && SegCount[lead] > 5)
                   || (NArr > 5 && ArrCount[lead] > 4);
        }

        private static bool IsArrhythmia(bool[] arrLead, int k, int[] rws, int[] aligned, int n, int med, int nvalid, int ncorrK)
        {
            int n2 = 0, first6 = 0, last6 = 0;
            for (int l = 0; l < 12; l++) if (arrLead[l]) { n2++; if (l < 6) first6++; else last6++; }
            if (first6 == 0 || last6 == 0) return false;
            if (n2 < 6 && nvalid < 2) return false;
            if (n2 >= 4 && ncorrK < n2)
            {
                if (k == 0)
                {
                    int d = rws[k + 1] - rws[k];
                    if (d < 0.5 * med || (aligned[k] == 1 && ncorrK > 2 && Math.Abs(d - med) < 0.1 * med)) return false;
                }
                if (k == n - 1)
                {
                    int d = rws[k] - rws[k - 1];
                    if (d < 0.5 * med || (aligned[k] == 1 && ncorrK > 2 && Math.Abs(d - med) < 0.1 * med)) return false;
                }
                if (0 < k && k < n - 1)
                {
                    int d = rws[k] - rws[k - 1];
                    int d2 = rws[k + 1] - rws[k - 1];
                    if (Math.Abs(d2 - med) < 0.2 * med || (d < 0.4 * med && Math.Abs(d2 - med * 2) > 0.2 * med)
                        || ((rws[k + 1] - rws[k]) < 0.4 * med && Math.Abs(d2 - med * 2) > 0.2 * med)
                        || (aligned[k] == 1 && ncorrK > 2 && Math.Abs(d - med) < 0.1 * med))
                        return false;
                }
                return true;
            }
            int need = ncorrK <= 2 ? 2 : ncorrK;
            if (n2 >= need)
            {
                if (k == 0 && (rws[k + 1] - rws[k]) > 1.1 * med) return true;
                if (k == n - 1 && (rws[k] - rws[k - 1]) < 0.9 * med) return true;
                if (0 < k && k < n - 1)
                {
                    int d7 = Math.Abs(rws[k + 1] - rws[k - 1]);
                    int d8 = rws[k] - rws[k - 1];
                    if (1.8 * med < d7 && d7 < 2.2 * med && Math.Abs(d8 - med) > 100) return true;
                }
            }
            return false;
        }

        private bool LifeThreatening()
        {
            if (arrPos.Count == 0) return false;
            int last = arrPos[arrPos.Count - 1];
            int c = 0;
            for (int k = arrPos.Count - 1; k > 0; k--) if (last - arrPos[k] < Fs * 5) c++;
            return c > 3;
        }

        /// <summary>Returns corr[12][n]; fills ncorr[n] and cls[n].</summary>
        public double[][] Build(double[][] bufs, byte[][] sats, int[] rws, int[] aligned, int block, int blockLen,
                                bool first, int roi0, int roi1, int[] cands, out int[] ncorr, out int[] cls)
        {
            int n = rws.Length;
            int off = first ? block * blockLen : -1;
            var corr = new double[12][];
            var valid = new bool[12];
            for (int l = 0; l < 12; l++)
            {
                ExamineComplexes ex = Ex[l];
                ex.Roi0 = roi0;
                ex.Roi1 = roi1;
                double[] c = ex.Analyze(bufs[l], sats[l], rws, aligned, off);
                corr[l] = (double[])c.Clone();
                valid[l] = ValidLead(l, c, n, cands[l]);
                ArrCount[l] = 0;
            }
            int nvalid = 0;
            foreach (bool v in valid) if (v) nvalid++;
            int sa = 0;
            foreach (int a in aligned) sa += a;
            NAligned = sa;
            RAligned = N.F(1.0 * NAligned / n);
            arrPos = new List<int>();
            arrType = new List<int>();
            int med = MedRR(rws, aligned, Fs);
            NArr = 0;
            ncorr = new int[n];
            cls = new int[n];
            for (int j = 0; j < n; j++) cls[j] = -1;
            for (int j = 0; j < n; j++)
            {
                var arrLead = new bool[12];
                for (int l = 0; l < 12; l++)
                {
                    if (corr[l][j] > F12) ncorr[j]++;
                    if (corr[l][j] == -100.0 && (valid[l] || nvalid < 2)) arrLead[l] = true;
                }
                bool flag = IsArrhythmia(arrLead, j, rws, aligned, n, med, nvalid, ncorr[j]);
                if (flag)
                {
                    ncorr[j] = 0;
                    arrPos.Add(rws[j] + off);
                    arrType.Add(0);
                    NArr++;
                    if (LifeThreatening()) arrType[arrType.Count - 1] = 5;
                }
                // isPaceArrhythmia never fires: the engine's beat counter (I72912) seen here stays 0 (first_idx < 0)
                if (aligned[j] > 0 || ncorr[j] > 1) cls[j] = 10;
                if (flag) cls[j] = arrType[arrType.Count - 1];
                for (int l = 0; l < 12; l++)
                {
                    if (cls[j] == 0 || cls[j] == 5)
                    {
                        Ex[l].SetArrhythmia(rws[j], aligned[j] != 0);
                        if (corr[l][j] == -100.0) ArrCount[l]++;
                    }
                    if (cls[j] != -1) Ex[l].LastRw = rws[j] + off;
                }
                if (aligned[j] == 0) ncorr[j] = 0;
            }
            return corr;
        }
    }
}
