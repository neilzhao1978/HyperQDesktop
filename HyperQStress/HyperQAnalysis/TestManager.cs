using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

		// Exam info (门诊号 / 住院号 / 医院名称 / 申请科室 / 病床号 / 运动方案) of the open test. Read
		// from the ENS database in the background as soon as the main window opens a test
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
		/// The protocol written in the recording itself (Schiller, GE, Norav, LandCom,
		/// Biomedical); empty when the recording has none. An Edan SE-1515 export carries no
		/// protocol: its parser puts the PROTOCOL setting in its place, and a saved _bsp keeps
		/// that value, so for an Edan test it does not count.
		/// </summary>
		public string RecordingProtocol
		{
			get
			{
				string protocol = (_testInfo?.Protocol ?? string.Empty).Trim();
				if (protocol.Length == 0 || IsEdanRecording())
				{
					return string.Empty;
				}
				return protocol;
			}
		}

		/// <summary>
		/// 运动方案 as the main window and the printout show it: what the print plugin's form
		/// published (the operator's choice), else the recording's own protocol, else ENS
		/// (stress_project_name, from the lookup or the copy cached in the _bsp), else the
		/// PROTOCOL setting.
		/// </summary>
		public string GetDisplayProtocol()
		{
			string fromForm = ExamInfoFromPlugin ? (ExamInfo.Protocol ?? string.Empty).Trim() : string.Empty;
			if (fromForm.Length > 0)
			{
				return fromForm;
			}
#if !HEADLESS
			string fromSaved;
			lock (_ensExamLock)
			{
				fromSaved = (_savedExamInfo != null && _savedExamInfo.TryGetValue("Protocol", out string saved)) ? saved.Trim() : string.Empty;
			}
			if (fromSaved.Length > 0)
			{
				return fromSaved;
			}
#endif
			string fromRecording = RecordingProtocol;
			if (fromRecording.Length > 0)
			{
				return fromRecording;
			}
			string fromEns = (ExamInfo.Protocol ?? string.Empty).Trim();
			if (fromEns.Length > 0)
			{
				return fromEns;
			}
			return (BSPAppSettings.PROTOCOL_NAME ?? string.Empty).Trim();
		}

		// The exam info was published by the print plugin's form.
		private bool ExamInfoFromPlugin
		{
			get
			{
#if !HEADLESS
				return _examInfoFromPlugin;
#else
				return false;
#endif
			}
		}

		private string _edanProbeFile;

		private bool _edanProbeResult;

		// The open test is an Edan recording (HL7 aECG, root AnnotatedECG): the XML itself, or
		// the XML next to its _bsp. A _bsp without its XML is judged by the patient id, which
		// Edan writes as "1.<patient id>.<yyyyMMdd>.<HHmmss>".
		private bool IsEdanRecording()
		{
			string testFile = CurrentTestFile ?? string.Empty;
			if (string.Equals(testFile, _edanProbeFile, StringComparison.OrdinalIgnoreCase))
			{
				return _edanProbeResult;
			}
			bool edan;
			if (EdanDatFile.FindDatFileForTest(testFile) != null)
			{
				edan = true;
			}
			else
			{
				string xmlFile = testFile;
				if (xmlFile.EndsWith("_bsp", StringComparison.OrdinalIgnoreCase))
				{
					xmlFile = xmlFile.Substring(0, xmlFile.Length - "_bsp".Length) + ".xml";
				}
				if (xmlFile.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) && File.Exists(xmlFile))
				{
					edan = IsAnnotatedEcg(xmlFile);
				}
				else
				{
					edan = System.Text.RegularExpressions.Regex.IsMatch((_patientInfo?.Id ?? string.Empty).Trim(), "^1\\.[^.]+\\.\\d{8}\\.\\d{6}$");
				}
			}
			_edanProbeFile = testFile;
			_edanProbeResult = edan;
			return edan;
		}

		// Reads only up to the root element.
		private static bool IsAnnotatedEcg(string xmlFile)
		{
			try
			{
				using (FileStream stream = new FileStream(xmlFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (System.Xml.XmlReader reader = System.Xml.XmlReader.Create(stream, new System.Xml.XmlReaderSettings
				{
					DtdProcessing = System.Xml.DtdProcessing.Ignore,
					XmlResolver = null
				}))
				{
					return reader.MoveToContent() == System.Xml.XmlNodeType.Element && reader.LocalName == "AnnotatedECG";
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read the root element of " + xmlFile, ex);
				return false;
			}
		}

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
			SetCurrentTestFile(patientMetaFile);
			_testInfo = new AnalysisTestInfo();
			_patientInfo = new PatientInfo();
			_clinicInfo = new ClinicInfo();
			metadata = new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo);
			parseStatus = metadata.Parse(isSavedTest: false);
			if (parseStatus)
			{
#if !HEADLESS
				StartEnsLookup();
#endif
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
					if (analysisSucceeded)
					{
						// The _bsp exists now: the exam the lookup found is cached in it.
						StartEnsLookup();
					}
				}
				return analysisSucceeded;
			}
			_log.Error("Failed to parse the meta data file");
			return false;
		}
#endif

		public bool RunSync(string patientMetaFile, string ecgFile, MetaData metaData, out string bspFile)
		{
			SetCurrentTestFile(patientMetaFile);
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
			SetCurrentTestFile(patientDatFile);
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
			StartEnsLookup();
#endif
		}

		public void UpdatePatientData(string patientDatFile)
		{
			string patientFilename = patientDatFile.Replace("_bsp", ".xml");
			if (!File.Exists(patientFilename))
			{
				string datCandidate = patientDatFile.Replace("_bsp", ".dat");
				if (File.Exists(datCandidate))
				{
					patientFilename = datCandidate;
				}
			}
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
			// Only with a main window open: the launcher runs this class in-process for its
			// batch analysis and wants no database round trip per file.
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
					BedNo = exam.BedNo,
					Protocol = exam.StressProtocol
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
			if (saved.TryGetValue("Protocol", out value) && value.Trim().Length > 0) examInfo.Protocol = value;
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
			return (_testInfo.QRSPos2 - _testInfo.QRSPos1) * 1000 / DataManager.GetInstance().EcgDevice.SamplingRate;
		}
	}
}
