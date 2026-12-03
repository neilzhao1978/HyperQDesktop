using System;
using AlgorithmInterface;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRest
{
	// The 一级关注 (positive lead) threshold for the open test's patient.
	//
	// HQ_AGE_THRESHOLD 1: the 共识标准, a step with the Rest engine table's parameters:
	// F221 (15) below F220 (50) years, HQ_RAZ_THRESHOLD (8) from 50 on (never below HQ_RAZ_THRESHOLD).
	// Until 2026-12-03 it was the original analyzer's curve (HQHandler.GetNewThreshold as shipped,
	// the engine's own ICMIDiag.GetDiag),
	//   max(young - (young - HQ_RAZ_THRESHOLD) / (1 + e^(F222 (10) * (centre - age))), HQ_RAZ_THRESHOLD),
	// which gave 11.5 at exactly 50 and differed from the step by under 0.001 at 49 and 51.
	// An unknown age (no birth date) counts as old.
	//
	// HQ_AGE_THRESHOLD 0 (default since 2026-12-03, also when missing; 企业标准): the fixed thresholds used from 2026-08-16 (when the centre was
	// hard-coded to 1 year) to 2026-11-26: HQ_RAZ_THRESHOLD for every patient older than 1.
	//
	// HQHandler (lead status ICMIClassType, positive-lead count, HF curve colour), LeadConcerns
	// (检查结果 line, print form 一级 / 二级关注, 心肌缺血程度) and the report captions all ask here.
	// The 二级关注 lower bound HQ_BORDERLINE stays fixed in both modes.
	public static class LeadThreshold
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LeadThreshold));

		private const int PARAM_AGE_CENTRE = 220;

		private const int PARAM_YOUNG_THRESHOLD = 221;

		private const int PARAM_STEEPNESS = 222;

		private const int DEFAULT_AGE_CENTRE = 50;

		private const int DEFAULT_YOUNG_THRESHOLD = 15;

		private const int DEFAULT_STEEPNESS = 10;

		// The centre of the fixed mode's curve (2026-08-16 to 2026-11-26).
		private const float FIXED_AGE_CENTRE = 1f;

		// Logged once per run: the age curve could not be computed and the plain threshold was used.
		private static bool _fallbackLogged;

		// The 一级关注 threshold the lead lists, the print form and the report captions use. With
		// HQ_AGE_THRESHOLD off it is HQ_RAZ_THRESHOLD itself, as before.
		public static float Primary
		{
			get
			{
				if (!BSPAppSettings.HQ_AgeThreshold)
				{
					return BSPAppSettings.HQ_RAZThreshold;
				}
				return AgeStep(BSPAppSettings.HQ_RAZThreshold);
			}
		}

		// The age curve's parameters, for the print form's explanation of the standard (2026-12-03):
		// the 一级关注 threshold below AgeCentre years (15) and the age it switches at (50).
		public static float YoungThreshold => TryGetParam(PARAM_YOUNG_THRESHOLD, DEFAULT_YOUNG_THRESHOLD);

		public static float AgeCentre => TryGetParam(PARAM_AGE_CENTRE, DEFAULT_AGE_CENTRE);

		// The threshold behind HQHandler's lead status for a given base threshold (the current
		// setting, or a history entry's). With HQ_AGE_THRESHOLD off: the curve centred at 1 year,
		// exactly as HQHandler computed it from 2026-08-16.
		public static float LeadStatus(float razThreshold)
		{
			return BSPAppSettings.HQ_AgeThreshold ? AgeStep(razThreshold) : AgeCurve(razThreshold, FIXED_AGE_CENTRE);
		}

		// 共识标准 (2026-12-03): F221 (15) below F220 (50) years, the base threshold from F220 on,
		// so a 50-year-old is at 8 % like the standard says (the curve gave 11.5 at exactly 50).
		// Never below the base threshold. An unknown age is huge (no birth date) and counts as old.
		private static float AgeStep(float razThreshold)
		{
			int patientAge = TestManager.GetInstance().GetPatientAge();
			if ((float)patientAge < AgeCentre)
			{
				return Math.Max(YoungThreshold, razThreshold);
			}
			return razThreshold;
		}

		private static float AgeCurve(float razThreshold, float ageCentre)
		{
			float steepness = TryGetParam(PARAM_STEEPNESS, DEFAULT_STEEPNESS);
			float youngThreshold = TryGetParam(PARAM_YOUNG_THRESHOLD, DEFAULT_YOUNG_THRESHOLD);
			int patientAge = TestManager.GetInstance().GetPatientAge();
			float threshold = Math.Max(youngThreshold - (youngThreshold - razThreshold) / (1f + (float)Math.Exp(steepness * (ageCentre - (float)patientAge))), razThreshold);
			// Math.Max passes a NaN through, and "rel >= NaN" is false for every lead, which made
			// every 一级关注 lead a 二级关注 one (orange, never red) on a reopened test.
			if (float.IsNaN(threshold) || float.IsInfinity(threshold))
			{
				LogFallback("age-adjusted threshold is " + threshold + ", using HQ_RAZ_THRESHOLD " + razThreshold);
				return razThreshold;
			}
			return threshold;
		}

		private static float TryGetParam(int key, int defaultVal)
		{
			try
			{
				// The managed engine answers NaN, not an exception, for a parameter its current
				// table lacks (the Stress table has no 220-222): use the default then as well.
				float value = HyperQEngineAdaptor.GetInstance().GetParam(key);
				if (float.IsNaN(value) || float.IsInfinity(value))
				{
					LogFallback("engine parameter " + key + " is " + value + ", using " + defaultVal);
					return defaultVal;
				}
				return value;
			}
			catch
			{
				return defaultVal;
			}
		}

		private static void LogFallback(string message)
		{
			if (!_fallbackLogged)
			{
				_fallbackLogged = true;
				_log.Warn("Lead threshold: " + message + " (logged once)");
			}
		}
	}
}
