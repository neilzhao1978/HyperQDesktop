using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using CommonUtils;
using HyperQAnalysis;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Settings;
using log4net;
using log4net.Config;

namespace HyperQReportCli
{
	// Command-line 保存PDF: turns saved tests (the "<name>_bsp" records the analyzer writes
	// next to each recording) into the Excel report and the PDF the GUI produces when a
	// test is opened and 打印 -> 保存PDF is clicked.
	//
	// Usage:
	//   HyperQReportCli [-force] [-out <folder>] [-lang en|cn] <file_bsp|folder> ...
	//
	// For "<name>_bsp" it writes "<name>-S.xlsx" and "<name>-S.pdf" - the names the GUI
	// gives the same test - next to the input, or into -out. A folder input takes every
	// *_bsp under it, subfolders included.
	//
	// The work is done by the GUI's own code: the test is opened in an off-screen
	// HyperQWin (the printed summary page is drawn from that window's charts and tables),
	// and PrintPlugin.dll fills the report template and prints both into "Microsoft Print
	// to PDF", as one job. The _bsp records are only read.
	internal static class Program
	{
		private const int EXIT_OK = 0;
		private const int EXIT_USAGE = 1;
		private const int EXIT_FAILED = 2;

		// Suffix GUI reports carry after the recording name (PrintPlugin GetReportBaseName).
		private const string REPORT_SUFFIX = "-S";

		// Top-level element only a Stress analyzer record has (see IsStressRecord).
		private const string STRESS_RECORD_ELEMENT = "HQTrends";

		private static ILog _log;

		[STAThread]
		private static int Main(string[] args)
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			bool force = false;
			string outDir = null;
			string language = null;
			List<string> inputs = new List<string>();
			for (int i = 0; i < args.Length; i++)
			{
				string arg = args[i];
				if (arg == "-force")
				{
					force = true;
				}
				else if (arg == "-out" && i + 1 < args.Length)
				{
					outDir = args[++i];
				}
				else if (arg == "-lang" && i + 1 < args.Length)
				{
					language = args[++i];
				}
				else if (arg == "-h" || arg == "-help" || arg == "--help" || arg == "/?")
				{
					PrintUsage();
					return EXIT_OK;
				}
				else if (arg.StartsWith("-"))
				{
					Console.WriteLine("ERROR: unknown option " + arg);
					PrintUsage();
					return EXIT_USAGE;
				}
				else
				{
					inputs.Add(arg);
				}
			}
			if (inputs.Count == 0)
			{
				PrintUsage();
				return EXIT_USAGE;
			}
			List<string> files = ExpandInputs(inputs);
			if (files.Count == 0)
			{
				Console.WriteLine("ERROR: no _bsp input files found");
				return EXIT_FAILED;
			}
			if (outDir != null)
			{
				outDir = Path.GetFullPath(outDir);
				Directory.CreateDirectory(outDir);
			}
			// Finished reports are skipped up front, before any engine or window exists.
			List<string> pending = new List<string>();
			foreach (string file in files)
			{
				string excelFile = GetOutputPath(file, outDir, ".xlsx");
				string pdfFile = GetOutputPath(file, outDir, ".pdf");
				if (!force && File.Exists(excelFile) && File.Exists(pdfFile))
				{
					Console.WriteLine("SKIP (exists): " + pdfFile);
				}
				else if (!IsStressRecord(file))
				{
					// The Rest analyzer writes its "<name>_bsp" records into the same folders
					// (for rest recordings, but also for stress recordings it was asked to
					// analyze); they carry no HyperQ trend.
					Console.WriteLine("SKIP (not a stress analyzer record): " + file);
				}
				else
				{
					pending.Add(file);
				}
			}
			if (pending.Count == 0)
			{
				return EXIT_OK;
			}
			if (!IsPdfPrinterInstalled())
			{
				Console.WriteLine("ERROR: printer '" + PrintForm.PDF_PRINTER_NAME + "' is not installed (Windows Features: Microsoft Print to PDF)");
				return EXIT_FAILED;
			}
			InitEnvironment(language);
			_log.Info($"HyperQReportCli starting, args: [{string.Join(" ", args)}], {pending.Count} test(s)");
			return Run(pending, outDir);
		}

		private static int Run(List<string> files, string outDir)
		{
			HyperQWin win;
			try
			{
				LicenseManager.CurrentContext = new GuiExeLicenseContext(LicenseManager.CurrentContext, typeof(HyperQWin).Assembly);
				// The same off-screen window the GUI's -sig mode uses: it must exist (with its
				// handles created) because the summary page is copied from its controls.
				win = new HyperQWin(null, null, skipLicenseValidation: true);
				win.ShowInTaskbar = false;
				win.StartPosition = FormStartPosition.Manual;
				win.Top = -1 * win.Height;
				win.Left = -1 * win.Width;
				win.Show();
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				_log.Fatal("Cannot create the analyzer window", ex);
				Console.WriteLine("ERROR: cannot initialize the analyzer: " + ex.Message);
				return EXIT_FAILED;
			}
			int failed = 0;
			try
			{
				foreach (string file in files)
				{
					if (!ExportOne(win, file, outDir))
					{
						failed++;
					}
				}
			}
			finally
			{
				try
				{
					win.Close();
				}
				catch
				{
				}
			}
			if (files.Count > 1)
			{
				Console.WriteLine($"Done: {files.Count - failed} of {files.Count} report(s) written");
			}
			return (failed == 0) ? EXIT_OK : EXIT_FAILED;
		}

		private static bool ExportOne(HyperQWin win, string bspFile, string outDir)
		{
			string excelFile = GetOutputPath(bspFile, outDir, ".xlsx");
			string pdfFile = GetOutputPath(bspFile, outDir, ".pdf");
			Console.WriteLine("Report: " + bspFile);
			try
			{
				if (!File.Exists(bspFile))
				{
					throw new FileNotFoundException("File not found", bspFile);
				}
				// The device decides the engine's energy factor, so it is taken from the
				// recording's meta file, as the 打开测试 list does.
				TestManager.GetInstance().DeviceType = GetDeviceType(bspFile);
				win.OpenSavedTest(bspFile);
				Application.DoEvents();
				PrintForm printForm = win.CreateSummaryPrintForm();
				if (!PrintManager.ExportReport(printForm, excelFile, pdfFile))
				{
					throw new IOException("PDF was not produced by '" + PrintForm.PDF_PRINTER_NAME + "'");
				}
				Console.WriteLine("  -> " + excelFile);
				Console.WriteLine("  -> " + pdfFile);
				return true;
			}
			catch (Exception ex)
			{
				_log.Error("Report failed for " + bspFile, ex);
				Console.WriteLine("FAILED: " + bspFile + ": " + ex.Message);
				return false;
			}
		}

		// "<dir>\<name>_bsp" -> "<outDir or dir>\<name>-S<ext>".
		private static string GetOutputPath(string bspFile, string outDir, string extension)
		{
			string name = Path.GetFileName(bspFile);
			name = name.Substring(0, name.Length - StoreTests.FILE_SUFFIX.Length);
			return Path.Combine(outDir ?? Path.GetDirectoryName(bspFile), name + REPORT_SUFFIX + extension);
		}

		// Whether the record's root has a <HQTrends> child - only Stress analyzer records do
		// (Rest's carry <RestHQDatas>). Their TestType does not tell them apart: Rest stores
		// "Stress" for a stress recording it analyzed. The top-level elements are stepped over
		// with Skip(), so the large waveform sections are not parsed.
		private static bool IsStressRecord(string bspFile)
		{
			try
			{
				using (XmlReader reader = XmlReader.Create(bspFile))
				{
					reader.MoveToContent();
					if (!reader.Read())
					{
						return false;
					}
					while (!reader.EOF)
					{
						if (reader.NodeType == XmlNodeType.Element && reader.Depth == 1)
						{
							if (reader.Name == STRESS_RECORD_ELEMENT)
							{
								return true;
							}
							reader.Skip();
						}
						else
						{
							reader.Read();
						}
					}
				}
			}
			catch (Exception)
			{
				// Unreadable: not something this tool can report on.
			}
			return false;
		}

		private static DeviceType GetDeviceType(string bspFile)
		{
			string basePath = bspFile.Substring(0, bspFile.Length - StoreTests.FILE_SUFFIX.Length);
			foreach (string extension in new string[2] { ".xml", ".XML" })
			{
				string metaFile = basePath + extension;
				if (File.Exists(metaFile))
				{
					DeviceType deviceType = Devices.GetDeviceTypeFromXml(metaFile);
					if (deviceType != DeviceType.Unknown)
					{
						return deviceType;
					}
				}
			}
			Console.WriteLine("  WARNING: no recording meta file next to the _bsp, assuming an Edan recording");
			_log.Warn("No meta file for " + bspFile + ", assuming Edan");
			return DeviceType.Edan;
		}

		// ChartFX checks a runtime license key that WinForms looks up in "<entry exe>.licenses",
		// embedded in the entry assembly - here HyperQReportCli.exe, which has none. The charts
		// belong to the analyzer's window, so they are licensed through the analyzer's own
		// HyperQAnalysis.exe.licenses resource instead, exactly as when the GUI runs.
		private sealed class GuiExeLicenseContext : LicenseContext
		{
			private readonly LicenseContext _runtimeContext;
			private readonly Assembly _guiExe;

			public GuiExeLicenseContext(LicenseContext runtimeContext, Assembly guiExe)
			{
				_runtimeContext = runtimeContext;
				_guiExe = guiExe;
			}

			public override LicenseUsageMode UsageMode => _runtimeContext.UsageMode;

			public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
			{
				return _runtimeContext.GetSavedLicenseKey(type, resourceAssembly ?? _guiExe);
			}

			public override void SetSavedLicenseKey(Type type, string key)
			{
				_runtimeContext.SetSavedLicenseKey(type, key);
			}
		}

		private static bool IsPdfPrinterInstalled()
		{
			foreach (string printer in PrinterSettings.InstalledPrinters)
			{
				if (string.Equals(printer, PrintForm.PDF_PRINTER_NAME, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Same pre-window initialization as Program.Main in the GUI exe: .lang resources,
		// visual styles, bsp.properties, log4net. The language comes from -lang, else this
		// exe's own config, else the sibling GUI exe config, so the report texts match what
		// the GUI next to it prints.
		private static void InitEnvironment(string language)
		{
			string runDir = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
			string resourcesDir = Path.Combine(runDir, "Resources\\");
			if (string.IsNullOrEmpty(language))
			{
				language = BSPAppSettings.ReadProperty(BSPAppSettings.LANGUAGE_KEY);
			}
			if (string.IsNullOrEmpty(language))
			{
				language = System.Configuration.ConfigurationManager.AppSettings["language"];
			}
			if (string.IsNullOrEmpty(language))
			{
				language = ReadGuiExeLanguage(runDir);
			}
			if (!string.IsNullOrEmpty(language))
			{
				BSPResources.ResourceManager.LoadResource(resourcesDir, string.Format("Resources.{0}.lang", language), BSPResources.ResourceManager.ProductType.Stress);
			}
			else
			{
				BSPResources.ResourceManager.LoadDefault(resourcesDir, BSPResources.ResourceManager.ProductType.Stress);
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			BSPAppSettings.InitSettings();
			string ownConfig = Assembly.GetEntryAssembly().Location + ".config";
			if (File.Exists(ownConfig))
			{
				XmlConfigurator.Configure(new FileInfo(ownConfig));
			}
			if (LogManager.GetRepository().GetAppenders().Length == 0)
			{
				string guiConfig = Path.Combine(runDir, "HyperQAnalysis.exe.config");
				if (File.Exists(guiConfig))
				{
					XmlConfigurator.Configure(new FileInfo(guiConfig));
				}
			}
			_log = LogManager.GetLogger(typeof(Program));
		}

		private static string ReadGuiExeLanguage(string runDir)
		{
			try
			{
				string configFile = Path.Combine(runDir, "HyperQAnalysis.exe.config");
				if (File.Exists(configFile))
				{
					XmlDocument doc = new XmlDocument();
					doc.Load(configFile);
					XmlNode node = doc.SelectSingleNode("//appSettings/add[@key='language']");
					if (node != null && node.Attributes["value"] != null)
					{
						return node.Attributes["value"].Value;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		private static List<string> ExpandInputs(List<string> inputs)
		{
			List<string> files = new List<string>();
			foreach (string input in inputs)
			{
				if (Directory.Exists(input))
				{
					files.AddRange(from f in EnumerateBspFiles(input)
						orderby f
						select f);
				}
				else if (input.EndsWith(StoreTests.FILE_SUFFIX, StringComparison.OrdinalIgnoreCase))
				{
					files.Add(Path.GetFullPath(input));
				}
				else
				{
					Console.WriteLine("WARNING: not a _bsp file, ignored: " + input);
				}
			}
			return files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		}

		// Walked one directory at a time (not SearchOption.AllDirectories, which gives up on
		// the whole tree at the first unreadable subfolder), like HyperQAnalysisCli.
		private static IEnumerable<string> EnumerateBspFiles(string root)
		{
			List<string> files = new List<string>();
			Stack<string> folders = new Stack<string>();
			folders.Push(Path.GetFullPath(root));
			while (folders.Count > 0)
			{
				string folder = folders.Pop();
				try
				{
					foreach (string subFolder in Directory.GetDirectories(folder))
					{
						folders.Push(subFolder);
					}
					files.AddRange(from f in Directory.GetFiles(folder, "*" + StoreTests.FILE_SUFFIX)
						where f.EndsWith(StoreTests.FILE_SUFFIX, StringComparison.Ordinal)
						select f);
				}
				catch (Exception ex)
				{
					Console.WriteLine("WARNING: cannot read " + folder + ": " + ex.Message);
				}
			}
			return files;
		}

		private static void PrintUsage()
		{
			Console.WriteLine("HyperQReportCli - Excel report and PDF from saved HyperQ stress tests");
			Console.WriteLine();
			Console.WriteLine("Usage: HyperQReportCli [-force] [-out <folder>] [-lang en|cn] <file_bsp|folder> ...");
			Console.WriteLine();
			Console.WriteLine("  <name>_bsp   writes <name>-S.xlsx and <name>-S.pdf next to it");
			Console.WriteLine("  folder       every *_bsp in the folder and its subfolders");
			Console.WriteLine("  -out         write the reports into this folder instead");
			Console.WriteLine("  -force       rewrite reports that already exist (default: skip them)");
			Console.WriteLine("  -lang        report language (default: the analyzer's configured language)");
			Console.WriteLine();
			Console.WriteLine("Requires the Windows printer \"" + PrintForm.PDF_PRINTER_NAME + "\".");
			Console.WriteLine("Exit code: 0 = all reports written, 1 = usage error, 2 = at least one failed.");
		}
	}
}
