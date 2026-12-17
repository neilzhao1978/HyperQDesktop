using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// Displays the embedded AddedFeatures.txt change log in a resizable master-detail view
    /// with ascending/descending date ordering and keyword filtering.
    /// </summary>
    public class FeatureAdditionsForm : Form
    {
        private static readonly Color BorderColor = Color.FromArgb(224, 231, 240);
        private static readonly Color DividerColor = Color.FromArgb(212, 221, 232);
        private static readonly Color SelectionBackColor = Color.FromArgb(224, 237, 251);
        private static readonly Color AlternatingRowColor = Color.FromArgb(250, 252, 254);

        private readonly List<FeatureLogEntry> allEntries;
        private readonly string fallbackText;
        private readonly List<int> entryOffsets = new List<int>();
        private List<FeatureLogEntry> displayedEntries = new List<FeatureLogEntry>();
        private bool sortDescending = true;
        private bool updatingSelection;

        private Font dateFont;
        private Font titleFont;
        private Font detailFont;
        private Font dividerFont;

        private Label subtitleLabel;
        private RadioButton sortDescRadio;
        private RadioButton sortAscRadio;
        private TextBox searchBox;
        private Button clearSearchButton;
        private DataGridView indexGrid;
        private DataGridViewTextBoxColumn dateColumn;
        private RichTextBox logView;
        private Label statusLabel;

        public FeatureAdditionsForm()
            : this(FeatureLogParser.LoadEmbeddedText())
        {
        }

        internal FeatureAdditionsForm(string rawContent)
        {
            if (rawContent == null)
            {
                allEntries = new List<FeatureLogEntry>();
                fallbackText = "AddedFeatures.txt not found.";
            }
            else
            {
                allEntries = FeatureLogParser.Parse(rawContent);
                fallbackText = rawContent.Replace("\r\n", "\n").Replace("\r", "\n");
            }

            InitializeComponent();
            UpdateSubtitle();
            RefreshView();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dateFont?.Dispose();
                titleFont?.Dispose();
                detailFont?.Dispose();
                dividerFont?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = UserManagementStyle.Text;
            BackColor = UserManagementStyle.Background;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960, 680);
            MinimumSize = new Size(720, 480);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FeatureAdditionsForm";
            Text = "Feature Additions";

            dateFont = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            titleFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            detailFont = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Regular);
            dividerFont = new Font("Microsoft YaHei UI", 8F, FontStyle.Regular);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildToolbar(), 0, 1);
            root.Controls.Add(BuildBody(), 0, 2);
            root.Controls.Add(BuildFooter(), 0, 3);

            Controls.Add(root);
            ResumeLayout(false);
        }

        private Control BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = Padding.Empty
            };
            header.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor))
                {
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
                }
            };

            var titleLabel = new Label
            {
                Text = "Feature Additions · 功能更新日志",
                Font = new Font(Font.FontFamily, 16F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent,
                Location = new Point(22, 12),
                AutoSize = true
            };

            subtitleLabel = new Label
            {
                ForeColor = UserManagementStyle.Muted,
                Location = new Point(24, 48),
                AutoSize = true
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            return header;
        }

        private Control BuildToolbar()
        {
            var toolbar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UserManagementStyle.Background,
                Padding = new Padding(20, 10, 20, 6),
                Margin = Padding.Empty
            };
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var sortPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            var sortLabel = new Label
            {
                Text = "排序方式：",
                AutoSize = true,
                ForeColor = UserManagementStyle.Muted,
                Margin = new Padding(0, 7, 6, 0)
            };

            sortDescRadio = new RadioButton
            {
                Name = "sortDescRadio",
                Text = "按日期降序（最新在前）",
                AutoSize = true,
                Checked = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 16, 0)
            };
            sortDescRadio.CheckedChanged += SortRadio_CheckedChanged;

            sortAscRadio = new RadioButton
            {
                Name = "sortAscRadio",
                Text = "按日期升序（最早在前）",
                AutoSize = true,
                Checked = false,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 0)
            };
            sortAscRadio.CheckedChanged += SortRadio_CheckedChanged;

            sortPanel.Controls.Add(sortLabel);
            sortPanel.Controls.Add(sortDescRadio);
            sortPanel.Controls.Add(sortAscRadio);

            var searchPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            var searchLabel = new Label
            {
                Text = "筛选：",
                AutoSize = true,
                ForeColor = UserManagementStyle.Muted,
                Margin = new Padding(0, 7, 4, 0)
            };

            searchBox = new TextBox
            {
                Name = "searchBox",
                Width = 210,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 4, 6, 0)
            };
            searchBox.TextChanged += SearchBox_TextChanged;

            clearSearchButton = new Button
            {
                Name = "clearSearchButton",
                Text = "清除",
                AutoSize = true,
                MinimumSize = new Size(56, 26),
                Height = 26,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = UserManagementStyle.Text,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                Enabled = false,
                Margin = new Padding(0, 3, 0, 0)
            };
            clearSearchButton.FlatAppearance.BorderColor = Color.FromArgb(210, 220, 231);
            clearSearchButton.Click += (s, e) =>
            {
                searchBox.Clear();
                searchBox.Focus();
            };

            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchBox);
            searchPanel.Controls.Add(clearSearchButton);

            toolbar.Controls.Add(sortPanel, 0, 0);
            toolbar.Controls.Add(searchPanel, 1, 0);
            return toolbar;
        }

        private Control BuildBody()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 4, 20, 14),
                Margin = Padding.Empty
            };

            var split = new SplitContainer
            {
                Size = new Size(920, 460),
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 10,
                BackColor = UserManagementStyle.Background
            };
            split.Panel1MinSize = 240;
            split.Panel2MinSize = 320;
            split.SplitterDistance = 360;

            // Left card: Date + Summary index
            var leftCard = CreateCardPanel();
            indexGrid = new DataGridView
            {
                Name = "indexGrid",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = UserManagementStyle.Background,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            UserManagementStyle.StyleGridHeader(indexGrid);
            indexGrid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            indexGrid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            indexGrid.DefaultCellStyle.SelectionBackColor = SelectionBackColor;
            indexGrid.DefaultCellStyle.SelectionForeColor = UserManagementStyle.Text;
            indexGrid.AlternatingRowsDefaultCellStyle.BackColor = AlternatingRowColor;
            indexGrid.RowTemplate.Height = 34;

            dateColumn = new DataGridViewTextBoxColumn
            {
                Name = "dateColumn",
                HeaderText = "日期 ▼",
                FillWeight = 33,
                MinimumWidth = 104,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            var titleColumn = new DataGridViewTextBoxColumn
            {
                Name = "titleColumn",
                HeaderText = "更新摘要",
                FillWeight = 67,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            indexGrid.Columns.Add(dateColumn);
            indexGrid.Columns.Add(titleColumn);
            indexGrid.ColumnHeaderMouseClick += IndexGrid_ColumnHeaderMouseClick;
            indexGrid.SelectionChanged += IndexGrid_SelectionChanged;
            leftCard.Controls.Add(indexGrid);

            // Right card: Full formatted change log
            var rightCard = CreateCardPanel();
            rightCard.Padding = new Padding(16, 12, 12, 12);
            logView = new RichTextBox
            {
                Name = "logView",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = UserManagementStyle.Text,
                Font = detailFont,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
                DetectUrls = false,
                HideSelection = false
            };
            rightCard.Controls.Add(logView);

            split.Panel1.Controls.Add(leftCard);
            split.Panel2.Controls.Add(rightCard);
            container.Controls.Add(split);
            return container;
        }

        private Control BuildFooter()
        {
            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10),
                Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor))
                {
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                }
            };

            statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = UserManagementStyle.Muted,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var closeButton = new Button
            {
                Name = "closeButton",
                Text = "关闭",
                DialogResult = DialogResult.OK,
                Margin = Padding.Empty
            };
            UserManagementStyle.StyleButton(closeButton, primary: true);

            AcceptButton = closeButton;
            CancelButton = closeButton;

            footer.Controls.Add(statusLabel, 0, 0);
            footer.Controls.Add(closeButton, 1, 0);
            return footer;
        }

        private static Panel CreateCardPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1)
            };
            panel.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
            return panel;
        }

        private void UpdateSubtitle()
        {
            if (allEntries.Count == 0)
            {
                subtitleLabel.Text = "暂无可解析的更新记录";
                return;
            }

            DateTime earliest = allEntries.Min(e => e.Date);
            DateTime latest = allEntries.Max(e => e.Date);
            subtitleLabel.Text = string.Format(
                "自 {0:yyyy-MM-dd} 至 {1:yyyy-MM-dd} · 共 {2} 条更新记录（点击左侧列表可快速定位）",
                earliest, latest, allEntries.Count);
        }

        private void SortRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton radio) || !radio.Checked)
            {
                return;
            }

            bool nextDescending = radio == sortDescRadio;
            if (sortDescending == nextDescending)
            {
                return;
            }

            sortDescending = nextDescending;
            RefreshView();
        }

        private void IndexGrid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex != 0)
            {
                return;
            }

            sortDescending = !sortDescending;
            sortDescRadio.Checked = sortDescending;
            sortAscRadio.Checked = !sortDescending;
            RefreshView();
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            clearSearchButton.Enabled = !string.IsNullOrEmpty(searchBox.Text);
            RefreshView();
        }

        private void IndexGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (updatingSelection || indexGrid.SelectedRows.Count == 0)
            {
                return;
            }

            int rowIndex = indexGrid.SelectedRows[0].Index;
            if (rowIndex < 0 || rowIndex >= entryOffsets.Count)
            {
                return;
            }

            int offset = entryOffsets[rowIndex];
            ScrollLogToOffset(offset);
        }

        private void ScrollLogToOffset(int charOffset)
        {
            if (charOffset < 0 || charOffset > logView.TextLength)
            {
                return;
            }

            // Jump to the bottom first, then up to charOffset so the target header lands at the top of the viewport.
            logView.SelectionStart = logView.TextLength;
            logView.SelectionLength = 0;
            logView.ScrollToCaret();

            logView.SelectionStart = charOffset;
            logView.SelectionLength = 0;
            logView.ScrollToCaret();
        }

        private void RefreshView()
        {
            dateColumn.HeaderText = sortDescending ? "日期 ▼" : "日期 ▲";

            string keyword = searchBox.Text;
            IEnumerable<FeatureLogEntry> filtered = allEntries.Where(entry => entry.Matches(keyword));
            displayedEntries = FeatureLogParser.SortByDate(filtered, sortDescending);

            updatingSelection = true;
            try
            {
                indexGrid.Rows.Clear();
                foreach (FeatureLogEntry entry in displayedEntries)
                {
                    indexGrid.Rows.Add(entry.FormattedDate, entry.Title);
                }

                RenderLogView();

                if (indexGrid.Rows.Count > 0)
                {
                    indexGrid.Rows[0].Selected = true;
                }
            }
            finally
            {
                updatingSelection = false;
            }

            UpdateStatus();
        }

        private void RenderLogView()
        {
            entryOffsets.Clear();
            logView.Clear();

            if (allEntries.Count == 0)
            {
                logView.SelectionFont = detailFont;
                logView.SelectionColor = UserManagementStyle.Text;
                logView.AppendText(fallbackText ?? string.Empty);
                return;
            }

            if (displayedEntries.Count == 0)
            {
                logView.SelectionFont = detailFont;
                logView.SelectionColor = UserManagementStyle.Muted;
                logView.AppendText("未找到与当前筛选条件匹配的更新记录。");
                return;
            }

            for (int i = 0; i < displayedEntries.Count; i++)
            {
                FeatureLogEntry entry = displayedEntries[i];
                entryOffsets.Add(logView.TextLength);

                // Date tag
                logView.SelectionIndent = 0;
                logView.SelectionFont = dateFont;
                logView.SelectionColor = UserManagementStyle.Accent;
                logView.AppendText(entry.FormattedDate);

                // Title
                logView.SelectionFont = titleFont;
                logView.SelectionColor = UserManagementStyle.Text;
                logView.AppendText("  " + entry.Title + Environment.NewLine);

                // Details
                if (entry.Details.Count > 0)
                {
                    logView.SelectionIndent = 18;
                    logView.SelectionFont = detailFont;
                    logView.SelectionColor = UserManagementStyle.Text;
                    for (int d = 0; d < entry.Details.Count; d++)
                    {
                        logView.AppendText(entry.Details[d] + Environment.NewLine);
                    }
                }

                // Divider between entries
                if (i < displayedEntries.Count - 1)
                {
                    logView.SelectionIndent = 0;
                    logView.SelectionFont = dividerFont;
                    logView.SelectionColor = DividerColor;
                    logView.AppendText("────────────────────────────────────────────────────────────────" + Environment.NewLine + Environment.NewLine);
                }
            }

            logView.SelectionStart = 0;
            logView.SelectionLength = 0;
            logView.ScrollToCaret();
        }

        private void UpdateStatus()
        {
            if (allEntries.Count == 0)
            {
                statusLabel.Text = "未加载到更新日志";
            }
            else if (displayedEntries.Count == allEntries.Count)
            {
                statusLabel.Text = string.Format(
                    "共 {0} 条更新记录 · 当前排序：{1}",
                    allEntries.Count,
                    sortDescending ? "按日期降序（最新在前）" : "按日期升序（最早在前）");
            }
            else
            {
                statusLabel.Text = string.Format(
                    "筛选结果：{0} / {1} 条更新记录 · 当前排序：{2}",
                    displayedEntries.Count,
                    allEntries.Count,
                    sortDescending ? "按日期降序（最新在前）" : "按日期升序（最早在前）");
            }
        }
    }
}
