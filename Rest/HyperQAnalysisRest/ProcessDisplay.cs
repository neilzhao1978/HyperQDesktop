using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using log4net;

namespace HyperQAnalysisRest
{
	public class ProcessDisplay
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ProcessDisplay));

		private static int SW_SHOWNORMAL = 1;

		private static string BSP_WindowName = "HyperQAnalysisRest";

		public static bool ProcessExists(string procName)
		{
			bool result = false;
			if (Process.GetProcessesByName(procName).Length != 0)
			{
				result = true;
			}
			return result;
		}

		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		public static bool SingleAppRunning()
		{
			Console.WriteLine("SingleAppRunning test");
			bool result = false;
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
				result = true;
			}
			return result;
		}

		private static IntPtr FindBSPWin()
		{
			IntPtr result = FindWindow(null, BSP_WindowName);
			_log.Debug("FindBSPWin to mainWin: " + result);
			return result;
		}
	}
}
