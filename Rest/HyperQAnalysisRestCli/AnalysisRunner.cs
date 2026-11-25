using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using HyperQAnalysisRest;
using License;
using log4net;

namespace HyperQAnalysisRestCli
{
	// One-file analysis pipeline. Mirrors the GUI flow
	// HyperQWin.CalcAnalysisWork -> CalcAnalysis -> TestManager.Run followed by
	// UpdateHQSummary (HyperQWin.cs:387), minus
	// every WinForms dependency. Uses the synchronous engine path
	// (RunECGAnalysisSync), which is the same loop without the
	// ProgressWin/BackgroundWorker plumbing.
	internal static class AnalysisRunner
	{
		public const int EXIT_OK = 0;
		public const int EXIT_FILE_ERROR = 2;
		public const int EXIT_LICENSE = 3;
		public const int EXIT_ANALYSIS_FAILED = 4;

		// Serializes the registry read-decrement-write in RegistryHelper.UseTest
		// across concurrent CLI processes (the GUI app never runs analyses in
		// parallel, so the License project itself has no such guard).
		private const string LICENSE_MUTEX_NAME = "BSP.HyperQ.Rest.LicenseCounter";

		// Set by the parent process on every batch child (see Program.RunBatch):
		// the directory that child runs the native engine in.
		internal const string ENGINE_DIR_VAR = "HYPERQRESTCLI_ENGINE_DIR";

		private static readonly ILog _log = LogManager.GetLogger(typeof(AnalysisRunner));

		public static int RunOne(string metaFile, bool force)
		{
			return RunOne(metaFile, null, force);
		}

		// skipLicense comes from the internal switch in Program: no test is
		// consumed and an empty license does not stop the analysis.
		public static int RunOne(string metaFile, string ecgFileOverride, bool force, bool skipLicense = false)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			metaFile = Path.GetFullPath(metaFile);
			if (!File.Exists(metaFile))
			{
				Console.WriteLine("ERROR: file not found: " + metaFile);
				return EXIT_FILE_ERROR;
			}
			string bspFile = Path.Combine(Path.GetDirectoryName(metaFile), StoreTests.GetFileName(metaFile));
			if (File.Exists(bspFile) && !force)
			{
				Console.WriteLine("SKIP (cached): " + bspFile);
				return EXIT_OK;
			}
			// Edan FDA-XML holds metadata and waveform in one file; a Schiller
			// .xml is paired with a separate .ful (the GUI always gets that path
			// as a command-line argument or from the file browser).
			string ecgFile = metaFile;
			if (!EdanMetaData.IsEdanFile(metaFile))
			{
				ecgFile = ResolveFulFile(metaFile, ecgFileOverride);
				if (string.IsNullOrEmpty(ecgFile))
				{
					Console.WriteLine("ERROR: ECG data file (.ful) not found for " + metaFile);
					return EXIT_FILE_ERROR;
				}
			}
			if (!ConsumeLicenseTest(skipLicense, metaFile, ecgFile))
			{
				return EXIT_LICENSE;
			}
			IsolateEngineDirectory();
			TestManager testManager = TestManager.GetInstance();
			if (!testManager.RunSync(metaFile, ecgFile, null, out bspFile))
			{
				Console.WriteLine("ERROR: analysis failed for " + metaFile);
				return EXIT_ANALYSIS_FAILED;
			}
			ResultSummary summary = ResultSummary.Build(DataManager.GetInstance().HQHandler, testManager.GetQRSDuration());
			_log.Info("Headless analysis completed, results saved to " + bspFile);
			Console.WriteLine(string.Format("OK ({0:0.0}s): {1}  [{2}]", stopwatch.Elapsed.TotalSeconds, bspFile, summary.HQResult));
			return EXIT_OK;
		}

		// The native engine (BSP_Engine_Algorithm) opens its own log,
		// log\BSPAlgorithm.log, relative to the process working directory, and it
		// is not multi-process safe: when two engines initialize against the same
		// file at the same time, one process dies in native code without any
		// managed exception (exit code 0xC0000409, STATUS_STACK_BUFFER_OVERRUN).
		// A batch child therefore moves into the private directory its parent
		// assigned it just before the engine is created. Nothing else in the
		// pipeline is working-directory relative: the input paths are already
		// absolute here, bsp.properties and Resources\ resolve against the exe
		// folder, and log4net has opened log\log-hyperQRestCli.txt (absolute by
		// then) while the working directory was still the exe folder, so all
		// children keep sharing that one log.
		private static void IsolateEngineDirectory()
		{
			string engineDir = Environment.GetEnvironmentVariable(ENGINE_DIR_VAR);
			if (string.IsNullOrEmpty(engineDir))
			{
				return;
			}
			try
			{
				Directory.CreateDirectory(engineDir);
				Directory.SetCurrentDirectory(engineDir);
			}
			catch (Exception ex)
			{
				_log.Warn("Cannot use the private engine directory " + engineDir + ": " + ex.Message);
			}
		}

		// The dongle probe goes through the mixed-mode HASP interop in
		// License.dll, which throws outright on a machine without the driver;
		// no dongle simply means the registry soft license decides.
		private static bool IsHaspLicensed()
		{
			try
			{
				return BSPLicense.IsHaspConnected() && BSPLicense.CanDoTest();
			}
			catch (Exception ex)
			{
				_log.Warn("HASP probe failed, falling back to the registry license: " + ex.Message);
				return false;
			}
		}

		// Finds the waveform file belonging to a Schiller metadata .xml. Returns
		// "" when there is none.
		//   1. an explicit .ful given on the command line (what the GUI's
		//      fillArgs does with its second argument),
		//   2. the sibling file with the same base name -- how the acquisition
		//      software writes the pair, and what the saved-test list pairs up,
		//   3. the name written inside the .xml (StoreTests.GetFulFile). This is
		//      last because it reads the raw file text: a name containing
		//      non-ASCII characters comes back XML-escaped (&#23447;) and never
		//      resolves.
		private static string ResolveFulFile(string metaFile, string ecgFileOverride)
		{
			if (!string.IsNullOrEmpty(ecgFileOverride))
			{
				string fullOverride = Path.GetFullPath(ecgFileOverride);
				if (File.Exists(fullOverride))
				{
					return fullOverride;
				}
				_log.Warn("ECG data file not found: " + fullOverride);
			}
			string sibling = Path.ChangeExtension(metaFile, ".ful");
			if (File.Exists(sibling))
			{
				return sibling;
			}
			try
			{
				string namedInXml = StoreTests.GetFulFile(metaFile);
				if (!string.IsNullOrEmpty(namedInXml) && File.Exists(namedInXml))
				{
					return namedInXml;
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return "";
		}

		// Mirrors HyperQWin.CalcAnalysis: a connected HASP dongle bypasses the
		// registry counter; otherwise one test is consumed from the registry
		// soft license. The GUI's fallback is an interactive LicenseWin dialog,
		// which a console tool cannot show.
		private static bool ConsumeLicenseTest(bool skipLicense, string metaFile, string ecgFile)
		{
			if (skipLicense)
			{
				// Registry counter untouched (and no dongle probe): neither read
				// nor decremented.
				_log.Info("License check skipped (internal switch)");
				return true;
			}
			if (IsHaspLicensed())
			{
				return true;
			}
			CommonUtils.Version version = new CommonUtils.Version(BSPResources.Texts.ProductVersion);
			using (Mutex mutex = new Mutex(false, LICENSE_MUTEX_NAME))
			{
				bool acquired = false;
				try
				{
					try
					{
						acquired = mutex.WaitOne(TimeSpan.FromSeconds(30));
					}
					catch (AbandonedMutexException)
					{
						acquired = true;
					}
					// A recording is charged once: analysing it again (-force, a lost _bsp) is free.
					string recording = AnalyzedRecordings.Fingerprint(metaFile, ecgFile);
					if (AnalyzedRecordings.IsCharged(AnalyzedRecordings.RestLedger, recording))
					{
						_log.Info("No license test used for " + metaFile + ": this recording was already charged");
						return true;
					}
					int numberOfTests;
					if (!RegistryHelper.UseTest(ProductType.Rest, version, out numberOfTests))
					{
						Console.WriteLine("ERROR: no license tests remaining (run the HyperQAnalysisRest GUI to enter a new license key)");
						return false;
					}
					AnalyzedRecordings.RecordCharge(AnalyzedRecordings.RestLedger, recording);
					return true;
				}
				finally
				{
					if (acquired)
					{
						mutex.ReleaseMutex();
					}
				}
			}
		}
	}
}
