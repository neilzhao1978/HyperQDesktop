using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using BspUniform1.bspFileFormat;

namespace HyperQBatch.Export
{
    /// <summary>
    /// 导出Excel: the analysis results (_bsp) of a data folder into one xlsx, one row per test.
    /// The window is laid out like the batch window: the choices on top (运动 or 静息, the
    /// folder, the test-time range, the file-name filter, the output file), the matching files
    /// on the left, the template's columns on the right (a check box per group, with its leads or
    /// single columns under it, and a row of lead boxes that switch a lead in every group), and
    /// a grey bar with the progress and 导出 / 停止 / 打开文件 / 关闭.
    /// </summary>
    internal sealed class ExportForm : Form
    {
        private static readonly Color BarBack = Color.FromArgb(240, 240, 240);
        private static readonly Color BarLine = Color.FromArgb(223, 223, 223);
        private static readonly Color HintText = Color.FromArgb(109, 109, 109);
        private static readonly Color FailedText = Color.FromArgb(196, 43, 28);

        private readonly ExportSettings _settings = ExportSettings.Load();
        private readonly Dictionary<TestKind, ExportLayout> _layouts = new Dictionary<TestKind, ExportLayout>();
        private List<BspFile> _found = new List<BspFile>();
        private string _foundIn;
        private List<BspFile> _matches = new List<BspFile>();
        private Thread _worker;
        private volatile bool _stop;
        private bool _closeWhenDone;
        private bool _syncing;
        private TestKind? _shownKind;    // whose columns and output file the window shows
        private bool _ready;             // set when shown: no scan while the constructor sets the boxes

        private RadioButton _stress;
        private RadioButton _rest;
        private RadioButton _bySelection;
        private RadioButton _keepFormat;
        private FlowLayoutPanel _columnButtons;
        private TextBox _folder;
        private CheckBox _subfolders;
        private DateTimePicker _from;
        private DateTimePicker _to;
        private TextBox _pattern;
        private TextBox _output;
        private Button _find;
        private Label _summary;
        private DataGridView _grid;
        private TreeView _tree;
        private FlowLayoutPanel _leadRow;
        private readonly Dictionary<LeadName, CheckBox> _leadBoxes = new Dictionary<LeadName, CheckBox>();
        private Label _columnSummary;
        private Label _columnNote;
        private TableLayoutPanel _top;
        private Panel _columnsPanel;
        private ProgressBar _progress;
        private Label _progressText;
        private Button _export;
        private Button _stopButton;
        private Button _openFile;
        private Button _close;

        public ExportForm(string dataFolder)
        {
            BuildLayout();
            _folder.Text = _settings.DataFolder.Length > 0 && Directory.Exists(_settings.DataFolder) ? _settings.DataFolder : dataFolder ?? "";
            _subfolders.Checked = _settings.IncludeSubfolders;
            _pattern.Text = _settings.NamePattern;
            _keepFormat.Checked = _settings.KeepFormat;
            _bySelection.Checked = !_settings.KeepFormat;
            _stress.Checked = _settings.Kind == TestKind.Stress;
            _rest.Checked = _settings.Kind == TestKind.Rest;
            _output.Text = OutputFor(Kind);
            Shown += (s, e) =>
            {
                _ready = true;
                if (!_shownKind.HasValue)
                {
                    ShowColumns();
                }
                Find();
            };
        }

        private TestKind Kind => _rest.Checked ? TestKind.Rest : TestKind.Stress;
        private bool Running => _worker != null && _worker.IsAlive;

        // ---------------------------------------------------------------- files

        private void Find()
        {
            if (!_ready || Running)
            {
                return;
            }
            string folder = _folder.Text.Trim();
            _found = new List<BspFile>();
            _foundIn = null;
            if (!Directory.Exists(folder))
            {
                _grid.Rows.Clear();
                _matches = new List<BspFile>();
                _summary.Text = folder.Length == 0 ? "请选择数据文件夹。" : "数据文件夹不存在：" + folder;
                UpdateButtons();
                return;
            }
            Cursor = Cursors.WaitCursor;
            List<string> skipped = new List<string>();
            try
            {
                _found = BspFinder.Find(folder, _subfolders.Checked, skipped);
                _foundIn = folder;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            BatchLog.Info("Export: found " + _found.Count + " result(s) in " + folder + (skipped.Count > 0 ? ", " + skipped.Count + " skipped" : ""));
            foreach (string s in skipped.Take(20))
            {
                BatchLog.Warn("Export: skipped " + s);
            }
            ApplyFilter(skipped.Count);
        }

        private void ApplyFilter(int skipped = 0)
        {
            if (_foundIn == null)
            {
                return;
            }
            BspFilter filter = new BspFilter(Kind,
                _from.Checked ? _from.Value.Date : (DateTime?)null,
                _to.Checked ? _to.Value.Date.AddDays(1).AddTicks(-1) : (DateTime?)null,
                _pattern.Text);
            _matches = _found.Where(filter.Matches).ToList();
            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (BspFile file in _matches)
            {
                _grid.Rows.Add(file.DisplayName, file.TestTime.HasValue ? file.TestTime.Value.ToString("yyyy-MM-dd HH:mm") : "", file.PatientName);
            }
            _grid.ResumeLayout();
            int ofKind = _found.Count(f => f.Kind == Kind);
            string kind = Kind == TestKind.Stress ? "运动" : "静息";
            _summary.Text = _found.Count == 0
                ? "该文件夹中没有分析结果（_bsp 文件）。"
                : string.Format("符合条件的{0}结果 {1} 个（文件夹中共有{0}结果 {2} 个，全部结果 {3} 个）。", kind, _matches.Count, ofKind, _found.Count)
                  + (skipped > 0 ? "  有 " + skipped + " 个文件或文件夹无法读取，详见日志。" : "");
            UpdateButtons();
        }

        // ---------------------------------------------------------------- columns

        private ExportLayout LayoutOf(TestKind kind)
        {
            ExportLayout layout;
            if (!_layouts.TryGetValue(kind, out layout))
            {
                try
                {
                    layout = ExportLayout.Load(kind);
                }
                catch (Exception ex)
                {
                    BatchLog.Error("Cannot read the export template", ex);
                    MessageBox.Show(this, "无法读取导出模板 " + ExportLayout.TemplateName(kind) + "：\n" + ex.Message, Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    layout = null;
                }
                _layouts[kind] = layout;
            }
            return layout;
        }

        private void ShowColumns()
        {
            ExportLayout layout = LayoutOf(Kind);
            _shownKind = Kind;
            _syncing = true;
            _tree.BeginUpdate();
            try
            {
                _tree.Nodes.Clear();
                if (layout == null)
                {
                    return;
                }
                HashSet<string> off = _settings.Off(Kind);
                foreach (ExportGroup group in layout.Groups)
                {
                    TreeNode groupNode = new TreeNode { Tag = group };
                    if (group.NeedsEngine)
                    {
                        groupNode.ToolTipText = "由运动分析程序的分析引擎计算，导出较慢";
                    }
                    foreach (ExportColumn column in group.Columns)
                    {
                        groupNode.Nodes.Add(new TreeNode
                        {
                            Text = group.IsLeadGroup ? ExportLeads.Caption(column.Lead) + " 导联" : column.Header,
                            Tag = column,
                            Checked = !off.Contains(column.Header),
                            ToolTipText = column.Header
                        });
                    }
                    _tree.Nodes.Add(groupNode);
                    UpdateGroupNode(groupNode);
                }
                if (_tree.Nodes.Count > 0 && !((ExportGroup)_tree.Nodes[0].Tag).IsLeadGroup)
                {
                    _tree.Nodes[0].Expand();
                }
                if (_tree.Nodes.Count > 0)
                {
                    _tree.Nodes[0].EnsureVisible();
                }
            }
            finally
            {
                _tree.EndUpdate();
                _syncing = false;
            }
            bool engine = layout != null && layout.Groups.Any(g => g.NeedsEngine);
            List<string> notes = new List<string>();
            if (engine)
            {
                notes.Add("带 * 的组由运动分析程序的分析引擎计算，导出较慢" + (StressEngineValues.IsAvailable ? "。" : "；本程序旁没有 HyperQAnalysis.exe，这些列将为空。"));
            }
            if (layout != null && layout.UnknownHeaders.Count > 0)
            {
                notes.Add("模板中有 " + layout.UnknownHeaders.Count + " 列无法计算，不提供：" + string.Join("、", layout.UnknownHeaders.Take(5))
                    + (layout.UnknownHeaders.Count > 5 ? " 等" : ""));
            }
            if (layout != null)
            {
                notes.Add("列来自" + (layout.TemplateSource.StartsWith("内置") ? layout.TemplateSource : "模板 " + layout.TemplateSource) + "。");
            }
            _columnNote.Text = string.Join("\n", notes);
            _columnNote.ForeColor = engine && !StressEngineValues.IsAvailable ? FailedText : HintText;
            UpdateLeadBoxes();
            UpdateColumnSummary();
        }

        private IEnumerable<TreeNode> GroupNodes => _tree.Nodes.Cast<TreeNode>();

        private IEnumerable<TreeNode> ColumnNodes => GroupNodes.SelectMany(g => g.Nodes.Cast<TreeNode>());

        private List<ExportColumn> ChosenColumns()
        {
            return ColumnNodes.Where(n => n.Checked).Select(n => (ExportColumn)n.Tag).OrderBy(c => c.TemplateIndex).ToList();
        }

        private void UpdateGroupNode(TreeNode groupNode)
        {
            ExportGroup group = (ExportGroup)groupNode.Tag;
            int on = groupNode.Nodes.Cast<TreeNode>().Count(n => n.Checked);
            groupNode.Text = group.Name + (group.NeedsEngine ? " *" : "") + "（" + on + "/" + groupNode.Nodes.Count + "）";
            groupNode.Checked = on > 0;
            groupNode.ForeColor = on > 0 && on < groupNode.Nodes.Count ? HintText : SystemColors.WindowText;
        }

        private void OnNodeChecked(TreeViewEventArgs e)
        {
            if (_syncing)
            {
                return;
            }
            _syncing = true;
            try
            {
                if (e.Node.Tag is ExportGroup)
                {
                    foreach (TreeNode child in e.Node.Nodes)
                    {
                        child.Checked = e.Node.Checked;
                    }
                    UpdateGroupNode(e.Node);
                }
                else if (e.Node.Parent != null)
                {
                    UpdateGroupNode(e.Node.Parent);
                }
            }
            finally
            {
                _syncing = false;
            }
            UpdateLeadBoxes();
            UpdateColumnSummary();
        }

        private void SetAll(Func<ExportColumn, bool> on)
        {
            _syncing = true;
            _tree.BeginUpdate();
            try
            {
                foreach (TreeNode node in ColumnNodes)
                {
                    node.Checked = on((ExportColumn)node.Tag);
                }
                foreach (TreeNode group in GroupNodes)
                {
                    UpdateGroupNode(group);
                }
            }
            finally
            {
                _tree.EndUpdate();
                _syncing = false;
            }
            UpdateLeadBoxes();
            UpdateColumnSummary();
        }

        private void OnLeadBox(LeadName lead, bool on)
        {
            if (_syncing)
            {
                return;
            }
            _syncing = true;
            _tree.BeginUpdate();
            try
            {
                foreach (TreeNode group in GroupNodes.Where(g => ((ExportGroup)g.Tag).IsLeadGroup))
                {
                    foreach (TreeNode node in group.Nodes.Cast<TreeNode>().Where(n => ((ExportColumn)n.Tag).Lead == lead))
                    {
                        node.Checked = on;
                    }
                    UpdateGroupNode(group);
                }
            }
            finally
            {
                _tree.EndUpdate();
                _syncing = false;
            }
            UpdateLeadBoxes();
            UpdateColumnSummary();
        }

        // A lead box is ticked when the lead is on in every lead group, grey when in some.
        private void UpdateLeadBoxes()
        {
            List<ExportColumn> leadColumns = ColumnNodes.Where(n => ((ExportColumn)n.Tag).HasLead).Select(n => (ExportColumn)n.Tag).ToList();
            HashSet<ExportColumn> on = new HashSet<ExportColumn>(ColumnNodes.Where(n => n.Checked).Select(n => (ExportColumn)n.Tag));
            _syncing = true;
            try
            {
                foreach (KeyValuePair<LeadName, CheckBox> box in _leadBoxes)
                {
                    List<ExportColumn> ofLead = leadColumns.Where(c => c.Lead == box.Key).ToList();
                    int count = ofLead.Count(on.Contains);
                    box.Value.Enabled = ofLead.Count > 0;
                    box.Value.CheckState = count == 0 ? CheckState.Unchecked : count == ofLead.Count ? CheckState.Checked : CheckState.Indeterminate;
                }
                _leadRow.Enabled = leadColumns.Count > 0;
            }
            finally
            {
                _syncing = false;
            }
        }

        private void UpdateColumnSummary()
        {
            int total = ColumnNodes.Count();
            int on = ColumnNodes.Count(n => n.Checked);
            _columnSummary.Text = _keepFormat.Checked ? "保持模板格式：导出全部 " + total + " 列" : "已选 " + on + " / " + total + " 列";
            UpdateButtons();
        }

        // Keeps the switched-off columns and the output file of the kind the window shows.
        private void RememberColumns()
        {
            if (!_shownKind.HasValue)
            {
                return;
            }
            if (_tree.Nodes.Count > 0)
            {
                HashSet<string> off = _settings.Off(_shownKind.Value);
                off.Clear();
                foreach (TreeNode node in ColumnNodes.Where(n => !n.Checked))
                {
                    off.Add(((ExportColumn)node.Tag).Header);
                }
            }
            SetOutput(_shownKind.Value, _output.Text.Trim());
        }

        private void OnKindChanged()
        {
            if (_shownKind == Kind)
            {
                return;
            }
            RememberColumns();
            _output.Text = OutputFor(Kind);
            ShowColumns();
            ApplyFilter();
        }

        // ---------------------------------------------------------------- output file

        private string DefaultOutput(TestKind kind)
        {
            string folder = Directory.Exists(_folder.Text.Trim()) ? _folder.Text.Trim() : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(folder, kind == TestKind.Stress ? "export.xlsx" : "exportRest.xlsx");
        }

        private string OutputFor(TestKind kind)
        {
            string saved = kind == TestKind.Stress ? _settings.OutputStress : _settings.OutputRest;
            return saved.Length > 0 ? saved : DefaultOutput(kind);
        }

        private void SetOutput(TestKind kind, string file)
        {
            if (kind == TestKind.Stress)
            {
                _settings.OutputStress = file;
            }
            else
            {
                _settings.OutputRest = file;
            }
        }

        private void BrowseOutput()
        {
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Excel 工作簿 (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                OverwritePrompt = false,   // asked once more before the export
                Title = "导出到"
            })
            {
                string current = _output.Text.Trim();
                try
                {
                    if (current.Length > 0 && Directory.Exists(Path.GetDirectoryName(current)))
                    {
                        dialog.InitialDirectory = Path.GetDirectoryName(current);
                        dialog.FileName = Path.GetFileName(current);
                    }
                }
                catch (ArgumentException)
                {
                }
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _output.Text = dialog.FileName;
                }
            }
        }

        // ---------------------------------------------------------------- export

        private void StartExport()
        {
            if (Running)
            {
                return;
            }
            ExportLayout layout = LayoutOf(Kind);
            bool keepFormat = _keepFormat.Checked;
            // 保持模板格式 writes every column of the template.
            List<ExportColumn> columns = keepFormat && layout != null ? layout.Columns.ToList() : ChosenColumns();
            string output = _output.Text.Trim();
            string problem = CheckBeforeExport(layout, columns, ref output);
            if (problem != null)
            {
                MessageBox.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (output == null)
            {
                return;   // the user cancelled a question
            }
            _output.Text = output;
            SaveSettings();

            List<BspFile> files = _matches.ToList();
            _stop = false;
            _progress.Maximum = Math.Max(1, files.Count);
            _progress.Value = 0;
            _progressText.Text = "正在导出…";
            string kindName = Kind == TestKind.Stress ? "Stress" : "Rest";
            BatchLog.Info("Export (" + kindName + ") of " + files.Count + " file(s), "
                + (keepFormat ? "template format" : columns.Count + " column(s)") + ", to " + output);
            _worker = new Thread(() =>
            {
                ExportResult result = null;
                Exception failure = null;
                try
                {
                    result = BspExporter.Run(layout, columns, keepFormat, files, output,
                        (done, name) => BeginInvokeSafe(() => ShowProgress(done, files.Count, name)),
                        () => _stop);
                }
                catch (Exception ex)
                {
                    failure = ex;
                    BatchLog.Error("Export to " + output + " failed", ex);
                }
                BeginInvokeSafe(() => OnFinished(result, failure, output));
            })
            {
                IsBackground = true,
                Name = "Excel export"
            };
            // The Stress analyzer's code expects the UI-thread apartment it normally runs in.
            _worker.SetApartmentState(ApartmentState.STA);
            _worker.Start();
            UpdateButtons();
        }

        /// <summary>A reason not to start, or null; output becomes null when the user says no.</summary>
        private string CheckBeforeExport(ExportLayout layout, List<ExportColumn> columns, ref string output)
        {
            if (layout == null)
            {
                return "无法读取导出模板。";
            }
            if (_matches.Count == 0)
            {
                return "没有符合条件的分析结果。请检查数据文件夹、数据类型、检查时间和文件名条件，然后点“查找”。";
            }
            if (columns.Count == 0)
            {
                return "请至少选择一列。";
            }
            if (output.Length == 0)
            {
                return "请选择导出的 Excel 文件。";
            }
            try
            {
                output = Path.GetFullPath(output);
                if (!output.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    output += ".xlsx";
                }
                string folder = Path.GetDirectoryName(output);
                if (!Directory.Exists(folder))
                {
                    return "导出文件夹不存在：\n" + folder;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                return "导出文件名无效：\n" + output;
            }
            if (columns.Any(c => c.Group.NeedsEngine) && !StressEngineValues.IsAvailable)
            {
                if (MessageBox.Show(this,
                        "要导出的列中有“" + columns.First(c => c.Group.NeedsEngine).Group.Name + "”等需要运动分析引擎计算的列，但本程序旁没有运动分析程序 HyperQAnalysis.exe（请从启动器所在文件夹运行本程序）。\n\n这些列将为空。仍然导出吗？",
                        Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    output = null;
                    return null;
                }
            }
            if (File.Exists(output))
            {
                if (MessageBox.Show(this, "文件已存在，将被覆盖：\n" + output + "\n\n确定导出吗？", Text,
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                {
                    output = null;
                    return null;
                }
                try
                {
                    // Fails now, not after the whole export, when Excel has the file open.
                    using (new FileStream(output, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                    }
                }
                catch (IOException)
                {
                    return "无法写入文件，它可能已在 Excel 中打开。请关闭后再导出：\n" + output;
                }
                catch (UnauthorizedAccessException)
                {
                    return "没有写入该文件的权限：\n" + output;
                }
            }
            return null;
        }

        private void ShowProgress(int done, int total, string name)
        {
            _progress.Maximum = Math.Max(1, total);
            _progress.Value = Math.Min(done, _progress.Maximum);
            _progressText.Text = done < total
                ? "正在导出 " + (done + 1) + " / " + total + "：" + name
                : "正在写入 Excel 文件…";
        }

        private void OnFinished(ExportResult result, Exception failure, string output)
        {
            _worker = null;
            UpdateButtons();
            if (failure != null)
            {
                _progressText.Text = "导出失败";
                string message = failure is IOException || failure is UnauthorizedAccessException
                    ? "无法写入文件（它可能已在 Excel 中打开）：\n" + output + "\n\n" + failure.Message
                    : "导出失败：" + BspExporter.Innermost(failure) + "\n\n详情见日志：\n" + BatchLog.FilePath;
                MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (_closeWhenDone)
                {
                    Close();
                }
                return;
            }
            _progress.Value = _progress.Maximum;
            _progressText.Text = string.Format("已导出 {0} 行{1}{2}", result.Rows,
                result.SkippedFiles > 0 ? "，" + result.SkippedFiles + " 个文件未导出" : "",
                result.Cancelled ? "（已停止）" : "");
            if (_closeWhenDone)
            {
                Close();
                return;
            }
            string summary = (result.Cancelled ? "导出已停止，已处理的结果已保存。\n" : "导出完成。\n")
                + "共导出 " + result.Rows + " 行，文件：\n" + output;
            if (result.Problems.Count > 0)
            {
                using (ExportProblemsDialog dialog = new ExportProblemsDialog(summary, result, output))
                {
                    dialog.ShowDialog(this);
                }
            }
            else if (MessageBox.Show(this, summary + "\n\n现在打开该文件吗？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                OpenFile(this, output);
            }
        }

        public static void OpenFile(IWin32Window owner, string file)
        {
            try
            {
                Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "无法打开文件：\n" + file + "\n\n" + ex.Message, "导出Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateButtons()
        {
            bool running = Running;
            _top.Enabled = !running;
            _columnsPanel.Enabled = !running;
            // 保持模板格式 exports every column: the choice of columns does not apply.
            _tree.Enabled = !_keepFormat.Checked;
            _leadRow.Visible = !_keepFormat.Checked;
            foreach (Button button in _columnButtons.Controls.OfType<Button>())
            {
                button.Enabled = !_keepFormat.Checked;
            }
            _find.Enabled = !running;
            _export.Enabled = !running && _matches.Count > 0 && (_keepFormat.Checked ? ColumnNodes.Any() : ColumnNodes.Any(n => n.Checked));
            _stopButton.Enabled = running && !_stop;
            _openFile.Enabled = !running && File.Exists(_output.Text.Trim());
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

        private void SaveSettings()
        {
            _settings.Kind = Kind;
            _settings.DataFolder = _folder.Text.Trim();
            _settings.IncludeSubfolders = _subfolders.Checked;
            _settings.NamePattern = _pattern.Text.Trim();
            _settings.KeepFormat = _keepFormat.Checked;
            SetOutput(Kind, _output.Text.Trim());
            RememberColumns();
            _settings.Save();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (Running)
            {
                e.Cancel = true;
                if (MessageBox.Show(this, "导出仍在进行。停止导出并关闭窗口吗？\n（已处理的结果仍会保存。）", Text,
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    _stop = true;
                    _closeWhenDone = true;
                    _progressText.Text = "正在停止…";
                }
                return;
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
            ClientSize = new Size(1040, 760);
            MinimumSize = new Size(860, 620);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "导出Excel";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // ---- choices ----
            _top = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, Padding = new Padding(20, 16, 20, 4), Margin = Padding.Empty
            };
            _top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _stress = new RadioButton { Text = "运动", AutoSize = true, Margin = new Padding(0, 3, 24, 3) };
            _rest = new RadioButton { Text = "静息", AutoSize = true, Margin = new Padding(0, 3, 0, 3) };
            _stress.CheckedChanged += (s, e) => { if (_stress.Checked) OnKindChanged(); };
            _rest.CheckedChanged += (s, e) => { if (_rest.Checked) OnKindChanged(); };
            var kinds = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            kinds.Controls.Add(_stress);
            kinds.Controls.Add(_rest);
            AddRow("数据类型：", kinds, null);

            _folder = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _folder.Leave += (s, e) =>
            {
                if (!string.Equals(_folder.Text.Trim(), _foundIn ?? "", StringComparison.OrdinalIgnoreCase))
                {
                    Find();
                }
            };
            var browseFolder = SmallButton("浏览…");
            browseFolder.Click += (s, e) =>
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "选择数据文件夹（含 _bsp 分析结果）", ShowNewFolderButton = false })
                {
                    if (Directory.Exists(_folder.Text.Trim()))
                    {
                        dialog.SelectedPath = _folder.Text.Trim();
                    }
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        _folder.Text = dialog.SelectedPath;
                        Find();
                    }
                }
            };
            AddRow("数据文件夹：", _folder, browseFolder);
            _subfolders = new CheckBox { Text = "包含子文件夹", AutoSize = true, Margin = new Padding(0, 0, 0, 6) };
            _subfolders.CheckedChanged += (s, e) => Find();
            AddRow(null, _subfolders, null);

            _from = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", ShowCheckBox = true, Checked = false, Width = 130, Margin = new Padding(0, 3, 8, 3) };
            _to = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", ShowCheckBox = true, Checked = false, Width = 130, Margin = new Padding(0, 3, 8, 3) };
            _from.Value = DateTime.Today.AddMonths(-1);
            _to.Value = DateTime.Today;
            _from.ValueChanged += (s, e) => ApplyFilter();
            _to.ValueChanged += (s, e) => ApplyFilter();
            var range = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            range.Controls.Add(new Label { Text = "从", AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
            range.Controls.Add(_from);
            range.Controls.Add(new Label { Text = "至", AutoSize = true, Margin = new Padding(4, 6, 6, 0) });
            range.Controls.Add(_to);
            range.Controls.Add(new Label { Text = "（勾选日期框才生效；按测试时间筛选，含首尾两天）", AutoSize = true, ForeColor = HintText, Margin = new Padding(4, 6, 0, 0) });
            AddRow("检查时间：", range, null);

            _pattern = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _pattern.TextChanged += (s, e) => ApplyFilter();
            AddRow("文件名：", _pattern, null);
            AddRow(null, new Label
            {
                Text = "可用通配符 *（任意多个字符）和 ?（一个字符），如 张*、*-202609*；多个条件用 ; 分隔，符合任一条件即可；不含通配符时按“包含”匹配。留空为全部。",
                AutoSize = true, ForeColor = HintText, MaximumSize = new Size(820, 0), Margin = new Padding(0, 0, 0, 6)
            }, null);

            _output = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _output.TextChanged += (s, e) => UpdateButtons();
            var browseOutput = SmallButton("另存为…");
            browseOutput.Click += (s, e) => BrowseOutput();
            AddRow("导出到：", _output, browseOutput);

            _bySelection = new RadioButton { Text = "按所选列", AutoSize = true, Margin = new Padding(0, 3, 24, 3), Checked = true };
            _keepFormat = new RadioButton { Text = "保持模板格式", AutoSize = true, Margin = new Padding(0, 3, 12, 3) };
            _keepFormat.CheckedChanged += (s, e) => UpdateColumnSummary();
            var modes = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            modes.Controls.Add(_bySelection);
            modes.Controls.Add(_keepFormat);
            modes.Controls.Add(new Label
            {
                Text = "（保持模板格式：导出模板的全部列，表头、合并单元格和批注与模板相同，数值按中文格式写为文本，如 7分36秒、90.00%、290s）",
                AutoSize = true, ForeColor = HintText, MaximumSize = new Size(640, 0), Margin = new Padding(0, 6, 0, 0)
            });
            AddRow("导出方式：", modes, null);
            layout.Controls.Add(_top, 0, 0);

            // ---- find line ----
            var findLine = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Padding = new Padding(20, 8, 20, 8), Margin = Padding.Empty
            };
            _find = new Button { Text = "查找", AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(0, 0, 12, 0) };
            _find.Click += (s, e) => Find();
            _summary = new Label { AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
            findLine.Controls.Add(_find);
            findLine.Controls.Add(_summary);
            layout.Controls.Add(findLine, 0, 1);

            // ---- files | columns ----
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill, Margin = new Padding(20, 0, 20, 16), Orientation = Orientation.Vertical,
                SplitterWidth = 8, BackColor = Color.White
            };
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(229, 229, 229),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };
            _grid.RowTemplate.Height = 24;
            _grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "文件", FillWeight = 55 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "测试时间", FillWeight = 25 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "姓名", FillWeight = 20 });
            _grid.DoubleClick += (s, e) =>
            {
                if (_grid.CurrentRow != null && _grid.CurrentRow.Index < _matches.Count)
                {
                    Process.Start("explorer.exe", "/select,\"" + _matches[_grid.CurrentRow.Index].Path + "\"");
                }
            };
            split.Panel1.Controls.Add(_grid);

            _columnsPanel = new Panel { Dock = DockStyle.Fill };
            var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = Padding.Empty };
            columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _columnButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 4) };
            _columnButtons.Controls.Add(new Label { Text = "导出的列：", AutoSize = true, Margin = new Padding(0, 6, 8, 0) });
            var all = SmallButton("全选");
            all.Click += (s, e) => SetAll(c => true);
            var none = SmallButton("全不选");
            none.Click += (s, e) => SetAll(c => false);
            var expand = SmallButton("展开");
            expand.Click += (s, e) => _tree.ExpandAll();
            var collapse = SmallButton("折叠");
            collapse.Click += (s, e) => _tree.CollapseAll();
            foreach (Button b in new[] { all, none, expand, collapse })
            {
                b.Margin = new Padding(0, 0, 6, 0);
                _columnButtons.Controls.Add(b);
            }
            _columnSummary = new Label { AutoSize = true, Margin = new Padding(6, 6, 0, 0), ForeColor = HintText };
            _columnButtons.Controls.Add(_columnSummary);
            columns.Controls.Add(_columnButtons, 0, 0);

            _leadRow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 0, 0, 4) };
            _leadRow.Controls.Add(new Label { Text = "按导联：", AutoSize = true, Margin = new Padding(0, 4, 4, 0) });
            foreach (LeadName lead in ExportLeads.All)
            {
                LeadName captured = lead;
                var box = new CheckBox { Text = ExportLeads.Caption(lead), AutoSize = true, Margin = new Padding(0, 2, 6, 2) };
                box.CheckedChanged += (s, e) => OnLeadBox(captured, box.Checked);
                _leadBoxes.Add(lead, box);
                _leadRow.Controls.Add(box);
            }
            columns.Controls.Add(_leadRow, 0, 1);

            _tree = new CheckTreeView
            {
                Dock = DockStyle.Fill, CheckBoxes = true, ShowNodeToolTips = true, HideSelection = false,
                BorderStyle = BorderStyle.FixedSingle, FullRowSelect = false, ItemHeight = 22
            };
            _tree.AfterCheck += (s, e) => OnNodeChecked(e);
            columns.Controls.Add(_tree, 0, 2);
            columns.Controls.Add(new Label
            {
                Text = "勾选一组即选中该组的全部导联或列；展开后可单独选择。“按导联”在所有分导联的组中同时选择或取消该导联。",
                AutoSize = true, ForeColor = HintText, MaximumSize = new Size(480, 0), Margin = new Padding(0, 6, 0, 0)
            }, 0, 3);
            _columnNote = new Label { AutoSize = true, ForeColor = HintText, MaximumSize = new Size(480, 0), Margin = new Padding(0, 4, 0, 0) };
            columns.Controls.Add(_columnNote, 0, 4);
            _columnsPanel.Controls.Add(columns);
            split.Panel2.Controls.Add(_columnsPanel);
            layout.Controls.Add(split, 0, 2);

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
            _progressText = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 12, 0), AutoEllipsis = true, MaximumSize = new Size(560, 0) };
            bar.Controls.Add(_progressText, 0, 1);
            _export = BarButton("导出", 1, bar);
            _stopButton = BarButton("停止", 2, bar);
            _openFile = BarButton("打开文件", 3, bar);
            _close = BarButton("关闭", 4, bar);
            _export.Click += (s, e) => StartExport();
            _stopButton.Click += (s, e) =>
            {
                _stop = true;
                _stopButton.Enabled = false;
                _progressText.Text = "正在停止：当前文件完成后保存已导出的结果…";
            };
            _openFile.Click += (s, e) => OpenFile(this, _output.Text.Trim());
            _close.Click += (s, e) => Close();
            layout.Controls.Add(bar, 0, 3);

            Controls.Add(layout);
            AcceptButton = _export;
            CancelButton = _close;
            ResumeLayout(true);
            split.SplitterDistance = (int)(split.Width * 0.5);
            UpdateButtons();
        }

        private void AddRow(string caption, Control field, Control button)
        {
            int row = _top.RowCount++;
            _top.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (caption != null)
            {
                _top.Controls.Add(new Label { Text = caption, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 10, 0) }, 0, row);
            }
            _top.Controls.Add(field, 1, row);
            if (button != null)
            {
                _top.Controls.Add(button, 2, row);
            }
        }

        private static Button SmallButton(string text)
        {
            return new Button { Text = text, AutoSize = true, MinimumSize = new Size(80, 26), Margin = new Padding(0, 2, 0, 2) };
        }

        private static Button BarButton(string text, int column, TableLayoutPanel bar)
        {
            var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(8, 0, 0, 0) };
            bar.Controls.Add(button, column, 1);
            return button;
        }
    }

    /// <summary>The files that were not exported, or exported with empty cells, after an export.</summary>
    internal sealed class ExportProblemsDialog : Form
    {
        public ExportProblemsDialog(string summary, ExportResult result, string output)
        {
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Color.White;
            ClientSize = new Size(820, 480);
            MinimumSize = new Size(560, 360);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            Text = "导出Excel - 有问题的文件";

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var text = summary + "\n\n";
            if (result.SkippedFiles > 0)
            {
                text += result.SkippedFiles + " 个文件无法读取，未导出。";
            }
            if (result.PartialFiles > 0)
            {
                text += (result.SkippedFiles > 0 ? "\n" : "") + result.PartialFiles + " 处部分列无法计算，对应单元格留空。";
            }
            text += "\n下表也保存在导出文件的“" + BspExporter.ProblemSheet + "”工作表中。";
            var icon = new PictureBox { Image = SystemIcons.Warning.ToBitmap(), SizeMode = PictureBoxSizeMode.AutoSize, Margin = new Padding(0, 0, 12, 0) };
            var head = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Padding = new Padding(16, 16, 16, 8), Margin = Padding.Empty, Dock = DockStyle.Fill };
            head.Controls.Add(icon);
            head.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(720, 0) });
            layout.Controls.Add(head, 0, 0);

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, Margin = new Padding(16, 0, 16, 12),
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(229, 229, 229),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "文件", FillWeight = 35 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "结果", FillWeight = 12 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "问题", FillWeight = 53 });
            foreach (ExportProblem p in result.Problems)
            {
                int i = grid.Rows.Add(p.File, p.Skipped ? "未导出" : "部分列为空", p.Message);
                grid.Rows[i].Cells[2].ToolTipText = p.Message;
                if (p.Skipped)
                {
                    grid.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(196, 43, 28);
                }
            }
            layout.Controls.Add(grid, 0, 1);

            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(16, 10, 16, 12), Margin = Padding.Empty
            };
            var close = new Button { Text = "关闭", AutoSize = true, MinimumSize = new Size(88, 28), DialogResult = DialogResult.OK, Margin = new Padding(8, 0, 0, 0) };
            var open = new Button { Text = "打开导出文件", AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(8, 0, 0, 0), Enabled = File.Exists(output) };
            open.Click += (s, e) => ExportForm.OpenFile(this, output);
            var copy = new Button { Text = "复制列表", AutoSize = true, MinimumSize = new Size(88, 28), Margin = new Padding(8, 0, 0, 0) };
            copy.Click += (s, e) =>
            {
                Clipboard.SetText(string.Join(Environment.NewLine, result.Problems.Select(p =>
                    p.File + "\t" + (p.Skipped ? "未导出" : "部分列为空") + "\t" + p.Message)));
            };
            bar.Controls.Add(close);
            bar.Controls.Add(open);
            bar.Controls.Add(copy);
            layout.Controls.Add(bar, 0, 2);
            Controls.Add(layout);
            AcceptButton = close;
            CancelButton = close;
        }
    }
}

namespace HyperQBatch.Export
{
    /// <summary>
    /// A TreeView with check boxes that ignores the double-click on a check box: the native
    /// control toggles the box twice but reports only one AfterCheck, so the box and the
    /// group counts would disagree.
    /// </summary>
    internal sealed class CheckTreeView : System.Windows.Forms.TreeView
    {
        private const int WM_LBUTTONDBLCLK = 0x0203;

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            if (m.Msg == WM_LBUTTONDBLCLK)
            {
                System.Windows.Forms.TreeViewHitTestInfo hit = HitTest(PointToClient(System.Windows.Forms.Cursor.Position));
                if (hit.Location == System.Windows.Forms.TreeViewHitTestLocations.StateImage)
                {
                    m.Result = System.IntPtr.Zero;
                    return;
                }
            }
            base.WndProc(ref m);
        }
    }
}
