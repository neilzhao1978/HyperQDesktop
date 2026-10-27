using HyperQAnalysisRest.Ens;
using Persistence.DataObj;
using System;
using System.Collections.Generic;
using System.Drawing;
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
        private const int EXAM_INFO_PANEL_WIDTH = 270;
        private const int EXAM_INFO_ROW_HEIGHT = 30;

        // Longest the form waits for the ENS lookup; the lookup's own connect and command
        // timeouts (5 s / 10 s) normally end it sooner when the server is unreachable.
        private const int ENS_WAIT_SECONDS = 15;

        private IRestReportFactory _reportFactory;
        private RestReportTemplate _reportTemplate;
        private IReadOnlyList<ReportField> _examInfoFields = new List<ReportField>();
        private readonly Dictionary<ExamInfoField, TextBox> _examInfoBoxes = new Dictionary<ExamInfoField, TextBox>();
        private GroupBox grpExamInfo;
        private Label lblEnsStatus;

        // True while the dialog waits for the ENS lookup; printing is held back meanwhile.
        private bool _ensLoading;

        private void InitReportFormat()
        {
            _reportFactory = RestReportFactories.FromSettings();
            _reportTemplate = _reportFactory.CreateLayout();
            _examInfoFields = _reportFactory.CreateExamInfoFields(_reportTemplate);
            BuildExamInfoPanel();
            // Edits made on the form reach the main window even without printing.
            this.FormClosed += (s, e) => PublishExamInfo();
        }

        // One caption + box per field, in a group to the right of the existing form.
        private void BuildExamInfoPanel()
        {
            grpExamInfo = new GroupBox
            {
                Text = "检查信息",
                Location = new Point(this.ClientSize.Width - 5, 10),
                Size = new Size(EXAM_INFO_PANEL_WIDTH - 15, 75 + _examInfoFields.Count * EXAM_INFO_ROW_HEIGHT)
            };
            int y = 25;
            foreach (ReportField field in _examInfoFields)
            {
                Label caption = new Label
                {
                    Text = field.Caption + ":",
                    Location = new Point(10, y + 3),
                    Size = new Size(80, 20)
                };
                TextBox box = new TextBox
                {
                    Location = new Point(92, y),
                    Size = new Size(150, 20),
                    Tag = field.Key
                };
                box.TextChanged += ExamInfoBox_TextChanged;
                _examInfoBoxes[field.Key] = box;
                grpExamInfo.Controls.Add(caption);
                grpExamInfo.Controls.Add(box);
                y += EXAM_INFO_ROW_HEIGHT;
            }
            lblEnsStatus = new Label
            {
                Location = new Point(10, y + 5),
                Size = new Size(EXAM_INFO_PANEL_WIDTH - 35, 36),
                ForeColor = SystemColors.GrayText
            };
            grpExamInfo.Controls.Add(lblEnsStatus);
            this.Width += EXAM_INFO_PANEL_WIDTH;
            this.Controls.Add(grpExamInfo);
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
            lblEnsStatus.Text = "主界面正在读取ENS数据…";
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
                    lblEnsStatus.Text = "主界面未取得ENS数据，相关项目请手动填写。";
                    PublishExamInfo();
                }
            }
            catch (Exception ex)
            {
                _log.Error("Applying the ENS exam to the print form failed", ex);
                if (!IsDisposed) lblEnsStatus.Text = "读取ENS数据库出错，相关项目请手动填写。";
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
                lblEnsStatus.Text = "ENS数据库中未找到本次检查，相关项目请手动填写。";
                _log.Info("No ENS exam for this test; the exam information stays as it is");
                PublishExamInfo();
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
            lblEnsStatus.Text = "已匹配ENS检查 " + exam.ExamId + "（" + DescribeMatch(exam.MatchedBy)
                + (exam.CachedAt.HasValue ? "，本地缓存 " + exam.CachedAt.Value.ToString("yyyy-MM-dd HH:mm") : string.Empty) + "）";
            _log.Info("Print form filled from " + exam);
            PublishExamInfo();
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
        private void PrepareHostPage()
        {
            PublishExamInfo();
            _hostPrintForm?.RefreshExamInfo();
        }
    }
}
