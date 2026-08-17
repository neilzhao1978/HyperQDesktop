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
					return false;
				}
				return bool.Parse(ConfigurationManager.AppSettings["showPlotIndicators"]);
			}
		}
	}
}
