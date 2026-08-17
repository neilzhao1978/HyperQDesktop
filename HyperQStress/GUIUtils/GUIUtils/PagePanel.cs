using System.ComponentModel;
using System.Windows.Forms;

namespace GUIUtils
{
	public class PagePanel : Panel
	{
		[Browsable(false)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = DockStyle.Fill;
			}
		}

		public PagePanel()
		{
			Dock = DockStyle.Fill;
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.DoubleBuffer, value: true);
			SetStyle(ControlStyles.UserPaint, value: true);
		}
	}
}
