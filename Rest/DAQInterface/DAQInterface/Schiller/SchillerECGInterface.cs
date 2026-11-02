using System;
using System.IO;
using CommonUtils;
using log4net;

namespace DAQInterface.Schiller
{
	public class SchillerECGInterface : DAQDevice
	{
		public const float ENERGY_FACTOR = 1f;

		private const int SATURATION = 5000;

		private const int SAMPLE_RATE = 1000;

		private static readonly ILog _log = LogManager.GetLogger(typeof(SchillerECGInterface));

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

		private static int LEAD_LEN = 12;

		private bool _deviceActive;

		private string _fileName = "";

		private int _startTime;

		private byte[] _buffer;

		private int _bufferSize;

		private int _readPos;

		private readonly int _read_interval;

		private readonly SchillerDataTransform _transform;

		public new virtual bool HasPacemakerDetector => true;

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

		public SchillerECGInterface(double readRate)
			: base(1000, readRate, 1f, 5000)
		{
			_read_interval = base.RefreshBufferSize * LEAD_LEN * 2;
			_transform = new SchillerDataTransform();
		}

		public override TransformData GetTransfrom()
		{
			return _transform;
		}

		public override DAQData CreateDataObject(int bufferSize)
		{
			return new SchillerData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.Schiller;
		}

		private void OpenFile()
		{
			DatFile dataFile = new DatFile();
			dataFile.Init(_fileName, base.SamplingRate);
			_buffer = dataFile.GetData();
			_bufferSize = _buffer.Length;
			_readPos = StartTime * LEAD_LEN * 2 * base.SamplingRate;
			_readPos = Math.Max(0, _readPos);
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

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _deviceLeads;
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is SchillerData))
			{
				return 0;
			}
			if (_readPos + _read_interval > _bufferSize)
			{
				StopDevice();
				return 0;
			}
			SchillerData sData = (SchillerData)data;
			for (int j = 0; j < base.RefreshBufferSize; j++)
			{
				for (int i = 0; i < LEAD_LEN; i++)
				{
					if (i < _deviceLeads.Length)
					{
						sData.Leads[i][j] = NumberConverter.GetShort(_buffer, _readPos);
					}
					_readPos += 2;
				}
			}
			sData.Time = DateTime.Now;
			sData.NumSamples = base.RefreshBufferSize;
			return base.RefreshBufferSize;
		}

		protected override int GetWaitingSamples()
		{
			if (_readPos + _read_interval <= _bufferSize)
			{
				return _read_interval;
			}
			return 0;
		}
	}
}
