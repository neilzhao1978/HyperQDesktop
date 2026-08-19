using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace BSPAccess
{
	public class Driver : IDisposable
	{
		public const int NumberOfChannels = 8;

		private unsafe USBDriver* _driver;

		public unsafe Driver()
		{
			USBDriver* ptr = (USBDriver*)global::_003CModule_003E.@new(108u);
			USBDriver* driver;
			try
			{
				driver = ((ptr == null) ? null : global::_003CModule_003E.USBDriver_002E_007Bctor_007D(ptr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr);
				throw;
			}
			_driver = driver;
			GC.KeepAlive(this);
		}

		private unsafe void _007EDriver()
		{
			USBDriver* driver = _driver;
			if (driver != null)
			{
				global::_003CModule_003E.USBDriver_002E_007Bdtor_007D(driver);
				global::_003CModule_003E.delete(driver);
			}
			GC.KeepAlive(this);
		}

		private unsafe void _0021Driver()
		{
			USBDriver* driver = _driver;
			if (driver != null)
			{
				global::_003CModule_003E.USBDriver_002E_007Bdtor_007D(driver);
				global::_003CModule_003E.delete(driver);
			}
			GC.KeepAlive(this);
		}

		public unsafe Status Open()
		{
			Status result = ConvertStatusCode(global::_003CModule_003E.USBDriver_002EOpen(_driver));
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status Start(DeviceSetup setup)
		{
			int digitalOut = (setup.IsDigitalOutputActive ? ((int)setup.SyncLead) : 0);
			int analogOut = (setup.IsAnalogOutputActive ? ((int)setup.SyncLead) : 0);
			Status result = ConvertStatusCode(global::_003CModule_003E.USBDriver_002EStartSampling(_driver, digitalOut, analogOut, setup.DeviceSamplingRate, setup.DeviceResolution, setup.IsPacemakerDetectorActive ? 1 : 0, setup.IsLeadCheckActive ? 1 : 0));
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status Stop()
		{
			Status result = ConvertStatusCode(global::_003CModule_003E.USBDriver_002EStop(_driver));
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status Close()
		{
			Status result = ConvertStatusCode(global::_003CModule_003E.USBDriver_002EClose(_driver));
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status Reset()
		{
			Status result = ConvertStatusCode(global::_003CModule_003E.USBDriver_002EReset(_driver));
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status Read(int[,] ecgBuffer, SampleStatus[] statusBuffer, uint numberOfRequestedSamples, out uint numberOfRetrievedSamples)
		{
			fixed (int* pointerToEcgBuffer = &ecgBuffer[0, 0])
			{
				int i = 0;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY07PAH pointersToChannels);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint count);
				while (true)
				{
					fixed (int* p = &ecgBuffer[i, 0])
					{
						*(int*)((ref *(_003F*)(i * 4)) + (ref *(_003F*)(&pointersToChannels))) = (int)p;
						i++;
						if (i >= 8)
						{
							fixed (SampleStatus* pointerToStatusBuffer = &statusBuffer[0])
							{
								byte* pointerToStatusBytes = (byte*)pointerToStatusBuffer;
								int status = global::_003CModule_003E.USBDriver_002ERead(_driver, (int**)(&pointersToChannels), pointerToStatusBytes, numberOfRequestedSamples, &count);
								numberOfRetrievedSamples = ((status == 0) ? count : 0u);
								Status result = ConvertStatusCode(status);
								GC.KeepAlive(this);
								return result;
							}
						}
					}
				}
			}
		}

		public unsafe Status GetRevision(out DeviceRevision revision)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Revision nativeRevision);
			int status = global::_003CModule_003E.USBDriver_002EGetCardRevision(_driver, &nativeRevision);
			if (status == 0)
			{
				revision = new DeviceRevision(*(int*)(&nativeRevision), System.Runtime.CompilerServices.Unsafe.As<Revision, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeRevision, 4)), System.Runtime.CompilerServices.Unsafe.As<Revision, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeRevision, 8)), System.Runtime.CompilerServices.Unsafe.As<Revision, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeRevision, 12)));
			}
			else
			{
				revision = null;
			}
			Status result = ConvertStatusCode(status);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status GetError(out SamErrorCode samErrorCode, out ImErrorCode imErrorCode)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out DeviceErrorCodes errorCodes);
			int status = global::_003CModule_003E.USBDriver_002EGetError(_driver, &errorCodes);
			if (status == 0)
			{
				samErrorCode = *(SamErrorCode*)(&errorCodes);
				imErrorCode = System.Runtime.CompilerServices.Unsafe.As<DeviceErrorCodes, ImErrorCode>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref errorCodes, 2));
			}
			else
			{
				samErrorCode = SamErrorCode.None;
				imErrorCode = ImErrorCode.None;
			}
			Status result = ConvertStatusCode(status);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status GetFtdiVersion(out FtdiVersionNumbers version)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out global::FtdiVersionNumbers nativeVersion);
			int status = global::_003CModule_003E.USBDriver_002EGetFtdiVersion(_driver, &nativeVersion);
			if (status == 0)
			{
				version = new FtdiVersionNumbers(new FtdiVersionNumbers.VersionNumber(*(byte*)(&nativeVersion), System.Runtime.CompilerServices.Unsafe.As<global::FtdiVersionNumbers, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeVersion, 1)), System.Runtime.CompilerServices.Unsafe.As<global::FtdiVersionNumbers, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeVersion, 2))), new FtdiVersionNumbers.VersionNumber(System.Runtime.CompilerServices.Unsafe.As<global::FtdiVersionNumbers, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeVersion, 3)), System.Runtime.CompilerServices.Unsafe.As<global::FtdiVersionNumbers, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeVersion, 4)), System.Runtime.CompilerServices.Unsafe.As<global::FtdiVersionNumbers, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeVersion, 5))));
			}
			else
			{
				version = null;
			}
			Status result = ConvertStatusCode(status);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe Status GetFtdiStatus(out uint numberOfBufferedBytes, out FtdiModemStatusWord modemStatus)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out FtdiStatus nativeStatus);
			int status = global::_003CModule_003E.USBDriver_002EGetFtdiStatus(_driver, &nativeStatus);
			if (status == 0)
			{
				numberOfBufferedBytes = *(uint*)(&nativeStatus);
				modemStatus = System.Runtime.CompilerServices.Unsafe.As<FtdiStatus, FtdiModemStatusWord>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref nativeStatus, 4));
			}
			else
			{
				numberOfBufferedBytes = 0u;
				modemStatus = FtdiModemStatusWord.None;
			}
			Status result = ConvertStatusCode(status);
			GC.KeepAlive(this);
			return result;
		}

		private static Status ConvertStatusCode(int status)
		{
			switch (status)
			{
			case 0:
				return Status.Ok;
			case 1:
				return Status.DeviceNotOpened;
			case 2:
				return Status.IOError;
			case 3:
				return Status.InvalidParameter;
			case 4:
				return Status.DeviceNotOpenedForWrite;
			case 5:
				return Status.FailedToWriteDevice;
			case 6:
				return Status.FailedToReadDevice;
			case 7:
				return Status.InvalidArgs;
			case 8:
				return Status.NotSupported;
			case 9:
				return Status.Error;
			default:
				return Status.Undefined;
			}
		}

		[HandleProcessCorruptedStateExceptions]
		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007EDriver();
				return;
			}
			try
			{
				_0021Driver();
			}
			finally
			{
				base.Finalize();
			}
		}

		public virtual sealed void Dispose()
		{
			Dispose(A_0: true);
			GC.SuppressFinalize(this);
		}

		~Driver()
		{
			Dispose(A_0: false);
		}
	}
}
