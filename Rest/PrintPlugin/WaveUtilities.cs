
using RamerDouglasPeuckerNetV2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WaveUtilities
{
    public class WaveUtilities
    {
        public static int GetWaveform(List<float> curveData)
        {
            int CountPositiveToNegativeChanges(double[] array)
            {
                int changeCount = 0;

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i - 1] > 0 && array[i] < 0)
                    {
                        changeCount++;
                    }
                }

                return changeCount;
            }

            List<Point> points = curveData.Select((s, i) => new Point(i, s)).ToList();
            if (points.Count() < 50)
            {
                return 0;
            }
            List<Point> reducedPoints2 = RamerDouglasPeucker.Reduce(points);

            var scatterCurve = reducedPoints2.Select(p => (double)p.Y).ToArray();
            if (scatterCurve.Count() == 0)
            {
                return 0;
            }

            Func<double, double> f = x1 => scatterCurve[(int)x1];
            Func<double, double> g = FirstDerivativeFunc(f);


            // double[] x = Enumerable.Range(0, scatterCurve.Length).Select(i => (double)i).ToArray();
            double[] y = Enumerable.Range(0, scatterCurve.Length).Select(i => g(i)).ToArray();

            return CountPositiveToNegativeChanges(y);

        }

        /// <summary>
        /// Numerical first derivative using a 5-point central difference stencil.
        /// d/dx f(x) ≈ (-f(x+2h) + 8f(x+h) - 8f(x-h) + f(x-2h)) / (12h)
        /// </summary>
        public static double FirstDerivative(Func<double, double> f, double x)
        {
            if (f == null) throw new ArgumentNullException("f");
            if (double.IsNaN(x) || double.IsInfinity(x)) return double.NaN;

            // Approximate machine epsilon for double (not Double.Epsilon!)
            const double machEps = 2.2204460492503131e-16;

            // Step size proportional to sqrt(eps) * max(1, |x|)
            double h = Math.Sqrt(machEps) * Math.Max(1.0, Math.Abs(x));
            if (h == 0.0) h = 1e-8;

            // Recompute h from actual spacing to reduce rounding effects
            double xph = x + h;
            double xmh = x - h;
            h = 0.5 * (xph - xmh); // effective spacing

            double x2ph = x + 2.0 * h;
            double x2mh = x - 2.0 * h;

            // If extreme x makes x ± 2h overflow, fall back to smaller h or 3-point
            if (double.IsInfinity(x2ph) || double.IsInfinity(x2mh))
            {
                return CentralDifferenceSafe(f, x, h * 0.5);
            }

            try
            {
                double fpp = f(x2ph);
                double fp = f(xph);
                double fm = f(xmh);
                double fmm = f(x2mh);

                double num = (-fpp) + 8.0 * fp - 8.0 * fm + fmm;
                double der = num / (12.0 * h);

                if (double.IsNaN(der) || double.IsInfinity(der))
                    return CentralDifferenceSafe(f, x, h);

                return der;
            }
            catch
            {
                // If function evaluation fails (domain issues), try safer fallback
                return CentralDifferenceSafe(f, x, h);
            }
        }

        /// <summary>
        /// Returns a function g(x) that evaluates the numerical first derivative of f at x.
        /// </summary>
        public static Func<double, double> FirstDerivativeFunc(Func<double, double> f)
        {
            if (f == null) throw new ArgumentNullException("f");
            return x => FirstDerivative(f, x);
        }

        // Fallback: 3-point central difference with a couple of step reductions if needed
        private static double CentralDifferenceSafe(Func<double, double> f, double x, double h)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    double xph = x + h;
                    double xmh = x - h;
                    double effH = 0.5 * (xph - xmh); // effective spacing
                    double der = (f(xph) - f(xmh)) / (2.0 * effH);
                    if (!double.IsNaN(der) && !double.IsInfinity(der)) return der;
                }
                catch
                {
                    // ignore and try smaller step
                }
                h *= 0.5;
                if (h == 0) break;
            }
            return double.NaN;
        }
    }
}
