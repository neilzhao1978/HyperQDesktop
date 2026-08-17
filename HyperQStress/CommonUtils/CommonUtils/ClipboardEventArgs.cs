using System;

namespace CommonUtils
{
	public class ClipboardEventArgs : EventArgs
	{
		public string ClipboardText { get; set; }

		public ClipboardEventArgs(string clipboardText)
		{
			ClipboardText = clipboardText;
		}
	}
}
