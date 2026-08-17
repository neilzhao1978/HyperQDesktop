using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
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
			try
			{
				string text = ConfigurationManager.AppSettings["language"];
				new Dictionary<string, string>();
				string text2 = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Resources\\");
				Directory.GetFiles(text2, string.Format("Resources.{0}.lang", "*"));
				if (args != null && args.Length == 1 && (args[0] == "en" || args[0] == "cn"))
				{
					text = args[0];
				}
				if (!string.IsNullOrEmpty(text))
				{
					ResourceManager.LoadResource(text2, $"Resources.{text}.lang", ResourceManager.ProductType.Stress);
				}
				else
				{
					ResourceManager.LoadDefault(text2, ResourceManager.ProductType.Stress);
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
				LogManager.GetLogger(typeof(Program));
				_ = string.Empty;
				string empty = string.Empty;
				if (args != null && args.Length > 1)
				{
					bool autoPrintMode = args.Any((string a) => a == "-p");
					bool flag = args.Any((string a) => a == "-h");
					if (args[0] == "-b")
					{
						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(defaultValue: false);
						Application.Run(new BatchRunner(args[1]));
					}
					else if (args[0] == "-sig" && args.Length == 4)
					{
						string text3 = args[1];
						string outputFilename = args[2];
						if (!File.Exists(text3))
						{
							EventLog.WriteLogErrorEntry($"Cannot find file {text3}!");
							return;
						}
						try
						{
							JToken.Parse(File.ReadAllText(text3));
						}
						catch (JsonReaderException ex)
						{
							EventLog.WriteLogErrorEntry("Input file '" + text3 + "' is not in JSON format. ! Exception: " + ex.Message);
							return;
						}
						MetaData metaData;
						try
						{
							metaData = JsonConvert.DeserializeObject<JsonMetaData>(args[3]).ToMetaData();
						}
						catch (Exception ex2)
						{
							EventLog.WriteLogErrorEntry("Cannot parse metadata from argument ! Exception: " + ex2.Message);
							return;
						}
						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(defaultValue: false);
						MainWinHandle = new HyperQWin(null, null, skipLicenseValidation: true);
						MainWinHandle.Top = -1 * MainWinHandle.Height;
						MainWinHandle.Left = -1 * MainWinHandle.Width;
						MainWinHandle.ShowInTaskbar = false;
						MainWinHandle.Show();
						MainWinHandle.PrintJsonAnalysis(text3, metaData, outputFilename);
					}
					else if (args.Length >= 2 && args[0] == "-bio")
					{
						TestManager.GetInstance().DeviceType = DeviceType.Biomedical;
						MainWinHandle = new HyperQWin(args.Last(), args.Last(), skipLicenseValidation: false, autoPrintMode, flag);
						if (flag)
						{
							MainWinHandle.Top = -1 * MainWinHandle.Height;
							MainWinHandle.Left = -1 * MainWinHandle.Width;
							MainWinHandle.ShowInTaskbar = false;
						}
						Application.Run(MainWinHandle);
					}
					else if (args.Length >= 2 && args[0] == "-edan")
					{
						TestManager.GetInstance().DeviceType = DeviceType.Edan;
						MainWinHandle = new HyperQWin(args.Last(), args.Last(), skipLicenseValidation: false, autoPrintMode, flag);
						if (flag)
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
						empty = args.Where((string a) => a.Contains(".ful")).FirstOrDefault();
						MainWinHandle = new HyperQWin(patientMetaFile, empty, skipLicenseValidation: false, autoPrintMode, flag);
						if (flag)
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
			catch (Exception ex3)
			{
				EventLog.WriteLogErrorEntry($"{ex3.Message}\r\nSOURCE: {ex3.Source}\r\nINNER EXCEPTION: {ex3.InnerException}");
			}
		}
	}
}
