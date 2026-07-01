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
			string text = ConfigurationManager.AppSettings["language"];
			if (args != null && args.Length == 1 && (args[0] == "en" || args[0] == "cn"))
			{
				text = args[0];
			}
			if (!string.IsNullOrEmpty(text))
			{
				ResourceManager.LoadResource("Resources\\", $"Resources.{text}.lang", ResourceManager.ProductType.Rest);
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
			bool flag = false;
			if (args != null && args.Length > 2)
			{
				autoPrintMode = args.Any((string a) => a == "-p");
				flag = args.Any((string a) => a == "-h");
			}
			logger.Info("Starting HyperQAnalysisRest " + Texts.ProductVersion);
			if (!CheckFreeSpace(drive))
			{
				return;
			}
			string text2 = string.Empty;
			string ecgFile = string.Empty;
			if (args != null && args.Length > 1)
			{
				string[] array = new string[2];
				fillArgs(args, array);
				text2 = array[0];
				ecgFile = array[1];
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			try
			{
				MainWinHandle = new HyperQWin(text2, ecgFile, autoPrintMode, flag);
				if (flag)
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
			if (File.Exists(text2.Replace(".xml", "_bsp")))
			{
				Thread.Sleep(1000);
			}
			Application.Run(MainWinHandle);
			logger.Info("HyperQRest ended");
		}

		private static string sha256(string text)
		{
			SHA256Managed sHA256Managed = new SHA256Managed();
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = sHA256Managed.ComputeHash(Encoding.UTF8.GetBytes(text));
			foreach (byte b in array)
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
			foreach (string text in args)
			{
				if (text.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
				{
					nArgs[0] = text;
				}
				else if (text.EndsWith(".ful", StringComparison.OrdinalIgnoreCase))
				{
					nArgs[1] = text;
				}
			}
		}
	}
}
