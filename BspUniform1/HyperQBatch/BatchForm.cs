using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyperQBatch
{
    /// <summary>
    /// The batch window, laid out like the analyzers' dialogs: the settings on top (data folder,
    /// output folder, 仅生成BSP or BSP + Excel + PDF, the number of tasks at once, the analyzers'
    /// tool folders), the recordings found in a grid with their state, and a grey bar with the
    /// progress and 开始 / 停止 / 打开输出文件夹 / 关闭. The work itself is BatchRunner's.
    /// </summary>
    internal sealed class BatchForm : Form
    {
        private const string PdfPrinter = "Microsoft Print to PDF";
        private static readonly Color BarBack = Color.FromArgb(240, 240, 240);
        private static readonly Color BarLine = Color.FromArgb(223, 223, 223);
        private static readonly Color HintText = Color.FromArgb(109, 109, 109);
        private static readonly Color FailedText = Color.FromArgb(196, 43, 28);
        private static readonly Color DoneText = Color.FromArgb(16, 124, 16);
        private static readonly Color BusyText = Color.FromArgb(0, 95, 184);

        private readonly BatchSettings _settings = BatchSettings.Load();
        private List<BatchJob> _jobs = new List<BatchJob>();
        private BatchRunner _runner;
        private readonly Stopwatch _elapsed = new Stopwatch();
        private readonly Timer _clock = new Timer { Interval = 1000 };

        // Disk work runs off the UI thread (a data folder of large XMLs, or a path on a slow or
        // missing drive, kept the window from opening). Each run gets a number; a result that is
        // no longer the newest is dropped.
        private int _scanVersion;
        private bool _scanning;
        private int _toolCheckVersion;
        private bool _resolvingTools = true;   // until the start-up search is done the hints say so

        private TextBox _dataFolder;
        private CheckBox _subfolders;
        private TextBox _outputFolder;
        private RadioButton _bspOnly;
        private RadioButton _withReports;
        private NumericUpDown _workers;
        private TextBox _stressTools;
        private TextBox _restTools;
        private Label _stressHint;
        private Label _restHint;
        private Button _scan;
        private Button _exportExcel;
        private Label _summary;
        private DataGridView _grid;
        private ProgressBar _progress;
        private Label _progressText;
        private Button _start;
        private Button _stop;
        private Button _openOutput;
        private Button _close;
        private TableLayoutPanel _settingsPanel;

        public BatchForm()
        {
            BuildLayout();
            _dataFolder.Text = _settings.DataFolder;
            _subfolders.Checked = _settings.IncludeSubfolders;
            _outputFolder.Text = _settings.OutputFolder;
            _withReports.Checked = _settings.WithReports;
            _bspOnly.Checked = !_settings.WithReports;
            _workers.Value = Math.Max(_workers.Minimum, Math.Min(_workers.Maximum, _settings.Workers));
            _stressTools.Text = _settings.StressTools;
            _restTools.Text = _settings.RestTools;
            _clock.Tick += (s, e) => UpdateProgress();
            Shown += (s, e) =>
            {
                ResolveToolFoldersAsync();
                Scan();
            };
        }

        // ---------------------------------------------------------------- scanning

        private sealed class ScanOutcome
        {
            public bool FolderExists;
            public RecordingScanner.Result Result;
            public List<bool> Analyzed;   // per recording: its _bsp exists
            public Exception Error;
        }

        /// <summary>
        /// Lists the recordings of the data folder on a worker thread (the scan opens the header of
        /// every XML) and fills the grid when it is done. The window stays usable meanwhile; a
        /// newer scan (重新扫描, another folder, 包含子文件夹) replaces a running one.
        /// </summary>
        private async void Scan()
        {
            if (_runner != null && _runner.IsRunning)
            {
                return;
            }
            string folder = _dataFolder.Text.Trim();
            bool subfolders = _subfolders.Checked;
            int version = ++_scanVersion;
            _grid.Rows.Clear();
            _jobs = new List<BatchJob>();
            _progress.Value = 0;
            _progressText.Text = "";
            if (folder.Length == 0)
            {
                _scanning = false;
                _summary.Text = "请选择数据文件夹。";
                UpdateButtons();
                return;
            }
            _scanning = true;
            _summary.Text = "正在扫描数据文件夹…";
            Cursor = Cursors.AppStarting;
            UpdateButtons();

            ScanOutcome outcome = await Task.Run(() =>
            {
                ScanOutcome o = new ScanOutcome();
                try
                {
                    o.FolderExists = Directory.Exists(folder);
                    if (o.FolderExists)
                    {
                        o.Result = RecordingScanner.Scan(folder, subfolders);
                        o.Analyzed = o.Result.Recordings.Select(r => r.IsAnalyzed).ToList();
                    }
                }
                catch (Exception ex)
                {
                    o.Error = ex;
                }
                return o;
            });

            if (IsDisposed || version != _scanVersion)
            {
                return;   // the window closed, or a newer scan has started
            }
            _scanning = false;
            Cursor = Cursors.Default;
            if (outcome.Error != null)
            {
                BatchLog.Error("Cannot scan " + folder, outcome.Error);
                _summary.Text = "无法扫描数据文件夹：" + outcome.Error.Message;
            }
            else if (!outcome.FolderExists)
            {
                _summary.Text = "数据文件夹不存在：" + folder;
            }
            else
            {
                ShowScanResult(folder, outcome);
            }
            UpdateButtons();
        }

        private void ShowScanResult(string folder, ScanOutcome outcome)
        {
            RecordingScanner.Result result = outcome.Result;
            var rows = new List<DataGridViewRow>(result.Recordings.Count);
            int pending = 0;
            for (int i = 0; i < result.Recordings.Count; i++)
            {
                Recording recording = result.Recordings[i];
                bool analyzed = outcome.Analyzed[i];
                if (!analyzed)
                {
                    pending++;
                }
                BatchJob job = new BatchJob
                {
                    Recording = recording,
                    Index = _jobs.Count,
                    Message = analyzed ? "已分析" : "待分析"
                };
                _jobs.Add(job);
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(_grid, recording.DisplayName, recording.Kind == TestKind.Stress ? "运动" : "静息", "等待", job.Message);
                rows.Add(row);
            }
            _grid.Rows.AddRange(rows.ToArray());
            int stress = _jobs.Count(j => j.Recording.Kind == TestKind.Stress);
            _summary.Text = _jobs.Count == 0
                ? "该文件夹中没有心电记录。"
                : string.Format("共 {0} 个心电记录（运动 {1}，静息 {2}），其中 {3} 个待分析。", _jobs.Count, stress, _jobs.Count - stress, pending)
                  + (result.Skipped.Count > 0 ? "  有 " + result.Skipped.Count + " 个文件夹无法读取。" : "");
            BatchLog.Info("Scanned " + folder + ": " + _jobs.Count + " recordings, " + pending + " not analyzed");
        }

        // ---------------------------------------------------------------- 导出Excel

        /// <summary>The analysis results of the data folder into one xlsx (Export\ExportForm).</summary>
        private void ShowExport()
        {
            using (Export.ExportForm form = new Export.ExportForm(_dataFolder.Text.Trim()))
            {
                form.ShowDialog(this);
            }
        }

        // ---------------------------------------------------------------- running

        private void StartBatch()
        {
            if ((_runner != null && _runner.IsRunning) || _scanning)
            {
                return;   // Enter (开始 is the accept button) while a batch or a scan runs
            }
            string problem = CheckBeforeStart();
            if (problem != null)
            {
                MessageBox.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int pending = _jobs.Count(j => !j.Recording.IsAnalyzed);
            if (pending > 0 && MessageBox.Show(this,
                    "将分析 " + pending + " 个尚未分析的记录，每个记录会消耗一次分析许可。\n\n确定开始吗？",
                    Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            {
                return;
            }
            SaveSettings();
            foreach (BatchJob job in _jobs)
            {
                job.State = JobState.Waiting;
                ShowJob(job);
            }
            _runner = new BatchRunner(_jobs, new BatchOptions
            {
                OutputFolder = _outputFolder.Text.Trim(),
                WithReports = _withReports.Checked,
                Workers = (int)_workers.Value,
                StressTools = _stressTools.Text.Trim(),
                RestTools = _restTools.Text.Trim()
            });
            _runner.JobChanged += job => BeginInvokeSafe(() => ShowJob(job));
            _runner.Finished += () => BeginInvokeSafe(OnFinished);
            _progress.Maximum = Math.Max(1, _jobs.Count);
            _progress.Value = 0;
            _elapsed.Restart();
            _clock.Start();
            try
            {
                _runner.Start();
            }
            catch (Exception ex)
            {
                BatchLog.Error("Cannot start the batch", ex);
                MessageBox.Show(this, "无法开始：" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                _runner = null;
                _clock.Stop();
            }
            UpdateButtons();
            UpdateProgress();
        }

        private string CheckBeforeStart()
        {
            if (_jobs.Count == 0)
            {
                return "没有可处理的心电记录。请选择数据文件夹并扫描。";
            }
            string output = _outputFolder.Text.Trim();
            if (output.Length == 0)
            {
                return "请选择输出文件夹。";
            }
            try
            {
                Directory.CreateDirectory(output);
            }
            catch (Exception ex)
            {
                return "无法使用输出文件夹：\n" + output + "\n\n" + ex.Message;
            }
            if (_jobs.Any(j => j.Recording.Kind == TestKind.Stress) && !Tools.IsToolFolder(_stressTools.Text.Trim(), TestKind.Stress))
            {
                return "找不到运动分析程序（HyperQAnalysisCli.exe 和 HyperQReportCli.exe）。\n请选择运动分析程序所在的文件夹。";
            }
            if (_jobs.Any(j => j.Recording.Kind == TestKind.Rest) && !Tools.IsToolFolder(_restTools.Text.Trim(), TestKind.Rest))
            {
                return "找不到静息分析程序（HyperQAnalysisRestCli.exe 和 HyperQReportRestCli.exe）。\n请选择静息分析程序所在的文件夹。";
            }
            // The report CLIs write the PDF themselves and only take the page size from a printer:
            // "Microsoft Print to PDF" if installed, else the default printer (PrintForm.CanSavePdf).
            if (_withReports.Checked && !PrinterSettings.InstalledPrinters.Cast<string>().Contains(PdfPrinter) && !new PrinterSettings().IsValid)
            {
                return "生成 PDF 报告需要一台 Windows 打印机（如“" + PdfPrinter + "”）来确定纸张大小，本机未安装任何打印机。\n可在 Windows 的“打印机和扫描仪”中添加，或选择“仅生成 BSP 文件”。";
            }
            return null;
        }

        private void OnFinished()
        {
            _clock.Stop();
            _elapsed.Stop();
            UpdateProgress();
            UpdateButtons();
            int done = _jobs.Count(j => j.State == JobState.Done);
            int failed = _jobs.Count(j => j.State == JobState.Failed);
            int stopped = _jobs.Count(j => j.State == JobState.Stopped);
            string message = "批量处理结束：完成 " + done + " 个" + (failed > 0 ? "，失败 " + failed + " 个" : "")
                + (stopped > 0 ? "，未处理 " + stopped + " 个" : "") + "。\n用时 " + FormatElapsed() + "。"
                + (failed > 0 ? "\n\n失败原因见列表中的“说明”，详细记录见日志：\n" + BatchLog.FilePath : "");
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, failed > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void ShowJob(BatchJob job)
        {
            if (job.Index >= _grid.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = _grid.Rows[job.Index];
            string state;
            Color color;
            switch (job.State)
            {
                case JobState.Analyzing: state = "分析中"; color = BusyText; break;
                case JobState.Reporting: state = "生成报告中"; color = BusyText; break;
                case JobState.Done: state = "完成"; color = DoneText; break;
                case JobState.Failed: state = "失败"; color = FailedText; break;
                case JobState.Stopped: state = "已停止"; color = HintText; break;
                default: state = "等待"; color = SystemColors.ControlText; break;
            }
            row.Cells[2].Value = state;
            row.Cells[3].Value = job.Message;
            row.DefaultCellStyle.ForeColor = color;
            row.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            if (job.State == JobState.Analyzing || job.State == JobState.Reporting)
            {
                // Keep the job being worked on in view.
                int first = _grid.FirstDisplayedScrollingRowIndex;
                int shown = _grid.DisplayedRowCount(false);
                if (first >= 0 && (job.Index < first || job.Index >= first + shown))
                {
                    _grid.FirstDisplayedScrollingRowIndex = Math.Max(0, job.Index - shown / 2);
                }
            }
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            if (_runner == null || _jobs.Count == 0)
            {
                return;
            }
            int finished = _jobs.Count(j => j.State == JobState.Done || j.State == JobState.Failed || j.State == JobState.Stopped);
            int failed = _jobs.Count(j => j.State == JobState.Failed);
            int busy = _jobs.Count(j => j.State == JobState.Analyzing || j.State == JobState.Reporting);
            _progress.Maximum = _jobs.Count;
            _progress.Value = Math.Min(finished, _jobs.Count);
            _progressText.Text = string.Format("已完成 {0} / {1}{2}{3}  ·  用时 {4}", finished, _jobs.Count,
                failed > 0 ? "，失败 " + failed : "", busy > 0 ? "，正在处理 " + busy : "", FormatElapsed());
        }

        private string FormatElapsed()
        {
            TimeSpan t = _elapsed.Elapsed;
            return ((int)t.TotalHours).ToString("00") + ":" + t.Minutes.ToString("00") + ":" + t.Seconds.ToString("00");
        }

        private void UpdateButtons()
        {
            bool running = _runner != null && _runner.IsRunning;
            _settingsPanel.Enabled = !running;
            _scan.Enabled = !running;
            _exportExcel.Enabled = !running;
            _start.Enabled = !running && !_scanning && _jobs.Count > 0;
            _stop.Enabled = running;
            // Only whether a folder is given: Directory.Exists here ran on every keystroke and at
            // start, and blocks on a slow or missing drive. The click checks that it exists.
            _openOutput.Enabled = _outputFolder.Text.Trim().Length > 0;
        }

        private void BeginInvokeSafe(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
            }
        }

        // ---------------------------------------------------------------- settings

        private void SaveSettings()
        {
            _settings.DataFolder = _dataFolder.Text.Trim();
            _settings.IncludeSubfolders = _subfolders.Checked;
            _settings.OutputFolder = _outputFolder.Text.Trim();
            _settings.WithReports = _withReports.Checked;
            _settings.Workers = (int)_workers.Value;
            _settings.StressTools = _stressTools.Text.Trim();
            _settings.RestTools = _restTools.Text.Trim();
            _settings.Save();
        }

        /// <summary>
        /// At start: checks the saved tool folders and, where they no longer hold the CLIs, looks
        /// for the analyzers (Tools.FindToolFolder), on a worker thread. A folder the user has
        /// typed or picked in the meantime is kept.
        /// </summary>
        private async void ResolveToolFoldersAsync()
        {
            string savedStress = _stressTools.Text.Trim();
            string savedRest = _restTools.Text.Trim();
            string stress = savedStress, rest = savedRest;
            try
            {
                await Task.Run(() => BatchSettings.ResolveToolFolders(savedStress, savedRest, out stress, out rest));
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot look for the analyzers: " + ex.Message);
            }
            if (IsDisposed)
            {
                return;
            }
            _resolvingTools = false;
            bool changed = false;
            if (_stressTools.Text.Trim() == savedStress && stress != savedStress)
            {
                _stressTools.Text = stress;   // TextChanged checks it again
                changed = true;
            }
            if (_restTools.Text.Trim() == savedRest && rest != savedRest)
            {
                _restTools.Text = rest;
                changed = true;
            }
            if (!changed)
            {
                UpdateToolHints();
            }
        }

        /// <summary>Checks both tool folders on a worker thread and shows the result under each box.</summary>
        private async void UpdateToolHints()
        {
            int version = ++_toolCheckVersion;
            if (_resolvingTools)
            {
                ShowToolHintChecking(_stressHint);
                ShowToolHintChecking(_restHint);
                return;
            }
            string stress = _stressTools.Text.Trim();
            string rest = _restTools.Text.Trim();
            bool[] ok;
            try
            {
                ok = await Task.Run(() => new[] { Tools.IsToolFolder(stress, TestKind.Stress), Tools.IsToolFolder(rest, TestKind.Rest) });
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot check the analyzer folders: " + ex.Message);
                ok = new[] { false, false };
            }
            if (IsDisposed || version != _toolCheckVersion)
            {
                return;   // the window closed, or a box changed again meanwhile
            }
            ShowToolHint(_stressHint, ok[0], TestKind.Stress);
            ShowToolHint(_restHint, ok[1], TestKind.Rest);
        }

        private static void ShowToolHintChecking(Label hint)
        {
            hint.ForeColor = HintText;
            hint.Text = "正在查找分析程序…";
        }

        private static void ShowToolHint(Label hint, bool ok, TestKind kind)
        {
            hint.ForeColor = ok ? DoneText : FailedText;
            hint.Text = ok
                ? "已找到 " + Tools.AnalysisCli(kind) + " 和 " + Tools.ReportCli(kind)
                : "未找到 " + Tools.AnalysisCli(kind) + " / " + Tools.ReportCli(kind) + "，请选择分析程序所在的文件夹";
        }

        private void BrowseFolder(TextBox box, string description, bool rescan)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog { Description = description, ShowNewFolderButton = true })
            {
                if (Directory.Exists(box.Text.Trim()))
                {
                    dialog.SelectedPath = box.Text.Trim();
                }
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    box.Text = dialog.SelectedPath;
                    if (rescan)
                    {
                        Scan();
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_runner != null && _runner.IsRunning)
            {
                if (MessageBox.Show(this, "批量处理仍在进行。关闭窗口将终止正在运行的分析和报告。\n\n确定关闭吗？", Text,
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }
                BatchLog.Warn("Window closed during the batch; running tools ended");
                _runner.Kill();
            }
            SaveSettings();
            base.OnFormClosing(e);
        }

        // ---------------------------------------------------------------- layout

        private void BuildLayout()
        {
            SuspendLayout();
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Color.White;
            ClientSize = new Size(900, 700);
            MinimumSize = new Size(760, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HyperQ 批量分析";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // ---- settings ----
            _settingsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, Padding = new Padding(20, 16, 20, 4), Margin = Padding.Empty
            };
            _settingsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _settingsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _settingsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _dataFolder = AddFolderRow("数据文件夹：", "选择心电数据文件夹", true);
            _subfolders = new CheckBox { Text = "包含子文件夹", AutoSize = true, Margin = new Padding(0, 0, 0, 6) };
            _subfolders.CheckedChanged += (s, e) => Scan();
            AddRow(null, _subfolders, null);
            _outputFolder = AddFolderRow("输出文件夹：", "选择保存 BSP 文件和报告的文件夹", false);
            _outputFolder.TextChanged += (s, e) => UpdateButtons();

            _bspOnly = new RadioButton { Text = "仅生成 BSP 文件", AutoSize = true, Margin = new Padding(0, 3, 24, 3) };
            _withReports = new RadioButton { Text = "生成 BSP 文件和 Excel、PDF 报告", AutoSize = true, Margin = new Padding(0, 3, 0, 3) };
            var outputKinds = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            outputKinds.Controls.Add(_bspOnly);
            outputKinds.Controls.Add(_withReports);
            AddRow("输出内容：", outputKinds, null);

            _workers = new NumericUpDown
            {
                Minimum = 1, Maximum = Math.Max(1, Environment.ProcessorCount), Width = 64, Margin = new Padding(0, 3, 8, 3)
            };
            var workersLine = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            workersLine.Controls.Add(_workers);
            workersLine.Controls.Add(new Label
            {
                Text = "个任务（本机有 " + Environment.ProcessorCount + " 个处理器核心）", AutoSize = true,
                ForeColor = HintText, Margin = new Padding(0, 6, 0, 0)
            });
            AddRow("同时运行：", workersLine, null);

            _stressTools = AddFolderRow("运动分析程序：", "选择运动分析程序所在的文件夹（含 HyperQAnalysisCli.exe）", false);
            _stressHint = AddHint();
            _restTools = AddFolderRow("静息分析程序：", "选择静息分析程序所在的文件夹（含 HyperQAnalysisRestCli.exe）", false);
            _restHint = AddHint();
            _stressTools.TextChanged += (s, e) => UpdateToolHints();
            _restTools.TextChanged += (s, e) => UpdateToolHints();
            AddRow(null, new Label
            {
                Text = "尚未分析的记录（数据旁没有 _bsp 文件）会被分析，每个消耗一次分析许可；已分析的记录只复制 BSP 文件、补齐报告。",
                AutoSize = true, ForeColor = HintText, MaximumSize = new Size(700, 0), Margin = new Padding(0, 4, 0, 0)
            }, null);
            layout.Controls.Add(_settingsPanel, 0, 0);

            // ---- scan line ----
            var scanLine = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Padding = new Padding(20, 10, 20, 8), Margin = Padding.Empty
            };
            _scan = new Button { Text = "重新扫描", AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(0, 0, 8, 0) };
            _scan.Click += (s, e) => Scan();
            _exportExcel = new Button { Text = "导出Excel", AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(0, 0, 12, 0) };
            _exportExcel.Click += (s, e) => ShowExport();
            _summary = new Label { AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
            scanLine.Controls.Add(_scan);
            scanLine.Controls.Add(_exportExcel);
            scanLine.Controls.Add(_summary);
            layout.Controls.Add(scanLine, 0, 1);

            // ---- recordings ----
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = new Padding(20, 0, 20, 16), ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(229, 229, 229),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };
            _grid.RowTemplate.Height = 24;
            _grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "文件", FillWeight = 44, SortMode = DataGridViewColumnSortMode.NotSortable });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "类型", FillWeight = 8, SortMode = DataGridViewColumnSortMode.NotSortable });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "状态", FillWeight = 11, SortMode = DataGridViewColumnSortMode.NotSortable });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "说明", FillWeight = 37, SortMode = DataGridViewColumnSortMode.NotSortable });
            foreach (DataGridViewColumn column in _grid.Columns)
            {
                column.MinimumWidth = 50;
            }
            layout.Controls.Add(_grid, 0, 2);

            // ---- progress and buttons ----
            var bar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 5, RowCount = 2, BackColor = BarBack,
                Padding = new Padding(20, 10, 20, 12), Margin = Padding.Empty
            };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++)
            {
                bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            }
            bar.Paint += (s, e) =>
            {
                using (var pen = new Pen(BarLine))
                {
                    e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
                }
            };
            _progress = new ProgressBar { Dock = DockStyle.Fill, Height = 18, Margin = new Padding(0, 0, 0, 6) };
            bar.Controls.Add(_progress, 0, 0);
            bar.SetColumnSpan(_progress, 5);
            _progressText = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 12, 0) };
            bar.Controls.Add(_progressText, 0, 1);
            _start = BarButton("开始", 1, bar);
            _stop = BarButton("停止", 2, bar);
            _openOutput = BarButton("打开输出文件夹", 3, bar);
            _close = BarButton("关闭", 4, bar);
            _start.Click += (s, e) => StartBatch();
            _stop.Click += (s, e) =>
            {
                _runner?.Stop();
                _stop.Enabled = false;
                _progressText.Text = "正在停止：等待正在处理的记录完成…";
            };
            _openOutput.Click += (s, e) =>
            {
                string output = _outputFolder.Text.Trim();
                if (!Directory.Exists(output))
                {
                    MessageBox.Show(this, "输出文件夹不存在：\n" + output, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Process.Start("explorer.exe", "\"" + output + "\"");
            };
            _close.Click += (s, e) => Close();
            layout.Controls.Add(bar, 0, 3);

            Controls.Add(layout);
            AcceptButton = _start;
            ResumeLayout(true);
            UpdateToolHints();
            UpdateButtons();
        }

        private void AddRow(string caption, Control field, Control button)
        {
            int row = _settingsPanel.RowCount++;
            _settingsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (caption != null)
            {
                _settingsPanel.Controls.Add(new Label { Text = caption, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 10, 0) }, 0, row);
            }
            _settingsPanel.Controls.Add(field, 1, row);
            if (button != null)
            {
                _settingsPanel.Controls.Add(button, 2, row);
            }
        }

        private TextBox AddFolderRow(string caption, string description, bool rescan)
        {
            var box = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            var browse = new Button { Text = "浏览…", AutoSize = true, MinimumSize = new Size(80, 26), Margin = new Padding(0, 2, 0, 2) };
            browse.Click += (s, e) => BrowseFolder(box, description, rescan);
            if (rescan)
            {
                box.Leave += (s, e) =>
                {
                    if (!string.Equals(box.Text.Trim(), _settings.DataFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        _settings.DataFolder = box.Text.Trim();
                        Scan();
                    }
                };
            }
            AddRow(caption, box, browse);
            return box;
        }

        private Label AddHint()
        {
            var hint = new Label { AutoSize = true, Margin = new Padding(0, 0, 0, 4) };
            AddRow(null, hint, null);
            return hint;
        }

        private static Button BarButton(string text, int column, TableLayoutPanel bar)
        {
            var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(8, 0, 0, 0) };
            bar.Controls.Add(button, column, 1);
            return button;
        }
    }
}
