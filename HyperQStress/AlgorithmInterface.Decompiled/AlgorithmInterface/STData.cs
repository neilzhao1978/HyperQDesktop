using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
	public class STData : IDisposable
	{
		private int[][] _stChange;

		private int _type;

		private unsafe int* _leads;

		public int[][] STChange => _stChange;

		public unsafe STData()
		{
			_stChange = new int[12][];
			int* leads = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_leads = leads;
			GC.KeepAlive(this);
		}

		private unsafe void _007ESTData()
		{
			for (int i = 0; i < 12; i++)
			{
				_stChange[i] = null;
			}
			_stChange = null;
			global::_003CModule_003E.delete(_leads);
			GC.KeepAlive(this);
		}

		public unsafe void LoadData(global::STSummary* stSummary, global::STParams* stMat)
		{
			_type = *(int*)stSummary;
			for (int i = 0; i < 12; i++)
			{
				_stChange[i] = null;
				_stChange[i] = new int[*(int*)stMat];
				Marshal.Copy((IntPtr)(void*)(*(int*)((byte*)stMat + 4 + i * 4) + 4 * 0), _stChange[i], 0, *(int*)stMat);
				*(int*)((byte*)_leads + i * 4) = *(int*)((byte*)stSummary + 16 + i * 4);
			}
		}

		public new int GetType()
		{
			return _type;
		}

		public unsafe int GetLeadStatus(int lead)
		{
			return *(int*)((byte*)_leads + lead * 4);
		}

		public unsafe int GetLead(int lead)
		{
			return *(int*)((byte*)_leads + lead * 4);
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007ESTData();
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
