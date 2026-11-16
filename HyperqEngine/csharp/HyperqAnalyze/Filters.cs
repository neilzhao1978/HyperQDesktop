using System;

namespace HyperqEngine
{
    /// <summary>
    /// <c>Filters.filtfilt</c>, <c>IIR.BuildIIRFilter</c>, <c>FIR.BuildFIRFilter</c>, <c>Filters.FIR_NoPhase</c>,
    /// <c>FineAlign</c> and <c>Filters.MeanFilter</c> (Python: pyhq.exact.filters / iir / align / roi).
    /// </summary>
    internal static class Filters
    {
        // ------------------------------------------------------------------ filtfilt

        private static void Begin(double[] X, double[] Y, double[] num, double[] den, int L)
        {
            for (int i = 0; i < L; i++)
            {
                double a = 0.0;
                double b = num[0] * X[i];
                int j = 1;
                int lim = Math.Min(L, i + 1);
                while (j < lim)
                {
                    a += den[j] * Y[i - j];
                    b += num[j] * X[i - j];
                    j++;
                }
                Y[i] = N.F(b - a);
            }
        }

        private static int Extension(int n3, double[] X, double[] E, double[] Y, double[] num, double[] den, int L)
        {
            int k = 0;
            for (int i = L; i < n3; i++)
            {
                if (k == L) k = 0;
                X[k] = E[i];
                double a = 0.0;
                double b = 0.0;
                for (int j = 1; j < L; j++) a += den[j] * Y[i - j];
                int m = 0;
                for (int j = k; j > -1; j--) { b += num[m] * X[j]; m++; }
                for (int j = L - 1; j > k; j--) { b += num[m] * X[j]; m++; }
                Y[i] = N.F(b - a);
                k++;
            }
            return k;
        }

        private static double Conv(double[] X, double[] num, int k, int L)
        {
            double b = 0.0;
            int m = 0;
            for (int j = k; j > -1; j--) { b += num[m] * X[j]; m++; }
            for (int j = L - 1; j > k; j--) { b += num[m] * X[j]; m++; }
            return b;
        }

        private static void Forward(int n3, double[] X, double[] E, double[] Y, double[] num, double[] den, int L,
                                    double[] x, double[] outp, int n)
        {
            for (int i = 0; i < n3; i++) E[i] = 2.0 * x[0] - x[n3 - i];
            for (int i = 0; i < L; i++) X[i] = E[i];
            Begin(X, Y, num, den, L);
            int k = Extension(n3, X, E, Y, num, den, L);
            for (int i = 0; i < L; i++)
            {
                if (k == L) k = 0;
                X[k] = x[i];
                double a = 0.0;
                int m = 1;
                for (int t = i; t > 0; t--) { a += den[m] * outp[t - 1]; m++; }
                for (int t = 1; t < L - i; t++) { a += den[m] * Y[n3 - t]; m++; }
                outp[i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
            for (int i = 0; i < n3; i++) Y[i] = 2.0 * x[n - 1] - x[n - 2 - i];
            for (int i = L; i < n; i++)
            {
                if (k == L) k = 0;
                X[k] = x[i];
                double a = 0.0;
                for (int t = 1; t < L; t++) a += den[t] * outp[i - t];
                outp[i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
            for (int i = 0; i < L; i++)
            {
                if (k == L) k = 0;
                X[k] = Y[i];
                double a = 0.0;
                int m = 1;
                for (int t = i; t > 0; t--) { a += den[m] * E[t - 1]; m++; }
                for (int t = 1; t < L - i; t++) { a += den[m] * outp[n - t]; m++; }
                E[i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
            for (int i = L; i < n3; i++)
            {
                if (k == L) k = 0;
                X[k] = Y[i];
                double a = 0.0;
                for (int t = 1; t < L; t++) a += den[t] * E[i - t];
                E[i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
        }

        private static void Backward(int n3, double[] X, double[] E, double[] Y, double[] num, double[] den, int L,
                                     double[] buf, int n)
        {
            int last = n - 1;
            for (int i = 0; i < n3; i++) Y[i] = E[i];
            for (int i = 0; i < n3; i++) E[i] = Y[n3 - 1 - i];
            for (int i = 0; i < L; i++) X[i] = E[i];
            Begin(X, Y, num, den, L);
            int k = Extension(n3, X, E, Y, num, den, L);
            for (int i = 0; i < L; i++)
            {
                if (k == L) k = 0;
                X[k] = buf[last - i];
                double a = 0.0;
                int m = 1;
                for (int t = i; t > 0; t--) { a += den[m] * buf[last - (t - 1)]; m++; }
                for (int t = 1; t < L - i; t++) { a += den[m] * Y[n3 - 1 - t]; m++; }
                buf[last - i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
            for (int i = L; i < n; i++)
            {
                if (k == L) k = 0;
                X[k] = buf[last - i];
                double a = 0.0;
                for (int t = 1; t < L; t++) a += den[t] * buf[last - (i - t)];
                buf[last - i] = N.F(Conv(X, num, k, L) - a);
                k++;
            }
        }

        /// <summary><c>Filters.filtfilt</c>: num/den runtime coefficients (den[0] unused), x float32 values.</summary>
        public static double[] FiltFilt(double[] num, double[] den, double[] x)
        {
            int L = num.Length;
            int n = x.Length;
            if (n < 3 * (L - 1) * 2 || L < 2) return (double[])x.Clone();
            int n3 = 3 * (L - 1);
            var X = new double[L];
            var E = new double[Math.Max(n3, L)];
            var Y = new double[Math.Max(n3, L)];
            var outp = new double[n];
            Forward(n3, X, E, Y, num, den, L, x, outp, n);
            Backward(n3, X, E, Y, num, den, L, outp, n);
            return outp;                                       // values are float32 already (every store is rounded)
        }

        // ------------------------------------------------------------------ IIR.BuildIIRFilter

        private struct C
        {
            public double Re, Im;
            public C(double re, double im) { Re = re; Im = im; }
        }

        private static C Add(C x, C y) { return new C(x.Re + y.Re, x.Im + y.Im); }
        private static C AddD(C x, double y) { return new C(x.Re + y, x.Im); }
        private static C Sub(C x, C y) { return new C(x.Re - y.Re, x.Im - y.Im); }
        private static C SubD(double x, C y) { return new C(x - y.Re, 0.0 - y.Im); }
        private static C Mul(C x, C y) { return new C(x.Re * y.Re - x.Im * y.Im, x.Im * y.Re + x.Re * y.Im); }
        private static C MulD(C x, double y) { return new C(x.Re * y, x.Im * y); }

        private static C Div(C x, C y)
        {
            double n = y.Re * y.Re + y.Im * y.Im;
            return new C((x.Re * y.Re + x.Im * y.Im) / n, (x.Im * y.Re - x.Re * y.Im) / n);
        }

        private static C Neg(C x) { return new C(0.0 - x.Re, 0.0 - x.Im); }
        private static C Sqr(C x) { return new C(x.Re * x.Re - x.Im * x.Im, 2.0 * x.Im * x.Re); }

        private static C Sqrt(C x)
        {
            double h = Math.Sqrt(x.Im * x.Im + x.Re * x.Re);
            double a = 0.5 * (h + x.Re);
            double re = a > 0.0 ? Math.Sqrt(a) : 0.0;
            double b = 0.5 * (h - x.Re);
            double im = b > 0.0 ? Math.Sqrt(b) : 0.0;
            if (x.Im < 0.0) im = 0.0 - im;
            return new C(re, im);
        }

        private static C CExp(C x)
        {
            double e = N.Exp(x.Re);
            return new C(e * N.Cos(x.Im), e * N.Sin(x.Im));
        }

        private static double CAbs(C x) { return Math.Sqrt(x.Re * x.Re + x.Im * x.Im); }

        private static C[] Expand(C[] pz, int npz)
        {
            var co = new C[npz + 1];
            co[0] = new C(1.0, 0.0);
            for (int i = 1; i <= npz; i++) co[i] = new C(0.0, 0.0);
            for (int w = 0; w < npz; w++)
            {
                C x = Neg(pz[w]);
                for (int k = npz; k > 0; k--) co[k] = Add(Mul(x, co[k]), co[k - 1]);
                co[0] = Mul(x, co[0]);
            }
            return co;
        }

        private static C ZTrans(C[] co, int np, C z)
        {
            C acc = new C(0.0, 0.0);
            C y = new C(1.0, 0.0);
            for (int i = 0; i < np + 1; i++)
            {
                acc = Add(acc, Mul(co[i], y));
                y = Mul(z, y);
            }
            return acc;
        }

        /// <summary><c>IIR.BuildIIRFilter(order, f1, f2, kind)</c>: kind 1 low-pass, 2 band-pass, 3 high-pass, 4 band-stop.</summary>
        public static void BuildIir(int order, double f1, double f2, int kind, out double[] num, out double[] den)
        {
            double a1 = N.F(f1);
            double a2 = N.F(f2);
            var spl = new System.Collections.Generic.List<C>();
            for (int i = 0; i < order * 2; i++)
            {
                double a = order % 2 != 1 ? (i + 0.5) * Math.PI / order : i * Math.PI / order;
                if (N.Cos(a) < 0.0) spl.Add(new C(N.Cos(a), N.Sin(a)));
            }
            C[] sp = spl.ToArray();
            C[] zeros = new C[0];
            C w1 = new C(2.0 * N.Tan(Math.PI * a1), 0.0);
            C w2 = new C(2.0 * N.Tan(Math.PI * a2), 0.0);
            C one = new C(1.0, 0.0);
            C zero = new C(0.0, 0.0);
            int n0 = sp.Length;
            int nz;
            if (kind == 1)
            {
                for (int i = 0; i < n0; i++) sp[i] = Mul(sp[i], w1);
                nz = 0;
            }
            else if (kind == 3)
            {
                for (int i = 0; i < n0; i++) sp[i] = Div(w1, sp[i]);
                zeros = new C[n0];
                for (int i = 0; i < n0; i++) zeros[i] = zero;
                nz = n0;
            }
            else if (kind == 2)
            {
                C x2 = Sqrt(Mul(w1, w2));
                C x3 = Sub(w2, w1);
                var nw = new C[2 * n0];
                for (int j = 0; j < n0; j++)
                {
                    C c9 = MulD(Mul(sp[j], x3), 0.5);
                    C c10 = Div(x2, c9);
                    C y5 = Mul(c10, c10);
                    c10 = Sqrt(Sub(one, y5));
                    nw[j] = Mul(c9, Add(one, c10));
                    nw[n0 + j] = Mul(c9, Sub(one, c10));
                }
                sp = nw;
                zeros = new C[n0];
                for (int i = 0; i < n0; i++) zeros[i] = zero;
                nz = n0;
            }
            else if (kind == 4)
            {
                C x2 = Sqrt(Mul(w1, w2));
                C x3 = Sub(w2, w1);
                var nw = new C[2 * n0];
                zeros = new C[2 * n0];
                for (int i = 0; i < n0; i++)
                {
                    C c4 = MulD(Div(x3, sp[i]), 0.5);
                    C y = Sqr(Div(x2, c4));
                    C y2 = Sqrt(Sub(one, y));
                    nw[i] = Mul(c4, Add(one, y2));
                    nw[n0 + i] = Mul(c4, Sub(one, y2));
                    zeros[i] = new C(0.0, x2.Re);
                    zeros[n0 + i] = new C(0.0, 0.0 - x2.Re);
                }
                sp = nw;
                nz = 2 * n0;
            }
            else throw new ArgumentException("IIR kind " + kind);
            int npl = sp.Length;
            var zz = new C[npl];
            for (int i = 0; i < npl; i++) zz[i] = new C(-1.0, 0.0);
            var pp = new C[npl];
            for (int i = 0; i < npl; i++) pp[i] = Div(AddD(sp[i], 2.0), SubD(2.0, sp[i]));
            for (int i = 0; i < nz; i++) zz[i] = Div(AddD(zeros[i], 2.0), SubD(2.0, zeros[i]));
            C[] top = Expand(zz, npl);
            C[] bot = Expand(pp, npl);
            double g = 1.0;
            if (kind == 1 || kind == 4)
                g = CAbs(Div(ZTrans(top, npl, new C(1.0, 0.0)), ZTrans(bot, npl, new C(1.0, 0.0))));
            else if (kind == 3)
                g = CAbs(Div(ZTrans(top, npl, new C(-1.0, 0.0)), ZTrans(bot, npl, new C(-1.0, 0.0))));
            else if (kind == 2)
            {
                C z = CExp(new C(0.0, Math.PI * (a1 + a2)));
                g = CAbs(Div(ZTrans(top, npl, z), ZTrans(bot, npl, z)));
            }
            var topc = new double[npl + 1];
            var botc = new double[npl + 1];
            for (int i = 0; i < npl + 1; i++)
            {
                topc[i] = top[i].Re / bot[npl].Re;
                botc[i] = 0.0 - bot[i].Re / bot[npl].Re;
            }
            num = new double[npl + 1];
            den = new double[npl + 1];
            for (int i = 0; i < npl + 1; i++)
            {
                num[i] = topc[npl - i] / g;
                den[i] = 0.0 - botc[npl - i];
            }
            den[0] = 0.0;
        }

        // ------------------------------------------------------------------ FIR / FineAlign

        private static double[] Hamming(int n)
        {
            var w = new double[n];
            int odd = n % 2;
            int half = n / 2;
            for (int i = 0; i < half + odd; i++)
            {
                double t = N.F(1.0 * i + (double)((1 - odd) / 2));
                double v = N.F(0.54 + 0.46 * N.Cos(Math.PI * 2.0 * t / (n - 1)));
                w[half + i] = v;
                w[half - i - (1 - odd)] = v;
            }
            return w;
        }

        private static double Sinc(double x)
        {
            return x == 0.0 ? 1.0 : N.Sin(Math.PI * x) / (Math.PI * x);
        }

        /// <summary><c>FIR.BuildFIRFilter</c> with the Hamming window.</summary>
        public static double[] BuildFir(int n, double f1In, double f2In)
        {
            double f1 = N.F(f1In);
            double f2 = N.F(f2In);
            int odd = n % 2;
            int half = (n - odd) / 2;
            double fn = f2 + f1;
            if (f2 < f1) fn = 1.0;
            double[] w = Hamming(n);
            var c = new double[n];
            for (int k = 0; k < half + odd; k++)
            {
                double t = N.F(k + (1 - odd) / 2.0);
                double v = 2.0 * (Sinc(2.0 * f2 * t) * f2 - Sinc(2.0 * f1 * t) * f1) * w[half + k];
                c[half + k] = v;
                c[half - k - (1 - odd)] = v;
            }
            double s = 0.0, re = 0.0, im = 0.0;
            for (int k = 0; k < n; k++)
            {
                s += c[k];
                re += N.Cos(Math.PI * k * fn) * c[k];
                im += N.Sin(Math.PI * k * fn) * c[k];
            }
            if (f2 <= 0.5 && f1 > 0.0 && f2 > 0.0) s = Math.Sqrt(re * re + im * im);
            var r = new double[n];
            for (int k = 0; k < n; k++) r[k] = c[k] / s;
            return r;
        }

        private static double[][] _interp;

        private static double[][] InterpMatrix()
        {
            if (_interp == null)
            {
                double[] filt = BuildFir(512, 0.0, 1.0 / 160.0);
                var m = new double[64][];
                for (int i = 0; i < 64; i++)
                {
                    double tot = 0.0;
                    for (int j = 0; j < 8; j++) tot += filt[j * 64 + i];
                    m[i] = new double[8];
                    for (int j = 0; j < 8; j++) m[i][j] = filt[j * 64 + i] / tot;
                }
                _interp = m;
            }
            return _interp;
        }

        /// <summary><c>Filters.FIR_NoPhase</c>.</summary>
        public static double[] FirNoPhase(double[] num, double[] x)
        {
            int L = num.Length;
            int n = x.Length;
            if (L >= n) return (double[])x.Clone();
            var y = new double[n];
            int h, lo, hi;
            if (L % 2 == 0) { h = L / 2; lo = -h; hi = h; }
            else { h = (L - 1) / 2; lo = -h; hi = h + 1; }
            for (int i = 0; i < n; i++)
            {
                double acc = 0.0;
                int cnt = 0;
                for (int j = lo; j < hi; j++)
                {
                    if (0 <= i + j && i + j < n)
                    {
                        acc += num[j + h] * x[j + i];
                        cnt++;
                    }
                }
                y[i] = N.F(acc * cnt / L);
            }
            return y;
        }

        /// <summary><c>FineAlign(QRS, n, correction)</c>: fractional-delay interpolation.</summary>
        public static double[] FineAlign(double[] qrs, double correction)
        {
            int n = qrs.Length;
            int k = (int)Math.Floor(correction);
            double d = (correction - N.F(k)) * 64.0;
            int fix = d > 0.0 ? (int)Math.Floor(d) : (int)Math.Ceiling(d);
            int ph = 64 - fix - 1;
            double[] y = FirNoPhase(InterpMatrix()[N.Mod(ph, 64)], qrs);
            if (k < 0)
            {
                var o = (double[])qrs.Clone();
                for (int i = n - 1; i > 0; i--) o[i] = y[i - 1];
                return o;
            }
            return y;
        }

        /// <summary><c>Filters.MeanFilter</c>.</summary>
        public static double[] MeanFilter(double[] x, int win)
        {
            int n = x.Length;
            if (win >= n || win < 2) return (double[])x.Clone();
            var o = new double[n];
            int cnt = 0;
            double s = 0.0;
            int h = win / 2;
            int h2 = win - h - 1;
            for (int i = 0; i < win; i++)
            {
                if (!double.IsNaN(x[i])) { s = N.F(s + x[i]); cnt++; }
            }
            for (int j = 0; j < n - h; j++)
            {
                double old = x[j];
                o[j] = cnt == 0 ? double.NaN : N.F(s / (double)cnt);
                if (j + win < n && !double.IsNaN(x[j + win])) { s = N.F(s + x[j + win]); cnt++; }
                if (!double.IsNaN(old)) { s = N.F(s - old); cnt--; }
            }
            for (int k = n - 1; k > h2; k--) o[k] = o[k - h];
            for (int k = h2; k > -1; k--) o[k] = o[h2 + 1];
            return o;
        }
    }
}
