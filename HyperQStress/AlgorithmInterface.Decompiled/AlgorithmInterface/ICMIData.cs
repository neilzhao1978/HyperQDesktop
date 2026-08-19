using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
	public class ICMIData : IDisposable
	{
		private float _abs;

		private float _rel;

		private float _noise;

		private int _minNoiseIndx;

		private int _dClass;

		private void _007EICMIData()
		{
		}

		public unsafe void LoadData(global::ICMILead* icmiStruct)
		{
			_abs = *(float*)((byte*)icmiStruct + 4);
			_rel = *(float*)icmiStruct;
			_noise = *(float*)((byte*)icmiStruct + 8);
			_minNoiseIndx = *(int*)((byte*)icmiStruct + 12);
			_dClass = *(int*)((byte*)icmiStruct + 16);
		}

		public float GetRel()
		{
			return _rel;
		}

		public void SetRel(float val)
		{
			_rel = val;
		}

		public float GetAbs()
		{
			return _abs;
		}

		public void SetAbs(float val)
		{
			_abs = val;
		}

		public float GetNoise()
		{
			return _noise;
		}

		public void SetNoise(float val)
		{
			_noise = val;
		}

		public int GetMinNoiseIndx()
		{
			return _minNoiseIndx;
		}

		public void SetMinNoiseIndx(int val)
		{
			_minNoiseIndx = val;
		}

		public int GetLeadStatus()
		{
			return _dClass;
		}

		public void SetLeadStatus(int val)
		{
			_dClass = val;
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007EICMIData();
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
