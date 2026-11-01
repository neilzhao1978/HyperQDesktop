using System;
using System.Configuration;
using System.Globalization;
using System.IO;

namespace HyperQAnalysis.Settings
{
	// The lead graphs' display settings. Since 2026-10-31 they are lines of Config\bsp.properties,
	// so the GUI and the report CLIs (each with its own exe config) draw the same; the exe
	// config's former app settings are still read when a line is missing.
	public class BSPConfig
	{
		public const string SIGNIFICANT_REDUCTION_KEY = "HQ_SIGNIFICANT_REDUCTION";
		public const string PLOT_INDICATORS_KEY = "HQ_PLOT_INDICATORS";

		private static float? _significantReductionThr;
		private static bool? _showPlotIndicators;

		// A drop is labelled significant when it reaches this share of both positive thresholds.
		public static float SignificantReductionThr
		{
			get
			{
				if (!_significantReductionThr.HasValue)
				{
					string value = ReadProperty(SIGNIFICANT_REDUCTION_KEY) ?? ConfigurationManager.AppSettings["SignificantReductionThr"];
					_significantReductionThr = float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var threshold) ? threshold : 0.9f;
				}
				return _significantReductionThr.Value;
			}
		}

		// The min/max markers on the lead graphs.
		public static bool ShowPlotIndicators
		{
			get
			{
				if (!_showPlotIndicators.HasValue)
				{
					string value = (ReadProperty(PLOT_INDICATORS_KEY) ?? ConfigurationManager.AppSettings["showPlotIndicators"] ?? "1").Trim();
					_showPlotIndicators = value != "0" && !value.Equals("false", StringComparison.OrdinalIgnoreCase);
				}
				return _showPlotIndicators.Value;
			}
		}

		// The value of a "KEY value" line of ..\config\bsp.properties next to the exe; null when
		// missing or unreadable. Lines starting with # are comments.
		private static string ReadProperty(string key)
		{
			try
			{
				string propFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../config/bsp.properties");
				if (!File.Exists(propFile))
				{
					return null;
				}
				foreach (string line in File.ReadAllLines(propFile))
				{
					string trimmed = line.Trim();
					if (trimmed.StartsWith("#"))
					{
						continue;
					}
					int end = trimmed.IndexOfAny(new char[2] { ' ', '\t' });
					if (end > 0 && string.Equals(trimmed.Substring(0, end), key, StringComparison.OrdinalIgnoreCase))
					{
						string value = trimmed.Substring(end).Trim();
						return (value.Length == 0) ? null : value;
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}
	}
}
