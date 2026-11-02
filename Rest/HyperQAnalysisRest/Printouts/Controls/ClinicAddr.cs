using System.Windows.Forms;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class ClinicAddr : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string clinicAddress = string.Empty;
			ClinicInfo clinicInfo = TestManager.GetInstance().ClinicInfo;
			if (clinicInfo != null && clinicInfo.Address != null)
			{
				clinicAddress = clinicInfo.Address;
			}
			Text = clinicAddress;
			return true;
		}
	}
}
