using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace DAQInterface.Beecardia
{
	internal class JsonFile
	{
		public class JsonData
		{
			public JsonHeader header;

			public float[][] ecg;

			public JsonFooter footer;
		}

		public class JsonHeader
		{
			public string recordId { get; set; }

			public string deviceClass { get; set; }

			public int samplingRate { get; set; }

			public int electrodesPosition { get; set; }

			public int unitsPerMv { get; set; }
		}

		public class JsonFooter
		{
			public int numberOfLeads { get; set; }

			public int numberOfSamples { get; set; }
		}

		private const int NUMBER_OF_LEADS = 8;

		private static readonly float[] FILTER_COEFFICIENT = new float[17]
		{
			-2.2737368E-13f, -0.006777514f, 0f, 0.039457776f, 0f, -0.1426581f, 1.8189894E-12f, 0.60983634f, 1f, 0.60983634f,
			1.8189894E-12f, -0.1426581f, 0f, 0.039457776f, 0f, -0.006777514f, -2.2737368E-13f
		};

		private const int INTERPOLATION_FACTOR = 2;

		private const int HALF_NUMBER_OF_SAMPLES = 4;

		private const int GE_SAMPLE_RATE = 500;

		private const int SUPPERTED_NUMBER_OF_CHANNELS = 12;

		private const int NUMBER_OF_SAMPLES_TO_DELETE = 500;

		private const int STANDARD_12_LEADS = 5;

		private const int EASI = 2;

		private const int MASON_LIKAR = 1;

		public static float[][] ReadFile(string filename)
		{
			if (File.Exists(filename))
			{
				using (StreamReader reader = new StreamReader(new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
				{
					JsonData allData = JsonConvert.DeserializeObject<JsonData>(reader.ReadToEnd());
					bool isSixLeads = false;
					int numberOfChannels = allData.footer.numberOfLeads;
					_ = allData.header.samplingRate;
					long numberOfSamples = allData.footer.numberOfSamples;
					int electrodesPlacement = allData.header.electrodesPosition;
					_ = new short[numberOfChannels][];
					float[][] leads = new float[8][];
					if (numberOfChannels == 3 && electrodesPlacement == 1)
					{
						try
						{
							string deviceSecondString = allData.header.deviceClass.Split(' ')[1];
							isSixLeads = ((deviceSecondString[0] == 'V' || deviceSecondString[0] == 'v') ? true : false);
						}
						catch
						{
							isSixLeads = false;
						}
					}
					for (int i = 0; i < 8; i++)
					{
						leads[i] = new float[numberOfSamples];
					}
					for (int s = 0; s < numberOfSamples; s++)
					{
						if (numberOfChannels == 3 && electrodesPlacement == 2)
						{
							leads[0][s] = 0.026f * allData.ecg[s][1] + -0.174f * allData.ecg[s][2] + 0.701f * allData.ecg[s][0];
							leads[1][s] = -0.002f * allData.ecg[s][1] + 1.098f * allData.ecg[s][2] + -0.763f * allData.ecg[s][0];
							leads[2][s] = 0.641f * allData.ecg[s][1] + -0.391f * allData.ecg[s][2] + 0.08f * allData.ecg[s][0];
							leads[3][s] = 1.229f * allData.ecg[s][1] + -1.05f * allData.ecg[s][2] + 1.021f * allData.ecg[s][0];
							leads[4][s] = 0.947f * allData.ecg[s][1] + -0.539f * allData.ecg[s][2] + 0.987f * allData.ecg[s][0];
							leads[5][s] = 0.525f * allData.ecg[s][1] + 0.004f * allData.ecg[s][2] + 0.841f * allData.ecg[s][0];
							leads[6][s] = 0.179f * allData.ecg[s][1] + 0.278f * allData.ecg[s][2] + 0.63f * allData.ecg[s][0];
							leads[7][s] = -0.043f * allData.ecg[s][1] + 0.431f * allData.ecg[s][2] + 0.213f * allData.ecg[s][0];
						}
						else if (numberOfChannels == 3 && electrodesPlacement == 1 && !isSixLeads)
						{
							leads[0][s] = allData.ecg[s][0];
							leads[1][s] = allData.ecg[s][1];
							leads[2][s] = allData.ecg[s][2];
							leads[3][s] = allData.ecg[s][2];
							leads[4][s] = allData.ecg[s][2];
							leads[5][s] = allData.ecg[s][2];
							leads[6][s] = allData.ecg[s][2];
							leads[7][s] = allData.ecg[s][2];
						}
						else if (allData.footer.numberOfLeads == 3 && electrodesPlacement == 1 && isSixLeads)
						{
							leads[0][s] = allData.ecg[s][0];
							leads[1][s] = allData.ecg[s][1];
							leads[2][s] = allData.ecg[s][1];
							leads[3][s] = allData.ecg[s][1];
							leads[4][s] = allData.ecg[s][1];
							leads[5][s] = allData.ecg[s][1];
							leads[6][s] = allData.ecg[s][1];
							leads[7][s] = allData.ecg[s][1];
						}
						else
						{
							if (allData.footer.numberOfLeads != 8 || electrodesPlacement != 5)
							{
								return null;
							}
							leads[0][s] = allData.ecg[s][0];
							leads[1][s] = allData.ecg[s][1];
							leads[2][s] = allData.ecg[s][2];
							leads[3][s] = allData.ecg[s][3];
							leads[4][s] = allData.ecg[s][4];
							leads[5][s] = allData.ecg[s][5];
							leads[6][s] = allData.ecg[s][6];
							leads[7][s] = allData.ecg[s][7];
						}
					}
					float[][] output = new float[leads.Length][];
					for (int lead = 0; lead < leads.Length; lead++)
					{
						if (allData.header.samplingRate == 500)
						{
							output[lead] = InterpolateInt(leads[lead], FILTER_COEFFICIENT, 4, 2);
						}
						else
						{
							output[lead] = leads[lead];
						}
					}
					return output;
				}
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
