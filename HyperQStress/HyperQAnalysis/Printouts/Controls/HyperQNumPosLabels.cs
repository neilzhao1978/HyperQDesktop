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
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				if (hQHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Positive)
				{
					string value = BSPAppSettings.LEAD_NAMES[i];
					stringBuilder.Append(value);
					stringBuilder.Append(", ");
					num++;
				}
			}
			string text = string.Empty;
			if (stringBuilder.Length > 2)
			{
				text = stringBuilder.ToString(0, stringBuilder.Length - 2);
			}
			string text2 = string.Empty;
			if (num > 0)
			{
				text2 = Texts.HQPrintMsg;
			}
			Text = text2 + " " + text;
			return true;
		}
	}
}
