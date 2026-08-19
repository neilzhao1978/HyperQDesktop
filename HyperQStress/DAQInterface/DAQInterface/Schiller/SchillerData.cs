using System;

namespace DAQInterface.Schiller
{
	public class SchillerData : DAQData
	{
		public readonly int _leadBufferSize;

		private int _numSamples;

		private DateTime _time;

		private static int LEAD_SIZE = 8;

		private short[][] _leads = new short[LEAD_SIZE][];

		public int LeadBufferSize => _leadBufferSize;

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

		public short[][] Leads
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

		public SchillerData(int bufferSize)
		{
			_leadBufferSize = bufferSize;
			for (int i = 0; i < LEAD_SIZE; i++)
			{
				_leads[i] = new short[bufferSize];
			}
		}
	}
}
