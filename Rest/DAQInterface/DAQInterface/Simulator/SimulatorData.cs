using System;

namespace DAQInterface.Simulator
{
	public class SimulatorData : DAQData
	{
		public readonly int LeadBufferSize;

		public int NumSamples;

		public DateTime Time;

		public short[][] Leads = new short[12][];

		public SimulatorData(int bufferSize)
		{
			LeadBufferSize = bufferSize;
			for (int i = 0; i < 12; i++)
			{
				Leads[i] = new short[bufferSize];
			}
		}
	}
}
