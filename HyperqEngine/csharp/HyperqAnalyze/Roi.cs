using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    internal sealed class RoiParams
    {
        public int N, Fs, P150, P151, I71, I72, I73, I74, I75, I76;
        public double[] Num, Den;
        public bool Stress;

        public static RoiParams FromFields(IDictionary<int, double> F, double[] num, double[] den)
        {
            int fs = (int)F[1];
            Func<int, int> ms = k => (int)((double)((int)F[k] * fs) * 1.0 / 1000.0);
            return new RoiParams
            {
                N = (int)F[14], Fs = fs, P150 = (int)F[150], P151 = (int)F[151],
                I71 = ms(152), I72 = ms(153), I73 = ms(154), I74 = ms(155), I75 = ms(156),
                I76 = (int)F[15], Num = num, Den = den
            };
        }
    }

    /// <summary><c>QRSMarkers.GetLeadROI / GetGlobalROI</c> (Python: pyhq.exact.roi).</summary>
    internal static class Roi
    {
        public static bool GetLeadRoi(RoiParams p, double[] avg, out int q0, out int q1)
        {
            int n = p.N;
            q0 = 0; q1 = 0;
            if (double.IsNaN(avg[0]) || avg[p.I76] == 0.0) return false;
            double[] a = Filters.FiltFilt(p.Num, p.Den, Arr.Slice(avg, 0, n));
            double mu0, sd;
            Arr.MeanStd(a, out mu0, out sd);
            double jit = N.F(0.025 * sd);
            for (int i = 0; i < p.I74; i++) a[i] = N.F(a[i] + jit * -1.0 * (double)(i % 2 * 2 - 1));
            for (int j = n - p.I75; j < n; j++) a[j] = N.F(a[j] + jit * -1.0 * (double)(j % 2 * 2 - 1));
            for (int k = 0; k < n - 1; k++) a[k] = Math.Abs(N.F(a[k + 1] - a[k]));
            a[n - 1] = a[n - 2];
            double[] m = Filters.MeanFilter(a, p.I73);
            int h = p.I73 / 2;
            double[] seg = Arr.Slice(m, p.I74 + h, p.I74 + h + (n - p.I74 - p.I75 - p.I73));
            if (seg.Length == 0) return false;
            double vmax; int kmax;
            Arr.MaxArr(seg, out vmax, out kmax);
            kmax += p.I74 + h;
            seg = Arr.Slice(m, p.I74 - h, p.I74 - h + (kmax - p.I74 + h));
            if (seg.Length == 0) return false;
            double vl; int kl;
            Arr.MinArr(seg, out vl, out kl);
            kl += p.I74 - h;
            seg = Arr.Slice(m, kmax, kmax + (n - kmax - p.I75 + h));
            if (seg.Length == 0) return false;
            double vr; int kr;
            Arr.MinArr(seg, out vr, out kr);
            kr += kmax;
            double mu, sdd;
            if (p.Stress)
            {
                // Stress engine defect: length I64 − (kr − kl); UB-6 "safe" mode cuts it at the buffer end
                int ln = n - (kr - kl);
                if (kl + ln > n) ln = Math.Max(0, n - kl);
                Arr.MeanStd(Arr.Slice(m, kl, kl + ln), out mu, out sdd);
            }
            else
            {
                Arr.MeanStd(Arr.Slice(m, kl, kr), out mu, out sdd);
            }
            int left = kl;
            int l = kl;
            while (l < kmax && !(m[l] >= mu * 1.25)) { left = l; l++; }
            int right = kr;
            int r = kr;
            while (r > kmax && !(m[r] >= mu * 1.25)) { right = r; r--; }
            double thl = N.F(vl + (vmax - vl) * (double)p.P150 / 100.0);
            double thr = N.F(vr + (vmax - vr) * (double)p.P151 / 100.0);
            int a0 = 0;
            for (int i = p.I74 - h + 2; i < left; i++)
                if (m[i] <= thl && m[i - 1] <= thl && m[i - 2] <= thl) a0 = i;
            if (a0 != 0) a0 = a0 - p.I71 + h;
            int a1 = 0;
            for (int i = n - p.I75 + h - 3; i > right; i--)
                if (m[i] <= thr && m[i + 1] <= thr && m[i + 2] <= thr) a1 = i;
            if (a1 != 0) a1 += p.I72 - h;
            if (a0 <= 0 || a0 >= kmax) a0 = 0;
            if (a1 <= kmax || a1 >= n) a1 = 0;
            q0 = a0;
            q1 = a1;
            return a0 != 0 && a1 != 0;
        }

        /// <summary><c>QRSMarkers.GetGlobalROI</c>; throws on UB-1 like the Python port.</summary>
        public static bool GetGlobalRoi(int[] left, int[] right, bool[] valid, out int q0, out int q1)
        {
            var Ls = new List<int>();
            var Rs = new List<int>();
            for (int i = 0; i < left.Length; i++) if (valid[i]) { Ls.Add(left[i]); Rs.Add(right[i]); }
            Ls.Sort();
            Rs.Sort();
            int n = Ls.Count;
            q0 = 0; q1 = 0;
            if (n == 0) return false;
            int j = 0;
            while (j < n - 1 && Ls[j + 1] - Ls[j] > 15) j++;
            if (j >= n - 1)
                throw new InvalidOperationException(string.Format(
                    "UB-1 QRSMarkers.GetGlobalROI: no pair of {0} valid lead onsets within 15 samples; the engine reads uninitialised memory", n));
            q0 = Ls[j];
            j = n - 1;
            while (j > 0 && Rs[j] - Rs[j - 1] > 15) j--;
            q1 = Rs[j];
            return true;
        }
    }
}
