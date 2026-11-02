using System;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using BSPAccess;
using CommonUtils;

namespace DAQInterface.HAD
{
	internal class HADDataTransform : TransformData
	{
		private readonly float _saturation;

		private readonly float _saturationThreshold;

		private readonly ECGSettings.Leads[] _namesOfChannels = new ECGSettings.Leads[8]
		{
			ECGSettings.Leads.firstLead,
			ECGSettings.Leads.leadII,
			ECGSettings.Leads.leadV1,
			ECGSettings.Leads.leadV2,
			ECGSettings.Leads.leadV3,
			ECGSettings.Leads.leadV4,
			ECGSettings.Leads.leadV5,
			ECGSettings.Leads.leadV6
		};

		private readonly ECGSettings.Leads[] _computedLeads = new ECGSettings.Leads[4]
		{
			ECGSettings.Leads.leadIII,
			ECGSettings.Leads.leadAVR,
			ECGSettings.Leads.leadAVL,
			ECGSettings.Leads.leadAVF
		};

		public HADDataTransform(int resolutionInBits)
		{
			_saturation = (1 << resolutionInBits - 1) - 1;
			_saturationThreshold = 0.99f * _saturation;
		}

		public unsafe override void Convert(DAQData inData, ref ECGData outData)
		{
			if (!(inData is HADData hadData))
			{
				throw new InvalidTypeForConversion();
			}
			if (hadData.NumberOfSamples > outData.GetLeadSize())
			{
				throw new InvalidDataArray();
			}
			for (int i = 0; i < _namesOfChannels.Length; i++)
			{
				ECGSettings.Leads nameOfLead2 = _namesOfChannels[i];
				float* targetLead2 = outData.GetLead((int)nameOfLead2);
				for (int l = 0; l < hadData.NumberOfSamples; l++)
				{
					targetLead2[l] = hadData.Ecg[i, l];
				}
			}
			float* leadI = outData.GetLead(0);
			float* leadII = outData.GetLead(1);
			ECGSettings.Leads[] computedLeads = _computedLeads;
			foreach (ECGSettings.Leads nameOfLead in computedLeads)
			{
				float* targetLead = outData.GetLead((int)nameOfLead);
				for (int k = 0; k < hadData.NumberOfSamples; k++)
				{
					targetLead[k] = ComputeLead(nameOfLead, leadI[k], leadII[k]);
				}
			}
			bool* pacemakerIndicator = outData.GetPacemakerIndicator();
			for (int j = 0; j < hadData.NumberOfSamples; j++)
			{
				pacemakerIndicator[j] = hadData.Status[j] == SampleStatus.Pacemaker;
			}
			outData.SetNumSamples(hadData.NumberOfSamples);
			outData.SetTimeTag(hadData.TimeOfAcquisition);
		}

		public unsafe override void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData)
		{
			if (activeLeads.Length != _namesOfChannels.Length)
			{
				throw new InvalidDataArray();
			}
			for (int j = 0; j < activeLeads.Length; j++)
			{
				if (activeLeads[j] != _namesOfChannels[j])
				{
					throw new InvalidDataArray();
				}
			}
			for (int i = 0; i < activeLeads.Length; i++)
			{
				int offset = i * NumSamples;
				ECGSettings.Leads nameOfLead2 = activeLeads[i];
				float* targetLead2 = outData.GetLead((int)nameOfLead2);
				Marshal.Copy(inData, offset, (IntPtr)targetLead2, NumSamples);
			}
			float* leadI = outData.GetLead(0);
			float* leadII = outData.GetLead(1);
			ECGSettings.Leads[] computedLeads = _computedLeads;
			foreach (ECGSettings.Leads nameOfLead in computedLeads)
			{
				float* targetLead = outData.GetLead((int)nameOfLead);
				for (int k = 0; k < NumSamples; k++)
				{
					targetLead[k] = ComputeLead(nameOfLead, leadI[k], leadII[k]);
				}
			}
			outData.SetNumSamples(NumSamples);
		}

		private float ComputeLead(ECGSettings.Leads lead, float leadI, float leadII)
		{
			if (Math.Abs(leadI) >= _saturationThreshold || Math.Abs(leadII) >= _saturationThreshold)
			{
				return _saturation;
			}
			switch (lead)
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
