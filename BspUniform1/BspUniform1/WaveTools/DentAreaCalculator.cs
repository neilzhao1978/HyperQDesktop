
using System;
using System.Collections.Generic;
using System.Linq;

namespace BspUniform1.WaveTools
{
    // SavePlot (ScottPlot) is in DentAreaPlot.cs, so that HyperQBatch can share this file without ScottPlot.
    public partial class Dent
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

        // 增加了过滤参数暴露，方便外部调用时调节
        public double CalculateTotalArea(
            double[] rawData,
            double sigma = 2.0,
            double minAbsoluteAmplitude = 0.1,
            double minRelativeDepth = 0.1,
            int minWidthSamples = 5,
            double maxPeakRatio = 3.0)
        {
            double[] smoothedData = ApplyGaussianSmoothing(rawData, sigma);

            // 修复：原代码这里传入的是 rawData，应为 smoothedData
            this.dents = IdentifyDents(smoothedData, minAbsoluteAmplitude, minRelativeDepth, minWidthSamples, maxPeakRatio);

            double totalArea = 0;
            foreach (var dent in dents)
            {
                totalArea += dent.Area;
            }

            return totalArea;
        }

        // --- Core Logic Refactored ---
        private List<DentInfo> IdentifyDents(
            double[] smoothedData,
            double minAbsoluteAmplitude,
            double minRelativeDepth,
            int minWidthSamples,
            double maxPeakRatio)
        {
            // 找出高于绝对振幅阈值的极大值
            List<int> peaks = FindPeaks(smoothedData, minAbsoluteAmplitude);
            List<DentInfo> dents = new List<DentInfo>();

            for (int i = 0; i < peaks.Count - 1; i++)
            {
                int leftPeakIdx = peaks[i];
                int rightPeakIdx = peaks[i + 1];

                double leftH = smoothedData[leftPeakIdx];
                double rightH = smoothedData[rightPeakIdx];

                // === 过滤条件 1: 3倍高度限制 ===
                if (leftH > maxPeakRatio * rightH || rightH > maxPeakRatio * leftH)
                {
                    continue;
                }

                // === 过滤条件 2: 时间/宽度阈值 ===
                if ((rightPeakIdx - leftPeakIdx) < minWidthSamples)
                {
                    continue;
                }

                // 找到两个极大值之间的极小值 (谷底)
                double valleyVal = double.MaxValue;
                for (int k = leftPeakIdx; k <= rightPeakIdx; k++)
                {
                    if (smoothedData[k] < valleyVal)
                    {
                        valleyVal = smoothedData[k];
                    }
                }

                double lidHeight = Math.Min(leftH, rightH);

                // === 过滤条件 3: 相对深度阈值 ===
                double absoluteDrop = lidHeight - valleyVal;
                if (absoluteDrop < (lidHeight * minRelativeDepth))
                {
                    continue; // 下降幅度不够，视为噪声
                }

                // --- 原始计算水平区域和面积的逻辑 ---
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
