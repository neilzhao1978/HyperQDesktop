using System;

namespace DAQInterface.Norav
{
	internal class NoravData : DAQData
	{
		public DateTime TimeOfAcquisition;

		public int NumberOfSamples;

		public short[,] Data;

		public NoravData(int daqBufferSize)
		{
			Data = new short[14, daqBufferSize];
		}
	}
}
