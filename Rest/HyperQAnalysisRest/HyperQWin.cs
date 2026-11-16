using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using BSPResources;
using CommonUtils;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysis.UI.Controls;
using HyperQAnalysisRest.Ens;
using HyperQAnalysisRest.Printouts;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using HyperQAnalysisRest.UI;
using HyperQAnalysisRest.UI.Controls;
using HyperQAnalysisRest.UI.Dialogs;
using License;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class HyperQWin : Form
	{
		public enum DATA_LOADED
		{
			None,
			Full
		}

		public const ProductType PRODUCT_TYPE = ProductType.Rest;
		public const bool QrsEnabled = false;

		// What every 设备 field shows, regardless of the vendor the recording came from -
		// the patient panel's (hidden) 设备 row and the 设备 column of the 打开测试 list.
		public const string DISPLAYED_DEVICE_NAME = "BSP";

		private bool isAnalysisOpened;
		private ScreenManager screenManager;
		public static bool IsHyperBio = false;
		private static readonly ILog _log = LogManager.GetLogger(typeof(HyperQWin));
		private string _patientMetaFile = string.Empty;
		private string _ecgFile = string.Empty;
		private string _currBspFile = string.Empty;
		private DATA_LOADED _dataLoaded;
		private readonly HQGUIHandler _handlerGUIHQ;
		private Hashtable _components = new Hashtable();
		private QrsEditor _qrsEditor = new QrsEditor();
		private IContainer components;
		private Panel panelTop_Offline;
		private BSPImageButton buttonClose_off;
		private Button btnMinimize;
		private PictureBox pictureBox6;
		private Panel panelButtom;
		private Panel panelSeperator;
		private Panel panelUpperButtons_Offline;
		private BackgroundWorker backgroundWorkerProcess;
		private TableLayoutPanel tableLayoutResult;
		private Panel panelGraphs;
		private TableLayoutPanel tableLayoutUpperButtons;
		private HQRestResultGraphs hqRestResultGraphs1;
		private SingleAveECGChart aveSingleChart;
		private BSPLeadPanel panelSelectMiddleLead;
		private BSPLeadComboBox comboBoxSelectMiddleLead;
		private BSPImageButton buttonToggleScreen;
		private ToolTip toolTip1;
		private BSPImageButton btnRestoreMenu;
		private InfoControl patientTestInfoControl;
		private HyperQAnalysis.UI.Controls.MainMenu mainMenu1;

		public static string LastHQSummaryText { get; set; }

		public static string LastHQSummaryDescriptionText { get; set; }

		public bool AutoPrintMode { get; set; }

		public bool HiddenMode { get; set; }

		public Hashtable Components => _components;
		private bool IsHyperQPositive => patientTestInfoControl.Result.HQResult == Texts.HyperQSummaryPos;
		public static CommonUtils.Version Version => new CommonUtils.Version(Texts.ProductVersion);

		public HyperQWin(string patientMetaFile, string ecgFile, bool autoPrintMode = false, bool hiddenMode = false)
		{
			AutoPrintMode = autoPrintMode;
			HiddenMode = hiddenMode;
			DataManager.GetInstance().HiddenMode = HiddenMode;
			EventLog.WriteLogInfoEntry("entering form");
			_log.Info("Init HyperQWin");
			base.ControlBox = false;
			base.FormBorderStyle = FormBorderStyle.None;
			InitializeComponent();
			InitResources();
			// The ENS connection lives as long as this window: opened now, in the background,
			// before the first test is opened (the analysis below may start right away), and
			// closed when the window closes. Every test opened meanwhile is looked up on it.
			EnsDbReader.Instance.OpenAsync();
			base.FormClosed += delegate
			{
				EnsDbReader.Instance.Close();
			};
			TestManager.GetInstance().ExamInfoChanged += TestManager_ExamInfoChanged;
			if (IsHyperBio)
			{
				pictureBox6.Image = HyperQAnalysisRest.Properties.Resources.HyperBio_logo;
			}
			patientTestInfoControl.IsShown = false;
			patientTestInfoControl.Result.HQResult = "";
			patientTestInfoControl.Result.HQDescription = "";
			patientTestInfoControl.Result.HQPositiveLeads = "";
			aveSingleChart.Visible = false;
			screenManager = new ScreenManager(this);
			screenManager.SelectCurrent();
			buttonToggleScreen.Visible = ScreenManager.IsMultiDisplay;
			base.Resize += HyperQWin_Resize;
			mainMenu1.SettingsClicked += bspSettingsBtn_Click;
			mainMenu1.HelpClicked += buttonHelp_Offline_Click;
			mainMenu1.HistoryClicked += bspHistoryBtn_Click;
			mainMenu1.ExitClicked += button_Close_Click;
			mainMenu1.PrintClicked += buttonPrintLeft_Click;
			mainMenu1.OpenClicked += buttonOpen_Offline_Click;
			ArrangeLayout();
			_patientMetaFile = patientMetaFile;
			_ecgFile = ecgFile;
			_handlerGUIHQ = new HQGUIHandler(this);
			HQGUIHandler handlerGUIHQ = _handlerGUIHQ;
			Control[] graphHQControls = hqRestResultGraphs1.GraphHQControls;
			handlerGUIHQ.Init(graphHQControls, new int[12]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11
			});
			backgroundWorkerProcess.RunWorkerAsync();
			EventLog.WriteLogInfoEntry("done init");
		}

		private void HyperQWin_Resize(object sender, EventArgs e)
		{
			mainMenu1.Location = new Point(mainMenu1.Parent.Size.Width / 2 - mainMenu1.Size.Width / 2, 0);
		}

		private void HyperQWin_Load(object sender, EventArgs e)
		{
			panelSeperator.Location = new Point(0, 188);
			comboBoxSelectMiddleLead.Location = aveSingleChart.Location;
			panelSelectMiddleLead.Left = comboBoxSelectMiddleLead.Left;
			panelSelectMiddleLead.Top = comboBoxSelectMiddleLead.Bottom;
			panelSelectMiddleLead.Visible = false;
			comboBoxSelectMiddleLead.Visible = false;
			_qrsEditor.Init(Cursors.WaitCursor, aveSingleChart, panelSelectMiddleLead, comboBoxSelectMiddleLead);
		}

		private void Init()
		{
			InitLabels();
			_handlerGUIHQ.Init();
			_qrsEditor.Clear();
		}

		private void InitResources()
		{
			Text = Texts.ProductName;
			toolTip1.SetToolTip(buttonClose_off, Texts.Exit);
		}

		private void InitLabels()
		{
			patientTestInfoControl.InitLabels();
			_dataLoaded = DATA_LOADED.None;
		}

		private void ArrangeLayout()
		{
			screenManager.ApplyCurrent();
			btnRestoreMenu.Location = new Point(btnRestoreMenu.Parent.Size.Width / 2 - btnRestoreMenu.Size.Width / 2, 0);
			mainMenu1.Location = new Point(mainMenu1.Parent.Size.Width / 2 - mainMenu1.Size.Width / 2, 0);
		}

		private void ParseControls(Control c)
		{
			_components[c.Name] = c;
			if (c.Controls.Count <= 0)
			{
				return;
			}
			foreach (Control control in c.Controls)
			{
				ParseControls(control);
			}
		}

		private void UpdateQRSLabel()
		{
			patientTestInfoControl.Info.QRSDuration = TestManager.GetInstance().GetQRSDuration() + $" {Texts.Milliseconds}";
			UpdateHeartRateLabel();
		}

		private void UpdateCalculatedLabels()
		{
			patientTestInfoControl.IsShown = true;
			AnalysisTestInfo analysisTestInfo = TestManager.GetInstance().AnalysisTestInfo;
			PatientInfo patientInfo = TestManager.GetInstance().PatientInfo;
			string startTimeText = analysisTestInfo.StartTime.ToString("yyyy-MM-dd HH:mm");
			string patientName = GetPatientName(patientInfo);
			int patientAge = TestManager.GetInstance().GetPatientAge();
			patientTestInfoControl.Info.Age = ((patientAge <= 150) ? patientAge.ToString() : "");
			patientTestInfoControl.PatientName = patientName + "      " + startTimeText + "  ";
			patientTestInfoControl.PatientId = EnsDbReader.ExtractEnsPatientId(patientInfo.Id);
			string firstName = (patientInfo.FirstName ?? "").Trim();
			string lastName = (patientInfo.LastName ?? "").Trim();
			patientTestInfoControl.DisplayName = string.Equals(firstName, lastName, StringComparison.OrdinalIgnoreCase)
				? firstName : (firstName + " " + lastName).Trim();
			patientTestInfoControl.ExaminationTime = startTimeText;
			if (patientInfo.IsMale)
			{
				patientTestInfoControl.Info.Gender = Texts.Male;
			}
			else
			{
				patientTestInfoControl.Info.Gender = Texts.Female;
			}
			patientTestInfoControl.Info.PatientHeight = Localization.CultureHeightStr(patientInfo.Height);
			patientTestInfoControl.Info.PatientWeight = Localization.CultureWeightStr(patientInfo.Weight);
			_ = TestManager.GetInstance().StartRecovery;
			_ = TestManager.GetInstance().StartStress;
			UpdateExamInfoLabels();
		}

		// The exam info comes from the ENS lookup started when the test was opened, and later
		// from the print plugin's form (with the operator's edits), so these stay blank until
		// the lookup has answered.
		private void UpdateExamInfoLabels()
		{
			ExamInfo examInfo = TestManager.GetInstance().ExamInfo;
			patientTestInfoControl.Info.OutpatientNo = examInfo.OutpatientNo;
			patientTestInfoControl.Info.InpatientNo = examInfo.InpatientNo;
			patientTestInfoControl.Info.HospitalName = examInfo.HospitalName;
			patientTestInfoControl.Info.Department = examInfo.Department;
			patientTestInfoControl.Info.BedNo = examInfo.BedNo;
			UpdateHeartRateLabel();
		}

		private void UpdateHeartRateLabel()
		{
			// Match the report's average of the first 100 valid analyzed HR samples.
			var trend = DataManager.GetInstance()._hRHandler?.HRTrend;
			double sum = 0;
			int count = 0;
			if (trend?.ValData != null)
			{
				int length = Math.Min(100, Math.Min(trend.NumOfSamples, trend.ValData.Length));
				for (int i = 0; i < length; i++)
				{
					float value = trend.ValData[i];
					if (float.IsNaN(value) || float.IsInfinity(value) || value < 30 || value > 230) continue;
					sum += value;
					count++;
				}
			}
			if (count > 0)
			{
				patientTestInfoControl.Info.HeartRate = Math.Round(sum / count).ToString() + " bpm";
				return;
			}
			// Read only the already completed lookup for this test; never block the UI.
			var lookup = TestManager.GetInstance().GetLoadedEnsExam();
			int ensRate = lookup != null && lookup.Status == System.Threading.Tasks.TaskStatus.RanToCompletion
				? lookup.Result?.HeartRate ?? 0 : 0;
			patientTestInfoControl.Info.HeartRate = ensRate > 0 ? ensRate + " bpm" : string.Empty;
		}

		// Raised when the ENS lookup answers (on a worker thread), the plugin publishes exam
		// info, or a new test clears it.
		private void TestManager_ExamInfoChanged(object sender, EventArgs e)
		{
			if (base.IsDisposed || !base.IsHandleCreated)
			{
				return;
			}
			try
			{
				BeginInvoke((MethodInvoker)delegate
				{
					if (!base.IsDisposed && patientTestInfoControl.IsShown && TestManager.GetInstance().AnalysisTestInfo != null)
					{
						UpdateExamInfoLabels();
					}
				});
			}
			catch (InvalidOperationException)
			{
				// The window closed between the check and the invoke.
			}
		}

		private void UpdateHQSummary(bool bHist)
		{
			HQHandler hQHandler = DataManager.GetInstance().HQHandler;
			patientTestInfoControl.Result.HQDescription = "";
			if (hQHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_ECG_DATA && hQHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_FINAL_REP)
			{
				ArrayList noisyLeads = new ArrayList();
				ArrayList postureChangeLeads = new ArrayList();
				ArrayList positiveLeads = new ArrayList();
				StringBuilder positiveLeadsText = new StringBuilder();
				for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
				{
					switch (hQHandler.GetLeadStatus(leadIndex))
					{
					case BaseDataHandler.LEAD_STATUS.Noisy:
						noisyLeads.Add(leadIndex);
						break;
					case BaseDataHandler.LEAD_STATUS.PostureChange:
						postureChangeLeads.Add(leadIndex);
						break;
					case BaseDataHandler.LEAD_STATUS.Positive:
						positiveLeads.Add(leadIndex);
						positiveLeadsText.Append(BSPAppSettings.LEAD_NAMES[leadIndex] + ", ");
						if (positiveLeads.Count == 6)
						{
							positiveLeadsText.Remove(positiveLeadsText.Length - 2, 2);
							positiveLeadsText.AppendLine();
						}
						break;
					}
				}
				if (positiveLeadsText.ToString().EndsWith(", "))
				{
					positiveLeadsText.Remove(positiveLeadsText.Length - 2, 2);
				}
				patientTestInfoControl.Result.HQDescription = ((positiveLeads.Count == 0) ? "0" : positiveLeads.Count.ToString()) + " " + Texts.LabelPositiveLeads + "   \n";
				patientTestInfoControl.Result.HQDescription += positiveLeadsText.ToString();
			}
			Color hQResultColor = Color.Black;
			switch (hQHandler.Summary)
			{
			case HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_SIGNAL_QUALITY:
				patientTestInfoControl.Result.HQResult = Texts.SummaryECGInsufficientSignal;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_WIDE_QRS_DURATION:
				patientTestInfoControl.Result.HQResult = Texts.HyperQSummaryNotAvailableWideQRS;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_AVAILABLE_NEGATIVE:
				patientTestInfoControl.Result.HQResult = Texts.HyperQSummaryNeg;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE:
				patientTestInfoControl.Result.HQResult = Texts.HyperQSummaryPos;
				hQResultColor = Color.Red;
				break;
			default:
				patientTestInfoControl.Result.HQResult = Texts.SummaryECGInsufficient;
				break;
			}
			patientTestInfoControl.Result.SetHQResultColor(hQResultColor);
			if (!bHist && TestManager.GetInstance().GetQRSDuration() > BSPAppSettings.HQ_MaxQRSROI)
			{
				patientTestInfoControl.Result.HQResult = Texts.HyperQSummaryNotAvailableWideQRS;
			}
			// The 检查结果 line: the print form's 一级关注 / 二级关注 / 噪声导联 only (2026-11-15), when
			// the index could be computed; otherwise InfoControl shows why not (HQResult).
			bool indexAvailable = hQHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_ECG_DATA && hQHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_FINAL_REP;
			patientTestInfoControl.Concerns = (indexAvailable ? LeadConcerns.Summary() : string.Empty);
			LastHQSummaryText = patientTestInfoControl.Result.HQResult;
			LastHQSummaryDescriptionText = patientTestInfoControl.Result.HQDescription;
			patientTestInfoControl.Result.HQResult += "   ";
		}

		private static string GetPatientName(PatientInfo patientInfo)
		{
			StringBuilder nameBuilder = new StringBuilder();
			if (patientInfo != null)
			{
				// Only the id segment the hospital uses, not the whole "1.<id>.<date>.<time>" string
				// the Edan XML carries.
				nameBuilder.Append(EnsDbReader.ExtractEnsPatientId(patientInfo.Id) + "   ");
				if (patientInfo.FirstName != null)
				{
					nameBuilder.Append(patientInfo.FirstName);
				}
				if (patientInfo.LastName != null)
				{
					nameBuilder.Append(" " + patientInfo.LastName);
				}
			}
			return nameBuilder.ToString();
		}

		private void LoadTest(string filename, RestTestHistory restTestHistory, bool bStartTime, bool saveHistory = true)
		{
			if (bStartTime)
			{
				TestManager.GetInstance().UpdatePatientData(filename);
			}
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					TestManager.GetInstance().Load(filename, restTestHistory, bStartTime, saveHistory);
					if (!bStartTime)
					{
						_handlerGUIHQ.Load("");
					}
					isAnalysisOpened = true;
					UpdateCalculatedLabels();
					UpdateQRSLabel();
					UpdateHQSummary(restTestHistory != null);
				});
			}
			else
			{
				TestManager.GetInstance().Load(filename, restTestHistory, bStartTime, saveHistory);
				if (!bStartTime)
				{
					_handlerGUIHQ.Load("");
				}
				isAnalysisOpened = true;
				UpdateCalculatedLabels();
				UpdateQRSLabel();
				UpdateHQSummary(restTestHistory != null);
			}
			_dataLoaded = DATA_LOADED.Full;
		}

		private void CalcAnalysisWork(object sender, DoWorkEventArgs e)
		{
			if (_patientMetaFile == null || _patientMetaFile.Length <= 0 || !File.Exists(_patientMetaFile) || _ecgFile == null || _ecgFile.Length <= 0 || !File.Exists(_ecgFile))
			{
				return;
			}
			string directoryName = Path.GetDirectoryName(_patientMetaFile);
			string fileName = StoreTests.GetFileName(_patientMetaFile);
			string bspFilePath = Path.Combine(directoryName, fileName);
			if (!File.Exists(bspFilePath))
			{
				CalcAnalysis(_patientMetaFile, _ecgFile, null);
			}
			else
			{
				try
				{
					_currBspFile = bspFilePath;
					if (base.InvokeRequired)
					{
						Invoke((MethodInvoker)delegate
						{
							mainMenu1.EnableHistory();
						});
					}
					else
					{
						mainMenu1.EnableHistory();
					}
					if (StoreTests.GetDiagCode(_currBspFile) == 1 && BSPAppSettings.HQ_MaxQRSROI >= StoreTests.GetQRS(_currBspFile))
					{
						reCalcBspFile();
					}
					else
					{
						LoadTest(_currBspFile, null, bStartTime: true);
					}
				}
				catch (Exception ex)
				{
					_log.Error(ex);
					_dataLoaded = DATA_LOADED.None;
				}
			}
			if (_dataLoaded == DATA_LOADED.Full)
			{
				CreateVisualizationFile(_patientMetaFile);
			}
			if (AutoPrintMode)
			{
				if (base.InvokeRequired)
				{
					Invoke((MethodInvoker)delegate
					{
						PrintAnalysis();
					});
				}
				else
				{
					PrintAnalysis();
				}
			}
			if (!HiddenMode)
			{
				return;
			}
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					Close();
				});
			}
			else
			{
				Close();
			}
		}

		private void CalcAnalysis(string filename, string datFile, List<RestTestHistory> restTestHistorys)
		{
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					Init();
				});
			}
			else
			{
				Init();
			}
			bool haspValid = ChecksValidHasp(BSPMessageBox.MessageBoxIcon.Error);
			if (!haspValid && !ChecksValidSoftHasp(BSPMessageBox.MessageBoxIcon.Error))
			{
				_log.Warn("Analysis of " + filename + " cancelled: no valid license");
				return;
			}
			int numberOfTests = (haspValid ? 1000 : 0);
			if (!haspValid)
			{
				while (!RegistryHelper.UseTest(ProductType.Rest, Version, out numberOfTests))
				{
					if (!GetNewLicense())
					{
						_log.Warn("Analysis of " + filename + " cancelled: no license tests left and no new key entered");
						return;
					}
				}
				_log.Info("License test used for " + filename + "; tests remaining: " + numberOfTests);
			}
			else
			{
				_log.Info("HASP dongle license used for " + filename);
			}
			if (restTestHistorys == null)
			{
				if (base.InvokeRequired)
				{
					Invoke((MethodInvoker)delegate
					{
						mainMenu1.DisableHistory();
					});
				}
				else
				{
					mainMenu1.DisableHistory();
				}
			}
			if (TestManager.GetInstance().PrepareMetaData(filename))
			{
				if (base.InvokeRequired)
				{
					Invoke((MethodInvoker)delegate
					{
						UpdateCalculatedLabels();
					});
				}
				else
				{
					UpdateCalculatedLabels();
				}
			}
			if (!TestManager.GetInstance().Run(filename, datFile, restTestHistorys, numberOfTests, out var bspFile))
			{
				return;
			}
			_currBspFile = bspFile;
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					isAnalysisOpened = true;
					_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
					UpdateQRSLabel();
					_handlerGUIHQ.Load("");
					UpdateHQSummary(bHist: false);
				});
			}
			else
			{
				isAnalysisOpened = true;
				_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
				UpdateQRSLabel();
				_handlerGUIHQ.Load("");
				UpdateHQSummary(bHist: false);
			}
			_dataLoaded = DATA_LOADED.Full;
		}

		private void reCalcBspFile()
		{
			string xmlFile = _currBspFile.Replace("_bsp", ".xml");
			string fulFile = StoreTests.GetFulFile(xmlFile);
			StoreTests.LoadTestHistorys(_currBspFile, out var restTestHistorys);
			restTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(restTestHistorys[restTestHistorys.Count - 1].Index + 1));
			_log.Info("Re-analyzing " + xmlFile + " with the current settings; replacing " + _currBspFile);
			File.Delete(_currBspFile);
			CalcAnalysis(xmlFile, fulFile, restTestHistorys);
		}

		private void buttonHelp_Offline_Click(object sender, EventArgs e)
		{
			Control senderControl = (Control)sender;
			MenuHelp menuHelp = new MenuHelp(this);
			menuHelp.Location = new Point(screenManager.CurrentScreenLocationOffset.X + senderControl.Parent.Left + senderControl.Left + (senderControl.Width - menuHelp.Width) / 2, screenManager.CurrentScreenLocationOffset.Y + senderControl.Top + senderControl.Height - 6);
			menuHelp.Show(this);
		}

		private void bspSettingsBtn_Click(object sender, EventArgs e)
		{
			PwdWin pwdWin = new PwdWin();
			if (pwdWin.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			if (pwdWin.PwdID == BSPAppSettings.GetPwd())
			{
				SettingsWin settingsWin = new SettingsWin();
				settingsWin.LoadSettingsFromFile();
				if (settingsWin.ShowDialog(this) != DialogResult.OK)
				{
					return;
				}
				try
				{
					if (_currBspFile != string.Empty && File.Exists(_currBspFile))
					{
						mainMenu1.EnableHistory();
						_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
						if (settingsWin.Recalculate || (StoreTests.GetDiagCode(_currBspFile) == 1 && BSPAppSettings.HQ_MaxQRSROI >= StoreTests.GetQRS(_currBspFile)))
						{
							reCalcBspFile();
						}
						else
						{
							LoadTest(_currBspFile, null, bStartTime: false);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					_log.Error(ex);
					_dataLoaded = DATA_LOADED.None;
					return;
				}
			}
			BSPMessageBox.Show(Texts.InvalidPassword, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
		}

		private void button_Close_Click(object sender, EventArgs e)
		{
			if (BSPMessageBox.Show(Texts.Exit + "?", Texts.Exit, BSPMessageBox.MessageBoxIcon.Warning, new string[2]
			{
				Texts.OK,
				Texts.Cancel
			}) == DialogResult.OK)
			{
				Close();
			}
		}

		// True when 打开测试 would not just load this record but re-analyze the recording: the
		// stored result is "QRS too wide" (diag code 1) and the current HQ_MaxQRSROI accepts
		// the QRS. Such a record's stored values do not show what the GUI would print.
		public static bool OpenRequiresReanalysis(string bspFile)
		{
			return StoreTests.GetDiagCode(bspFile) == 1 && BSPAppSettings.HQ_MaxQRSROI >= StoreTests.GetQRS(bspFile);
		}

		// Used by HyperQReportRestCli: opens a saved test the way 打开测试 does (the load branch,
		// see OpenRequiresReanalysis), so the window's graphs, labels and summary are what the
		// 打印 button would print. The record is only read - a normal open appends the current
		// settings to its history and rewrites the _bsp.
		public void OpenSavedTest(string bspFile)
		{
			_currBspFile = bspFile;
			_dataLoaded = DATA_LOADED.None;
			LoadTest(bspFile, null, bStartTime: false, saveHistory: false);
			_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
		}

		// The summary page of the 打印 job (HyperQSummaryForm, populated from this window),
		// wrapped in the PrintForm that PrintPlugin chains its report pages into - as
		// PrintManager.Execute builds it.
		public PrintForm CreateSummaryPrintForm()
		{
			if (_dataLoaded != DATA_LOADED.Full)
			{
				throw new InvalidOperationException("No test is loaded");
			}
			if (_components.Count <= 0)
			{
				ParseControls(this);
			}
			BasePrintForm basePrintForm = new HyperQSummaryForm();
			basePrintForm.UpdateComponents(this);
			basePrintForm.GetPrintManager().PostPopulateData(basePrintForm);
			return new PrintForm(basePrintForm, landscape: true, 1, 1, PrintManager.CurrentPrintController);
		}

		private void buttonPrintLeft_Click(object sender, EventArgs e)
		{
			PrintAnalysis();
		}

		private void PrintAnalysis()
		{
			if (_dataLoaded != DATA_LOADED.Full)
			{
				if (HiddenMode)
				{
					Console.WriteLine(Texts.PrintMsg);
				}
				else
				{
					BSPMessageBox.Show(Texts.PrintMsg, Texts.Print, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Info);
				}
				return;
			}
			if (_components.Count <= 0)
			{
				ParseControls(this);
			}
			BasePrintForm basePrintForm = new HyperQSummaryForm();
			basePrintForm.GetPrintManager().Execute(basePrintForm, landscape: true, 1, 1, this, PrintManager.CurrentPrintController);
		}

		private void buttonOpen_Offline_Click(object sender, EventArgs e)
		{
			TestsSelectWin testsSelectWin = new TestsSelectWin();
			if (testsSelectWin.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			int iterationCount = 0;
			while (iterationCount == 0)
			{
				string testFilename = testsSelectWin.TestFilename;
				if (testFilename == null)
				{
					continue;
				}
				string extension = Path.GetExtension(testFilename);
				string bspFile = (_currBspFile = testFilename.Replace(extension, StoreTests.FILE_SUFFIX));
				if (File.Exists(bspFile))
				{
					_log.Info("Load file " + bspFile);
					try
					{
						mainMenu1.EnableHistory();
						if (StoreTests.GetDiagCode(_currBspFile) == 1 && BSPAppSettings.HQ_MaxQRSROI >= StoreTests.GetQRS(_currBspFile))
						{
							reCalcBspFile();
						}
						else
						{
							LoadTest(_currBspFile, null, bStartTime: false);
						}
						_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
					}
					catch (Exception ex)
					{
						_log.Error(ex);
						_dataLoaded = DATA_LOADED.None;
					}
				}
				else
				{
					_log.Info("Calculate file " + bspFile);
					string eCGFilename = testsSelectWin.ECGFilename;
					if (File.Exists(eCGFilename) && File.Exists(testFilename))
					{
						CalcAnalysis(testFilename, eCGFilename, null);
					}
					else
					{
						BSPMessageBox.Show(Texts.NoDatFileMsg, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
					}
				}
				if (_dataLoaded == DATA_LOADED.Full)
				{
					CreateVisualizationFile(testsSelectWin.TestFilename);
				}
				iterationCount++;
			}
		}

		private void bspHistoryBtn_Click(object sender, EventArgs e)
		{
			TestHistSelectWin testHistSelectWin = new TestHistSelectWin();
			StoreTests.LoadRestTestHistorys(_currBspFile, out var restTestHistorys);
			testHistSelectWin.RestTestHistorys = restTestHistorys;
			if (testHistSelectWin.ShowDialog(this) == DialogResult.OK && testHistSelectWin.SelTestIndex > -1 && _currBspFile != string.Empty)
			{
				LoadTest(_currBspFile, testHistSelectWin.RestTestHistorys[testHistSelectWin.SelTestIndex], bStartTime: false);
			}
		}

		private void aveSingleChart_MouseUp(object sender, MouseEventArgs e)
		{
			if (_qrsEditor.InDrag)
			{
				_qrsEditor.InDrag = false;
				if (BSPMessageBox.Show(Texts.QRSMarkersChanged, Texts.QRSMarkersTitle, BSPMessageBox.MessageBoxButtons.YesNo, BSPMessageBox.MessageBoxIcon.Info) == DialogResult.Yes)
				{
					int[] editQRSDuration = new int[2]
					{
						4 * (int)_qrsEditor.QrsPos[0],
						4 * (int)_qrsEditor.QrsPos[1]
					};
					TestManager.GetInstance().SetEditQRSDuration(editQRSDuration);
					reCalcBspFile();
				}
				else
				{
					_ = new int[2]
					{
						4 * (int)_qrsEditor.QrsPosOriginal[0],
						4 * (int)_qrsEditor.QrsPosOriginal[1]
					};
					_qrsEditor.Refresh(DataManager.GetInstance().HQHandler.RelQRSPos, DataManager.GetInstance().HQHandler.LongAveECGData);
				}
			}
		}

		private string GetHyperQResult()
		{
			if (patientTestInfoControl.Result.HQResult == Texts.HyperQSummaryNeg)
			{
				return Texts.VisualizationHQResultNormal;
			}
			if (patientTestInfoControl.Result.HQResult == Texts.HyperQSummaryPos)
			{
				return Texts.VisualizationHQResultSignificant;
			}
			return Texts.VisualizationHQResultNotAvailable;
		}

		private void CreateVisualizationFile(string inputFilename)
		{
			try
			{
				string visualizationFilename = GetVisualizationFilename(inputFilename);
				if (string.IsNullOrEmpty(visualizationFilename))
				{
					return;
				}
				if (StoreTests.GetLastAnalysisTime(_currBspFile, out var lastAnalysisDate))
				{
					inputFilename = inputFilename.Trim();
					StringBuilder xmlBuilder = new StringBuilder();
					xmlBuilder.Append("<HyperQ.BSP.Visualization>");
					xmlBuilder.Append("<source>" + inputFilename + "</source>");
					xmlBuilder.Append("<analysistime>" + string.Format("<date>{0:yyyyMMdd}</date><time>{0:HHmmss}</time>", lastAnalysisDate) + "</analysistime>");
					xmlBuilder.Append("<hyperqresult>" + GetHyperQResult() + "</hyperqresult>");
					xmlBuilder.Append("<suspectedregions>");
					if (IsHyperQPositive)
					{
						SuspectedRegions.Region[] suspectedRegions = SuspectedRegions.GetSuspectedRegions(_handlerGUIHQ.PositiveLeads.ToArray());
						for (int regionIndex = 0; regionIndex < suspectedRegions.Length; regionIndex++)
						{
							SuspectedRegions.Region region = suspectedRegions[regionIndex];
							xmlBuilder.Append("<suspectedregion>" + region.ToString() + "</suspectedregion>");
						}
					}
					else
					{
						xmlBuilder.Append("<suspectedregion>" + SuspectedRegions.Region.None.ToString() + "</suspectedregion>");
					}
					xmlBuilder.Append("</suspectedregions>");
					xmlBuilder.Append("</HyperQ.BSP.Visualization>");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(xmlBuilder.ToString());
					xmlDocument.Save(visualizationFilename);
				}
				else
				{
					_log.Error("Couldn't find last analysis date in history");
				}
			}
			catch (Exception ex)
			{
				_log.Error("Error creating visualization file: " + ex.Message);
			}
		}

		private string GetVisualizationFilename(string patientfilename)
		{
			if (!string.IsNullOrEmpty(patientfilename))
			{
				// Case-insensitive: a plain LastIndexOf(".xml") returns -1 for an
				// upper-case .XML input, which made Substring throw and no
				// _vis.xml get written.
				int num = patientfilename.LastIndexOf(".xml", StringComparison.OrdinalIgnoreCase);
				return ((num < 0) ? patientfilename : patientfilename.Substring(0, num)) + "_vis.xml";
			}
			return "";
		}

		public bool GetNewLicense()
		{
			return GetNewLicense(null);
		}

		public bool GetNewLicense(string licenseTitle)
		{
			bool valid = true;
			LicenseWin licenseWin = new LicenseWin();
			licenseWin.CPUID = MachineId.GetMachineId(ProductType.Rest, Version).Value;
			licenseWin.LicenseID = "";
			if (licenseTitle != null)
			{
				licenseWin.Title = licenseTitle;
			}
			licenseWin.Icon = BSPMessageBox.MessageBoxIcon.Error;
			_log.Info("License dialog shown" + ((licenseTitle != null) ? (": " + licenseTitle) : ""));
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					if (licenseWin.ShowDialogAndApply(this, ProductType.Rest))
					{
						valid = true;
						BSPAppSettings.UpdateSettingParam(licenseWin.LicenseID, 6);
					}
					else
					{
						valid = false;
					}
				});
			}
			else if (licenseWin.ShowDialogAndApply(this, ProductType.Rest))
			{
				valid = true;
				BSPAppSettings.UpdateSettingParam(licenseWin.LicenseID, 6);
			}
			else
			{
				valid = false;
			}
			_log.Info(valid ? "New license key applied" : "License dialog closed without a valid key");
			return valid;
		}

		private bool ChecksValidHasp(BSPMessageBox.MessageBoxIcon icon)
		{
			bool isValid = true;
			if (!BSPLicense.IsHaspConnected())
			{
				isValid = false;
			}
			else if (!BSPLicense.CanDoTest())
			{
				isValid = false;
			}
			else if (BSPLicense.LowTestRemained())
			{
				_ = BSPLicense.RemainedTestNumber;
				_ = 20;
			}
			return isValid;
		}

		private bool ChecksValidSoftHasp(BSPMessageBox.MessageBoxIcon icon)
		{
			bool isValid = true;
			if (!RegistryHelper.HasAvailableTests(ProductType.Rest, Version) && BSPAppSettings.GetLicenseID() != "NULL" && !ProductKey.Validate(new ProductKey(BSPAppSettings.GetLicenseID()), MachineId.GetMachineId(ProductType.Rest, Version)))
			{
				return GetNewLicense();
			}
			return isValid;
		}

		private void pictureBox6_Click(object sender, EventArgs e)
		{
		}

		private void buttonToggleScreen_Click(object sender, EventArgs e)
		{
			screenManager.ApplyNextScreen();
			if (isAnalysisOpened)
			{
				_handlerGUIHQ.Load("");
			}
			else
			{
				_handlerGUIHQ.Init();
			}
		}

		private void panelTop_Offline_Paint(object sender, PaintEventArgs e)
		{
		}

		private void btnMinimizeMenu_Click(object sender, EventArgs e)
		{
			panelUpperButtons_Offline.Visible = false;
			btnRestoreMenu.Visible = true;
		}

		private void btnMinimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		private void btnRestoreMenu_Click(object sender, EventArgs e)
		{
			panelUpperButtons_Offline.Visible = true;
			btnRestoreMenu.Visible = false;
		}

		private void mainMenu1_Load(object sender, EventArgs e)
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.HyperQWin));
			this.panelGraphs = new System.Windows.Forms.Panel();
			this.backgroundWorkerProcess = new System.ComponentModel.BackgroundWorker();
			this.tableLayoutResult = new System.Windows.Forms.TableLayoutPanel();
			this.panelSeperator = new System.Windows.Forms.Panel();
			this.aveSingleChart = new GUIUtils.BSPChart.SingleAveECGChart();
			this.comboBoxSelectMiddleLead = new GUIUtils.BSPLeadComboBox();
			this.panelButtom = new System.Windows.Forms.Panel();
			this.hqRestResultGraphs1 = new HyperQAnalysisRest.UI.Controls.HQRestResultGraphs();
			this.panelTop_Offline = new System.Windows.Forms.Panel();
			this.patientTestInfoControl = new HyperQAnalysis.UI.Controls.InfoControl();
			this.btnRestoreMenu = new GUIUtils.BSPImageButton();
			this.buttonToggleScreen = new GUIUtils.BSPImageButton();
			this.pictureBox6 = new System.Windows.Forms.PictureBox();
			this.panelSelectMiddleLead = new GUIUtils.BSPLeadPanel();
			this.tableLayoutUpperButtons = new System.Windows.Forms.TableLayoutPanel();
			this.panelUpperButtons_Offline = new System.Windows.Forms.Panel();
			this.buttonClose_off = new GUIUtils.BSPImageButton();
			this.btnMinimize = new System.Windows.Forms.Button();
			this.mainMenu1 = new HyperQAnalysis.UI.Controls.MainMenu();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.tableLayoutResult.SuspendLayout();
			this.panelSeperator.SuspendLayout();
			this.panelButtom.SuspendLayout();
			this.panelTop_Offline.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
			this.tableLayoutUpperButtons.SuspendLayout();
			base.SuspendLayout();
			this.panelGraphs.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panelGraphs.BackColor = System.Drawing.Color.Transparent;
			this.panelGraphs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.panelGraphs.Location = new System.Drawing.Point(65, 100);
			this.panelGraphs.Name = "panelGraphs";
			this.panelGraphs.Size = new System.Drawing.Size(1182, 562);
			this.panelGraphs.TabIndex = 246;
			this.backgroundWorkerProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(CalcAnalysisWork);
			this.tableLayoutResult.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
			this.tableLayoutResult.ColumnCount = 2;
			this.tableLayoutResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutResult.Controls.Add(this.panelSeperator, 0, 1);
			this.tableLayoutResult.Controls.Add(this.panelButtom, 0, 2);
			this.tableLayoutResult.Controls.Add(this.panelTop_Offline, 0, 0);
			this.tableLayoutResult.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutResult.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutResult.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutResult.Name = "tableLayoutResult";
			this.tableLayoutResult.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.tableLayoutResult.RowCount = 3;
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 188f));
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8f));
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 381f));
			this.tableLayoutResult.Size = new System.Drawing.Size(1272, 690);
			this.tableLayoutResult.TabIndex = 245;
			this.panelSeperator.BackColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.panelSeperator.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelSeperator.BackgroundImage");
			this.panelSeperator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutResult.SetColumnSpan(this.panelSeperator, 2);
			this.panelSeperator.Controls.Add(this.aveSingleChart);
			this.panelSeperator.Controls.Add(this.comboBoxSelectMiddleLead);
			this.panelSeperator.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelSeperator.Location = new System.Drawing.Point(0, 188);
			this.panelSeperator.Margin = new System.Windows.Forms.Padding(0);
			this.panelSeperator.Name = "panelSeperator";
			this.panelSeperator.Size = new System.Drawing.Size(1272, 8);
			this.panelSeperator.TabIndex = 276;
			this.aveSingleChart.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.aveSingleChart.BackColor = System.Drawing.Color.SteelBlue;
			this.aveSingleChart.DragMarker = 0;
			this.aveSingleChart.DragMarkerEnabled = true;
			this.aveSingleChart.Lead = 0;
			this.aveSingleChart.Location = new System.Drawing.Point(458, -113);
			this.aveSingleChart.MarkerDraged = false;
			this.aveSingleChart.Name = "aveSingleChart";
			this.aveSingleChart.NotesCount = 5;
			this.aveSingleChart.ShowMultiCycle = false;
			this.aveSingleChart.ShowQRSMarkers = true;
			this.aveSingleChart.ShowRest = true;
			this.aveSingleChart.ShowZoomCursor = false;
			this.aveSingleChart.Size = new System.Drawing.Size(351, 222);
			this.aveSingleChart.TabIndex = 30;
			this.aveSingleChart.XScale = 8f;
			this.aveSingleChart.YScale = 8f;
			this.aveSingleChart.MouseUp += new System.Windows.Forms.MouseEventHandler(aveSingleChart_MouseUp);
			this.comboBoxSelectMiddleLead.BackgroundImage = (System.Drawing.Image)resources.GetObject("comboBoxSelectMiddleLead.BackgroundImage");
			this.comboBoxSelectMiddleLead.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.comboBoxSelectMiddleLead.LeadSelected = 0;
			this.comboBoxSelectMiddleLead.Location = new System.Drawing.Point(477, -24);
			this.comboBoxSelectMiddleLead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.comboBoxSelectMiddleLead.Name = "comboBoxSelectMiddleLead";
			this.comboBoxSelectMiddleLead.Size = new System.Drawing.Size(39, 16);
			this.comboBoxSelectMiddleLead.TabIndex = 279;
			this.panelButtom.BackColor = System.Drawing.Color.FromArgb(218, 223, 228);
			this.panelButtom.BackgroundImage = HyperQAnalysisRest.Properties.Resources._802_bg_bottom;
			this.tableLayoutResult.SetColumnSpan(this.panelButtom, 2);
			this.panelButtom.Controls.Add(this.hqRestResultGraphs1);
			this.panelButtom.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelButtom.Location = new System.Drawing.Point(3, 199);
			this.panelButtom.Name = "panelButtom";
			this.panelButtom.Size = new System.Drawing.Size(1266, 488);
			this.panelButtom.TabIndex = 253;
			this.hqRestResultGraphs1.BackColor = System.Drawing.Color.FromArgb(205, 210, 215);
			this.hqRestResultGraphs1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqRestResultGraphs1.Location = new System.Drawing.Point(0, 0);
			this.hqRestResultGraphs1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.hqRestResultGraphs1.Name = "hqRestResultGraphs1";
			this.hqRestResultGraphs1.Size = new System.Drawing.Size(1266, 488);
			this.hqRestResultGraphs1.TabIndex = 0;
			this.panelTop_Offline.BackColor = System.Drawing.Color.FromArgb(253, 253, 255);
			this.tableLayoutResult.SetColumnSpan(this.panelTop_Offline, 2);
			this.panelTop_Offline.Controls.Add(this.patientTestInfoControl);
			this.panelTop_Offline.Controls.Add(this.btnRestoreMenu);
			this.panelTop_Offline.Controls.Add(this.buttonToggleScreen);
			this.panelTop_Offline.Controls.Add(this.pictureBox6);
			this.panelTop_Offline.Controls.Add(this.panelSelectMiddleLead);
			this.panelTop_Offline.Controls.Add(this.tableLayoutUpperButtons);
			this.panelTop_Offline.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelTop_Offline.Location = new System.Drawing.Point(0, 0);
			this.panelTop_Offline.Margin = new System.Windows.Forms.Padding(0);
			this.panelTop_Offline.Name = "panelTop_Offline";
			this.panelTop_Offline.Size = new System.Drawing.Size(1272, 188);
			this.panelTop_Offline.TabIndex = 252;
			this.panelTop_Offline.Paint += new System.Windows.Forms.PaintEventHandler(panelTop_Offline_Paint);
			this.patientTestInfoControl.BackColor = System.Drawing.Color.FromArgb(253, 253, 255);
			this.patientTestInfoControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientTestInfoControl.IsShown = true;
			this.patientTestInfoControl.Location = new System.Drawing.Point(0, 54);
			this.patientTestInfoControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.patientTestInfoControl.Name = "patientTestInfoControl";
			this.patientTestInfoControl.PatientName = "";
			this.patientTestInfoControl.Size = new System.Drawing.Size(1272, 134);
			this.patientTestInfoControl.TabIndex = 284;
			this.btnRestoreMenu.BackColor = System.Drawing.Color.Transparent;
			this.btnRestoreMenu.BackgroundImage = HyperQAnalysisRest.Properties.Resources._106_center_toolbar_btn_normal;
			this.btnRestoreMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnRestoreMenu.Down = false;
			this.btnRestoreMenu.FlatAppearance.BorderSize = 0;
			this.btnRestoreMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRestoreMenu.Font = new System.Drawing.Font("Verdana", 9f);
			this.btnRestoreMenu.FontColorInactive = System.Drawing.Color.Empty;
			this.btnRestoreMenu.FontColorMouseOver = System.Drawing.Color.FromArgb(160, 240, 255);
			this.btnRestoreMenu.FontColorNormal = System.Drawing.Color.FromArgb(160, 240, 255);
			this.btnRestoreMenu.FontColorPressed = System.Drawing.Color.FromArgb(17, 174, 255);
			this.btnRestoreMenu.ForeColor = System.Drawing.Color.FromArgb(160, 240, 255);
			this.btnRestoreMenu.IconInactive = null;
			this.btnRestoreMenu.IconMouseOver = null;
			this.btnRestoreMenu.IconNormal = (System.Drawing.Image)resources.GetObject("btnRestoreMenu.IconNormal");
			this.btnRestoreMenu.IconPressed = null;
			this.btnRestoreMenu.Image = (System.Drawing.Image)resources.GetObject("btnRestoreMenu.Image");
			this.btnRestoreMenu.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnRestoreMenu.ImageInactive = null;
			this.btnRestoreMenu.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._106_center_toolbar_btn_mo;
			this.btnRestoreMenu.ImageNormal = HyperQAnalysisRest.Properties.Resources._106_center_toolbar_btn_normal;
			this.btnRestoreMenu.ImagePressed = HyperQAnalysisRest.Properties.Resources._106_center_toolbar_btn_pressed;
			this.btnRestoreMenu.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnRestoreMenu.Location = new System.Drawing.Point(621, 86);
			this.btnRestoreMenu.Name = "btnRestoreMenu";
			this.btnRestoreMenu.OffsetPressedContent = true;
			this.btnRestoreMenu.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this.btnRestoreMenu.PressedDisable = 0;
			this.btnRestoreMenu.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnRestoreMenu.Size = new System.Drawing.Size(31, 17);
			this.btnRestoreMenu.StretchImage = false;
			this.btnRestoreMenu.TabIndex = 283;
			this.btnRestoreMenu.TabStop = false;
			this.btnRestoreMenu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnRestoreMenu.UseVisualStyleBackColor = false;
			this.btnRestoreMenu.Visible = false;
			this.btnRestoreMenu.Click += new System.EventHandler(btnRestoreMenu_Click);
			this.buttonToggleScreen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.buttonToggleScreen.BackColor = System.Drawing.Color.Transparent;
			this.buttonToggleScreen.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonToggleScreen.BackgroundImage");
			this.buttonToggleScreen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonToggleScreen.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonToggleScreen.Down = false;
			this.buttonToggleScreen.FlatAppearance.BorderSize = 0;
			this.buttonToggleScreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonToggleScreen.FontColorInactive = System.Drawing.Color.Empty;
			this.buttonToggleScreen.FontColorMouseOver = System.Drawing.Color.Empty;
			this.buttonToggleScreen.FontColorNormal = System.Drawing.Color.Empty;
			this.buttonToggleScreen.FontColorPressed = System.Drawing.Color.Empty;
			this.buttonToggleScreen.IconInactive = null;
			this.buttonToggleScreen.IconMouseOver = null;
			this.buttonToggleScreen.IconNormal = null;
			this.buttonToggleScreen.IconPressed = null;
			this.buttonToggleScreen.Image = null;
			this.buttonToggleScreen.ImageInactive = null;
			this.buttonToggleScreen.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonToggleScreen.ImageMouseOver");
			this.buttonToggleScreen.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonToggleScreen.ImageNormal");
			this.buttonToggleScreen.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonToggleScreen.ImagePressed");
			this.buttonToggleScreen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonToggleScreen.Location = new System.Drawing.Point(1134, 3);
			this.buttonToggleScreen.Name = "buttonToggleScreen";
			this.buttonToggleScreen.OffsetPressedContent = true;
			this.buttonToggleScreen.PressedDisable = 0;
			this.buttonToggleScreen.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonToggleScreen.Size = new System.Drawing.Size(41, 25);
			this.buttonToggleScreen.StretchImage = false;
			this.buttonToggleScreen.TabIndex = 281;
			this.buttonToggleScreen.Tag = "assasa";
			this.toolTip1.SetToolTip(this.buttonToggleScreen, "Move to other screen");
			this.buttonToggleScreen.UseVisualStyleBackColor = true;
			this.buttonToggleScreen.Click += new System.EventHandler(buttonToggleScreen_Click);
			this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox6.Image = (System.Drawing.Image)resources.GetObject("pictureBox6.Image");
			this.pictureBox6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.pictureBox6.Location = new System.Drawing.Point(0, 0);
			this.pictureBox6.Name = "pictureBox6";
			this.pictureBox6.Padding = new System.Windows.Forms.Padding(3, 3, 0, 0);
			this.pictureBox6.Size = new System.Drawing.Size(165, 54);
			this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox6.TabIndex = 250;
			this.pictureBox6.TabStop = false;
			this.pictureBox6.Click += new System.EventHandler(pictureBox6_Click);
			this.panelSelectMiddleLead.BackColor = System.Drawing.Color.Transparent;
			this.panelSelectMiddleLead.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelSelectMiddleLead.BackgroundImage");
			this.panelSelectMiddleLead.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.panelSelectMiddleLead.LeadSelected = 0;
			this.panelSelectMiddleLead.LeadSelectedColor = System.Drawing.Color.FromArgb(166, 190, 209);
			this.panelSelectMiddleLead.Location = new System.Drawing.Point(909, 110);
			this.panelSelectMiddleLead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.panelSelectMiddleLead.Name = "panelSelectMiddleLead";
			this.panelSelectMiddleLead.Size = new System.Drawing.Size(156, 94);
			this.panelSelectMiddleLead.TabIndex = 280;
			this.tableLayoutUpperButtons.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutUpperButtons.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutUpperButtons.ColumnCount = 4;
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.357143f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 94.64286f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 47f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 47f));
			this.tableLayoutUpperButtons.Controls.Add(this.panelUpperButtons_Offline, 1, 0);
			this.tableLayoutUpperButtons.Controls.Add(this.btnMinimize, 2, 0);
			this.tableLayoutUpperButtons.Controls.Add(this.buttonClose_off, 3, 0);
			this.tableLayoutUpperButtons.Dock = System.Windows.Forms.DockStyle.Top;
			this.tableLayoutUpperButtons.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutUpperButtons.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutUpperButtons.Name = "tableLayoutUpperButtons";
			this.tableLayoutUpperButtons.RowCount = 1;
			this.tableLayoutUpperButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutUpperButtons.Size = new System.Drawing.Size(1272, 54);
			this.tableLayoutUpperButtons.TabIndex = 278;
			this.panelUpperButtons_Offline.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panelUpperButtons_Offline.BackColor = System.Drawing.Color.Transparent;
			this.panelUpperButtons_Offline.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.panelUpperButtons_Offline.Location = new System.Drawing.Point(170, 5);
			this.panelUpperButtons_Offline.Name = "panelUpperButtons_Offline";
			this.panelUpperButtons_Offline.Size = new System.Drawing.Size(905, 44);
			this.panelUpperButtons_Offline.TabIndex = 275;
			this.buttonClose_off.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.buttonClose_off.BackColor = System.Drawing.Color.Transparent;
			this.buttonClose_off.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonClose_off.BackgroundImage");
			this.buttonClose_off.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonClose_off.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonClose_off.Down = false;
			this.buttonClose_off.FlatAppearance.BorderSize = 0;
			this.buttonClose_off.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonClose_off.FontColorInactive = System.Drawing.Color.Empty;
			this.buttonClose_off.FontColorMouseOver = System.Drawing.Color.Empty;
			this.buttonClose_off.FontColorNormal = System.Drawing.Color.Empty;
			this.buttonClose_off.FontColorPressed = System.Drawing.Color.Empty;
			this.buttonClose_off.IconInactive = null;
			this.buttonClose_off.IconMouseOver = null;
			this.buttonClose_off.IconNormal = null;
			this.buttonClose_off.IconPressed = null;
			this.buttonClose_off.Image = null;
			this.buttonClose_off.ImageInactive = null;
			this.buttonClose_off.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonClose_off.ImageMouseOver");
			this.buttonClose_off.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonClose_off.ImageNormal");
			this.buttonClose_off.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonClose_off.ImagePressed");
			this.buttonClose_off.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonClose_off.Location = new System.Drawing.Point(1228, 3);
			this.buttonClose_off.Name = "buttonClose_off";
			this.buttonClose_off.OffsetPressedContent = true;
			this.buttonClose_off.PressedDisable = 0;
			this.buttonClose_off.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonClose_off.Size = new System.Drawing.Size(41, 25);
			this.buttonClose_off.StretchImage = false;
			this.buttonClose_off.TabIndex = 251;
			this.toolTip1.SetToolTip(this.buttonClose_off, "Exit");
			this.buttonClose_off.UseVisualStyleBackColor = true;
			this.buttonClose_off.Click += new System.EventHandler(button_Close_Click);
			this.btnMinimize.AccessibleName = "Minimize";
			this.btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
			this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnMinimize.FlatAppearance.BorderSize = 0;
			this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(225, 235, 245);
			this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnMinimize.Font = new System.Drawing.Font("Segoe UI", 12f);
			this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.btnMinimize.Name = "btnMinimize";
			this.btnMinimize.Size = new System.Drawing.Size(41, 25);
			this.btnMinimize.TabIndex = 250;
			this.btnMinimize.Text = "\u2014";
			this.btnMinimize.UseVisualStyleBackColor = false;
			this.btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
			this.mainMenu1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.mainMenu1.BackColor = System.Drawing.Color.Transparent;
			this.mainMenu1.Location = new System.Drawing.Point(82, 3);
			this.mainMenu1.Name = "mainMenu1";
			this.mainMenu1.Size = new System.Drawing.Size(730, 37);
			this.mainMenu1.TabIndex = 252;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(1272, 690);
			base.Controls.Add(this.mainMenu1);
			base.Controls.Add(this.tableLayoutResult);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "HyperQWin";
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "HyperQ Analyzer Rest";
			base.Load += new System.EventHandler(HyperQWin_Load);
			this.tableLayoutResult.ResumeLayout(false);
			this.panelSeperator.ResumeLayout(false);
			this.panelButtom.ResumeLayout(false);
			this.panelTop_Offline.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
			this.tableLayoutUpperButtons.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
