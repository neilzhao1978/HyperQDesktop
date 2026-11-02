using System;
using System.Collections.Generic;
using HyperQAnalysisRest.Settings;

namespace HyperQAnalysisRest
{
	// Self-developed HF index ("自研指数"), ported from the PrintPlugin report.
	// For one lead's HF envelope the index is:
	//   index = Dent.CalculateTotalArea(envelope, sigma: 2.0) / sum(envelope) * 100
	// operating on the zero-edge-trimmed envelope (same source as
	// HQHandler.GetEnvData, which the Excel "自研指数" row also uses).
	internal static class SelfDevIndex
	{
		// Relative self-developed index for one lead's envelope, in percent.
		public static float Compute(float[] envelope)
		{
			float[] trimmed = TrimZeroEdges(envelope);
			if (trimmed.Length == 0)
			{
				return 0f;
			}
			float sum = 0f;
			for (int i = 0; i < trimmed.Length; i++)
			{
				sum += trimmed[i];
			}
			if (sum == 0f)
			{
				return 0f;
			}
			double[] curve = new double[trimmed.Length];
			for (int i = 0; i < trimmed.Length; i++)
			{
				curve[i] = trimmed[i];
			}
			double totalArea = new Dent().CalculateTotalArea(curve, 2.0, maxPeakRatio: BSPAppSettings.MaxPeakRatio);
			return (float)(totalArea / (double)sum * 100.0);
		}

		// Drops leading and trailing zero samples (matches PrintPlugin.TrimZeroEdges).
		private static float[] TrimZeroEdges(float[] data)
		{
			if (data == null || data.Length == 0)
			{
				return new float[0];
			}
			int start = 0;
			int end = data.Length - 1;
			while (start <= end && data[start] == 0f)
			{
				start++;
			}
			while (end >= start && data[end] == 0f)
			{
				end--;
			}
			int len = end - start + 1;
			if (len <= 0)
			{
				return new float[0];
			}
			float[] result = new float[len];
			Array.Copy(data, start, result, 0, len);
			return result;
		}
	}

	// Horizontal-dent area over an envelope curve, ported from
	// PrintPlugin WaveTools.Dent (plotting/ScottPlot code removed).
	internal class Dent
	{
		public struct DentInfo
		{
			public int StartIndex;
			public int EndIndex;
			public double Area;
			public double LidHeight;
		}

		private List<DentInfo> dents = new List<DentInfo>();

		public double CalculateTotalArea(double[] rawData, double sigma = 2.0, double minAbsoluteAmplitude = 0.1, double minRelativeDepth = 0.1, int minWidthSamples = 5, double maxPeakRatio = 4.0)
		{
			// double[] smoothedData = ApplyGaussianSmoothing(rawData, sigma);
			dents = IdentifyDents(rawData, minAbsoluteAmplitude, minRelativeDepth, minWidthSamples, maxPeakRatio);
			double totalArea = 0.0;
			foreach (DentInfo dent in dents)
			{
				totalArea += dent.Area;
			}
			return totalArea;
		}

		private List<DentInfo> IdentifyDents(double[] smoothedData, double minAbsoluteAmplitude, double minRelativeDepth, int minWidthSamples, double maxPeakRatio)
		{
			List<int> peaks = FindPeaks(smoothedData, minAbsoluteAmplitude);
			List<DentInfo> result = new List<DentInfo>();
			for (int i = 0; i < peaks.Count - 1; i++)
			{
				int leftPeakIdx = peaks[i];
				int rightPeakIdx = peaks[i + 1];
				double leftH = smoothedData[leftPeakIdx];
				double rightH = smoothedData[rightPeakIdx];
				if (leftH > maxPeakRatio * rightH || rightH > maxPeakRatio * leftH)
				{
					continue;
				}
				if (rightPeakIdx - leftPeakIdx < minWidthSamples)
				{
					continue;
				}
				double valleyVal = double.MaxValue;
				for (int k = leftPeakIdx; k <= rightPeakIdx; k++)
				{
					if (smoothedData[k] < valleyVal)
					{
						valleyVal = smoothedData[k];
					}
				}
				double lidHeight = Math.Min(leftH, rightH);
				double absoluteDrop = lidHeight - valleyVal;
				if (absoluteDrop < lidHeight * minRelativeDepth)
				{
					continue;
				}
				int startScan;
				int endScan;
				if (leftH < rightH)
				{
					startScan = leftPeakIdx;
					endScan = rightPeakIdx;
					for (int k = leftPeakIdx + 1; k <= rightPeakIdx; k++)
					{
						if (smoothedData[k] > lidHeight)
						{
							endScan = k;
							break;
						}
					}
				}
				else
				{
					endScan = rightPeakIdx;
					startScan = leftPeakIdx;
					for (int k = rightPeakIdx - 1; k >= leftPeakIdx; k--)
					{
						if (smoothedData[k] > lidHeight)
						{
							startScan = k;
							break;
						}
					}
				}
				double areaSlice = 0.0;
				for (int k = startScan; k < endScan; k++)
				{
					double diff = lidHeight - smoothedData[k];
					if (diff > 0.0)
					{
						areaSlice += diff;
					}
				}
				if (areaSlice > 0.0)
				{
					result.Add(new DentInfo
					{
						StartIndex = startScan,
						EndIndex = endScan,
						Area = areaSlice,
						LidHeight = lidHeight
					});
				}
			}
			return result;
		}

		private double[] ApplyGaussianSmoothing(double[] data, double sigma)
		{
			int kernelRadius = (int)Math.Ceiling(sigma * 4.0);
			int kernelSize = kernelRadius * 2 + 1;
			double[] kernel = new double[kernelSize];
			double sum = 0.0;
			for (int i = 0; i < kernelSize; i++)
			{
				double x = i - kernelRadius;
				kernel[i] = Math.Exp(-(x * x) / (2.0 * sigma * sigma));
				sum += kernel[i];
			}
			for (int i = 0; i < kernelSize; i++)
			{
				kernel[i] /= sum;
			}
			double[] result = new double[data.Length];
			for (int i = 0; i < data.Length; i++)
			{
				double val = 0.0;
				for (int j = 0; j < kernelSize; j++)
				{
					int dataIdx = i + (j - kernelRadius);
					if (dataIdx < 0)
					{
						dataIdx = 0;
					}
					if (dataIdx >= data.Length)
					{
						dataIdx = data.Length - 1;
					}
					val += data[dataIdx] * kernel[j];
				}
				result[i] = val;
			}
			return result;
		}

		private List<int> FindPeaks(double[] data, double threshold)
		{
			List<int> peaks = new List<int>();
			for (int i = 1; i < data.Length - 1; i++)
			{
				if (data[i] > data[i - 1] && data[i] > data[i + 1] && data[i] > threshold)
				{
					peaks.Add(i);
				}
			}
			return peaks;
		}
	}
}
