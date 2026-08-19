using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
	public class SegmentData : IDisposable
	{
		private unsafe float** _aveECG;

		private unsafe float** _longECG;

		private unsafe float* _STValAbs;

		private unsafe float* _STValRel;

		private unsafe float* _STSlope;

		private unsafe short* _STTWave;

		private unsafe float* _STstd;

		private unsafe int* _STChangeAbs;

		private unsafe int* _STChangeRel;

		private unsafe float* _HQrms;

		private unsafe float* _HQNoise;

		private unsafe float** _HQMap;

		private unsafe int* _numComplex;

		private float _hrVal;

		private float _noisyHRVal;

		private int _numSegment;

		private unsafe int* _arrhythmiaTime;

		private unsafe int* _arrhythmiaType;

		public unsafe SegmentData()
		{
			int num = 1000;
			int num2 = 375;
			float** aveECG = (float**)global::_003CModule_003E.new_005B_005D(48u);
			_aveECG = aveECG;
			int num3 = num;
			float* ptr = (float*)global::_003CModule_003E.new_005B_005D(((uint)num3 > 1073741823u) ? uint.MaxValue : ((uint)(num3 * 4)));
			*(int*)((byte*)_aveECG + 4 * 0) = (int)ptr;
			int num4 = num;
			float* ptr2 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num4 > 1073741823u) ? uint.MaxValue : ((uint)(num4 * 4)));
			*(int*)((byte*)_aveECG + 4) = (int)ptr2;
			int num5 = num;
			float* ptr3 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num5 > 1073741823u) ? uint.MaxValue : ((uint)(num5 * 4)));
			*(int*)((byte*)_aveECG + 4 * 2) = (int)ptr3;
			int num6 = num;
			float* ptr4 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num6 > 1073741823u) ? uint.MaxValue : ((uint)(num6 * 4)));
			*(int*)((byte*)_aveECG + 4 * 3) = (int)ptr4;
			int num7 = num;
			float* ptr5 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num7 > 1073741823u) ? uint.MaxValue : ((uint)(num7 * 4)));
			*(int*)((byte*)_aveECG + 4 * 4) = (int)ptr5;
			int num8 = num;
			float* ptr6 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num8 > 1073741823u) ? uint.MaxValue : ((uint)(num8 * 4)));
			*(int*)((byte*)_aveECG + 4 * 5) = (int)ptr6;
			int num9 = num;
			float* ptr7 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num9 > 1073741823u) ? uint.MaxValue : ((uint)(num9 * 4)));
			*(int*)((byte*)_aveECG + 4 * 6) = (int)ptr7;
			int num10 = num;
			float* ptr8 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num10 > 1073741823u) ? uint.MaxValue : ((uint)(num10 * 4)));
			*(int*)((byte*)_aveECG + 4 * 7) = (int)ptr8;
			int num11 = num;
			float* ptr9 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num11 > 1073741823u) ? uint.MaxValue : ((uint)(num11 * 4)));
			*(int*)((byte*)_aveECG + 4 * 8) = (int)ptr9;
			int num12 = num;
			float* ptr10 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num12 > 1073741823u) ? uint.MaxValue : ((uint)(num12 * 4)));
			*(int*)((byte*)_aveECG + 4 * 9) = (int)ptr10;
			int num13 = num;
			float* ptr11 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num13 > 1073741823u) ? uint.MaxValue : ((uint)(num13 * 4)));
			*(int*)((byte*)_aveECG + 4 * 10) = (int)ptr11;
			int num14 = num;
			float* ptr12 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num14 > 1073741823u) ? uint.MaxValue : ((uint)(num14 * 4)));
			*(int*)((byte*)_aveECG + 4 * 11) = (int)ptr12;
			float** longECG = (float**)global::_003CModule_003E.new_005B_005D(48u);
			_longECG = longECG;
			int num15 = num2;
			float* ptr13 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num15 > 1073741823u) ? uint.MaxValue : ((uint)(num15 * 4)));
			*(int*)((byte*)_longECG + 4 * 0) = (int)ptr13;
			int num16 = num2;
			float* ptr14 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num16 > 1073741823u) ? uint.MaxValue : ((uint)(num16 * 4)));
			*(int*)((byte*)_longECG + 4) = (int)ptr14;
			int num17 = num2;
			float* ptr15 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num17 > 1073741823u) ? uint.MaxValue : ((uint)(num17 * 4)));
			*(int*)((byte*)_longECG + 4 * 2) = (int)ptr15;
			int num18 = num2;
			float* ptr16 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num18 > 1073741823u) ? uint.MaxValue : ((uint)(num18 * 4)));
			*(int*)((byte*)_longECG + 4 * 3) = (int)ptr16;
			int num19 = num2;
			float* ptr17 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num19 > 1073741823u) ? uint.MaxValue : ((uint)(num19 * 4)));
			*(int*)((byte*)_longECG + 4 * 4) = (int)ptr17;
			int num20 = num2;
			float* ptr18 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num20 > 1073741823u) ? uint.MaxValue : ((uint)(num20 * 4)));
			*(int*)((byte*)_longECG + 4 * 5) = (int)ptr18;
			int num21 = num2;
			float* ptr19 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num21 > 1073741823u) ? uint.MaxValue : ((uint)(num21 * 4)));
			*(int*)((byte*)_longECG + 4 * 6) = (int)ptr19;
			int num22 = num2;
			float* ptr20 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num22 > 1073741823u) ? uint.MaxValue : ((uint)(num22 * 4)));
			*(int*)((byte*)_longECG + 4 * 7) = (int)ptr20;
			int num23 = num2;
			float* ptr21 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num23 > 1073741823u) ? uint.MaxValue : ((uint)(num23 * 4)));
			*(int*)((byte*)_longECG + 4 * 8) = (int)ptr21;
			int num24 = num2;
			float* ptr22 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num24 > 1073741823u) ? uint.MaxValue : ((uint)(num24 * 4)));
			*(int*)((byte*)_longECG + 4 * 9) = (int)ptr22;
			int num25 = num2;
			float* ptr23 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num25 > 1073741823u) ? uint.MaxValue : ((uint)(num25 * 4)));
			*(int*)((byte*)_longECG + 4 * 10) = (int)ptr23;
			int num26 = num2;
			float* ptr24 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num26 > 1073741823u) ? uint.MaxValue : ((uint)(num26 * 4)));
			*(int*)((byte*)_longECG + 4 * 11) = (int)ptr24;
			float** hQMap = (float**)global::_003CModule_003E.new_005B_005D(48u);
			_HQMap = hQMap;
			int num27 = num2;
			float* ptr25 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num27 > 1073741823u) ? uint.MaxValue : ((uint)(num27 * 4)));
			*(int*)((byte*)_HQMap + 4 * 0) = (int)ptr25;
			int num28 = num2;
			float* ptr26 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num28 > 1073741823u) ? uint.MaxValue : ((uint)(num28 * 4)));
			*(int*)((byte*)_HQMap + 4) = (int)ptr26;
			int num29 = num2;
			float* ptr27 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num29 > 1073741823u) ? uint.MaxValue : ((uint)(num29 * 4)));
			*(int*)((byte*)_HQMap + 4 * 2) = (int)ptr27;
			int num30 = num2;
			float* ptr28 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num30 > 1073741823u) ? uint.MaxValue : ((uint)(num30 * 4)));
			*(int*)((byte*)_HQMap + 4 * 3) = (int)ptr28;
			int num31 = num2;
			float* ptr29 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num31 > 1073741823u) ? uint.MaxValue : ((uint)(num31 * 4)));
			*(int*)((byte*)_HQMap + 4 * 4) = (int)ptr29;
			int num32 = num2;
			float* ptr30 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num32 > 1073741823u) ? uint.MaxValue : ((uint)(num32 * 4)));
			*(int*)((byte*)_HQMap + 4 * 5) = (int)ptr30;
			int num33 = num2;
			float* ptr31 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num33 > 1073741823u) ? uint.MaxValue : ((uint)(num33 * 4)));
			*(int*)((byte*)_HQMap + 4 * 6) = (int)ptr31;
			int num34 = num2;
			float* ptr32 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num34 > 1073741823u) ? uint.MaxValue : ((uint)(num34 * 4)));
			*(int*)((byte*)_HQMap + 4 * 7) = (int)ptr32;
			int num35 = num2;
			float* ptr33 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num35 > 1073741823u) ? uint.MaxValue : ((uint)(num35 * 4)));
			*(int*)((byte*)_HQMap + 4 * 8) = (int)ptr33;
			int num36 = num2;
			float* ptr34 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num36 > 1073741823u) ? uint.MaxValue : ((uint)(num36 * 4)));
			*(int*)((byte*)_HQMap + 4 * 9) = (int)ptr34;
			int num37 = num2;
			float* ptr35 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num37 > 1073741823u) ? uint.MaxValue : ((uint)(num37 * 4)));
			*(int*)((byte*)_HQMap + 4 * 10) = (int)ptr35;
			int num38 = num2;
			float* ptr36 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num38 > 1073741823u) ? uint.MaxValue : ((uint)(num38 * 4)));
			*(int*)((byte*)_HQMap + 4 * 11) = (int)ptr36;
			int* numComplex = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_numComplex = numComplex;
			float* sTValAbs = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_STValAbs = sTValAbs;
			float* sTValRel = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_STValRel = sTValRel;
			float* sTSlope = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_STSlope = sTSlope;
			float* sTstd = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_STstd = sTstd;
			short* sTTWave = (short*)global::_003CModule_003E.new_005B_005D(24u);
			_STTWave = sTTWave;
			int* sTChangeAbs = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_STChangeAbs = sTChangeAbs;
			int* sTChangeRel = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_STChangeRel = sTChangeRel;
			float* hQrms = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_HQrms = hQrms;
			float* hQNoise = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_HQNoise = hQNoise;
			int* arrhythmiaTime = (int*)global::_003CModule_003E.new_005B_005D(40u);
			_arrhythmiaTime = arrhythmiaTime;
			int* arrhythmiaType = (int*)global::_003CModule_003E.new_005B_005D(40u);
			_arrhythmiaType = arrhythmiaType;
			GC.KeepAlive(this);
		}

		private unsafe void _007ESegmentData()
		{
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 0)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 2)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 3)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 5)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 6)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 7)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 8)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 9)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 10)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_aveECG + 4 * 11)));
			global::_003CModule_003E.delete(_aveECG);
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 0)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 2)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 3)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 5)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 6)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 7)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 8)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 9)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 10)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_longECG + 4 * 11)));
			global::_003CModule_003E.delete(_longECG);
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 0)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 2)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 3)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 4)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 5)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 6)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 7)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 8)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 9)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 10)));
			global::_003CModule_003E.delete((void*)(int)(*(uint*)((byte*)_HQMap + 4 * 11)));
			global::_003CModule_003E.delete(_HQMap);
			global::_003CModule_003E.delete(_numComplex);
			global::_003CModule_003E.delete(_STValAbs);
			global::_003CModule_003E.delete(_STValRel);
			global::_003CModule_003E.delete(_STSlope);
			global::_003CModule_003E.delete(_STstd);
			global::_003CModule_003E.delete(_STTWave);
			global::_003CModule_003E.delete(_STChangeAbs);
			global::_003CModule_003E.delete(_STChangeRel);
			global::_003CModule_003E.delete(_HQrms);
			global::_003CModule_003E.delete(_HQNoise);
			global::_003CModule_003E.delete(_arrhythmiaTime);
			global::_003CModule_003E.delete(_arrhythmiaType);
			GC.KeepAlive(this);
		}

		public void Init()
		{
			_numSegment = 0;
		}

		public unsafe float* GetAveECGData(int lead)
		{
			return (float*)(int)(*(uint*)((byte*)_aveECG + lead * 4));
		}

		public unsafe int GetNumComplex(int lead)
		{
			return *(int*)((byte*)_numComplex + lead * 4);
		}

		public unsafe float* GetLongAveECGData(int lead)
		{
			return (float*)(int)(*(uint*)((byte*)_longECG + lead * 4));
		}

		public unsafe float GetSTDataAbs(int lead)
		{
			return *(float*)((byte*)_STValAbs + lead * 4);
		}

		public unsafe float GetSTDataRel(int lead)
		{
			return *(float*)((byte*)_STValRel + lead * 4);
		}

		public unsafe float GetSTSlope(int lead)
		{
			return *(float*)((byte*)_STSlope + lead * 4);
		}

		public unsafe short GetSTTWave(int lead)
		{
			return *(short*)((byte*)_STTWave + lead * 2);
		}

		public unsafe float GetSTstd(int lead)
		{
			return *(float*)((byte*)_STstd + lead * 4);
		}

		public unsafe int GetSTChangeAbs(int lead)
		{
			return *(int*)((byte*)_STChangeAbs + lead * 4);
		}

		public unsafe int GetSTChangeRel(int lead)
		{
			return *(int*)((byte*)_STChangeRel + lead * 4);
		}

		public unsafe float GetRMSData(int lead)
		{
			return *(float*)((byte*)_HQrms + lead * 4);
		}

		public unsafe float GetNoiseRMSData(int lead)
		{
			return *(float*)((byte*)_HQNoise + lead * 4);
		}

		public unsafe float* GetRMSMap(int lead)
		{
			return (float*)(int)(*(uint*)((byte*)_HQMap + lead * 4));
		}

		public float GetHRVal()
		{
			return _hrVal;
		}

		public float GetNoisyHRVal()
		{
			return _noisyHRVal;
		}

		public int GetNumSegment()
		{
			return _numSegment;
		}

		public void SetNumSegment(int num)
		{
			_numSegment = num;
		}

		public int GetTime()
		{
			return _numSegment * 10;
		}

		public unsafe void LoadData(global::SegmentDataStruct* segmentStruct)
		{
			for (int i = 0; i < 12; i++)
			{
				*(int*)((byte*)_aveECG + i * 4) = (int)((byte*)segmentStruct + i * 4000);
				*(int*)((byte*)_numComplex + i * 4) = *(int*)((byte*)segmentStruct + 90576 + i * 4);
				*(int*)((byte*)_longECG + i * 4) = (int)((byte*)segmentStruct + 48000 + i * 1500);
				*(float*)((byte*)_STValAbs + i * 4) = *(float*)((byte*)segmentStruct + 66000 + i * 40);
				*(float*)((byte*)_STValRel + i * 4) = *(float*)((byte*)segmentStruct + 66000 + i * 40 + 12);
				*(float*)((byte*)_STSlope + i * 4) = *(float*)((byte*)segmentStruct + 66000 + i * 40 + 24);
				*(float*)((byte*)_STstd + i * 4) = *(float*)((byte*)segmentStruct + 66000 + i * 40 + 32);
				*(short*)((byte*)_STTWave + i * 2) = *(short*)((byte*)segmentStruct + 66000 + i * 40 + 36);
				*(int*)((byte*)_STChangeAbs + i * 4) = *(int*)((byte*)segmentStruct + 66000 + i * 40 + 4);
				*(int*)((byte*)_STChangeRel + i * 4) = *(int*)((byte*)segmentStruct + 66000 + i * 40 + 16);
				*(float*)((byte*)_HQrms + i * 4) = *(float*)((byte*)segmentStruct + 66480 + i * 2008 + 2000);
				*(float*)((byte*)_HQNoise + i * 4) = *(float*)((byte*)segmentStruct + 66480 + i * 2008 + 2004);
				*(int*)((byte*)_HQMap + i * 4) = (int)((byte*)segmentStruct + 66480 + i * 2008);
			}
			_hrVal = *(float*)((byte*)segmentStruct + 90624);
			_noisyHRVal = *(float*)((byte*)segmentStruct + 90628);
			int num = *(int*)((byte*)segmentStruct + 90640);
			for (int j = 0; j < 10; j++)
			{
				int num2 = *(int*)(*(int*)((byte*)segmentStruct + 90632) + j * 4);
				int num3 = *(int*)(*(int*)((byte*)segmentStruct + 90636) + j * 4);
				if (j >= num)
				{
					num2 = -1;
				}
				*(int*)((byte*)_arrhythmiaTime + j * 4) = num2;
				*(int*)((byte*)_arrhythmiaType + j * 4) = num3;
			}
			_numSegment++;
		}

		public unsafe int* ArrhythmiaDetect()
		{
			return _arrhythmiaTime;
		}

		public unsafe int* ArrhythmiaType()
		{
			return _arrhythmiaType;
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007ESegmentData();
			}
			else
			{
				base.Finalize();
			}
		}

		public virtual sealed void Dispose()
		{
			Dispose(A_0: true);
			GC.SuppressFinalize(this);
		}
	}
}
