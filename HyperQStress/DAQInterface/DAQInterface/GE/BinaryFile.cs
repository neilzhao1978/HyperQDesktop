using System;
using System.IO;
using System.Text;

namespace DAQInterface.GE
{
	internal class BinaryFile
	{
		private const int NUMBER_OF_LEADS = 8;

		private static readonly float[] FILTER_COEFFICIENT = new float[17]
		{
			-2.2737368E-13f, -0.006777514f, 0f, 0.039457776f, 0f, -0.1426581f, 1.8189894E-12f, 0.60983634f, 1f, 0.60983634f,
			1.8189894E-12f, -0.1426581f, 0f, 0.039457776f, 0f, -0.006777514f, -2.2737368E-13f
		};

		private const int INTERPOLATION_FACTOR = 2;

		private const int HALF_NUMBER_OF_SAMPLES = 4;

		private const int SUPPORTED_SAMPLE_RATE = 500;

		private const int SUPPERTED_NUMBER_OF_CHANNELS = 13;

		private const int NUMBER_OF_SAMPLES_TO_DELETE = 500;

		public static float[][] ReadFile(string filename)
		{
			if (File.Exists(filename))
			{
				float[][] leads;
				using (BinaryReader reader = new BinaryReader(new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
				{
					short version = reader.ReadInt16();
					reader.ReadInt32();
					int numberOfChannels = reader.ReadInt16();
					int sampleRate = reader.ReadInt16();
					new string(reader.ReadChars(75));
					if (sampleRate != 500 || numberOfChannels != 13)
					{
						throw new Exception("Unsupported data file");
					}
					reader.BaseStream.Seek(85L, SeekOrigin.Begin);
					if (version == 2)
					{
						new string(reader.ReadChars(30));
					}
					if (version == 3 || version == 4)
					{
						reader.ReadInt16();
						new string(reader.ReadChars(28));
					}
					long duration = (reader.BaseStream.Length - 115) / sampleRate / numberOfChannels / 2;
					short[][] samples = new short[numberOfChannels][];
					leads = new float[8][];
					for (int l = 0; l < numberOfChannels; l++)
					{
						samples[l] = new short[duration * sampleRate];
					}
					for (int k = 0; k < 8; k++)
					{
						leads[k] = new float[duration * sampleRate];
					}
					for (int j = 0; j < duration; j++)
					{
						for (int c = 0; c < numberOfChannels; c++)
						{
							for (int s2 = 0; s2 < sampleRate; s2++)
							{
								samples[c][sampleRate * j + s2] = reader.ReadInt16();
							}
						}
						for (int s = 0; s < sampleRate; s++)
						{
							float r = 0f;
							float m = samples[0][sampleRate * j + s];
							float f = samples[1][sampleRate * j + s];
							float c2 = samples[2][sampleRate * j + s];
							float c3 = samples[3][sampleRate * j + s];
							float c4 = samples[4][sampleRate * j + s];
							float c5 = samples[5][sampleRate * j + s];
							float c6 = samples[6][sampleRate * j + s];
							float c7 = samples[7][sampleRate * j + s];
							leads[0][sampleRate * j + s] = (m - r) / 200f * 1000f;
							leads[1][sampleRate * j + s] = (f - r) / 200f * 1000f;
							leads[2][sampleRate * j + s] = (c2 - (m + f + r) / 3f) / 200f * 1000f;
							leads[3][sampleRate * j + s] = (c3 - (m + f + r) / 3f) / 200f * 1000f;
							leads[4][sampleRate * j + s] = (c4 - (m + f + r) / 3f) / 200f * 1000f;
							leads[5][sampleRate * j + s] = (c5 - (m + f + r) / 3f) / 200f * 1000f;
							leads[6][sampleRate * j + s] = (c6 - (m + f + r) / 3f) / 200f * 1000f;
							leads[7][sampleRate * j + s] = (c7 - (m + f + r) / 3f) / 200f * 1000f;
						}
					}
				}
				for (int lead2 = 0; lead2 < leads.Length; lead2++)
				{
					for (int i = 0; i < 500; i++)
					{
						leads[lead2][i] = 0f;
					}
				}
				float[][] output = new float[leads.Length][];
				for (int lead = 0; lead < leads.Length; lead++)
				{
					output[lead] = leads[lead];
					output[lead] = InterpolateInt(leads[lead], FILTER_COEFFICIENT, 4, 2);
				}
				return output;
			}
			return null;
		}

		private static void WriteFile(float[][] data, int sampleCount, string filename)
		{
			StringBuilder output = new StringBuilder();
			for (int i = 0; i < data.Length; i++)
			{
				for (int j = 0; j < sampleCount; j++)
				{
					output.Append(data[i][j] + ",");
				}
				output.AppendLine();
			}
			File.WriteAllLines(filename, new string[1] { output.ToString() });
		}

		public static float[][] BasicInterpolate(float[][] indata)
		{
			float[][] output = new float[indata.Length][];
			for (int j = 0; j < indata.Length; j++)
			{
				output[j] = new float[indata[j].Length * 2];
			}
			for (int leadIndex = 0; leadIndex < indata.Length; leadIndex++)
			{
				int k = 0;
				for (int i = 0; i < indata[leadIndex].Length; i++)
				{
					output[leadIndex][k] = indata[leadIndex][i];
					if (i < indata.Length - 1)
					{
						output[leadIndex][k + 1] = (indata[leadIndex][i] + indata[leadIndex][i + 1]) / 2f;
					}
					else
					{
						output[leadIndex][k + 1] = indata[leadIndex][i];
					}
					k += 2;
				}
			}
			return output;
		}

		public static double[] Interpolate(double[] inData, double[] coefficient, int half_samples, int factor)
		{
			double[] output = new double[inData.Length * 2];
			for (int m = 0; m < inData.Length; m++)
			{
				output[2 * m] = inData[m];
				output[2 * m + 1] = 0.0;
			}
			double[] od = new double[2 * half_samples * factor];
			for (int l = 0; l < od.Length; l++)
			{
				od[l] = ((l % 2 == 0) ? (2.0 * inData[0] - inData[2 * half_samples - l / 2]) : 0.0);
			}
			double[] initialConditions = new double[coefficient.Length - 1];
			od = FilterFIR(od, coefficient, initialConditions, out var finalConditions1);
			output = FilterFIR(output, coefficient, finalConditions1, out var finalConditions2);
			for (int k = 0; k < (inData.Length - half_samples) * factor - 1; k++)
			{
				output[k] = output[half_samples * factor + k];
			}
			for (int j = 0; j < od.Length; j++)
			{
				od[j] = ((j % 2 == 0) ? (2.0 * inData[inData.Length - 1] - inData[inData.Length - j / 2 - 2]) : 0.0);
			}
			od = FilterFIR(od, coefficient, finalConditions2, out var _);
			for (int i = 0; i < half_samples * factor; i++)
			{
				output[inData.Length * factor - half_samples * factor + i] = od[i];
			}
			return output;
		}

		public static double[] FilterFIR(double[] inData, double[] coefficient, double[] initialConditions, out double[] finalConditions)
		{
			double[] output = new double[inData.Length];
			finalConditions = new double[coefficient.Length];
			int fullLength = inData.Length + 2 * (coefficient.Length - 1);
			double[] temp = new double[fullLength];
			double[] tail = new double[fullLength];
			int i = 0;
			for (int k2 = coefficient.Length - 1; k2 < coefficient.Length + inData.Length - 1; k2++)
			{
				temp[k2] = inData[i];
				i++;
			}
			for (int n = 0; n < coefficient.Length - 1; n++)
			{
				temp[n] = 0.0;
				temp[n + inData.Length + coefficient.Length - 1] = 0.0;
			}
			i = 0;
			for (int m = 0; m < coefficient.Length - 1; m++)
			{
				tail[m] = initialConditions[i];
				i++;
			}
			for (int l = coefficient.Length - 1; l < fullLength; l++)
			{
				tail[l] = 0.0;
			}
			for (int k = 0; k < inData.Length; k++)
			{
				double d2 = 0.0;
				for (int u = 0; u < coefficient.Length; u++)
				{
					d2 += coefficient[u] * temp[k + u];
				}
				output[k] = d2 + tail[k];
			}
			for (int j = 0; j < coefficient.Length - 1; j++)
			{
				double d = 0.0;
				for (int w = 0; w < coefficient.Length; w++)
				{
					d += coefficient[w] * temp[j + w + inData.Length];
				}
				finalConditions[j] = d;
			}
			return output;
		}

		public static float[] InterpolateInt(float[] inData, float[] coefficient, int half_samples, int factor)
		{
			float[] output = new float[inData.Length * 2];
			for (int n = 0; n < inData.Length; n++)
			{
				output[2 * n] = inData[n];
				output[2 * n + 1] = 0f;
			}
			float[] od = new float[2 * half_samples * factor];
			for (int m = 0; m < od.Length; m++)
			{
				od[m] = ((m % 2 == 0) ? (2f * inData[0] - inData[2 * half_samples - m / 2]) : 0f);
			}
			float[] initialConditions = new float[coefficient.Length - 1];
			od = FilterFIRF(od, coefficient, initialConditions, out var finalConditions1);
			output = FilterFIRF(output, coefficient, finalConditions1, out var finalConditions2);
			for (int l = 0; l < (inData.Length - half_samples) * factor - 1; l++)
			{
				output[l] = output[half_samples * factor + l];
			}
			for (int k = 0; k < od.Length; k++)
			{
				od[k] = ((k % 2 == 0) ? (2f * inData[inData.Length - 1] - inData[inData.Length - k / 2 - 2]) : 0f);
			}
			od = FilterFIRF(od, coefficient, finalConditions2, out var _);
			for (int j = 0; j < half_samples * factor; j++)
			{
				output[inData.Length * factor - half_samples * factor + j] = od[j];
			}
			for (int i = 0; i < output.Length; i++)
			{
				output[i] = (float)Math.Round((decimal)output[i], MidpointRounding.AwayFromZero);
			}
			return output;
		}

		public static float[] InterpolateF(float[] inData, float[] coefficient, int half_samples, int factor)
		{
			float[] output = new float[inData.Length * 2];
			for (int m = 0; m < inData.Length; m++)
			{
				output[2 * m] = inData[m];
				output[2 * m + 1] = 0f;
			}
			float[] od = new float[2 * half_samples * factor];
			for (int l = 0; l < od.Length; l++)
			{
				od[l] = ((l % 2 == 0) ? (2f * inData[0] - inData[2 * half_samples - l / 2]) : 0f);
			}
			float[] initialConditions = new float[coefficient.Length - 1];
			od = FilterFIRF(od, coefficient, initialConditions, out var finalConditions1);
			output = FilterFIRF(output, coefficient, finalConditions1, out var finalConditions2);
			for (int k = 0; k < (inData.Length - half_samples) * factor - 1; k++)
			{
				output[k] = output[half_samples * factor + k];
			}
			for (int j = 0; j < od.Length; j++)
			{
				od[j] = ((j % 2 == 0) ? (2f * inData[inData.Length - 1] - inData[inData.Length - j / 2 - 2]) : 0f);
			}
			od = FilterFIRF(od, coefficient, finalConditions2, out var _);
			for (int i = 0; i < half_samples * factor; i++)
			{
				output[inData.Length * factor - half_samples * factor + i] = od[i];
			}
			return output;
		}

		public static float[] FilterFIRF(float[] inData, float[] coefficient, float[] initialConditions, out float[] finalConditions)
		{
			float[] output = new float[inData.Length];
			finalConditions = new float[coefficient.Length];
			int fullLength = inData.Length + 2 * (coefficient.Length - 1);
			float[] temp = new float[fullLength];
			float[] tail = new float[fullLength];
			int i = 0;
			for (int k2 = coefficient.Length - 1; k2 < coefficient.Length + inData.Length - 1; k2++)
			{
				temp[k2] = inData[i];
				i++;
			}
			for (int n = 0; n < coefficient.Length - 1; n++)
			{
				temp[n] = 0f;
				temp[n + inData.Length + coefficient.Length - 1] = 0f;
			}
			i = 0;
			for (int m = 0; m < coefficient.Length - 1; m++)
			{
				tail[m] = initialConditions[i];
				i++;
			}
			for (int l = coefficient.Length - 1; l < fullLength; l++)
			{
				tail[l] = 0f;
			}
			for (int k = 0; k < inData.Length; k++)
			{
				float d2 = 0f;
				for (int u = 0; u < coefficient.Length; u++)
				{
					d2 += coefficient[u] * temp[k + u];
				}
				output[k] = d2 + tail[k];
			}
			for (int j = 0; j < coefficient.Length - 1; j++)
			{
				float d = 0f;
				for (int w = 0; w < coefficient.Length; w++)
				{
					d += coefficient[w] * temp[j + w + inData.Length];
				}
				finalConditions[j] = d;
			}
			return output;
		}
	}
}
