using System.Configuration;

namespace HyperQAnalysis.Settings
{
	public class BSPConfig
	{
		public static float SignificantReductionThr
		{
			get
			{
				if (ConfigurationManager.AppSettings["SignificantReductionThr"] == null)
				{
					return 1f;
				}
				return float.Parse(ConfigurationManager.AppSettings["SignificantReductionThr"]);
			}
		}

		public static bool ShowPlotIndicators
		{
			get
			{
				if (ConfigurationManager.AppSettings["showPlotIndicators"] == null)
				{
					// Report hosts without this setting use the same indicators as the GUI.
					return true;
				}
				return bool.Parse(ConfigurationManager.AppSettings["showPlotIndicators"]);
			}
		}
	}
}
