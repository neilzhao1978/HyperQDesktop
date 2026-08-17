using System.Windows.Forms;

namespace HyperQAnalysis.Printouts.Controls
{
	public class TechName : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string empty = string.Empty;
			Text = empty.Trim();
			return true;
		}
	}
}
