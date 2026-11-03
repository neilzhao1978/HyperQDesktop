using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 设置 → 数据管理 → 运动波形管理 / 静息波形管理: the waveform names one analyzer's print
    /// window offers in its lead table (WaveformCatalog, table waveform in user.db). The list
    /// is on the left in the order the dropdown shows it; the selected name is edited on the
    /// right. 新增波形 starts a new entry, 上移 / 下移 change the order. Every change goes to the
    /// database at once, and the print window reads the list each time it opens. Built like
    /// MedicineEditor.
    /// </summary>
    public class WaveformEditor : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(WaveformEditor));

        private readonly string databaseFile;
        private readonly string testType;
        private List<WaveformCatalog.Waveform> waveforms = new List<WaveformCatalog.Waveform>();
        // The waveform in the edit card; Id 0 is a new one.
        private WaveformCatalog.Waveform editing;
        private bool filling;

        private Label waveformCount;
        private DataGridView grid;
        private Label editTitle;
        private TextBox nameBox;
        private Button saveButton;
        private Button addButton;
        private Button deleteButton;
        private Button upButton;
        private Button downButton;

        public WaveformEditor(string testType) : this(DbConn.DBFile, testType)
        {
        }

        internal WaveformEditor(string databaseFile, string testType)
        {
            this.databaseFile = databaseFile;
            this.testType = testType;
            editing = NewWaveform();
            InitializeComponent();
        }

        private static string Res(string name)
        {
            return UserManagementResources.Get(name);
        }

        private bool IsStress => testType == WaveformCatalog.STRESS;

        private WaveformCatalog.Waveform NewWaveform()
        {
            return new WaveformCatalog.Waveform { TestType = testType, Name = "" };
        }

        private void WaveformEditor_Load(object sender, EventArgs e)
        {
            WaveformCatalog.EnsureTable(databaseFile);
            Reload(0);
        }

        // Reloads the list and selects the waveform with that id (0: none, a new entry).
        private void Reload(long selectId)
        {
            try
            {
                waveforms = WaveformCatalog.Load(databaseFile, testType);
                addButton.Enabled = true;
            }
            catch (Exception ex)
            {
                _log.Error("Loading the " + testType + " waveform list from " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(Res("WaveformLoadFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                waveforms = new List<WaveformCatalog.Waveform>();
                addButton.Enabled = false;
            }
            filling = true;
            grid.Rows.Clear();
            foreach (WaveformCatalog.Waveform waveform in waveforms)
            {
                int index = grid.Rows.Add(waveform.SortOrder, waveform.Name);
                grid.Rows[index].Tag = waveform;
            }
            grid.ClearSelection();
            filling = false;
            waveformCount.Text = string.Format(Res("WaveformCount"), waveforms.Count);
            DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => selectId != 0 && ((WaveformCatalog.Waveform)r.Tag).Id == selectId);
            if (row != null)
            {
                row.Selected = true;
                grid.CurrentCell = row.Cells[1];
                Edit((WaveformCatalog.Waveform)row.Tag);
            }
            else
            {
                Edit(NewWaveform());
            }
        }

        private void Edit(WaveformCatalog.Waveform waveform)
        {
            editing = waveform;
            filling = true;
            nameBox.Text = waveform.Name ?? "";
            filling = false;
            editTitle.Text = Res(waveform.Id == 0 ? "WaveformAdd" : "WaveformEdit");
            saveButton.Enabled = false;
            int index = waveforms.IndexOf(waveform);
            deleteButton.Enabled = waveform.Id != 0;
            upButton.Enabled = index > 0;
            downButton.Enabled = index >= 0 && index < waveforms.Count - 1;
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (filling) return;
            if (grid.SelectedRows.Count == 1)
            {
                Edit((WaveformCatalog.Waveform)grid.SelectedRows[0].Tag);
            }
        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {
            if (filling) return;
            saveButton.Enabled = nameBox.Text.Trim().Length > 0 && nameBox.Text.Trim() != (editing.Name ?? "");
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            grid.ClearSelection();
            Edit(NewWaveform());
            nameBox.Focus();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            if (name.Length == 0) return;
            if (WaveformCatalog.IsDuplicate(waveforms, editing, name))
            {
                MessageBox.Show(this, Res("WaveformDuplicate"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string before = editing.Name;
                editing.Name = name;
                WaveformCatalog.Save(databaseFile, editing);
                _log.Info(testType + " waveform " + (string.IsNullOrEmpty(before) ? "added: " : "renamed from '" + before + "' to ") +
                    "'" + name + "' by '" + Program.currentUser?.TelNum + "'");
                Reload(editing.Id);
            }
            catch (Exception ex)
            {
                _log.Error("Saving the " + testType + " waveform '" + name + "' failed", ex);
                MessageBox.Show(this, string.Format(Res("WaveformSaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Reload(editing.Id);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (editing.Id == 0) return;
            if (MessageBox.Show(this, string.Format(Res("WaveformDeleteConfirm"), editing.Name), Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                WaveformCatalog.Delete(databaseFile, editing.Id);
                _log.Info(testType + " waveform deleted: '" + editing.Name + "' by '" + Program.currentUser?.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Deleting the " + testType + " waveform '" + editing.Name + "' failed", ex);
                MessageBox.Show(this, string.Format(Res("WaveformSaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Reload(0);
        }

        private void MoveSelected(int offset)
        {
            int index = waveforms.IndexOf(editing);
            int target = index + offset;
            if (index < 0 || target < 0 || target >= waveforms.Count) return;
            WaveformCatalog.Waveform moved = waveforms[index];
            waveforms[index] = waveforms[target];
            waveforms[target] = moved;
            try
            {
                WaveformCatalog.SaveOrder(databaseFile, waveforms);
            }
            catch (Exception ex)
            {
                _log.Error("Saving the " + testType + " waveform order failed", ex);
                MessageBox.Show(this, string.Format(Res("WaveformSaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Reload(moved.Id);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = UserManagementStyle.Text;
            BackColor = UserManagementStyle.Background;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(760, 540);
            MinimumSize = new Size(680, 480);
            Name = "WaveformEditor";
            Text = Res(IsStress ? "WaveformStressTitle" : "WaveformRestTitle");
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            header.Controls.Add(new Label
            {
                Text = Text, Font = new Font(Font.FontFamily, 19F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, Location = new Point(24, 12), AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = Res(IsStress ? "WaveformStressSubtitle" : "WaveformRestSubtitle"), ForeColor = UserManagementStyle.Muted,
                Location = new Point(26, 53), AutoSize = true
            });
            layout.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));

            var list = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 16, 0)
            };
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            waveformCount = new Label
            {
                Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
            };
            list.Controls.Add(waveformCount, 0, 0);
            grid = new DataGridView
            {
                Name = "waveformGrid", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = UserManagementStyle.Background,
                EnableHeadersVisualStyles = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 38, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                TabIndex = 0
            };
            UserManagementStyle.StyleGridHeader(grid);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 237, 251);
            grid.DefaultCellStyle.SelectionForeColor = UserManagementStyle.Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 254);
            grid.RowTemplate.Height = 34;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderColumn", HeaderText = Res("WaveformOrder"), FillWeight = 22 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "nameColumn", HeaderText = Res("WaveformName"), FillWeight = 78 });
            grid.SelectionChanged += grid_SelectionChanged;
            list.Controls.Add(grid, 0, 1);
            list.Controls.Add(new Label
            {
                Text = Res("WaveformSelectionHelp"), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, ForeColor = UserManagementStyle.Muted
            }, 0, 2);
            body.Controls.Add(list, 0, 0);

            var editCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6,
                BackColor = Color.White, Padding = new Padding(18), Margin = Padding.Empty
            };
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            editCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            editTitle = new Label { Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            editCard.Controls.Add(editTitle, 0, 0);
            editCard.Controls.Add(new Label { Text = Res("WaveformName"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
            nameBox = new TextBox
            {
                Name = "nameBox", Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle,
                MaxLength = WaveformCatalog.MAX_NAME_LENGTH, AccessibleName = Res("WaveformName"), TabIndex = 1
            };
            nameBox.TextChanged += nameBox_TextChanged;
            editCard.Controls.Add(nameBox, 0, 2);
            editCard.Controls.Add(new Label
            {
                Text = Res("WaveformHelp"), Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted
            }, 0, 3);
            saveButton = new Button { Name = "saveWaveform", Text = Res("Save"), Enabled = false, TabIndex = 2, Anchor = AnchorStyles.Left };
            UserManagementStyle.StyleButton(saveButton, true);
            saveButton.Click += saveButton_Click;
            editCard.Controls.Add(saveButton, 0, 5);
            body.Controls.Add(editCard, 1, 0);
            layout.Controls.Add(body, 0, 1);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var left = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = Padding.Empty };
            addButton = CreateFooterButton("addWaveform", Res("WaveformAddButton"), 3, addButton_Click);
            deleteButton = CreateFooterButton("deleteWaveform", Res("WaveformDeleteButton"), 4, deleteButton_Click);
            upButton = CreateFooterButton("moveWaveformUp", Res("WaveformUp"), 5, (s, e) => MoveSelected(-1));
            downButton = CreateFooterButton("moveWaveformDown", Res("WaveformDown"), 6, (s, e) => MoveSelected(1));
            left.Controls.AddRange(new Control[] { addButton, deleteButton, upButton, downButton });
            footer.Controls.Add(left, 0, 0);
            var closeButton = new Button
            {
                Name = "closeWaveforms", Text = Res("Close"), DialogResult = DialogResult.Cancel, TabIndex = 7, Margin = Padding.Empty
            };
            UserManagementStyle.StyleButton(closeButton);
            footer.Controls.Add(closeButton, 1, 0);
            layout.Controls.Add(footer, 0, 2);

            CancelButton = closeButton;
            Controls.Add(layout);
            Load += WaveformEditor_Load;
            ResumeLayout(false);
        }

        private static Button CreateFooterButton(string name, string text, int tabIndex, EventHandler click)
        {
            var button = new Button { Name = name, Text = text, TabIndex = tabIndex, Margin = new Padding(0, 0, 8, 0) };
            UserManagementStyle.StyleButton(button);
            button.Click += click;
            return button;
        }
    }
}
