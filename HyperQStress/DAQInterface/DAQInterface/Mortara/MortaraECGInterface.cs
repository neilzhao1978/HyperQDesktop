using System;
using System.Threading;
using CommonUtils;
using MortaraAccess;

namespace DAQInterface.Mortara
{
	public class MortaraECGInterface : DAQDevice
	{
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

		private const int channel = -1;

		private const int MRT_SAMPLING_RATE = 500;

		private const float ENERGY_FACTOR = 2.5f;

		private const int SATURATION = 5000;

		private int _deviceSamplingInterval;

		private int _bufferSize;

		private int _newDataBufferSize;

		private int[] _leadI;

		private int[] _leadII;

		private int[] _leadV1;

		private int[] _leadV2;

		private int[] _leadV3;

		private int[] _leadV4;

		private int[] _leadV5;

		private int[] _leadV6;

		private short[] _leadFailBuffer;

		private short _electrodeFail;

		private byte _RFByte;

		private byte _Pwr0;

		private byte _Pwr1;

		private int _first;

		private int _last;

		private TimerCallback _timerDelegate;

		private Timer _timer;

		private Driver _driver;

		private int _readBufferSize;

		private int[,] _readSamples;

		private short[] _readLeadFail;

		private bool _deviceActive;

		private int _samplesLost;

		private int _itemsInQueue;

		private MortaraDataTransform _transform;

		private readonly object _Sync;

		public byte RFByte => _RFByte;

		public byte Pwr0 => _Pwr0;

		public byte Pwr1 => _Pwr1;

		public int ItemsInQueue => _itemsInQueue;

		public MortaraECGInterface(double readRate)
			: base(500, readRate, 2.5f, 5000)
		{
			_newDataBufferSize = (int)((double)(2 * base.SamplingRate) / readRate);
			_Sync = new object();
			_bufferSize = _newDataBufferSize * 4;
			_deviceSamplingInterval = (int)(1f / (float)readRate * 1000f);
			_leadI = new int[_bufferSize];
			_leadII = new int[_bufferSize];
			_leadV1 = new int[_bufferSize];
			_leadV2 = new int[_bufferSize];
			_leadV3 = new int[_bufferSize];
			_leadV4 = new int[_bufferSize];
			_leadV5 = new int[_bufferSize];
			_leadV6 = new int[_bufferSize];
			_leadFailBuffer = new short[_bufferSize];
			_electrodeFail = 0;
			_first = (_last = 0);
			_readBufferSize = _deviceSamplingInterval * 2 * base.SamplingRate / 1000;
			_readSamples = new int[_readBufferSize, 8];
			_readLeadFail = new short[_readBufferSize];
			_driver = new Driver();
			_timerDelegate = ReadFromUSBDevice;
			_timer = new Timer(_timerDelegate);
			_deviceActive = false;
			_samplesLost = 0;
			_transform = new MortaraDataTransform();
		}

		public override TransformData GetTransfrom()
		{
			return _transform;
		}

		public override DAQData CreateDataObject(int bufferSize)
		{
			return new MortaraData(bufferSize);
		}

		public override DEVICE_TYPES GetDeviceType()
		{
			return DEVICE_TYPES.Mortara;
		}

		public override bool StartDevice()
		{
			if (_deviceActive)
			{
				return true;
			}
			if (_driver.StartDataFlow(-1) != 0)
			{
				_driver.StopDataFlow();
				if (_driver.StartDataFlow(-1) != 0)
				{
					_driver.StopDataFlow();
					return false;
				}
			}
			_deviceActive = true;
			_timer.Change(_deviceSamplingInterval, _deviceSamplingInterval);
			return true;
		}

		public override bool StopDevice()
		{
			_timer.Change(-1, -1);
			_deviceActive = false;
			if (_driver.StopDataFlow() == 0)
			{
				return true;
			}
			return false;
		}

		public override ECGSettings.Leads[] ActiveLeads()
		{
			return _deviceLeads;
		}

		private void ReadFromUSBDevice(object state)
		{
			if (!_deviceActive)
			{
				return;
			}
			int numRead = _driver.GetData(_readSamples, _leadFailBuffer, ref _electrodeFail, ref _RFByte, ref _Pwr0, ref _Pwr1, _readBufferSize);
			lock (_Sync)
			{
				int samplesLostInCurrRead = 0;
				if (_first > _last && _first - _last - 1 < numRead)
				{
					samplesLostInCurrRead = numRead - (_first - _last - 1);
				}
				else if (_first <= _last && _bufferSize - _last + _first - 1 < numRead)
				{
					samplesLostInCurrRead = numRead - (_bufferSize - _last + _first - 1);
				}
				int i = 0;
				int currIndex = _last;
				while (i < numRead)
				{
					_leadI[currIndex] = _readSamples[i, 0];
					_leadII[currIndex] = _readSamples[i, 1];
					_leadV1[currIndex] = _readSamples[i, 2];
					_leadV2[currIndex] = _readSamples[i, 3];
					_leadV3[currIndex] = _readSamples[i, 4];
					_leadV4[currIndex] = _readSamples[i, 5];
					_leadV5[currIndex] = _readSamples[i, 6];
					_leadV6[currIndex] = _readSamples[i, 7];
					_leadFailBuffer[currIndex] = _readLeadFail[i];
					i++;
					currIndex++;
					if (currIndex == _bufferSize)
					{
						currIndex = 0;
					}
				}
				_last = currIndex;
				_samplesLost += samplesLostInCurrRead;
				if (samplesLostInCurrRead > 0)
				{
					_first = _last + 1;
				}
			}
			_itemsInQueue = _last - _first;
			if (_last < _first)
			{
				_itemsInQueue = _bufferSize - _first + _last;
			}
			if (_itemsInQueue >= _newDataBufferSize)
			{
				OnNewData();
			}
		}

		protected override int ReadData(ref DAQData data)
		{
			if (!(data is MortaraData))
			{
				return 0;
			}
			MortaraData mData = (MortaraData)data;
			int num2Copy;
			lock (_Sync)
			{
				mData._electrodeFail = _electrodeFail;
				mData._timeTag = DateTime.Now;
				if (_first <= _last)
				{
					num2Copy = Math.Min(mData.LeadBufferSize, _last - _first);
					Array.Copy(_leadI, _first, mData.leadI, 0, num2Copy);
					Array.Copy(_leadII, _first, mData.leadII, 0, num2Copy);
					Array.Copy(_leadV1, _first, mData.leadV1, 0, num2Copy);
					Array.Copy(_leadV2, _first, mData.leadV2, 0, num2Copy);
					Array.Copy(_leadV3, _first, mData.leadV3, 0, num2Copy);
					Array.Copy(_leadV4, _first, mData.leadV4, 0, num2Copy);
					Array.Copy(_leadV5, _first, mData.leadV5, 0, num2Copy);
					Array.Copy(_leadV6, _first, mData.leadV6, 0, num2Copy);
					Array.Copy(_leadFailBuffer, _first, mData.leadFail, 0, num2Copy);
					_first += num2Copy;
				}
				else
				{
					num2Copy = Math.Min(mData.LeadBufferSize, _bufferSize - _first + _last - 1);
					int numTillEnd = Math.Min(num2Copy, _bufferSize - _first);
					Array.Copy(_leadI, _first, mData.leadI, 0, numTillEnd);
					Array.Copy(_leadII, _first, mData.leadII, 0, numTillEnd);
					Array.Copy(_leadV1, _first, mData.leadV1, 0, numTillEnd);
					Array.Copy(_leadV2, _first, mData.leadV2, 0, numTillEnd);
					Array.Copy(_leadV3, _first, mData.leadV3, 0, numTillEnd);
					Array.Copy(_leadV4, _first, mData.leadV4, 0, numTillEnd);
					Array.Copy(_leadV5, _first, mData.leadV5, 0, numTillEnd);
					Array.Copy(_leadV6, _first, mData.leadV6, 0, numTillEnd);
					Array.Copy(_leadFailBuffer, _first, mData.leadFail, 0, numTillEnd);
					if (num2Copy > _bufferSize - _first)
					{
						int numLeft = num2Copy - (_bufferSize - _first);
						Array.Copy(_leadI, 0, mData.leadI, numTillEnd, numLeft);
						Array.Copy(_leadII, 0, mData.leadII, numTillEnd, numLeft);
						Array.Copy(_leadV1, 0, mData.leadV1, numTillEnd, numLeft);
						Array.Copy(_leadV2, 0, mData.leadV2, numTillEnd, numLeft);
						Array.Copy(_leadV3, 0, mData.leadV3, numTillEnd, numLeft);
						Array.Copy(_leadV4, 0, mData.leadV4, numTillEnd, numLeft);
						Array.Copy(_leadV5, 0, mData.leadV5, numTillEnd, numLeft);
						Array.Copy(_leadV6, 0, mData.leadV6, numTillEnd, numLeft);
						Array.Copy(_leadFailBuffer, 0, mData.leadFail, 0, numLeft);
					}
					_first += num2Copy;
					if (_first >= _bufferSize)
					{
						_first -= _bufferSize;
					}
				}
			}
			mData._numSamples = num2Copy;
			mData._RFByte = _RFByte;
			mData._Pwr0 = _Pwr0;
			mData._Pwr1 = _Pwr1;
			return num2Copy;
		}

		protected override int GetWaitingSamples()
		{
			_itemsInQueue = _last - _first;
			if (_last < _first)
			{
				_itemsInQueue = _bufferSize - _first + _last;
			}
			return _itemsInQueue;
		}
	}
}
