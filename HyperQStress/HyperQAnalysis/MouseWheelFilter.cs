using System.Windows.Forms;

namespace HyperQAnalysis
{
	internal class MouseWheelFilter : IMessageFilter
	{
		// Swallows the wheel for the main window only. The filter is process-wide, so it used
		// to stop the wheel in every other window too, e.g. the print plugin's 报告打印 dialog
		// could not be scrolled with it.
		public bool PreFilterMessage(ref Message m)
		{
			if (m.Msg == 522)
			{
				Control control = Control.FromChildHandle(m.HWnd);
				return control == null || control.FindForm() is HyperQWin;
			}
			return false;
		}
	}
}
