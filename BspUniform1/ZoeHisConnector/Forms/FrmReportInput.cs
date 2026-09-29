using System.Diagnostics;
using ZoeHisConnector.Interop;
using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Models;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace ZoeHisConnector.Forms
{
    /// <summary>
    /// 发送心电报告：字段与说明书 v2.4「SendEcgReport」入参一一对应。
    /// 报告文件（reportPdfurl）的选择 / 合并 / 预览 / 自动匹配逻辑沿用原东昇版。
    /// </summary>
    public partial class FrmReportInput : Form
    {
        private readonly string _reportPhysicalPath = string.Empty;
        private readonly InterfaceConfig _config = new();
        private readonly ExamReport _draft = new();

        public ExamReport Result { get; private set; } = new();

        public FrmReportInput()
        {
            InitializeComponent();
            BuildLayout();
            WireNullableTimes();
            LoadDraft();
        }

        public FrmReportInput(ExamReport draft, InterfaceConfig config)
        {
            _draft = draft;
            _config = config;
            _reportPhysicalPath = config.ReportPhysicalPath;
            InitializeComponent();
            BuildLayout();
            WireNullableTimes();
            LoadDraft();
        }

        // ---------- 行布局（设计器不能解析辅助方法，所以不放在 InitializeComponent 里） ----------

        /// <summary>按说明书 SendEcgReport 的字段顺序把控件排进三个页签。</summary>
        private void BuildLayout()
        {
            // 设计器保存时会给空面板补一个占位 RowStyle / RowCount，先清掉再按行添加。
            ResetRows(panelPatient);
            ResetRows(panelExam);
            ResetRows(panelResult);

            AddRow(panelPatient, "patientId 病人ID：", txtPatientId);
            AddRow(panelPatient, "visitNo 就诊号：", txtVisitNo);
            AddRow(panelPatient, "visitType 就诊类型：", Narrow(cboVisitType));
            AddRow(panelPatient, "emergencyFlag 急诊标志：", Narrow(cboEmergencyFlag));
            AddRow(panelPatient, "patientName 姓名：", txtPatientName);
            AddRow(panelPatient, "patientSex 性别：", Narrow(cboPatientSex));
            AddRow(panelPatient, "patientBirthDay 出生日期：", NullableTime(dtpBirthday, chkBirthdayNull));
            AddRow(panelPatient, "patientAge 年龄：", txtPatientAge);
            AddRow(panelPatient, "bedNo 床号：", txtBedNo);
            AddRow(panelPatient, "diagnoseCode 诊断代码：", txtDiagnoseCode);
            AddRow(panelPatient, "diagnoseName 诊断名称：", txtDiagnoseName);
            AddRow(panelPatient, "medicalHistory 病史：", txtMedicalHistory, 64);
            AddRow(panelPatient, "applyNos 申请单号：", txtApplyNos);
            AddRow(panelPatient, "applyOperator 申请人：", txtApplyOperator);
            AddRow(panelPatient, "applyDeptCode 申请科室代码：", txtApplyDeptCode);
            AddRow(panelPatient, "applyDeptName 申请科室名称：", txtApplyDeptName);
            AddRow(panelPatient, "applyTime 申请时间：", NullableTime(dtpApplyTime, chkApplyTimeNull));
            FinishPanel(panelPatient);

            AddRow(panelExam, "reportNo 报告单号：", txtReportNo);
            AddRow(panelExam, "reportTitle 报告标题：", txtReportTitle);
            AddRow(panelExam, "subjectClass 检查类别：", txtSubjectClass);
            AddRow(panelExam, "itemCode 检查项目代码：", txtItemCode);
            AddRow(panelExam, "itemName 检查项目名称：", txtItemName);
            AddRow(panelExam, "examMethod 检查方法：", txtExamMethod);
            AddRow(panelExam, "examPart 检查部位：", txtExamPart);
            AddRow(panelExam, "examPartDesc 检查部位描述：", txtExamPartDesc);
            AddRow(panelExam, "examPurpose 检查目的：", txtExamPurpose);
            AddRow(panelExam, "examDevice 检查设备：", txtExamDevice);
            AddRow(panelExam, "examDeviceName 检查设备名称：", txtExamDeviceName);
            AddRow(panelExam, "registerTime 登记时间：", NullableTime(dtpRegisterTime, chkRegisterTimeNull));
            AddRow(panelExam, "registerOperator 登记人：", txtRegisterOperator);
            AddRow(panelExam, "examTime 检查时间：", NullableTime(dtpExamTime, chkExamTimeNull));
            AddRow(panelExam, "examDept 检查科室：", txtExamDept);
            AddRow(panelExam, "examOperator 检查人：", txtExamOperator);
            AddRow(panelExam, "reportTime 报告时间：", NullableTime(dtpReportTime, chkReportTimeNull));
            AddRow(panelExam, "reportOperator 报告人：", txtReportOperator);
            AddRow(panelExam, "auditTime 审核时间：", NullableTime(dtpAuditTime, chkAuditTimeNull));
            AddRow(panelExam, "auditOperator 审核人：", txtAuditOperator);
            AddRow(panelExam, "printTime 打印时间：", NullableTime(dtpPrintTime, chkPrintTimeNull));
            AddRow(panelExam, "printOperator 打印人员：", txtPrintOperator);
            FinishPanel(panelExam);

            AddRow(panelResult, "visitStateDesc 病情描述：", txtVisitStateDesc, 56);
            AddRow(panelResult, "examImgDesc 影像描述：", txtExamImgDesc, 72);
            AddRow(panelResult, "examResult 检查结果：", txtExamResult, 72);
            AddRow(panelResult, "abnormalFlag 异常标志：", Narrow(cboAbnormalFlag));
            AddRow(panelResult, "remark 备注：", txtRemark, 56);
            AddRow(panelResult, "reportPdfurl 报告文件：", grpReportUrl, 92);
            FinishPanel(panelResult);
        }

        private static Control Narrow(ComboBox combo)
        {
            combo.Dock = DockStyle.Left;
            combo.Width = 160;
            return combo;
        }

        /// <summary>「日期控件 + 空」一行。</summary>
        private static FlowLayoutPanel NullableTime(DateTimePicker picker, CheckBox nullCheck)
        {
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), WrapContents = false };
            picker.Width = 170;
            picker.Margin = new Padding(3, 2, 0, 0);
            nullCheck.Margin = new Padding(8, 4, 0, 0);
            panel.Controls.Add(picker);
            panel.Controls.Add(nullCheck);
            return panel;
        }

        private static void ResetRows(TableLayoutPanel panel)
        {
            panel.SuspendLayout();
            panel.Controls.Clear();
            panel.RowStyles.Clear();
            panel.RowCount = 0;
        }

        /// <summary>在两列表格末尾加一行：左边标签，右边控件。</summary>
        private static void AddRow(TableLayoutPanel panel, string label, Control control, int height = 30)
        {
            var row = panel.RowCount;
            panel.RowCount = row + 1;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            panel.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = label,
                TextAlign = height > 40 ? ContentAlignment.TopRight : ContentAlignment.MiddleRight,
                Padding = new Padding(0, height > 40 ? 6 : 0, 0, 0)
            }, 0, row);

            if (control.Dock == DockStyle.None)
                control.Dock = DockStyle.Fill;
            if (control.Margin == new Padding(3))
                control.Margin = new Padding(3, 4, 3, 3);
            panel.Controls.Add(control, 1, row);
        }

        /// <summary>末尾补一个吸收剩余高度的行，否则最后一行会被 TableLayoutPanel 拉高。</summary>
        private static void FinishPanel(TableLayoutPanel panel)
        {
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.ResumeLayout(true);
        }

        private void WireNullableTimes()
        {
            var pairs = new (DateTimePicker Picker, CheckBox Null)[]
            {
                (dtpBirthday, chkBirthdayNull),
                (dtpApplyTime, chkApplyTimeNull),
                (dtpRegisterTime, chkRegisterTimeNull),
                (dtpExamTime, chkExamTimeNull),
                (dtpReportTime, chkReportTimeNull),
                (dtpAuditTime, chkAuditTimeNull),
                (dtpPrintTime, chkPrintTimeNull)
            };

            foreach (var (picker, nullCheck) in pairs)
                nullCheck.CheckedChanged += (_, _) => picker.Enabled = !nullCheck.Checked;
        }

        // ---------- 草稿 → 界面 ----------

        private void LoadDraft()
        {
            var r = _draft;

            txtPatientId.Text = r.PatientId;
            txtVisitNo.Text = r.VisitNo;
            SelectCode(cboVisitType, r.VisitType);
            SelectCode(cboEmergencyFlag, r.EmergencyFlag);
            txtPatientName.Text = r.PatientName;
            SelectCode(cboPatientSex, r.PatientSex);
            SetTime(dtpBirthday, chkBirthdayNull, r.PatientBirthDay);
            txtPatientAge.Text = r.PatientAge;
            txtBedNo.Text = r.BedNo;
            txtDiagnoseCode.Text = r.DiagnoseCode;
            txtDiagnoseName.Text = r.DiagnoseName;
            txtMedicalHistory.Text = r.MedicalHistory;
            txtApplyNos.Text = string.Join(";", r.ApplyNos);
            txtApplyOperator.Text = r.ApplyOperator;
            txtApplyDeptCode.Text = r.ApplyDeptCode;
            txtApplyDeptName.Text = r.ApplyDeptName;
            SetTime(dtpApplyTime, chkApplyTimeNull, r.ApplyTime);

            txtReportNo.Text = r.ReportNo;
            txtReportTitle.Text = r.ReportTitle;
            txtSubjectClass.Text = r.SubjectClass;
            txtItemCode.Text = r.ItemCode;
            txtItemName.Text = r.ItemName;
            txtExamMethod.Text = r.ExamMethod;
            txtExamPart.Text = r.ExamPart;
            txtExamPartDesc.Text = r.ExamPartDesc;
            txtExamPurpose.Text = r.ExamPurpose;
            txtExamDevice.Text = r.ExamDevice;
            txtExamDeviceName.Text = r.ExamDeviceName;
            SetTime(dtpRegisterTime, chkRegisterTimeNull, r.RegisterTime);
            txtRegisterOperator.Text = r.RegisterOperator;
            SetTime(dtpExamTime, chkExamTimeNull, r.ExamTime);
            txtExamDept.Text = r.ExamDept;
            txtExamOperator.Text = r.ExamOperator;
            SetTime(dtpReportTime, chkReportTimeNull, r.ReportTime);
            txtReportOperator.Text = r.ReportOperator;
            SetTime(dtpAuditTime, chkAuditTimeNull, r.AuditTime);
            txtAuditOperator.Text = r.AuditOperator;
            SetTime(dtpPrintTime, chkPrintTimeNull, r.PrintTime);
            txtPrintOperator.Text = r.PrintOperator;

            txtVisitStateDesc.Text = r.VisitStateDesc;
            txtExamImgDesc.Text = r.ExamImgDesc;
            txtExamResult.Text = r.ExamResult;
            SelectCode(cboAbnormalFlag, r.AbnormalFlag);
            txtRemark.Text = r.Remark;
            txtReportUrl.Text = r.ReportPdfUrl;

            UpdateMergeReportFilesButton();
        }

        // ---------- 界面 → ExamReport ----------

        private ExamReport BuildResult()
        {
            var r = _draft;   // 保留草稿里界面没有的部分（parmDetails / images）

            r.PatientId = txtPatientId.Text.Trim();
            r.VisitNo = txtVisitNo.Text.Trim();
            r.VisitType = CodeOf(cboVisitType);
            r.EmergencyFlag = CodeOf(cboEmergencyFlag);
            r.PatientName = txtPatientName.Text.Trim();
            r.PatientSex = CodeOf(cboPatientSex);
            r.PatientBirthDay = GetTime(dtpBirthday, chkBirthdayNull)?.Date;
            r.PatientAge = txtPatientAge.Text.Trim();
            r.BedNo = txtBedNo.Text.Trim();
            r.DiagnoseCode = txtDiagnoseCode.Text.Trim();
            r.DiagnoseName = txtDiagnoseName.Text.Trim();
            r.MedicalHistory = txtMedicalHistory.Text.Trim();
            r.ApplyNos = txtApplyNos.Text
                .Split(new[] { ';', '；', ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(n => n.Trim())
                .Where(n => n.Length > 0)
                .ToList();
            r.ApplyOperator = txtApplyOperator.Text.Trim();
            r.ApplyDeptCode = txtApplyDeptCode.Text.Trim();
            r.ApplyDeptName = txtApplyDeptName.Text.Trim();
            r.ApplyTime = GetTime(dtpApplyTime, chkApplyTimeNull);

            r.ReportNo = txtReportNo.Text.Trim();
            r.ReportTitle = txtReportTitle.Text.Trim();
            r.SubjectClass = txtSubjectClass.Text.Trim();
            r.ItemCode = txtItemCode.Text.Trim();
            r.ItemName = txtItemName.Text.Trim();
            r.ExamMethod = txtExamMethod.Text.Trim();
            r.ExamPart = txtExamPart.Text.Trim();
            r.ExamPartDesc = txtExamPartDesc.Text.Trim();
            r.ExamPurpose = txtExamPurpose.Text.Trim();
            r.ExamDevice = txtExamDevice.Text.Trim();
            r.ExamDeviceName = txtExamDeviceName.Text.Trim();
            r.RegisterTime = GetTime(dtpRegisterTime, chkRegisterTimeNull);
            r.RegisterOperator = txtRegisterOperator.Text.Trim();
            r.ExamTime = GetTime(dtpExamTime, chkExamTimeNull);
            r.ExamDept = txtExamDept.Text.Trim();
            r.ExamOperator = txtExamOperator.Text.Trim();
            r.ReportTime = GetTime(dtpReportTime, chkReportTimeNull);
            r.ReportOperator = txtReportOperator.Text.Trim();
            r.AuditTime = GetTime(dtpAuditTime, chkAuditTimeNull);
            r.AuditOperator = txtAuditOperator.Text.Trim();
            r.PrintTime = GetTime(dtpPrintTime, chkPrintTimeNull);
            r.PrintOperator = txtPrintOperator.Text.Trim();

            r.VisitStateDesc = txtVisitStateDesc.Text.Trim();
            r.ExamImgDesc = txtExamImgDesc.Text.Trim();
            r.ExamResult = txtExamResult.Text.Trim();
            r.AbnormalFlag = CodeOf(cboAbnormalFlag);
            r.Remark = txtRemark.Text.Trim();
            r.ReportPdfUrl = txtReportUrl.Text.Trim();

            return r;
        }

        // ---------- 下拉框 / 时间辅助 ----------

        /// <summary>下拉项形如「0 - 男」，按前面的代码选中；找不到选第一项。</summary>
        private static void SelectCode(ComboBox combo, string? code)
        {
            var wanted = (code ?? string.Empty).Trim();
            for (var i = 0; i < combo.Items.Count; i++)
            {
                if (CodeOfItem(combo.Items[i]) == wanted)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
        }

        private static string CodeOf(ComboBox combo) =>
            combo.SelectedItem is null ? string.Empty : CodeOfItem(combo.SelectedItem);

        private static string CodeOfItem(object item)
        {
            var text = item.ToString() ?? string.Empty;
            var idx = text.IndexOf(" - ", StringComparison.Ordinal);
            return idx < 0 ? text.Trim() : text.Substring(0, idx).Trim();
        }

        private static void SetTime(DateTimePicker picker, CheckBox nullCheck, DateTime? value)
        {
            nullCheck.Checked = !value.HasValue;
            picker.Enabled = value.HasValue;
            if (value.HasValue)
                picker.Value = value.Value;
        }

        private static DateTime? GetTime(DateTimePicker picker, CheckBox nullCheck) =>
            nullCheck.Checked ? null : picker.Value;

        private DateTime GetEffectiveExamTime() =>
            GetTime(dtpExamTime, chkExamTimeNull) ?? DateTime.Now;

        // ---------- 按钮 ----------

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReportUrl.Text))
            {
                MessageBox.Show("reportPdfurl 报告文件不能为空。", "提示");
                tabControl.SelectedTab = tabResult;
                return;
            }

            if (!TryAcceptReportFiles(txtReportUrl.Text.Trim(), out var acceptedReportUrl))
            {
                return;
            }

            txtReportUrl.Text = acceptedReportUrl;
            Result = BuildResult();

            if (string.IsNullOrWhiteSpace(Result.VisitNo) ||
                Result.ApplyNos.Count == 0 ||
                string.IsNullOrWhiteSpace(Result.PatientName))
            {
                MessageBox.Show("就诊号、申请单号和姓名不能为空。", "提示");
                tabControl.SelectedTab = tabPatient;
                return;
            }

            if (string.IsNullOrWhiteSpace(Result.ReportNo))
            {
                MessageBox.Show("报告单号不能为空。", "提示");
                tabControl.SelectedTab = tabExam;
                return;
            }

            if (string.IsNullOrWhiteSpace(Result.ExamResult))
            {
                MessageBox.Show("检查结果不能为空。", "提示");
                tabControl.SelectedTab = tabResult;
                return;
            }

            if (string.IsNullOrWhiteSpace(Result.AbnormalFlag))
            {
                MessageBox.Show("请选择异常标志（0 正常 / 1 异常）。", "提示");
                tabControl.SelectedTab = tabResult;
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSelectReportFile_Click(object? sender, EventArgs e)
        {
            var reportDirectory = Environment.ExpandEnvironmentVariables(_reportPhysicalPath.Trim());
            if (string.IsNullOrWhiteSpace(reportDirectory) || !Directory.Exists(reportDirectory))
            {
                MessageBox.Show("报告物理目录不存在，请先在接口配置中正确配置。", "提示");
                return;
            }

            using var dialog = new OpenFileDialog
            {
                InitialDirectory = reportDirectory,
                Filter = "PDF文件|*.pdf",
                CheckFileExists = true,
                Multiselect = true,
                Title = "选择报告文件"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var acceptedReportUrls = new List<string>();
                foreach (var fileName in dialog.FileNames)
                {
                    if (!TryAcceptReportFile(fileName, out _, out var acceptedReportUrl))
                    {
                        return;
                    }

                    acceptedReportUrls.Add(acceptedReportUrl);
                }

                if (acceptedReportUrls.Count > 0)
                {
                    txtReportUrl.Text = string.Join(";", acceptedReportUrls);
                    UpdateMergeReportFilesButton();
                }
            }
        }

        private void btnMergeReportFiles_Click(object? sender, EventArgs e)
        {
            var reportFiles = GetReportFileItems(txtReportUrl.Text).ToList();
            if (reportFiles.Count <= 1)
            {
                UpdateMergeReportFilesButton();
                return;
            }

            var reportDirectory = Environment.ExpandEnvironmentVariables(_reportPhysicalPath.Trim());
            if (string.IsNullOrWhiteSpace(reportDirectory) || !Directory.Exists(reportDirectory))
            {
                MessageBox.Show("报告物理目录不存在，请先在接口配置中正确配置。", "提示");
                return;
            }

            try
            {
                var fullReportDirectory = Path.GetFullPath(reportDirectory);
                var localFiles = reportFiles.Select(file => ResolveReportFileToLocalPath(file, fullReportDirectory)).ToList();
                var mergedFile = CreateMergedReportFile(localFiles, fullReportDirectory);
                txtReportUrl.Text = ConvertReportFileToUrl(mergedFile, fullReportDirectory);
                lblAutoMatchWarning.Text = string.Empty;
                UpdateMergeReportFilesButton();
                MessageBox.Show("报告文件合并完成。", "提示");
            }
            catch (Exception ex)
            {
                MessageBox.Show("合并报告文件失败：" + ex.Message, "错误");
            }
        }

        private void txtReportUrl_TextChanged(object? sender, EventArgs e)
        {
            UpdateMergeReportFilesButton();
        }

        private void UpdateMergeReportFilesButton()
        {
            var hasMultipleReportFiles = HasMultipleReportFiles(txtReportUrl.Text);
            btnMergeReportFiles.Enabled = hasMultipleReportFiles;
            if (hasMultipleReportFiles)
            {
                lblAutoMatchWarning.Text = "发送报告前，建议合并。";
            }
            else if (lblAutoMatchWarning.Text == "发送报告前，建议合并。")
            {
                lblAutoMatchWarning.Text = string.Empty;
            }
        }

        private void btnPreviewReportFile_Click(object? sender, EventArgs e)
        {
            var reportFile = GetReportFileItems(txtReportUrl.Text).FirstOrDefault() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(reportFile))
            {
                MessageBox.Show("请先选择报告文件。", "提示");
                return;
            }

            try
            {
                var previewUrl = GetReportPreviewUrl(reportFile);
                Process.Start(new ProcessStartInfo
                {
                    FileName = previewUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("预览报告文件失败：" + ex.Message, "错误");
            }
        }

        private void btnAutoMatchReportFile_Click(object? sender, EventArgs e)
        {
            lblAutoMatchWarning.Text = string.Empty;

            var reportDirectory = Environment.ExpandEnvironmentVariables(_reportPhysicalPath.Trim());
            if (string.IsNullOrWhiteSpace(reportDirectory) || !Directory.Exists(reportDirectory))
            {
                MessageBox.Show("报告物理目录不存在，请先在接口配置中正确配置。", "提示");
                return;
            }

            var patientName = txtPatientName.Text.Trim();
            var physicalExamNo = txtVisitNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(patientName))
            {
                MessageBox.Show("姓名为空，无法自动匹配报告文件。", "提示");
                return;
            }

            if (FindExactReportFile(reportDirectory, patientName, physicalExamNo) is { Length: > 0 } matchedFile)
            {
                SetMatchedReportFile(matchedFile, reportDirectory, string.Empty);
                return;
            }

            if (FindNameAndTimeReportFile(reportDirectory, patientName, GetEffectiveExamTime()) is { Length: > 0 } fuzzyMatchedFile)
            {
                SetMatchedReportFile(fuzzyMatchedFile, reportDirectory, "仅按姓名和时间匹配");
            }
        }

        private static string? FindExactReportFile(string reportDirectory, string patientName, string physicalExamNo)
        {
            if (string.IsNullOrWhiteSpace(physicalExamNo))
            {
                return null;
            }

            return Directory.EnumerateFiles(reportDirectory, "*.pdf", SearchOption.AllDirectories)
                .Where(file => IsExactReportFileName(Path.GetFileNameWithoutExtension(file), patientName, physicalExamNo))
                .OrderByDescending(File.GetCreationTime)
                .FirstOrDefault();
        }

        private static bool IsExactReportFileName(string fileNameWithoutExtension, string patientName, string physicalExamNo)
        {
            var parts = fileNameWithoutExtension.Split('_');
            return parts.Length >= 3 &&
                   string.Equals(parts[0], patientName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(parts[1], physicalExamNo, StringComparison.OrdinalIgnoreCase);
        }

        private static string? FindNameAndTimeReportFile(string reportDirectory, string patientName, DateTime examTime)
        {
            return Directory.EnumerateFiles(reportDirectory, "*.pdf", SearchOption.AllDirectories)
                .Where(file => IsPatientNameMatched(Path.GetFileNameWithoutExtension(file), patientName))
                .Where(file => Math.Abs((File.GetCreationTime(file) - examTime).TotalDays) <= 3)
                .OrderBy(file => Math.Abs((File.GetCreationTime(file) - examTime).Ticks))
                .FirstOrDefault();
        }

        private static bool IsPatientNameMatched(string fileNameWithoutExtension, string patientName)
        {
            var firstPart = fileNameWithoutExtension.Split('_').FirstOrDefault() ?? string.Empty;
            return string.Equals(firstPart, patientName, StringComparison.OrdinalIgnoreCase);
        }

        private void SetMatchedReportFile(string reportFile, string reportDirectory, string warningText)
        {
            txtReportUrl.Text = ConvertReportFileToUrl(reportFile, Path.GetFullPath(reportDirectory));
            lblAutoMatchWarning.Text = warningText;
        }

        private bool TryAcceptReportFile(string selectedFile, out string acceptedReportFile, out string acceptedReportUrl)
        {
            acceptedReportFile = string.Empty;
            acceptedReportUrl = string.Empty;

            if (Uri.TryCreate(selectedFile, UriKind.Absolute, out var selectedUri) &&
                (selectedUri.Scheme == Uri.UriSchemeHttp || selectedUri.Scheme == Uri.UriSchemeHttps))
            {
                acceptedReportUrl = selectedFile.Trim();
                return true;
            }

            var reportDirectory = Environment.ExpandEnvironmentVariables(_reportPhysicalPath.Trim());
            if (string.IsNullOrWhiteSpace(reportDirectory) || !Directory.Exists(reportDirectory))
            {
                MessageBox.Show("报告物理目录不存在，请先在接口配置中正确配置。", "提示");
                return false;
            }

            string fullSelectedFile;
            string fullReportDirectory;
            try
            {
                fullSelectedFile = Path.GetFullPath(Environment.ExpandEnvironmentVariables(selectedFile));
                fullReportDirectory = Path.GetFullPath(reportDirectory);
            }
            catch (Exception ex)
            {
                MessageBox.Show("报告文件路径无效：" + ex.Message, "提示");
                return false;
            }

            if (!string.Equals(Path.GetExtension(fullSelectedFile), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("报告文件只接受 PDF 文件。", "提示");
                return false;
            }

            if (!File.Exists(fullSelectedFile))
            {
                MessageBox.Show("报告文件不存在。", "提示");
                return false;
            }

            if (IsFileInDirectory(fullSelectedFile, fullReportDirectory))
            {
                acceptedReportFile = fullSelectedFile;
                acceptedReportUrl = ConvertReportFileToUrl(fullSelectedFile, fullReportDirectory);
                return true;
            }

            var confirm = MessageBox.Show(
                "选择的报告文件不在“报告物理地址”中，只能接受该目录中的文件。是否由程序自动复制到报告物理地址？",
                "报告文件",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return false;
            }

            try
            {
                acceptedReportFile = CopyReportFileToDirectory(fullSelectedFile, fullReportDirectory);
                acceptedReportUrl = ConvertReportFileToUrl(acceptedReportFile, fullReportDirectory);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("复制报告文件失败：" + ex.Message, "错误");
                return false;
            }
        }

        private bool TryAcceptReportFiles(string reportFiles, out string acceptedReportUrls)
        {
            acceptedReportUrls = string.Empty;
            var acceptedUrls = new List<string>();

            foreach (var reportFile in GetReportFileItems(reportFiles))
            {
                if (!TryAcceptReportFile(reportFile, out _, out var acceptedReportUrl))
                {
                    return false;
                }

                acceptedUrls.Add(acceptedReportUrl);
            }

            acceptedReportUrls = string.Join(";", acceptedUrls);
            return acceptedUrls.Count > 0;
        }

        private string GetReportPreviewUrl(string reportFile)
        {
            if (Uri.TryCreate(reportFile, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return reportFile;
            }

            var reportDirectory = Environment.ExpandEnvironmentVariables(_reportPhysicalPath.Trim());
            if (string.IsNullOrWhiteSpace(reportDirectory) || !Directory.Exists(reportDirectory))
            {
                throw new InvalidOperationException("报告物理目录不存在，请先在接口配置中正确配置。");
            }

            var fullReportFile = Path.GetFullPath(Environment.ExpandEnvironmentVariables(reportFile));
            var fullReportDirectory = Path.GetFullPath(reportDirectory);
            if (!File.Exists(fullReportFile))
            {
                throw new FileNotFoundException("报告文件不存在。", fullReportFile);
            }

            if (!IsFileInDirectory(fullReportFile, fullReportDirectory))
            {
                throw new InvalidOperationException("报告文件必须位于报告物理地址中才能预览。");
            }

            return ConvertReportFileToUrl(fullReportFile, fullReportDirectory);
        }

        private string ResolveReportFileToLocalPath(string reportFile, string reportDirectory)
        {
            if (Uri.TryCreate(reportFile, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return ResolveReportUrlToLocalPath(uri, reportDirectory);
            }

            var fullReportFile = Path.GetFullPath(Environment.ExpandEnvironmentVariables(reportFile));
            if (!File.Exists(fullReportFile))
            {
                throw new FileNotFoundException("报告文件不存在。", fullReportFile);
            }

            if (!IsFileInDirectory(fullReportFile, reportDirectory))
            {
                throw new InvalidOperationException("报告文件必须位于报告物理地址中。");
            }

            return fullReportFile;
        }

        private string ResolveReportUrlToLocalPath(Uri reportUrl, string reportDirectory)
        {
            if (string.IsNullOrWhiteSpace(_config.ReportUrlPrefix) ||
                !Uri.TryCreate(_config.ReportUrlPrefix.TrimEnd('/') + "/", UriKind.Absolute, out var prefixUri))
            {
                throw new InvalidOperationException("报告URL前缀不能为空，请先在接口配置中正确配置。");
            }

            var reportUrlString = reportUrl.AbsoluteUri;
            var prefixUrlString = prefixUri.AbsoluteUri;
            if (!reportUrlString.StartsWith(prefixUrlString, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("报告文件URL不属于当前报告URL前缀。");
            }

            var relativeUrl = reportUrlString.Substring(prefixUrlString.Length);
            var relativePath = Uri.UnescapeDataString(relativeUrl).Replace('/', Path.DirectorySeparatorChar);
            var fullReportFile = Path.GetFullPath(Path.Combine(reportDirectory, relativePath));
            if (!File.Exists(fullReportFile))
            {
                throw new FileNotFoundException("报告文件不存在。", fullReportFile);
            }

            if (!IsFileInDirectory(fullReportFile, reportDirectory))
            {
                throw new InvalidOperationException("报告文件必须位于报告物理地址中。");
            }

            return fullReportFile;
        }

        private string CreateMergedReportFile(IReadOnlyList<string> sourceFiles, string reportDirectory)
        {
            if (sourceFiles.Count <= 1)
            {
                throw new InvalidOperationException("至少选择两个报告文件才能合并。");
            }

            var fileName = BuildMergedReportFileName();
            var targetFile = GetUniqueFilePath(Path.Combine(reportDirectory, fileName));

            using var outputDocument = new PdfDocument();
            foreach (var sourceFile in sourceFiles)
            {
                using var inputDocument = PdfReader.Open(sourceFile, PdfDocumentOpenMode.Import);
                for (var pageIndex = 0; pageIndex < inputDocument.PageCount; pageIndex++)
                {
                    outputDocument.AddPage(inputDocument.Pages[pageIndex]);
                }
            }

            outputDocument.Save(targetFile);
            return targetFile;
        }

        private string BuildMergedReportFileName()
        {
            var patientName = SanitizeFileNamePart(txtPatientName.Text.Trim());
            var physicalExamNo = SanitizeFileNamePart(txtVisitNo.Text.Trim());
            if (string.IsNullOrWhiteSpace(patientName))
            {
                patientName = "未知姓名";
            }

            if (string.IsNullOrWhiteSpace(physicalExamNo))
            {
                physicalExamNo = "未知就诊号";
            }

            return $"{patientName}_{physicalExamNo}_{DateTime.Now:yyyyMMddHHmmssfff}.pdf";
        }

        private static string SanitizeFileNamePart(string value)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(value.Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray()).Trim();
            return sanitized.Trim('_');
        }

        private static string GetUniqueFilePath(string targetFile)
        {
            if (!File.Exists(targetFile))
            {
                return targetFile;
            }

            var directory = Path.GetDirectoryName(targetFile) ?? string.Empty;
            var fileName = Path.GetFileNameWithoutExtension(targetFile);
            var extension = Path.GetExtension(targetFile);
            var index = 1;
            string candidate;
            do
            {
                candidate = Path.Combine(directory, $"{fileName}_{index}{extension}");
                index++;
            }
            while (File.Exists(candidate));

            return candidate;
        }

        private static bool IsFileInDirectory(string filePath, string directoryPath)
        {
            var normalizedDirectory = EnsureTrailingDirectorySeparator(Path.GetFullPath(directoryPath));
            var normalizedFile = Path.GetFullPath(filePath);
            return normalizedFile.StartsWith(normalizedDirectory, StringComparison.OrdinalIgnoreCase);
        }

        private static string CopyReportFileToDirectory(string sourceFile, string targetDirectory)
        {
            Directory.CreateDirectory(targetDirectory);

            var targetFile = Path.Combine(targetDirectory, Path.GetFileName(sourceFile));
            if (File.Exists(targetFile))
            {
                var fileName = Path.GetFileNameWithoutExtension(sourceFile);
                var extension = Path.GetExtension(sourceFile);
                targetFile = Path.Combine(targetDirectory, $"{fileName}_{DateTime.Now:yyyyMMddHHmmssfff}{extension}");
            }

            File.Copy(sourceFile, targetFile, overwrite: false);
            return targetFile;
        }

        private string ConvertReportFileToUrl(string reportFile, string reportDirectory)
        {
            if (string.IsNullOrWhiteSpace(_config.ReportUrlPrefix))
            {
                throw new InvalidOperationException("报告URL前缀不能为空，请先在接口配置中正确配置。");
            }

            var normalizedDirectory = EnsureTrailingDirectorySeparator(Path.GetFullPath(reportDirectory));
            var normalizedFile = Path.GetFullPath(reportFile);
            if (!normalizedFile.StartsWith(normalizedDirectory, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("报告文件必须位于报告物理地址中。");
            }

            var relativePath = normalizedFile.Substring(normalizedDirectory.Length)
                .Replace(Path.DirectorySeparatorChar, '/')
                .Replace(Path.AltDirectorySeparatorChar, '/');

            return _config.ReportUrlPrefix.TrimEnd('/') + "/" + Uri.EscapeUriString(relativePath);
        }

        private static bool HasMultipleReportFiles(string reportFiles)
        {
            return GetReportFileItems(reportFiles).Count() > 1;
        }

        private static IEnumerable<string> GetReportFileItems(string reportFiles)
        {
            return reportFiles
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(file => file.Trim())
                .Where(file => !string.IsNullOrWhiteSpace(file));
        }

        private static string EnsureTrailingDirectorySeparator(string path)
        {
            return path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ||
                   path.EndsWith(Path.AltDirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? path
                : path + Path.DirectorySeparatorChar;
        }
    }
}
