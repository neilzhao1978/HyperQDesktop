using System;
using System.Runtime.InteropServices;
using CommonUtils;

namespace DAQInterface.Norav
{
	public class Driver : IDisposable
	{
		public enum BNC_MODE
		{
			NONE = -1,
			NEG_TRIGGER,
			POS_TRIGGER,
			ANALOG_ECG
		}

		private class StationaryBuffer : IDisposable
		{
			public class Marshaler : ICustomMarshaler
			{
				private static Marshaler _instance;

				public static ICustomMarshaler GetInstance(string cookie)
				{
					if (_instance == null)
					{
						_instance = new Marshaler();
					}
					return _instance;
				}

				public IntPtr MarshalManagedToNative(object ManagedObj)
				{
					StationaryBuffer buffer = (StationaryBuffer)ManagedObj;
					if (buffer._isDisposed)
					{
						throw new ObjectDisposedException("StationaryBuffer");
					}
					return buffer._pointerToPointers;
				}

				public void CleanUpNativeData(IntPtr pNativeData)
				{
				}

				public void CleanUpManagedData(object ManagedObj)
				{
					throw new Exception("The method or operation is not implemented.");
				}

				public int GetNativeDataSize()
				{
					throw new Exception("The method or operation is not implemented.");
				}

				public object MarshalNativeToManaged(IntPtr pNativeData)
				{
					throw new Exception("The method or operation is not implemented.");
				}
			}

			private readonly short[,] _buffer;

			private readonly IntPtr[] _pointersToRows;

			private readonly IntPtr _pointerToPointers;

			private readonly GCHandle _handleOfBuffer;

			private readonly GCHandle _handleOfPointers;

			private bool _isDisposed;

			public short[,] Buffer => _buffer;

			public unsafe StationaryBuffer(int numberOfChannels, int lengthOfEachChannel)
			{
				_buffer = new short[numberOfChannels, lengthOfEachChannel];
				_handleOfBuffer = GCHandle.Alloc(_buffer, GCHandleType.Pinned);
				_pointersToRows = new IntPtr[numberOfChannels];
				for (int i = 0; i < numberOfChannels; i++)
				{
					fixed (short* pointerToRow = &_buffer[i, 0])
					{
						ref IntPtr reference = ref _pointersToRows[i];
						reference = new IntPtr(pointerToRow);
					}
				}
				_handleOfPointers = GCHandle.Alloc(_pointersToRows, GCHandleType.Pinned);
				fixed (IntPtr* pointerToPointers = _pointersToRows)
				{
					_pointerToPointers = new IntPtr(pointerToPointers);
				}
			}

			public void Dispose()
			{
				Dispose(isDisposing: true);
				GC.SuppressFinalize(this);
			}

			private void Dispose(bool isDisposing)
			{
				if (!_isDisposed)
				{
					_handleOfPointers.Free();
					_handleOfBuffer.Free();
					_isDisposed = true;
				}
			}

			~StationaryBuffer()
			{
				Dispose(isDisposing: false);
			}
		}

		private static class NVECGUSBDLL
		{
			[DllImport("nvecgusb")]
			public static extern uint Init(int numOfChannels, int startLead, int smpRate, out double pMV_in_1_NUM, int mode);

			[DllImport("nvecgusb")]
			public static extern uint SetBNCOut(int bncOutputUSB, int triggerWidthUSB, int volt, int worklead);

			[DllImport("nvecgusb")]
			public static extern uint Start();

			[DllImport("nvecgusb")]
			public static extern uint ReadECGData([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "DAQInterface.Norav.Driver+StationaryBuffer+Marshaler")] StationaryBuffer ecgData, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "DAQInterface.Norav.Driver+StationaryBuffer+Marshaler")] StationaryBuffer ecgDataOrig, int buffsize, out int smpNum);

			[DllImport("nvecgusb")]
			public static extern uint Stop();

			[DllImport("nvecgusb")]
			public static extern void Close();

			[DllImport("nvecgusb")]
			public static extern uint GetFwRev(out byte rev);
		}

		public const int SamplingRate = 1000;

		public const float EnergyFactor1200S = 0.15258789f;

		public const float EnergyFactor1200HR = 0.30517578f;

		public const int Saturation1200S = 5000;

		public const int Saturation1200HR = 10000;

		public const int NumberOfChannels = 14;

		public const int CounterChannelIndex = 12;

		public const int InfoByteChannelIndex = 13;

		public static readonly ECGSettings.Leads[] PhysicalLeads = new ECGSettings.Leads[8]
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

		public static readonly ECGSettings.Leads[] ComputedLeads = new ECGSettings.Leads[4]
		{
			ECGSettings.Leads.leadIII,
			ECGSettings.Leads.leadAVR,
			ECGSettings.Leads.leadAVL,
			ECGSettings.Leads.leadAVF
		};

		private readonly StationaryBuffer _ecgData;

		private readonly StationaryBuffer _ecgDataOrig;

		private int _head;

		private int _tail;

		private uint _lastError;

		private bool _isDisposed;

		public int NumberOfWaitingSamples
		{
			get
			{
				int numberOfWaitingSamples = _tail - _head;
				if (numberOfWaitingSamples < 0)
				{
					numberOfWaitingSamples += LengthOfBuffers;
				}
				return numberOfWaitingSamples;
			}
		}

		public uint LastError => _lastError;

		private static int LengthOfBuffers => 10000;

		public Driver()
		{
			_ecgData = new StationaryBuffer(14, LengthOfBuffers);
			_ecgDataOrig = new StationaryBuffer(14, LengthOfBuffers);
		}

		public static int GetChannelIndex(ECGSettings.Leads lead)
		{
			switch (lead)
			{
			case ECGSettings.Leads.firstLead:
				return 0;
			case ECGSettings.Leads.leadII:
				return 1;
			case ECGSettings.Leads.leadIII:
				return 2;
			case ECGSettings.Leads.leadAVR:
				return 3;
			case ECGSettings.Leads.leadAVL:
				return 4;
			case ECGSettings.Leads.leadAVF:
				return 5;
			case ECGSettings.Leads.leadV1:
				return 6;
			case ECGSettings.Leads.leadV2:
				return 7;
			case ECGSettings.Leads.leadV3:
				return 8;
			case ECGSettings.Leads.leadV4:
				return 9;
			case ECGSettings.Leads.leadV5:
				return 10;
			case ECGSettings.Leads.leadV6:
				return 11;
			default:
				return -1;
			}
		}

		public bool Start(BNC_MODE bncMode)
		{
			_lastError = NVECGUSBDLL.Init(8, 1, 1000, out var _, 1);
			if (_lastError != 0)
			{
				return false;
			}
			_lastError = NVECGUSBDLL.Start();
			if (_lastError != 0)
			{
				return false;
			}
			if (bncMode != BNC_MODE.NONE)
			{
				_lastError = NVECGUSBDLL.SetBNCOut((int)bncMode, 128, 4, 1);
				if (_lastError != 0)
				{
					NVECGUSBDLL.Stop();
					NVECGUSBDLL.Close();
					return false;
				}
			}
			_head = 0;
			_tail = 0;
			return true;
		}

		public bool FetchData()
		{
			_lastError = NVECGUSBDLL.ReadECGData(_ecgData, _ecgDataOrig, 14, out var newTail);
			if (_lastError == 0)
			{
				_tail = newTail;
				return true;
			}
			return false;
		}

		public int CopyData(short[,] target)
		{
			int lengthOfSource = LengthOfBuffers;
			int lengthOfTarget = target.GetLength(1);
			int numberOfWaitingSamples = NumberOfWaitingSamples;
			int numberOfCopiedSamples = Math.Min(lengthOfTarget, numberOfWaitingSamples);
			int newHead = (_head + numberOfCopiedSamples) % lengthOfSource;
			for (int i = 0; i < 14; i++)
			{
				int targetJ = 0;
				for (int j = _head; j != newHead; j = (j + 1) % lengthOfSource)
				{
					target[i, targetJ] = _ecgData.Buffer[i, j];
					targetJ++;
				}
			}
			_head = newHead;
			return numberOfCopiedSamples;
		}

		public bool Stop()
		{
			_lastError = NVECGUSBDLL.Stop();
			if (_lastError != 0)
			{
				return false;
			}
			NVECGUSBDLL.Close();
			return true;
		}

		public bool GetFirmwareRevision(out byte revision)
		{
			_lastError = NVECGUSBDLL.GetFwRev(out revision);
			if (_lastError == 0)
			{
				return true;
			}
			return false;
		}

		public void Dispose()
		{
			Dispose(isDisposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool isDisposing)
		{
			if (!_isDisposed)
			{
				_ecgData.Dispose();
				_ecgDataOrig.Dispose();
				_isDisposed = true;
			}
		}

		~Driver()
		{
			Dispose(isDisposing: false);
		}
	}
}
