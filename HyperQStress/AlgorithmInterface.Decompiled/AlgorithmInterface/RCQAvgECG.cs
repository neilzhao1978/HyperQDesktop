using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
	public class RCQAvgECG : IDisposable
	{
		private unsafe int* _numValidSegments;

		private unsafe int* _numInvalidSegments;

		private unsafe float* _rms;

		private unsafe float* _noise;

		private bool _isICMI;

		private unsafe float* _icmiRel;

		private unsafe float* _IcmiEnv;

		private unsafe float* _HF;

		private float _absICMI;

		private float _relICMI;

		private float _noiseICMI;

		private float _minICMINoiseIndx;

		private int _dClassICMI;

		public unsafe RCQAvgECG()
		{
			int num = 1000;
			int num2 = num;
			int* ptr = (int*)global::_003CModule_003E.new_005B_005D(((uint)num2 > 1073741823u) ? uint.MaxValue : ((uint)(num2 * 4)));
			int num3 = num;
			int* ptr2 = (int*)global::_003CModule_003E.new_005B_005D(((uint)num3 > 1073741823u) ? uint.MaxValue : ((uint)(num3 * 4)));
			int num4 = num;
			float* ptr3 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num4 > 1073741823u) ? uint.MaxValue : ((uint)(num4 * 4)));
			int num5 = num;
			float* ptr4 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num5 > 1073741823u) ? uint.MaxValue : ((uint)(num5 * 4)));
			int num6 = num;
			float* ptr5 = (float*)global::_003CModule_003E.new_005B_005D(((uint)num6 > 1073741823u) ? uint.MaxValue : ((uint)(num6 * 4)));
			int num7 = 500;
			int num8 = num7;
			_HF = (float*)global::_003CModule_003E.new_005B_005D(((uint)num8 > 1073741823u) ? uint.MaxValue : ((uint)(num8 * 4)));
			int num9 = num7;
			_IcmiEnv = (float*)global::_003CModule_003E.new_005B_005D(((uint)num9 > 1073741823u) ? uint.MaxValue : ((uint)(num9 * 4)));
			GC.KeepAlive(this);
		}

		private unsafe void _007ERCQAvgECG()
		{
			global::_003CModule_003E.delete(_numValidSegments);
			global::_003CModule_003E.delete(_numInvalidSegments);
			global::_003CModule_003E.delete(_rms);
			global::_003CModule_003E.delete(_noise);
			global::_003CModule_003E.delete(_icmiRel);
			global::_003CModule_003E.delete(_HF);
			global::_003CModule_003E.delete(_IcmiEnv);
			GC.KeepAlive(this);
		}

		public unsafe void LoadData(global::CAvgEcg* cAvg, global::ICMILead* icmiStruct)
		{
			_numValidSegments = (int*)(int)(*(uint*)cAvg);
			_numInvalidSegments = (int*)(int)(*(uint*)((byte*)cAvg + 4));
			_rms = (float*)(int)(*(uint*)((byte*)cAvg + 8));
			_noise = (float*)(int)(*(uint*)((byte*)cAvg + 12));
			_isICMI = ((byte*)cAvg)[29] != 0;
			if (_isICMI)
			{
				_icmiRel = (float*)(int)(*(uint*)((byte*)cAvg + 32));
				int num = *(int*)((byte*)icmiStruct + 12);
				if (num >= 0)
				{
					for (int i = 0; i < 500; i++)
					{
						*(float*)((byte*)_IcmiEnv + i * 4) = *(float*)(*(int*)(*(int*)((byte*)cAvg + 40) + num * 4) + i * 4);
						*(float*)((byte*)_HF + i * 4) = *(float*)(*(int*)(*(int*)((byte*)cAvg + 24) + num * 4) + i * 4);
					}
				}
				else
				{
					for (int j = 0; j < 500; j++)
					{
						*(float*)((byte*)_IcmiEnv + j * 4) = global::_003CModule_003E.std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
						*(float*)((byte*)_HF + j * 4) = global::_003CModule_003E.std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
					}
				}
			}
			_absICMI = *(float*)((byte*)icmiStruct + 4);
			_relICMI = *(float*)icmiStruct;
			_noiseICMI = *(float*)((byte*)icmiStruct + 8);
			_minICMINoiseIndx = *(int*)((byte*)icmiStruct + 12);
			_dClassICMI = *(int*)((byte*)icmiStruct + 16);
			GC.KeepAlive(this);
		}

		public unsafe void LoadData(global::CAvgEcg* cAvg)
		{
			_numValidSegments = (int*)(int)(*(uint*)cAvg);
			_numInvalidSegments = (int*)(int)(*(uint*)((byte*)cAvg + 4));
			_rms = (float*)(int)(*(uint*)((byte*)cAvg + 8));
			_noise = (float*)(int)(*(uint*)((byte*)cAvg + 12));
			_isICMI = ((byte*)cAvg)[29] != 0;
		}

		public unsafe float* GetRMS()
		{
			return _rms;
		}

		public unsafe float* GetNoiseRMS()
		{
			return _noise;
		}

		public unsafe float* GetIcmiEnv()
		{
			return _IcmiEnv;
		}

		public unsafe float* GetHFData()
		{
			return _HF;
		}

		public unsafe float* GetIcmiRel()
		{
			return _icmiRel;
		}

		public float GetRelICMI()
		{
			return _relICMI;
		}

		public float GetAbsICMI()
		{
			return _absICMI;
		}

		public float GetICMINoise()
		{
			return _noiseICMI;
		}

		public int GetMinNoiseIndx()
		{
			return (int)(double)_minICMINoiseIndx;
		}

		public int GetICMIStatus()
		{
			return _dClassICMI;
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007ERCQAvgECG();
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
