using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
	public class RCQData : IDisposable
	{
		private unsafe float* _diff;

		private unsafe float* _rel;

		private unsafe float* _nanRatio;

		private unsafe float* _SNR;

		private unsafe int* _dClass;

		private unsafe bool* _bAboveAbsThr;

		private int _interpretationType;

		private unsafe int* _maxDiffInd;

		private unsafe int* _minDiffInd;

		private unsafe float* _interpretationParam;

		private float minRelReduction;

		private float minAbsReduction;

		public unsafe RCQData()
		{
			float* diff = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_diff = diff;
			float* rel = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_rel = rel;
			float* nanRatio = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_nanRatio = nanRatio;
			float* sNR = (float*)global::_003CModule_003E.new_005B_005D(48u);
			_SNR = sNR;
			int* dClass = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_dClass = dClass;
			bool* bAboveAbsThr = (bool*)global::_003CModule_003E.new_005B_005D(12u);
			_bAboveAbsThr = bAboveAbsThr;
			float* interpretationParam = (float*)global::_003CModule_003E.new_005B_005D(12u);
			_interpretationParam = interpretationParam;
			int* maxDiffInd = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_maxDiffInd = maxDiffInd;
			int* minDiffInd = (int*)global::_003CModule_003E.new_005B_005D(48u);
			_minDiffInd = minDiffInd;
			GC.KeepAlive(this);
		}

		private unsafe void _007ERCQData()
		{
			global::_003CModule_003E.delete(_diff);
			global::_003CModule_003E.delete(_rel);
			global::_003CModule_003E.delete(_nanRatio);
			global::_003CModule_003E.delete(_SNR);
			global::_003CModule_003E.delete(_dClass);
			global::_003CModule_003E.delete(_bAboveAbsThr);
			global::_003CModule_003E.delete(_interpretationParam);
			global::_003CModule_003E.delete(_maxDiffInd);
			global::_003CModule_003E.delete(_minDiffInd);
			GC.KeepAlive(this);
		}

		public unsafe void LoadData(global::RCQSummary* rcqStruct)
		{
			_diff = (float*)rcqStruct;
			_rel = (float*)((byte*)rcqStruct + 48);
			_nanRatio = (float*)((byte*)rcqStruct + 96);
			_SNR = (float*)((byte*)rcqStruct + 144);
			_dClass = (int*)((byte*)rcqStruct + 192);
			_bAboveAbsThr = (bool*)((byte*)rcqStruct + 432);
			_interpretationType = *(int*)((byte*)rcqStruct + 452);
			_interpretationParam = (float*)((byte*)rcqStruct + 456);
			_maxDiffInd = (int*)((byte*)rcqStruct + 336);
			_minDiffInd = (int*)((byte*)rcqStruct + 384);
			minRelReduction = *(float*)((byte*)rcqStruct + 444);
			minAbsReduction = *(float*)((byte*)rcqStruct + 448);
		}

		public unsafe float GetDiff(int lead)
		{
			return *(float*)((byte*)_diff + lead * 4);
		}

		public unsafe float GetRel(int lead)
		{
			return *(float*)((byte*)_rel + lead * 4);
		}

		public unsafe int GetLeadStatus(int lead)
		{
			return *(int*)((byte*)_dClass + lead * 4);
		}

		public int GetInterpretationType()
		{
			return _interpretationType;
		}

		public unsafe float GetInterpretationAdjParam()
		{
			return *(float*)((byte*)_interpretationParam + 4 * 2);
		}

		public unsafe int GetMinDiffInd(int lead)
		{
			return *(int*)((byte*)_minDiffInd + lead * 4);
		}

		public unsafe int GetMaxDiffInd(int lead)
		{
			return *(int*)((byte*)_maxDiffInd + lead * 4);
		}

		public float GetMinRelReduction()
		{
			return minRelReduction;
		}

		public float GetMinAbsReduction()
		{
			return minAbsReduction;
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007ERCQData();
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
