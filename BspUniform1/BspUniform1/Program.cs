namespace BspUniform1
{
    using BspUniform1.NpgSqlUtils;
    using log4net;
    using Npgsql;
    using NPOI.OpenXmlFormats.Dml;
    using System;
    using System.Configuration;
    using System.Diagnostics;
    using System.Reflection;
    using System.Text;
    using System.Threading;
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

        private static readonly ILog _log = LogManager.GetLogger(typeof(Program));

        public static bool IsEnsDbEnabled()
        {
            string val = cfg.AppSettings.Settings["EnableEnsDb"]?.Value;
            if (string.IsNullOrWhiteSpace(val))
            {
                return true;
            }
            string trimmed = val.Trim();
            if (trimmed == "0" || trimmed.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return trimmed == "1" || trimmed.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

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
            // Relative paths below - the Logs\ folder, ./Resources - must mean
            // this program's folder however it was started (a shortcut with another "Start in",
            // a command prompt elsewhere). log4net 1.2.10 here resolves its file paths against
            // the working directory, so without this the logs landed wherever the launch came from.
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // log4net reads the <log4net> section of BspUniform1.exe.config: a new Logs\syslog
            // file every day. Stress code run in-process (batch analysis) logs there as well.
            // The config file is named explicitly, as the analyzers do: the bundled log4net
            // 1.2.10 cannot locate it by itself (DllNotFoundException in GetModuleHandle).
            log4net.Config.XmlConfigurator.Configure(new System.IO.FileInfo(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
            _log.Info("BspUniform1 starting, version " + Assembly.GetExecutingAssembly().GetName().Version + ", folder " + AppDomain.CurrentDomain.BaseDirectory);
            HookUnhandledExceptions();

            //Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if(getProccessNum(bspUniform) >= 2)
            {
                _log.Warn("Another BspUniform1 is already running; this one exits");
                MessageBox.Show("程序已经启动。");
                return;
            }

            if (IsEnsDbEnabled())
            {
                Program.hasDb = testDbConnection();
            }
            else
            {
                Program.hasDb = false;
                _log.Info("Local ENS database connection is disabled (EnableEnsDb=false)");
            }
            DbConn.EnsureUserTable();
            MedicineCatalog.EnsureTable(DbConn.DBFile);
            SuggestionCatalog.EnsureTable(DbConn.DBFile);
            WaveformCatalog.EnsureTable(DbConn.DBFile);
            ReportLogoStore.HideDefaultLogoOnce(DbConn.DBFile);
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();

            if (loginForm.DialogResult == DialogResult.OK)
            {
                loginForm.Dispose();
                // Who is logged in: a login_log row in user.db, and the session the analyzers'
                // print plugins read for the user's signature. Withdrawn when the launcher exits.
                LoginSession.Start(currentUser);
                // The analyzers' data folders follow the launcher's settings (设置 → 数据与报告),
                // also after one was changed in an analyzer's own 设置.
                AnalyzerDataFolders.Sync(Program.cfg);
                try
                {
                    string newUI = Program.cfg.AppSettings.Settings["NewUI"].Value;
                    _log.Info("NewUI=" + newUI + ", UiType=" + GetUiType() + ", data folder " + Program.cfg.AppSettings.Settings["FilePath"]?.Value);
                    LowLicenseNotifier.Start();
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
                finally
                {
                    LowLicenseNotifier.Stop();
                    LoginSession.End();
                }
            }
            else if (loginForm.DialogResult == DialogResult.Cancel)
            {
                _log.Info("Login cancelled; BspUniform1 exits");
                loginForm.Dispose();
                return;
            }
            _log.Info("BspUniform1 exiting");
        }

        // Writes crashes to the log. A UI-thread exception still gets the standard WinForms
        // error dialog (Details / Continue / Quit), exactly as without a handler.
        private static void HookUnhandledExceptions()
        {
            Application.ThreadException += (object sender, ThreadExceptionEventArgs e) =>
            {
                _log.Error("Unhandled exception on the UI thread", e.Exception);
                using (ThreadExceptionDialog dialog = new ThreadExceptionDialog(e.Exception))
                {
                    if (dialog.ShowDialog() == DialogResult.Abort)
                    {
                        _log.Info("User chose to quit after the unhandled exception");
                        Application.Exit();
                    }
                }
            };
            AppDomain.CurrentDomain.UnhandledException += (object sender, UnhandledExceptionEventArgs e) =>
            {
                _log.Fatal("Unhandled exception, terminating: " + e.IsTerminating, e.ExceptionObject as Exception);
            };
        }

        static private bool testDbConnection()
        {
            try
            {
                var dc = new NpgSqlDataContext();
                _log.Info("ENS database (PostgreSQL) reachable");
                return true;
            }
            catch(Exception e)
            {
                _log.Warn("ENS database (PostgreSQL) not reachable: " + e.Message);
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
