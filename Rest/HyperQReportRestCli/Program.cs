using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using HyperQAnalysisRest;
using HyperQAnalysisRest.Printouts;
using HyperQAnalysisRest.Settings;
using log4net;
using log4net.Config;

namespace HyperQReportRestCli
{
	// Command-line 保存PDF: turns saved rest tests (the "<name>_bsp" records the analyzer
	// writes next to each recording) into the Excel report and the PDF the GUI produces when
	// a test is opened and 报告预览 -> 保存PDF is clicked.
	//
	// Usage:
	//   HyperQReportRestCli [-force] [-out <folder>] [-lang en|cn] <file_bsp|folder> ...
	//
	// For "<name>_bsp" it writes "<name>-R.xlsx" and "<name>-R.pdf" - the names the GUI gives
	// the same test - next to the input, or into -out. A folder input takes every *_bsp under
	// it, subfolders included.
	//
	// The work is done by the GUI's own code: the test is opened in an off-screen HyperQWin
	// (the printed summary page is drawn from that window's graphs and labels), and
	// PrintPlugin.dll fills the report template and prints both into "Microsoft Print to
	// PDF", as one job. The _bsp records are only read.
	internal static class Program
	{
		private const int EXIT_OK = 0;
		private const int EXIT_USAGE = 1;
		private const int EXIT_FAILED = 2;

		// StoreTests.FILE_SUFFIX (StoreTests is internal to the exe).
		private const string BSP_SUFFIX = "_bsp";

		// Suffix GUI reports carry after the recording name (PrintPlugin GetReportBaseName).
		private const string REPORT_SUFFIX = "-R";

		// Top-level element only a Rest analyzer record has; the Stress analyzer writes its
		// "<name>_bsp" records with <HQTrends> instead, often into the same folders.
		private const string REST_RECORD_ELEMENT = "RestHQDatas";

		private const string GUI_CONFIG = "HyperQAnalysisRest.exe.config";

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
			// Finished reports and other products' records are skipped up front, before any
			// engine or window exists.
			List<string> pending = new List<string>();
			foreach (string file in files)
			{
				string excelFile = GetOutputPath(file, outDir, ".xlsx");
				string pdfFile = GetOutputPath(file, outDir, ".pdf");
				if (!force && File.Exists(excelFile) && File.Exists(pdfFile))
				{
					Console.WriteLine("SKIP (exists): " + pdfFile);
				}
				else if (!IsRestRecord(file))
				{
					Console.WriteLine("SKIP (not a rest analyzer record): " + file);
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
			_log.Info($"HyperQReportRestCli starting, args: [{string.Join(" ", args)}], {pending.Count} test(s)");
			return Run(pending, outDir);
		}

		private static int Run(List<string> files, string outDir)
		{
			HyperQWin win;
			try
			{
				LicenseManager.CurrentContext = new GuiExeLicenseContext(LicenseManager.CurrentContext, typeof(HyperQWin).Assembly);
				// The summary page is copied from this window's controls, so it must exist
				// (with its handles created), just off screen like the GUI's -h mode.
				win = new HyperQWin(null, null);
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
				// 打开测试 re-analyzes such a record from the recording (license, rewritten
				// _bsp); its stored values would print a different report than the GUI's.
				if (HyperQWin.OpenRequiresReanalysis(bspFile))
				{
					throw new InvalidOperationException("the stored result is \"QRS too wide\" but the current HQ_MaxQRSROI accepts this QRS, so the GUI would re-analyze it - re-analyze with HyperQAnalysisRestCli -force first");
				}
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

		// "<dir>\<name>_bsp" -> "<outDir or dir>\<name>-R<ext>".
		private static string GetOutputPath(string bspFile, string outDir, string extension)
		{
			string name = Path.GetFileName(bspFile);
			name = name.Substring(0, name.Length - BSP_SUFFIX.Length);
			return Path.Combine(outDir ?? Path.GetDirectoryName(bspFile), name + REPORT_SUFFIX + extension);
		}

		// Whether the record's root has a <RestHQDatas> child. The top-level elements are
		// stepped over with Skip(), so the large waveform sections are not parsed.
		private static bool IsRestRecord(string bspFile)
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
							if (reader.Name == REST_RECORD_ELEMENT)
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

		// ChartFX checks a runtime license key that WinForms looks up in "<entry exe>.licenses",
		// embedded in the entry assembly - here HyperQReportRestCli.exe, which has none. The
		// graphs belong to the analyzer's window, so they are licensed through the analyzer's
		// own HyperQAnalysisRest.exe.licenses resource instead, exactly as when the GUI runs.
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
		// HyperBio branding, visual styles, bsp.properties, log4net. The language comes from
		// -lang, else LANGUAGE in bsp.properties, else this exe's own config, else the sibling GUI exe config, so the report
		// texts match what the GUI next to it prints.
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
				language = ReadGuiExeSetting(runDir, "language");
			}
			if (!string.IsNullOrEmpty(language))
			{
				BSPResources.ResourceManager.LoadResource(resourcesDir, string.Format("Resources.{0}.lang", language), BSPResources.ResourceManager.ProductType.Rest);
			}
			else
			{
				BSPResources.ResourceManager.LoadDefault(resourcesDir, BSPResources.ResourceManager.ProductType.Rest);
			}
			// The HyperBio flavour hides the result label the summary page copies.
			if (ReadGuiExeSetting(runDir, "applicationType") == Sha256("hyperBio"))
			{
				HyperQWin.IsHyperBio = true;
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
				string guiConfig = Path.Combine(runDir, GUI_CONFIG);
				if (File.Exists(guiConfig))
				{
					XmlConfigurator.Configure(new FileInfo(guiConfig));
				}
			}
			_log = LogManager.GetLogger(typeof(Program));
		}

		private static string ReadGuiExeSetting(string runDir, string key)
		{
			try
			{
				string configFile = Path.Combine(runDir, GUI_CONFIG);
				if (File.Exists(configFile))
				{
					XmlDocument doc = new XmlDocument();
					doc.Load(configFile);
					XmlNode node = doc.SelectSingleNode("//appSettings/add[@key='" + key + "']");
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

		// Program.sha256 in the GUI exe.
		private static string Sha256(string input)
		{
			using (SHA256Managed sha = new SHA256Managed())
			{
				StringBuilder builder = new StringBuilder();
				foreach (byte b in sha.ComputeHash(Encoding.UTF8.GetBytes(input)))
				{
					builder.Append(b.ToString("x2"));
				}
				return builder.ToString();
			}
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
				else if (input.EndsWith(BSP_SUFFIX, StringComparison.OrdinalIgnoreCase))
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
		// the whole tree at the first unreadable subfolder), like HyperQAnalysisRestCli.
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
					files.AddRange(from f in Directory.GetFiles(folder, "*" + BSP_SUFFIX)
						where f.EndsWith(BSP_SUFFIX, StringComparison.Ordinal)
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
			Console.WriteLine("HyperQReportRestCli - Excel report and PDF from saved HyperQ rest tests");
			Console.WriteLine();
			Console.WriteLine("Usage: HyperQReportRestCli [-force] [-out <folder>] [-lang en|cn] <file_bsp|folder> ...");
			Console.WriteLine();
			Console.WriteLine("  <name>_bsp   writes <name>-R.xlsx and <name>-R.pdf next to it");
			Console.WriteLine("  folder       every rest *_bsp in the folder and its subfolders");
			Console.WriteLine("  -out         write the reports into this folder instead");
			Console.WriteLine("  -force       rewrite reports that already exist (default: skip them)");
			Console.WriteLine("  -lang        report language (default: the analyzer's configured language)");
			Console.WriteLine();
			Console.WriteLine("Requires the Windows printer \"" + PrintForm.PDF_PRINTER_NAME + "\".");
			Console.WriteLine("Exit code: 0 = all reports written, 1 = usage error, 2 = at least one failed.");
		}
	}
}
