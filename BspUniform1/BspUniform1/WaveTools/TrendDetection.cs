using Org.BouncyCastle.Crypto.General;
using System;
using System.Collections.Generic;

namespace BspUniform1.TrendDetection
{
    /// <summary>
    /// Detects sharp declines via multi-step drawdowns from recent peaks on a smoothed series.
    /// A drawdown event is triggered when the smoothed value falls by at least 'minCumDrop'
    /// (fraction, e.g., 0.08 = 8%) from the last local peak within 'maxSpan' steps.
    /// </summary>
    public static class SharpDeclineDetector
    {
        // Detection parameters (modifiable via TrackBars)
        public const int SharpSmoothWin = 3;          // keep as a small integer or expose later
        public const int paramMaxSpanPoints = 6;
        public const double paramMaxSpanMinutes = 3.0; // bound to trackBarTimeRange
        public const double paramMinCumDrop = 0.15;  // bound to trackBarRelativeDrop (fraction)
        public const double paramAbsDrop = 2.0;   // bound to trackBarAbsolutedDrop (μV)

        public const double Eps = 1e-12; // numerical guard

        public sealed class DrawdownEvent
        {
            public int StartIndex { get; set; }   // index of local peak (0-based)
            public int EndIndex { get; set; }     // index where drawdown threshold is first hit
            public int Span { get; set; }         // EndIndex - StartIndex
            public double PeakValue { get; set; }
            public double TroughValue { get; set; }
            public double DropAbs { get; set; }   // PeakValue - TroughValue
            public double DropPct { get; set; }   // fractional drop, e.g., 0.12 = 12%

        }

        public sealed class DetectionResult
        {
            public double[] Smoothed { get; set; } = Array.Empty<double>();
            public List<DrawdownEvent> DrawdownEvents { get; set; } = new List<DrawdownEvent>();
        }

        public static List<DrawdownEvent> DetectSharpDeclineSegmentsToTrough(
            double[] y,
            int smoothWin,
            double minCumDrop,
            int maxSpanPoints,
            double absDropThreshold,
            bool resetAfterEvent = false)
        {
            const double EPS = 1e-12;
            var segments = new List<DrawdownEvent>();
            if (y == null || y.Length < 2) return segments;

            var ys = (smoothWin <= 1) ? (double[])y.Clone() : MovingAverageCentered(y, smoothWin);

            int n = ys.Length;
            int peakIdx = 0;
            double peakVal = ys[0];

            for (int t = 1; t < n; t++)
            {
                if (ys[t] > peakVal)
                {
                    peakVal = ys[t];
                    peakIdx = t;
                    continue;
                }

                int windowEnd = Math.Min(n - 1, peakIdx + maxSpanPoints);
                if (t < windowEnd)
                    continue;

                int troughIdx = Math.Min(peakIdx + 1, windowEnd);
                double troughVal = ys[troughIdx];
                for (int j = peakIdx + 1; j <= windowEnd; j++)
                {
                    if (ys[j] < troughVal)
                    {
                        troughVal = ys[j];
                        troughIdx = j;
                    }
                }

                double denom = Math.Abs(peakVal) > 0 ? peakVal : (peakVal >= 0 ? EPS : -EPS);
                double absDrop = peakVal - troughVal;
                double relDrop = absDrop / denom;

                bool isSharp = (relDrop >= minCumDrop) || (absDrop >= absDropThreshold);
                if (isSharp)
                {
                    segments.Add(new DrawdownEvent { StartIndex = peakIdx, EndIndex = troughIdx });

                    if (resetAfterEvent)
                    {
                        peakIdx = troughIdx;
                        peakVal = ys[troughIdx];
                    }

                    t = Math.Max(t, troughIdx);
                }
                else
                {
                    int newPeakIdx = peakIdx;
                    double newPeakVal = peakVal;
                    for (int j = peakIdx + 1; j <= windowEnd; j++)
                    {
                        if (ys[j] > newPeakVal)
                        {
                            newPeakVal = ys[j];
                            newPeakIdx = j;
                        }
                    }
                    peakIdx = newPeakIdx;
                    peakVal = newPeakVal;
                }
            }

            return segments;
        }

        private static double[] MovingAverageCentered(double[] x, int window)
        {
            if (window <= 1) return (double[])x.Clone();
            int n = x.Length;
            var y = new double[n];

            int left = (window - 1) / 2;
            int right = window - 1 - left;

            var ps = new double[n + 1];
            for (int i = 0; i < n; i++) ps[i + 1] = ps[i] + x[i];

            for (int i = 0; i < n; i++)
            {
                int start = Math.Max(0, i - left);
                int end = Math.Min(n - 1, i + right);
                double sum = ps[end + 1] - ps[start];
                int count = end - start + 1;
                y[i] = sum / Math.Max(1, count);
            }
            return y;
        }
    }
}