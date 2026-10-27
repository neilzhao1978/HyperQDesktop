using System;
using System.Collections.Generic;
using System.IO;
#if !HEADLESS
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

		// Exam info (门诊号 / 住院号 / 医院名称 / 申请科室 / 病床号) of the open test. The analyzer does
		// not read it itself: the print plugin looks it up in the ENS database and publishes what
		// its form ends up with (SetExamInfo). Empty until then, and cleared whenever another test
		// is opened. Transient only — deliberately NOT part of PatientInfo, so the _bsp
		// serialization schema is unchanged and old records still load.
		public string OutpatientNo => ExamInfo.OutpatientNo;

		public string InpatientNo => ExamInfo.InpatientNo;

		public string HospitalName => ExamInfo.HospitalName;

		public string Department => ExamInfo.Department;

		public string BedNo => ExamInfo.BedNo;

		public ExamInfo ExamInfo { get; private set; } = new ExamInfo();

		/// <summary>Raised when the exam info changes: published by the plugin, or cleared for a new test.</summary>
		public event EventHandler ExamInfoChanged;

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
			if (EdanMetaData.IsEdanFile(patientMetaFile))
			{
				return new EdanMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo).Parse();
			}
			return new TestMetaData(patientMetaFile, ref _testInfo, ref _patientInfo, ref _clinicInfo).Parse(bSavedTest: false);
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
					StoreTests.Save(_testInfo, _patientInfo, hQHandler.RestHQDataObj, hQHandler.LongAveECGDataObj, patientMetaFile, restTestHistorys, DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
					Cursor previousCursor = Cursor.Current;
					Cursor.Current = Cursors.WaitCursor;
					if (BSPLicense.IsHaspConnected())
					{
						BSPLicense.TestPerformed();
					}
					Cursor.Current = previousCursor;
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
					StoreTests.Save(_testInfo, _patientInfo, hQHandler.RestHQDataObj, hQHandler.LongAveECGDataObj, patientMetaFile, restTestHistorys, DataManager.GetInstance().LeadResults.GetLeadResultObj(), out bspFile);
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
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			bool parsed = ((!EdanMetaData.IsEdanFile(filePath)) ? new TestMetaData(filePath, ref testInfo, ref patientInfo, ref clinicInfo).Parse(bSavedTest: false) : new EdanMetaData(filePath, ref testInfo, ref patientInfo, ref clinicInfo).Parse());
			if (parsed)
			{
				StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out var restHQData, out var longAveECGData, out var restTestHistorys, out var leadResults);
				_patientInfo.FirstName = patientInfo.FirstName;
				_patientInfo.LastName = patientInfo.LastName;
				_patientInfo.BirthDate = patientInfo.BirthDate;
				_patientInfo.IsMale = patientInfo.IsMale;
				_patientInfo.Weight = patientInfo.Weight;
				_patientInfo.Height = patientInfo.Height;
				StoreTests.Save(_testInfo, _patientInfo, restHQData, longAveECGData, patientDatFile, restTestHistorys, leadResults, out var _);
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
			StoreTests.Load(patientDatFile, out _testInfo, out _patientInfo, out var restHQData, out var longAveECGData, out var restTestHistorys, out var leadResults);
			if (restTestHistory == null && saveHistory)
			{
				if (restTestHistorys.Count == 0)
				{
					restTestHistorys.Add(BSPAppSettings.GetEmptyHistorySetting(1, _testInfo.Created));
				}
				restTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(restTestHistorys[restTestHistorys.Count - 1].Index + 1));
				StoreTests.Save(_testInfo, _patientInfo, restHQData, longAveECGData, patientDatFile, restTestHistorys, leadResults, out var _);
			}
			int[] qrs = new int[2] { _testInfo.QRSPos1, _testInfo.QRSPos2 };
			DataManager.GetInstance().Load(ref restHQData, ref longAveECGData, qrs, restTestHistory, bStartTime, ref leadResults);
		}

#if !HEADLESS
		// The patient id as the hospital knows it: Edan's four-part
		// "1.202607240009.20260724.173505" shortened to "202607240009", any other format passed
		// through unchanged. Used wherever the id is shown - the patient panel and the report.
		public string ShortPatientId => EnsDbReader.ExtractEnsPatientId(_patientInfo?.Id);
#endif

		/// <summary>
		/// Called by the print plugin with the exam info its form holds - after its ENS lookup,
		/// and again with the operator's edits when it prints. The patient panel and the
		/// printout show these values.
		/// </summary>
		public void SetExamInfo(ExamInfo examInfo)
		{
			ExamInfo = examInfo ?? new ExamInfo();
			_log.Info("Exam info from the print plugin: " + ExamInfo);
			ExamInfoChanged?.Invoke(this, EventArgs.Empty);
		}

		// Records the file a test comes from. Opening another recording drops the previous
		// exam info - it belongs to another patient - until the plugin has looked the new one
		// up; the same recording again (its XML, then its _bsp, or a re-analysis) keeps it.
		private void SetCurrentTestFile(string testFile)
		{
			string previousTest = CurrentTestBaseName;
			CurrentTestFile = testFile;
			if (!string.Equals(previousTest, CurrentTestBaseName, StringComparison.OrdinalIgnoreCase))
			{
				ExamInfo = new ExamInfo();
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
