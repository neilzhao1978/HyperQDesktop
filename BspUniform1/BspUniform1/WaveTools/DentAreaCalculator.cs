using ScottPlot;      // Required for Plotting
using System;
using System.Collections.Generic;
using System.Drawing; // Required for Colors
using System.Linq;

namespace BspUniform1.WaveTools
{

    public class Dent
    {
        // --- Data Structure for Dents ---
        public struct DentInfo
        {
            public int StartIndex;
            public int EndIndex;
            public double Area;
            public double LidHeight;
        }

        private List<DentInfo> dents = new List<DentInfo>();

        public double CalculateTotalArea(double[] rawData, double sigma = 2.0)
        {
            double[] smoothedData = ApplyGaussianSmoothing(rawData, sigma);
            this.dents = IdentifyDents(smoothedData, 0.1);
            double totalArea = 0;
            foreach (var dent in dents)
            {
                totalArea += dent.Area;
            }

            return totalArea;
        }

        /// <summary>
        /// Generates a PNG image visualizing the dents, similar to Matplotlib.
        /// </summary>
        public void SavePlot(double[] rawData, string filePath = "dent_result.png", double sigma = 2.0)
        {
            // 1. Re-run logic to get data for plotting
            double[] smoothedData = ApplyGaussianSmoothing(rawData, sigma);
            this.dents = IdentifyDents(smoothedData, 0.1);

            // 2. Setup ScottPlot
            var plt = new ScottPlot.Plot(800, 500);
            plt.Title($"Horizontal Dent Algorithm (Found {dents.Count} dents)");
            plt.XLabel("Index");
            plt.YLabel("Value");

            // 3. Plot Raw and Smoothed Data
            // Convert to double array for ScottPlot
            double[] xs = DataGen.Consecutive(rawData.Length);

            plt.AddSignal(rawData, 1.0, label: "Raw Data", color: Color.LightBlue);
            plt.AddSignal(smoothedData, 1.0, label: "Smoothed Envelope", color: Color.Black);

            // 4. Plot Each Dent (Lines, Fills, Text)
            foreach (var dent in dents)
            {
                // -- A. Draw the horizontal "Lid" line --
                plt.AddLine(dent.StartIndex, dent.LidHeight, dent.EndIndex, dent.LidHeight, Color.Red, lineWidth: 2);

                // -- B. Fill the Area with a Polygon --
                // To fill the shape, we need points: (Top Left) -> (Top Right) -> (Bottom Curve Right to Left)
                List<double> polyXs = new List<double>();
                List<double> polyYs = new List<double>();

                // 1. Top Left
                polyXs.Add(dent.StartIndex); polyYs.Add(dent.LidHeight);
                // 2. Top Right
                polyXs.Add(dent.EndIndex); polyYs.Add(dent.LidHeight);

                // 3. Bottom Curve (Going BACKWARDS from Right to Left)
                for (int k = dent.EndIndex; k >= dent.StartIndex; k--)
                {
                    polyXs.Add(k);
                    polyYs.Add(smoothedData[k]);
                }
                // 4. Close Shape
                polyXs.Add(dent.StartIndex); polyYs.Add(dent.LidHeight);

                // Draw the polygon
                plt.AddPolygon(polyXs.ToArray(), polyYs.ToArray(), fillColor: Color.FromArgb(100, Color.Red), lineWidth: 0);

                // -- C. Add Text Label --
                double midX = (dent.StartIndex + dent.EndIndex) / 2.0;
                var txt = plt.AddText($"Area: {dent.Area:F2}", midX, dent.LidHeight + 0.1, size: 10, color: Color.Red);
                txt.Alignment = Alignment.LowerCenter;
            }

            // 5. Save the Image
            plt.Legend();
            plt.SaveFig(filePath);
            Console.WriteLine($"Plot saved to: {filePath}");
        }

        // --- Core Logic Refactored to Return Structs for Plotting ---
        // (This is the same logic as before, just split into reusable parts)

        private List<DentInfo> IdentifyDents(double[] smoothedData, double noiseThreshold = 0.1)
        {
            List<int> peaks = FindPeaks(smoothedData, noiseThreshold);
            List<DentInfo> dents = new List<DentInfo>();

            for (int i = 0; i < peaks.Count - 1; i++)
            {
                int leftPeakIdx = peaks[i];
                int rightPeakIdx = peaks[i + 1];

                double leftH = smoothedData[leftPeakIdx];
                double rightH = smoothedData[rightPeakIdx];

                double lidHeight = Math.Min(leftH, rightH);
                int startScan, endScan;

                if (leftH < rightH) // Left is Lower
                {
                    startScan = leftPeakIdx;
                    endScan = rightPeakIdx;
                    for (int k = leftPeakIdx + 1; k <= rightPeakIdx; k++)
                    {
                        if (smoothedData[k] > lidHeight) { endScan = k; break; }
                    }
                }
                else // Right is Lower
                {
                    endScan = rightPeakIdx;
                    startScan = leftPeakIdx;
                    for (int k = rightPeakIdx - 1; k >= leftPeakIdx; k--)
                    {
                        if (smoothedData[k] > lidHeight) { startScan = k; break; }
                    }
                }

                double areaSlice = 0.0;
                for (int k = startScan; k < endScan; k++)
                {
                    double diff = lidHeight - smoothedData[k];
                    if (diff > 0) areaSlice += diff;
                }

                if (areaSlice > 0)
                {
                    dents.Add(new DentInfo { StartIndex = startScan, EndIndex = endScan, Area = areaSlice, LidHeight = lidHeight });
                }
            }
            return dents;
        }

        // --- Helper Functions ---
        private double[] ApplyGaussianSmoothing(double[] data, double sigma)
        {
            int kernelRadius = (int)Math.Ceiling(sigma * 4.0);
            int kernelSize = kernelRadius * 2 + 1;
            double[] kernel = new double[kernelSize];
            double sum = 0.0;
            for (int i = 0; i < kernelSize; i++)
            {
                double x = i - kernelRadius;
                kernel[i] = Math.Exp(-(x * x) / (2 * sigma * sigma));
                sum += kernel[i];
            }
            for (int i = 0; i < kernelSize; i++) kernel[i] /= sum;

            double[] result = new double[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                double val = 0.0;
                for (int j = 0; j < kernelSize; j++)
                {
                    int dataIdx = i + (j - kernelRadius);
                    if (dataIdx < 0) dataIdx = 0;
                    if (dataIdx >= data.Length) dataIdx = data.Length - 1;
                    val += data[dataIdx] * kernel[j];
                }
                result[i] = val;
            }
            return result;
        }

        private List<int> FindPeaks(double[] data, double threshold)
        {
            var peaks = new List<int>();
            for (int i = 1; i < data.Length - 1; i++)
            {
                if (data[i] > data[i - 1] && data[i] > data[i + 1] && data[i] > threshold) peaks.Add(i);
            }
            return peaks;
        }
    }
}
