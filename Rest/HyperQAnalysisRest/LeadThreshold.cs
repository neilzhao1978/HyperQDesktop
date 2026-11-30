using System;
using AlgorithmInterface;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRest
{
	// The 一级关注 (positive lead) threshold for the open test's patient.
	//
	// HQ_AGE_THRESHOLD 1 (default): the original analyzer's age curve, as HQHandler.GetNewThreshold
	// shipped and as the engine's own ICMIDiag.GetDiag still computes it, with the Rest engine
	// table's parameters:
	//   threshold = max(young - (young - HQ_RAZ_THRESHOLD) / (1 + e^(steepness * (centre - age))), HQ_RAZ_THRESHOLD)
	//   young = F221 (15), centre = F220 (50 years), steepness = F222 (10)
	// The curve is steep, so in practice it is a step: 15 up to 49 years, 11.5 at 50, the
	// HQ_RAZ_THRESHOLD (8) from 51. An unknown age (no birth date) counts as old.
	//
	// HQ_AGE_THRESHOLD 0: the fixed thresholds used from 2026-08-16 (when the centre was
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
				return AgeCurve(BSPAppSettings.HQ_RAZThreshold, TryGetParam(PARAM_AGE_CENTRE, DEFAULT_AGE_CENTRE));
			}
		}

		// The threshold behind HQHandler's lead status for a given base threshold (the current
		// setting, or a history entry's). With HQ_AGE_THRESHOLD off: the curve centred at 1 year,
		// exactly as HQHandler computed it from 2026-08-16.
		public static float LeadStatus(float razThreshold)
		{
			return AgeCurve(razThreshold, BSPAppSettings.HQ_AgeThreshold ? TryGetParam(PARAM_AGE_CENTRE, DEFAULT_AGE_CENTRE) : FIXED_AGE_CENTRE);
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
