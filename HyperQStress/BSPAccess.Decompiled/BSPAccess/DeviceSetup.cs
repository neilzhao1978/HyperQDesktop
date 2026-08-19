using System.Runtime.InteropServices;

namespace BSPAccess
{
	public class DeviceSetup
	{
		public class SamplingRate
		{
			public static readonly SamplingRate OneKilohertz;

			public static readonly SamplingRate TwoKilohertz;

			private int _samplingRate;

			public static implicit operator int(SamplingRate samplingRate)
			{
				return samplingRate._samplingRate;
			}

			static SamplingRate()
			{
				OneKilohertz = new SamplingRate(1);
				TwoKilohertz = new SamplingRate(2);
			}

			private SamplingRate(int samplingRate)
			{
				_samplingRate = samplingRate;
			}
		}

		public class Resolution
		{
			public static readonly Resolution SixteenBits;

			public static readonly Resolution TwentyFourBits;

			private int _resolution;

			public static implicit operator int(Resolution resolution)
			{
				return resolution._resolution;
			}

			static Resolution()
			{
				SixteenBits = new Resolution(16);
				TwentyFourBits = new Resolution(24);
			}

			private Resolution(int resolution)
			{
				_resolution = resolution;
			}
		}

		public class Lead
		{
			public static readonly Lead L1;

			public static readonly Lead L2;

			public static readonly Lead V1;

			public static readonly Lead V2;

			public static readonly Lead V3;

			public static readonly Lead V4;

			public static readonly Lead V5;

			public static readonly Lead V6;

			private int _lead;

			public static implicit operator int(Lead lead)
			{
				return lead._lead;
			}

			static Lead()
			{
				L1 = new Lead(1);
				L2 = new Lead(2);
				V1 = new Lead(3);
				V2 = new Lead(4);
				V3 = new Lead(5);
				V4 = new Lead(6);
				V5 = new Lead(7);
				V6 = new Lead(8);
			}

			private Lead(int lead)
			{
				_lead = lead;
			}
		}

		private SamplingRate _samplingRate;

		private Resolution _resolution;

		private bool _isDigitalOutputActive;

		private bool _isAnalogOutputActive;

		private bool _isPacemakerDetectorActive;

		private bool _isLeadCheckActive;

		private Lead _syncLead;

		public Lead SyncLead => _syncLead;

		public bool IsLeadCheckActive
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return _isLeadCheckActive;
			}
		}

		public bool IsPacemakerDetectorActive
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return _isPacemakerDetectorActive;
			}
		}

		public bool IsAnalogOutputActive
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return _isAnalogOutputActive;
			}
		}

		public bool IsDigitalOutputActive
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return _isDigitalOutputActive;
			}
		}

		public Resolution DeviceResolution => _resolution;

		public SamplingRate DeviceSamplingRate => _samplingRate;

		public DeviceSetup(SamplingRate samplingRate, Resolution resolution, [MarshalAs(UnmanagedType.U1)] bool isDigitalOutputActive, [MarshalAs(UnmanagedType.U1)] bool isAnalogOutputActive, [MarshalAs(UnmanagedType.U1)] bool isPacemakerDetectorActive, [MarshalAs(UnmanagedType.U1)] bool isLeadCheckActive, Lead syncLead)
		{
			_samplingRate = samplingRate;
			_resolution = resolution;
			_isDigitalOutputActive = isDigitalOutputActive;
			_isAnalogOutputActive = isAnalogOutputActive;
			_isPacemakerDetectorActive = isPacemakerDetectorActive;
			_isLeadCheckActive = isLeadCheckActive;
			_syncLead = syncLead;
		}
	}
}
