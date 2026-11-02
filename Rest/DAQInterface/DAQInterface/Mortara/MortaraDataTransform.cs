using System;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using CommonUtils;

namespace DAQInterface.Mortara
{
	public class MortaraDataTransform : TransformData
	{
		public static readonly int SATURATION = (int)Math.Pow(2.0, 21.0);

		private int _saturationLimit;

		private ECGSettings.Leads[] _neededLeads;

		public MortaraDataTransform()
		{
			_neededLeads = new ECGSettings.Leads[9]
			{
				ECGSettings.Leads.firstLead,
				ECGSettings.Leads.leadII,
				ECGSettings.Leads.leadIII,
				ECGSettings.Leads.leadV1,
				ECGSettings.Leads.leadV2,
				ECGSettings.Leads.leadV3,
				ECGSettings.Leads.leadV4,
				ECGSettings.Leads.leadV5,
				ECGSettings.Leads.leadV6
			};
			_saturationLimit = (int)(0.99 * (double)SATURATION);
		}

		public override void Convert(DAQData inData, ref ECGData outData)
		{
			if (inData is MortaraData)
			{
				Convert((MortaraData)inData, ref outData);
				return;
			}
			throw new InvalidTypeForConversion();
		}

		private unsafe void Convert(MortaraData inData, ref ECGData outData)
		{
			float* data1 = outData.GetLead(0);
			float* data2 = outData.GetLead(1);
			float* dataV1 = outData.GetLead(6);
			float* dataV2 = outData.GetLead(7);
			float* dataV3 = outData.GetLead(8);
			float* dataV4 = outData.GetLead(9);
			float* dataV5 = outData.GetLead(10);
			float* dataV6 = outData.GetLead(11);
			float* data3 = outData.GetLead(2);
			float* dataAvr = outData.GetLead(3);
			float* dataAvl = outData.GetLead(4);
			float* dataAvf = outData.GetLead(5);
			for (int i = 0; i < inData._numSamples; i++)
			{
				data1[i] = inData.leadI[i];
				data2[i] = inData.leadII[i];
				dataV1[i] = inData.leadV1[i];
				dataV2[i] = inData.leadV2[i];
				dataV3[i] = inData.leadV3[i];
				dataV4[i] = inData.leadV4[i];
				dataV5[i] = inData.leadV5[i];
				dataV6[i] = inData.leadV6[i];
				if (Math.Abs(inData.leadI[i]) < _saturationLimit || Math.Abs(inData.leadII[i]) < _saturationLimit)
				{
					data3[i] = inData.leadII[i] - inData.leadI[i];
					dataAvr[i] = (float)(inData.leadII[i] + inData.leadI[i]) * -0.5f;
					dataAvl[i] = (float)inData.leadI[i] - 0.5f * (float)inData.leadII[i];
					dataAvf[i] = (float)inData.leadII[i] - 0.5f * (float)inData.leadI[i];
				}
				else
				{
					data3[i] = SATURATION;
					dataAvr[i] = SATURATION;
					dataAvl[i] = SATURATION;
					dataAvf[i] = SATURATION;
				}
			}
			outData.SetTimeTag(inData._timeTag);
			outData.SetNumSamples(inData._numSamples);
		}

		public unsafe override void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData)
		{
			for (int j = 0; j < _neededLeads.Length; j++)
			{
				int leadIndex = Array.IndexOf(activeLeads, _neededLeads[j]);
				if (leadIndex == -1)
				{
					throw new InvalidDataArray();
				}
				Marshal.Copy(inData, leadIndex * NumSamples, (IntPtr)outData.GetLead((int)_neededLeads[j]), NumSamples);
				outData.SetNumSamples(NumSamples);
			}
			float* dataAvr = outData.GetLead(3);
			float* dataAvl = outData.GetLead(4);
			float* dataAvf = outData.GetLead(5);
			float* dataLead1 = outData.GetLead(0);
			float* dataLead2 = outData.GetLead(1);
			float* dataLead3 = outData.GetLead(2);
			for (int i = 0; i < NumSamples; i++)
			{
				if (Math.Abs(dataLead1[i]) < (float)_saturationLimit || Math.Abs(dataLead2[i]) < (float)_saturationLimit)
				{
					dataLead3[i] = dataLead2[i] - dataLead1[i];
					dataAvr[i] = (dataLead2[i] + dataLead1[i]) * 0.5f;
					dataAvl[i] = dataLead1[i] - dataLead2[i] * 0.5f;
					dataAvf[i] = dataLead2[i] - dataLead1[i] * 0.5f;
				}
				else
				{
					dataLead3[i] = SATURATION;
					dataAvr[i] = SATURATION;
					dataAvl[i] = SATURATION;
					dataAvf[i] = SATURATION;
				}
			}
		}
	}
}
