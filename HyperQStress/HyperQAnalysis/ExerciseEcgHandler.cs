using System;
using System.Collections;
using System.Runtime.InteropServices;
using AlgorithmInterface;
using HyperQAnalysis.Events;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class ExerciseEcgHandler : BaseDataHandler
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ExerciseEcgHandler));

		private const int SEGMENT_DURATION_IN_SEC = 10;

		private const int TEMPLATE_LENGTH = 500;

		private ExerciseEcg _exerciseEcg;

		private int _nSegment;

		public ExerciseEcg ExerciseEcgObj
		{
			get
			{
				return _exerciseEcg;
			}
			set
			{
				_exerciseEcg = value;
			}
		}

		public ExerciseEcgHandler()
		{
			try
			{
				if (_exerciseEcg == null)
				{
					base.Init();
					_nSegment = 0;
					_exerciseEcg = new ExerciseEcg();
					_exerciseEcg.InitMngFields();
					_exerciseEcg.preExerciseEcg = new float[500];
					_exerciseEcg.intraExerciseEcg = new float[500];
					_exerciseEcg.postExerciseEcg = new float[500];
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public override void Save()
		{
		}

		public override bool Load(string testID)
		{
			return true;
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is AnalyzedDataEvent)
			{
				AnalyzedDataEvent analyzedDataEvent = (AnalyzedDataEvent)e;
				if (analyzedDataEvent.SegmentData != null)
				{
					AddData(analyzedDataEvent.SegmentData);
				}
			}
		}

		private void AddData(SegmentData segmentData)
		{
			_nSegment = segmentData.GetNumSegment();
			SaveExerciseData();
		}

		private void SaveExerciseData()
		{
		}

		public ExerciseEcg GetExerciseEcgObj()
		{
			return _exerciseEcg;
		}

		public unsafe void calculate_excercise_ecg_parameters()
		{
			try
			{
				DataManager instance = DataManager.GetInstance();
				_ = instance.HQHandler.HQTrend.NumOfSamples;
				ArrayList allSingleAveData = instance.AveECGHandler.GetAllSingleAveData();
				if (allSingleAveData.Count <= 0)
				{
					return;
				}
				int num = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
				int eS_SIZE_AVE_ECG = EngineSettings.ES_SIZE_AVE_ECG;
				float[][] array = new float[num][];
				for (int i = 0; i < num; i++)
				{
					array[i] = new float[eS_SIZE_AVE_ECG];
				}
				int[] array2 = new int[num];
				int num2 = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
				int num3 = 5;
				int num4 = 0;
				foreach (SingleAveECGData item in allSingleAveData)
				{
					float[] data = item.Data;
					int num5 = data.Length;
					int[] numComplex = item.NumComplex;
					int num6 = 0;
					for (int j = num3 * EngineSettings.ES_SIZE_AVE_ECG; j < num5; j += num2)
					{
						fixed (float* ptr = &data[j])
						{
							Marshal.Copy((IntPtr)ptr, array[num4], 0, EngineSettings.ES_SIZE_AVE_ECG);
						}
						array2[num4] = numComplex[num3 + num6 * BSPAppSettings.NUM_LEADS];
						num4++;
						num6++;
					}
				}
				int startStress = TestManager.GetInstance().StartStress;
				int num7 = (int)Math.Max(0.0, Math.Round(1.0 * (double)startStress / 10.0));
				int num8 = 0;
				float[] array3 = new float[500];
				for (int k = 0; k < 500; k++)
				{
					array3[k] = 0f;
				}
				for (int l = 0; l < num7; l++)
				{
					if (array2[l] > 0)
					{
						for (int m = 0; m < 500; m++)
						{
							array3[m] += array[l][m];
							num8++;
						}
					}
				}
				if (num8 != 0)
				{
					for (int n = 0; n < 500; n++)
					{
						_exerciseEcg.preExerciseEcg[n] = array3[n] / (float)num8;
					}
				}
				float[] hRData = DataManager.GetInstance().HRHandler.GetHRData();
				int num9 = DataManager.GetInstance().HRHandler.GetHRData().Length;
				float num10 = 0f;
				int num11 = 0;
				if (num9 > 0)
				{
					num10 = hRData[0];
					num11 = 0;
					for (int num12 = 0; num12 < num9; num12++)
					{
						if (!double.IsNaN(hRData[num12]) && hRData[num12] > num10)
						{
							num10 = hRData[num12];
							num11 = num12;
						}
					}
				}
				num8 = 0;
				int num13 = 2;
				for (int num14 = 0; num14 < 500; num14++)
				{
					array3[num14] = 0f;
				}
				for (int num15 = num11 - num13; num15 < num11 + num13 + 1; num15++)
				{
					if (array2[num15] > 0)
					{
						for (int num16 = 0; num16 < 500; num16++)
						{
							array3[num16] += array[num15][num16];
							num8++;
						}
					}
				}
				if (num8 != 0)
				{
					for (int num17 = 0; num17 < 500; num17++)
					{
						_exerciseEcg.intraExerciseEcg[num17] = array3[num17] / (float)num8;
					}
				}
				int startRecovery = TestManager.GetInstance().StartRecovery;
				int num18 = (int)Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
				if (num9 - num18 < 3)
				{
					return;
				}
				float num19 = hRData[num18];
				int num20 = 0;
				for (int num21 = num18 + 1; num21 < num9; num21++)
				{
					if (!double.IsNaN(hRData[num21]) && hRData[num21] >= 40f && hRData[num21] <= 220f && num18 != 0 && (!double.IsNaN(num19) || hRData[num21] < num19))
					{
						num19 = hRData[num21];
						num20 = num21;
					}
				}
				for (int num22 = 0; num22 < 500; num22++)
				{
					_exerciseEcg.postExerciseEcg[num22] = array[num20][num22];
				}
				SaveExerciseData();
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}
	}
}
