using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BspUniform1
{
    static class Program
    {

        public static User currentUser = new User();
        public static string hyperqExecFileName = "HyperQAnalysis";
        public static string hyperqRestExecFileName = "HyperQAnalysisRest";
        public static string edanSe1515 = "ECG Workstation";
        public static string bspUniform = "BspUniform1";
        public static StringBuilder allMsg = new StringBuilder();
        public static MainForm mainForm = null;
        public static log4net.ILog log = log4net.LogManager.GetLogger("SysRFLogger");

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            log4net.Config.XmlConfigurator.Configure();
            //Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if(getProccessNum(bspUniform) >= 2)
            {
                MessageBox.Show("一体机界面已启动。");
                return;
            }


            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();

            if (loginForm.DialogResult == DialogResult.OK)
            {
                loginForm.Dispose();
                mainForm = new MainForm();
                Application.Run(mainForm);
            }
            else if (loginForm.DialogResult == DialogResult.Cancel)
            {
                loginForm.Dispose();
                return;
            }

        }

        static public int getProccessNum(string proccessName)
        {
            Process[] pro = Process.GetProcesses();
            int processcount = 0;
            foreach (var item in pro)
            {
                Boolean hasProcess = item.ProcessName.Contains(proccessName);
                if (hasProcess)
                {
                    processcount++;
                }
            }
            return processcount;
        }
    }
}
