using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace EcgDataMasker
{
    /// <summary>
    /// The masking window, laid out like HyperQBatch and the analyzers' dialogs: what to hide
    /// (one check box per field), the replacement name and the output folder on top; the
    /// files to mask in a grid (添加文件 / 添加文件夹, or dropped onto it) with their state; and
    /// a grey bar with the progress and 开始 / 停止 / 打开输出文件夹 / 关闭. The work itself is
    /// MaskRunner's.
    /// </summary>
    internal sealed class MaskForm : Form
    {
        private static readonly Color BarBack = Color.FromArgb(240, 240, 240);
        private static readonly Color BarLine = Color.FromArgb(223, 223, 223);
        private static readonly Color HintText = Color.FromArgb(109, 109, 109);
        private static readonly Color FailedText = Color.FromArgb(196, 43, 28);
        private static readonly Color WarningText = Color.FromArgb(157, 93, 0);
        private static readonly Color DoneText = Color.FromArgb(16, 124, 16);
        private static readonly Color BusyText = Color.FromArgb(0, 95, 184);

        private readonly MaskSettings _settings = MaskSettings.Load();
        private readonly List<MaskJob> _jobs = new List<MaskJob>();
        private readonly Dictionary<MaskField, CheckBox> _fieldBoxes = new Dictionary<MaskField, CheckBox>();
        private MaskRunner _runner;

        private TableLayoutPanel _settingsPanel;
        private TextBox _namePrefix;
        private TextBox _outputFolder;
        private Button _browseOutput;
        private CheckBox _replaceOriginals;
        private Label _outputHint;
        private Label _summary;
        private DataGridView _grid;
        private Button _addFiles;
        private Button _addFolder;
        private Button _remove;
        private Button _clear;
        private ProgressBar _progress;
        private Label _progressText;
        private Button _start;
        private Button _stop;
        private Button _openOutput;
        private Button _close;
        private readonly ToolTip _tips = new ToolTip();

        public MaskForm(IEnumerable<string> files)
        {
            BuildLayout();
            foreach (KeyValuePair<MaskField, CheckBox> kv in _fieldBoxes)
            {
                kv.Value.Checked = _settings.Fields.Contains(kv.Key);
            }
            _namePrefix.Text = _settings.NamePrefix;
            _outputFolder.Text = _settings.OutputFolder;
            AddPaths(files);
        }

        // ---------------------------------------------------------------- files

        private void AddPaths(IEnumerable<string> paths)
        {
            if (_runner != null && _runner.IsRunning) return;
            HashSet<string> known = new HashSet<string>(_jobs.Select((MaskJob j) => j.Source), StringComparer.OrdinalIgnoreCase);
            Cursor = Cursors.WaitCursor;
            try
            {
                foreach (string path in paths.SelectMany(Expand))
                {
                    string full = Path.GetFullPath(path);
                    if (!known.Add(full)) continue;
                    MaskJob job = new MaskJob { Source = full, Kind = MaskJob.Classify(full) };
                    job.Message = job.Kind == InputKind.Unsupported ? "不是心电XML或PDF文件，将跳过" : "";
                    _jobs.Add(job);
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            RefreshGrid();
        }

        // A folder means every XML and PDF in it and in its subfolders.
        private static IEnumerable<string> Expand(string path)
        {
            if (File.Exists(path))
            {
                return new[] { path };
            }
            if (!Directory.Exists(path))
            {
                return Enumerable.Empty<string>();
            }
            List<string> files = new List<string>();
            Stack<string> folders = new Stack<string>();
            folders.Push(path);
            while (folders.Count > 0)
            {
                string folder = folders.Pop();
                try
                {
                    files.AddRange(Directory.GetFiles(folder).Where((string f) =>
                        f.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)));
                    foreach (string sub in Directory.GetDirectories(folder)) folders.Push(sub);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // An unreadable folder is skipped; the rest is still added.
                }
            }
            return files.OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase);
        }

        private void RefreshGrid()
        {
            _grid.Rows.Clear();
            for (int i = 0; i < _jobs.Count; i++)
            {
                _jobs[i].Index = i;
                _grid.Rows.Add(Path.GetFileName(_jobs[i].Source), _jobs[i].KindText, StateText(_jobs[i]), "", _jobs[i].Message);
                Colour(_grid.Rows[i], _jobs[i]);
            }
            int xml = _jobs.Count((MaskJob j) => j.Kind == InputKind.EcgXml);
            int pdf = _jobs.Count((MaskJob j) => j.Kind == InputKind.PdfReport);
            int other = _jobs.Count - xml - pdf;
            _summary.Text = _jobs.Count == 0
                ? "添加 SE-1515 导出的心电 XML 文件和 PDF 报告，或把文件、文件夹拖到下面的列表。"
                : string.Format("共 {0} 个文件：心电XML {1}，PDF报告 {2}", _jobs.Count, xml, pdf) + (other > 0 ? "，不支持 " + other : "") + "。";
            _progress.Value = 0;
            _progressText.Text = "";
            UpdateButtons();
        }

        private static string StateText(MaskJob job)
        {
            switch (job.State)
            {
            case JobState.Running: return "处理中";
            case JobState.Done: return "完成";
            case JobState.Warning: return "请检查";
            case JobState.Failed: return "失败";
            default: return job.Kind == InputKind.Unsupported ? "跳过" : "等待";
            }
        }

        private static void Colour(DataGridViewRow row, MaskJob job)
        {
            Color colour = job.State == JobState.Failed ? FailedText : job.State == JobState.Warning ? WarningText
                : job.State == JobState.Done ? DoneText : job.State == JobState.Running ? BusyText : SystemColors.ControlText;
            row.Cells[2].Style.ForeColor = colour;
            row.Cells[4].Style.ForeColor = job.State == JobState.Failed || job.State == JobState.Warning ? colour : SystemColors.ControlText;
        }

        // ---------------------------------------------------------------- running

        private void StartRun()
        {
            if (_runner != null && _runner.IsRunning) return;
            MaskOptions options = new MaskOptions { NamePrefix = _namePrefix.Text.Trim() };
            foreach (KeyValuePair<MaskField, CheckBox> kv in _fieldBoxes.Where(kv => kv.Value.Checked))
            {
                options.Fields.Add(kv.Key);
            }
            string output = _outputFolder.Text.Trim();
            bool inPlace = _replaceOriginals.Checked;
            string problem = null;
            if (_jobs.All((MaskJob j) => j.Kind == InputKind.Unsupported)) problem = "请先添加要脱敏的心电 XML 文件或 PDF 报告。";
            else if (options.Fields.Count == 0) problem = "请至少选择一项要隐藏的信息。";
            else if (options.Has(MaskField.Name) && options.NamePrefix.Length == 0) problem = "请填写替换姓名用的前缀，例如“受检者”。";
            else if (!inPlace && output.Length == 0) problem = "请选择输出文件夹。";
            else if (!inPlace)
            {
                try
                {
                    Directory.CreateDirectory(output);
                }
                catch (Exception ex)
                {
                    problem = "无法创建输出文件夹：" + ex.Message;
                }
            }
            if (problem != null)
            {
                MessageBox.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (inPlace)
            {
                int count = _jobs.Count((MaskJob j) => j.Kind != InputKind.Unsupported);
                if (MessageBox.Show(this, "将直接修改 " + count + " 个原始文件：脱敏后的内容替换原文件，文件名也会脱敏。\n"
                    + "原始信息将无法恢复。如需保留原始数据，请先备份，或取消“直接替换原文件”。\n\n确定要替换原文件吗？",
                    Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.OK)
                {
                    return;
                }
            }
            SaveSettings(options, inPlace ? _settings.OutputFolder : output);

            foreach (MaskJob job in _jobs)
            {
                job.State = JobState.Waiting;
                job.Output = "";
                job.Message = job.Kind == InputKind.Unsupported ? "不是心电XML或PDF文件，将跳过" : "";
            }
            RefreshGrid();
            _runner = new MaskRunner(_jobs, inPlace ? null : output, options);
            _runner.JobChanged += job => BeginInvokeSafe(() => ShowJob(job));
            _runner.Finished += () => BeginInvokeSafe(OnFinished);
            _runner.Start();
            UpdateButtons();
            UpdateProgress();
        }

        private void ShowJob(MaskJob job)
        {
            if (job.Index >= _grid.Rows.Count) return;
            DataGridViewRow row = _grid.Rows[job.Index];
            row.Cells[2].Value = StateText(job);
            row.Cells[3].Value = job.Output.Length > 0 ? Path.GetFileName(job.Output) : "";
            row.Cells[4].Value = job.Message;
            Colour(row, job);
            if (job.State == JobState.Running)
            {
                try
                {
                    _grid.FirstDisplayedScrollingRowIndex = Math.Max(0, job.Index - 3);
                }
                catch (InvalidOperationException)
                {
                    // The grid is not scrollable yet.
                }
            }
            UpdateProgress();
        }

        private void OnFinished()
        {
            UpdateButtons();
            UpdateProgress();
            int done = _jobs.Count((MaskJob j) => j.State == JobState.Done);
            int warned = _jobs.Count((MaskJob j) => j.State == JobState.Warning);
            int failed = _jobs.Count((MaskJob j) => j.State == JobState.Failed && j.Kind != InputKind.Unsupported);
            string message = "脱敏完成：" + done + " 个文件通过检查";
            if (warned > 0) message += "，" + warned + " 个需要检查（见“说明”）";
            if (failed > 0) message += "，" + failed + " 个失败";
            message += _replaceOriginals.Checked
                ? "。\n\n原文件已被脱敏后的文件替换（失败的文件保持原样）。"
                : "。\n\n输出文件夹：" + _outputFolder.Text.Trim() + "\n原始文件未做任何修改。";
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, failed + warned > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void UpdateProgress()
        {
            int total = _jobs.Count;
            int finished = _jobs.Count((MaskJob j) => j.State == JobState.Done || j.State == JobState.Warning || j.State == JobState.Failed);
            _progress.Maximum = Math.Max(1, total);
            _progress.Value = Math.Min(_progress.Maximum, finished);
            _progressText.Text = total == 0 ? "" : "已处理 " + finished + " / " + total;
        }

        private void UpdateButtons()
        {
            bool running = _runner != null && _runner.IsRunning;
            _start.Enabled = !running && _jobs.Count > 0;
            _stop.Enabled = running;
            _addFiles.Enabled = _addFolder.Enabled = _clear.Enabled = !running;
            _remove.Enabled = !running && _grid.SelectedRows.Count > 0;
            _openOutput.Enabled = !_replaceOriginals.Checked && Directory.Exists(_outputFolder.Text.Trim());
            foreach (CheckBox box in _fieldBoxes.Values) box.Enabled = !running;
            _namePrefix.Enabled = !running;
            _replaceOriginals.Enabled = !running;
            _outputFolder.Enabled = _browseOutput.Enabled = !running && !_replaceOriginals.Checked;
        }

        private void BeginInvokeSafe(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // The window is closing.
            }
        }

        private void SaveSettings(MaskOptions options, string output)
        {
            _settings.Fields = new HashSet<MaskField>(options.Fields);
            _settings.NamePrefix = options.NamePrefix;
            _settings.OutputFolder = output;
            _settings.Save();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_runner != null && _runner.IsRunning)
            {
                if (MessageBox.Show(this, "正在脱敏。确定要停止并关闭吗？\n（正在处理的文件会先完成。）", Text,
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }
                _runner.Stop();
            }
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
            ClientSize = new Size(940, 700);
            MinimumSize = new Size(780, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "心电数据脱敏";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty };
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

            TableLayoutPanel fields = new TableLayoutPanel { AutoSize = true, ColumnCount = 4, Margin = new Padding(0, 0, 0, 2) };
            MaskField[] all = (MaskField[])Enum.GetValues(typeof(MaskField));
            for (int i = 0; i < all.Length; i++)
            {
                MaskField field = all[i];
                CheckBox box = new CheckBox { Text = MaskFields.Caption(field), AutoSize = true, Margin = new Padding(0, 3, 28, 3) };
                _tips.SetToolTip(box, MaskFields.Hint(field));
                _fieldBoxes[field] = box;
                fields.Controls.Add(box, i % 4, i / 4);
            }
            AddRow("隐藏的信息：", fields, null);

            FlowLayoutPanel presets = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 4) };
            LinkLabel allLink = new LinkLabel { Text = "全选", AutoSize = true, Margin = new Padding(0, 0, 16, 0) };
            allLink.LinkClicked += (s, e) => { foreach (CheckBox box in _fieldBoxes.Values) box.Checked = true; };
            LinkLabel defaultLink = new LinkLabel { Text = "恢复默认", AutoSize = true, Margin = new Padding(0, 0, 16, 0) };
            defaultLink.LinkClicked += (s, e) => { foreach (KeyValuePair<MaskField, CheckBox> kv in _fieldBoxes) kv.Value.Checked = MaskFields.DefaultOn(kv.Key); };
            presets.Controls.Add(allLink);
            presets.Controls.Add(defaultLink);
            presets.Controls.Add(new Label
            {
                Text = "年龄、性别、身高体重和检查日期默认保留：心电分析需要它们。", AutoSize = true, ForeColor = HintText, Margin = Padding.Empty
            });
            AddRow(null, presets, null);

            _namePrefix = new TextBox { Width = 160, Margin = new Padding(0, 4, 8, 4) };
            FlowLayoutPanel nameLine = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            nameLine.Controls.Add(_namePrefix);
            nameLine.Controls.Add(new Label
            {
                Text = "+ 序号，例如“受检者001”。同一患者的所有文件使用同一个名字和号码。", AutoSize = true, ForeColor = HintText, Margin = new Padding(0, 7, 0, 0)
            });
            AddRow("姓名替换为：", nameLine, null);

            _outputFolder = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _outputFolder.TextChanged += (s, e) => UpdateButtons();
            _browseOutput = new Button { Text = "浏览…", AutoSize = true, MinimumSize = new Size(80, 26), Margin = new Padding(0, 2, 0, 2) };
            _browseOutput.Click += (s, e) => BrowseOutput();
            AddRow("输出文件夹：", _outputFolder, _browseOutput);
            _replaceOriginals = new CheckBox { Text = "直接替换原文件（不另存副本）", AutoSize = true, Margin = new Padding(0, 0, 0, 2) };
            _tips.SetToolTip(_replaceOriginals, "每个文件脱敏后替换原文件（文件名同样脱敏），无法恢复");
            _replaceOriginals.CheckedChanged += (s, e) => UpdateOutputMode();
            AddRow(null, _replaceOriginals, null);
            _outputHint = new Label
            {
                AutoSize = true, ForeColor = HintText, MaximumSize = new Size(760, 0), Margin = new Padding(0, 2, 0, 0)
            };
            AddRow(null, _outputHint, null);
            UpdateOutputMode();
            layout.Controls.Add(_settingsPanel, 0, 0);

            // ---- file buttons ----
            FlowLayoutPanel fileLine = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Padding = new Padding(20, 10, 20, 8), Margin = Padding.Empty
            };
            _addFiles = LineButton("添加文件…", fileLine);
            _addFolder = LineButton("添加文件夹…", fileLine);
            _remove = LineButton("移除所选", fileLine);
            _clear = LineButton("清空列表", fileLine);
            _summary = new Label { AutoSize = true, Margin = new Padding(4, 6, 0, 0) };
            fileLine.Controls.Add(_summary);
            _addFiles.Click += (s, e) => BrowseFiles();
            _addFolder.Click += (s, e) => BrowseFolder();
            _remove.Click += (s, e) =>
            {
                foreach (int index in _grid.SelectedRows.Cast<DataGridViewRow>().Select((DataGridViewRow r) => r.Index).OrderByDescending(i => i))
                {
                    _jobs.RemoveAt(index);
                }
                RefreshGrid();
            };
            _clear.Click += (s, e) => { _jobs.Clear(); RefreshGrid(); };
            layout.Controls.Add(fileLine, 0, 1);

            // ---- files ----
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = new Padding(20, 0, 20, 16), ReadOnly = true, AllowDrop = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(229, 229, 229),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };
            _grid.RowTemplate.Height = 24;
            _grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            AddColumn("文件", 30);
            AddColumn("类型", 9);
            AddColumn("状态", 8);
            AddColumn("输出文件", 24);
            AddColumn("说明", 29);
            _grid.SelectionChanged += (s, e) => UpdateButtons();
            _grid.DragEnter += (s, e) => e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) && !(_runner?.IsRunning ?? false) ? DragDropEffects.Copy : DragDropEffects.None;
            _grid.DragDrop += (s, e) => AddPaths((string[])e.Data.GetData(DataFormats.FileDrop));
            layout.Controls.Add(_grid, 0, 2);

            // ---- progress and buttons ----
            TableLayoutPanel bar = new TableLayoutPanel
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
                using (Pen pen = new Pen(BarLine))
                {
                    e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
                }
            };
            _progress = new ProgressBar { Dock = DockStyle.Fill, Height = 18, Margin = new Padding(0, 0, 0, 6) };
            bar.Controls.Add(_progress, 0, 0);
            bar.SetColumnSpan(_progress, 5);
            _progressText = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 12, 0) };
            bar.Controls.Add(_progressText, 0, 1);
            _start = BarButton("开始脱敏", 1, bar);
            _stop = BarButton("停止", 2, bar);
            _openOutput = BarButton("打开输出文件夹", 3, bar);
            _close = BarButton("关闭", 4, bar);
            _start.Click += (s, e) => StartRun();
            _stop.Click += (s, e) =>
            {
                _runner?.Stop();
                _stop.Enabled = false;
                _progressText.Text = "正在停止：等待当前文件完成…";
            };
            _openOutput.Click += (s, e) => Process.Start("explorer.exe", "\"" + _outputFolder.Text.Trim() + "\"");
            _close.Click += (s, e) => Close();
            layout.Controls.Add(bar, 0, 3);

            Controls.Add(layout);
            ResumeLayout(true);
            RefreshGrid();
        }

        // 直接替换原文件 needs no output folder; the hint says what will happen to the originals.
        private void UpdateOutputMode()
        {
            bool inPlace = _replaceOriginals.Checked;
            bool running = _runner != null && _runner.IsRunning;
            _outputFolder.Enabled = !inPlace && !running;
            _browseOutput.Enabled = !inPlace && !running;
            _outputHint.ForeColor = inPlace ? FailedText : HintText;
            _outputHint.Text = inPlace
                ? "脱敏后的文件将直接替换原文件（文件名同样脱敏），原始信息无法恢复，请先备份。XML 中的波形数据保持不变；PDF 中的信息从页面文字中删除或替换。"
                : "脱敏后的文件写入输出文件夹，原始文件不做任何修改。XML 中的波形数据保持不变；PDF 中的信息从页面文字中删除或替换，不是用色块遮盖。";
            if (_openOutput != null)
            {
                UpdateButtons();
            }
        }

        private void AddColumn(string header, int weight)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = header, FillWeight = weight, MinimumWidth = 50, SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private void AddRow(string caption, Control field, Control button)
        {
            int row = _settingsPanel.RowCount++;
            _settingsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (caption != null)
            {
                _settingsPanel.Controls.Add(new Label
                {
                    Text = caption, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top, Margin = new Padding(0, 7, 10, 0)
                }, 0, row);
            }
            _settingsPanel.Controls.Add(field, 1, row);
            if (button != null)
            {
                _settingsPanel.Controls.Add(button, 2, row);
            }
        }

        private static Button LineButton(string text, FlowLayoutPanel line)
        {
            Button button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(0, 0, 8, 0) };
            line.Controls.Add(button);
            return button;
        }

        private static Button BarButton(string text, int column, TableLayoutPanel bar)
        {
            Button button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(8, 0, 0, 0) };
            bar.Controls.Add(button, column, 1);
            return button;
        }

        private void BrowseFiles()
        {
            using (OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "选择要脱敏的文件",
                Filter = "心电XML和PDF报告 (*.xml;*.pdf)|*.xml;*.pdf|所有文件 (*.*)|*.*",
                Multiselect = true
            })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    AddPaths(dialog.FileNames);
                }
            }
        }

        private void BrowseFolder()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "选择文件夹（包括其中的子文件夹）" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    AddPaths(new[] { dialog.SelectedPath });
                }
            }
        }

        private void BrowseOutput()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "选择保存脱敏文件的文件夹", ShowNewFolderButton = true })
            {
                if (Directory.Exists(_outputFolder.Text.Trim()))
                {
                    dialog.SelectedPath = _outputFolder.Text.Trim();
                }
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _outputFolder.Text = dialog.SelectedPath;
                }
            }
        }
    }
}
