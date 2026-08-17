using System.Text;
using System.Windows.Forms;
using BSPResources;
using HyperQAnalysis.Settings;

namespace HyperQAnalysis.Printouts.Controls
{
	internal class HyperQNumPosLabels : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string.Empty.Split('\n');
			HQHandler hQHandler = DataManager.GetInstance().HQHandler;
			int posLeadCount = 0;
			StringBuilder leadNamesBuilder = new StringBuilder();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				if (hQHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Positive)
				{
					string leadName = BSPAppSettings.LEAD_NAMES[i];
					leadNamesBuilder.Append(leadName);
					leadNamesBuilder.Append(", ");
					posLeadCount++;
				}
			}
			string leadList = string.Empty;
			if (leadNamesBuilder.Length > 2)
			{
				leadList = leadNamesBuilder.ToString(0, leadNamesBuilder.Length - 2);
			}
			string prefix = string.Empty;
			if (posLeadCount > 0)
			{
				prefix = Texts.HQPrintMsg;
			}
			Text = prefix + " " + leadList;
			return true;
		}
	}
}
