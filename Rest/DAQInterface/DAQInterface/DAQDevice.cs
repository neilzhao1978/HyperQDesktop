using System;
using CommonUtils;
using DAQInterface.Edan;
using DAQInterface.HAD;
using DAQInterface.Mortara;
using DAQInterface.Norav;
using DAQInterface.Schiller;
using DAQInterface.Simulator;

namespace DAQInterface
{
	public abstract class DAQDevice
	{
		public enum DEVICE_TYPES
		{
			Simulator,
			Mortara,
			Norav1200S,
			Norav1200HR,
			Schiller,
			HAD,
			Edan
		}

		public delegate void NewData();

		private float _energyFactor = 1f;

		private int _saturation = 5000;

		private int _refreshBufferSize;

		private int _samplingRate;

		private object _lock = new object();

		private bool _eventTaken;

		private int _bncMode;

		public virtual bool HasPacemakerDetector => false;

		public int BncMode => _bncMode;

		public int RefreshBufferSize => _refreshBufferSize;

		public float EnergyFactor
		{
			get
			{
				return _energyFactor;
			}
			set
			{
				_energyFactor = value;
			}
		}

		public float Saturation => _saturation;

		public int SamplingRate => _samplingRate;

		public event NewData NewDataEvent;

		public DAQDevice(int samplingRate, double accessRate, float energyFactor, int saturation)
		{
			_energyFactor = energyFactor;
			_samplingRate = samplingRate;
			_saturation = saturation;
			_refreshBufferSize = (int)Math.Ceiling((double)_samplingRate / accessRate);
			_eventTaken = true;
			_bncMode = -1;
		}

		public virtual bool StartDevice()
		{
			_eventTaken = true;
			return true;
		}

		public abstract bool StopDevice();

		public abstract TransformData GetTransfrom();

		public abstract DAQData CreateDataObject(int bufferSize);

		public abstract DEVICE_TYPES GetDeviceType();

		public int Read(ref DAQData data)
		{
			if (GetWaitingSamples() > _refreshBufferSize)
			{
				return ReadData(ref data);
			}
			lock (_lock)
			{
				_eventTaken = true;
			}
			return 0;
		}

		protected abstract int ReadData(ref DAQData data);

		protected abstract int GetWaitingSamples();

		public void EnableBnc(int bncMode)
		{
			_bncMode = bncMode;
		}

		public void DisableBnc()
		{
			_bncMode = -1;
		}

		public abstract ECGSettings.Leads[] ActiveLeads();

		protected void OnNewData()
		{
			lock (_lock)
			{
				if (!_eventTaken)
				{
					return;
				}
				_eventTaken = false;
			}
			if (this.NewDataEvent != null)
			{
				this.NewDataEvent();
			}
		}

		public static DAQDevice CreateDAQDevice(DEVICE_TYPES type, double accessRate, int bncMode)
		{
			switch (type)
			{
			case DEVICE_TYPES.Mortara:
				return new MortaraECGInterface(accessRate);
			case DEVICE_TYPES.Norav1200S:
				return NoravECGInterface.ConstructNorav1200S(accessRate);
			case DEVICE_TYPES.Norav1200HR:
				return NoravECGInterface.ConstructNorav1200HR(accessRate, bncMode);
			case DEVICE_TYPES.Schiller:
				return new SchillerECGInterface(accessRate);
			case DEVICE_TYPES.Edan:
				return new EdanECGInterface(accessRate);
			case DEVICE_TYPES.HAD:
				try
				{
					return new HADECGInterface(accessRate);
				}
				catch (Exception)
				{
					return new SimulatorECGInterface(accessRate);
				}
			default:
				return new SimulatorECGInterface(accessRate);
			}
		}

		public static DAQDevice CreateDAQDevice(string daqType, int accessRate, int bncMode)
		{
			DEVICE_TYPES deviceType;
			switch (daqType)
			{
			case "Mortara":
				deviceType = DEVICE_TYPES.Mortara;
				break;
			case "Norav1200S":
				deviceType = DEVICE_TYPES.Norav1200S;
				break;
			case "Norav1200HR":
				deviceType = DEVICE_TYPES.Norav1200HR;
				break;
			case "Schiller":
				deviceType = DEVICE_TYPES.Schiller;
				break;
			case "Edan":
				deviceType = DEVICE_TYPES.Edan;
				break;
			case "HAD":
				deviceType = DEVICE_TYPES.HAD;
				break;
			default:
				deviceType = DEVICE_TYPES.Simulator;
				break;
			}
			return CreateDAQDevice(deviceType, accessRate, bncMode);
		}
	}
}
