using System.Windows.Forms;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class Clinic : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string text = string.Empty;
			ClinicInfo clinicInfo = TestManager.GetInstance().ClinicInfo;
			if (clinicInfo != null && clinicInfo.Name != null)
			{
				text = clinicInfo.Name;
			}
			Text = text;
			return true;
		}
	}
}
