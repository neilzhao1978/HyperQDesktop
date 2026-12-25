using HyperQAnalysisRest.Ens;
using GemBox.Spreadsheet;
using Persistence.DataObj;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintPlugin
{
    // The 检查信息 panel of the print form and everything the ENS database contributes to the
    // form. The panel has one box per exam-information field of the report format in use (the
    // format comes from bsp.properties, see RestReportFactories), so a format with other fields
    // gets other boxes without touching the form. ENS values only fill what is still empty:
    // what the recording or the analysis already gives stays.
    //
    // The ENS exam itself is looked up by the analyzer when its main window opens the test
    // (TestManager.StartEnsLookup, over the connection the window keeps open); this form uses
    // that result. What the form ends up with, edits included, is published back to the
    // analyzer (TestManager.SetExamInfo): the main window's patient panel shows it, and the
    // printout's page is refreshed from it right before printing.
    public partial class RestMedicalAnalysisForm
    {
        private IRestReportFactory _reportFactory;
        private RestReportTemplate _reportTemplate;
        private IReadOnlyList<ReportField> _examInfoFields = new List<ReportField>();
        private readonly Dictionary<ExamInfoField, TextBox> _examInfoBoxes = new Dictionary<ExamInfoField, TextBox>();
        private TableLayoutPanel grpExamInfo;
        private Label lblEnsStatus;
        private Button btnSaveExamInfo;

        // Who is logged in to the launcher; their signature replaces the 检查医生 name on the
        // report. Null when nobody is (the analyzer was started on its own).
        private LoginSession _loginSession;
        private PictureBox picSignature;
        private Label lblSignedBy;
        private Button btnConfirmSignature;
        // The report is signed only after 确认签名, for this form only. AutoPrint and ExportReport
        // have nobody to confirm, so what they print is unsigned.
        private bool _signatureConfirmed;

        private Task<ReportFormatState> _reportFormatTask;
        private bool _reportReady;
        private bool _reportInProgress;
        private bool _mainWindowExamApplied;
        private EnsExamRecord _deferredMainWindowExam;

        // How long the headless paths wait for the main window's ENS lookup (as in Stress).
        private const int ENS_WAIT_SECONDS = 15;

        private sealed class ReportFormatState
        {
            internal IRestReportFactory Factory;
            internal RestReportTemplate Template;
            internal IReadOnlyList<ReportField> Fields;
            internal LoginSession Session;
        }

        // Runs on the worker thread. No controls or live patient data are accessed here.
        private static ReportFormatState LoadReportFormat(IRestReportFactory reportFactory)
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
            IRestReportFactory factory = reportFactory ?? RestReportFactories.FromSettings();
            RestReportTemplate template = factory.CreateLayout();
            return new ReportFormatState
            {
                Factory = factory,
                Template = template,
                Fields = factory.CreateExamInfoFields(template),
                Session = LoginSession.ReadCurrent()
            };
        }

        private void InitReportShell()
        {
            lblEnsStatus = new Label { Text = "正在加载报告模板…", Dock = DockStyle.Fill, AutoSize = true };
            grpExamInfo = PrintFormStyle.CreateCard(Font, "grpExamInfo", "检查信息", lblEnsStatus, true);
            grpExamInfo.Margin = Padding.Empty;
            examInfoColumn.Controls.Add(grpExamInfo, 0, 0);
            // Closing while the template loads must not publish an empty examination.
            FormClosed += (s, e) => { if (_reportReady) PublishExamInfo(); };
        }

        private void CompleteReportInitialization(ReportFormatState format)
        {
            if (_reportReady) return;
            _reportFactory = format.Factory;
            _reportTemplate = format.Template;
            _examInfoFields = format.Fields;
            _loginSession = format.Session;
            examInfoColumn.SuspendLayout();
            examInfoColumn.Controls.Remove(grpExamInfo);
            grpExamInfo.Dispose();
            BuildExamInfoPanel();
            ApplyLoginSession();
            examInfoColumn.ResumeLayout(true);
            LoadFormData();
            ApplyAvailableMainWindowExam();
            _reportReady = true;
            Controls.Find("contentScroll", true)[0].Enabled = true;
            UpdatePrintButtonState();
        }

        // Synchronous entry points (AutoPrint/ExportReport) have no dialog message loop.
        // Waiting for this worker task cannot capture the caller's UI synchronization context.
        private void EnsureReportInitialized()
        {
            if (!_reportReady)
                CompleteReportInitialization(_reportFormatTask.GetAwaiter().GetResult());
        }

        // One caption + box per field, in the 检查信息 card InitializeComponent keeps room for
        // at the top of the right column; the ENS status under the fields.
        private void BuildExamInfoPanel()
        {
            // Every field gets its box; a format's form may show some of them elsewhere
            // (ShowOnExamInfoCard, OnExamInfoBoxesCreated).
            List<ReportField> onCard = _examInfoFields.Where(f => ShowOnExamInfoCard(f.Key)).ToList();
            TableLayoutPanel fields = PrintFormStyle.CreateFieldGrid("examInfoFields", onCard.Count, 100);
            int row = 0;
            foreach (ReportField field in _examInfoFields)
            {
                TextBox box = new TextBox
                {
                    Tag = field.Key
                };
                box.TextChanged += ExamInfoBox_TextChanged;
                _examInfoBoxes[field.Key] = box;
                if (onCard.Contains(field))
                {
                    PrintFormStyle.AddField(fields, 0, row++, field.Caption + ":", box);
                }
            }
            lblEnsStatus = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                Margin = new Padding(0, 8, 0, 0),
                ForeColor = PrintFormStyle.Muted
            };
            btnSaveExamInfo = new Button { Name = "btnSaveExamInfo", Text = "保存" };
            PrintFormStyle.StyleButton(btnSaveExamInfo);
            btnSaveExamInfo.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnSaveExamInfo.Margin = new Padding(0, 6, 0, 0);
            btnSaveExamInfo.Click += BtnSaveExamInfo_Click;
            // Fields, 保存, the status line, then the signature right under them, so that it shows
            // without scrolling, and what the format adds (CreateExamInfoExtras); the room left
            // over (the last row) stays empty.
            var content = new TableLayoutPanel
            {
                Name = "examInfo", ColumnCount = 1, RowCount = 6, Margin = Padding.Empty
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Controls.Add(fields, 0, 0);
            content.Controls.Add(btnSaveExamInfo, 0, 1);
            content.Controls.Add(lblEnsStatus, 0, 2);
            Control signature = BuildSignaturePanel();
            Control extras = CreateExamInfoExtras();
            if (extras != null && ExtrasAboveSignature)
            {
                content.Controls.Add(extras, 0, 3);
                signature.Margin = new Padding(0, 12, 0, 0);
                content.Controls.Add(signature, 0, 4);
            }
            else
            {
                content.Controls.Add(signature, 0, 3);
                if (extras != null)
                {
                    content.Controls.Add(extras, 0, 4);
                }
            }
            grpExamInfo = PrintFormStyle.CreateCard(this.Font, "grpExamInfo", "检查信息", content, true);
            grpExamInfo.Margin = Padding.Empty;
            examInfoColumn.Controls.Add(grpExamInfo, 0, 0);
            OnExamInfoBoxesCreated();
        }

        /// <summary>The caption of the logged-in user's signature in the 检查信息 card.</summary>
        protected virtual string SignatureCaption => "签名";

        /// <summary>Whether a field's box sits in the 检查信息 card; one that does not is still filled and printed.</summary>
        protected virtual bool ShowOnExamInfoCard(ExamInfoField key)
        {
            return true;
        }

        /// <summary>What a format's form adds to the 检查信息 card next to the signature; null for nothing.</summary>
        protected virtual Control CreateExamInfoExtras()
        {
            return null;
        }

        /// <summary>The extras (CreateExamInfoExtras) above the signature rather than under it.</summary>
        protected virtual bool ExtrasAboveSignature => false;

        /// <summary>After the 检查信息 card and its boxes were built: a format's form places the boxes it keeps elsewhere.</summary>
        protected virtual void OnExamInfoBoxesCreated()
        {
        }

        /// <summary>The box of a field of this format, or null when the format has no such field.</summary>
        protected TextBox ExamInfoBox(ExamInfoField key)
        {
            return _examInfoBoxes.TryGetValue(key, out TextBox box) ? box : null;
        }

        /// <summary>The caption the format gives a field, or null when it has no such field.</summary>
        protected string ExamInfoCaption(ExamInfoField key)
        {
            return _examInfoFields.FirstOrDefault(f => f.Key == key)?.Caption;
        }

        // 签名 under the exam fields: the logged-in user's signature as the report prints it,
        // and who that is. The same panel as the Stress form's.
        private Control BuildSignaturePanel()
        {
            picSignature = new PictureBox
            {
                Name = "picSignature",
                Height = 56,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(0, 4, 0, 0)
            };
            lblSignedBy = new Label
            {
                AutoSize = true,
                ForeColor = PrintFormStyle.Muted,
                Margin = new Padding(0, 4, 0, 0)
            };
            var signature = new TableLayoutPanel
            {
                Name = "signature", Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 2, RowCount = 3, Margin = new Padding(0, 4, 0, 0)
            };
            signature.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            signature.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            signature.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            signature.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            signature.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            btnConfirmSignature = new Button { Name = "btnConfirmSignature", Text = "确认签名", Enabled = false };
            PrintFormStyle.StyleButton(btnConfirmSignature);
            btnConfirmSignature.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnConfirmSignature.Margin = new Padding(0, 6, 0, 0);
            btnConfirmSignature.Click += BtnConfirmSignature_Click;
            Label caption = PrintFormStyle.CreateCaption(SignatureCaption + ":");
            caption.Dock = DockStyle.None;
            caption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            caption.Margin = new Padding(0, 6, 6, 0);
            signature.Controls.Add(caption, 0, 0);
            signature.Controls.Add(picSignature, 1, 0);
            signature.Controls.Add(btnConfirmSignature, 1, 1);
            signature.Controls.Add(lblSignedBy, 1, 2);
            this.FormClosed += (s, e) => picSignature.Image?.Dispose();
            return signature;
        }

        // The logged-in user's signature onto the form, and once confirmed into _data (the report
        // prints it).
        private void ApplyLoginSession()
        {
            _data.SignedBy = _loginSession?.UserName;
            _data.SignatureImage = _signatureConfirmed ? _loginSession?.SignatureImage : null;
            if (picSignature == null) return;

            Image previous = picSignature.Image;
            picSignature.Image = _loginSession?.CreateSignatureImage();
            previous?.Dispose();
            btnConfirmSignature.Enabled = picSignature.Image != null;
            btnConfirmSignature.Text = _signatureConfirmed ? "取消签名" : "确认签名";
            lblSignedBy.ForeColor = PrintFormStyle.Muted;
            if (_loginSession == null)
            {
                lblSignedBy.Text = "未从启动程序登录，报告不带签名";
            }
            else if (picSignature.Image == null)
            {
                lblSignedBy.Text = "当前用户：" + _loginSession.UserName + "（未设置签名图片）";
            }
            else if (_signatureConfirmed)
            {
                lblSignedBy.Text = "当前用户：" + _loginSession.UserName + "，已确认，签名印在" + (ExamInfoCaption(ExamInfoField.Doctor) ?? "检查医生") + "处";
            }
            else
            {
                lblSignedBy.Text = "当前用户：" + _loginSession.UserName + "，尚未确认，报告不带签名";
                lblSignedBy.ForeColor = PrintFormStyle.Required;
            }
        }

        private void BtnConfirmSignature_Click(object sender, EventArgs e)
        {
            _signatureConfirmed = !_signatureConfirmed;
            _log.Info("Report signature " + (_signatureConfirmed ? "confirmed" : "withdrawn") + " by '" + _loginSession?.UserName + "'");
            ApplyLoginSession();
        }

        // Before 打印 / 保存PDF: false when the user has a signature, has not confirmed it, and
        // wants to go back and do so. The signature is then brought into view.
        private bool ConfirmUnsignedReport()
        {
            if (_signatureConfirmed || btnConfirmSignature == null || !btnConfirmSignature.Enabled)
            {
                return true;
            }
            DialogResult answer = MessageBox.Show(this, "尚未确认签名，报告将不带签名。\n\n是否继续？", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                return true;
            }
            for (Control parent = btnConfirmSignature.Parent; parent != null; parent = parent.Parent)
            {
                if (parent is ScrollableControl scroll && scroll.AutoScroll)
                {
                    scroll.ScrollControlIntoView(btnConfirmSignature);
                    break;
                }
            }
            btnConfirmSignature.Focus();
            return false;
        }

        private void ExamInfoBox_TextChanged(object sender, EventArgs e)
        {
            if (_suspendEvents) return;
            TextBox box = sender as TextBox;
            if (box?.Tag is ExamInfoField key)
            {
                _data.SetExamInfo(key, box.Text);
            }
        }

        // Value of one field, on the form and in _data, without re-entering TextChanged.
        private void SetExamInfoValue(ExamInfoField key, string value)
        {
            _data.SetExamInfo(key, value);
            if (_examInfoBoxes.TryGetValue(key, out var box))
            {
                SetTextSilently(box, _data.GetExamInfo(key));
            }
        }

        // What the test itself knows, before ENS adds the rest.
        private void FillExamInfoFromTest()
        {
            // The short id the hospital uses, not Edan's whole four-part string.
            SetExamInfoValue(ExamInfoField.PatientId, testManager.ShortPatientId);
            AnalysisTestInfo test = testManager.AnalysisTestInfo;
            if (test != null && test.StartTime != DateTime.MinValue)
            {
                SetExamInfoValue(ExamInfoField.ExamTime, test.StartTime.ToString("yyyy-MM-dd"));
            }
        }

        // ---------------------------------------------------------------- ENS -------------

        // The ENS exam of the loaded test as the main window loaded it when it opened the test
        // (TestManager.StartEnsLookup); the plugin reads nothing from ENS itself. The task
        // never faults.
        private Task<EnsExamRecord> GetMainWindowEnsExam()
        {
            return testManager.GetLoadedEnsExam();
        }

        // Only in-memory data supplied by the main window is read here. The plugin never
        // starts a database lookup, opens a connection, or waits for ENS before printing.
        private void ApplyAvailableMainWindowExam()
        {
            Task<EnsExamRecord> loaded = GetMainWindowEnsExam();
            if (loaded != null && loaded.Status == TaskStatus.RanToCompletion)
            {
                ApplyEnsExam(loaded.Result);
                _mainWindowExamApplied = true;
            }
            else
            {
                lblEnsStatus.Text = "使用主界面已加载的检查信息，缺失项目可手动填写。";
            }

            // The main window also holds edits published by an earlier print dialog;
            // these take precedence over the original ENS record, including cleared fields.
            var exam = testManager.ExamInfo;
            SetExamInfoValue(ExamInfoField.HospitalName, exam.HospitalName);
            SetExamInfoValue(ExamInfoField.Department, exam.Department);
            SetExamInfoValue(ExamInfoField.OutpatientNo, exam.OutpatientNo);
            SetExamInfoValue(ExamInfoField.InpatientNo, exam.InpatientNo);
            SetExamInfoValue(ExamInfoField.BedNo, exam.BedNo);
            // What the operator saved for this test (保存) wins over all of it.
            ApplySavedExamInfo();
        }

        // 保存: the 检查信息 values into the test's _bsp (TestManager.SaveExamInfo), so the form
        // and the main window show them whenever the test is opened again.
        private void BtnSaveExamInfo_Click(object sender, EventArgs e)
        {
            if (testManager == null || !_reportReady) return;
            var values = new Dictionary<string, string>();
            foreach (ReportField field in _examInfoFields)
            {
                values[field.Key.ToString()] = _data.GetExamInfo(field.Key);
            }
            PublishExamInfo();
            if (testManager.SaveExamInfo(values, _loginSession?.UserName ?? Environment.UserName))
            {
                lblEnsStatus.Text = "检查信息已保存（" + DateTime.Now.ToString("HH:mm") + "），再次打开本测试时自动使用。";
            }
            else
            {
                MessageBox.Show(this, "检查信息保存失败：本测试还没有分析结果文件，或文件无法写入。", "保存",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // The values saved for this test (保存) over what the form was filled with; an empty
        // saved value leaves the field as it is.
        private void ApplySavedExamInfo()
        {
            Dictionary<string, string> saved = testManager?.GetSavedExamInfo();
            if (saved == null) return;
            foreach (ReportField field in _examInfoFields)
            {
                if (saved.TryGetValue(field.Key.ToString(), out string value) && value.Trim().Length > 0)
                {
                    SetExamInfoValue(field.Key, value);
                }
            }
            _log.Info("Print form filled with the exam information saved for this test");
        }

        // If the main window's existing task finishes later, fill only missing values.
        // This does not gate Print/Save PDF, query ENS, or start a timeout/retry timer.
        private async void BeginApplyMainWindowExam()
        {
            Task<EnsExamRecord> loaded = GetMainWindowEnsExam();
            if (loaded == null || _mainWindowExamApplied) return;
            try
            {
                EnsExamRecord exam = await loaded;
                if (IsDisposed || Disposing) return;
                if (_reportInProgress)
                {
                    _deferredMainWindowExam = exam;
                    return;
                }
                ApplyEnsExam(exam);
                _mainWindowExamApplied = true;
            }
            catch (Exception ex)
            {
                _log.Error("Applying the main window's cached examination failed", ex);
                if (!IsDisposed && !Disposing)
                    lblEnsStatus.Text = "主界面未提供完整检查信息，缺失项目请手动填写。";
            }
        }

        // Headless paths (AutoPrint, ExportReport): nothing can fill the ENS values in after the
        // report is written, so the main window's lookup is waited for on the calling thread
        // when it has not answered yet, like Stress's WaitForEnsExam. Applied after
        // EnsureReportInitialized, whose published exam info may have emptied fields the
        // lookup had not filled yet; ApplyEnsExam only fills what is still empty. The
        // dialog never comes here and keeps BeginApplyMainWindowExam.
        private void WaitForMainWindowExam()
        {
            Task<EnsExamRecord> loaded = GetMainWindowEnsExam();
            if (loaded == null) return;
            try
            {
                if (!loaded.Wait(TimeSpan.FromSeconds(ENS_WAIT_SECONDS)))
                {
                    _log.Warn("The main window's ENS lookup did not answer within " + ENS_WAIT_SECONDS + " s; the report keeps its own values");
                    return;
                }
                ApplyEnsExam(loaded.Result);
                _mainWindowExamApplied = true;
            }
            catch (Exception ex)
            {
                _log.Error("Applying the main window's ENS exam to the report failed", ex);
            }
        }

        private void ApplyDeferredMainWindowExam()
        {
            if (_deferredMainWindowExam == null) return;
            ApplyEnsExam(_deferredMainWindowExam);
            _deferredMainWindowExam = null;
            _mainWindowExamApplied = true;
        }

        /// <summary>
        /// Fills every still-empty field the ENS exam has a value for: the exam information,
        /// the patient values the recording lacked, the resting heart rate when the analysis
        /// has none, and the 常规心电图报告 from Edan's diagnosis.
        /// </summary>
        private void ApplyEnsExam(EnsExamRecord exam)
        {
            if (exam == null) return;

            // The hospital name is known even without a matching exam (settings, recording).
            FillIfEmpty(ExamInfoField.HospitalName, exam.HospitalName);
            if (!exam.Found)
            {
                lblEnsStatus.Text = "未找到本次检查的登记信息，相关项目请手动填写。";
                _log.Info("No ENS exam for this test; the exam information stays as it is");
                return;
            }

            FillIfEmpty(ExamInfoField.Department, exam.Department);
            FillIfEmpty(ExamInfoField.OutpatientNo, exam.OutpatientNo);
            FillIfEmpty(ExamInfoField.InpatientNo, exam.InpatientNo);
            FillIfEmpty(ExamInfoField.BedNo, exam.BedNo);
            FillIfEmpty(ExamInfoField.Doctor, exam.Doctor);
            if (exam.ExamTime.HasValue)
            {
                FillIfEmpty(ExamInfoField.ExamTime, exam.ExamTime.Value.ToString("yyyy-MM-dd"));
            }

            // Patient values the recording did not have. Set through Text, so the model and
            // BMI follow.
            if (_data.Age <= 0 && exam.AgeYears > 0) txtAge.Text = exam.AgeYears.ToString();
            if (_data.Height <= 0 && exam.Height > 0) txtHeight.Text = exam.Height.ToString();
            if (_data.Weight <= 0 && exam.Weight > 0) txtWeight.Text = exam.Weight.ToString();

            // A reopened test often has no heart-rate data (see RefreshRestingHeartRate); Edan
            // measured one for the same recording.
            if (_data.RestingHeartRate <= 0 && exam.HeartRate > 0)
                txtRestingHeartRate.Text = exam.HeartRate.ToString();

            // 用药 is prefilled but not chosen: 是 / 否 stays the operator's decision.
            if (txtMedName.Text.Trim().Length == 0 && exam.MedicineHistory.Length > 0)
                SetTextSilently(txtMedName, exam.MedicineHistory);

            // 常规心电图报告: Edan's diagnosis of this very exam (diag_result).
            if (txtSTAnalysisRemark.Text.Trim().Length == 0 && exam.DiagnosisResult.Length > 0)
                txtSTAnalysisRemark.Text = exam.DiagnosisResult;

            // A copy cached in the _bsp stands in when the database gave no answer.
            lblEnsStatus.Text = "已匹配检查 " + exam.ExamId + "（" + DescribeMatch(exam.MatchedBy)
                + (exam.CachedAt.HasValue ? "，本地缓存 " + exam.CachedAt.Value.ToString("yyyy-MM-dd HH:mm") : string.Empty) + "）";
            _log.Info("Print form filled from " + exam);
        }

        private void FillIfEmpty(ExamInfoField key, string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && _data.GetExamInfo(key).Length == 0)
            {
                SetExamInfoValue(key, value);
            }
        }

        private static string DescribeMatch(EnsExamMatch match)
        {
            switch (match)
            {
                case EnsExamMatch.ExamId:
                    return "按检查号";
                case EnsExamMatch.PatientAndTime:
                    return "按病人ID和检查时间";
                case EnsExamMatch.PatientOnly:
                    return "仅按病人ID，请核对";
                case EnsExamMatch.Mock:
                    return "模拟数据";
                case EnsExamMatch.DatFile:
                    return "来自DAT文件";
                default:
                    return match.ToString();
            }
        }

        /// <summary>
        /// Hands the form's exam information - ENS values plus the operator's edits - to the
        /// analyzer, which shows it in the main window and on the printout.
        /// </summary>
        private void PublishExamInfo()
        {
            if (testManager == null) return;   // the form never loaded a test
            testManager.SetExamInfo(new HyperQAnalysisRest.ExamInfo
            {
                HospitalName = _data.GetExamInfo(ExamInfoField.HospitalName),
                Department = _data.GetExamInfo(ExamInfoField.Department),
                OutpatientNo = _data.GetExamInfo(ExamInfoField.OutpatientNo),
                InpatientNo = _data.GetExamInfo(ExamInfoField.InpatientNo),
                BedNo = _data.GetExamInfo(ExamInfoField.BedNo)
            });
        }

        // Right before the host page prints: publish the form's current values and redraw the
        // page's exam-info labels from them (the page was built before the plugin had them).
        // Also sets the page order (PRINT_PAGE_ORDER) and the printer chosen in the button bar.
        private void PrepareHostPage()
        {
            PublishExamInfo();
            _hostPrintForm?.RefreshExamInfo();
            if (_hostPrintForm != null)
            {
                _hostPrintForm.ReportPagesFirst = ReportPageOrder.TableFirst();
                _hostPrintForm.PrinterName = PrinterChoice.Selected(cmbPrinters);
            }
        }
    }
}
