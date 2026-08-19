using System;
using System.Runtime.CompilerServices;
using _003CCppImplementationDetails_003E;

namespace AlgorithmInterface
{
	public class ECGData
	{
		private int _leadSize;

		private int _numSamples;

		private unsafe float** _leads;

		private unsafe bool* _pacemakerIndicator;

		private DateTime _timeTag;

		public unsafe ECGData(int bufferSize)
		{
			_leadSize = bufferSize;
			float** leads = (float**)global::_003CModule_003E.new_005B_005D(48u);
			_leads = leads;
			float* ptr = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 0) = (int)ptr;
			float* ptr2 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4) = (int)ptr2;
			float* ptr3 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 2) = (int)ptr3;
			float* ptr4 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 3) = (int)ptr4;
			float* ptr5 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 4) = (int)ptr5;
			float* ptr6 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 5) = (int)ptr6;
			float* ptr7 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 6) = (int)ptr7;
			float* ptr8 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 7) = (int)ptr8;
			float* ptr9 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 8) = (int)ptr9;
			float* ptr10 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 9) = (int)ptr10;
			float* ptr11 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 10) = (int)ptr11;
			float* ptr12 = (float*)global::_003CModule_003E.new_005B_005D(((uint)bufferSize > 1073741823u) ? uint.MaxValue : ((uint)(bufferSize * 4)));
			*(int*)((byte*)_leads + 4 * 11) = (int)ptr12;
			bool* pacemakerIndicator = (bool*)global::_003CModule_003E.new_005B_005D((uint)bufferSize);
			_pacemakerIndicator = pacemakerIndicator;
			GC.KeepAlive(this);
		}

		public void SetTimeTag(DateTime timeTag)
		{
			_timeTag = timeTag;
		}

		public void SetNumSamples(int numSamples)
		{
			_numSamples = numSamples;
		}

		public DateTime GetTimeTag()
		{
			return _timeTag;
		}

		public unsafe float* GetLead(int lead)
		{
			return (float*)(int)(*(uint*)((byte*)_leads + lead * 4));
		}

		public int GetLeadSize()
		{
			return _leadSize;
		}

		public unsafe float** GetAllLeads()
		{
			return _leads;
		}

		public unsafe void OutToFile()
		{
			global::_iobuf* ptr = global::_003CModule_003E.fopen((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D1), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _003CCppImplementationDetails_003E._0024ArrayType_0024_0024_0024BY0CA_0040D _0024ArrayType_0024_0024_0024BY0CA_0040D);
			global::_003CModule_003E.sprintf((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D2), __arglist(_leadSize));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _003CCppImplementationDetails_003E._0024ArrayType_0024_0024_0024BY0CA_0040D _0024ArrayType_0024_0024_0024BY0CA_0040D2);
			global::_003CModule_003E.sprintf((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D2), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D3), __arglist(_numSamples));
			if (ptr != null)
			{
				global::_003CModule_003E.fputs((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D), ptr);
				global::_003CModule_003E.fputs((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D2), ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _003CCppImplementationDetails_003E._0024ArrayType_0024_0024_0024BY0CA_0040D _0024ArrayType_0024_0024_0024BY0CA_0040D3);
				for (int i = 0; i < _leadSize; i++)
				{
					global::_003CModule_003E.sprintf((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D3), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D4), __arglist(_pacemakerIndicator[i] ? 1 : 0));
					global::_003CModule_003E.fputs((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D3), ptr);
				}
				global::_003CModule_003E.fputs((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D5), ptr);
				global::_003CModule_003E.fputs((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D6), ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _003CCppImplementationDetails_003E._0024ArrayType_0024_0024_0024BY0CA_0040D _0024ArrayType_0024_0024_0024BY0CA_0040D4);
				for (int j = 0; j < 12; j++)
				{
					for (int k = 0; k < _leadSize; k++)
					{
						global::_003CModule_003E.sprintf((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D4), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D7), __arglist((double)(*(float*)(*(int*)((byte*)_leads + j * 4) + k * 4))));
						global::_003CModule_003E.fputs((sbyte*)(&_0024ArrayType_0024_0024_0024BY0CA_0040D4), ptr);
					}
					global::_003CModule_003E.fputs((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D8), ptr);
				}
				global::_003CModule_003E.fputs((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x78285910_002Eunnamed_002Dglobal_002D9), ptr);
				global::_003CModule_003E.fclose(ptr);
			}
			GC.KeepAlive(this);
		}

		public unsafe bool* GetPacemakerIndicator()
		{
			return _pacemakerIndicator;
		}

		public int GetNumSamples()
		{
			return _numSamples;
		}
	}
}
