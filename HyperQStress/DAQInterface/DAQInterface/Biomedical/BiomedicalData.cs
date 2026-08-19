using System;

namespace DAQInterface.Biomedical
{
	internal class BiomedicalData : DAQData
	{
		private int _leadBufferSize;

		private static int LEAD_SIZE = 8;

		private float[][] _leads = new float[LEAD_SIZE][];

		private int _numSamples;

		private DateTime _time;

		public float[][] Leads
		{
			get
			{
				return _leads;
			}
			set
			{
				_leads = value;
			}
		}

		public int NumSamples
		{
			get
			{
				return _numSamples;
			}
			set
			{
				_numSamples = value;
			}
		}

		public DateTime Time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
			}
		}

		public BiomedicalData(int bufferSize)
		{
			ResetData(bufferSize);
		}

		public void ResetData(int bufferSize)
		{
			_leadBufferSize = bufferSize;
			for (int i = 0; i < LEAD_SIZE; i++)
			{
				_leads[i] = new float[bufferSize];
			}
		}
	}
}
