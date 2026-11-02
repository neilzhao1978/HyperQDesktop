using System;
using System.Threading;
using CommonUtils;
using log4net;

namespace DAQInterface.Norav
{
	internal class NoravECGInterface : DAQDevice
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(NoravECGInterface));

		private readonly NoravDataTransform _transform;

		private readonly Timer _timer;

		private readonly Driver _driver;

		private readonly object _sync;

		private readonly double _accessRate;

		private bool _isStarted;

		private short _lastInfoByte;

		private readonly DEVICE_TYPES _deviceType;

		public override bool HasPacemakerDetector
		{
			get
			{
				if (_deviceType == DEVICE_TYPES.Norav1200HR)
				{
					return false;
				}
				return false;
			}
		}

		public bool IsLeadset0OK => ExtractBit(_lastInfoByte, 0);

		public bool IsLeadset1OK => ExtractBit(_lastInfoByte, 1);

		private string LastError
		{
			get
			{
				uint errorCode;
				lock (_sync)
				{
					errorCode = _driver.LastError;
				}
				switch (errorCode)
				{
				case 2147484928u:
					return Resource.ErrorSettingsBNC;
				case 3221225473u:
					return Resource.ErrorInvalidData;
				case 3221225489u:
					return Resource.ErrorTwoDevices;
				case 3221225490u:
					return Resource.ErrorInitializationParameters;
				case 3221229568u:
					return Resource.ErrorOpen;
				case 3221229569u:
					return Resource.ErrorConnectingToUsb;
				case 3221229570u:
					return Resource.ErrorNotConnected;
				case 3221229574u:
					return Resource.ErrorStopping;
				case 3221229575u:
					return Resource.ErrorMemory;
				case 3221229576u:
					return Resource.ErrorReading;
				case 3221229578u:
					return Resource.ErrorStarting;
				case 3221229579u:
					return Resource.ErrorSending;
				case 0u:
					return Resource.ErrorAllOK;
				default:
					return "";
				}
			}
		}

		public static NoravECGInterface ConstructNorav1200S(double accessRate)
		{
			return new NoravECGInterface(accessRate, 0.15258789f, 5000, DEVICE_TYPES.Norav1200S, -1);
		}

		public static NoravECGInterface ConstructNorav1200HR(double accessRate, int bncMode)
		{
			return new NoravECGInterface(accessRate, 0.30517578f, 10000, DEVICE_TYPES.Norav1200HR, bncMode);
		}

		private NoravECGInterface(double accessRate, float energyFactor, int saturation, DEVICE_TYPES deviceType, int bncMode)
			: base(1000, accessRate, energyFactor, saturation)
		{
			if (bncMode != -1)
			{
				EnableBnc(bncMode);
			}
			_transform = new NoravDataTransform();
			_timer = new Timer(ReadFromDevice);
			_driver = new Driver();
			_sync = new object();
			_accessRate = accessRate;
			_isStarted = false;
			_lastInfoByte = -1;
			_deviceType = deviceType;
		}

		public override bool StartDevice()
		{
			lock (_sync)
			{
				if (_isStarted)
				{
					return true;
				}
				if (_driver.GetFirmwareRevision(out var revision))
				{
					_log.InfoFormat(Resource.StartingAcquisition, revision);
				}
				else
				{
					_log.Error(LastError);
				}
				if (!base.StartDevice())
				{
					return false;
				}
				Driver.BNC_MODE bncMode = ParseBncMode(base.BncMode);
				if (!_driver.Start(bncMode))
				{
					_log.Error(LastError);
					return false;
				}
				EnableTimer();
				_isStarted = true;
				return true;
			}
		}

		private Driver.BNC_MODE ParseBncMode(int BncMode)
		{
			switch (BncMode)
			{
			case -1:
				return Driver.BNC_MODE.NONE;
			case 0:
				return Driver.BNC_MODE.NEG_TRIGGER;
			case 1:
				return Driver.BNC_MODE.POS_TRIGGER;
			case 2:
				return Driver.BNC_MODE.ANALOG_ECG;
			default:
				return Driver.BNC_MODE.NONE;
			}
		}

		public override bool StopDevice()
		{
			lock (_sync)
			{
				if (!_isStarted)
				{
					return true;
				}
				DisableTimer();
				if (!_driver.Stop())
				{
					_log.Error(LastError);
					EnableTimer();
					return false;
				}
				_isStarted = false;
				return true;
			}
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
			return _deviceType;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return Driver.PhysicalLeads;
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is NoravData noravData))
			{
				return 0;
			}
			lock (_sync)
			{
				int copiedSamples = (noravData.NumberOfSamples = _driver.CopyData(noravData.Data));
				noravData.TimeOfAcquisition = DateTime.Now;
				int i = 13;
				int j = copiedSamples - 1;
				_lastInfoByte = noravData.Data[i, j];
				return copiedSamples;
			}
		}

		protected override int GetWaitingSamples()
		{
			lock (_sync)
			{
				return _driver.NumberOfWaitingSamples;
			}
		}

		private void ReadFromDevice(object state)
		{
			bool hasFetched;
			lock (_sync)
			{
				hasFetched = _driver.FetchData();
			}
			if (hasFetched)
			{
				OnNewData();
			}
			else
			{
				_log.Error(LastError);
			}
		}

		private void EnableTimer()
		{
			int accessInterval = (int)(1000.0 / _accessRate);
			_timer.Change(accessInterval, accessInterval);
		}

		private void DisableTimer()
		{
			_timer.Change(-1, -1);
		}

		private static bool ExtractBit(short s, int position)
		{
			if ((s & (1 << position)) == 0)
			{
				return false;
			}
			return true;
		}
	}
}
