namespace HyperQAnalysis
{
    using log4net;
    using System;
    using System.Diagnostics;
    using System.Runtime.InteropServices;

    public class ProcessDisplay
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ProcessDisplay));
        private static int SW_SHOWNORMAL = 1;
        private static string BSP_WindowName = "HyperQAnalysis";

        private static IntPtr FindBSPWin()
        {
            IntPtr ptr = FindWindow(null, BSP_WindowName);
            _log.Debug("FindBSPWin to mainWin: " + ptr.ToString());
            return ptr;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        public static bool ProcessExists(string procName)
        {
            bool flag = false;
            if (Process.GetProcessesByName(procName).Length != 0)
            {
                flag = true;
            }
            return flag;
        }

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        public static bool SingleAppRunning()
        {
            Console.WriteLine("SingleAppRunning test");
            bool flag = false;
            Process[] processesByName = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
            if (processesByName.Length <= 1)
            {
                return flag;
            }
            for (int i = 0; i < processesByName.Length; i++)
            {
                if (processesByName[i].Id != Process.GetCurrentProcess().Id)
                {
                    ShowWindow(FindBSPWin(), SW_SHOWNORMAL);
                }
            }
            return true;
        }
    }
}

