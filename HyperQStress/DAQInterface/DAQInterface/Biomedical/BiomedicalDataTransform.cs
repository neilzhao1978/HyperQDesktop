using System;
using AlgorithmInterface;
using CommonUtils;

namespace DAQInterface.Biomedical
{
	internal class BiomedicalDataTransform : TransformData
	{
		public static int LEADS_NUM = 12;

		private static readonly float SATURATION = 32767f;

		private static readonly float SATURATION_LIMIT = 0.99f * SATURATION;

		public override void Convert(DAQData inData, ref ECGData outData)
		{
			if (inData is BiomedicalData)
			{
				Convert((BiomedicalData)inData, ref outData);
				return;
			}
			throw new InvalidTypeForConversion();
		}

		private unsafe void Convert(BiomedicalData inData, ref ECGData outData)
		{
			float* data = outData.GetLead(0);
			for (int i = 0; i < LEADS_NUM; i++)
			{
				switch (i)
				{
				case 0:
					data = outData.GetLead(0);
					break;
				case 1:
					data = outData.GetLead(1);
					break;
				case 2:
					data = outData.GetLead(2);
					break;
				case 3:
					data = outData.GetLead(3);
					break;
				case 4:
					data = outData.GetLead(4);
					break;
				case 5:
					data = outData.GetLead(5);
					break;
				case 6:
					data = outData.GetLead(6);
					break;
				case 7:
					data = outData.GetLead(7);
					break;
				case 8:
					data = outData.GetLead(8);
					break;
				case 9:
					data = outData.GetLead(9);
					break;
				case 10:
					data = outData.GetLead(10);
					break;
				case 11:
					data = outData.GetLead(11);
					break;
				}
				for (int k = 0; k < inData.NumSamples; k++)
				{
					if (i >= 2 && i <= 5)
					{
						switch (i)
						{
						case 2:
							data[k] = ComputeLead(ECGSettings.Leads.leadIII, inData.Leads[0][k], inData.Leads[1][k]);
							break;
						case 3:
							data[k] = ComputeLead(ECGSettings.Leads.leadAVR, inData.Leads[0][k], inData.Leads[1][k]);
							break;
						case 4:
							data[k] = ComputeLead(ECGSettings.Leads.leadAVL, inData.Leads[0][k], inData.Leads[1][k]);
							break;
						case 5:
							data[k] = ComputeLead(ECGSettings.Leads.leadAVF, inData.Leads[0][k], inData.Leads[1][k]);
							break;
						}
					}
					else if (i < 2)
					{
						data[k] = inData.Leads[i][k];
					}
					else
					{
						int lead = i - 4;
						data[k] = inData.Leads[lead][k];
					}
				}
			}
			bool* pacemakerIndicator = outData.GetPacemakerIndicator();
			for (int j = 0; j < inData.NumSamples; j++)
			{
				pacemakerIndicator[j] = false;
			}
			outData.SetNumSamples(inData.NumSamples);
			outData.SetTimeTag(inData.Time);
		}

		public override void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData)
		{
		}

		private static float ComputeLead(ECGSettings.Leads targetLead, float leadI, float leadII)
		{
			if (Math.Abs(leadI) >= SATURATION_LIMIT || Math.Abs(leadII) >= SATURATION_LIMIT)
			{
				return SATURATION;
			}
			switch (targetLead)
			{
			case ECGSettings.Leads.leadIII:
				return -1f * leadI + 1f * leadII;
			case ECGSettings.Leads.leadAVR:
				return -0.5f * leadI + -0.5f * leadII;
			case ECGSettings.Leads.leadAVL:
				return 1f * leadI + -0.5f * leadII;
			case ECGSettings.Leads.leadAVF:
				return -0.5f * leadI + 1f * leadII;
			default:
				return float.NaN;
			}
		}
	}
}
