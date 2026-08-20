using System;
using System.Threading;
using BSPAccess;
using CommonUtils;
using log4net;

namespace DAQInterface.HAD
{
	internal class HADECGInterface : DAQDevice
	{
		private class Queue
		{
			private readonly int _numberOfChannels;

			private readonly int _capacity;

			private readonly int _capacityPlus;

			private readonly int[,] _ecg;

			private readonly SampleStatus[] _status;

			private int _head;

			private int _tail;

			public int Capacity => _capacity;

			public int Count
			{
				get
				{
					if (_head <= _tail)
					{
						return _tail - _head;
					}
					return _tail - _head + _capacityPlus;
				}
			}

			public Queue(int numberOfChannels, int capacityInSamples)
			{
				_numberOfChannels = numberOfChannels;
				_capacity = capacityInSamples;
				_capacityPlus = _capacity;
				_ecg = new int[_numberOfChannels, _capacityPlus];
				_status = new SampleStatus[_capacityPlus];
				_head = 0;
				_tail = 0;
			}

			public void Clear()
			{
				_head = _tail;
			}

			public void Enqueue(int[,] ecg, SampleStatus[] status, int count)
			{
				int newTail = (_tail + count) % _capacityPlus;
				int prevCount = ((_head > _tail) ? (_capacityPlus - _head + _tail) : (_tail - _head));
				int newCount = prevCount + count;
				int newHead;
				if (newCount > _capacity)
				{
					_log.Error(" Count is too large: " + newCount);
					newCount = _capacity;
					newHead = (newTail + 1) % _capacityPlus;
				}
				else
				{
					newHead = _head;
				}
				int targetJ;
				for (int i = 0; i < _numberOfChannels; i++)
				{
					targetJ = _tail;
					if (_tail + count < _capacity)
					{
						for (int m = 0; m < count; m++)
						{
							_ecg[i, targetJ] = ecg[i, m];
							targetJ++;
						}
						continue;
					}
					int block2 = _capacity - targetJ;
					for (int j2 = 0; j2 < block2; j2++)
					{
						_ecg[i, targetJ] = ecg[i, j2];
						targetJ++;
					}
					targetJ = 0;
					for (int n = block2; n < count; n++)
					{
						_ecg[i, targetJ] = ecg[i, n];
						targetJ++;
					}
				}
				targetJ = _tail;
				if (_tail + count < _capacity)
				{
					for (int j = 0; j < count; j++)
					{
						_status[targetJ] = status[j];
						targetJ++;
					}
				}
				else
				{
					int block1 = _capacity - targetJ;
					for (int l = 0; l < block1; l++)
					{
						_status[targetJ] = status[l];
						targetJ++;
					}
					targetJ = 0;
					for (int k = block1; k < count; k++)
					{
						_status[targetJ] = status[k];
						targetJ++;
					}
				}
				_head = newHead;
				_tail = newTail;
			}

			public void Dequeue(int[,] ecg, SampleStatus[] status, int count)
			{
				int newHead = (_head + count) % _capacityPlus;
				int sourceJ;
				for (int i = 0; i < _numberOfChannels; i++)
				{
					sourceJ = _head;
					for (int k = 0; k < count; k++)
					{
						if (sourceJ == _capacityPlus)
						{
							sourceJ = 0;
						}
						ecg[i, k] = _ecg[i, sourceJ];
						sourceJ++;
					}
				}
				sourceJ = _head;
				for (int j = 0; j < count; j++)
				{
					if (sourceJ == _capacityPlus)
					{
						sourceJ = 0;
					}
					status[j] = _status[sourceJ];
					sourceJ++;
				}
				_head = newHead;
			}
		}

		private const float _energyFactorIn24BitMode = 0.001192093f;

		private const float _energyFactorIn16BitMode = 0.3051758f;

		private const int SATURATION = 10000;

		private const int _lengthOfQueueInSeconds = 10;

		private const int _maximalNumberOfLoggedErrors = 10;

		private const int _ftdiReadQueueLengthThreshold = 32768;

		private static readonly ILog _log;

		private readonly ECGSettings.Leads[] _namesOfChannels = new ECGSettings.Leads[8]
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

		private static readonly DeviceSetup _deviceSetup;

		private Driver _driver;

		private static readonly float _energyFactor;

		private static readonly int _samplingRateInHertz;

		private static readonly int _resolutionInBits;

		private readonly HADDataTransform _transform;

		private readonly double _accessRateInHertz;

		private readonly object _lock;

		private bool _isStarted;

		private readonly Queue _queue;

		private int _numberOfLoggedErrors;

		private readonly AutoResetEvent _isSuccess;

		private readonly AutoResetEvent _isFailure;

		private readonly AutoResetEvent _isStopping;

		public override bool HasPacemakerDetector => _deviceSetup.IsPacemakerDetectorActive;

		static HADECGInterface()
		{
			_log = LogManager.GetLogger(typeof(HADECGInterface));
			_deviceSetup = HADConfigurationReader.ReadFromFile();
			if (_deviceSetup.DeviceSamplingRate == DeviceSetup.SamplingRate.OneKilohertz)
			{
				_samplingRateInHertz = 1000;
			}
			else
			{
				_samplingRateInHertz = 2000;
			}
			if (_deviceSetup.DeviceResolution == DeviceSetup.Resolution.SixteenBits)
			{
				_energyFactor = 0.3051758f;
				_resolutionInBits = 16;
			}
			else
			{
				_energyFactor = 0.001192093f;
				_resolutionInBits = 24;
			}
		}

		public HADECGInterface(double accessRate)
			: base(_samplingRateInHertz, accessRate, _energyFactor, 10000)
		{
			int numberOfChannels = 8;
			int lengthOfQueueInSamples = _samplingRateInHertz * 10;
			_transform = new HADDataTransform(_resolutionInBits);
			_accessRateInHertz = accessRate;
			_lock = new object();
			_queue = new Queue(numberOfChannels, lengthOfQueueInSamples);
			_isSuccess = new AutoResetEvent(initialState: false);
			_isFailure = new AutoResetEvent(initialState: false);
			_isStopping = new AutoResetEvent(initialState: false);
			_driver = new Driver();
			_driver.Reset();
		}

		public override TransformData GetTransfrom()
		{
			return _transform;
		}

		public override DAQData CreateDataObject(int bufferSize)
		{
			return new HADData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.HAD;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _namesOfChannels;
		}

		public override bool StartDevice()
		{
			lock (_lock)
			{
				if (!_isStarted)
				{
					base.StartDevice();
					Thread thread = new Thread(AcquireData);
					thread.Start();
					WaitHandle[] events = new WaitHandle[2] { _isSuccess, _isFailure };
					if (WaitHandle.WaitAny(events) == 0)
					{
						_isStarted = true;
					}
				}
				return _isStarted;
			}
		}

		public override bool StopDevice()
		{
			lock (_lock)
			{
				if (_isStarted)
				{
					_isStopping.Set();
					_isStarted = false;
				}
				if (!_isStarted)
				{
					return true;
				}
				return false;
			}
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is HADData))
			{
				return 0;
			}
			HADData hadData = (HADData)data;
			int count = Math.Min(_queue.Count, hadData.Status.Length);
			_queue.Dequeue(hadData.Ecg, hadData.Status, count);
			hadData.NumberOfSamples = count;
			hadData.TimeOfAcquisition = DateTime.Now;
			return count;
		}

		protected override int GetWaitingSamples()
		{
			return _queue.Count;
		}

		private void AcquireData()
		{
			lock (_driver)
			{
				if (StartAcquisition(_driver))
				{
					RunAcquisition(_driver);
					StopAcquisition(_driver);
				}
			}
		}

		private bool StartAcquisition(Driver driver)
		{
			Status status = driver.Open();
			if (status != 0)
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.Open. The error code is: {0}.", status);
				_isFailure.Set();
				return false;
			}
			status = driver.GetFtdiVersion(out var ftdiVersion);
			if (status == Status.Ok)
			{
				_log.InfoFormat("FTDI library {0:X}.{1:X}.{2:X}; FTDI driver {3:X}.{4:X}.{5:X}.", ftdiVersion.VersionOfLibrary.Major, ftdiVersion.VersionOfLibrary.Minor, ftdiVersion.VersionOfLibrary.Build, ftdiVersion.VersionOfDriver.Major, ftdiVersion.VersionOfDriver.Minor, ftdiVersion.VersionOfDriver.Build);
			}
			else
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.GetFtdiVersion. The error code is: {0}.", status);
			}
			status = driver.GetRevision(out var revision);
			if (status == Status.Ok)
			{
				_log.InfoFormat("IM revision: {0:X8}; SAM revision: {1:X8}; IM serial number: {2:X8}; SAM serial number: {3:X8}.", revision.RevisionOfIm, revision.RevisionOfSam, revision.SerialNumberOfIm, revision.SerialNumberOfSam);
			}
			else
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.GetRevision. The error code is: {0}.", status);
			}
			status = driver.GetError(out var samErrorCode, out var imErrorCode);
			if (status == Status.Ok)
			{
				if (samErrorCode != 0)
				{
					_log.ErrorFormat("An error occured in the SAM module. The error code is: {0}.", samErrorCode);
				}
				if (imErrorCode != 0)
				{
					_log.ErrorFormat("An error occured in the IM module. The error code is: {0}.", imErrorCode);
				}
			}
			else
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.GetError. The error code is: {0}.", status);
			}
			status = driver.Start(_deviceSetup);
			if (status != 0)
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.Start. The error code is: {0}.", status);
				if (driver.Close() != 0)
				{
					_log.ErrorFormat("An error occured in a call to BSPAccess.Start. An error was also returned from a subsequent call to BSPAccess.Close. The error code is: {0}.", status);
				}
				_isFailure.Set();
				return false;
			}
			_queue.Clear();
			_numberOfLoggedErrors = 0;
			_log.Info("Acquisition started.");
			_isSuccess.Set();
			return true;
		}

		private void RunAcquisition(Driver driver)
		{
			bool isStopping = false;
			int lengthOfBufferInSamples = (int)Math.Ceiling((double)_samplingRateInHertz / (_accessRateInHertz / 2.0));
			int[,] ecgBuffer = new int[8, lengthOfBufferInSamples];
			SampleStatus[] statusBuffer = new SampleStatus[lengthOfBufferInSamples];
			do
			{
				Status status = driver.GetFtdiStatus(out var numberOfBufferedBytes, out var modemStatusWord);
				if (status == Status.Ok)
				{
					if (numberOfBufferedBytes > 32768)
					{
						LogAcquisitionError("The FTDI read queue is {0} bytes in length.", numberOfBufferedBytes);
					}
					if ((modemStatusWord & ~FtdiModemStatusWord.Unknown & ~FtdiModemStatusWord.Unknown2) != 0)
					{
						LogAcquisitionError("The FTDI modem status word is {0}.", modemStatusWord);
					}
				}
				else
				{
					LogAcquisitionError("An error occured in a call to BSPAccess.GetFtdiStatus. The error code is: {0}.", status);
					_log.Error("Reset because FTDI doesn't respond");
					driver.Reset();
					Thread.Sleep(2000);
				}
				status = driver.Read(ecgBuffer, statusBuffer, (uint)lengthOfBufferInSamples, out var numberOfRetrievedSamples);
				if (status == Status.Ok)
				{
					if (_queue.Capacity - _queue.Count < numberOfRetrievedSamples)
					{
						LogAcquisitionError("A buffer overflow error occured in the buffer of the class HADECGInterface.");
					}
					_queue.Enqueue(ecgBuffer, statusBuffer, (int)numberOfRetrievedSamples);
					for (int i = 0; i < numberOfRetrievedSamples; i++)
					{
						if (IsError(statusBuffer[i]))
						{
							LogAcquisitionError("An error occured in the acquisition device. The error code is: {0}.", statusBuffer[i]);
						}
					}
					OnNewData();
				}
				else
				{
					LogAcquisitionError("An error occured in a call to BSPAccess.Read. The error code is: {0}.", status);
				}
			}
			while (!_isStopping.WaitOne(0));
		}

		private void StopAcquisition(Driver driver)
		{
			Status status = driver.Stop();
			if (status != 0)
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.Stop. The error code is: {0}.", status);
			}
			status = driver.Close();
			if (status != 0)
			{
				_log.ErrorFormat("An error occured in a call to BSPAccess.Close. The error code is: {0}.", status);
			}
			_log.Info("Acquisition stopped.");
		}

		private void LogAcquisitionError(string message, params object[] args)
		{
			if (_numberOfLoggedErrors < 10)
			{
				_log.ErrorFormat(message, args);
				_numberOfLoggedErrors++;
				if (_numberOfLoggedErrors == 10)
				{
					_log.Error("The number of logged error messages has exceeded a limit. Further error messages will not be logged in this acquisition session.");
				}
			}
		}

		private bool IsError(SampleStatus status)
		{
			switch ((int)status >> 4)
			{
			case 13:
			case 14:
			case 15:
				return true;
			default:
				return false;
			}
		}
	}
}
