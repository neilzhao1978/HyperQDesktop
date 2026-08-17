using System.Windows.Forms;

namespace HyperQAnalysis
{
	internal class MouseWheelFilter : IMessageFilter
	{
		public bool PreFilterMessage(ref Message m)
		{
			if (m.Msg == 522)
			{
				return true;
			}
			return false;
		}
	}
}
