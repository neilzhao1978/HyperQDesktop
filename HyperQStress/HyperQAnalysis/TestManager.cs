using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CommonUtils;
using DAQInterface.Edan;
using HyperQAnalysis.Settings;
using HyperQAnalysis.TestMetaDataParsers;
using License;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class TestManager
	{
		public enum TestStage
		{
			Rest,
			Stress,
			Recovery,
			None
		}

		public enum ParseStatus
		{
			Success,
			FileTooLong,
			ParseError
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(TestManager));
		private static TestManager _testManager;
		private PatientInfo _patientInfo;
		private AnalysisTestInfo _testInfo;
		private ClinicInfo _clinicInfo;
		private TestMetaData metadata;
		private bool parseStatus;
		private bool printRMSToFile;
		private int _startStress;
		public ClinicInfo ClinicInfo => _clinicInfo;

		public DeviceType DeviceType { get; set; }

		// Exam info (门诊号 / 住院号 / 医院名称 / 申请科室 / 病床号, ...) fetched from the ENS database
		// in the background when a test is opened; empty until that lookup has finished.
		// Transient only — deliberately NOT part of PatientInfo, so the _bsp serialization schema
		// is unchanged and old records still load.
		public string OutpatientNo => EnsExam.OutpatientNo;

		public string InpatientNo => EnsExam.InpatientNo;

		public string HospitalName => EnsExam.HospitalName;

		public string Department => EnsExam.Department;

		public string BedNo => EnsExam.BedNo;

		/// <summary>The ENS exam of the open test, or an empty record while the lookup runs or when there is none.</summary>
		public EnsExamRecord EnsExam { get; private set; } = new EnsExamRecord();

#if !HEADLESS
		/// <summary>Raised on a worker thread when a lookup for the open test has finished.</summary>
		public event EventHandler EnsExamChanged;

		private EnsExamKey _ensExamKey;

		private Task<EnsExamRecord> _ensExamTask = Task.FromResult(new EnsExamRecord());

		private readonly object _ensExamLock = new object();
#endif

		// File the currently loaded test came from: the vendor XML for a fresh analysis, the
		// "<name>_bsp" record when a saved test is opened. Transient only - not part of the
		// _bsp serialization - and used to name exported files after the original recording.
		public string CurrentTestFile { get; private set; }

		// The original recording's file name without extension, e.g.
		// "朱元洪-20260726-143830-男-56岁" for both "朱元洪-20260726-143830-男-56岁.XML" and its
		// "朱元洪-20260726-143830-男-56岁_bsp" record. Empty when no test has been loaded.
		public string CurrentTestBaseName
		{
			get
			{
				if (string.IsNullOrEmpty(CurrentTestFile))
				{
					return string.Empty;
				}
				string filename = Path.GetFileName(CurrentTestFile);
				if (filename.EndsWith(StoreTests.FILE_SUFFIX))
				{
					return filename.Substring(0, filename.Length - StoreTests.FILE_SUFFIX.Length);
				}
				return Path.GetFileNameWithoutExtension(filename);
			}
		}

		public PatientInfo PatientInfo => _patientInfo;
		public AnalysisTestInfo AnalysisTestInfo => _testInfo;
		public TestMetaData Metadata => metadata;

		public int StartStress
		{
			get
			{
				return _testInfo.StartStress;
			}
			set
			{
				_startStress = value;
			}
		}

		public int StartRecovery => _testInfo.StartRecovery;
		public int TestDuration => DateUtils.TimeDiffInSec(_testInfo.StartTime, _testInfo.EndTime);
		public string TestProtocol => _testInfo.Protocol;

		public static TestManager GetInstance()
		{
			if (_testManager == null)
			{
				_testManager = new TestManager();
			}
			return _testManager;
		}

		public ParseStatus PrepareMetaData(string patientMetaFile)
		{
			CurrentTestFile = patientMetaFile;
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			metadata = new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
			parseStatus = metadata.Parse(isSavedTest: false);
			if (parseStatus)
			{
				if ((_testInfo.EndTime - _testInfo.StartTime).TotalMinutes > 60.0)
				{
					parseStatus = false;
					return ParseStatus.FileTooLong;
				}
				return ParseStatus.Success;
			}
			return ParseStatus.ParseError;
		}

#if !HEADLESS
		public bool Run(string patientMetaFile, string ecgFile, List<StressTestHistory> stressTestHistorys, int numberOfTestsLeft, out string bspFile)
		{
			bspFile = string.Empty;
			if (stressTestHistorys == null)
			{
				stressTestHistorys = new List<StressTestHistory>();
			}
			if (parseStatus)
			{
				_log.Info($"Starting ECG analysis, meta: {patientMetaFile}, device: {metadata.DeviceType}");
				DataManager.GetInstance().Init(metadata.DeviceType);
				bool analysisSucceeded = DataManager.GetInstance().RunECGAnalysis(patientMetaFile, ecgFile, metadata.StartTimeInFile, numberOfTestsLeft);
				if (!analysisSucceeded)
				{
					_log.Error("ECG analysis failed for " + patientMetaFile);
				}
				if (analysisSucceeded)
				{
					HQTrend hqTrend = DataManager.GetInstance().HQHandler.HQTrend;
					HRTrend hrTrend = DataManager.GetInstance().HRHandler.HRTrend;
					DataManager.GetInstance().HQHandler.SaveLongAveECGData();
					DataManager.GetInstance().ExerciseECG.calculate_excercise_ecg_parameters();
					DataManager.GetInstance().LeadResults.update_lead_results();
					if (printRMSToFile)
					{
						SaveHQTrend(ecgFile, hqTrend);
					}
					stressTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(0));
					analysisSucceeded = StoreTests.Save(ref _testInfo, ref _patientInfo, ref _clinicInfo, ref hqTrend, ref hrTrend, patientMetaFile, stressTestHistorys, DataManager.GetInstance().HQHandler.LongAveECGDataObj, DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj(), DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
					BSPLicense.TestPerformed();
					_log.Info(analysisSucceeded ? ("Analysis completed, results saved to " + bspFile) : "Analysis completed but saving results failed");
				}
				return analysisSucceeded;
			}
			_log.Error("Failed to parse the meta data file");
			return false;
		}
#endif

		public bool RunSync(string patientMetaFile, string ecgFile, MetaData metaData, out string bspFile)
		{
			CurrentTestFile = patientMetaFile;
			bspFile = string.Empty;
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			TestMetaData testMetaData = new TestMetaData(patientMetaFile, metaData, ref _testInfo, ref _patientInfo, ref _clinicInfo);
			bool succeeded = testMetaData.Parse(isSavedTest: false);
			if (succeeded)
			{
				DataManager.GetInstance().Init(testMetaData.DeviceType);
				succeeded = DataManager.GetInstance().RunECGAnalysisSync(patientMetaFile, ecgFile, testMetaData.StartTimeInFile, testMetaData.EnergyFactor);
				if (succeeded)
				{
					HQTrend hqTrend = DataManager.GetInstance().HQHandler.HQTrend;
					HRTrend hrTrend = DataManager.GetInstance().HRHandler.HRTrend;
					DataManager.GetInstance().HQHandler.SaveLongAveECGData();
					DataManager.GetInstance().ExerciseECG.calculate_excercise_ecg_parameters();
					DataManager.GetInstance().LeadResults.update_lead_results();
					if (printRMSToFile)
					{
						SaveHQTrend(ecgFile, hqTrend);
					}
					succeeded = StoreTests.Save(ref _testInfo, ref _patientInfo, ref _clinicInfo, ref hqTrend, ref hrTrend, patientMetaFile, new List<StressTestHistory>(), DataManager.GetInstance().HQHandler.LongAveECGDataObj, DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj(), DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
				}
			}
			else
			{
				_log.Error("Failed to parse the meta data file");
			}
			return succeeded;
		}

		public void SetEditQRSDuration(int[] qrsPos)
		{
			DataManager.GetInstance().HQHandler.EditRelQRSPos = qrsPos;
		}

		public void SaveHQTrend(string patientDatFile, HQTrend hqTrend)
		{
			if (hqTrend != null)
			{
				string[] leadRows = new string[12];
				for (int i = 0; i < 12; i++)
				{
					leadRows[i] = "";
				}
				for (int j = 0; j < hqTrend.NumOfSamples * 12; j++)
				{
					ref string leadRow = ref leadRows[j % 12];
					leadRow = leadRow + hqTrend.ValData[j] + ",";
				}
				StringBuilder csvBuilder = new StringBuilder();
				for (int k = 0; k < 12; k++)
				{
					csvBuilder.AppendLine(leadRows[k].Trim(','));
				}
				File.WriteAllText(Path.Combine(patientDatFile.Substring(0, patientDatFile.LastIndexOf('\\') + 1), "RMS-" + patientDatFile.Substring(patientDatFile.LastIndexOf('\\') + 1) + ".csv"), csvBuilder.ToString());
			}
		}

		public void Load(string patientDatFile, bool isHistory)
		{
			CurrentTestFile = patientDatFile;
			DataManager.GetInstance().ToString();
			DataManager.GetInstance().Init(DeviceType);
			List<LeadResult> leadResults = new List<LeadResult>();
			StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out _clinicInfo, out var hqTrend, out var hrTrend, out var longAveECGData, out var stressTestHistorys, out var exerciseEcg, out leadResults);
			if (printRMSToFile)
			{
				SaveHQTrend(patientDatFile, hqTrend);
			}
			if (!isHistory)
			{
				if (stressTestHistorys.Count == 0 && _testInfo != null)
				{
					stressTestHistorys.Add(BSPAppSettings.GetEmptyHistorySetting(1, _testInfo.Created));
				}
				stressTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(stressTestHistorys[stressTestHistorys.Count - 1].Index + 1));
				string bspFile = string.Empty;
				StoreTests.Save(ref _testInfo, ref _patientInfo, ref _clinicInfo, ref hqTrend, ref hrTrend, patientDatFile, stressTestHistorys, longAveECGData, exerciseEcg, leadResults, out bspFile);
			}
			DataManager.GetInstance().Load(ref hqTrend, ref hrTrend, ref longAveECGData, ref exerciseEcg, ref leadResults);
#if !HEADLESS
			RefreshEnsExamInfo();
#endif
		}

		public void UpdatePatientData(string patientDatFile)
		{
			string patientFilename = patientDatFile.Replace("_bsp", ".xml");
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			if (new TestMetaData(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo).Parse(isSavedTest: false))
			{
				StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out _clinicInfo, out var hqTrend, out var hrTrend, out var longAveECGData, out var stressTestHistorys, out var exerciseEcg, out var leadResults);
				if (AnalysisTestInfo != null)
				{
					AnalysisTestInfo.TestDevice = testInfo.TestDevice;
				}
				_patientInfo.FirstName = patientInfo.FirstName;
				_patientInfo.LastName = patientInfo.LastName;
				_patientInfo.BirthDate = patientInfo.BirthDate;
				_patientInfo.IsMale = patientInfo.IsMale;
				_patientInfo.Weight = patientInfo.Weight;
				_patientInfo.Height = patientInfo.Height;
				StoreTests.Save(ref _testInfo, ref _patientInfo, ref _clinicInfo, ref hqTrend, ref hrTrend, patientDatFile, stressTestHistorys, longAveECGData, exerciseEcg, leadResults, out var _);
				_testInfo.TestDevice = testInfo.TestDevice;
			}
		}

#if !HEADLESS
		// The patient id as the hospital knows it: Edan's four-part
		// "1.202607240009.20260724.173505" shortened to "202607240009", any other format passed
		// through unchanged. Used wherever the id is shown - the patient panel and the report.
		public string ShortPatientId => EnsDbReader.ExtractEnsPatientId(_patientInfo?.Id);

		// The ENS values are not part of the _bsp record, so they are re-fetched every time the
		// patient data changes: after a fresh parse and after loading a saved test. The lookup
		// runs in the background - opening a test never waits for the database - and is matched
		// on the exam id the recording carries (EnsExamKey). Opening the same exam again, as the
		// analysis does when it loads its own fresh result, reuses the running lookup;
		// retryIfNotFound (the print form) asks again when that lookup found nothing - the
		// database may have been down, or the exam not yet registered, when the test was opened.
		public void RefreshEnsExamInfo(bool retryIfNotFound = false)
		{
			if (_patientInfo == null)
			{
				return;
			}
			EnsExamKey key = EnsExamKey.FromTest(CurrentTestFile, _patientInfo.Id, _testInfo?.StartTime ?? DateTime.MinValue);
			lock (_ensExamLock)
			{
				bool lookupFailed = _ensExamTask.IsCompleted && !_ensExamTask.Result.Found;
				if (key.Equals(_ensExamKey) && !(retryIfNotFound && lookupFailed))
				{
					return;
				}
				_ensExamKey = key;
				EnsExam = new EnsExamRecord();
				_ensExamTask = EnsDbReader.Instance.GetExamRecordAsync(key);
			}
			_log.Info("ENS lookup started for " + key);
			_ensExamTask.ContinueWith(delegate(Task<EnsExamRecord> finished)
			{
				lock (_ensExamLock)
				{
					// A later test may have been opened meanwhile; its own lookup wins.
					if (!key.Equals(_ensExamKey))
					{
						return;
					}
					EnsExam = finished.Result;
				}
				EnsExamChanged?.Invoke(this, EventArgs.Empty);
			}, TaskContinuationOptions.OnlyOnRanToCompletion);
		}

		/// <summary>The running (or finished) ENS lookup of the open test. Never faults.</summary>
		public Task<EnsExamRecord> GetEnsExamAsync()
		{
			lock (_ensExamLock)
			{
				return _ensExamTask;
			}
		}

		/// <summary>
		/// Waits up to <paramref name="timeout"/> for the open test's ENS lookup - for the
		/// printout and headless report paths, which cannot fill in values later - and returns
		/// whatever is known by then (an empty record when the lookup has not finished).
		/// </summary>
		public EnsExamRecord WaitForEnsExam(TimeSpan timeout)
		{
			Task<EnsExamRecord> task = GetEnsExamAsync();
			if (task.Wait(timeout))
			{
				return task.Result;
			}
			_log.Warn("ENS lookup not finished after " + timeout.TotalSeconds + " s; continuing without its values");
			return new EnsExamRecord();
		}
#endif

		public int GetPatientAge()
		{
			return DateUtils.GetAge(_patientInfo.BirthDate, _testInfo.StartTime);
		}

		public int GetQRSDuration()
		{
			return (_testInfo.QRSPos2 - _testInfo.QRSPos1) * 1000 / DataManager.GetInstance().EcgDevice.SamplingRate;
		}
	}
}
