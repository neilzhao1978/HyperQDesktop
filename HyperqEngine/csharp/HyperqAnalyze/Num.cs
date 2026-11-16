using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace HyperqEngine
{
    /// <summary>
    /// Numeric helpers that reproduce the Python port's semantics exactly.
    /// Every sample value is kept as a double holding a float32 value (like the Python port's floats);
    /// <see cref="F"/> is the C# <c>(float)</c> rounding point (Python <c>_f</c> / <c>np.float32</c>).
    /// Transcendental functions go to the Universal CRT, the same library Python's math module uses on Windows.
    /// </summary>
    internal static class N
    {
        // IEEE-754 double layout.
        private const int MantissaBits = 52, ExponentBias = 1023, Precision = 53, MinNormalExponent = -1022;
        private const long MantissaMask = 0xFFFFFFFFFFFFFL;
        private const int ExponentMask = 0x7FF;
        private const int Hundredths = 100;             // RoundHalfEven2 rounds to 2 decimals
        private const int ScaleStep = 1000;             // Scale multiplies by 2^e in steps that cannot overflow
        private const int BitsPerByte = 8;

        public const double NaN = double.NaN;

        /// <summary>double → float32 → double.</summary>
        public static double F(double v)
        {
            return (double)(float)v;
        }

        // ---- Universal CRT (Python math.cos / sin / tan / exp on Windows) ----
        [DllImport("ucrtbase.dll", EntryPoint = "cos", CallingConvention = CallingConvention.Cdecl)]
        private static extern double CrtCos(double x);

        [DllImport("ucrtbase.dll", EntryPoint = "sin", CallingConvention = CallingConvention.Cdecl)]
        private static extern double CrtSin(double x);

        [DllImport("ucrtbase.dll", EntryPoint = "tan", CallingConvention = CallingConvention.Cdecl)]
        private static extern double CrtTan(double x);

        [DllImport("ucrtbase.dll", EntryPoint = "exp", CallingConvention = CallingConvention.Cdecl)]
        private static extern double CrtExp(double x);

        public static double Cos(double x) { return CrtCos(x); }
        public static double Sin(double x) { return CrtSin(x); }
        public static double Tan(double x) { return CrtTan(x); }
        public static double Exp(double x) { return CrtExp(x); }

        /// <summary>Python floor division for ints.</summary>
        public static int FloorDiv(int a, int b)
        {
            int q = a / b;
            if ((a % b != 0) && ((a < 0) != (b < 0))) q--;
            return q;
        }

        /// <summary>Python modulo for ints (result has the sign of the divisor).</summary>
        public static int Mod(int a, int b)
        {
            int r = a % b;
            if (r != 0 && ((r < 0) != (b < 0))) r += b;
            return r;
        }

        /// <summary>Python <c>int(x)</c> for a double (truncation); NaN/inf give int.MinValue like x86 (int)double.</summary>
        public static int Trunc(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || x >= -(double)int.MinValue || x <= (double)int.MinValue - 1.0) return int.MinValue;
            return (int)x;
        }

        /// <summary>Python 3 <c>round(x)</c> → int (half to even).</summary>
        public static int PyRound(double x)
        {
            return (int)Math.Round(x, MidpointRounding.ToEven);
        }

        /// <summary>Python <c>round(x, 2)</c> / <c>Decimal(x).quantize(Decimal("0.01"))</c>: exact value, half to even.</summary>
        public static double RoundHalfEven2(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || x == 0.0) return x;
            long bits = BitConverter.DoubleToInt64Bits(x);
            bool neg = bits < 0;
            int exp = (int)((bits >> MantissaBits) & ExponentMask);
            long man = bits & MantissaMask;
            if (exp == 0) exp = 1; else man |= 1L << MantissaBits;
            exp -= ExponentBias + MantissaBits;                                     // |x| = man * 2^exp
            BigInteger num = new BigInteger(man) * Hundredths;
            BigInteger den = BigInteger.One;
            if (exp >= 0) num <<= exp; else den <<= -exp;
            BigInteger rem;
            BigInteger q = BigInteger.DivRem(num, den, out rem);
            int c = (rem * 2).CompareTo(den);
            if (c > 0 || (c == 0 && !q.IsEven)) q += 1;
            double r = (double)q / Hundredths;
            return neg ? -r : r;
        }

        /// <summary>
        /// Correctly rounded decimal → double (Python <c>float(str)</c>). .NET Framework's double.Parse is not
        /// always correctly rounded for 17-digit input, and the fixture coefficients must be bit-exact.
        /// </summary>
        public static double ParseDouble(string s)
        {
            s = s.Trim();
            string low = s.ToLowerInvariant();
            if (low == "nan" || low == "-nan") return double.NaN;
            if (low == "inf" || low == "infinity" || low == "+inf") return double.PositiveInfinity;
            if (low == "-inf" || low == "-infinity") return double.NegativeInfinity;
            int i = 0;
            bool neg = false;
            if (i < s.Length && (s[i] == '+' || s[i] == '-')) { neg = s[i] == '-'; i++; }
            var digits = new StringBuilder();
            int dexp = 0;
            bool dot = false, any = false;
            for (; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch >= '0' && ch <= '9') { digits.Append(ch); if (dot) dexp--; any = true; }
                else if (ch == '.' && !dot) dot = true;
                else break;
            }
            if (!any) throw new FormatException("Not a number: " + s);
            if (i < s.Length)
            {
                if (s[i] != 'e' && s[i] != 'E') throw new FormatException("Not a number: " + s);
                dexp += int.Parse(s.Substring(i + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            }
            BigInteger m = BigInteger.Parse(digits.ToString(), CultureInfo.InvariantCulture);
            double v;
            if (m.IsZero) v = 0.0;
            else if (dexp >= 0) v = RatioToDouble(m * BigInteger.Pow(10, dexp), BigInteger.One);
            else v = RatioToDouble(m, BigInteger.Pow(10, -dexp));
            return neg ? -v : v;
        }

        /// <summary>Correctly rounded num/den (both positive) → double.</summary>
        private static double RatioToDouble(BigInteger num, BigInteger den)
        {
            // quotient with 54 or 55 significant bits, then round to 53 (half to even, with sticky bit)
            int shift = (Precision + 1) - (BitLength(num) - BitLength(den));
            BigInteger n = shift >= 0 ? num << shift : num;
            BigInteger d = shift >= 0 ? den : den << -shift;
            BigInteger rem;
            BigInteger q = BigInteger.DivRem(n, d, out rem);
            bool sticky = !rem.IsZero;
            int e2 = -shift;
            if (BitLength(q) > Precision + 1) { if (!q.IsEven) sticky = true; q >>= 1; e2++; }
            if (e2 + Precision < MinNormalExponent) throw new FormatException("Subnormal fixture value is not supported");
            bool guard = !q.IsEven;
            q >>= 1; e2++;
            if (guard && (sticky || !q.IsEven)) q += 1;
            return Scale((double)q, e2);
        }

        private static double Scale(double m, int e)
        {
            // m is an integer < 2^54, exact in double; multiply by 2^e in safe steps
            while (e > ScaleStep) { m *= Math.Pow(2, ScaleStep); e -= ScaleStep; }
            while (e < -ScaleStep) { m *= Math.Pow(2, -ScaleStep); e += ScaleStep; }
            return m * Math.Pow(2, e);
        }

        private static int BitLength(BigInteger v)
        {
            if (v.IsZero) return 0;
            byte[] b = v.ToByteArray();                      // little endian, positive values may carry a 0 sign byte
            int top = b.Length - 1;
            while (top > 0 && b[top] == 0) top--;
            int n = top * BitsPerByte;
            int x = b[top];
            while (x != 0) { x >>= 1; n++; }
            return n;
        }

        /// <summary>.NET Framework <c>float.ToString()</c> (the original software's writer), invariant culture.</summary>
        public static string G7(double v)
        {
            return ((float)v).ToString(CultureInfo.InvariantCulture);
        }

        public static string Int(int v)
        {
            return v.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Python-style list helpers used by the port.
    /// </summary>
    internal static class Arr
    {
        public static double[] Slice(double[] a, int start, int stop)
        {
            // Python slice a[start:stop] for non-negative start/stop (clamped)
            if (start < 0) start = Math.Max(0, a.Length + start);
            if (stop > a.Length) stop = a.Length;
            if (stop <= start) return new double[0];
            var r = new double[stop - start];
            Array.Copy(a, start, r, 0, r.Length);
            return r;
        }

        public static double[] Filled(int n, double v)
        {
            var r = new double[n];
            if (v != 0.0) for (int i = 0; i < n; i++) r[i] = v;
            return r;
        }

        /// <summary><c>Math&lt;float&gt;.maxArr</c> (align variant: all-NaN input throws like the Python port).</summary>
        public static void MaxArr(double[] x, out double v, out int k)
        {
            int i = 0;
            while (i < x.Length && double.IsNaN(x[i])) i++;
            if (i >= x.Length) throw new IndexOutOfRangeException("maxArr: no valid value");
            v = x[i]; k = i;
            for (int j = 0; j < x.Length; j++)
                if (!double.IsNaN(x[j]) && x[j] > v) { v = x[j]; k = j; }
        }

        public static void MinArr(double[] x, out double v, out int k)
        {
            int i = 0;
            while (i < x.Length && double.IsNaN(x[i])) i++;
            if (i >= x.Length) throw new IndexOutOfRangeException("minArr: no valid value");
            v = x[i]; k = i;
            for (int j = 0; j < x.Length; j++)
                if (!double.IsNaN(x[j]) && x[j] < v) { v = x[j]; k = j; }
        }

        /// <summary>RCQ variant: returns false (NaN, 0) when there is no valid value.</summary>
        public static bool MaxArrOk(double[] x, out double v, out int k)
        {
            int i = 0;
            while (i < x.Length && double.IsNaN(x[i])) i++;
            if (x.Length <= 0 || i == x.Length) { v = double.NaN; k = 0; return false; }
            v = x[i]; k = i;
            for (int j = 0; j < x.Length; j++)
                if (!double.IsNaN(x[j]) && x[j] > v) { v = x[j]; k = j; }
            return true;
        }

        public static bool MinArrOk(double[] x, out double v, out int k)
        {
            int i = 0;
            while (i < x.Length && double.IsNaN(x[i])) i++;
            if (x.Length <= 0 || i == x.Length) { v = double.NaN; k = 0; return false; }
            v = x[i]; k = i;
            for (int j = 0; j < x.Length; j++)
                if (!double.IsNaN(x[j]) && x[j] < v) { v = x[j]; k = j; }
            return true;
        }

        /// <summary><c>Math&lt;float&gt;.MeanStd</c> (double sums, NaN skipped).</summary>
        public static void MeanStd(double[] x, int start, int len, out double mean, out double std)
        {
            double s = 0.0, q = 0.0;
            int n = 0;
            for (int i = start; i < start + len; i++)
            {
                double t = x[i];
                if (double.IsNaN(t)) continue;
                s += t;
                q += t * t;
                n++;
            }
            if (n == 0) { mean = double.NaN; std = double.NaN; return; }
            mean = N.F(1.0 * s / n);
            double k = n > 1 ? 1.0 / (n - 1) : double.PositiveInfinity;
            double t2 = q - s * s / n;
            double var = (double.IsInfinity(k) && t2 == 0.0) ? double.NaN : N.F(k * t2);
            std = var > 0.0 ? N.F(Math.Sqrt(var)) : 0.0;
        }

        public static void MeanStd(double[] x, out double mean, out double std)
        {
            MeanStd(x, 0, x.Length, out mean, out std);
        }
    }
}
