using System.Diagnostics;
using EcgDongshengWinForms.Models;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace EcgDongshengWinForms.Forms
{
    public partial class FrmReportInput : Form
    {
        private readonly string _reportPhysicalPath = string.Empty;
        private readonly InterfaceConfig _config = new();

        public PacsResult Result { get; private set; } = new();

        public FrmReportInput()
        {
            InitializeComponent();
            InitializeDefaults(null);
        }

        public FrmReportInput(PacsApply apply, string reportPhysicalPath)
        {
            _reportPhysicalPath = reportPhysicalPath;
            InitializeComponent();
            InitializeDefaults(apply);
        }

        public FrmReportInput(PacsApply apply, InterfaceConfig config, PacsResult? existingResult = null)
        {
            _config = config;
            _reportPhysicalPath = config.ReportPhysicalPath;
            InitializeComponent();
            InitializeDefaults(apply, existingResult);
        }

        private void InitializeDefaults(PacsApply? apply, PacsResult? existingResult = null)
        {
            var now = DateTime.Now;
            var birthday = apply?.Birthday ?? existingResult?.Birthday;
            txtPhysicalExamNo.Text = apply?.PhysicalExamNo ?? existingResult?.PhysicalExamNo ?? string.Empty;
            txtApplyNo.Text = apply?.ApplyNo ?? existingResult?.ApplyNo ?? string.Empty;
            txtPatientName.Text = apply?.PatientName ?? existingResult?.PatientName ?? string.Empty;
            SetGenderCode(apply?.GenderCode ?? existingResult?.GenderCode);
            txtAge.Text = (apply?.Age ?? existingResult?.Age)?.ToString() ?? string.Empty;
            dtpBirthday.Value = ClampDateTimePickerValue(dtpBirthday, birthday ?? now.Date);
            chkBirthdayNull.Checked = !birthday.HasValue;
            txtBodyPart.Text = !string.IsNullOrWhiteSpace(existingResult?.BodyPart)
                ? existingResult!.BodyPart
                : string.IsNullOrWhiteSpace(apply?.BodyPart) ? "心电图" : apply!.BodyPart;
            txtExamItem.Text = !string.IsNullOrWhiteSpace(existingResult?.ExamItem)
                ? existingResult!.ExamItem
                : string.IsNullOrWhiteSpace(apply?.ProjectName) ? "常规心电图" : apply!.ProjectName;
            if (existingResult != null)
            {
                dtpExamTime.Value = ClampDateTimePickerValue(dtpExamTime, existingResult.ExamTime ?? now);
                chkExamTimeNull.Checked = !existingResult.ExamTime.HasValue;
            }
            else
            {
                dtpExamTime.Value = now;
                chkExamTimeNull.Checked = false;
            }

            txtReportDoctorName.Text = existingResult != null ? existingResult.ReportDoctorName : _config.ReportDoctorName;
            txtExamDoctorName.Text = !string.IsNullOrWhiteSpace(existingResult?.ExamDoctorName)
                ? existingResult!.ExamDoctorName
                : string.IsNullOrWhiteSpace(_config.ExamDoctorName) ? "李医生" : _config.ExamDoctorName;
            txtExamDoctorCode.Text = existingResult != null
                ? existingResult.ExamDoctorCode
                : string.IsNullOrWhiteSpace(_config.ExamDoctorCode) ? "D1001" : _config.ExamDoctorCode;
            txtAuditDoctorName.Text = !string.IsNullOrWhiteSpace(existingResult?.AuditDoctorName)
                ? existingResult!.AuditDoctorName
                : string.IsNullOrWhiteSpace(_config.AuditDoctorName) ? "王主任" : _config.AuditDoctorName;
            txtAuditDoctorCode.Text = existingResult != null
                ? existingResult.AuditDoctorCode
                : string.IsNullOrWhiteSpace(_config.AuditDoctorCode) ? "D1002" : _config.AuditDoctorCode;
            dtpAuditTime.Value = existingResult != null && existingResult.AuditTime != default
                ? ClampDateTimePickerValue(dtpAuditTime, existingResult.AuditTime)
                : now;
            txtDescription.Text = existingResult != null
                ? existingResult.Description
                : "窦性心律，心率72次/分，ST-T未见明显异常。";
            txtConclusion.Text = existingResult != null
                ? existingResult.Conclusion
                : "正常心电图";
            txtReportUrl.Text = !string.IsNullOrWhiteSpace(existingResult?.ReportUrl)
                ? existingResult!.ReportUrl
                : apply?.ReportFile ?? string.Empty;
            SetPositiveFlag(existingResult?.PositiveFlag);
            txtReportId.Text = !string.IsNullOrWhiteSpace(existingResult?.ReportId)
                ? existingResult!.ReportId
                : GenerateReportId(apply);

            UpdateNullableDateControls();
            UpdateMergeReportFilesButton();
        }

        private static DateTime ClampDateTimePickerValue(DateTimePicker picker, DateTime value)
        {
            if (value < picker.MinDate) return picker.MinDate;
            if (value > picker.MaxDate) return picker.MaxDate;
            return value;
        }

        private static string GenerateReportId(PacsApply? apply)
        {
            var source = apply?.ApplyNo ?? string.Empty;
            var safeApplyNo = string.Concat(source.Where(char.IsLetterOrDigit));
            return $"ECG{DateTime.Now:yyyyMMddHHmmssfff}_{safeApplyNo}";
        }

        private PacsResult BuildResult()
        {
            ApplyConfiguredDoctorDefaults();

            return new PacsResult
            {
                PhysicalExamNo = txtPhysicalExamNo.Text.Trim(),
                ApplyNo = txtApplyNo.Text.Trim(),
                PatientName = txtPatientName.Text.Trim(),
                GenderCode = GetGenderCode(),
                Age = int.TryParse(txtAge.Text.Trim(), out var age) ? age : null,
                Birthday = chkBirthdayNull.Checked ? null : dtpBirthday.Value.Date,
                BodyPart = txtBodyPart.Text.Trim(),
                ExamItem = txtExamItem.Text.Trim(),
                ExamTime = chkExamTimeNull.Checked ? null : dtpExamTime.Value,
                ReportDoctorName = txtReportDoctorName.Text.Trim(),
                ExamDoctorName = txtExamDoctorName.Text.Trim(),
                ExamDoctorCode = txtExamDoctorCode.Text.Trim(),
                AuditDoctorName = txtAuditDoctorName.Text.Trim(),
                AuditDoctorCode = txtAuditDoctorCode.Text.Trim(),
                AuditTime = dtpAuditTime.Value,
                Description = txtDescription.Text.Trim(),
                Conclusion = txtConclusion.Text.Trim(),
                ReportUrl = txtReportUrl.Text.Trim(),
                PositiveFlag = GetPositiveFlag(),
                ReportId = txtReportId.Text.Trim()
            };
        }

        private void ApplyConfiguredDoctorDefaults()
        {
            FillTextBoxIfEmpty(txtReportDoctorName, _config.ReportDoctorName);
            FillTextBoxIfEmpty(txtExamDoctorName, _config.ExamDoctorName);
            FillTextBoxIfEmpty(txtExamDoctorCode, _config.ExamDoctorCode);
            FillTextBoxIfEmpty(txtAuditDoctorName, _config.AuditDoctorName);
            FillTextBoxIfEmpty(txtAuditDoctorCode, _config.AuditDoctorCode);
        }

        private static void FillTextBoxIfEmpty(TextBox textBox, string configuredValue)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text) && !string.IsNullOrWhiteSpace(configuredValue))
            {
                textBox.Text = configuredValue.Trim();
            }
        }

        private void SetPositiveFlag(string? positiveFlag)
        {
            cboPositiveFlag.SelectedIndex = positiveFlag?.Trim() switch
            {
                "1" => 1,
                "2" => 2,
                _ => 0
            };
        }

        private string GetPositiveFlag()
        {
            return cboPositiveFlag.SelectedIndex switch
            {
                1 => "1",
                2 => "2",
                _ => "0"
            };
        }

        private void SetGenderCode(string? genderCode)
        {
            cboGenderCode.SelectedIndex = genderCode?.Trim() switch
            {
                "2" => 1,
                _ => 0
            };
        }

        private string GetGenderCode()
        {
            return cboGenderCode.SelectedIndex switch
            {
                1 => "2",
                _ => "1"
            };
        }

        private void UpdateNullableDateControls()
        {
            dtpBirthday.Enabled = false;
            dtpExamTime.Enabled = !chkExamTimeNull.Checked;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtAge.Text.Trim(), out _) && !string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("年龄必须是整数。", "提示");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReportUrl.Text))
            {
                MessageBox.Show("p16 报告文件不能为空。", "提示");
                return;
            }

            if (!TryAcceptReportFiles(txtReportUrl.Text.Trim(), out var acceptedReportUrl))
            {
                return;
            }

            txtReportUrl.Text = acceptedReportUrl;
            Result = BuildResult();

            if (string.IsNullOrWhiteSpace(Result.PhysicalExamNo) ||
                string.IsNullOrWhiteSpace(Result.ApplyNo) ||
                string.IsNullOrWhiteSpace(Result.PatientName))
            {
                MessageBox.Show("体检号、项目唯一号和姓名不能为空。", "提示");
                return;
            }

            if (string.IsNullOrWhiteSpace(Result.Description) ||
                string.IsNullOrWhiteSpace(Result.Conclusion) ||
                string.IsNullOrWhiteSpace(Result.ReportId))
            {
                MessageBox.Show("检查描述、报告结论和报告ID不能为空。", "提示");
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

        private void chkBirthdayNull_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateNullableDateControls();
        }

        private void chkExamTimeNull_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateNullableDateControls();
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
                lblAutoMatchWarning.Text = "保存结果前，建议合并。";
            }
            else if (lblAutoMatchWarning.Text == "保存结果前，建议合并。")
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
            var physicalExamNo = txtPhysicalExamNo.Text.Trim();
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

        private DateTime GetEffectiveExamTime()
        {
            return chkExamTimeNull.Checked ? DateTime.Now : dtpExamTime.Value;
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
            var physicalExamNo = SanitizeFileNamePart(txtPhysicalExamNo.Text.Trim());
            if (string.IsNullOrWhiteSpace(patientName))
            {
                patientName = "未知姓名";
            }

            if (string.IsNullOrWhiteSpace(physicalExamNo))
            {
                physicalExamNo = "未知体检流水号";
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
