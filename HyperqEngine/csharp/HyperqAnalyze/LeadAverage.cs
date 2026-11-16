using System;

namespace HyperqEngine
{
    internal sealed class AvgParams
    {
        public int Fs, F80, F7, Beat, Pre, PreLong, BaseLen, BaseOff, WinA, WinB, MinA, MinB, F85, Hist;
        public double F13, F81;
        public bool Fine;
        public int LongLen = 375;
    }

    /// <summary>SegmentLeadDataStruct parts used by the port.</summary>
    internal sealed class SegOut
    {
        public double[] Cur;
        public bool CurOk;
        public int CurCount;
        public double[] AvgA;
        public bool OkA;
        public double[] LongA;
        public double[] AvgB;
        public bool OkB;
    }

    /// <summary><c>BuildLeadData</c> segment averaging, 60-block ring (Python: leadavg.BuildLeadData).</summary>
    internal sealed class BuildLeadData
    {
        private readonly AvgParams p;
        private readonly double[][] seg = new double[60][];
        private readonly double[][] lseg = new double[60][];
        private readonly double[] sumA, sumB, sumL;
        private readonly int[] ok = new int[60];
        private readonly int[] cnt = new int[60];
        private double lastBase;
        private int lastRw;

        public BuildLeadData(AvgParams prm)
        {
            p = prm;
            for (int i = 0; i < 60; i++) { seg[i] = new double[p.Beat]; lseg[i] = new double[p.LongLen]; }
            sumA = new double[p.Beat];
            sumB = new double[p.Beat];
            sumL = new double[p.LongLen];
        }

        private void RemoveBaseline(double[] ecg, int n, int[] rws)
        {
            int num = p.Pre - p.BaseOff;
            double prev = lastBase;
            var pos = new int[rws.Length + 1];
            pos[0] = lastRw;
            var slope = new double[rws.Length];
            var icpt = new double[rws.Length];
            double bl = N.F(p.BaseLen);
            for (int i = 0; i < rws.Length; i++)
            {
                int rw = rws[i];
                double s = 0.0;
                for (int j = 0; j < p.BaseLen; j++) s = N.F(s + ecg[rw - p.Pre + p.BaseOff + j]);
                s = N.F(s / bl);
                slope[i] = N.F((s - prev) / N.F(rw - pos[i]));
                icpt[i] = N.F(prev - slope[i] * N.F(pos[i] - num));
                prev = s;
                pos[i + 1] = rw;
            }
            for (int i = 0; i < rws.Length; i++)
            {
                int j = Math.Max(0, pos[i] - num);
                int end = Math.Min(n, pos[i + 1] - num);
                while (j < end)
                {
                    ecg[j] = N.F(ecg[j] - (slope[i] * N.F(j) + icpt[i]));
                    j++;
                }
            }
            lastBase = prev;
            lastRw = rws[rws.Length - 1] - n + p.Hist / 2;
        }

        private double[] QrsForAvg(double[] ecg, int n, byte[] sat, int rw)
        {
            if (rw + (p.Beat - p.Pre) >= n || rw - p.Pre < 0) return null;
            int ss = 0;
            for (int i = rw - p.Pre; i < rw - p.Pre + p.Beat; i++) ss += sat[i];
            if (ss < p.Beat) return null;
            double s = 0.0;
            int a = rw - p.Pre + p.BaseOff;
            for (int i = a; i < a + p.BaseLen && i < ecg.Length; i++)
                if (!double.IsNaN(ecg[i])) s += ecg[i];
            double m = N.F(N.F(s) / N.F(p.BaseLen));
            var q = new double[p.Beat];
            for (int i = 0; i < p.Beat; i++) q[i] = N.F(ecg[rw - p.Pre + i] - m);
            return q;
        }

        private double[] LongQrs(double[] ecg, int n, byte[] sat, int rw)
        {
            int L = p.LongLen;
            if (rw + (L - p.PreLong) >= n || rw - p.PreLong < 0) return null;
            int ss = 0;
            for (int i = rw - p.PreLong; i < rw - p.PreLong + L; i++) ss += sat[i];
            if (ss < L) return null;
            var o = new double[L];
            for (int i = 0; i < L; i++) o[i] = ecg[rw - p.PreLong + i * p.F7];
            double s = 0.0;
            for (int i = 0; i < p.BaseLen; i++) s = N.F(s + ecg[rw + (p.BaseOff - p.Pre + i)]);
            s = N.F(s / N.F(p.BaseLen));
            for (int i = 0; i < L; i++) o[i] = N.F(o[i] - s);
            return o;
        }

        /// <summary><c>BuildSegmentFromECG</c>: returns the number of beats averaged in this block.</summary>
        public int Build(double[] ecgIn, byte[] sat, int[] rwsRaw, int[] approved, double[] corr, double[] correction, int block)
        {
            int b = block % 60;
            int n = ecgIn.Length;
            var rws = new int[rwsRaw.Length];
            for (int i = 0; i < rws.Length; i++) rws[i] = N.Mod(rwsRaw[i], n);
            var ecg = (double[])ecgIn.Clone();
            if (rws.Length > 0) RemoveBaseline(ecg, n, rws);
            seg[b] = new double[p.Beat];
            lseg[b] = new double[p.LongLen];
            int n3 = 0, n4 = 0;
            for (int i = 0; i < rws.Length - 1; i++)
            {
                if (approved[i] < p.F85 || !(corr[i] >= 1.0 * p.F13)) continue;
                double[] q = QrsForAvg(ecg, n, sat, rws[i]);
                if (q != null)
                {
                    if (p.Fine) q = Filters.FineAlign(q, correction[i]);
                    double[] sb = seg[b];
                    for (int k = 0; k < p.Beat; k++) sb[k] = N.F(sb[k] + q[k]);
                    n3++;
                }
                q = LongQrs(ecg, n, sat, rws[i]);
                if (q != null)
                {
                    if (p.Fine) q = Filters.FineAlign(q, correction[i]);
                    double[] lb = lseg[b];
                    for (int k = 0; k < p.LongLen; k++) lb[k] = N.F(lb[k] + q[k]);
                    n4++;
                }
            }
            int d = rws.Length - 1;
            double ratio = d != 0 ? 1.0 * n3 / d : double.NaN;
            if (n3 >= p.F80 || ratio >= p.F81)
            {
                ok[b] = 1;
                cnt[b] = n3;
            }
            else
            {
                ok[b] = 0;
                cnt[b] = 0;
                seg[b] = new double[p.Beat];
            }
            if (n4 > 0 && ok[b] == 1)
            {
                double nf = N.F(n4);
                double[] lb = lseg[b];
                for (int k = 0; k < p.LongLen; k++) lb[k] = N.F(lb[k] / nf);
            }
            else lseg[b] = new double[p.LongLen];
            int b6 = (b - p.WinA + 60) % 60;
            int b7 = (b - p.WinB + 60) % 60;
            for (int k = 0; k < p.Beat; k++)
            {
                sumA[k] = N.F(sumA[k] + seg[b][k] - seg[b6][k]);
                sumB[k] = N.F(sumB[k] + seg[b][k] - seg[b7][k]);
            }
            for (int k = 0; k < p.LongLen; k++) sumL[k] = N.F(sumL[k] + lseg[b][k] - lseg[b6][k]);
            return n3;
        }

        /// <summary><c>GetSegmentData(nSegment = block)</c>.</summary>
        public SegOut Segment(int block)
        {
            var o = new SegOut();
            int na = 0, qa = 0;
            for (int i = 0; i < p.WinA; i++)
            {
                int k = N.Mod(block - i + 60, 60);
                if (ok[k] > 0) { qa += cnt[k]; na++; }
            }
            if (na < p.MinA)
            {
                o.OkA = false;
                o.AvgA = Arr.Filled(p.Beat, double.NaN);
                o.LongA = Arr.Filled(p.LongLen, double.NaN);
            }
            else
            {
                o.OkA = true;
                double fq = N.F(qa), fn = N.F(na);
                o.AvgA = new double[p.Beat];
                for (int k = 0; k < p.Beat; k++) o.AvgA[k] = N.F(sumA[k] / fq);
                o.LongA = new double[p.LongLen];
                for (int k = 0; k < p.LongLen; k++) o.LongA[k] = N.F(sumL[k] / fn);
            }
            int nb = 0, qb = 0;
            for (int i = 0; i < p.WinB; i++)
            {
                int k = N.Mod(block - i + 60, 60);
                if (ok[k] > 0) { qb += cnt[k]; nb++; }
            }
            if (nb < p.MinB)
            {
                o.OkB = false;
                o.AvgB = Arr.Filled(p.Beat, double.NaN);
            }
            else
            {
                o.OkB = true;
                double fq = N.F(qb);
                o.AvgB = new double[p.Beat];
                for (int k = 0; k < p.Beat; k++) o.AvgB[k] = N.F(sumB[k] / fq);
            }
            int bb = block % 60;
            if (ok[bb] == 0)
            {
                o.Cur = new double[p.Beat];
                o.CurOk = false;
            }
            else
            {
                double fc = N.F(cnt[bb]);
                o.Cur = new double[p.Beat];
                for (int k = 0; k < p.Beat; k++) o.Cur[k] = N.F(seg[bb][k] / fc);
                o.CurOk = true;
            }
            o.CurCount = cnt[bb];
            return o;
        }
    }
}
