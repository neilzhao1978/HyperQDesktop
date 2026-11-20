using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using HyperQAnalysisRest.Ens;
using HyperQAnalysisRest.Settings;
using log4net;
using log4net.Config;

namespace HyperQAnalysisRest
{
	internal static class Program
	{
		public static HyperQWin MainWinHandle;

		[STAThread]
		private static void Main(string[] args)
		{
			args = LauncherGate.StripBypass(args, out bool skipLauncherCheck);
			string language = BSPAppSettings.GetLanguage();
			if (args != null && args.Length == 1 && (args[0] == "en" || args[0] == "cn"))
			{
				language = args[0];
			}
			if (!string.IsNullOrEmpty(language))
			{
				ResourceManager.LoadResource("Resources\\", $"Resources.{language}.lang", ResourceManager.ProductType.Rest);
			}
			else
			{
				ResourceManager.LoadDefault("Resources\\", ResourceManager.ProductType.Rest);
			}
			if (ConfigurationManager.AppSettings["applicationType"] == sha256("hyperBio"))
			{
				HyperQWin.IsHyperBio = true;
			}
			string runDir = BSPAppSettings.GetRunDir();
			string drive = runDir.Substring(0, runDir.IndexOf(":"));
			XmlConfigurator.Configure(new FileInfo(Path.Combine(runDir, "HyperQAnalysisRest.exe.config")));
			ILog logger = LogManager.GetLogger(typeof(Program));
			bool autoPrintMode = false;
			bool hiddenMode = false;
			if (args != null && args.Length > 2)
			{
				autoPrintMode = args.Any((string a) => a == "-p");
				hiddenMode = args.Any((string a) => a == "-h");
			}
			logger.Info("Starting HyperQAnalysisRest " + Texts.ProductVersion + ", args: [" + string.Join(" ", args ?? new string[0]) + "]");
			HookUnhandledExceptions(logger);
			// Only while a user is logged in to the launcher (BspUniform1); see LauncherGate.
			if (!LauncherGate.Check(skipLauncherCheck, hiddenMode, language, logger))
			{
				return;
			}
			if (!CheckFreeSpace(drive))
			{
				logger.Warn("Not started: free disk space or RAM is below the MIN_DISK_SPACE_MB / MIN_RAM_SPACE_MB settings");
				return;
			}
			// The ENS connection is opened by the main window and kept until it closes (HyperQWin).
			string patientFile = string.Empty;
			string ecgFile = string.Empty;
			if (args != null && args.Length > 1)
			{
				string[] parsedArgs = new string[2];
				fillArgs(args, parsedArgs);
				patientFile = parsedArgs[0];
				ecgFile = parsedArgs[1];
				if (string.IsNullOrEmpty(ecgFile) && !string.IsNullOrEmpty(patientFile) && File.Exists(patientFile) && EdanMetaData.IsEdanFile(patientFile))
				{
					// Edan FDA-XML carries the waveform data inside the same file,
					// so no separate .ful argument is expected.
					ecgFile = patientFile;
				}
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			try
			{
				MainWinHandle = new HyperQWin(patientFile, ecgFile, autoPrintMode, hiddenMode);
				if (hiddenMode)
				{
					MainWinHandle.Top = -1 * MainWinHandle.Height;
					MainWinHandle.Left = -1 * MainWinHandle.Width;
					MainWinHandle.ShowInTaskbar = false;
				}
			}
			catch (Exception ex)
			{
				EventLog.WriteLogErrorEntry(ex.Message);
				if (ex.InnerException != null)
				{
					EventLog.WriteLogErrorEntry(ex.InnerException.Message);
				}
				logger.Error(ex);
				Application.Exit();
			}
			if (File.Exists(patientFile.Replace(".xml", "_bsp")))
			{
				Thread.Sleep(1000);
			}
			Application.Run(MainWinHandle);
			logger.Info("HyperQRest ended");
		}

		// Writes crashes to the log. A UI-thread exception still gets the standard WinForms
		// error dialog (Details / Continue / Quit), exactly as without a handler.
		private static void HookUnhandledExceptions(ILog logger)
		{
			Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
			{
				logger.Error("Unhandled exception on the UI thread", e.Exception);
				using (ThreadExceptionDialog threadExceptionDialog = new ThreadExceptionDialog(e.Exception))
				{
					if (threadExceptionDialog.ShowDialog() == DialogResult.Abort)
					{
						logger.Info("User chose to quit after the unhandled exception");
						Application.Exit();
					}
				}
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
			{
				logger.Fatal("Unhandled exception, terminating: " + e.IsTerminating, e.ExceptionObject as Exception);
			};
		}

		private static string sha256(string input)
		{
			SHA256Managed sHA256Managed = new SHA256Managed();
			StringBuilder stringBuilder = new StringBuilder();
			byte[] hashBytes = sHA256Managed.ComputeHash(Encoding.UTF8.GetBytes(input));
			foreach (byte b in hashBytes)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		private static bool CheckFreeSpace(string drive)
		{
			try
			{
				BSPAppSettings.InitSettings();
				if (BSPAppSettings.MinDiskSpaceMb > DiskInfo.GetFreeSpace(drive))
				{
					BSPMessageBox.Show(Texts.InsufficientDiskSpace, Texts.InsufficientSpaceTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
					return false;
				}
				if (BSPAppSettings.MinRAMMb > DiskInfo.GetAvailableRAM())
				{
					BSPMessageBox.Show(Texts.InsufficientRAM, Texts.InsufficientSpaceTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
					return false;
				}
			}
			catch
			{
			}
			return true;
		}

		private static void fillArgs(string[] args, string[] nArgs)
		{
			foreach (string arg in args)
			{
				if (arg.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
				{
					nArgs[0] = arg;
				}
				else if (arg.EndsWith(".ful", StringComparison.OrdinalIgnoreCase))
				{
					nArgs[1] = arg;
				}
				else if (arg.EndsWith(".dat", StringComparison.OrdinalIgnoreCase) && File.Exists(Path.ChangeExtension(arg, ".xml")))
				{
					// An Edan .dat recording is opened through the XML Edan writes beside it.
					nArgs[0] = Path.ChangeExtension(arg, ".xml");
				}
			}
		}
	}
}
