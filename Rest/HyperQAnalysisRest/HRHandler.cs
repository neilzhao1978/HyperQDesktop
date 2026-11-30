using System;
using AlgorithmInterface;
using HyperQAnalysisRest.Events;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class HRHandler : BaseDataHandler
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(HRHandler));
		private HRTrend _hrTrend;

		public HRTrend HRTrend
		{
			get
			{
				return _hrTrend;
			}
			set
			{
				_hrTrend = value;
				_numVals = _hrTrend.NumOfSamples;
			}
		}

		public override bool Init()
		{
			base.Init();
			ReallocateSpace(BaseDataHandler.MAX_DATA_LEN);
			for (int i = 0; i < BaseDataHandler.MAX_DATA_LEN; i++)
			{
				_hrTrend.ValData[i] = float.NaN;
				_hrTrend.NoisyData[i] = float.NaN;
			}
			return true;
		}

		public bool Load(string testID)
		{
			return true;
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is AnalyzedDataEvent)
			{
				SegmentData segmentData = ((AnalyzedDataEvent)e).SegmentData;
				AddData(segmentData);
			}
		}

		public override void Save()
		{
		}

		public float GetHRData(int index)
		{
			float hrValue = float.NaN;
			if (_hrTrend.ValData != null && index >= 0 && index < _hrTrend.ValData.Length)
			{
				hrValue = _hrTrend.ValData[index];
			}
			return hrValue;
		}

		public float GetNoisyHRData(int index)
		{
			float noisyHrValue = float.NaN;
			if (_hrTrend.NoisyData != null && index >= 0 && _hrTrend.NoisyData.Length > index)
			{
				noisyHrValue = _hrTrend.NoisyData[index];
			}
			return noisyHrValue;
		}

		public bool[] GetIsNoisy()
		{
			bool[] isNoisy = new bool[_numVals];
			for (int i = 0; i < _numVals; i++)
			{
				if (float.IsNaN(_hrTrend.ValData[i]))
				{
					isNoisy[i] = true;
				}
				else
				{
					isNoisy[i] = false;
				}
			}
			return isNoisy;
		}

		public float[] GetHRData()
		{
			return _hrTrend.ValData;
		}

		public float[] GetNoisyHRData()
		{
			return _hrTrend.NoisyData;
		}

		// A block's heart rate outside this range is taken as a detection error.
		private const float MIN_VALID_HR = 30f;
		private const float MAX_VALID_HR = 230f;

		// The test's heart rate: the mean of the analyzed blocks' heart rates (one per 10 s
		// block), leaving out blocks without one (NaN: noisy, no beats) and implausible values.
		// 0 when there is none, e.g. a _bsp written before 2026-11-29 that has no HR trend.
		// Shown as 心率 on the main window and as 静息心率 in the print form.
		public float GetAverageHR()
		{
			if (_hrTrend?.ValData == null)
			{
				return 0f;
			}
			double sum = 0.0;
			int count = 0;
			int length = Math.Min(_numVals, _hrTrend.ValData.Length);
			for (int i = 0; i < length; i++)
			{
				float hrValue = _hrTrend.ValData[i];
				if (float.IsNaN(hrValue) || float.IsInfinity(hrValue) || hrValue < MIN_VALID_HR || hrValue > MAX_VALID_HR)
				{
					continue;
				}
				sum += hrValue;
				count++;
			}
			return (count == 0) ? 0f : (float)(sum / count);
		}

		public int GetAlgTargetHR()
		{
			int patientAge = TestManager.GetInstance().GetPatientAge();
			patientAge = Math.Max(0, patientAge);
			if (patientAge > 150)
			{
				patientAge = 0;
			}
			return 220 - patientAge;
		}

		public int GetMaxHR()
		{
			float maxHR = 0f;
			for (int i = 0; i < _numVals; i++)
			{
				float noisyHrValue = _hrTrend.NoisyData[i];
				if (noisyHrValue > maxHR)
				{
					maxHR = noisyHrValue;
				}
			}
			return (int)maxHR;
		}

		private void AddData(SegmentData segData)
		{
			if (segData == null)
			{
				int capacity = _hrTrend.ValData.Length;
				if (capacity < _numVals)
				{
					capacity = Math.Max(2 * capacity, _numVals);
					ReallocateSpace(capacity);
				}
				_hrTrend.ValData[_numVals - 1] = float.NaN;
				_hrTrend.NoisyData[_numVals - 1] = float.NaN;
			}
			else
			{
				int numSegment = segData.GetNumSegment();
				int capacity = _hrTrend.ValData.Length;
				if (capacity < Math.Max(_numVals, numSegment))
				{
					capacity = Math.Max(2 * capacity, Math.Max(_numVals, numSegment));
					ReallocateSpace(capacity);
				}
				while (numSegment > _numVals)
				{
					_hrTrend.ValData[_numVals - 1] = float.NaN;
					_hrTrend.NoisyData[_numVals - 1] = float.NaN;
					_numVals++;
				}
				float hrVal = segData.GetHRVal();
				float noisyHrVal = segData.GetNoisyHRVal();
				if (hrVal == (float)EngineSettings.ES_INVALID_HR)
				{
					hrVal = float.NaN;
				}
				if (noisyHrVal == (float)EngineSettings.ES_INVALID_HR)
				{
					noisyHrVal = float.NaN;
				}
				_hrTrend.ValData[_numVals - 1] = hrVal;
				_hrTrend.NoisyData[_numVals - 1] = noisyHrVal;
			}
			_numVals++;
			_hrTrend.NumOfSamples = _numVals;
		}

		private void ReallocateSpace(int count)
		{
			if (_hrTrend == null)
			{
				_hrTrend = new HRTrend();
				_hrTrend.ValData = new float[count];
				_hrTrend.NoisyData = new float[count];
			}
			int currentLength = _hrTrend.ValData.Length;
			if (currentLength < count)
			{
				float[] valData = _hrTrend.ValData;
				float[] noisyData = _hrTrend.NoisyData;
				Array.Resize(ref valData, count);
				Array.Resize(ref noisyData, count);
				_hrTrend.ValData = valData;
				_hrTrend.NoisyData = noisyData;
				for (int i = currentLength; i < count; i++)
				{
					_hrTrend.ValData[i] = float.NaN;
					_hrTrend.NoisyData[i] = float.NaN;
				}
			}
		}
	}
}
