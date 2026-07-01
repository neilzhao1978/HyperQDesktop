using System.Windows.Forms;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class ClinicAddr : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string text = string.Empty;
			ClinicInfo clinicInfo = TestManager.GetInstance().ClinicInfo;
			if (clinicInfo != null && clinicInfo.Address != null)
			{
				text = clinicInfo.Address;
			}
			Text = text;
			return true;
		}
	}
}
