using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HyperQAnalysis
{
	// Token: 0x0200000C RID: 12
	public class ProcessDisplay
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000034C0 File Offset: 0x000016C0
		public static bool ProcessExists(string procName)
		{
			bool exists = false;
			if (Process.GetProcessesByName(procName).Length != 0)
			{
				exists = true;
			}
			return exists;
		}

		// Token: 0x06000045 RID: 69
		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		// Token: 0x06000046 RID: 70
		[DllImport("user32.dll")]
		public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		// Token: 0x06000047 RID: 71 RVA: 0x000034DC File Offset: 0x000016DC
		public static bool SingleAppRunning()
		{
			Console.WriteLine("SingleAppRunning test");
			bool runApp = false;
			Process[] processes = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
			if (processes.Length > 1)
			{
				for (int ix = 0; ix < processes.Length; ix++)
				{
					if (processes[ix].Id != Process.GetCurrentProcess().Id)
					{
						ProcessDisplay.ShowWindow(ProcessDisplay.FindBSPWin(), ProcessDisplay.SW_SHOWNORMAL);
					}
				}
				runApp = true;
			}
			return runApp;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003540 File Offset: 0x00001740
		private static IntPtr FindBSPWin()
		{
			IntPtr iHandle = ProcessDisplay.FindWindow(null, ProcessDisplay.BSP_WindowName);
			// ProcessDisplay._log.Debug("FindBSPWin to mainWin: " + iHandle.ToString());
			return iHandle;
		}

		// Token: 0x0400001C RID: 28
		private static int SW_SHOWNORMAL = 1;

		// Token: 0x0400001D RID: 29
		private static string BSP_WindowName = "HyperQAnalysis";
	}
}
