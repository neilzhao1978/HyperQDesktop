using System;
using System.IO;
using System.Threading;
using CommonUtils;
using log4net;

namespace DAQInterface.Simulator
{
	public class SimulatorECGInterface : DAQDevice
	{
		public const float ENERGY_FACTOR = 0.15258789f;

		private const int SATURATION = 5000;

		private const int SAMPLE_RATE = 1000;

		private const int SAMPLES_OFFSET = 0;

		private static readonly ILog _log = LogManager.GetLogger(typeof(SimulatorECGInterface));

		public static string DEFAULT_FILE_NAME = "C:\\BSP_Data\\Healthy2.dat";

		public static string DEFAULT_SUM_DIR = "C:\\BSP_Data\\Simulator";

		public ECGSettings.Leads[] _deviceLeads = new ECGSettings.Leads[12]
		{
			ECGSettings.Leads.firstLead,
			ECGSettings.Leads.leadII,
			ECGSettings.Leads.leadIII,
			ECGSettings.Leads.leadAVR,
			ECGSettings.Leads.leadAVL,
			ECGSettings.Leads.leadAVF,
			ECGSettings.Leads.leadV1,
			ECGSettings.Leads.leadV2,
			ECGSettings.Leads.leadV3,
			ECGSettings.Leads.leadV4,
			ECGSettings.Leads.leadV5,
			ECGSettings.Leads.leadV6
		};

		private bool _deviceActive;

		private bool _speedMode;

		private readonly double _readRate;

		private string _fileName = "";

		private byte[] _buffer;

		private int _bufferSize;

		private int _readPos;

		private int _fileStartTime;

		private DateTime _starTime;

		private readonly int _read_interval;

		private readonly SimulatorDataTransform _transform;

		private readonly Timer _timer;

		private readonly TimerCallback _timerDelegate;

		private object _lock = new object();

		private int _count;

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

		public int FileStartTime
		{
			get
			{
				return _fileStartTime;
			}
			set
			{
				_fileStartTime = value;
			}
		}

		public SimulatorECGInterface(double readRate)
			: base(1000, readRate, 0.15258789f, 5000)
		{
			_readRate = readRate;
			_read_interval = base.RefreshBufferSize * 26 * 2;
			_timerDelegate = ReadDataFromBuffer;
			_timer = new Timer(_timerDelegate);
			_transform = new SimulatorDataTransform();
		}

		public override TransformData GetTransfrom()
		{
			return _transform;
		}

		public override DAQData CreateDataObject(int bufferSize)
		{
			return new SimulatorData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.Simulator;
		}

		private void OpenFile()
		{
			DatFile dataFile = new DatFile();
			dataFile.Init(_fileName, base.SamplingRate, 0);
			_buffer = dataFile.GetData(_fileStartTime);
			_bufferSize = _buffer.Length;
			_readPos = 0;
		}

		public override bool StartDevice()
		{
			try
			{
				if (_deviceActive)
				{
					return true;
				}
				DirectoryInfo simDir = new DirectoryInfo(DEFAULT_SUM_DIR);
				if (simDir.Exists)
				{
					FileInfo[] files = simDir.GetFiles("*.dat");
					if (files.Length == 1)
					{
						_fileName = files[0].FullName;
					}
				}
				if (_fileName == "")
				{
					FileName = DEFAULT_FILE_NAME;
				}
				_log.Debug("Simulator File: " + _fileName);
				OpenFile();
				_deviceActive = true;
				_starTime = DateTime.Now;
				int readTime = (int)(1000.0 / _readRate);
				_timer.Change(readTime, readTime);
				return base.StartDevice();
			}
			catch (Exception e)
			{
				_log.Error(e);
				return false;
			}
		}

		public override bool StopDevice()
		{
			_timer.Change(-1, -1);
			_deviceActive = false;
			return true;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _deviceLeads;
		}

		public void SetSpeedMode()
		{
			_speedMode = true;
		}

		private void ReadDataFromBuffer(object state)
		{
			OnNewData();
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is SimulatorData))
			{
				return 0;
			}
			if (_readPos + _read_interval > _bufferSize)
			{
				StopDevice();
				return 0;
			}
			SimulatorData sData = (SimulatorData)data;
			for (int j = 0; j < base.RefreshBufferSize; j++)
			{
				for (int i = 0; i < DatFile.LEADS_NUM; i++)
				{
					sData.Leads[i][j] = NumberConverter.GetShort(_buffer, _readPos);
					_readPos += 2;
				}
				_readPos += 2;
			}
			sData.Time = DateTime.Now;
			sData.NumSamples = base.RefreshBufferSize;
			return base.RefreshBufferSize;
		}

		protected override int GetWaitingSamples()
		{
			if (_speedMode)
			{
				lock (_lock)
				{
					if (_count == 3)
					{
						Thread.Sleep(1);
						_count = 0;
					}
					else
					{
						_count++;
					}
					return 400;
				}
			}
			return (int)((DateTime.Now - _starTime).TotalMilliseconds * (double)base.SamplingRate / 1000.0 - (double)(_readPos / 26));
		}
	}
}
