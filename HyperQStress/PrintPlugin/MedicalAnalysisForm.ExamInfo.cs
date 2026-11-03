using DAQInterface.Edan;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintPlugin
{
    // The 检查信息 panel of the print form and everything the ENS database contributes to the
    // form. The panel has one box per exam-information field of the report format in use (the
    // format comes from bsp.properties, see StressReportFactories), so a format with other
    // fields gets other boxes without touching the form. ENS values only fill what is still
    // empty: what the recording, the analysis or a saved report already gives stays.
    //
    // The ENS exam itself is looked up by the analyzer when its main window opens the test
    // (TestManager.StartEnsLookup, over the connection the window keeps open); this form uses
    // that result. What the form ends up with, edits included, is published back to the
    // analyzer (TestManager.SetExamInfo): the main window's patient panel shows it, and the
    // printout's page is refreshed from it right before printing.
    public partial class MedicalAnalysisForm
    {
        // Longest the form waits for the ENS lookup; the lookup's own connect and command
        // timeouts (5 s / 10 s) normally end it sooner when the server is unreachable.
        private const int ENS_WAIT_SECONDS = 15;

        private IStressReportFactory _reportFactory;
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

        // True while the dialog waits for the ENS lookup; printing is held back meanwhile.
        private bool _ensLoading;

        // The form was filled from an existing report, so the ST remark there is the user's.
        private bool _loadedFromReport;

        private void InitReportFormat()
        {
            _reportFactory = StressReportFactories.FromSettings();
            _reportTemplate = _reportFactory.CreateLayout();
            _examInfoFields = _reportFactory.CreateExamInfoFields(_reportTemplate);
            _loginSession = LoginSession.ReadCurrent();
            BuildExamInfoPanel();
            ApplyLoginSession();
            txtHeight.TextChanged += (s, e) => UpdateBmi();
            txtWeight.TextChanged += (s, e) => UpdateBmi();
            // Edits made on the form reach the main window even without printing.
            this.FormClosed += (s, e) => PublishExamInfo();
        }

        // One caption + box per field, in the 检查信息 card InitializeComponent keeps room for
        // at the top of the right column; the ENS status under the fields.
        private void BuildExamInfoPanel()
        {
            TableLayoutPanel fields = PrintFormStyle.CreateFieldGrid("examInfoFields", _examInfoFields.Count, 100);
            int row = 0;
            foreach (ReportField field in _examInfoFields)
            {
                TextBox box = new TextBox
                {
                    Tag = field.Key,
                    ReadOnly = field.IsCalculated
                };
                box.TextChanged += ExamInfoBox_TextChanged;
                _examInfoBoxes[field.Key] = box;
                PrintFormStyle.AddField(fields, 0, row++, field.Caption + ":", box);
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
            // Fields, 保存, the status line, then the signature at the bottom of the card.
            var content = new TableLayoutPanel
            {
                Name = "examInfo", ColumnCount = 1, RowCount = 5, Margin = Padding.Empty
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.Controls.Add(fields, 0, 0);
            content.Controls.Add(btnSaveExamInfo, 0, 1);
            content.Controls.Add(lblEnsStatus, 0, 2);
            content.Controls.Add(BuildSignaturePanel(), 0, 4);
            grpExamInfo = PrintFormStyle.CreateCard(this.Font, "grpExamInfo", "检查信息", content, true);
            examInfoColumn.Controls.Add(grpExamInfo, 0, 0);
        }

        // 签名 under the exam fields: the logged-in user's signature as the report prints it,
        // and who that is.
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
                ColumnCount = 2, RowCount = 2, Margin = new Padding(0, 4, 0, 0)
            };
            signature.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            signature.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            signature.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            signature.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label caption = PrintFormStyle.CreateCaption("签名:");
            caption.Dock = DockStyle.None;
            caption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            caption.Margin = new Padding(0, 6, 6, 0);
            signature.Controls.Add(caption, 0, 0);
            signature.Controls.Add(picSignature, 1, 0);
            signature.Controls.Add(lblSignedBy, 1, 1);
            this.FormClosed += (s, e) => picSignature.Image?.Dispose();
            return signature;
        }

        // The logged-in user's signature into _data (the report prints it) and onto the form.
        // Again after a saved report was imported: that replaced _data, and a reprint is
        // signed by who is logged in now.
        private void ApplyLoginSession()
        {
            _data.SignedBy = _loginSession?.UserName;
            _data.SignatureJpeg = _loginSession?.SignatureJpeg;
            if (picSignature == null) return;

            Image previous = picSignature.Image;
            picSignature.Image = _loginSession?.CreateSignatureImage();
            previous?.Dispose();
            if (_loginSession == null)
            {
                lblSignedBy.Text = "未从启动程序登录，报告不带签名";
            }
            else if (picSignature.Image == null)
            {
                lblSignedBy.Text = "当前用户：" + _loginSession.UserName + "（未设置签名图片）";
            }
            else
            {
                lblSignedBy.Text = "当前用户：" + _loginSession.UserName + "，签名印在检查医生处";
            }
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

        private bool HasExamInfoValue(ExamInfoField key)
        {
            return _data.GetExamInfo(key).Length > 0;
        }

        // 保存: the 检查信息 values into the test's _bsp (TestManager.SaveExamInfo), so the form
        // and the main window show them whenever the test is opened again.
        private void BtnSaveExamInfo_Click(object sender, EventArgs e)
        {
            if (testManager == null) return;
            var values = new Dictionary<string, string>();
            foreach (ReportField field in _examInfoFields)
            {
                if (!field.IsCalculated)
                {
                    values[field.Key.ToString()] = _data.GetExamInfo(field.Key);
                }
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
                if (!field.IsCalculated && saved.TryGetValue(field.Key.ToString(), out string value) && value.Trim().Length > 0)
                {
                    SetExamInfoValue(field.Key, value);
                }
            }
            _log.Info("Print form filled with the exam information saved for this test");
        }

        // After a saved report was imported: its values into the boxes.
        private void ShowExamInfo()
        {
            foreach (ReportField field in _examInfoFields)
            {
                SetExamInfoValue(field.Key, _data.GetExamInfo(field.Key));
            }
        }

        // A new report: what the test itself knows, before ENS adds the rest.
        private void FillExamInfoFromTest()
        {
            // The short id the hospital uses, not Edan's whole four-part string.
            SetExamInfoValue(ExamInfoField.PatientId, testManager.ShortPatientId);

            AnalysisTestInfo test = testManager.AnalysisTestInfo;
            if (test == null) return;
            if (test.StartTime != DateTime.MinValue)
            {
                SetExamInfoValue(ExamInfoField.ExamTime, test.StartTime.ToString("yyyy-MM-dd"));
            }
            // 运动方案: the recording's own protocol first (Schiller, GE, ...). An Edan recording
            // carries none, so the field waits for ENS (stress_project_name) and falls back to
            // the PROTOCOL setting when ENS has none (FillProtocolFromSetting).
            SetExamInfoValue(ExamInfoField.Protocol, testManager.RecordingProtocol);
        }

        // The last step for 运动方案, after ENS answered or gave up: the PROTOCOL setting.
        private void FillProtocolFromSetting()
        {
            FillIfEmpty(ExamInfoField.Protocol, BSPAppSettings.PROTOCOL_NAME);
        }

        private void UpdateBmi()
        {
            if (!_examInfoBoxes.TryGetValue(ExamInfoField.Bmi, out var box)) return;
            float.TryParse(txtHeight.Text.Trim(), out var heightCm);
            float.TryParse(txtWeight.Text.Trim(), out var weightKg);
            // The same formula the exporter prints with.
            string bmi = heightCm > 0 && weightKg > 0
                ? Math.Round(weightKg / Math.Pow(heightCm / 100.0, 2), 2).ToString(CultureInfo.InvariantCulture)
                : string.Empty;
            SetTextSilently(box, bmi);
        }

        // ---------------------------------------------------------------- ENS -------------

        // The ENS exam of the loaded test as the main window loaded it when it opened the test
        // (TestManager.StartEnsLookup); the plugin reads nothing from ENS itself. The task
        // never faults.
        private Task<EnsExamRecord> GetMainWindowEnsExam()
        {
            return testManager.GetLoadedEnsExam();
        }

        // Dialog: fills the form at once from what the main window loaded. Only when the main
        // window is still reading this test - the dialog opened right after the test - does
        // the form wait for that same answer, with 打印 / 保存PDF disabled meanwhile.
        private async void BeginApplyEnsExam()
        {
            Task<EnsExamRecord> loaded = GetMainWindowEnsExam();
            if (loaded.IsCompleted)
            {
                ApplyEnsExam(loaded.Result);
                return;
            }
            _ensLoading = true;
            UpdatePrintButtonState();
            lblEnsStatus.Text = "正在读取检查数据…";
            try
            {
                Task finished = await Task.WhenAny(loaded, Task.Delay(TimeSpan.FromSeconds(ENS_WAIT_SECONDS)));
                if (IsDisposed) return;
                if (finished == loaded)
                {
                    ApplyEnsExam(loaded.Result);
                }
                else
                {
                    _log.Warn("The main window's ENS lookup did not answer within " + ENS_WAIT_SECONDS + " s; the form keeps its own values");
                    lblEnsStatus.Text = "未取得检查数据，相关项目请手动填写。";
                    FillProtocolFromSetting();
                    PublishExamInfo();
                }
            }
            catch (Exception ex)
            {
                _log.Error("Applying the ENS exam to the print form failed", ex);
                if (!IsDisposed) lblEnsStatus.Text = "读取检查数据出错，相关项目请手动填写。";
            }
            finally
            {
                if (!IsDisposed)
                {
                    _ensLoading = false;
                    UpdatePrintButtonState();
                }
            }
        }

        // Headless paths (AutoPrint, ExportReport): the main window's lookup, waited for on the
        // calling thread when it has not answered yet.
        private EnsExamRecord WaitForEnsExam()
        {
            Task<EnsExamRecord> loaded = GetMainWindowEnsExam();
            if (loaded.Wait(TimeSpan.FromSeconds(ENS_WAIT_SECONDS)))
            {
                return loaded.Result;
            }
            _log.Warn("The main window's ENS lookup did not answer within " + ENS_WAIT_SECONDS + " s; the report keeps its own values");
            return new EnsExamRecord();
        }

        /// <summary>
        /// Hands the form's exam information - ENS values plus the operator's edits - to the
        /// analyzer, which shows it in the main window and on the printout.
        /// </summary>
        private void PublishExamInfo()
        {
            if (testManager == null) return;   // the form never loaded a test
            testManager.SetExamInfo(new HyperQAnalysis.ExamInfo
            {
                HospitalName = _data.GetExamInfo(ExamInfoField.HospitalName),
                Department = _data.GetExamInfo(ExamInfoField.Department),
                OutpatientNo = _data.GetExamInfo(ExamInfoField.OutpatientNo),
                InpatientNo = _data.GetExamInfo(ExamInfoField.InpatientNo),
                BedNo = _data.GetExamInfo(ExamInfoField.BedNo),
                Protocol = _data.GetExamInfo(ExamInfoField.Protocol)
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

        /// <summary>
        /// Fills every still-empty field the ENS exam has a value for: the exam information,
        /// the patient values the recording lacked, the stress values the analysis could not
        /// give, and - for a new report - the ST remark from Edan's ST results.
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
                FillProtocolFromSetting();
                PublishExamInfo();
                return;
            }

            FillIfEmpty(ExamInfoField.Department, exam.Department);
            FillIfEmpty(ExamInfoField.OutpatientNo, exam.OutpatientNo);
            FillIfEmpty(ExamInfoField.InpatientNo, exam.InpatientNo);
            FillIfEmpty(ExamInfoField.BedNo, exam.BedNo);
            FillIfEmpty(ExamInfoField.Protocol, exam.StressProtocol);
            FillIfEmpty(ExamInfoField.Doctor, exam.Doctor);
            if (exam.ExamTime.HasValue)
            {
                FillIfEmpty(ExamInfoField.ExamTime, exam.ExamTime.Value.ToString("yyyy-MM-dd"));
            }

            // Patient values the recording did not have. Set through Text, so the model and
            // the derived values (target heart rate, BMI) follow.
            if (_data.Age <= 0 && exam.AgeYears > 0) txtAge.Text = exam.AgeYears.ToString();
            if (_data.Height <= 0 && exam.Height > 0) txtHeight.Text = exam.Height.ToString();
            if (_data.Weight <= 0 && exam.Weight > 0) txtWeight.Text = exam.Weight.ToString();

            // Stress values the analysis could not produce: Edan's own.
            if (_data.RestingHeartRate <= 0 && int.TryParse(exam.RestingHr, out var restingHr) && restingHr > 0)
                txtRestingHeartRate.Text = restingHr.ToString();
            if (_data.MaxHeartRate <= 0 && int.TryParse(exam.MaxHr, out var maxHr) && maxHr > 0)
            {
                txtMaxHeartRate.Text = maxHr.ToString();
                RecalcTargetHeartRate();
            }
            if (_data.ExerciseDuration <= 0 && int.TryParse(exam.StressExerciseTime, out var exerciseSec) && exerciseSec > 0)
            {
                _data.ExerciseDuration = exerciseSec;
                SetTextSilently(txtExerciseDuration, FormatExerciseDuration(exerciseSec));
            }

            // 用药 is prefilled but not chosen: 是 / 否 stays the operator's decision.
            if (txtMedName.Text.Trim().Length == 0 && exam.MedicineHistory.Length > 0)
                SetTextSilently(txtMedName, exam.MedicineHistory);

            // A new report gets Edan's ST results as the ST remark; a saved report keeps its own.
            string stRemark = BuildStRemark(exam);
            // An ST result already chosen stays as its first line (SetStResult).
            if (!_loadedFromReport && stRemark.Length > 0)
            {
                string chosenStResult = CheckedStResult();
                txtSTAnalysisRemark.Text = (chosenStResult != null) ? ReplaceLine(stRemark, StResultLinePattern, chosenStResult) : stRemark;
            }

            // A copy cached in the _bsp stands in when the database gave no answer.
            lblEnsStatus.Text = "已匹配检查 " + exam.ExamId + "（" + DescribeMatch(exam.MatchedBy)
                + (exam.CachedAt.HasValue ? "，本地缓存 " + exam.CachedAt.Value.ToString("yyyy-MM-dd HH:mm") : string.Empty) + "）";
            _log.Info("Print form filled from " + exam);
            FillProtocolFromSetting();
            PublishExamInfo();
        }

        private void FillIfEmpty(ExamInfoField key, string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && !HasExamInfoValue(key))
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
                default:
                    return match.ToString();
            }
        }

        // "运动心电图相关数据：最高ST段 1.60（02:15）；…；终止原因：达到目标心率。" from the values
        // Edan stored; empty when it stored none.
        private static string BuildStRemark(EnsExamRecord exam)
        {
            List<string> parts = new List<string>();
            AddStPart(parts, "最高ST段", exam.StMax, exam.StMaxTime);
            AddStPart(parts, "最低ST段", exam.StMin, exam.StMinTime);
            AddStPart(parts, "ST段改变", exam.StChange, exam.StChangeTime);
            if (exam.MaxMets.Length > 0) parts.Add("最大代谢当量 " + exam.MaxMets + " METs");
            if (exam.DukeScore.Length > 0) parts.Add("Duke评分 " + exam.DukeScore);
            if (exam.StopReason.Length > 0) parts.Add("终止原因：" + exam.StopReason);
            return parts.Count == 0 ? string.Empty : "运动心电图相关数据：" + string.Join("；", parts) + "。";
        }

        private static void AddStPart(List<string> parts, string caption, string value, string time)
        {
            if (value.Length == 0) return;
            parts.Add(caption + " " + value + (time.Length > 0 ? "（" + time + "）" : string.Empty));
        }
    }
}
