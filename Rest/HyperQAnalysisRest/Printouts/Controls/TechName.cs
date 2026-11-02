using System.Windows.Forms;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class TechName : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string techName = string.Empty;
			Text = techName.Trim();
			return true;
		}
	}
}
