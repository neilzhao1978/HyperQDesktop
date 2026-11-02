using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using CommonUtils;

namespace DAQInterface.Norav
{
	internal class NoravDataTransform : TransformData, IDisposable
	{
		private static readonly float SATURATION = 32767f;

		private static readonly float _saturationLimit = 0.99f * SATURATION;

		private NoravFileWriter _writer;

		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		public unsafe override void Convert(DAQData inData, ref ECGData outData)
		{
			if (!(inData is NoravData noravData))
			{
				throw new InvalidTypeForConversion();
			}
			if (noravData.NumberOfSamples > outData.GetLeadSize())
			{
				throw new InvalidDataArray();
			}
			ECGSettings.Leads[] physicalLeads = Driver.PhysicalLeads;
			foreach (ECGSettings.Leads n in physicalLeads)
			{
				int i = Driver.GetChannelIndex(n);
				float* outLead2 = outData.GetLead((int)n);
				for (int l = 0; l < noravData.NumberOfSamples; l++)
				{
					outLead2[l] = noravData.Data[i, l];
				}
			}
			int channelI = Driver.GetChannelIndex(ECGSettings.Leads.firstLead);
			int channelII = Driver.GetChannelIndex(ECGSettings.Leads.leadII);
			ECGSettings.Leads[] computedLeads = Driver.ComputedLeads;
			foreach (ECGSettings.Leads m in computedLeads)
			{
				float* outLead = outData.GetLead((int)m);
				for (int k = 0; k < noravData.NumberOfSamples; k++)
				{
					int leadI = noravData.Data[channelI, k];
					int leadII = noravData.Data[channelII, k];
					outLead[k] = ComputeLead(m, leadI, leadII);
				}
			}
			bool* pacemakerIndicator = outData.GetPacemakerIndicator();
			for (int j = 0; j < noravData.NumberOfSamples; j++)
			{
				bool isPacemakerActive = (noravData.Data[13, j] & 0x40) == 0;
				pacemakerIndicator[j] = isPacemakerActive;
			}
			outData.SetNumSamples(noravData.NumberOfSamples);
			outData.SetTimeTag(noravData.TimeOfAcquisition);
		}

		public unsafe override void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData)
		{
			ECGSettings.Leads[] physicalLeads = Driver.PhysicalLeads;
			foreach (ECGSettings.Leads l in physicalLeads)
			{
				int index = Array.IndexOf(activeLeads, l);
				if (index == -1)
				{
					throw new InvalidDataArray();
				}
			}
			int inOffset = 0;
			foreach (ECGSettings.Leads k in activeLeads)
			{
				float* outLead2 = outData.GetLead((int)k);
				Marshal.Copy(inData, inOffset, (IntPtr)outLead2, NumSamples);
				inOffset += NumSamples;
			}
			float* leadI = outData.GetLead(0);
			float* leadII = outData.GetLead(1);
			ECGSettings.Leads[] computedLeads = Driver.ComputedLeads;
			foreach (ECGSettings.Leads j in computedLeads)
			{
				float* outLead = outData.GetLead((int)j);
				for (int i = 0; i < NumSamples; i++)
				{
					outLead[i] = ComputeLead(j, leadI[i], leadII[i]);
				}
			}
			outData.SetNumSamples(NumSamples);
		}

		private static float ComputeLead(ECGSettings.Leads targetLead, float leadI, float leadII)
		{
			if (Math.Abs(leadI) >= _saturationLimit || Math.Abs(leadII) >= _saturationLimit)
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

		[Conditional("SAVE_TRANSFORMED_DATA")]
		private void StartWriter()
		{
			_writer = new NoravFileWriter();
			_writer.Start();
		}

		[Conditional("SAVE_TRANSFORMED_DATA")]
		private void Write(NoravData data)
		{
			_writer.Write(data);
		}

		[Conditional("SAVE_TRANSFORMED_DATA")]
		private void StopWriter()
		{
			_writer.Stop();
			_writer = null;
		}
	}
}
