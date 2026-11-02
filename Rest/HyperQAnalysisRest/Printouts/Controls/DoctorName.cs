using System.Windows.Forms;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts.Controls
{
	public class DoctorName : Label, BasePrintControl
	{
		public bool PopulateData(HyperQWin appWin)
		{
			string physicianName = string.Empty;
			ClinicInfo clinicInfo = TestManager.GetInstance().ClinicInfo;
			if (clinicInfo != null && clinicInfo.PhysicianFirstName != null)
			{
				physicianName = clinicInfo.PhysicianFirstName;
			}
			Text = physicianName;
			return true;
		}
	}
}
