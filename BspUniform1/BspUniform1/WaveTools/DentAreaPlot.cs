using ScottPlot;      // Required for Plotting
using System;
using System.Collections.Generic;
using System.Drawing; // Required for Colors
using System.Linq;

namespace BspUniform1.WaveTools
{
    // The dent picture, apart from the calculation in DentAreaCalculator.cs (shared with HyperQBatch).
    public partial class Dent
    {
        /// <summary>
        /// Generates a PNG image visualizing the dents, similar to Matplotlib.
        /// </summary>
        public void SavePlot(
            double[] rawData,
            string filePath = "dent_result.png",
            double sigma = 2.0,
            double minAbsoluteAmplitude = 0.1,
            double minRelativeDepth = 0.1,
            int minWidthSamples = 5,
            double maxPeakRatio = 3.0)
        {
            // 1. Re-run logic to get data for plotting
            double[] smoothedData = ApplyGaussianSmoothing(rawData, sigma);
            this.dents = IdentifyDents(rawData, minAbsoluteAmplitude, minRelativeDepth, minWidthSamples, maxPeakRatio);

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
    }
}
