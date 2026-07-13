using System.Windows.Forms;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class Clinic : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string clinicName = string.Empty;
			ClinicInfo clinicInfo = TestManager.GetInstance().ClinicInfo;
			if (clinicInfo != null && clinicInfo.Name != null)
			{
				clinicName = clinicInfo.Name;
			}
			Text = clinicName;
			return true;
		}
	}
}
