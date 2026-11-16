using System;

namespace HyperqEngine
{
    /// <summary>
    /// <c>Filters.filtfilt</c>, <c>IIR.BuildIIRFilter</c>, <c>FIR.BuildFIRFilter</c>, <c>Filters.FIR_NoPhase</c>,
    /// <c>FineAlign</c> and <c>Filters.MeanFilter</c> (Python: pyhq.exact.filters / iir / align / roi).
    /// </summary>
    internal static class Filters
    {
        private const int EdgeFactor = 3;             // filtfilt extends each end by 3 x (taps - 1) samples
        public const int IirLowPass = 1, IirBandPass = 2, IirHighPass = 3, IirBandStop = 4;   // BuildIir kinds
        private const double HammingA = 0.54, HammingB = 0.46;
        // FineAlign: a 512-tap low-pass (cut-off 1/160 of the sample rate) split into 64 phases of 8 taps.
        private const int InterpTaps = 512, InterpPhases = 64, InterpTapsPerPhase = 8;
        private const double InterpCutoff = 1.0 / 160.0;

        // ------------------------------------------------------------------ filtfilt
        //
        // Zero-phase filtering as the engine does it: the signal is extended at both ends by its point reflection
        // (edgeLen = 3 × (taps − 1) samples), filtered forward, then backward. inputRing holds the last `taps`
        // inputs; edge and work are scratch buffers for the extensions.

        private static void Begin(double[] inputRing, double[] work, double[] num, double[] den, int taps)
        {
            for (int i = 0; i < taps; i++)
            {
                double feedback = 0.0;
                double feedforward = num[0] * inputRing[i];
                int j = 1;
                int lim = Math.Min(taps, i + 1);
                while (j < lim)
                {
                    feedback += den[j] * work[i - j];
                    feedforward += num[j] * inputRing[i - j];
                    j++;
                }
                work[i] = N.F(feedforward - feedback);
            }
        }

        private static int Extension(int edgeLen, double[] inputRing, double[] edge, double[] work, double[] num, double[] den, int taps)
        {
            int ringPos = 0;
            for (int i = taps; i < edgeLen; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = edge[i];
                double feedback = 0.0;
                double feedforward = 0.0;
                for (int j = 1; j < taps; j++) feedback += den[j] * work[i - j];
                int coef = 0;
                for (int j = ringPos; j > -1; j--) { feedforward += num[coef] * inputRing[j]; coef++; }
                for (int j = taps - 1; j > ringPos; j--) { feedforward += num[coef] * inputRing[j]; coef++; }
                work[i] = N.F(feedforward - feedback);
                ringPos++;
            }
            return ringPos;
        }

        private static double Conv(double[] inputRing, double[] num, int ringPos, int taps)
        {
            double feedforward = 0.0;
            int coef = 0;
            for (int j = ringPos; j > -1; j--) { feedforward += num[coef] * inputRing[j]; coef++; }
            for (int j = taps - 1; j > ringPos; j--) { feedforward += num[coef] * inputRing[j]; coef++; }
            return feedforward;
        }

        private static void Forward(int edgeLen, double[] inputRing, double[] edge, double[] work, double[] num, double[] den, int taps,
                                    double[] x, double[] output, int length)
        {
            for (int i = 0; i < edgeLen; i++) edge[i] = 2.0 * x[0] - x[edgeLen - i];
            for (int i = 0; i < taps; i++) inputRing[i] = edge[i];
            Begin(inputRing, work, num, den, taps);
            int ringPos = Extension(edgeLen, inputRing, edge, work, num, den, taps);
            for (int i = 0; i < taps; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = x[i];
                double feedback = 0.0;
                int coef = 1;
                for (int t = i; t > 0; t--) { feedback += den[coef] * output[t - 1]; coef++; }
                for (int t = 1; t < taps - i; t++) { feedback += den[coef] * work[edgeLen - t]; coef++; }
                output[i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
            for (int i = 0; i < edgeLen; i++) work[i] = 2.0 * x[length - 1] - x[length - 2 - i];
            for (int i = taps; i < length; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = x[i];
                double feedback = 0.0;
                for (int t = 1; t < taps; t++) feedback += den[t] * output[i - t];
                output[i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
            for (int i = 0; i < taps; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = work[i];
                double feedback = 0.0;
                int coef = 1;
                for (int t = i; t > 0; t--) { feedback += den[coef] * edge[t - 1]; coef++; }
                for (int t = 1; t < taps - i; t++) { feedback += den[coef] * output[length - t]; coef++; }
                edge[i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
            for (int i = taps; i < edgeLen; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = work[i];
                double feedback = 0.0;
                for (int t = 1; t < taps; t++) feedback += den[t] * edge[i - t];
                edge[i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
        }

        private static void Backward(int edgeLen, double[] inputRing, double[] edge, double[] work, double[] num, double[] den, int taps,
                                     double[] buf, int length)
        {
            int last = length - 1;
            for (int i = 0; i < edgeLen; i++) work[i] = edge[i];
            for (int i = 0; i < edgeLen; i++) edge[i] = work[edgeLen - 1 - i];
            for (int i = 0; i < taps; i++) inputRing[i] = edge[i];
            Begin(inputRing, work, num, den, taps);
            int ringPos = Extension(edgeLen, inputRing, edge, work, num, den, taps);
            for (int i = 0; i < taps; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = buf[last - i];
                double feedback = 0.0;
                int coef = 1;
                for (int t = i; t > 0; t--) { feedback += den[coef] * buf[last - (t - 1)]; coef++; }
                for (int t = 1; t < taps - i; t++) { feedback += den[coef] * work[edgeLen - 1 - t]; coef++; }
                buf[last - i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
            for (int i = taps; i < length; i++)
            {
                if (ringPos == taps) ringPos = 0;
                inputRing[ringPos] = buf[last - i];
                double feedback = 0.0;
                for (int t = 1; t < taps; t++) feedback += den[t] * buf[last - (i - t)];
                buf[last - i] = N.F(Conv(inputRing, num, ringPos, taps) - feedback);
                ringPos++;
            }
        }

        /// <summary><c>Filters.filtfilt</c>: num/den runtime coefficients (den[0] unused), x float32 values.</summary>
        public static double[] FiltFilt(double[] num, double[] den, double[] x)
        {
            int taps = num.Length;
            int length = x.Length;
            if (length < EdgeFactor * (taps - 1) * 2 || taps < 2) return (double[])x.Clone();
            int edgeLen = EdgeFactor * (taps - 1);
            var inputRing = new double[taps];
            var edge = new double[Math.Max(edgeLen, taps)];
            var work = new double[Math.Max(edgeLen, taps)];
            var output = new double[length];
            Forward(edgeLen, inputRing, edge, work, num, den, taps, x, output, length);
            Backward(edgeLen, inputRing, edge, work, num, den, taps, output, length);
            return output;                                     // values are float32 already (every store is rounded)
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
            double norm = y.Re * y.Re + y.Im * y.Im;
            return new C((x.Re * y.Re + x.Im * y.Im) / norm, (x.Im * y.Re - x.Re * y.Im) / norm);
        }

        private static C Neg(C x) { return new C(0.0 - x.Re, 0.0 - x.Im); }
        private static C Sqr(C x) { return new C(x.Re * x.Re - x.Im * x.Im, 2.0 * x.Im * x.Re); }

        private static C Sqrt(C x)
        {
            double modulus = Math.Sqrt(x.Im * x.Im + x.Re * x.Re);
            double reSq = 0.5 * (modulus + x.Re);
            double re = reSq > 0.0 ? Math.Sqrt(reSq) : 0.0;
            double imSq = 0.5 * (modulus - x.Re);
            double im = imSq > 0.0 ? Math.Sqrt(imSq) : 0.0;
            if (x.Im < 0.0) im = 0.0 - im;
            return new C(re, im);
        }

        private static C CExp(C x)
        {
            double magnitude = N.Exp(x.Re);
            return new C(magnitude * N.Cos(x.Im), magnitude * N.Sin(x.Im));
        }

        private static double CAbs(C x) { return Math.Sqrt(x.Re * x.Re + x.Im * x.Im); }

        /// <summary>Polynomial coefficients (lowest power first) of the product of (z − root).</summary>
        private static C[] Expand(C[] roots, int count)
        {
            var coeffs = new C[count + 1];
            coeffs[0] = new C(1.0, 0.0);
            for (int i = 1; i <= count; i++) coeffs[i] = new C(0.0, 0.0);
            for (int w = 0; w < count; w++)
            {
                C negRoot = Neg(roots[w]);
                for (int k = count; k > 0; k--) coeffs[k] = Add(Mul(negRoot, coeffs[k]), coeffs[k - 1]);
                coeffs[0] = Mul(negRoot, coeffs[0]);
            }
            return coeffs;
        }

        /// <summary>Evaluates the polynomial at z.</summary>
        private static C ZTrans(C[] coeffs, int degree, C z)
        {
            C acc = new C(0.0, 0.0);
            C power = new C(1.0, 0.0);
            for (int i = 0; i < degree + 1; i++)
            {
                acc = Add(acc, Mul(coeffs[i], power));
                power = Mul(z, power);
            }
            return acc;
        }

        /// <summary>
        /// <c>IIR.BuildIIRFilter(order, f1, f2, kind)</c>: kind 1 low-pass, 2 band-pass, 3 high-pass, 4 band-stop.
        /// A Butterworth design: analog prototype poles, frequency transform, bilinear transform, gain normalisation.
        /// </summary>
        public static void BuildIir(int order, double f1, double f2, int kind, out double[] num, out double[] den)
        {
            double freq1 = N.F(f1);
            double freq2 = N.F(f2);
            // Butterworth prototype poles: the left half of 2 × order points on the unit circle.
            var poleList = new System.Collections.Generic.List<C>();
            for (int i = 0; i < order * 2; i++)
            {
                double angle = order % 2 != 1 ? (i + 0.5) * Math.PI / order : i * Math.PI / order;
                if (N.Cos(angle) < 0.0) poleList.Add(new C(N.Cos(angle), N.Sin(angle)));
            }
            C[] poles = poleList.ToArray();
            C[] zeros = new C[0];
            // Pre-warped analog cut-off frequencies.
            C warped1 = new C(2.0 * N.Tan(Math.PI * freq1), 0.0);
            C warped2 = new C(2.0 * N.Tan(Math.PI * freq2), 0.0);
            C one = new C(1.0, 0.0);
            C zero = new C(0.0, 0.0);
            int poleCount = poles.Length;
            int zeroCount;
            if (kind == IirLowPass)
            {
                for (int i = 0; i < poleCount; i++) poles[i] = Mul(poles[i], warped1);
                zeroCount = 0;
            }
            else if (kind == IirHighPass)
            {
                for (int i = 0; i < poleCount; i++) poles[i] = Div(warped1, poles[i]);
                zeros = new C[poleCount];
                for (int i = 0; i < poleCount; i++) zeros[i] = zero;
                zeroCount = poleCount;
            }
            else if (kind == IirBandPass)
            {
                C centre = Sqrt(Mul(warped1, warped2));
                C bandwidth = Sub(warped2, warped1);
                var newPoles = new C[2 * poleCount];
                for (int j = 0; j < poleCount; j++)
                {
                    C halfBwPole = MulD(Mul(poles[j], bandwidth), 0.5);
                    C root = Div(centre, halfBwPole);
                    C rootSq = Mul(root, root);
                    root = Sqrt(Sub(one, rootSq));
                    newPoles[j] = Mul(halfBwPole, Add(one, root));
                    newPoles[poleCount + j] = Mul(halfBwPole, Sub(one, root));
                }
                poles = newPoles;
                zeros = new C[poleCount];
                for (int i = 0; i < poleCount; i++) zeros[i] = zero;
                zeroCount = poleCount;
            }
            else if (kind == IirBandStop)
            {
                C centre = Sqrt(Mul(warped1, warped2));
                C bandwidth = Sub(warped2, warped1);
                var newPoles = new C[2 * poleCount];
                zeros = new C[2 * poleCount];
                for (int i = 0; i < poleCount; i++)
                {
                    C halfBwPole = MulD(Div(bandwidth, poles[i]), 0.5);
                    C ratioSq = Sqr(Div(centre, halfBwPole));
                    C root = Sqrt(Sub(one, ratioSq));
                    newPoles[i] = Mul(halfBwPole, Add(one, root));
                    newPoles[poleCount + i] = Mul(halfBwPole, Sub(one, root));
                    zeros[i] = new C(0.0, centre.Re);
                    zeros[poleCount + i] = new C(0.0, 0.0 - centre.Re);
                }
                poles = newPoles;
                zeroCount = 2 * poleCount;
            }
            else throw new ArgumentException("IIR kind " + kind);
            // Bilinear transform to the z-plane; zeros not placed above go to z = −1.
            int degree = poles.Length;
            var zZeros = new C[degree];
            for (int i = 0; i < degree; i++) zZeros[i] = new C(-1.0, 0.0);
            var zPoles = new C[degree];
            for (int i = 0; i < degree; i++) zPoles[i] = Div(AddD(poles[i], 2.0), SubD(2.0, poles[i]));
            for (int i = 0; i < zeroCount; i++) zZeros[i] = Div(AddD(zeros[i], 2.0), SubD(2.0, zeros[i]));
            C[] numPoly = Expand(zZeros, degree);
            C[] denPoly = Expand(zPoles, degree);
            // Gain at DC (low-pass, band-stop), Nyquist (high-pass) or the band centre (band-pass).
            double gain = 1.0;
            if (kind == IirLowPass || kind == IirBandStop)
                gain = CAbs(Div(ZTrans(numPoly, degree, new C(1.0, 0.0)), ZTrans(denPoly, degree, new C(1.0, 0.0))));
            else if (kind == IirHighPass)
                gain = CAbs(Div(ZTrans(numPoly, degree, new C(-1.0, 0.0)), ZTrans(denPoly, degree, new C(-1.0, 0.0))));
            else if (kind == IirBandPass)
            {
                C z = CExp(new C(0.0, Math.PI * (freq1 + freq2)));
                gain = CAbs(Div(ZTrans(numPoly, degree, z), ZTrans(denPoly, degree, z)));
            }
            var numCoef = new double[degree + 1];
            var denCoef = new double[degree + 1];
            for (int i = 0; i < degree + 1; i++)
            {
                numCoef[i] = numPoly[i].Re / denPoly[degree].Re;
                denCoef[i] = 0.0 - denPoly[i].Re / denPoly[degree].Re;
            }
            num = new double[degree + 1];
            den = new double[degree + 1];
            for (int i = 0; i < degree + 1; i++)
            {
                num[i] = numCoef[degree - i] / gain;
                den[i] = 0.0 - denCoef[degree - i];
            }
            den[0] = 0.0;
        }

        // ------------------------------------------------------------------ FIR / FineAlign

        private static double[] Hamming(int length)
        {
            var window = new double[length];
            int odd = length % 2;
            int half = length / 2;
            for (int i = 0; i < half + odd; i++)
            {
                double t = N.F(1.0 * i + (double)((1 - odd) / 2));
                double v = N.F(HammingA + HammingB * N.Cos(Math.PI * 2.0 * t / (length - 1)));
                window[half + i] = v;
                window[half - i - (1 - odd)] = v;
            }
            return window;
        }

        private static double Sinc(double x)
        {
            return x == 0.0 ? 1.0 : N.Sin(Math.PI * x) / (Math.PI * x);
        }

        /// <summary><c>FIR.BuildFIRFilter</c> with the Hamming window (band f1–f2, as fractions of the sample rate).</summary>
        public static double[] BuildFir(int length, double f1In, double f2In)
        {
            double f1 = N.F(f1In);
            double f2 = N.F(f2In);
            int odd = length % 2;
            int half = (length - odd) / 2;
            double normFreq = f2 + f1;
            if (f2 < f1) normFreq = 1.0;
            double[] window = Hamming(length);
            var coeffs = new double[length];
            for (int k = 0; k < half + odd; k++)
            {
                double t = N.F(k + (1 - odd) / 2.0);
                double v = 2.0 * (Sinc(2.0 * f2 * t) * f2 - Sinc(2.0 * f1 * t) * f1) * window[half + k];
                coeffs[half + k] = v;
                coeffs[half - k - (1 - odd)] = v;
            }
            double gainSum = 0.0, re = 0.0, im = 0.0;
            for (int k = 0; k < length; k++)
            {
                gainSum += coeffs[k];
                re += N.Cos(Math.PI * k * normFreq) * coeffs[k];
                im += N.Sin(Math.PI * k * normFreq) * coeffs[k];
            }
            if (f2 <= 0.5 && f1 > 0.0 && f2 > 0.0) gainSum = Math.Sqrt(re * re + im * im);
            var normalised = new double[length];
            for (int k = 0; k < length; k++) normalised[k] = coeffs[k] / gainSum;
            return normalised;
        }

        private static double[][] _interp;

        /// <summary>64 phases × 8 taps of a 512-tap low-pass, each phase normalised: fractional-delay interpolators.</summary>
        private static readonly object InterpLock = new object();

        private static double[][] InterpMatrix()
        {
            lock (InterpLock)
            if (_interp == null)
            {
                double[] prototype = BuildFir(InterpTaps, 0.0, InterpCutoff);
                var matrix = new double[InterpPhases][];
                for (int i = 0; i < InterpPhases; i++)
                {
                    double phaseSum = 0.0;
                    for (int j = 0; j < InterpTapsPerPhase; j++) phaseSum += prototype[j * InterpPhases + i];
                    matrix[i] = new double[InterpTapsPerPhase];
                    for (int j = 0; j < InterpTapsPerPhase; j++) matrix[i][j] = prototype[j * InterpPhases + i] / phaseSum;
                }
                _interp = matrix;
            }
            return _interp;
        }

        /// <summary><c>Filters.FIR_NoPhase</c>: centred FIR, scaled down near the edges by the share of taps inside.</summary>
        public static double[] FirNoPhase(double[] num, double[] x)
        {
            int taps = num.Length;
            int length = x.Length;
            if (taps >= length) return (double[])x.Clone();
            var y = new double[length];
            int half, lo, hi;
            if (taps % 2 == 0) { half = taps / 2; lo = -half; hi = half; }
            else { half = (taps - 1) / 2; lo = -half; hi = half + 1; }
            for (int i = 0; i < length; i++)
            {
                double acc = 0.0;
                int inside = 0;
                for (int j = lo; j < hi; j++)
                {
                    if (0 <= i + j && i + j < length)
                    {
                        acc += num[j + half] * x[j + i];
                        inside++;
                    }
                }
                y[i] = N.F(acc * inside / taps);
            }
            return y;
        }

        /// <summary><c>FineAlign(QRS, n, correction)</c>: fractional-delay interpolation.</summary>
        public static double[] FineAlign(double[] qrs, double correction)
        {
            int length = qrs.Length;
            int wholeShift = (int)Math.Floor(correction);
            double fraction64 = (correction - N.F(wholeShift)) * InterpPhases;
            int phaseStep = fraction64 > 0.0 ? (int)Math.Floor(fraction64) : (int)Math.Ceiling(fraction64);
            int phase = InterpPhases - phaseStep - 1;
            double[] shifted = FirNoPhase(InterpMatrix()[N.Mod(phase, InterpPhases)], qrs);
            if (wholeShift < 0)
            {
                var delayed = (double[])qrs.Clone();
                for (int i = length - 1; i > 0; i--) delayed[i] = shifted[i - 1];
                return delayed;
            }
            return shifted;
        }

        /// <summary><c>Filters.MeanFilter</c>: centred moving average that skips NaN.</summary>
        public static double[] MeanFilter(double[] x, int window)
        {
            int length = x.Length;
            if (window >= length || window < 2) return (double[])x.Clone();
            var result = new double[length];
            int count = 0;
            double sum = 0.0;
            int half = window / 2;
            int tailStart = window - half - 1;
            for (int i = 0; i < window; i++)
            {
                if (!double.IsNaN(x[i])) { sum = N.F(sum + x[i]); count++; }
            }
            for (int j = 0; j < length - half; j++)
            {
                double leaving = x[j];
                result[j] = count == 0 ? double.NaN : N.F(sum / (double)count);
                if (j + window < length && !double.IsNaN(x[j + window])) { sum = N.F(sum + x[j + window]); count++; }
                if (!double.IsNaN(leaving)) { sum = N.F(sum - leaving); count--; }
            }
            for (int k = length - 1; k > tailStart; k--) result[k] = result[k - half];
            for (int k = tailStart; k > -1; k--) result[k] = result[tailStart + 1];
            return result;
        }
    }
}
