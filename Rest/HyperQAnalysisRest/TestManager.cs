using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
#if !HEADLESS
using System.Threading.Tasks;
using System.Windows.Forms;
using HyperQAnalysisRest.Ens;
#endif
using CommonUtils;
using HyperQAnalysisRest.Settings;
using License;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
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

		private static readonly ILog _log = LogManager.GetLogger(typeof(TestManager));
		private static TestManager _testManager;
		private PatientInfo _patientInfo;
		private AnalysisTestInfo _testInfo;
		private ClinicInfo _clinicInfo;
		private int _startStress;
		public ClinicInfo ClinicInfo => _clinicInfo;

		// Exam info (门诊号 / 住院号 / 医院名称 / 申请科室 / 病床号) of the open test. Read from the
		// ENS database in the background as soon as the main window opens a test
		// (StartEnsLookup), then replaced by what the print plugin's form ends up with, edits
		// included (SetExamInfo). Empty until the lookup has answered, and cleared whenever
		// another test is opened. Transient only — deliberately NOT part of PatientInfo, so the
		// _bsp serialization schema is unchanged and old records still load.
		public string OutpatientNo => ExamInfo.OutpatientNo;

		public string InpatientNo => ExamInfo.InpatientNo;

		public string HospitalName => ExamInfo.HospitalName;

		public string Department => ExamInfo.Department;

		public string BedNo => ExamInfo.BedNo;

		public ExamInfo ExamInfo { get; private set; } = new ExamInfo();

		/// <summary>
		/// Raised when the exam info changes: the ENS lookup answered (on a worker thread), the
		/// plugin published its values, or a new test cleared them.
		/// </summary>
		public event EventHandler ExamInfoChanged;

#if !HEADLESS
		// The ENS lookup of the open test (StartEnsLookup) and the key it was made with.
		private EnsExamKey _ensExamKey;

		private Task<EnsExamRecord> _ensExamTask = Task.FromResult(new EnsExamRecord());

		private readonly object _ensExamLock = new object();

		// The plugin has published this test's exam info; a lookup finishing later must not
		// overwrite the operator's values with the database's.
		private bool _examInfoFromPlugin;

		// The exam information the operator saved for this test in the print form (保存), read
		// from its _bsp when the test opens (SavedExamInfo); null when there is none. Its
		// values win over ENS in the main window.
		private Dictionary<string, string> _savedExamInfo;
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

		public bool PrepareMetaData(string patientMetaFile)
		{
			SetCurrentTestFile(patientMetaFile);
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			bool parsed = EdanMetaData.IsEdanFile(patientMetaFile)
				? new EdanMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo).Parse()
				: new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo).Parse(bSavedTest: false);
#if !HEADLESS
			if (parsed)
			{
				StartEnsLookup();
			}
#endif
			return parsed;
		}

#if !HEADLESS
		public bool Run(string patientMetaFile, string ecgFile, List<RestTestHistory> restTestHistorys, int numberOfTestsLeft, out string bspFile)
		{
			SetCurrentTestFile(patientMetaFile);
			bspFile = string.Empty;
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			bool isEdan = EdanMetaData.IsEdanFile(patientMetaFile);
			bool succeeded;
			int startTimeInFile;
			if (isEdan)
			{
				// Edan FDA-XML: one file carries both metadata and waveform data.
				EdanMetaData edanMetaData = new EdanMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
				succeeded = edanMetaData.Parse();
				startTimeInFile = edanMetaData.StartTimeInFile;
				ecgFile = patientMetaFile;
			}
			else
			{
				TestMetaData testMetaData = new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
				succeeded = testMetaData.Parse(bSavedTest: false);
				startTimeInFile = testMetaData.StartTimeInFile;
			}
			if (succeeded)
			{
				// The exam info is looked up while the analysis runs.
				StartEnsLookup();
				DataManager.GetInstance().SetDevice(isEdan ? DAQInterface.DAQDevice.DEVICE_TYPES.Edan : DAQInterface.DAQDevice.DEVICE_TYPES.Schiller);
				DataManager.GetInstance().Init();
				succeeded = DataManager.GetInstance().RunECGAnalysis(patientMetaFile, ecgFile, startTimeInFile, numberOfTestsLeft);
				if (succeeded)
				{
					HQHandler hQHandler = DataManager.GetInstance().HQHandler;
					hQHandler.Save();
					hQHandler.SaveLongAveECGData();
					DataManager.GetInstance().LeadResults.update_lead_results();
					int[] relQRSPos = hQHandler.RelQRSPos;
					_testInfo.QRSPos1 = relQRSPos[0];
					_testInfo.QRSPos2 = relQRSPos[1];
					if (restTestHistorys == null)
					{
						restTestHistorys = new List<RestTestHistory>();
						restTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(0));
					}
					StoreTests.Save(_testInfo, _patientInfo, hQHandler.RestHQDataObj, DataManager.GetInstance()._hRHandler.HRTrend, hQHandler.LongAveECGDataObj, patientMetaFile, restTestHistorys, DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
					Cursor previousCursor = Cursor.Current;
					Cursor.Current = Cursors.WaitCursor;
					if (BSPLicense.IsHaspConnected())
					{
						BSPLicense.TestPerformed();
					}
					Cursor.Current = previousCursor;
					// The _bsp exists now: the exam the lookup found is cached in it.
					StartEnsLookup();
				}
			}
			else
			{
				_log.Error("Failed to parse the meta data file");
			}
			return succeeded;
		}
#endif

		// Headless twin of Run, used by HyperQAnalysisRestCli: same parse ->
		// analyze -> save pipeline over the synchronous engine path (no
		// ProgressWin, no WaitCursor). The dongle bookkeeping of Run is dropped
		// -- BSPLicense.IsHaspConnected() is always false since dongle support
		// was removed, and the registry counter is consumed by the caller.
		public bool RunSync(string patientMetaFile, string ecgFile, List<RestTestHistory> restTestHistorys, out string bspFile)
		{
			SetCurrentTestFile(patientMetaFile);
			bspFile = string.Empty;
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			bool isEdan = EdanMetaData.IsEdanFile(patientMetaFile);
			bool succeeded;
			int startTimeInFile;
			if (isEdan)
			{
				// Edan FDA-XML: one file carries both metadata and waveform data.
				EdanMetaData edanMetaData = new EdanMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
				succeeded = edanMetaData.Parse();
				startTimeInFile = edanMetaData.StartTimeInFile;
				ecgFile = patientMetaFile;
			}
			else
			{
				TestMetaData testMetaData = new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
				succeeded = testMetaData.Parse(bSavedTest: false);
				startTimeInFile = testMetaData.StartTimeInFile;
			}
			if (succeeded)
			{
				_log.Info("Starting ECG analysis, meta: " + patientMetaFile + ", ecg: " + ecgFile);
				DataManager.GetInstance().SetDevice(isEdan ? DAQInterface.DAQDevice.DEVICE_TYPES.Edan : DAQInterface.DAQDevice.DEVICE_TYPES.Schiller);
				DataManager.GetInstance().Init();
				succeeded = DataManager.GetInstance().RunECGAnalysisSync(patientMetaFile, ecgFile, startTimeInFile, DataManager.GetInstance().EcgDevice.EnergyFactor);
				if (succeeded)
				{
					HQHandler hQHandler = DataManager.GetInstance().HQHandler;
					hQHandler.Save();
					hQHandler.SaveLongAveECGData();
					DataManager.GetInstance().LeadResults.update_lead_results();
					int[] relQRSPos = hQHandler.RelQRSPos;
					_testInfo.QRSPos1 = relQRSPos[0];
					_testInfo.QRSPos2 = relQRSPos[1];
					if (restTestHistorys == null)
					{
						restTestHistorys = new List<RestTestHistory>();
						restTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(0));
					}
					StoreTests.Save(_testInfo, _patientInfo, hQHandler.RestHQDataObj, DataManager.GetInstance()._hRHandler.HRTrend, hQHandler.LongAveECGDataObj, patientMetaFile, restTestHistorys, DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
				}
				else
				{
					_log.Error("ECG analysis failed for " + patientMetaFile);
				}
			}
			else
			{
				_log.Error("Failed to parse the meta data file");
			}
			return succeeded;
		}

		public void UpdatePatientData(string patientDatFile)
		{
			string filePath = patientDatFile.Replace("_bsp", ".xml");
			if (!File.Exists(filePath))
			{
				string datCandidate = patientDatFile.Replace("_bsp", ".dat");
				if (File.Exists(datCandidate))
				{
					filePath = datCandidate;
				}
			}
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			bool parsed = ((!EdanMetaData.IsEdanFile(filePath)) ? new TestMetaData(filePath, ref testInfo, ref patientInfo, ref clinicInfo).Parse(bSavedTest: false) : new EdanMetaData(filePath, ref testInfo, ref patientInfo, ref clinicInfo).Parse());
			if (parsed)
			{
				StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out var restHQData, out var hrTrend, out var longAveECGData, out var restTestHistorys, out var leadResults);
				_patientInfo.FirstName = patientInfo.FirstName;
				_patientInfo.LastName = patientInfo.LastName;
				_patientInfo.BirthDate = patientInfo.BirthDate;
				_patientInfo.IsMale = patientInfo.IsMale;
				_patientInfo.Weight = patientInfo.Weight;
				_patientInfo.Height = patientInfo.Height;
				StoreTests.Save(_testInfo, _patientInfo, restHQData, hrTrend, longAveECGData, patientDatFile, restTestHistorys, leadResults, out var _);
			}
		}

		public void Load(string patientDatFile, RestTestHistory restTestHistory, bool bStartTime)
		{
			Load(patientDatFile, restTestHistory, bStartTime, saveHistory: true);
		}

		// saveHistory: false (HyperQReportRestCli) only reads the record. A normal open with the
		// current settings (restTestHistory == null) appends them to the record's history and
		// rewrites the _bsp; the results computed below are the same either way.
		public void Load(string patientDatFile, RestTestHistory restTestHistory, bool bStartTime, bool saveHistory)
		{
			SetCurrentTestFile(patientDatFile);
			DataManager.GetInstance().Init();
			StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out var restHQData, out var hrTrend, out var longAveECGData, out var restTestHistorys, out var leadResults);
			if (restTestHistory == null && saveHistory)
			{
				if (restTestHistorys.Count == 0)
				{
					restTestHistorys.Add(BSPAppSettings.GetEmptyHistorySetting(1, _testInfo.Created));
				}
				restTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(restTestHistorys[restTestHistorys.Count - 1].Index + 1));
				StoreTests.Save(_testInfo, _patientInfo, restHQData, hrTrend, longAveECGData, patientDatFile, restTestHistorys, leadResults, out var _);
			}
			int[] qrs = new int[2] { _testInfo.QRSPos1, _testInfo.QRSPos2 };
			DataManager.GetInstance().Load(ref restHQData, ref longAveECGData, qrs, restTestHistory, bStartTime, ref leadResults);
			// The heart rate trend of the analysis (none in a _bsp written before 2026-11-29: the
			// handler then stays empty, as Init left it).
			if (hrTrend != null && hrTrend.ValData != null && hrTrend.NoisyData != null)
			{
				DataManager.GetInstance()._hRHandler.HRTrend = hrTrend;
			}
#if !HEADLESS
			StartEnsLookup();
#endif
		}

#if !HEADLESS
		// The patient id as the hospital knows it: Edan's four-part
		// "1.202607240009.20260724.173505" shortened to "202607240009", any other format passed
		// through unchanged. Used wherever the id is shown - the patient panel and the report.
		public string ShortPatientId => EnsDbReader.ExtractEnsPatientId(_patientInfo?.Id);

		// Looks the open test up in ENS on a worker thread, over the connection the main window
		// keeps open, as soon as the test is opened: after the recording is parsed and after a
		// saved test is loaded. The exam cached in the test's _bsp (EnsExamCache) is shown at
		// once; the database answer replaces it and is cached in turn, and when the database
		// has no answer (down, unreachable, exam gone) the cached copy stands. The same exam
		// again (the analysis loading its own fresh result) reuses the running lookup and only
		// makes sure the answer is cached in the now existing _bsp. The main window shows the
		// result - unless the plugin has meanwhile published its own values - and the print
		// plugin takes it from here (GetLoadedEnsExam) instead of reading ENS itself.
		public void StartEnsLookup()
		{
			// Only with a main window open, which is what wants the exam info.
			if (_patientInfo == null || !EnsDbReader.Instance.IsOpenForMainWindow)
			{
				return;
			}
			EnsExamKey key = EnsExamKey.FromTest(CurrentTestFile, _patientInfo.Id, _testInfo?.StartTime ?? DateTime.MinValue);
			// This test's _bsp path, fixed now: the lookup answers on a worker thread, when
			// another test may already be open.
			string bspPath = GetBspPath(CurrentTestFile);
			Task<EnsExamRecord> lookup;
			EnsExamRecord cached;
			EnsExamRecord datExam = EnsDbReader.Instance.ReadFromDat(CurrentTestFile, key);
			lock (_ensExamLock)
			{
				if (key.Equals(_ensExamKey))
				{
					// This key's own lookup (key and task are only ever set together, here).
					if (_ensExamTask.IsCompleted)
					{
						CacheEnsExamAsync(ExistingFile(bspPath), _ensExamTask.Result);
					}
					return;
				}
				cached = ReadCachedEnsExam(ExistingFile(bspPath), key);
				_savedExamInfo = SavedExamInfo.Read(ExistingFile(bspPath));
				if (!EnsDbReader.Instance.IsDbEnabled && !EnsDbReader.Instance.IsMocked)
				{
					EnsExamRecord resolved = datExam ?? cached ?? EnsDbReader.Instance.GetExamRecord(key);
					lookup = Task.FromResult(resolved);
				}
				else
				{
					lookup = EnsDbReader.Instance.GetExamRecordAsync(key).ContinueWith(delegate(Task<EnsExamRecord> answered)
					{
						EnsExamRecord exam = answered.Result;
						if (datExam != null)
						{
							exam = EnsDbReader.MergeDatWithEns(datExam, exam);
						}
						if (exam.Found)
						{
							// The _bsp may only exist now (a fresh analysis has meanwhile saved it).
							CacheEnsExam(ExistingFile(bspPath), exam, cached);
							return exam;
						}
						if (cached != null)
						{
							_log.Info("No ENS answer for " + key + "; using the exam cached in the _bsp on " + cached.CachedAt);
							return cached;
						}
						return exam;
					});
				}
				_ensExamKey = key;
				_ensExamTask = lookup;
			}
			EnsExamRecord immediate = datExam ?? cached;
			if (immediate != null || _savedExamInfo != null)
			{
				ShowEnsExam(key, immediate ?? new EnsExamRecord());
			}
			_log.Info("Exam info lookup started for " + key + (datExam != null ? " (loaded from .dat)" : (cached != null ? " (cached copy from " + cached.CachedAt + " shown meanwhile)" : string.Empty)));
			lookup.ContinueWith(delegate(Task<EnsExamRecord> finished)
			{
				ShowEnsExam(key, finished.Result);
			}, TaskContinuationOptions.OnlyOnRanToCompletion);
		}

		// The exam info of the main window from an ENS record - unless a later test has been
		// opened meanwhile (its own lookup wins) or the plugin has published values with the
		// operator's edits (those stay).
		private void ShowEnsExam(EnsExamKey key, EnsExamRecord exam)
		{
			lock (_ensExamLock)
			{
				if (!key.Equals(_ensExamKey) || _examInfoFromPlugin)
				{
					return;
				}
				ExamInfo = new ExamInfo
				{
					HospitalName = exam.HospitalName,
					Department = exam.Department,
					OutpatientNo = exam.OutpatientNo,
					InpatientNo = exam.InpatientNo,
					BedNo = exam.BedNo
				};
				ApplySavedExamInfo(ExamInfo, _savedExamInfo);
			}
			ExamInfoChanged?.Invoke(this, EventArgs.Empty);
		}

		// The operator's saved values over the ENS ones; an empty saved value does not clear one.
		private static void ApplySavedExamInfo(ExamInfo examInfo, IDictionary<string, string> saved)
		{
			if (saved == null)
			{
				return;
			}
			string value;
			if (saved.TryGetValue("HospitalName", out value) && value.Trim().Length > 0) examInfo.HospitalName = value;
			if (saved.TryGetValue("Department", out value) && value.Trim().Length > 0) examInfo.Department = value;
			if (saved.TryGetValue("OutpatientNo", out value) && value.Trim().Length > 0) examInfo.OutpatientNo = value;
			if (saved.TryGetValue("InpatientNo", out value) && value.Trim().Length > 0) examInfo.InpatientNo = value;
			if (saved.TryGetValue("BedNo", out value) && value.Trim().Length > 0) examInfo.BedNo = value;
		}

		/// <summary>
		/// The exam information saved for the open test in the print form (field name → value,
		/// the plugin's ExamInfoField names); null when there is none.
		/// </summary>
		public Dictionary<string, string> GetSavedExamInfo()
		{
			lock (_ensExamLock)
			{
				return (_savedExamInfo != null) ? new Dictionary<string, string>(_savedExamInfo, StringComparer.OrdinalIgnoreCase) : null;
			}
		}

		/// <summary>
		/// Stores the print form's exam information in the open test's _bsp, so it is shown
		/// again whenever the test is opened. False when the test has no _bsp yet or it cannot
		/// be written.
		/// </summary>
		public bool SaveExamInfo(IDictionary<string, string> values, string savedBy)
		{
			string bspFile = ExistingFile(GetBspPath(CurrentTestFile));
			if (bspFile == null || values == null)
			{
				_log.Warn("Exam information not saved: the test has no _bsp file (" + CurrentTestFile + ")");
				return false;
			}
			if (!StoreTests.SaveExamInfo(bspFile, values, savedBy))
			{
				return false;
			}
			lock (_ensExamLock)
			{
				_savedExamInfo = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);
			}
			_log.Info("Exam information saved by '" + savedBy + "' in " + bspFile + ": " + string.Join(", ", values.Select(v => v.Key + "=" + v.Value)));
			return true;
		}

		// The _bsp of a test file: the file itself for a saved test, "<name>_bsp" next to the
		// recording otherwise (not there yet before the first analysis).
		private static string GetBspPath(string testFile)
		{
			if (string.IsNullOrEmpty(testFile))
			{
				return null;
			}
			return testFile.EndsWith(StoreTests.FILE_SUFFIX)
				? testFile
				: Path.Combine(Path.GetDirectoryName(testFile), StoreTests.GetFileName(testFile));
		}

		private static string ExistingFile(string path)
		{
			return (path != null && File.Exists(path)) ? path : null;
		}

		// The exam cached in bspFile, when it is this recording's: same exam id, or for a key
		// without one, the same patient id.
		private static EnsExamRecord ReadCachedEnsExam(string bspFile, EnsExamKey key)
		{
			EnsExamRecord cached = EnsExamCache.Read(bspFile);
			if (cached == null)
			{
				return null;
			}
			bool sameExam = key.ExamId.Length > 0
				? cached.ExamId == key.ExamId
				: cached.PatientId == key.PatientId || cached.PatientId == key.RawPatientId;
			if (!sameExam)
			{
				return null;
			}
			// 医院名称 comes from the recording first, whatever was cached.
			if (key.SiteName.Length > 0)
			{
				cached.HospitalName = key.SiteName;
			}
			return cached;
		}

		// Stores a database answer in the test's _bsp unless it already holds the same values.
		private static void CacheEnsExam(string bspFile, EnsExamRecord exam, EnsExamRecord cached)
		{
			if (bspFile == null || !exam.Found || exam.CachedAt.HasValue)
			{
				return;
			}
			if (cached == null)
			{
				cached = EnsExamCache.Read(bspFile);
			}
			if (cached != null && cached.ExamId == exam.ExamId && EnsExamCache.SameValues(cached, exam))
			{
				return;
			}
			if (StoreTests.SaveEnsExamCache(bspFile, exam))
			{
				_log.Info("ENS exam '" + exam.ExamId + "' cached in " + bspFile);
			}
		}

		private static void CacheEnsExamAsync(string bspFile, EnsExamRecord exam)
		{
			if (bspFile != null && exam.Found && !exam.CachedAt.HasValue)
			{
				Task.Run(delegate
				{
					CacheEnsExam(bspFile, exam, null);
				});
			}
		}

		/// <summary>
		/// The open test's ENS exam as the main window loaded it, for the print plugin: the
		/// lookup started when the test was opened - normally finished long before the plugin
		/// opens. Starts no lookup of its own; an empty record when the main window has none for
		/// this test. Never faults.
		/// </summary>
		public Task<EnsExamRecord> GetLoadedEnsExam()
		{
			lock (_ensExamLock)
			{
				return _ensExamTask;
			}
		}
#endif

		/// <summary>
		/// Called by the print plugin with the exam info its form holds - after the ENS lookup
		/// answered, and again with the operator's edits when it prints. The patient panel and
		/// the printout show these values from then on.
		/// </summary>
		public void SetExamInfo(ExamInfo examInfo)
		{
#if !HEADLESS
			lock (_ensExamLock)
			{
				_examInfoFromPlugin = true;
				ExamInfo = examInfo ?? new ExamInfo();
			}
#else
			ExamInfo = examInfo ?? new ExamInfo();
#endif
			_log.Info("Exam info from the print plugin: " + ExamInfo);
			ExamInfoChanged?.Invoke(this, EventArgs.Empty);
		}

		// Records the file a test comes from. Opening another recording drops the previous
		// exam info - it belongs to another patient - until the new one has been looked up;
		// the same recording again (its XML, then its _bsp, or a re-analysis) keeps it.
		private void SetCurrentTestFile(string testFile)
		{
			string previousTest = CurrentTestBaseName;
			CurrentTestFile = testFile;
			if (!string.Equals(previousTest, CurrentTestBaseName, StringComparison.OrdinalIgnoreCase))
			{
#if !HEADLESS
				lock (_ensExamLock)
				{
					_examInfoFromPlugin = false;
					_savedExamInfo = null;
					ExamInfo = new ExamInfo();
					// The previous test's lookup is not this one's (GetLoadedEnsExam).
					_ensExamKey = null;
					_ensExamTask = Task.FromResult(new EnsExamRecord());
				}
#else
				ExamInfo = new ExamInfo();
#endif
				ExamInfoChanged?.Invoke(this, EventArgs.Empty);
			}
		}

		public int GetPatientAge()
		{
			return DateUtils.GetAge(_patientInfo.BirthDate, _testInfo.StartTime);
		}

		public int GetQRSDuration()
		{
			return 1 + (_testInfo.QRSPos2 - _testInfo.QRSPos1) * 1000 / DataManager.GetInstance().EcgDevice.SamplingRate;
		}

		public void SetEditQRSDuration(int[] qrsPos)
		{
			DataManager.GetInstance().HQHandler.EditRelQRSPos = qrsPos;
		}
	}
}
