using System;
using BSPAccess;

namespace DAQInterface.HAD
{
	internal class HADData : DAQData
	{
		private DateTime _timeOfAcquisition;

		private int _numberOfSamples;

		private int[,] _ecg;

		public SampleStatus[] _status;

		public DateTime TimeOfAcquisition
		{
			get
			{
				return _timeOfAcquisition;
			}
			set
			{
				_timeOfAcquisition = value;
			}
		}

		public int NumberOfSamples
		{
			get
			{
				return _numberOfSamples;
			}
			set
			{
				_numberOfSamples = value;
			}
		}

		public int[,] Ecg => _ecg;

		public SampleStatus[] Status => _status;

		public HADData(int numberOfSamples)
		{
			_ecg = new int[8, numberOfSamples];
			_status = new SampleStatus[numberOfSamples];
		}
	}
}
