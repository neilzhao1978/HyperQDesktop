using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using HyperQAnalysisRest;
using HyperQAnalysisRest.Settings;
using log4net.Config;

namespace HyperQAnalysisRestCli
{
	// Headless (no WinForms) analyzer front end. Runs the exact analysis
	// pipeline of HyperQAnalysisRest.exe <file.xml> [file.ful] -h and writes the
	// same <name>_bsp result plus the <name>_vis.xml visualization file, without
	// creating a window or a message loop.
	//
	// Usage:
	//   HyperQAnalysisRestCli [-force] [-parallel N] [-lang en|cn] <file.xml|folder> ...
	//
	// A single input file runs in-process. Multiple files (or a folder) run one
	// child process per file -- the native engine is a per-process singleton, so
	// process isolation both guarantees a clean engine state per test and is the
	// only way the analysis can use more than one CPU core (-parallel N).
	internal static class Program
	{
		// Internal switch: run the analysis without consuming (or requiring) a
		// license test. Deliberately absent from PrintUsage -- it exists for
		// in-house testing and support, not for customers. Change this one
		// literal to rename it.
		private const string SKIP_LICENSE_SWITCH = "-hqlab";

		private static bool _loggingConfigured;

		[STAThread]
		private static int Main(string[] args)
		{
			try
			{
				// Redirected child output is read with the parent's
				// Console.OutputEncoding (StandardOutputEncoding is left unset,
				// a net40 leftover), so parent and children must agree on UTF-8.
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			bool force = false;
			bool skipLicense = false;
			int parallel = 1;
			string language = null;
			List<string> inputs = new List<string>();
			List<string> ecgFiles = new List<string>();
			for (int i = 0; i < args.Length; i++)
			{
				string arg = args[i];
				if (arg.EndsWith(".ful", StringComparison.OrdinalIgnoreCase))
				{
					// Same as the GUI's Program.fillArgs: an explicit waveform file
					// for a Schiller metadata .xml.
					ecgFiles.Add(arg);
				}
				else if (arg == "-force")
				{
					force = true;
				}
				else if (arg == "-parallel" && i + 1 < args.Length && int.TryParse(args[i + 1], out parallel))
				{
					i++;
				}
				else if (arg == "-lang" && i + 1 < args.Length)
				{
					language = args[++i];
				}
				else if (string.Equals(arg, SKIP_LICENSE_SWITCH, StringComparison.OrdinalIgnoreCase))
				{
					skipLicense = true;
				}
				else if (arg == "-h" || arg == "-help" || arg == "--help" || arg == "/?")
				{
					PrintUsage();
					return 0;
				}
				else
				{
					inputs.Add(arg);
				}
			}
			if (inputs.Count == 0)
			{
				PrintUsage();
				return 1;
			}
			List<KeyValuePair<string, string>> stressFiles = new List<KeyValuePair<string, string>>();
			List<string> files = ExpandInputs(inputs, stressFiles);
			ReportStressFiles(stressFiles);
			if (files.Count == 0)
			{
				if (stressFiles.Count > 0)
				{
					// The folder held nothing but stress recordings: already
					// reported, and skipping is no more a failure than
					// SKIP (cached) is.
					return 0;
				}
				Console.WriteLine("ERROR: no .xml input files found");
				return AnalysisRunner.EXIT_FILE_ERROR;
			}
			// Report cached results up front (no engine, no license, no log4net):
			// analyzing the same file again is a fast no-op unless -force is given.
			if (!force)
			{
				List<string> pending = new List<string>();
				foreach (string file in files)
				{
					string bspFile = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(file)), HyperQAnalysisRest.StoreTests.GetFileName(file));
					if (File.Exists(bspFile))
					{
						Console.WriteLine("SKIP (cached): " + bspFile);
					}
					else
					{
						pending.Add(file);
					}
				}
				files = pending;
				if (files.Count == 0)
				{
					return 0;
				}
			}
			if (files.Count == 1)
			{
				InitEnvironment(language);
				// An explicit .ful only pairs unambiguously with a single .xml;
				// in a batch every file resolves its own.
				return AnalysisRunner.RunOne(files[0], (ecgFiles.Count == 1) ? ecgFiles[0] : null, force, skipLicense);
			}
			return RunBatch(files, force, Math.Max(1, parallel), language, skipLicense);
		}

		// Same pre-window initialization as Program.Main in the GUI exe:
		// .lang resources, bsp.properties, log4net. The language comes from
		// -lang, else LANGUAGE in bsp.properties, else this exe's own config, else a sibling GUI exe config, so
		// localized texts (the HQ result written into the _vis.xml) match what
		// the GUI would produce next to it.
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
				BSPResources.ResourceManager.LoadResource(resourcesDir, string.Format("Resources.{0}.lang", language), BSPResources.ResourceManager.ProductType.Rest);
			}
			else
			{
				BSPResources.ResourceManager.LoadDefault(resourcesDir, BSPResources.ResourceManager.ProductType.Rest);
			}
			BSPAppSettings.InitSettings();
			ConfigureLogging(runDir);
		}

		// Logging is best-effort: with -parallel several processes race to open
		// the log file, and both Configure and the relock below can fail on
		// the losers. Analysis must not care. Configuring twice would duplicate
		// the appenders, so the first call wins (ReportStressFiles may have
		// come first).
		private static void ConfigureLogging(string runDir)
		{
			if (_loggingConfigured)
			{
				return;
			}
			_loggingConfigured = true;
			try
			{
				// This exe's own config carries a log4net section (own log file,
				// minimal lock); fall back to a sibling GUI exe config.
				string ownConfig = Assembly.GetEntryAssembly().Location + ".config";
				if (File.Exists(ownConfig))
				{
					XmlConfigurator.Configure(new FileInfo(ownConfig));
				}
				if (log4net.LogManager.GetRepository().GetAppenders().Length == 0)
				{
					string logConfig = Path.Combine(runDir, "HyperQAnalysisRest.exe.config");
					if (File.Exists(logConfig))
					{
						XmlConfigurator.Configure(new FileInfo(logConfig));
					}
				}
				// Switch FileAppenders to a minimal (per-write) lock so all
				// concurrent CLI processes can share the log file.
				foreach (log4net.Appender.IAppender appender in log4net.LogManager.GetRepository().GetAppenders())
				{
					log4net.Appender.FileAppender fileAppender = appender as log4net.Appender.FileAppender;
					if (fileAppender != null)
					{
						try
						{
							fileAppender.LockingModel = new log4net.Appender.FileAppender.MinimalLock();
							fileAppender.ActivateOptions();
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
		}

		private static string ReadGuiExeLanguage(string runDir)
		{
			try
			{
				string configFile = Path.Combine(runDir, "HyperQAnalysisRest.exe.config");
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

		// A folder is walked to the bottom: recordings arrive filed one
		// directory per patient or per day, and a folder handed to this
		// analyzer means "everything under here".
		//
		// Files picked up from a folder are filtered by test type: an exercise
		// (stress) recording lying next to the resting ones -- the acquisition
		// software writes both for the same patient -- is not a rest test, so
		// it is reported (see ReportStressFiles) instead of analyzed as one.
		// A file named explicitly on the command line is left alone: that is
		// the operator's own choice, and the GUI analyzes it too.
		private static List<string> ExpandInputs(List<string> inputs, List<KeyValuePair<string, string>> stressFiles)
		{
			List<string> files = new List<string>();
			foreach (string input in inputs)
			{
				if (Directory.Exists(input))
				{
					foreach (string file in from f in EnumerateXmlFiles(input)
						where string.Equals(Path.GetExtension(f), ".xml", StringComparison.OrdinalIgnoreCase)
							&& !f.EndsWith("_vis.xml", StringComparison.OrdinalIgnoreCase)
						orderby f
						select f)
					{
						string detail;
						if (TestFileType.IsStressFile(file, out detail))
						{
							stressFiles.Add(new KeyValuePair<string, string>(file, detail));
						}
						else
						{
							files.Add(file);
						}
					}
				}
				else
				{
					files.Add(input);
				}
			}
			return files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		}

		// The tree is walked one directory at a time rather than with
		// SearchOption.AllDirectories, which abandons the whole enumeration as
		// soon as a single subdirectory refuses access -- on a shared drive
		// that is a realistic way to lose an entire batch. Here only the
		// unreadable directory is lost, and it is said out loud.
		private static IEnumerable<string> EnumerateXmlFiles(string root)
		{
			List<string> files = new List<string>();
			Stack<string> folders = new Stack<string>();
			folders.Push(root);
			while (folders.Count > 0)
			{
				string folder = folders.Pop();
				try
				{
					foreach (string subFolder in Directory.GetDirectories(folder))
					{
						folders.Push(subFolder);
					}
					files.AddRange(Directory.GetFiles(folder, "*.xml"));
				}
				catch (Exception ex)
				{
					Console.WriteLine("WARNING: cannot read " + folder + ": " + ex.Message);
				}
			}
			return files;
		}

		// Skipped stress recordings go to the screen and to the log: quietly
		// leaving files out of a batch would look like the batch had simply
		// missed them.
		private static void ReportStressFiles(List<KeyValuePair<string, string>> stressFiles)
		{
			if (stressFiles.Count == 0)
			{
				return;
			}
			// A batch parent otherwise never touches log4net (each child
			// configures its own logging); do it now so the skip is on record.
			ConfigureLogging(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location));
			log4net.ILog log = log4net.LogManager.GetLogger(typeof(Program));
			foreach (KeyValuePair<string, string> stressFile in stressFiles)
			{
				Console.WriteLine(string.Format("SKIP (stress test, not a rest recording): {0}  [{1}]", stressFile.Key, stressFile.Value));
				log.Warn(string.Format("Skipped {0}: {1} marks it as an exercise (stress) recording, which this rest analyzer does not analyze", stressFile.Key, stressFile.Value));
			}
		}

		// One child process per file: the engine (HyperQEngineAdaptor over the
		// native BSP_Engine_Algorithm.dll) is a stateful per-process singleton,
		// so this is what makes -parallel actually scale across CPU cores.
		// Child output is buffered and printed per file to keep it readable.
		//
		// Concurrency is handed out as numbered slots rather than as a plain
		// semaphore count: every slot owns a private directory the child runs the
		// native engine in (AnalysisRunner.IsolateEngineDirectory), because that
		// engine's own log file is shared through the working directory and is
		// not multi-process safe. One directory per slot, not per file, keeps
		// their number bounded by -parallel however long the batch is.
		private static int RunBatch(List<string> files, bool force, int parallel, string language, bool skipLicense)
		{
			string selfExe = Assembly.GetEntryAssembly().Location;
			string exeDir = Path.GetDirectoryName(selfExe);
			Stopwatch stopwatch = Stopwatch.StartNew();
			int worstExitCode = 0;
			int okCount = 0;
			int failCount = 0;
			object consoleLock = new object();
			using (BlockingCollection<int> slots = new BlockingCollection<int>(new ConcurrentQueue<int>()))
			{
				for (int slot = 1; slot <= parallel; slot++)
				{
					slots.Add(slot);
				}
				List<Task> tasks = new List<Task>();
				foreach (string file in files)
				{
					// Absolute: the child resolves it after moving into its own
					// engine directory, and it may already run with a working
					// directory of its own anyway.
					string captured = Path.GetFullPath(file);
					int mySlot = slots.Take();
					tasks.Add(Task.Factory.StartNew(delegate
					{
						try
						{
							StringBuilder childArgs = new StringBuilder();
							if (force)
							{
								childArgs.Append("-force ");
							}
							if (language != null)
							{
								childArgs.Append("-lang ").Append(language).Append(' ');
							}
							if (skipLicense)
							{
								childArgs.Append(SKIP_LICENSE_SWITCH).Append(' ');
							}
							childArgs.Append('"').Append(captured).Append('"');
							ProcessStartInfo startInfo = new ProcessStartInfo(selfExe, childArgs.ToString())
							{
								UseShellExecute = false,
								CreateNoWindow = true,
								RedirectStandardOutput = true,
								RedirectStandardError = true,
								WorkingDirectory = exeDir
							};
							startInfo.EnvironmentVariables[AnalysisRunner.ENGINE_DIR_VAR] = Path.Combine(exeDir, "log", "engine", "slot" + mySlot);
							using (Process child = Process.Start(startInfo))
							{
								string output = child.StandardOutput.ReadToEnd();
								string errors = child.StandardError.ReadToEnd();
								child.WaitForExit();
								lock (consoleLock)
								{
									Console.Write(output);
									if (errors.Length > 0)
									{
										Console.Write(errors);
									}
									if (child.ExitCode == 0)
									{
										okCount++;
									}
									else
									{
										failCount++;
										// A child that dies in native code (engine access
										// violation, stack overflow) exits with a negative
										// NTSTATUS and prints nothing at all -- say so
										// instead of leaving a blank line in the batch log,
										// and don't let Math.Max swallow it into 0.
										Console.WriteLine(string.Format("ERROR: analysis process for {0} exited with code {1} (0x{1:X8})", captured, child.ExitCode));
										int code = ((child.ExitCode < 0) ? AnalysisRunner.EXIT_ANALYSIS_FAILED : child.ExitCode);
										worstExitCode = Math.Max(worstExitCode, code);
									}
								}
							}
						}
						catch (Exception ex)
						{
							// Starting the child (or reading its output) failed --
							// one unusable file must not abort the whole batch
							// through Task.WaitAll.
							lock (consoleLock)
							{
								failCount++;
								Console.WriteLine("ERROR: cannot run the analysis process for " + captured + ": " + ex.Message);
								worstExitCode = Math.Max(worstExitCode, AnalysisRunner.EXIT_ANALYSIS_FAILED);
							}
						}
						finally
						{
							slots.Add(mySlot);
						}
					}));
				}
				Task.WaitAll(tasks.ToArray());
			}
			Console.WriteLine(string.Format("Batch done in {0:0.0}s: {1} succeeded, {2} failed ({3} file(s), {4} parallel)", stopwatch.Elapsed.TotalSeconds, okCount, failCount, files.Count, parallel));
			return worstExitCode;
		}

		private static void PrintUsage()
		{
			Console.WriteLine("HyperQAnalysisRestCli - headless HyperQ rest analysis (no GUI)");
			Console.WriteLine();
			Console.WriteLine("Usage: HyperQAnalysisRestCli [-force] [-parallel N] [-lang en|cn] <file.xml|folder> ... [file.ful]");
			Console.WriteLine();
			Console.WriteLine("  <file.xml>    test metadata file; Edan FDA-XML carries the waveform data");
			Console.WriteLine("                itself, a Schiller .xml is paired with the .ful next to it.");
			Console.WriteLine("                The <name>_bsp result and <name>_vis.xml are written next to it");
			Console.WriteLine("  <file.ful>    optional explicit waveform file for a single Schiller .xml");
			Console.WriteLine("  <folder>      analyze every .xml file in the folder and its subfolders");
			Console.WriteLine("                (_vis.xml files and stress recordings are skipped)");
			Console.WriteLine("  -force        re-analyze even if a _bsp result already exists");
			Console.WriteLine("  -parallel N   with multiple files: run N analyses concurrently");
			Console.WriteLine("                (one process per file; each consumes one license test)");
			Console.WriteLine("  -lang en|cn   result language (default: the GUI exe's config setting)");
		}
	}
}
