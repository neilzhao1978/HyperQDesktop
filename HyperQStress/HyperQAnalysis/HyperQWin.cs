using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using DAQInterface.Edan;
using GUIUtils;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using HyperQAnalysis.TestMetaDataParsers;
using HyperQAnalysis.UI;
using HyperQAnalysis.UI.Controls;
using HyperQAnalysis.UI.Dialogs;
using License;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class HyperQWin : Form
	{
		public enum DATA_LOADED
		{
			None,
			Full
		}

		public const ProductType PRODUCT_TYPE = ProductType.Stress;

		// What every 设备 field shows, regardless of the vendor the recording came from -
		// the patient panel here and the 设备 column of the 打开测试 list (TestsWin).
		public const string DISPLAYED_DEVICE_NAME = "BSP";

		private static readonly ILog _log = LogManager.GetLogger(typeof(HyperQWin));
		private string _patientMetaFile = string.Empty;
		private string _ecgFile = string.Empty;
		private string _currBspFile = string.Empty;
		private DATA_LOADED _dataLoaded;
		private readonly HQGUIHandler _handlerGUIHQ;
		private Hashtable _components = new Hashtable();
		private bool isAnalysisOpened;
		private ScreenManager screenManager;
		public static bool SkipLicenseValidation = false;
		private MouseWheelFilter wheelFilter = new MouseWheelFilter();
		private IContainer components;
		private BackgroundWorker backgroundWorkerProcess;
		private Panel panelTop_Offline;
		private TableLayoutPanel tableLayoutResult;
		private Panel panelButtom;
		private TableLayoutPanel tableLayoutHQGraphs;
		private Panel panel1;
		private BSPImageButton btnHQTrend;
		private BSPImageButton btnHQMap;
		private HQLeadsControl hqLeadsControl1;
		private Panel panelSeperator;
		private BSPImageButton btnRestoreMenu;
		private BSPImageButton btnToggleScreen;
		private PictureBox pictureBox6;
		private TableLayoutPanel tableLayoutUpperButtons;
		private BSPImageButton btnClose;
		private Button btnMinimize;
		private InfoControl patientTestInfoControl;
		private HyperQAnalysis.UI.Controls.MainMenu mainMenu1;
		private Label hyperBioSubtitle;

		public bool AutoPrintMode { get; set; }

		public bool HiddenMode { get; set; }

		public Hashtable Components => _components;

		public static string LastHQSummaryText { get; set; }

		public static string LastHQSummaryDescriptionText { get; set; }

		public static CommonUtils.Version Version => new CommonUtils.Version(Texts.ProductVersion);

		public HyperQWin(string patientMetaFile, string ecgFile, bool skipLicenseValidation = false, bool autoPrintMode = false, bool hiddenMode = false)
		{
			AutoPrintMode = autoPrintMode;
			HiddenMode = hiddenMode;
			DataManager.GetInstance().HiddenMode = HiddenMode;
			base.ControlBox = false;
			base.FormBorderStyle = FormBorderStyle.None;
			InitializeComponent();
			InitResources();
			InitLabels();
			// The ENS connection lives as long as this window: opened now, in the background,
			// before the first test is opened (the analysis below may start right away), and
			// closed when the window closes. Every test opened meanwhile is looked up on it.
			EnsDbReader.Instance.OpenAsync();
			base.FormClosed += delegate
			{
				EnsDbReader.Instance.Close();
			};
			TestManager.GetInstance().ExamInfoChanged += TestManager_ExamInfoChanged;
			if (AppType.CurrentAppType == AppType.ApplicationType.HyperBio || AppType.CurrentAppType == AppType.ApplicationType.HyperQCQ)
			{
				pictureBox6.Image = HyperQAnalysis.Properties.Resources.HyperBio_logo;
			}
			hyperBioSubtitle.Visible = AppType.DisplayLogoSubtitle;
			patientTestInfoControl.IsShown = false;
			SkipLicenseValidation = skipLicenseValidation;
			screenManager = new ScreenManager(this);
			screenManager.SelectCurrent();
			btnToggleScreen.Visible = ScreenManager.IsMultiDisplay;
			base.Resize += HyperQWin_Resize;
			mainMenu1.SettingsClicked += btnSetting_Click;
			mainMenu1.HelpClicked += btnHelp_Click;
			mainMenu1.HistoryClicked += btnHistory_Click;
			mainMenu1.ExitClicked += btnClose_Click;
			mainMenu1.PrintClicked += btnPrint_Click;
			mainMenu1.OpenClicked += btnOpen_Click;
			ArrangeLayout();
			_patientMetaFile = patientMetaFile;
			_ecgFile = ecgFile;
			_handlerGUIHQ = new HQGUIHandler(this);
			InitLeadsPosition();
			Application.AddMessageFilter(wheelFilter);
			_handlerGUIHQ.Init(hqLeadsControl1.GraphHQControls, new int[12]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11
			});
			backgroundWorkerProcess.RunWorkerAsync();
		}

		private void HyperQWin_Resize(object sender, EventArgs e)
		{
			mainMenu1.Location = new Point(mainMenu1.Parent.Size.Width / 2 - mainMenu1.Size.Width / 2, 0);
		}

		private void InitResources()
		{
			Text = Texts.ProductName;
			new ToolTip().SetToolTip(btnHQMap, Texts.HQMap);
			new ToolTip().SetToolTip(btnHQTrend, Texts.HQTrends);
		}

		private void PrintPdf()
		{
			PdfDocument pdfDocument = new PdfDocument();
			pdfDocument.Info.Author = "Rolf Baxter";
			pdfDocument.Info.Keywords = "PdfSharp, Examples, C#";
			PdfPage pdfPage = pdfDocument.AddPage();
			pdfPage.Size = PageSize.A4;
			XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
			double fontSize = 36.0;
			XFont font = new XFont("Times New Roman", fontSize, XFontStyle.BoldItalic);
			double yPos = (double)pdfPage.Height / 2.0;
			int lineCount = 0;
			double lineOffset = 10.0;
			xGraphics.DrawString(layoutRectangle: new XRect(0.0, yPos, pdfPage.Width, fontSize), text: "Hello, World2! ", font: font, brush: XBrushes.Black, format: XStringFormats.Center);
			lineCount++;
			yPos += fontSize;
			xGraphics.DrawString(layoutRectangle: new XRect(0.0, yPos, pdfPage.Width, fontSize), text: "This is some long text that will not auto-wrap when the edge of the page is reached", font: font, brush: XBrushes.Black, format: XStringFormats.TopLeft);
			lineCount++;
			yPos += fontSize;
			double topLineY = yPos - (double)lineCount * fontSize - lineOffset;
			xGraphics.DrawLine(XPens.Black, 0.0, yPos, pdfPage.Width, yPos + lineOffset);
			xGraphics.DrawLine(XPens.Black, 0.0, topLineY, pdfPage.Width, topLineY);
			pdfDocument.Save("c:\\temp\\TestDocument.pdf");
		}

		private void Init()
		{
			InitLabels();
			_handlerGUIHQ.Init();
		}

		private void InitLabels()
		{
			patientTestInfoControl.InitLabels();
			_dataLoaded = DATA_LOADED.None;
		}

		private void InitLeadsPosition()
		{
			panelSeperator.Width = base.Width;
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

		private void UpdateCalculatedLabels()
		{
			DataManager.GetInstance().HRHandler.GetAlgTargetHR();
			float maxHR = DataManager.GetInstance().HRHandler.GetMaxHR();
			int maxHRPercent = -1;
			if (float.TryParse(patientTestInfoControl.Info.Age, out var age) && age > 0f)
			{
				maxHRPercent = (int)(maxHR / (220f - age) * 100f);
			}
			if (maxHRPercent >= 0)
			{
				patientTestInfoControl.Info.MaxHR = maxHR + " (" + maxHRPercent + "%)";
			}
			else
			{
				patientTestInfoControl.Info.MaxHR = maxHR.ToString();
			}
			if (maxHRPercent >= 0 && maxHRPercent < 85)
			{
				patientTestInfoControl.Info.SetMaxHRColor(Color.Red);
			}
			else
			{
				patientTestInfoControl.Info.SetMaxHRColor(Color.Black);
			}
			patientTestInfoControl.Info.QRSDuration = TestManager.GetInstance().GetQRSDuration() + $" {Texts.Milliseconds}";
		}

		private void UpdateTestLabels(bool hasGender = true)
		{
			patientTestInfoControl.IsShown = true;
			AnalysisTestInfo analysisTestInfo = TestManager.GetInstance().AnalysisTestInfo;
			PatientInfo patientInfo = TestManager.GetInstance().PatientInfo;
			string startTimeText = analysisTestInfo.StartTime.ToString(BSPAppSettings.SHORT_DATE_FORMAT + " HH:mm", System.Globalization.CultureInfo.InvariantCulture);
			string patientName = GetPatientName(patientInfo);
			if (patientName != null && patientName.Length > 35)
			{
				patientName = patientName.Substring(0, 35);
			}
			patientTestInfoControl.PatientName = patientName + "      " + startTimeText + "  ";
			// The panel shows them as separate fields, as Rest's does.
			patientTestInfoControl.PatientId = EnsDbReader.ExtractEnsPatientId(patientInfo.Id);
			string firstName = (patientInfo.FirstName ?? "").Trim();
			string lastName = (patientInfo.LastName ?? "").Trim();
			patientTestInfoControl.DisplayName = string.Equals(firstName, lastName, StringComparison.OrdinalIgnoreCase)
				? firstName : (firstName + " " + lastName).Trim();
			patientTestInfoControl.ExaminationTime = analysisTestInfo.StartTime.ToString("yyyy-MM-dd HH:mm");
			int patientAge = TestManager.GetInstance().GetPatientAge();
			patientTestInfoControl.Info.Age = ((patientAge <= 150 && patientAge > 0) ? patientAge.ToString() : "");
			// The 设备 field always reads "BSP": the acquisition vendor the recording carries
			// (Edan, Schiller, ...) is an implementation detail, not what the panel should show.
			patientTestInfoControl.Info.Device = DISPLAYED_DEVICE_NAME;
			if (hasGender)
			{
				if (patientInfo.IsMale)
				{
					patientTestInfoControl.Info.Gender = Texts.Male;
				}
				else
				{
					patientTestInfoControl.Info.Gender = Texts.Female;
				}
			}
			else
			{
				patientTestInfoControl.Info.Gender = "";
			}
			patientTestInfoControl.Info.PatientHeight = Localization.CultureHeightStr(patientInfo.Height);
			patientTestInfoControl.Info.PatientWeight = Localization.CultureWeightStr(patientInfo.Weight);
			int sec = TestManager.GetInstance().StartRecovery - TestManager.GetInstance().StartStress;
			patientTestInfoControl.Info.Duration = DateUtils.TimeToString(sec) + " " + Texts.LabelMinutes;
			UpdateExamInfoLabels();
		}

		// The exam info comes from the ENS lookup started when the test was opened, and later
		// from the print plugin's form (with the operator's edits), so these stay blank until
		// the lookup has answered. 运动方案 is the recording's own protocol, else the ENS value,
		// else the PROTOCOL setting (TestManager.GetDisplayProtocol).
		private void UpdateExamInfoLabels()
		{
			TestManager testManager = TestManager.GetInstance();
			ExamInfo examInfo = testManager.ExamInfo;
			patientTestInfoControl.Info.Protocol = testManager.GetDisplayProtocol();
			patientTestInfoControl.Info.OutpatientNo = examInfo.OutpatientNo;
			patientTestInfoControl.Info.InpatientNo = examInfo.InpatientNo;
			patientTestInfoControl.Info.HospitalName = examInfo.HospitalName;
			patientTestInfoControl.Info.Department = examInfo.Department;
			patientTestInfoControl.Info.BedNo = examInfo.BedNo;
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

		private void ArrangeLayout()
		{
			screenManager.ApplyCurrent();
			btnRestoreMenu.Location = new Point(btnRestoreMenu.Parent.Size.Width / 2 - btnRestoreMenu.Size.Width / 2, 0);
			mainMenu1.Location = new Point(mainMenu1.Parent.Size.Width / 2 - mainMenu1.Size.Width / 2, 0);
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

		private void LoadTest(string filename, bool isHistory)
		{
			if (base.InvokeRequired)
			{
				Invoke((MethodInvoker)delegate
				{
					Init();
					TestManager.GetInstance().Load(filename, isHistory);
					isAnalysisOpened = true;
					UpdateTestLabels();
					UpdateCalculatedLabels();
					UpdateHQSummary();
				});
			}
			else
			{
				Init();
				TestManager.GetInstance().Load(filename, isHistory);
				isAnalysisOpened = true;
				UpdateTestLabels();
				UpdateCalculatedLabels();
				UpdateHQSummary();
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
			string bspFileName = StoreTests.GetFileName(_patientMetaFile);
			string bspFull = Path.Combine(directoryName, bspFileName);
			if (!File.Exists(bspFull))
			{
				CalcAnalysis(_patientMetaFile, _ecgFile, null);
			}
			else
			{
				Invoke((MethodInvoker)delegate
				{
					try
					{
						mainMenu1.EnableHistory();
						TestManager.GetInstance().UpdatePatientData(bspFull);
						_currBspFile = bspFull;
						LoadTest(bspFull, isHistory: false);
					}
					catch (Exception message)
					{
						_log.Error(message);
						_dataLoaded = DATA_LOADED.None;
					}
				});
			}
			if (AutoPrintMode)
			{
				PrintAnalysis();
			}
			if (HiddenMode)
			{
				Invoke((MethodInvoker)delegate
				{
					Close();
				});
			}
		}

		public void UpdateHQSummary()
		{
			_handlerGUIHQ.UpdateHQSummary(out var hqResult, out var positiveLeads, out var description, out var resultLabelColor);
			string leadFindings = _handlerGUIHQ.GetLeadFindingsText();
			bool positiveLeadFound = _handlerGUIHQ.HasPositiveLeads();
			if (base.InvokeRequired)
			{
				Invoke((Action)delegate
				{
					patientTestInfoControl.Result.SetHQResultColor(resultLabelColor);
					patientTestInfoControl.Result.HQResult = hqResult;
					patientTestInfoControl.Result.HQDescription = description;
					patientTestInfoControl.Result.HQPositiveLeads = positiveLeads;
					patientTestInfoControl.HasPositiveLeads = positiveLeadFound;
					patientTestInfoControl.LeadFindings = leadFindings;
				});
			}
			else
			{
				patientTestInfoControl.Result.SetHQResultColor(resultLabelColor);
				patientTestInfoControl.Result.HQResult = hqResult;
				patientTestInfoControl.Result.HQDescription = description;
				patientTestInfoControl.Result.HQPositiveLeads = positiveLeads;
				patientTestInfoControl.HasPositiveLeads = positiveLeadFound;
				patientTestInfoControl.LeadFindings = leadFindings;
			}
		}

		private bool CalcAnalysis(string filename, string datFile, List<StressTestHistory> stressTestHistorys)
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
			int numberOfTests = 1;
			TestManager.ParseStatus parseStatus = TestManager.GetInstance().PrepareMetaData(filename);
			if (parseStatus == TestManager.ParseStatus.FileTooLong)
			{
				if (HiddenMode)
				{
					Console.WriteLine(Texts.TestExceedsLimit);
				}
				else
				{
					BSPMessageBox.Show(string.Format(Texts.TestExceedsLimit, 60), Texts.TestDuration, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
				}
			}
			if (parseStatus == TestManager.ParseStatus.Success)
			{
				if (!SkipLicenseValidation)
				{
					bool haspValid = ChecksValidHasp(BSPMessageBox.MessageBoxIcon.Error);
					if (!haspValid && !ChecksValidSoftHasp(BSPMessageBox.MessageBoxIcon.Error))
					{
						_log.Warn("Analysis of " + filename + " cancelled: no valid license");
						return true;
					}
					numberOfTests = (haspValid ? 1000 : 0);
					// A recording is charged once: analysing it again (重分析, a lost _bsp) is free.
					string recording = AnalyzedRecordings.Fingerprint(filename, datFile);
					if (!haspValid && AnalyzedRecordings.IsCharged(AnalyzedRecordings.StressLedger, recording))
					{
						numberOfTests = RegistryHelper.GetTestCounter(ProductType.Stress, Version, out var counterRead);
						numberOfTests = (!counterRead) ? 0 : ((numberOfTests < 0) ? 1000 : numberOfTests);
						_log.Info("No license test used for " + filename + ": this recording was already charged; tests remaining: " + numberOfTests);
					}
					else if (!haspValid)
					{
						while (!RegistryHelper.UseTest(ProductType.Stress, Version, out numberOfTests))
						{
							if (!GetNewLicense())
							{
								_log.Warn("Analysis of " + filename + " cancelled: no license tests left and no new key entered");
								return true;
							}
						}
						AnalyzedRecordings.RecordCharge(AnalyzedRecordings.StressLedger, recording);
						_log.Info("License test used for " + filename + "; tests remaining: " + numberOfTests);
					}
				}
				else
				{
					_log.Info("License check skipped for " + filename);
				}
				if (stressTestHistorys == null)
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
				if (base.InvokeRequired)
				{
					Invoke((MethodInvoker)delegate
					{
						UpdateTestLabels();
					});
				}
				else
				{
					UpdateTestLabels();
				}
				if (TestManager.GetInstance().Run(filename, datFile, stressTestHistorys, numberOfTests, out var bspFile))
				{
					_currBspFile = bspFile;
					if (base.InvokeRequired)
					{
						Invoke((MethodInvoker)delegate
						{
							isAnalysisOpened = true;
							UpdateCalculatedLabels();
							UpdateHQSummary();
							StoreTests.AddHQData(bspFile, _handlerGUIHQ.LastHQSummary);
						});
					}
					else
					{
						isAnalysisOpened = true;
						UpdateCalculatedLabels();
						UpdateHQSummary();
						StoreTests.AddHQData(bspFile, _handlerGUIHQ.LastHQSummary);
					}
					_dataLoaded = DATA_LOADED.Full;
				}
			}
			return true;
		}

		private void reCalcBspFile()
		{
			string xmlFile = _currBspFile.Replace("_bsp", ".xml");
			string fulFile = StoreTests.GetFulFile(xmlFile);
			StoreTests.LoadStressTestHistorys(_currBspFile, out var stressTestHistorys);
			stressTestHistorys.Add(BSPAppSettings.GetCurrHistorySetting(stressTestHistorys[stressTestHistorys.Count - 1].Index + 1));
			_log.Info("Re-analyzing " + xmlFile + " with the current settings; replacing " + _currBspFile);
			File.Delete(_currBspFile);
			CalcAnalysis(xmlFile, fulFile, stressTestHistorys);
		}

		public bool GetNewLicense()
		{
			return GetNewLicense(null);
		}

		public bool GetNewLicense(string licenseTitle)
		{
			bool valid = true;
			LicenseWin licenseWin = new LicenseWin();
			licenseWin.CPUID = MachineId.GetMachineId(ProductType.Stress, Version).Value;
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
					if (licenseWin.ShowDialogAndApply(this, ProductType.Stress))
					{
						valid = true;
						BSPAppSettings.UpdateSettingParam(licenseWin.LicenseID, 10);
					}
					else
					{
						valid = false;
					}
				});
			}
			else if (licenseWin.ShowDialogAndApply(this, ProductType.Stress))
			{
				valid = true;
				BSPAppSettings.UpdateSettingParam(licenseWin.LicenseID, 10);
			}
			else
			{
				valid = false;
			}
			_log.Info(valid ? "New license key applied" : "License dialog closed without a valid key");
			return valid;
		}

		private bool ChecksValidSoftHasp(BSPMessageBox.MessageBoxIcon icon)
		{
			bool isValid = true;
			if (!RegistryHelper.HasAvailableTests(ProductType.Stress, Version) && BSPAppSettings.GetLicenseID() != "NULL" && !ProductKey.Validate(new ProductKey(BSPAppSettings.GetLicenseID()), MachineId.GetMachineId(ProductType.Stress, Version)))
			{
				return GetNewLicense();
			}
			return isValid;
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

		private void btnOpen_Click(object sender, EventArgs e)
		{
			TestsSelectWin testsSelectWin = new TestsSelectWin();
			patientTestInfoControl.Visible = false;
			if (testsSelectWin.ShowDialog(this) == DialogResult.OK)
			{
				try
				{
					Init();
					patientTestInfoControl.Visible = true;
					string testFilename = testsSelectWin.TestFilename;
					if (testFilename != null)
					{
						string extension = Path.GetExtension(testFilename);
						string bspFile = (_currBspFile = testFilename.Replace(extension, StoreTests.FILE_SUFFIX));
						TestManager.GetInstance().DeviceType = testsSelectWin.DeviceType;
						if (File.Exists(bspFile))
						{
							_log.Debug("Load file " + bspFile);
							try
							{
								LoadTest(bspFile, isHistory: false);
								mainMenu1.EnableHistory();
							}
							catch (Exception message)
							{
								_log.Error(message);
								_dataLoaded = DATA_LOADED.None;
							}
						}
						if (_dataLoaded == DATA_LOADED.None)
						{
							_log.Debug("Calculate file " + bspFile);
							string eCGFilename = testsSelectWin.ECGFilename;
							if (File.Exists(eCGFilename) && File.Exists(testFilename))
							{
								CalcAnalysis(testFilename, eCGFilename, null);
								if (DataManager.GetInstance().InitFailed)
								{
									BSPMessageBox.Show(Texts.NoDatFileMsg, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
								}
							}
							else
							{
								BSPMessageBox.Show(Texts.NoDatFileMsg, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
							}
						}
					}
				}
				catch
				{
					BSPMessageBox.Show(Texts.FileReadError, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				}
			}
			patientTestInfoControl.Visible = true;
		}

		private void btnHistory_Click(object sender, EventArgs e)
		{
			TestHistSelectWin testHistSelectWin = new TestHistSelectWin();
			StoreTests.LoadStressTestHistorys(_currBspFile, out var stressTestHistorys);
			testHistSelectWin.StressTestHistorys = stressTestHistorys;
			if (testHistSelectWin.ShowDialog(this) == DialogResult.OK && testHistSelectWin.SelTestIndex > -1 && _currBspFile != string.Empty)
			{
				BSPAppSettings.SetHistoryPropertyToEngine(testHistSelectWin.StressTestHistorys[testHistSelectWin.SelTestIndex]);
				LoadTest(_currBspFile, isHistory: true);
				BSPAppSettings.SetPropertyToEngine();
			}
		}

		private void btnSetting_Click(object sender, EventArgs e)
		{
			bool accessGranted = true;
			if (!AppType.LoginRequired)
			{
				accessGranted = false;
				PwdWin pwdWin = new PwdWin();
				if (pwdWin.ShowDialog(this) == DialogResult.OK)
				{
					if (pwdWin.PwdID == BSPAppSettings.GetPwd())
					{
						accessGranted = true;
					}
					else
					{
						BSPMessageBox.Show(Texts.InvalidPassword, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
					}
				}
			}
			if (!accessGranted)
			{
				return;
			}
			SettingsWin settingsWin = new SettingsWin();
			settingsWin.LoadSettingsFromFile();
			if (settingsWin.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			try
			{
				if (_currBspFile != string.Empty)
				{
					mainMenu1.EnableHistory();
					if (settingsWin.Recalculate)
					{
						reCalcBspFile();
					}
					else
					{
						LoadTest(_currBspFile, isHistory: false);
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
				_dataLoaded = DATA_LOADED.None;
			}
		}

		private void btnToggleScreen_Click(object sender, EventArgs e)
		{
			screenManager.ApplyNextScreen();
			if (isAnalysisOpened)
			{
				_handlerGUIHQ.ReLoad("");
			}
			else
			{
				_handlerGUIHQ.Init();
			}
		}

		private void btnHelp_Click(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			MenuHelp menuHelp = new MenuHelp(this);
			menuHelp.Size = new Size(146, 148);
			menuHelp.Location = new Point(control.Parent.Left + control.Left + (control.Width - menuHelp.Width) / 2, control.Top + control.Height - 6);
			menuHelp.Show();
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
			if (PrintManager.DefaultPrinterOffline)
			{
				if (HiddenMode)
				{
					Console.WriteLine(Texts.NoPrinter);
				}
				else
				{
					BSPMessageBox.Show(Texts.NoPrinter, Texts.Print, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Info);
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

		private void btnPrint_Click(object sender, EventArgs e)
		{
			PrintAnalysis();
		}

		private void btnClose_Click(object sender, EventArgs e)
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

		private void btnHQTrend_Click(object sender, EventArgs e)
		{
			btnHQTrend.Down = true;
			btnHQMap.Down = false;
			_handlerGUIHQ.ShowHyperMap(show: false);
			if (!btnHQTrend.Down)
			{
				btnHQTrend.Down = true;
				btnHQMap.Down = false;
			}
		}

		private void btnHQMap_Click(object sender, EventArgs e)
		{
			if (!btnHQMap.Down)
			{
				btnHQTrend.Down = false;
				btnHQMap.Down = true;
				_handlerGUIHQ.ShowHyperMap(show: true);
			}
		}

		private void btnMinimizeMenu_Click(object sender, EventArgs e)
		{
			mainMenu1.Visible = false;
			btnRestoreMenu.Visible = true;
		}

		private void btnMinimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		private void btnQRSEdit_Click(object sender, EventArgs e)
		{
			QRSEditWin qRSEditWin = new QRSEditWin();
			if (!qRSEditWin.Init(DataManager.GetInstance().HQHandler.QrsPos, DataManager.GetInstance().HQHandler.LongAveECGData))
			{
				BSPMessageBox.Show(Texts.InvalidQRSEdit, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
			}
			else if (qRSEditWin.ShowDialog(this) == DialogResult.OK)
			{
				int[] editQRSDuration = new int[2]
				{
					4 * (int)qRSEditWin.QrsPos[0],
					4 * (int)qRSEditWin.QrsPos[1]
				};
				TestManager.GetInstance().SetEditQRSDuration(editQRSDuration);
				reCalcBspFile();
			}
		}

		private void btnRestoreMenu_Click(object sender, EventArgs e)
		{
			mainMenu1.Visible = true;
			btnRestoreMenu.Visible = false;
		}

		public void PrintToPdf(string outputFilename)
		{
			PrintForm.SendToPdfFilename = outputFilename;
			if (_components.Count <= 0)
			{
				ParseControls(this);
			}
			BasePrintForm basePrintForm = new HyperQSummaryForm();
			basePrintForm.GetPrintManager().Execute(basePrintForm, landscape: true, 1, 1, this, PrintManager.CurrentPrintController);
		}

		// Used by HyperQReportCli: opens a saved test the way 打开测试 does, so the window's
		// charts, tables and labels are what the 打印 button would print. Loaded as "history"
		// so the record is only read - a normal open appends a settings-history entry and
		// rewrites the _bsp. The engine still runs with the bsp.properties settings applied
		// at startup, so the results match a normal open.
		public void OpenSavedTest(string bspFile)
		{
			_currBspFile = bspFile;
			_dataLoaded = DATA_LOADED.None;
			LoadTest(bspFile, isHistory: true);
		}

		// The summary page of the 打印 job (HyperQSummaryForm, populated from this window),
		// wrapped in the PrintForm that PrintPlugin chains its report pages into.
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
			return basePrintForm.GetPrintManager().GetPrintForm(basePrintForm, landscape: true, 1, 1, this, PrintManager.CurrentPrintController);
		}

		public void CaptureShot(string outputFilename)
		{
			mainMenu1.Visible = false;
			btnClose.Visible = false;
			btnMinimize.Visible = false;
			using (Bitmap bitmap = new Bitmap(base.Width, base.Height))
			{
				new ComponentResourceManager(typeof(HyperQWin));
				PictureBox value = new PictureBox
				{
					Image = HyperQAnalysis.Properties.Resources.app_logo,
					Location = new Point(base.Width - 177, 0),
					Size = new Size(177, 64),
					BackColor = Color.FromArgb(255, 253, 253, 255),
					SizeMode = PictureBoxSizeMode.Zoom
				};
				base.Controls.Add(value);
				Label value2 = new Label
				{
					Text = "HyperQ Report",
					Font = new Font("Verdana", 18f, FontStyle.Bold),
					BackColor = Color.FromArgb(255, 253, 253, 255),
					ForeColor = Color.FromArgb(48, 48, 48),
					Size = new Size(300, 40),
					Location = new Point(base.Width / 2 - 150, 0),
					TextAlign = ContentAlignment.MiddleCenter
				};
				base.Controls.Add(value2);
				DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
				bitmap.Save(outputFilename);
			}
			btnClose.Visible = true;
			btnMinimize.Visible = true;
			mainMenu1.Visible = true;
		}

		public void PrintJsonAnalysis(string jsonFilename, MetaData metaData, string outputFilename)
		{
			Init();
			if (jsonFilename != null)
			{
				TestManager.GetInstance().DeviceType = DeviceType.Beecardia;
				if (_dataLoaded == DATA_LOADED.None && File.Exists(jsonFilename))
				{
					TestManager.GetInstance().RunSync(jsonFilename, jsonFilename, metaData, out var _);
					if (base.InvokeRequired)
					{
						Invoke((MethodInvoker)delegate
						{
							isAnalysisOpened = true;
							UpdateTestLabels(metaData.Gender != MetaData.GenderType.Unknown);
							UpdateCalculatedLabels();
							UpdateHQSummary();
							CaptureShot(outputFilename);
						});
					}
					else
					{
						isAnalysisOpened = true;
						UpdateTestLabels(metaData.Gender != MetaData.GenderType.Unknown);
						UpdateCalculatedLabels();
						UpdateHQSummary();
						CaptureShot(outputFilename);
					}
				}
			}
			Close();
		}

		public void OpenFile(string xmlFilename, string dataFilename)
		{
			try
			{
				Init();
				if (xmlFilename == null)
				{
					return;
				}
				string extension = Path.GetExtension(xmlFilename);
				string bspFile = (_currBspFile = xmlFilename.Replace(extension, StoreTests.FILE_SUFFIX));
				if (dataFilename.ToLower().Contains(".ful"))
				{
					TestManager.GetInstance().DeviceType = DeviceType.Schiller;
				}
				else
				{
					TestManager.GetInstance().DeviceType = Devices.GetDeviceTypeFromXml(xmlFilename);
				}
				if (File.Exists(bspFile))
				{
					_log.Debug("Load file " + bspFile);
					try
					{
						LoadTest(bspFile, isHistory: false);
						mainMenu1.EnableHistory();
					}
					catch (Exception message)
					{
						_log.Error(message);
						_dataLoaded = DATA_LOADED.None;
					}
				}
				if (_dataLoaded == DATA_LOADED.None)
				{
					_log.Debug("Calculate file " + bspFile);
					if (File.Exists(dataFilename) && File.Exists(xmlFilename))
					{
						CalcAnalysis(xmlFilename, dataFilename, null);
					}
				}
			}
			catch (Exception)
			{
				if (HiddenMode)
				{
					Console.WriteLine(Texts.FileReadError);
				}
				else
				{
					BSPMessageBox.Show(Texts.FileReadError, Texts.NoDatFileTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				}
			}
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.HyperQWin));
			this.backgroundWorkerProcess = new System.ComponentModel.BackgroundWorker();
			this.panelButtom = new System.Windows.Forms.Panel();
			this.tableLayoutHQGraphs = new System.Windows.Forms.TableLayoutPanel();
			this.hqLeadsControl1 = new HyperQAnalysis.UI.Controls.HQLeadsControl();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnHQTrend = new GUIUtils.BSPImageButton();
			this.btnHQMap = new GUIUtils.BSPImageButton();
			this.tableLayoutResult = new System.Windows.Forms.TableLayoutPanel();
			this.panelSeperator = new System.Windows.Forms.Panel();
			this.panelTop_Offline = new System.Windows.Forms.Panel();
			this.patientTestInfoControl = new HyperQAnalysis.UI.Controls.InfoControl();
			this.btnRestoreMenu = new GUIUtils.BSPImageButton();
			this.btnToggleScreen = new GUIUtils.BSPImageButton();
			this.pictureBox6 = new System.Windows.Forms.PictureBox();
			this.tableLayoutUpperButtons = new System.Windows.Forms.TableLayoutPanel();
			this.btnClose = new GUIUtils.BSPImageButton();
			this.btnMinimize = new System.Windows.Forms.Button();
			this.mainMenu1 = new HyperQAnalysis.UI.Controls.MainMenu();
			this.hyperBioSubtitle = new System.Windows.Forms.Label();
			this.panelButtom.SuspendLayout();
			this.tableLayoutHQGraphs.SuspendLayout();
			this.panel1.SuspendLayout();
			this.tableLayoutResult.SuspendLayout();
			this.panelTop_Offline.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
			this.tableLayoutUpperButtons.SuspendLayout();
			base.SuspendLayout();
			this.backgroundWorkerProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(CalcAnalysisWork);
			this.panelButtom.BackColor = System.Drawing.Color.FromArgb(205, 210, 215);
			this.panelButtom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutResult.SetColumnSpan(this.panelButtom, 2);
			this.panelButtom.Controls.Add(this.tableLayoutHQGraphs);
			this.panelButtom.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelButtom.Location = new System.Drawing.Point(3, 201);
			this.panelButtom.Name = "panelButtom";
			this.panelButtom.Size = new System.Drawing.Size(1178, 486);
			this.panelButtom.TabIndex = 253;
			this.tableLayoutHQGraphs.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutHQGraphs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutHQGraphs.ColumnCount = 3;
			this.tableLayoutHQGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.974775f));
			this.tableLayoutHQGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 93.91785f));
			this.tableLayoutHQGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.184834f));
			this.tableLayoutHQGraphs.Controls.Add(this.hqLeadsControl1, 1, 0);
			this.tableLayoutHQGraphs.Controls.Add(this.panel1, 0, 0);
			this.tableLayoutHQGraphs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutHQGraphs.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutHQGraphs.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutHQGraphs.Name = "tableLayoutHQGraphs";
			this.tableLayoutHQGraphs.RowCount = 1;
			this.tableLayoutHQGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutHQGraphs.Size = new System.Drawing.Size(1178, 486);
			this.tableLayoutHQGraphs.TabIndex = 245;
			this.hqLeadsControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqLeadsControl1.Location = new System.Drawing.Point(61, 3);
			this.hqLeadsControl1.Name = "hqLeadsControl1";
			this.hqLeadsControl1.Size = new System.Drawing.Size(1099, 480);
			this.hqLeadsControl1.TabIndex = 247;
			this.panel1.BackColor = System.Drawing.Color.Transparent;
			this.panel1.Controls.Add(this.btnHQTrend);
			this.panel1.Controls.Add(this.btnHQMap);
			this.panel1.Location = new System.Drawing.Point(3, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(52, 182);
			this.panel1.TabIndex = 246;
			this.btnHQTrend.BackColor = System.Drawing.Color.Transparent;
			this.btnHQTrend.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnHQTrend.BackgroundImage");
			this.btnHQTrend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnHQTrend.Down = true;
			this.btnHQTrend.FlatAppearance.BorderSize = 0;
			this.btnHQTrend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnHQTrend.FontColorInactive = System.Drawing.Color.Black;
			this.btnHQTrend.FontColorMouseOver = System.Drawing.Color.Black;
			this.btnHQTrend.FontColorNormal = System.Drawing.Color.Black;
			this.btnHQTrend.FontColorPressed = System.Drawing.Color.Black;
			this.btnHQTrend.ForeColor = System.Drawing.Color.Black;
			this.btnHQTrend.IconInactive = null;
			this.btnHQTrend.IconMouseOver = null;
			this.btnHQTrend.IconNormal = null;
			this.btnHQTrend.IconPressed = null;
			this.btnHQTrend.Image = null;
			this.btnHQTrend.ImageInactive = null;
			this.btnHQTrend.ImageMouseOver = null;
			this.btnHQTrend.ImageNormal = (System.Drawing.Image)resources.GetObject("btnHQTrend.ImageNormal");
			this.btnHQTrend.ImagePressed = (System.Drawing.Image)resources.GetObject("btnHQTrend.ImagePressed");
			this.btnHQTrend.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnHQTrend.Location = new System.Drawing.Point(0, 0);
			this.btnHQTrend.Margin = new System.Windows.Forms.Padding(0);
			this.btnHQTrend.Name = "btnHQTrend";
			this.btnHQTrend.OffsetPressedContent = true;
			this.btnHQTrend.PressedDisable = 0;
			this.btnHQTrend.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnHQTrend.Size = new System.Drawing.Size(58, 72);
			this.btnHQTrend.StretchImage = false;
			this.btnHQTrend.TabIndex = 77;
			this.btnHQTrend.UseVisualStyleBackColor = true;
			this.btnHQTrend.Click += new System.EventHandler(btnHQTrend_Click);
			this.btnHQMap.BackColor = System.Drawing.Color.Transparent;
			this.btnHQMap.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnHQMap.BackgroundImage");
			this.btnHQMap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnHQMap.Down = false;
			this.btnHQMap.FlatAppearance.BorderSize = 0;
			this.btnHQMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnHQMap.FontColorInactive = System.Drawing.Color.Black;
			this.btnHQMap.FontColorMouseOver = System.Drawing.Color.Black;
			this.btnHQMap.FontColorNormal = System.Drawing.Color.Black;
			this.btnHQMap.FontColorPressed = System.Drawing.Color.Black;
			this.btnHQMap.ForeColor = System.Drawing.Color.Black;
			this.btnHQMap.IconInactive = null;
			this.btnHQMap.IconMouseOver = null;
			this.btnHQMap.IconNormal = null;
			this.btnHQMap.IconPressed = null;
			this.btnHQMap.Image = null;
			this.btnHQMap.ImageInactive = null;
			this.btnHQMap.ImageMouseOver = null;
			this.btnHQMap.ImageNormal = (System.Drawing.Image)resources.GetObject("btnHQMap.ImageNormal");
			this.btnHQMap.ImagePressed = (System.Drawing.Image)resources.GetObject("btnHQMap.ImagePressed");
			this.btnHQMap.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnHQMap.Location = new System.Drawing.Point(0, 72);
			this.btnHQMap.Name = "btnHQMap";
			this.btnHQMap.OffsetPressedContent = true;
			this.btnHQMap.PressedDisable = 0;
			this.btnHQMap.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnHQMap.Size = new System.Drawing.Size(58, 78);
			this.btnHQMap.StretchImage = false;
			this.btnHQMap.TabIndex = 78;
			this.btnHQMap.UseVisualStyleBackColor = false;
			this.btnHQMap.Click += new System.EventHandler(btnHQMap_Click);
			this.tableLayoutResult.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
			this.tableLayoutResult.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutResult.ColumnCount = 2;
			this.tableLayoutResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutResult.Controls.Add(this.panelButtom, 0, 2);
			this.tableLayoutResult.Controls.Add(this.panelSeperator, 0, 1);
			this.tableLayoutResult.Controls.Add(this.panelTop_Offline, 0, 0);
			this.tableLayoutResult.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutResult.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutResult.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutResult.Name = "tableLayoutResult";
			this.tableLayoutResult.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.tableLayoutResult.RowCount = 3;
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 188f));
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10f));
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 381f));
			this.tableLayoutResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutResult.Size = new System.Drawing.Size(1184, 690);
			this.tableLayoutResult.TabIndex = 245;
			this.panelSeperator.BackColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.panelSeperator.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelSeperator.BackgroundImage");
			this.panelSeperator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutResult.SetColumnSpan(this.panelSeperator, 2);
			this.panelSeperator.Location = new System.Drawing.Point(0, 188);
			this.panelSeperator.Margin = new System.Windows.Forms.Padding(0);
			this.panelSeperator.Name = "panelSeperator";
			this.panelSeperator.Size = new System.Drawing.Size(1184, 1);
			this.panelSeperator.TabIndex = 276;
			this.panelTop_Offline.BackColor = System.Drawing.Color.FromArgb(253, 253, 255);
			this.tableLayoutResult.SetColumnSpan(this.panelTop_Offline, 2);
			this.panelTop_Offline.Controls.Add(this.patientTestInfoControl);
			this.panelTop_Offline.Controls.Add(this.btnRestoreMenu);
			this.panelTop_Offline.Controls.Add(this.btnToggleScreen);
			this.panelTop_Offline.Controls.Add(this.pictureBox6);
			this.panelTop_Offline.Controls.Add(this.tableLayoutUpperButtons);
			this.panelTop_Offline.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelTop_Offline.Location = new System.Drawing.Point(0, 0);
			this.panelTop_Offline.Margin = new System.Windows.Forms.Padding(0);
			this.panelTop_Offline.Name = "panelTop_Offline";
			this.panelTop_Offline.Size = new System.Drawing.Size(1184, 188);
			this.panelTop_Offline.TabIndex = 252;
			this.patientTestInfoControl.BackColor = System.Drawing.Color.FromArgb(253, 253, 255);
			this.patientTestInfoControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientTestInfoControl.IsShown = true;
			this.patientTestInfoControl.Location = new System.Drawing.Point(0, 84);
			this.patientTestInfoControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.patientTestInfoControl.Name = "patientTestInfoControl";
			this.patientTestInfoControl.PatientName = "Name";
			this.patientTestInfoControl.Size = new System.Drawing.Size(1184, 104);
			this.patientTestInfoControl.TabIndex = 283;
			this.btnRestoreMenu.BackColor = System.Drawing.Color.Transparent;
			this.btnRestoreMenu.BackgroundImage = HyperQAnalysis.Properties.Resources._106_center_toolbar_btn_normal;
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
			this.btnRestoreMenu.ImageMouseOver = HyperQAnalysis.Properties.Resources._106_center_toolbar_btn_mo;
			this.btnRestoreMenu.ImageNormal = HyperQAnalysis.Properties.Resources._106_center_toolbar_btn_normal;
			this.btnRestoreMenu.ImagePressed = HyperQAnalysis.Properties.Resources._106_center_toolbar_btn_pressed;
			this.btnRestoreMenu.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnRestoreMenu.Location = new System.Drawing.Point(671, 68);
			this.btnRestoreMenu.Name = "btnRestoreMenu";
			this.btnRestoreMenu.OffsetPressedContent = true;
			this.btnRestoreMenu.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this.btnRestoreMenu.PressedDisable = 0;
			this.btnRestoreMenu.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnRestoreMenu.Size = new System.Drawing.Size(31, 17);
			this.btnRestoreMenu.StretchImage = false;
			this.btnRestoreMenu.TabIndex = 282;
			this.btnRestoreMenu.TabStop = false;
			this.btnRestoreMenu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnRestoreMenu.UseVisualStyleBackColor = false;
			this.btnRestoreMenu.Visible = false;
			this.btnRestoreMenu.Click += new System.EventHandler(btnRestoreMenu_Click);
			this.btnToggleScreen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btnToggleScreen.BackColor = System.Drawing.Color.Transparent;
			this.btnToggleScreen.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnToggleScreen.BackgroundImage");
			this.btnToggleScreen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnToggleScreen.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnToggleScreen.Down = false;
			this.btnToggleScreen.FlatAppearance.BorderSize = 0;
			this.btnToggleScreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnToggleScreen.FontColorInactive = System.Drawing.Color.Empty;
			this.btnToggleScreen.FontColorMouseOver = System.Drawing.Color.Empty;
			this.btnToggleScreen.FontColorNormal = System.Drawing.Color.Empty;
			this.btnToggleScreen.FontColorPressed = System.Drawing.Color.Empty;
			this.btnToggleScreen.IconInactive = null;
			this.btnToggleScreen.IconMouseOver = null;
			this.btnToggleScreen.IconNormal = null;
			this.btnToggleScreen.IconPressed = null;
			this.btnToggleScreen.Image = null;
			this.btnToggleScreen.ImageInactive = null;
			this.btnToggleScreen.ImageMouseOver = (System.Drawing.Image)resources.GetObject("btnToggleScreen.ImageMouseOver");
			this.btnToggleScreen.ImageNormal = (System.Drawing.Image)resources.GetObject("btnToggleScreen.ImageNormal");
			this.btnToggleScreen.ImagePressed = (System.Drawing.Image)resources.GetObject("btnToggleScreen.ImagePressed");
			this.btnToggleScreen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnToggleScreen.Location = new System.Drawing.Point(1046, 3);
			this.btnToggleScreen.Name = "btnToggleScreen";
			this.btnToggleScreen.OffsetPressedContent = true;
			this.btnToggleScreen.PressedDisable = 0;
			this.btnToggleScreen.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnToggleScreen.Size = new System.Drawing.Size(41, 25);
			this.btnToggleScreen.StretchImage = false;
			this.btnToggleScreen.TabIndex = 279;
			this.btnToggleScreen.UseVisualStyleBackColor = true;
			this.btnToggleScreen.Click += new System.EventHandler(btnToggleScreen_Click);
			this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox6.Image = (System.Drawing.Image)resources.GetObject("pictureBox6.Image");
			this.pictureBox6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.pictureBox6.Location = new System.Drawing.Point(0, 0);
			this.pictureBox6.Name = "pictureBox6";
			this.pictureBox6.Padding = new System.Windows.Forms.Padding(3, 3, 0, 0);
			this.pictureBox6.Size = new System.Drawing.Size(157, 54);
			this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox6.TabIndex = 250;
			this.pictureBox6.TabStop = false;
			this.tableLayoutUpperButtons.BackColor = System.Drawing.Color.FromArgb(253, 253, 255);
			this.tableLayoutUpperButtons.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutUpperButtons.ColumnCount = 4;
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.356541f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 94.64346f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 47f));
			this.tableLayoutUpperButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 47f));
			this.tableLayoutUpperButtons.Controls.Add(this.btnMinimize, 2, 0);
			this.tableLayoutUpperButtons.Controls.Add(this.btnClose, 3, 0);
			this.tableLayoutUpperButtons.Controls.Add(this.hyperBioSubtitle, 0, 1);
			this.tableLayoutUpperButtons.Dock = System.Windows.Forms.DockStyle.Top;
			this.tableLayoutUpperButtons.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutUpperButtons.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutUpperButtons.Name = "tableLayoutUpperButtons";
			this.tableLayoutUpperButtons.RowCount = 2;
			this.tableLayoutUpperButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54f));
			this.tableLayoutUpperButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
			this.tableLayoutUpperButtons.Size = new System.Drawing.Size(1184, 84);
			this.tableLayoutUpperButtons.TabIndex = 278;
			this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btnClose.BackColor = System.Drawing.Color.Transparent;
			this.btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
			this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnClose.Down = false;
			this.btnClose.FlatAppearance.BorderSize = 0;
			this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClose.FontColorInactive = System.Drawing.Color.Empty;
			this.btnClose.FontColorMouseOver = System.Drawing.Color.Empty;
			this.btnClose.FontColorNormal = System.Drawing.Color.Empty;
			this.btnClose.FontColorPressed = System.Drawing.Color.Empty;
			this.btnClose.IconInactive = null;
			this.btnClose.IconMouseOver = null;
			this.btnClose.IconNormal = null;
			this.btnClose.IconPressed = null;
			this.btnClose.Image = null;
			this.btnClose.ImageInactive = null;
			this.btnClose.ImageMouseOver = (System.Drawing.Image)resources.GetObject("btnClose.ImageMouseOver");
			this.btnClose.ImageNormal = (System.Drawing.Image)resources.GetObject("btnClose.ImageNormal");
			this.btnClose.ImagePressed = (System.Drawing.Image)resources.GetObject("btnClose.ImagePressed");
			this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnClose.Location = new System.Drawing.Point(1140, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.OffsetPressedContent = true;
			this.btnClose.PressedDisable = 0;
			this.btnClose.Shape = GUIUtils.BtnShape.Rectangle;
			this.btnClose.Size = new System.Drawing.Size(41, 25);
			this.btnClose.StretchImage = false;
			this.btnClose.TabIndex = 251;
			this.btnClose.UseVisualStyleBackColor = true;
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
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
			this.hyperBioSubtitle.AutoSize = true;
			this.tableLayoutUpperButtons.SetColumnSpan(this.hyperBioSubtitle, 2);
			this.hyperBioSubtitle.Location = new System.Drawing.Point(50, 54);
			this.hyperBioSubtitle.Margin = new System.Windows.Forms.Padding(50, 0, 3, 0);
			this.hyperBioSubtitle.Name = "hyperBioSubtitle";
			this.hyperBioSubtitle.Size = new System.Drawing.Size(103, 13);
			this.hyperBioSubtitle.TabIndex = 252;
			this.hyperBioSubtitle.Text = "心电数据分析软件";
			this.hyperBioSubtitle.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.ClientSize = new System.Drawing.Size(1184, 690);
			base.Controls.Add(this.mainMenu1);
			base.Controls.Add(this.tableLayoutResult);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "HyperQWin";
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "HyperQ Analyzer Stress";
			this.panelButtom.ResumeLayout(false);
			this.tableLayoutHQGraphs.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.tableLayoutResult.ResumeLayout(false);
			this.panelTop_Offline.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
			this.tableLayoutUpperButtons.ResumeLayout(false);
			this.tableLayoutUpperButtons.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
