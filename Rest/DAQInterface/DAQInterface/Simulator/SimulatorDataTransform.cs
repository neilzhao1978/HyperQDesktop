using System;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using CommonUtils;

namespace DAQInterface.Simulator
{
	public class SimulatorDataTransform : TransformData
	{
		public override void Convert(DAQData inData, ref ECGData outData)
		{
			if (inData is SimulatorData)
			{
				Convert((SimulatorData)inData, ref outData);
				return;
			}
			throw new InvalidTypeForConversion();
		}

		private unsafe void Convert(SimulatorData inData, ref ECGData outData)
		{
			float* data = outData.GetLead(0);
			for (int i = 0; i < DatFile.LEADS_NUM; i++)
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
				for (int j = 0; j < inData.NumSamples; j++)
				{
					data[j] = inData.Leads[i][j];
				}
			}
			outData.SetNumSamples(inData.NumSamples);
			outData.SetTimeTag(inData.Time);
		}

		public unsafe override void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData)
		{
			for (ECGSettings.Leads lead = ECGSettings.Leads.firstLead; lead < ECGSettings.Leads.MaxLead; lead++)
			{
				int leadIndex = Array.IndexOf(activeLeads, lead);
				if (leadIndex == -1)
				{
					throw new InvalidDataArray();
				}
				Marshal.Copy(inData, leadIndex * NumSamples, (IntPtr)outData.GetLead((int)lead), NumSamples);
				outData.SetNumSamples(NumSamples);
			}
		}
	}
}
