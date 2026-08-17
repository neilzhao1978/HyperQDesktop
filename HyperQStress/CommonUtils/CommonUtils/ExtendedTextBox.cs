using System;
using System.Windows.Forms;

namespace CommonUtils
{
	public class ExtendedTextBox : TextBox
	{
		private const int WM_PASTE = 770;

		public bool PasteHandled { get; set; }

		public event EventHandler<ClipboardEventArgs> Pasted;

		public ExtendedTextBox()
		{
			PasteHandled = false;
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 770)
			{
				this.Pasted?.Invoke(this, new ClipboardEventArgs(Clipboard.GetText()));
			}
			if (!PasteHandled)
			{
				base.WndProc(ref m);
			}
			else
			{
				PasteHandled = false;
			}
		}
	}
}
