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
        private const double Eps = 1e-12; // numerical guard

        public sealed class DrawdownEvent
        {
            public int StartIndex { get; set; }   // index of local peak (0-based)
            public int EndIndex { get; set; }     // index where drawdown threshold is first hit
            public int Span { get; set; }         // EndIndex - StartIndex
            public double PeakValue { get; set; }
            public double TroughValue { get; set; }
            public double DropAbs { get; set; }   // PeakValue - TroughValue
            public double DropPct { get; set; }   // fractional drop, e.g., 0.12 = 12%

            public override string ToString()
            {
                return $"Drawdown(start={StartIndex}, end={EndIndex}, span={Span}, " +
                       $"peak={PeakValue:F6}, trough={TroughValue:F6}, " +
                       $"dropAbs={DropAbs:F6}, dropPct={DropPct:P2})";
            }
        }

        public sealed class DetectionResult
        {
            public double[] Smoothed { get; set; } = Array.Empty<double>();
            public List<DrawdownEvent> DrawdownEvents { get; set; } = new List<DrawdownEvent>();
        }

        /// <summary>
        /// Detect sharp declines using drawdown-only logic on the smoothed series.
        /// </summary>
        /// <param name="y">Input series (length >= 2 recommended).</param>
        /// <param name="smoothWin">Smoothing window (points). Use >= 3 for meaningful smoothing.</param>
        /// <param name="minCumDrop">Minimum cumulative drawdown fraction (e.g., 0.08 = 8%).</param>
        /// <param name="maxSpan">Maximum number of steps from peak to detection.</param>
        /// <param name="resetAfterEvent">
        /// If true (default), resets the peak to the detection point to avoid duplicate events in the same decline.
        /// </param>
        public static DetectionResult DetectSharpDeclines(
            double[] y,
            int smoothWin = 5,
            double minCumDrop = 0.08,
            int maxSpan = 8,
            bool resetAfterEvent = true)
        {
            if (y == null) throw new ArgumentNullException(nameof(y));
            if (y.Length == 0) throw new ArgumentException("Input series must not be empty.", nameof(y));
            if (smoothWin < 1) throw new ArgumentOutOfRangeException(nameof(smoothWin), "Smoothing window must be >= 1.");
            if (maxSpan < 1) throw new ArgumentOutOfRangeException(nameof(maxSpan), "maxSpan must be >= 1.");

            var ys = (smoothWin <= 1) ? (double[])y.Clone() : MovingAverageCentered(y, smoothWin);

            var events = new List<DrawdownEvent>();
            int n = ys.Length;
            int peakIdx = 0;
            double peakVal = ys[0];

            for (int t = 1; t < n; t++)
            {
                // Update rolling peak
                if (ys[t] > peakVal)
                {
                    peakVal = ys[t];
                    peakIdx = t;
                    continue;
                }

                // Compute drawdown relative to the last peak
                double denom = Math.Abs(peakVal) > 0 ? peakVal : (peakVal >= 0 ? Eps : -Eps);
                double drawdown = (ys[t] - peakVal) / denom; // negative when below peak

                if (drawdown <= -minCumDrop && (t - peakIdx) <= maxSpan)
                {
                    var ev = new DrawdownEvent
                    {
                        StartIndex = peakIdx,
                        EndIndex = t,
                        Span = t - peakIdx,
                        PeakValue = peakVal,
                        TroughValue = ys[t],
                        DropAbs = peakVal - ys[t],
                        DropPct = -drawdown
                    };
                    events.Add(ev);

                    if (resetAfterEvent)
                    {
                        // reset to avoid multiple detections while continuing to fall
                        peakIdx = t;
                        peakVal = ys[t];
                    }
                }
            }

            return new DetectionResult
            {
                Smoothed = ys,
                DrawdownEvents = events
            };
        }

        /// <summary>
        /// Centered moving average with edge-aware shrinking windows.
        /// Uses prefix sums for O(n) performance.
        /// </summary>
        public static double[] MovingAverageCentered(double[] x, int window)
        {
            if (window <= 1) return (double[])x.Clone();
            int n = x.Length;
            var y = new double[n];

            // Determine left/right spread to center the window
            int left = (window - 1) / 2;
            int right = window - 1 - left;

            // Prefix sums
            var ps = new double[n + 1];
            ps[0] = 0.0;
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