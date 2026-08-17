using System;
using AlgorithmInterface;
using HyperQAnalysis.Events;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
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

		public override bool Load(string testID)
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
			float result = float.NaN;
			if (_hrTrend.ValData != null && index >= 0 && index < _hrTrend.ValData.Length)
			{
				result = _hrTrend.ValData[index];
			}
			return result;
		}

		public float GetNoisyHRData(int index)
		{
			float result = float.NaN;
			if (_hrTrend.NoisyData != null && index >= 0 && _hrTrend.NoisyData.Length > index)
			{
				result = _hrTrend.NoisyData[index];
			}
			return result;
		}

		public bool[] GetIsNoisy()
		{
			bool[] array = new bool[_numVals];
			for (int i = 0; i < _numVals; i++)
			{
				if (float.IsNaN(_hrTrend.ValData[i]))
				{
					array[i] = true;
				}
				else
				{
					array[i] = false;
				}
			}
			return array;
		}

		public float[] GetHRData()
		{
			return _hrTrend.ValData;
		}

		public float[] GetNoisyHRData()
		{
			return _hrTrend.NoisyData;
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
			float num = 0f;
			for (int i = 0; i < _numVals; i++)
			{
				float num2 = _hrTrend.NoisyData[i];
				if (num2 > num)
				{
					num = num2;
				}
			}
			return (int)num;
		}

		private void AddData(SegmentData segData)
		{
			if (segData == null)
			{
				int num = _hrTrend.ValData.Length;
				if (num < _numVals)
				{
					num = Math.Max(2 * num, _numVals);
					ReallocateSpace(num);
				}
				_hrTrend.ValData[_numVals - 1] = float.NaN;
				_hrTrend.NoisyData[_numVals - 1] = float.NaN;
			}
			else
			{
				int numSegment = segData.GetNumSegment();
				int num2 = _hrTrend.ValData.Length;
				if (num2 < Math.Max(_numVals, numSegment))
				{
					num2 = Math.Max(2 * num2, Math.Max(_numVals, numSegment));
					ReallocateSpace(num2);
				}
				while (numSegment > _numVals)
				{
					_hrTrend.ValData[_numVals - 1] = float.NaN;
					_hrTrend.NoisyData[_numVals - 1] = float.NaN;
					_numVals++;
				}
				float num3 = segData.GetHRVal();
				float num4 = segData.GetNoisyHRVal();
				if (num3 == (float)EngineSettings.ES_INVALID_HR)
				{
					num3 = float.NaN;
				}
				if (num4 == (float)EngineSettings.ES_INVALID_HR)
				{
					num4 = float.NaN;
				}
				_hrTrend.ValData[_numVals - 1] = num3;
				_hrTrend.NoisyData[_numVals - 1] = num4;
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
			int num = _hrTrend.ValData.Length;
			if (num < count)
			{
				float[] array = _hrTrend.ValData;
				float[] array2 = _hrTrend.NoisyData;
				Array.Resize(ref array, count);
				Array.Resize(ref array2, count);
				_hrTrend.ValData = array;
				_hrTrend.NoisyData = array2;
				for (int i = num; i < count; i++)
				{
					_hrTrend.ValData[i] = float.NaN;
					_hrTrend.NoisyData[i] = float.NaN;
				}
			}
		}
	}
}
