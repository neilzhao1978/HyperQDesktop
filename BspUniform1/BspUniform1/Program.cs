namespace BspUniform1
{
    using BspUniform1.NpgSqlUtils;
    using Microsoft.Extensions.Logging;
    using Npgsql;
    using NPOI.OpenXmlFormats.Dml;
    using System;
    using System.Configuration;
    using System.Diagnostics;
    using System.Text;
    using System.Windows.Forms;

    static class Program
    {
        public static User currentUser = new User();
        public static string hyperqExecFileName = "HyperQAnalysis";
        public static string hyperqRestExecFileName = "HyperQAnalysisRest";
        public static string edanSe1515 = "ECG Workstation";
        public static string bspUniform = "BspUniform1";
        public const string UiTypeChangsha = "Changsha";
        public const string UiTypeXiangxi = "Xiangxi";
        public static StringBuilder allMsg = new StringBuilder();
        public static MainForm mainForm = null;
        public static MDIParent1 mdiHyperQ = null;

        public static bool hasDb = false;
        

        private static System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public static string GetUiType()
        {
            string uiType = cfg.AppSettings.Settings["UiType"]?.Value;
            if (string.IsNullOrWhiteSpace(uiType) || UiTypeChangsha.Equals(uiType, StringComparison.OrdinalIgnoreCase))
            {
                return UiTypeChangsha;
            }

            return UiTypeXiangxi;
        }

        public static bool IsChangshaUi()
        {
            return UiTypeChangsha.Equals(GetUiType(), StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsXiangxiUi()
        {
            return UiTypeXiangxi.Equals(GetUiType(), StringComparison.OrdinalIgnoreCase);
        }

        public static ECG_TYPE GetConfiguredEcgType()
        {
            return IsXiangxiUi() ? ECG_TYPE.REST : ECG_TYPE.STRESS;
        }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            //Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if(getProccessNum(bspUniform) >= 2)
            {
                MessageBox.Show("程序已经启动。");
                return;
            }

            Program.hasDb = testDbConnection();
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();

            if (loginForm.DialogResult == DialogResult.OK)
            {
                loginForm.Dispose();
                string newUI = Program.cfg.AppSettings.Settings["NewUI"].Value;
                mainForm = new MainForm();
                if (newUI.Equals("true"))
                {
                    mdiHyperQ = new MDIParent1();
                    mdiHyperQ.MainFormForExport = mainForm; 
                    Application.Run(mdiHyperQ);
                }
                else
                {
                    mainForm = new MainForm();
                    Application.Run(mainForm);
                }
            }
            else if (loginForm.DialogResult == DialogResult.Cancel)
            {
                loginForm.Dispose();
                return;
            }
        }

        static private bool testDbConnection()
        {
            try
            {
                var dc = new NpgSqlDataContext();
                return true;
            }
            catch(Exception e)
            {
                return false;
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
