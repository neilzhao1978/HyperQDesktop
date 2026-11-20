using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using DAQInterface.Edan;
using HyperQAnalysis.Settings;
using HyperQAnalysis.TestMetaDataParsers;
using HyperQAnalysis.UI.Dialogs;
using HyperQAnalysis.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using log4net;
using log4net.Config;

namespace HyperQAnalysis
{
	internal static class Program
	{
		private class JsonMetaData
		{
			public int id { get; set; }

			public string firstName { get; set; }

			public string lastName { get; set; }

			public string gender { get; set; }

			public int height { get; set; }

			public int weight { get; set; }

			public int age { get; set; }

			public string testProtocol { get; set; }

			public MetaData ToMetaData()
			{
				return new MetaData
				{
					Age = age,
					FirstName = firstName,
					Gender = (MetaData.GenderType)Enum.Parse(typeof(MetaData.GenderType), gender),
					Height = height,
					Id = id,
					LastName = lastName,
					Weight = weight,
					TestProtocol = (MetaData.TestProtocolType)Enum.Parse(typeof(MetaData.TestProtocolType), testProtocol)
				};
			}
		}

		public static HyperQWin MainWinHandle;

		[STAThread]
		private static void Main(string[] args)
		{
			args = LauncherGate.StripBypass(args, out bool skipLauncherCheck);
			// An Edan .dat recording is opened through the XML Edan writes beside it.
			if (args != null)
			{
				args = args.Select((string a) => (a.EndsWith(".dat", StringComparison.OrdinalIgnoreCase) && File.Exists(Path.ChangeExtension(a, ".xml"))) ? Path.ChangeExtension(a, ".xml") : a).ToArray();
			}
			try
			{
				string language = BSPAppSettings.GetLanguage();
				new Dictionary<string, string>();
				string resourcesDir = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Resources\\");
				Directory.GetFiles(resourcesDir, string.Format("Resources.{0}.lang", "*"));
				if (args != null && args.Length == 1 && (args[0] == "en" || args[0] == "cn"))
				{
					language = args[0];
				}
				if (!string.IsNullOrEmpty(language))
				{
					ResourceManager.LoadResource(resourcesDir, $"Resources.{language}.lang", ResourceManager.ProductType.Stress);
				}
				else
				{
					ResourceManager.LoadDefault(resourcesDir, ResourceManager.ProductType.Stress);
				}
				if (ConfigurationManager.AppSettings["applicationType"] == Encryption.Sha256("hyperBio"))
				{
					AppType.CurrentAppType = AppType.ApplicationType.HyperBio;
				}
				else if (ConfigurationManager.AppSettings["applicationType"] == Encryption.Sha256("hyperBioJV"))
				{
					AppType.CurrentAppType = AppType.ApplicationType.HyperQCQ;
				}
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(defaultValue: false);
				BSPAppSettings.InitSettings();
				if (AppType.LoginRequired && new LoginWin().ShowDialog() != DialogResult.OK)
				{
					return;
				}
				XmlConfigurator.Configure(new FileInfo(Path.Combine(BSPAppSettings.GetRunDir(), "HyperQAnalysis.exe.config")));
				ILog log = LogManager.GetLogger(typeof(Program));
				log.Info($"HyperQAnalysis starting, args: [{string.Join(" ", args ?? new string[0])}]");
				HookUnhandledExceptions(log);
				// Only while a user is logged in to the launcher (BspUniform1); see LauncherGate.
				if (!LauncherGate.Check(skipLauncherCheck, args != null && args.Any((string a) => a == "-h"), language, log))
				{
					return;
				}
				if (!CheckFreeSpace(args != null && args.Any((string a) => a == "-h"), log))
				{
					return;
				}
				_ = string.Empty;
				string ecgFilename = string.Empty;
				if (args != null && args.Length > 1)
				{
					bool autoPrintMode = args.Any((string a) => a == "-p");
					bool hiddenMode = args.Any((string a) => a == "-h");
					if (args[0] == "-b")
					{
						log.Info("Startup mode: batch runner, list file " + args[1]);
						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(defaultValue: false);
						Application.Run(new BatchRunner(args[1]));
					}
					else if (args[0] == "-sig" && args.Length == 4)
					{
						string inputFilename = args[1];
						string outputFilename = args[2];
						if (!File.Exists(inputFilename))
						{
							EventLog.WriteLogErrorEntry($"Cannot find file {inputFilename}!");
							return;
						}
						try
						{
							JToken.Parse(File.ReadAllText(inputFilename));
						}
						catch (JsonReaderException ex)
						{
							EventLog.WriteLogErrorEntry("Input file '" + inputFilename + "' is not in JSON format. ! Exception: " + ex.Message);
							return;
						}
						MetaData metaData;
						try
						{
							metaData = JsonConvert.DeserializeObject<JsonMetaData>(args[3]).ToMetaData();
						}
						catch (Exception metaDataEx)
						{
							EventLog.WriteLogErrorEntry("Cannot parse metadata from argument ! Exception: " + metaDataEx.Message);
							return;
						}
						log.Info($"Startup mode: JSON signal analysis, input {inputFilename}, output {outputFilename}");
						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(defaultValue: false);
						MainWinHandle = new HyperQWin(null, null, skipLicenseValidation: true);
						MainWinHandle.Top = -1 * MainWinHandle.Height;
						MainWinHandle.Left = -1 * MainWinHandle.Width;
						MainWinHandle.ShowInTaskbar = false;
						MainWinHandle.Show();
						MainWinHandle.PrintJsonAnalysis(inputFilename, metaData, outputFilename);
					}
					else if (args.Length >= 2 && args[0] == "-bio")
					{
						log.Info($"Startup mode: Biomedical file {args.Last()}, autoPrint: {autoPrintMode}, hidden: {hiddenMode}");
						TestManager.GetInstance().DeviceType = DeviceType.Biomedical;
						MainWinHandle = new HyperQWin(args.Last(), args.Last(), skipLicenseValidation: false, autoPrintMode, hiddenMode);
						if (hiddenMode)
						{
							MainWinHandle.Top = -1 * MainWinHandle.Height;
							MainWinHandle.Left = -1 * MainWinHandle.Width;
							MainWinHandle.ShowInTaskbar = false;
						}
						Application.Run(MainWinHandle);
					}
					else if (args.Length >= 2 && args[0] == "-edan")
					{
						log.Info($"Startup mode: Edan file {args.Last()}, autoPrint: {autoPrintMode}, hidden: {hiddenMode}");
						TestManager.GetInstance().DeviceType = DeviceType.Edan;
						MainWinHandle = new HyperQWin(args.Last(), args.Last(), skipLicenseValidation: false, autoPrintMode, hiddenMode);
						if (hiddenMode)
						{
							MainWinHandle.Top = -1 * MainWinHandle.Height;
							MainWinHandle.Left = -1 * MainWinHandle.Width;
							MainWinHandle.ShowInTaskbar = false;
						}
						Application.Run(MainWinHandle);
					}
					else
					{
						string patientMetaFile = args.Where((string a) => a.Contains(".xml")).FirstOrDefault();
						ecgFilename = args.Where((string a) => a.Contains(".ful")).FirstOrDefault();
						log.Info($"Startup mode: meta file {patientMetaFile}, ecg file {ecgFilename}, autoPrint: {autoPrintMode}, hidden: {hiddenMode}");
						MainWinHandle = new HyperQWin(patientMetaFile, ecgFilename, skipLicenseValidation: false, autoPrintMode, hiddenMode);
						if (hiddenMode)
						{
							MainWinHandle.Top = -1 * MainWinHandle.Height;
							MainWinHandle.Left = -1 * MainWinHandle.Width;
							MainWinHandle.ShowInTaskbar = false;
						}
						Application.Run(MainWinHandle);
					}
				}
				else
				{
					MainWinHandle = new HyperQWin(null, null);
					Application.Run(MainWinHandle);
				}
			}
			catch (Exception fatalEx)
			{
				try
				{
					LogManager.GetLogger(typeof(Program)).Fatal("Unhandled exception in Main", fatalEx);
				}
				catch
				{
				}
				EventLog.WriteLogErrorEntry($"{fatalEx.Message}\r\nSOURCE: {fatalEx.Source}\r\nINNER EXCEPTION: {fatalEx.InnerException}");
			}
		}

		// The startup check Rest has always had: MIN_DISK_SPACE_MB free on the program's drive and
		// MIN_RAM_SPACE_MB available memory (bsp.properties; defaults 200 / 20). Below either, a
		// message and no start; in hidden mode (-h) only the log, so no box blocks a batch run.
		private static bool CheckFreeSpace(bool hiddenMode, ILog log)
		{
			try
			{
				int freeDisk = DiskInfo.GetFreeSpace(BSPAppSettings.GetRunDir());
				if (BSPAppSettings.MinDiskSpaceMb > freeDisk)
				{
					log.Warn($"Not started: {freeDisk} MB free disk space, MIN_DISK_SPACE_MB is {BSPAppSettings.MinDiskSpaceMb}");
					if (!hiddenMode)
					{
						GUIUtils.BSPMessageBox.Show(Texts.InsufficientDiskSpace, Texts.InsufficientSpaceTitle, GUIUtils.BSPMessageBox.MessageBoxButtons.OK, GUIUtils.BSPMessageBox.MessageBoxIcon.Error);
					}
					return false;
				}
				int freeRam = DiskInfo.GetAvailableRAM();
				if (BSPAppSettings.MinRAMMb > freeRam)
				{
					log.Warn($"Not started: {freeRam} MB available RAM, MIN_RAM_SPACE_MB is {BSPAppSettings.MinRAMMb}");
					if (!hiddenMode)
					{
						GUIUtils.BSPMessageBox.Show(Texts.InsufficientRAM, Texts.InsufficientSpaceTitle, GUIUtils.BSPMessageBox.MessageBoxButtons.OK, GUIUtils.BSPMessageBox.MessageBoxIcon.Error);
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				// The check must never keep the program from starting by itself failing.
				log.Warn("Free space check skipped: " + ex.Message);
			}
			return true;
		}

		// Writes crashes to the log. A UI-thread exception still gets the standard WinForms
		// error dialog (Details / Continue / Quit), exactly as without a handler.
		private static void HookUnhandledExceptions(ILog log)
		{
			Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
			{
				log.Error("Unhandled exception on the UI thread", e.Exception);
				using (ThreadExceptionDialog threadExceptionDialog = new ThreadExceptionDialog(e.Exception))
				{
					if (threadExceptionDialog.ShowDialog() == DialogResult.Abort)
					{
						log.Info("User chose to quit after the unhandled exception");
						Application.Exit();
					}
				}
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
			{
				log.Fatal("Unhandled exception, terminating: " + e.IsTerminating, e.ExceptionObject as Exception);
			};
		}
	}
}
