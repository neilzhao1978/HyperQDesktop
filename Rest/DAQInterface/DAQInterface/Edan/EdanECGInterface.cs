using System;
using System.IO;
using CommonUtils;
using log4net;

namespace DAQInterface.Edan
{
	public class EdanECGInterface : DAQDevice
	{
		public const float ENERGY_FACTOR = 0.1575f;

		private const int SATURATION = 5000;

		private const int SAMPLE_RATE = 1000;

		private static int LEAD_LEN = 8;

		private static readonly ILog _log = LogManager.GetLogger(typeof(EdanECGInterface));

		private int _startTime;

		private string _fileName = "";

		private bool _deviceActive;

		private readonly EdanDataTransform _transform;

		private float[][] _data;

		private int _bufferSize;

		private int _readPos;

		public ECGSettings.Leads[] _deviceLeads = new ECGSettings.Leads[8]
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

		public string FileName
		{
			get
			{
				return _fileName;
			}
			set
			{
				if (!_deviceActive)
				{
					_fileName = value;
				}
			}
		}

		public int StartTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				if (!_deviceActive)
				{
					_startTime = value;
				}
			}
		}

		public override bool HasPacemakerDetector => true;

		public EdanECGInterface(double readRate)
			: base(1000, readRate, 0.1575f, 5000)
		{
			_transform = new EdanDataTransform();
		}

		public override bool StartDevice()
		{
			bool succ = true;
			try
			{
				if (_deviceActive)
				{
					return true;
				}
				if (_fileName != null && File.Exists(_fileName))
				{
					_log.Debug("Processing File: " + _fileName);
					OpenFile();
					_deviceActive = true;
					succ = base.StartDevice();
				}
			}
			catch (Exception e)
			{
				_log.Error(e);
				succ = false;
			}
			return succ;
		}

		public override bool StopDevice()
		{
			_deviceActive = false;
			return true;
		}

		public override TransformData GetTransfrom()
		{
			return _transform;
		}

		public override DAQData CreateDataObject(int bufferSize)
		{
			return new EdanData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.Edan;
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is EdanData))
			{
				return 0;
			}
			if (_readPos + base.RefreshBufferSize >= _bufferSize)
			{
				StopDevice();
				return 0;
			}
			EdanData sData = (EdanData)data;
			sData.ResetData(base.RefreshBufferSize);
			for (int j = 0; j < base.RefreshBufferSize; j++)
			{
				for (int i = 0; i < LEAD_LEN; i++)
				{
					if (i < _deviceLeads.Length)
					{
						sData.Leads[i][j] = _data[i][j + _readPos];
					}
				}
			}
			_readPos += base.RefreshBufferSize;
			sData.Time = DateTime.Now;
			sData.NumSamples = base.RefreshBufferSize;
			return base.RefreshBufferSize;
		}

		protected override int GetWaitingSamples()
		{
			// Base Read() only calls ReadData when this is strictly greater than
			// RefreshBufferSize (unlike the Stress-era base which used >=), so
			// report the actual remaining sample count like SchillerECGInterface.
			int remaining = _bufferSize - _readPos;
			if (remaining > base.RefreshBufferSize)
			{
				return remaining;
			}
			return 0;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _deviceLeads;
		}

		private void OpenFile()
		{
			_data = XmlFile.ReadFile(FileName);
			if (_data != null && _data.Length != 0)
			{
				_bufferSize = _data[0].Length;
			}
			// _data holds per-lead float samples, so a start offset is just
			// seconds * sampling rate (the Schiller byte-buffer formula with
			// LEAD_LEN * 2 does not apply here, and unlike the Stress analyzer
			// the Rest analyzer passes a non-zero start time for recordings
			// that contain an exercise phase).
			_readPos = StartTime * base.SamplingRate;
			_readPos = Math.Max(0, _readPos);
		}
	}
}
