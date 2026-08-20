using System;

namespace DAQInterface.Mortara
{
	public class MortaraData : DAQData
	{
		public readonly int LeadBufferSize;

		public int[] leadI;

		public int[] leadII;

		public int[] leadV1;

		public int[] leadV2;

		public int[] leadV3;

		public int[] leadV4;

		public int[] leadV5;

		public int[] leadV6;

		public short[] leadFail;

		public short _electrodeFail;

		public byte _RFByte;

		public byte _Pwr0;

		public byte _Pwr1;

		public DateTime _timeTag;

		public int _numSamples;

		public MortaraData(int bufferSize)
		{
			LeadBufferSize = bufferSize;
			leadI = new int[bufferSize];
			leadII = new int[bufferSize];
			leadV1 = new int[bufferSize];
			leadV2 = new int[bufferSize];
			leadV3 = new int[bufferSize];
			leadV4 = new int[bufferSize];
			leadV5 = new int[bufferSize];
			leadV6 = new int[bufferSize];
			leadFail = new short[bufferSize];
			_electrodeFail = 0;
		}
	}
}
