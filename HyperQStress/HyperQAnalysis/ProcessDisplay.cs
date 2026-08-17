using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using log4net;

namespace HyperQAnalysis
{
	public class ProcessDisplay
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ProcessDisplay));
		private static int SW_SHOWNORMAL = 1;
		private static string BSP_WindowName = "HyperQAnalysis";

		public static bool ProcessExists(string procName)
		{
			bool exists = false;
			if (Process.GetProcessesByName(procName).Length != 0)
			{
				exists = true;
			}
			return exists;
		}

		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		public static bool SingleAppRunning()
		{
			Console.WriteLine("SingleAppRunning test");
			bool isRunning = false;
			Process[] processesByName = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
			if (processesByName.Length > 1)
			{
				for (int i = 0; i < processesByName.Length; i++)
				{
					if (processesByName[i].Id != Process.GetCurrentProcess().Id)
					{
						ShowWindow(FindBSPWin(), SW_SHOWNORMAL);
					}
				}
				isRunning = true;
			}
			return isRunning;
		}

		private static IntPtr FindBSPWin()
		{
			IntPtr hWnd = FindWindow(null, BSP_WindowName);
			_log.Debug("FindBSPWin to mainWin: " + hWnd);
			return hWnd;
		}
	}
}
