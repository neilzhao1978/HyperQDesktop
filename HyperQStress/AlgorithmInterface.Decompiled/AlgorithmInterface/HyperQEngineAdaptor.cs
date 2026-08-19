using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using log4net;

namespace AlgorithmInterface
{
	public class HyperQEngineAdaptor : IDisposable
	{
		private static ILog _log = LogManager.GetLogger("HyperQEngineAdaptor");

		private static HyperQEngineAdaptor _adaptor = null;

		private unsafe global::BspAlgorithm* _algFunc;

		private unsafe global::SegmentDataStruct* _segmentStruct;

		private SegmentData _segmentData;

		private SegmentData _nullSegmentData;

		private ECGData _ecgData;

		private unsafe global::RCQSummary* _rcqStruct;

		private RCQData _rcqData;

		private unsafe global::CAvgEcg* _rcqAvgStruct;

		private unsafe global::ICMILead* _retICMILead;

		private RCQAvgECG _rcqAvgData;

		private STData _stData;

		private unsafe global::ICMISummary* _icmiSummary;

		private bool _isSuppressingPacemakerDetection;

		public int DecimationFactor => (int)(double)GetParam(7);

		public static HyperQEngineAdaptor GetInstance()
		{
			if (_adaptor == null)
			{
				_adaptor = new HyperQEngineAdaptor();
			}
			return _adaptor;
		}

		private unsafe void _007EHyperQEngineAdaptor()
		{
			global::BspAlgorithm* algFunc = _algFunc;
			if (algFunc != null)
			{
				void* ptr = global::_003CModule_003E.BspAlgorithm_002E__delDtor(algFunc, 1u);
			}
			else
			{
				void* ptr = null;
			}
			global::SegmentDataStruct* segmentStruct = _segmentStruct;
			if (segmentStruct != null)
			{
				void* ptr2 = global::_003CModule_003E.SegmentDataStruct_002E__delDtor(segmentStruct, 1u);
			}
			else
			{
				void* ptr2 = null;
			}
			SegmentData segmentData = _segmentData;
			if (segmentData != null)
			{
				((IDisposable)segmentData).Dispose();
				int num = 0;
			}
			else
			{
				int num = 0;
			}
			global::_003CModule_003E.delete(_rcqStruct);
			RCQData rcqData = _rcqData;
			if (rcqData != null)
			{
				((IDisposable)rcqData).Dispose();
				int num2 = 0;
			}
			else
			{
				int num2 = 0;
			}
			STData stData = _stData;
			if (stData != null)
			{
				((IDisposable)stData).Dispose();
				int num3 = 0;
			}
			else
			{
				int num3 = 0;
			}
			global::_003CModule_003E.delete(_retICMILead);
			global::CAvgEcg* rcqAvgStruct = _rcqAvgStruct;
			if (rcqAvgStruct != null)
			{
				void* ptr3 = global::_003CModule_003E.CAvgEcg_002E__delDtor(rcqAvgStruct, 1u);
			}
			else
			{
				void* ptr3 = null;
			}
			RCQAvgECG rcqAvgData = _rcqAvgData;
			if (rcqAvgData != null)
			{
				((IDisposable)rcqAvgData).Dispose();
				int num4 = 0;
			}
			else
			{
				int num4 = 0;
			}
			global::_003CModule_003E.delete(_icmiSummary);
			GC.KeepAlive(this);
		}

		public unsafe void StartTest([MarshalAs(UnmanagedType.U1)] bool isSuppressingPacemakerDetection)
		{
			_isSuppressingPacemakerDetection = isSuppressingPacemakerDetection;
			global::_003CModule_003E.BspAlgorithm_002EInitiateParams(_algFunc);
			_segmentData.Init();
			GC.KeepAlive(this);
		}

		public unsafe void StartRecordingTest()
		{
			global::_003CModule_003E.BspAlgorithm_002EInitiateRecording(_algFunc);
			_segmentData.Init();
			GC.KeepAlive(this);
		}

		public unsafe void ResetAnalysisCalc()
		{
			global::_003CModule_003E.BspAlgorithm_002EReset(_algFunc);
			GC.KeepAlive(this);
		}

		public void StopTest()
		{
		}

		public unsafe void SetData(ECGData ecg)
		{
			int numSamples = ecg.GetNumSamples();
			bool* pacemakerIndicator = ecg.GetPacemakerIndicator();
			if (!_isSuppressingPacemakerDetection)
			{
				global::_003CModule_003E.memset(pacemakerIndicator, 0, (uint)numSamples);
			}
			_ecgData = ecg;
			global::_003CModule_003E.BspAlgorithm_002ESetData(_algFunc, ecg.GetAllLeads(), numSamples, pacemakerIndicator);
			GC.KeepAlive(this);
		}

		public unsafe void GetProcessedData(ECGData ecg, int filters)
		{
			if (!_isSuppressingPacemakerDetection)
			{
				filters |= 8;
			}
			global::_003CModule_003E.BspAlgorithm_002EGetData(_algFunc, ecg.GetAllLeads(), ecg.GetNumSamples(), filters, ecg.GetPacemakerIndicator());
			GC.KeepAlive(this);
		}

		public unsafe SegmentData GetAnalyzedData()
		{
			int num = global::_003CModule_003E.BspAlgorithm_002EAnalyzeData(_algFunc, _segmentStruct);
			if (num >= 0)
			{
				_segmentData.LoadData(_segmentStruct);
				GC.KeepAlive(this);
				return _segmentData;
			}
			GC.KeepAlive(this);
			return _nullSegmentData;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool SetParam(int key, bool* value)
		{
			Exception ex = null;
			bool result;
			try
			{
				global::_003CModule_003E.BspAlgorithm_002ESetConfigProperty(_algFunc, key, value);
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			return result;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool SetParam(int key, float value)
		{
			Exception ex = null;
			bool result;
			try
			{
				global::_003CModule_003E.BspAlgorithm_002ESetConfigProperty(_algFunc, key, value);
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			return result;
		}

		public unsafe float GetParam(int key)
		{
			Exception ex = null;
			float result;
			try
			{
				return global::_003CModule_003E.BspAlgorithm_002EGetConfigProperty(_algFunc, key);
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = 0f;
			}
			return result;
		}

		public unsafe void SetTestType(int type)
		{
			Exception ex = null;
			try
			{
				global::_003CModule_003E.BspAlgorithm_002ESetTestType(_algFunc, type);
				if (type == 3)
				{
					global::CAvgEcg* ptr = (global::CAvgEcg*)global::_003CModule_003E.@new(52u);
					global::CAvgEcg* rcqAvgStruct;
					try
					{
						rcqAvgStruct = ((ptr != null) ? global::_003CModule_003E.CAvgEcg_002E_007Bctor_007D(ptr, true, true) : null);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.delete(ptr);
						throw;
					}
					_rcqAvgStruct = rcqAvgStruct;
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			GC.KeepAlive(this);
		}

		public unsafe void FilterData(float* ecg, int length, int filters, bool* pacemakerIndicator)
		{
			if (!_isSuppressingPacemakerDetection)
			{
				filters |= 8;
			}
			global::_003CModule_003E.BspAlgorithm_002EPreProcessLead(_algFunc, ecg, length, filters, pacemakerIndicator);
			GC.KeepAlive(this);
		}

		public unsafe void FilterData(float* ecg, int length, int filters)
		{
			global::_003CModule_003E.BspAlgorithm_002EPreProcessLead(_algFunc, ecg, length, filters, null);
			GC.KeepAlive(this);
		}

		public unsafe void FilterECGData(ECGData ecg, int filters)
		{
			for (int i = 0; i < 11; i++)
			{
				global::_003CModule_003E.BspAlgorithm_002EPreProcessLead(_algFunc, ecg.GetLead(i), ecg.GetNumSamples(), filters, null);
			}
			float* lead = ecg.GetLead(11);
			bool* pacemakerIndicator = ecg.GetPacemakerIndicator();
			int num = filters;
			if (!_isSuppressingPacemakerDetection)
			{
				num = filters | 8;
			}
			global::_003CModule_003E.BspAlgorithm_002EPreProcessLead(_algFunc, lead, ecg.GetNumSamples(), num, pacemakerIndicator);
			GC.KeepAlive(this);
		}

		public unsafe void SetTestInfo(float onset, float offset, float maxPredictedHR)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out global::TestInfo testInfo);
			*(float*)(&testInfo) = onset;
			System.Runtime.CompilerServices.Unsafe.As<global::TestInfo, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref testInfo, 4)) = offset;
			System.Runtime.CompilerServices.Unsafe.As<global::TestInfo, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref testInfo, 8)) = (int)(double)maxPredictedHR;
			global::_003CModule_003E.BspAlgorithm_002ESetTestInfo(_algFunc, &testInfo);
			GC.KeepAlive(this);
		}

		public unsafe void GetTestInfo(float* onset, float* offset)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out global::TestInfo testInfo);
			global::_003CModule_003E.BspAlgorithm_002EGetTestInfo(_algFunc, &testInfo);
			*onset = *(float*)(&testInfo);
			*offset = System.Runtime.CompilerServices.Unsafe.As<global::TestInfo, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref testInfo, 4));
			GC.KeepAlive(this);
		}

		public unsafe void SetOnlineDisplay([MarshalAs(UnmanagedType.U1)] bool value)
		{
			global::_003CModule_003E.BspAlgorithm_002ESetOnlineDisplay(_algFunc, value);
			GC.KeepAlive(this);
		}

		public unsafe RCQData GetRCQ()
		{
			global::_003CModule_003E.BspAlgorithm_002EGetRCQ(_algFunc, _rcqStruct);
			_rcqData.LoadData(_rcqStruct);
			GC.KeepAlive(this);
			return _rcqData;
		}

		public unsafe RCQData RecalcRCQ(float[][] rms, float[][] noiseRMS, float[] hr, int[] qrsPos, float onset, float offset, float targetHR, int numSamples)
		{
			float** ptr = (float**)global::_003CModule_003E.new_005B_005D(48u);
			float** ptr2 = (float**)global::_003CModule_003E.new_005B_005D(48u);
			if (numSamples > 1000)
			{
				numSamples = 1000;
			}
			for (int i = 0; i < 12; i++)
			{
				IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)rms[i], 0);
				*(int*)((byte*)ptr + i * 4) = (int)(void*)intPtr;
				IntPtr intPtr2 = Marshal.UnsafeAddrOfPinnedArrayElement((Array)noiseRMS[i], 0);
				*(int*)((byte*)ptr2 + i * 4) = (int)(void*)intPtr2;
			}
			IntPtr intPtr3 = Marshal.UnsafeAddrOfPinnedArrayElement((Array)hr, 0);
			float* ptr3 = (float*)(void*)intPtr3;
			IntPtr intPtr4 = Marshal.UnsafeAddrOfPinnedArrayElement((Array)qrsPos, 0);
			int* ptr4 = (int*)(void*)intPtr4;
			global::_003CModule_003E.BspAlgorithm_002ERecalcRCQ(_algFunc, ptr, ptr2, ptr3, ptr4, onset, offset, targetHR, numSamples, _rcqStruct);
			_rcqData.LoadData(_rcqStruct);
			GC.KeepAlive(this);
			return _rcqData;
		}

		public unsafe STData RecalcST(float[][] stLevel, float[][] stSlope, float[][] stStd, short[][] stTWave, float onset, float offset, float targetHR, float peakHR, int numSamples, [MarshalAs(UnmanagedType.U1)] bool isRel)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out global::STParams sTParams);
			global::_003CModule_003E.STParams_002E_007Bctor_007D(&sTParams, 1000);
			STData stData;
			try
			{
				if (numSamples > 1000)
				{
					numSamples = 1000;
				}
				for (int i = 0; i < 12; i++)
				{
					IntPtr destination = (IntPtr)(void*)(System.Runtime.CompilerServices.Unsafe.As<global::STParams, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sTParams, 100), i * 4)) + 4 * 0);
					Marshal.Copy(stSlope[i], 0, destination, numSamples);
					IntPtr destination2 = (IntPtr)(void*)(System.Runtime.CompilerServices.Unsafe.As<global::STParams, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sTParams, 52), i * 4)) + 4 * 0);
					Marshal.Copy(stLevel[i], 0, destination2, numSamples);
					IntPtr destination3 = (IntPtr)(void*)(System.Runtime.CompilerServices.Unsafe.As<global::STParams, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sTParams, 148), i * 4)) + 4 * 0);
					Marshal.Copy(stStd[i], 0, destination3, numSamples);
					IntPtr destination4 = (IntPtr)(void*)(System.Runtime.CompilerServices.Unsafe.As<global::STParams, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sTParams, 196), i * 4)) + 2 * 0);
					Marshal.Copy(stTWave[i], 0, destination4, numSamples);
				}
				*(int*)(&sTParams) = numSamples;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out global::STSummary sTSummary);
				global::_003CModule_003E.BspAlgorithm_002EDiagnoseST(_algFunc, &sTParams, onset, offset, isRel, &sTSummary);
				_stData.LoadData(&sTSummary, &sTParams);
				GC.KeepAlive(this);
				stData = _stData;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((UIntPtr/*delegate*<void*, void>*/)(void*)(ulong)(UIntPtr/*delegate*<global::STParams*, void>*/)(&global::_003CModule_003E.STParams_002E_007Bdtor_007D), &sTParams);
				throw;
			}
			global::_003CModule_003E.STParams_002E_007Bdtor_007D(&sTParams);
			return stData;
		}

		public unsafe SegmentData RepeatAnalysis(float* aveEcg, int* aveNumComplex, float noiseHR)
		{
			*(float*)((byte*)_segmentStruct + 90628) = noiseHR;
			float* ptr = aveEcg;
			for (int i = 0; i < 12; i++)
			{
				*(int*)((byte*)_segmentStruct + 90576 + i * 4) = *(int*)((byte*)aveNumComplex + i * 4);
				global::_003CModule_003E.memcpy((byte*)_segmentStruct + i * 4000, ptr, 4000u);
				ptr += 1000;
			}
			global::_003CModule_003E.BspAlgorithm_002ERepeatAnalysis(_algFunc, _segmentStruct);
			_segmentData.LoadData(_segmentStruct);
			GC.KeepAlive(this);
			return _segmentData;
		}

		public unsafe RCQAvgECG RecalcRCQWithNoiseRed(float[][] aveEcg, int[] numQRS, int numSamples, int* qrs)
		{
			int num = numSamples;
			float** ptr = (float**)global::_003CModule_003E.new_005B_005D(((uint)num > 1073741823u) ? uint.MaxValue : ((uint)(num * 4)));
			int num2 = numSamples;
			int* ptr2 = (int*)global::_003CModule_003E.new_005B_005D(((uint)num2 > 1073741823u) ? uint.MaxValue : ((uint)(num2 * 4)));
			if (numSamples > 1000)
			{
				numSamples = 1000;
			}
			for (int i = 0; i < numSamples; i++)
			{
				IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)aveEcg[i], 0);
				*(int*)((byte*)ptr + i * 4) = (int)(void*)intPtr;
				*(int*)((byte*)ptr2 + i * 4) = numQRS[i];
			}
			global::_003CModule_003E.BspAlgorithm_002ENoiseControledHQ(_algFunc, ptr, ptr2, numSamples, qrs, _rcqAvgStruct);
			_rcqAvgData.LoadData(_rcqAvgStruct);
			GC.KeepAlive(this);
			return _rcqAvgData;
		}

		public unsafe RCQAvgECG CalcICMI(float[][] aveEcg, int[] numQRS, int numSamples, int* qrs)
		{
			int num = numSamples;
			float** ptr = (float**)global::_003CModule_003E.new_005B_005D(((uint)num > 1073741823u) ? uint.MaxValue : ((uint)(num * 4)));
			int num2 = numSamples;
			int* ptr2 = (int*)global::_003CModule_003E.new_005B_005D(((uint)num2 > 1073741823u) ? uint.MaxValue : ((uint)(num2 * 4)));
			if (numSamples > 1000)
			{
				numSamples = 1000;
			}
			for (int i = 0; i < numSamples; i++)
			{
				IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)aveEcg[i], 0);
				*(int*)((byte*)ptr + i * 4) = (int)(void*)intPtr;
				*(int*)((byte*)ptr2 + i * 4) = numQRS[i];
			}
			global::_003CModule_003E.BspAlgorithm_002ENoiseControledHQ(_algFunc, ptr, ptr2, numSamples, qrs, _rcqAvgStruct);
			global::_003CModule_003E.BspAlgorithm_002EGetICMILead(_algFunc, _rcqAvgStruct, _retICMILead);
			_rcqAvgData.LoadData(_rcqAvgStruct, _retICMILead);
			GC.KeepAlive(this);
			return _rcqAvgData;
		}

		public unsafe int GetICMIDiagnosis(ICMIData[] icmiData)
		{
			for (int i = 0; i < 12; i++)
			{
				*(float*)((byte*)_icmiSummary + i * 20) = icmiData[i].GetRel();
				*(float*)((byte*)_icmiSummary + i * 20 + 4) = icmiData[i].GetAbs();
				*(float*)((byte*)_icmiSummary + i * 20 + 8) = icmiData[i].GetNoise();
				*(int*)((byte*)_icmiSummary + i * 20 + 12) = icmiData[i].GetMinNoiseIndx();
				*(int*)((byte*)_icmiSummary + i * 20 + 16) = icmiData[i].GetLeadStatus();
			}
			bool flag = global::_003CModule_003E.BspAlgorithm_002EGetICMIDiag(_algFunc, _icmiSummary);
			int result = 0;
			if (flag)
			{
				for (int j = 0; j < 12; j++)
				{
					icmiData[j].SetLeadStatus(*(int*)((byte*)_icmiSummary + j * 20 + 16));
				}
				result = *(int*)((byte*)_icmiSummary + 244);
			}
			GC.KeepAlive(this);
			return result;
		}

		public unsafe int GetICMIDiagnosisFinal(ICMIData[] icmiData)
		{
			for (int i = 0; i < 12; i++)
			{
				*(float*)((byte*)_icmiSummary + i * 20) = icmiData[i].GetRel();
				*(float*)((byte*)_icmiSummary + i * 20 + 4) = icmiData[i].GetAbs();
				*(float*)((byte*)_icmiSummary + i * 20 + 8) = icmiData[i].GetNoise();
				*(int*)((byte*)_icmiSummary + i * 20 + 12) = icmiData[i].GetMinNoiseIndx();
				*(int*)((byte*)_icmiSummary + i * 20 + 16) = icmiData[i].GetLeadStatus();
			}
			bool flag = global::_003CModule_003E.BspAlgorithm_002EGetICMIDiag(_algFunc, _icmiSummary);
			int result = 0;
			if (true)
			{
				for (int j = 0; j < 12; j++)
				{
					icmiData[j].SetLeadStatus(*(int*)((byte*)_icmiSummary + j * 20 + 16));
				}
				result = *(int*)((byte*)_icmiSummary + 244);
			}
			GC.KeepAlive(this);
			return result;
		}

		public unsafe int GetAbsROI(int* ROI)
		{
			int result = global::_003CModule_003E.BspAlgorithm_002EGetROI(_algFunc, ROI, false);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe int GetRelROI(int* ROI)
		{
			int result = global::_003CModule_003E.BspAlgorithm_002EGetROI(_algFunc, ROI, true);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe void SetRelROI(int* ROI)
		{
			global::_003CModule_003E.BspAlgorithm_002ESetROI(_algFunc, ROI, true);
			GC.KeepAlive(this);
		}

		public int GetPeakSingleECG()
		{
			return (int)(double)GetParam(15);
		}

		public int GetPeakLongECG()
		{
			return (int)((double)GetParam(17) / (double)GetParam(7));
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool IsValidRestECG(int leadNum)
		{
			bool result = global::_003CModule_003E.BspAlgorithm_002EisValidRestECG(_algFunc, leadNum);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe void BuildMultiCycleAveECG(float* aveECG, int numSamples, float* MultiCycle, int numSamplesMultiCycle)
		{
			global::_003CModule_003E.BspAlgorithm_002EMultiCycleECG(_algFunc, aveECG, numSamples, MultiCycle, numSamplesMultiCycle);
			GC.KeepAlive(this);
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool IsValidLead(int leadNum)
		{
			bool result = global::_003CModule_003E.BspAlgorithm_002EisValidLead(_algFunc, leadNum, 0);
			GC.KeepAlive(this);
			return result;
		}

		public unsafe void GetLeadStatus(bool* status)
		{
			global::_003CModule_003E.BspAlgorithm_002EchkDataQuality(_algFunc, status);
			GC.KeepAlive(this);
		}

		public unsafe void PlayAudioSignal(float* data, int numSamples, int leadNum)
		{
			global::_003CModule_003E.PlayAudio(data, numSamples, 1000);
			GC.KeepAlive(this);
		}

		private unsafe HyperQEngineAdaptor()
		{
			string text = null;
			base._002Ector();
			text = Directory.GetCurrentDirectory();
			sbyte* ptr = (sbyte*)Marshal.StringToHGlobalAnsi(text + "\\Log").ToPointer();
			global::BspAlgorithm* ptr2 = (global::BspAlgorithm*)global::_003CModule_003E.@new(412104u);
			global::BspAlgorithm* algFunc;
			try
			{
				algFunc = ((ptr2 != null) ? global::_003CModule_003E.BspAlgorithm_002E_007Bctor_007D(ptr2, ptr, 1000) : null);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr2);
				throw;
			}
			_algFunc = algFunc;
			global::SegmentDataStruct* ptr3 = (global::SegmentDataStruct*)global::_003CModule_003E.@new(90648u);
			global::SegmentDataStruct* segmentStruct;
			try
			{
				IntPtr intPtr;
				if (ptr3 == null)
				{
					intPtr = (IntPtr)0;
				}
				else
				{
					// IL initblk instruction
					System.Runtime.CompilerServices.Unsafe.InitBlock(ptr3, 0, 90648);
					intPtr = (IntPtr)global::_003CModule_003E.SegmentDataStruct_002E_007Bctor_007D(ptr3);
				}
				segmentStruct = (global::SegmentDataStruct*)intPtr;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr3);
				throw;
			}
			_segmentStruct = segmentStruct;
			_segmentData = new SegmentData();
			global::RCQSummary* ptr4 = (global::RCQSummary*)global::_003CModule_003E.@new(468u);
			global::RCQSummary* rcqStruct;
			if (ptr4 != null)
			{
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlock(ptr4, 0, 468);
				rcqStruct = ptr4;
			}
			else
			{
				rcqStruct = null;
			}
			_rcqStruct = rcqStruct;
			_rcqData = new RCQData();
			_stData = new STData();
			global::CAvgEcg* ptr5 = (global::CAvgEcg*)global::_003CModule_003E.@new(52u);
			global::CAvgEcg* rcqAvgStruct;
			try
			{
				rcqAvgStruct = ((ptr5 != null) ? global::_003CModule_003E.CAvgEcg_002E_007Bctor_007D(ptr5, false, false) : null);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr5);
				throw;
			}
			_rcqAvgStruct = rcqAvgStruct;
			global::ICMILead* ptr6 = (global::ICMILead*)global::_003CModule_003E.@new(20u);
			global::ICMILead* retICMILead;
			if (ptr6 != null)
			{
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlock(ptr6, 0, 20);
				retICMILead = ptr6;
			}
			else
			{
				retICMILead = null;
			}
			_retICMILead = retICMILead;
			_rcqAvgData = new RCQAvgECG();
			global::ICMISummary* ptr7 = (global::ICMISummary*)global::_003CModule_003E.@new(248u);
			global::ICMISummary* icmiSummary;
			if (ptr7 != null)
			{
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlock(ptr7, 0, 248);
				icmiSummary = ptr7;
			}
			else
			{
				icmiSummary = null;
			}
			_icmiSummary = icmiSummary;
			GC.KeepAlive(this);
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				_007EHyperQEngineAdaptor();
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
