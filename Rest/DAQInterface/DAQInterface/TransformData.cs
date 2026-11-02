using System;
using AlgorithmInterface;
using CommonUtils;

namespace DAQInterface
{
	public abstract class TransformData
	{
		public class InvalidDataArray : Exception
		{
		}

		public class InvalidTypeForConversion : Exception
		{
		}

		public abstract void Convert(DAQData inData, ref ECGData outData);

		public abstract void Convert(float[] inData, int NumSamples, ECGSettings.Leads[] activeLeads, ref ECGData outData);
	}
}
