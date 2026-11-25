using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using CommonUtils;
using HyperQAnalysis;
using HyperQAnalysis.Settings;
using License;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysisCli
{
	// One-file analysis pipeline. Mirrors the GUI flow
	// HyperQWin.CalcAnalysisWork -> CalcAnalysis -> TestManager.Run followed by
	// the post-save HQ summary append (HyperQWin.cs:452), minus every WinForms
	// dependency. Uses the synchronous engine path (RunECGAnalysisSync), which
	// is the same loop without the ProgressWin/BackgroundWorker plumbing.
	internal static class AnalysisRunner
	{
		public const int EXIT_OK = 0;
		public const int EXIT_FILE_ERROR = 2;
		public const int EXIT_LICENSE = 3;
		public const int EXIT_ANALYSIS_FAILED = 4;

		// Serializes the registry read-decrement-write in RegistryHelper.UseTest
		// across concurrent CLI processes (the GUI app never runs analyses in
		// parallel, so the License project itself has no such guard).
		private const string LICENSE_MUTEX_NAME = "BSP.HyperQ.Stress.LicenseCounter";

		// Set by the parent process on every batch child (see Program.RunBatch):
		// the directory that child runs the native engine in.
		internal const string ENGINE_DIR_VAR = "HYPERQCLI_ENGINE_DIR";

		private static readonly ILog _log = LogManager.GetLogger(typeof(AnalysisRunner));

		// skipLicense comes from the internal switch in Program: no test is
		// consumed and an empty license does not stop the analysis.
		public static int RunOne(string metaFile, bool force, bool skipLicense = false)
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
			TestManager testManager = TestManager.GetInstance();
			TestManager.ParseStatus parseStatus = testManager.PrepareMetaData(metaFile);
			if (parseStatus == TestManager.ParseStatus.FileTooLong)
			{
				Console.WriteLine("ERROR: " + string.Format(BSPResources.Texts.TestExceedsLimit, 60) + ": " + metaFile);
				return EXIT_FILE_ERROR;
			}
			if (parseStatus != TestManager.ParseStatus.Success)
			{
				Console.WriteLine("ERROR: cannot parse metadata: " + metaFile);
				return EXIT_FILE_ERROR;
			}
			TestMetaData metadata = testManager.Metadata;
			testManager.DeviceType = metadata.DeviceType;
			if (!ConsumeLicenseTest(skipLicense, metaFile, metadata.EcgDataFile))
			{
				return EXIT_LICENSE;
			}
			IsolateEngineDirectory();
			DataManager dataManager = DataManager.GetInstance();
			dataManager.Init(metadata.DeviceType);
			string ecgFile = string.IsNullOrEmpty(metadata.EcgDataFile) ? metaFile : metadata.EcgDataFile;
			// RunECGAnalysis (the GUI path) always configures the engine with the
			// device's energy factor; TestMetaData.EnergyFactor is only real for
			// Beecardia and returns 1.0 for everything else, which silently
			// breaks the analysis.
			bool succeeded = dataManager.RunECGAnalysisSync(metaFile, ecgFile, metadata.StartTimeInFile, dataManager.EcgDevice.EnergyFactor);
			if (!succeeded || dataManager.InitFailed)
			{
				Console.WriteLine("ERROR: analysis failed for " + metaFile);
				return EXIT_ANALYSIS_FAILED;
			}
			HQTrend hqTrend = dataManager.HQHandler.HQTrend;
			HRTrend hrTrend = dataManager.HRHandler.HRTrend;
			dataManager.HQHandler.SaveLongAveECGData();
			dataManager.ExerciseECG.calculate_excercise_ecg_parameters();
			dataManager.LeadResults.update_lead_results();
			List<StressTestHistory> stressTestHistorys = new List<StressTestHistory> { BSPAppSettings.GetCurrHistorySetting(0) };
			AnalysisTestInfo testInfo = testManager.AnalysisTestInfo;
			PatientInfo patientInfo = testManager.PatientInfo;
			ClinicInfo clinicInfo = testManager.ClinicInfo;
			succeeded = StoreTests.Save(ref testInfo, ref patientInfo, ref clinicInfo, ref hqTrend, ref hrTrend, metaFile, stressTestHistorys, dataManager.HQHandler.LongAveECGDataObj, dataManager.ExerciseECG.GetExerciseEcgObj(), dataManager.LeadResults.GetLeadResultObj(), out bspFile);
			if (!succeeded)
			{
				Console.WriteLine("ERROR: analysis completed but saving results failed for " + metaFile);
				return EXIT_ANALYSIS_FAILED;
			}
			string resultText;
			string hqSummary = HQSummaryBuilder.Build(dataManager.HQHandler, out resultText);
			StoreTests.AddHQData(bspFile, hqSummary);
			_log.Info("Headless analysis completed, results saved to " + bspFile);
			Console.WriteLine(string.Format("OK ({0:0.0}s): {1}  [{2}]", stopwatch.Elapsed.TotalSeconds, bspFile, resultText));
			return EXIT_OK;
		}

		// The native engine (BSP_Engine_Algorithm) opens its own log,
		// log\BSPAlgorithm.log, relative to the process working directory, and it
		// is not multi-process safe: when two engines initialize against the same
		// file at the same time, one process dies in native code without any
		// managed exception (exit code 0xC0000409, STATUS_STACK_BUFFER_OVERRUN).
		// A batch child therefore moves into the private directory its parent
		// assigned it just before the engine is created. Nothing else in the
		// pipeline is working-directory relative: the input path is already
		// absolute here, bsp.properties and Resources\ resolve against the exe
		// folder, and log4net has opened log\log-hyperQCli.txt (absolute by then)
		// while the working directory was still the exe folder, so all children
		// keep sharing that one log.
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

		// Mirrors HyperQWin.CalcAnalysis: a connected HASP dongle bypasses the
		// registry counter (kept for compile compat -- IsHaspConnected always
		// returns false since dongle support was removed); otherwise one test is
		// consumed from the registry soft license. The GUI's fallback is an
		// interactive LicenseWin dialog, which a console tool cannot show.
		private static bool ConsumeLicenseTest(bool skipLicense, string metaFile, string ecgFile)
		{
			if (skipLicense)
			{
				// Registry counter untouched: neither read nor decremented.
				_log.Info("License check skipped (internal switch)");
				return true;
			}
			if (BSPLicense.IsHaspConnected() && BSPLicense.CanDoTest())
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
					if (AnalyzedRecordings.IsCharged(AnalyzedRecordings.StressLedger, recording))
					{
						_log.Info("No license test used for " + metaFile + ": this recording was already charged");
						return true;
					}
					int numberOfTests;
					if (!RegistryHelper.UseTest(ProductType.Stress, version, out numberOfTests))
					{
						Console.WriteLine("ERROR: no license tests remaining (run the HyperQAnalysis GUI to enter a new license key)");
						return false;
					}
					AnalyzedRecordings.RecordCharge(AnalyzedRecordings.StressLedger, recording);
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
