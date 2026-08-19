using System;
using System.IO;
using CommonUtils;
using log4net;

namespace DAQInterface.NoravReader
{
	public class NoravECGInterface : DAQDevice
	{
		public const float ENERGY_FACTOR = 0.30517578f;

		private const int SATURATION = 5000;

		private const int SAMPLE_RATE = 1000;

		private static int LEAD_LEN = 8;

		private static readonly ILog _log = LogManager.GetLogger(typeof(NoravECGInterface));

		private int _startTime;

		private string _fileName = "";

		private bool _deviceActive;

		private readonly NoravDataTransform _transform;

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

		public NoravECGInterface(double readRate)
			: base(1000, readRate, 0.30517578f, 5000)
		{
			_transform = new NoravDataTransform();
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
			return new NoravData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.Norav;
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is NoravData))
			{
				return 0;
			}
			if (_readPos + base.RefreshBufferSize >= _bufferSize)
			{
				StopDevice();
				return 0;
			}
			NoravData sData = (NoravData)data;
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
			if (_readPos + base.RefreshBufferSize < _bufferSize)
			{
				return base.RefreshBufferSize;
			}
			return 0;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _deviceLeads;
		}

		private void OpenFile()
		{
			_data = BinaryFile.ReadFile(FileName);
			if (_data != null && _data.Length != 0)
			{
				_bufferSize = _data[0].Length;
			}
			_readPos = StartTime * LEAD_LEN * 2 * base.SamplingRate;
			_readPos = Math.Max(0, _readPos);
		}
	}
}
