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
			catch (Exception ex)
			{
				_log.Error(ex);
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
				DataManager dataManager = DataManager.GetInstance();
				_ = dataManager.HQHandler.HQTrend.NumOfSamples;
				ArrayList allSingleAveData = dataManager.AveECGHandler.GetAllSingleAveData();
				if (allSingleAveData.Count <= 0)
				{
					return;
				}
				int numBlocks = allSingleAveData.Count * AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT;
				int aveEcgSize = EngineSettings.ES_SIZE_AVE_ECG;
				float[][] aveEcgBlocks = new float[numBlocks][];
				for (int i = 0; i < numBlocks; i++)
				{
					aveEcgBlocks[i] = new float[aveEcgSize];
				}
				int[] complexCounts = new int[numBlocks];
				int leadBlockStride = EngineSettings.ES_SIZE_AVE_ECG * BSPAppSettings.NUM_LEADS;
				int leadIndex = 5;
				int blockIndex = 0;
				foreach (SingleAveECGData singleAveData in allSingleAveData)
				{
					float[] data = singleAveData.Data;
					int dataLength = data.Length;
					int[] numComplex = singleAveData.NumComplex;
					int segmentIndex = 0;
					for (int j = leadIndex * EngineSettings.ES_SIZE_AVE_ECG; j < dataLength; j += leadBlockStride)
					{
						fixed (float* dataPtr = &data[j])
						{
							Marshal.Copy((IntPtr)dataPtr, aveEcgBlocks[blockIndex], 0, EngineSettings.ES_SIZE_AVE_ECG);
						}
						complexCounts[blockIndex] = numComplex[leadIndex + segmentIndex * BSPAppSettings.NUM_LEADS];
						blockIndex++;
						segmentIndex++;
					}
				}
				int startStress = TestManager.GetInstance().StartStress;
				int preStressBlockCount = (int)Math.Max(0.0, Math.Round(1.0 * (double)startStress / 10.0));
				int accumCount = 0;
				float[] sumBuffer = new float[500];
				for (int k = 0; k < 500; k++)
				{
					sumBuffer[k] = 0f;
				}
				for (int l = 0; l < preStressBlockCount; l++)
				{
					if (complexCounts[l] > 0)
					{
						for (int m = 0; m < 500; m++)
						{
							sumBuffer[m] += aveEcgBlocks[l][m];
							accumCount++;
						}
					}
				}
				if (accumCount != 0)
				{
					for (int n = 0; n < 500; n++)
					{
						_exerciseEcg.preExerciseEcg[n] = sumBuffer[n] / (float)accumCount;
					}
				}
				float[] hRData = DataManager.GetInstance().HRHandler.GetHRData();
				int hrDataLength = DataManager.GetInstance().HRHandler.GetHRData().Length;
				float maxHR = 0f;
				int maxHRIndex = 0;
				if (hrDataLength > 0)
				{
					maxHR = hRData[0];
					maxHRIndex = 0;
					for (int hrIndex = 0; hrIndex < hrDataLength; hrIndex++)
					{
						if (!double.IsNaN(hRData[hrIndex]) && hRData[hrIndex] > maxHR)
						{
							maxHR = hRData[hrIndex];
							maxHRIndex = hrIndex;
						}
					}
				}
				accumCount = 0;
				int windowRadius = 2;
				for (int sampleIndex = 0; sampleIndex < 500; sampleIndex++)
				{
					sumBuffer[sampleIndex] = 0f;
				}
				for (int windowIndex = maxHRIndex - windowRadius; windowIndex < maxHRIndex + windowRadius + 1; windowIndex++)
				{
					if (complexCounts[windowIndex] > 0)
					{
						for (int sampleIndex = 0; sampleIndex < 500; sampleIndex++)
						{
							sumBuffer[sampleIndex] += aveEcgBlocks[windowIndex][sampleIndex];
							accumCount++;
						}
					}
				}
				if (accumCount != 0)
				{
					for (int sampleIndex = 0; sampleIndex < 500; sampleIndex++)
					{
						_exerciseEcg.intraExerciseEcg[sampleIndex] = sumBuffer[sampleIndex] / (float)accumCount;
					}
				}
				int startRecovery = TestManager.GetInstance().StartRecovery;
				int recoveryStartBlock = (int)Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
				if (hrDataLength - recoveryStartBlock < 3)
				{
					return;
				}
				float minHR = hRData[recoveryStartBlock];
				int minHRIndex = 0;
				for (int recoveryIndex = recoveryStartBlock + 1; recoveryIndex < hrDataLength; recoveryIndex++)
				{
					if (!double.IsNaN(hRData[recoveryIndex]) && hRData[recoveryIndex] >= 40f && hRData[recoveryIndex] <= 220f && recoveryStartBlock != 0 && (!double.IsNaN(minHR) || hRData[recoveryIndex] < minHR))
					{
						minHR = hRData[recoveryIndex];
						minHRIndex = recoveryIndex;
					}
				}
				for (int sampleIndex = 0; sampleIndex < 500; sampleIndex++)
				{
					_exerciseEcg.postExerciseEcg[sampleIndex] = aveEcgBlocks[minHRIndex][sampleIndex];
				}
				SaveExerciseData();
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}
	}
}
