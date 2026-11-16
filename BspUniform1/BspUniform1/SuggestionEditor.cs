using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 设置 → 建议管理: the suggestions of the analyzers' 显示建议>> list (SuggestionCatalog,
    /// table suggestion in user.db), one list each for 运动负荷 (STRESS) and 静息 (REST). The
    /// list of the chosen test type is on the left, in the order the print window shows it
    /// (上移 / 下移 change it); the selected suggestion is edited on the right, and 新增建议
    /// starts a new one there. Every change goes to the database at once; an analyzer reads
    /// the list each time 显示建议>> opens it. Built like MedicineEditor.
    /// </summary>
    public class SuggestionEditor : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(SuggestionEditor));

        private readonly string databaseFile;
        private List<SuggestionCatalog.Suggestion> suggestions = new List<SuggestionCatalog.Suggestion>();
        // The suggestion in the edit card; Id 0 is a new one.
        private SuggestionCatalog.Suggestion editing = new SuggestionCatalog.Suggestion();
        private bool filling;

        private ComboBox listTestType;
        private Label suggestionCount;
        private DataGridView grid;
        private Label editTitle;
        private ComboBox editTestType;
        private ComboBox typeBox;
        private TextBox descriptionBox;
        private Button saveButton;
        private Button addButton;
        private Button deleteButton;
        private Button upButton;
        private Button downButton;

        public SuggestionEditor() : this(DbConn.DBFile)
        {
        }

        internal SuggestionEditor(string databaseFile)
        {
            this.databaseFile = databaseFile;
            InitializeComponent();
        }

        private static string Res(string name)
        {
            return UserManagementResources.Get(name);
        }

        // The combo boxes list 运动负荷 then 静息.
        private static string TestTypeAt(int index)
        {
            return index == 1 ? SuggestionCatalog.REST : SuggestionCatalog.STRESS;
        }

        private static int IndexOf(string testType)
        {
            return testType == SuggestionCatalog.REST ? 1 : 0;
        }

        private string ListedTestType => TestTypeAt(listTestType.SelectedIndex);

        private List<SuggestionCatalog.Suggestion> Listed =>
            suggestions.Where(s => s.TestType == ListedTestType).OrderBy(s => s.SortOrder).ThenBy(s => s.Id).ToList();

        private void SuggestionEditor_Load(object sender, EventArgs e)
        {
            SuggestionCatalog.EnsureTable(databaseFile);
            Reload(0);
        }

        // Reloads the list and selects the suggestion with that id (0: none, a new entry).
        private void Reload(long selectId)
        {
            try
            {
                suggestions = SuggestionCatalog.Load(databaseFile);
                addButton.Enabled = true;
            }
            catch (Exception ex)
            {
                _log.Error("Loading the suggestion list from " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(Res("SuggestionLoadFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                suggestions = new List<SuggestionCatalog.Suggestion>();
                addButton.Enabled = false;
            }
            FillGrid(selectId);
        }

        private void FillGrid(long selectId)
        {
            List<SuggestionCatalog.Suggestion> listed = Listed;
            filling = true;
            grid.Rows.Clear();
            foreach (SuggestionCatalog.Suggestion suggestion in listed)
            {
                int index = grid.Rows.Add(suggestion.Type, suggestion.Description);
                grid.Rows[index].Tag = suggestion;
            }
            grid.ClearSelection();
            typeBox.Items.Clear();
            typeBox.Items.AddRange(suggestions.Select(s => s.Type).Where(t => t.Length > 0)
                .Distinct().Cast<object>().ToArray());
            // Offered even with no such row: STRESS rows of this type are the ECG conclusions of
            // the Sprint_WH print form (1、ECG运动负荷试验检测结论 → 显示结论).
            if (!typeBox.Items.Contains(SuggestionCatalog.ECG_CONCLUSION_TYPE))
            {
                typeBox.Items.Add(SuggestionCatalog.ECG_CONCLUSION_TYPE);
            }
            filling = false;
            suggestionCount.Text = string.Format(Res("SuggestionCount"), listed.Count);
            DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => selectId != 0 && ((SuggestionCatalog.Suggestion)r.Tag).Id == selectId);
            if (row != null)
            {
                row.Selected = true;
                grid.CurrentCell = row.Cells[0];
                Edit((SuggestionCatalog.Suggestion)row.Tag);
            }
            else
            {
                Edit(new SuggestionCatalog.Suggestion { TestType = ListedTestType });
            }
        }

        private void Edit(SuggestionCatalog.Suggestion suggestion)
        {
            editing = suggestion;
            filling = true;
            editTestType.SelectedIndex = IndexOf(suggestion.TestType);
            typeBox.Text = suggestion.Type ?? "";
            descriptionBox.Text = suggestion.Description ?? "";
            filling = false;
            editTitle.Text = Res(suggestion.Id == 0 ? "SuggestionAdd" : "SuggestionEdit");
            deleteButton.Enabled = suggestion.Id != 0;
            int position = Listed.FindIndex(s => s.Id == suggestion.Id);
            upButton.Enabled = suggestion.Id != 0 && position > 0;
            downButton.Enabled = suggestion.Id != 0 && position >= 0 && position < Listed.Count - 1;
            UpdateSaveButton();
        }

        private void UpdateSaveButton()
        {
            saveButton.Enabled = addButton.Enabled && descriptionBox.Text.Trim().Length > 0;
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!filling && grid.SelectedRows.Count > 0)
            {
                Edit((SuggestionCatalog.Suggestion)grid.SelectedRows[0].Tag);
            }
        }

        private void listTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!filling)
            {
                FillGrid(0);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            grid.ClearSelection();
            Edit(new SuggestionCatalog.Suggestion { TestType = ListedTestType });
            descriptionBox.Focus();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            string type = typeBox.Text.Trim();
            string description = descriptionBox.Text.Trim();
            string testType = TestTypeAt(editTestType.SelectedIndex);
            if (description.Length == 0)
            {
                MessageBox.Show(this, Res("SuggestionEnterDescription"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (type.Length > SuggestionCatalog.MAX_TYPE_LENGTH || description.Length > SuggestionCatalog.MAX_DESCRIPTION_LENGTH)
            {
                MessageBox.Show(this, Res("SuggestionTooLong"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (suggestions.Any(s => s.Id != editing.Id && s.TestType == testType && s.Description == description))
            {
                MessageBox.Show(this, Res("SuggestionDuplicate"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var suggestion = new SuggestionCatalog.Suggestion
            {
                Id = editing.Id, Type = type, Description = description, TestType = testType, SortOrder = editing.SortOrder
            };
            if (editing.Id != 0 && editing.TestType != testType)
            {
                // Moved to the other test type's list: it goes to the end there.
                suggestion.SortOrder = suggestions.Where(s => s.TestType == testType).Select(s => s.SortOrder).DefaultIfEmpty(0).Max() + 1;
            }
            try
            {
                SuggestionCatalog.Save(databaseFile, suggestion);
                _log.Info((editing.Id == 0 ? "Suggestion added" : "Suggestion " + editing.Id + " changed") +
                    " (" + testType + ", " + type + "): '" + description + "' by '" + Program.currentUser?.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Saving a suggestion failed", ex);
                MessageBox.Show(this, string.Format(Res("SaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            filling = true;
            listTestType.SelectedIndex = IndexOf(testType);
            filling = false;
            Reload(suggestion.Id);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (editing.Id == 0)
            {
                return;
            }
            if (MessageBox.Show(this, string.Format(Res("SuggestionDeleteConfirm"), editing.Description), Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                SuggestionCatalog.Delete(databaseFile, editing.Id);
                _log.Info("Suggestion " + editing.Id + " deleted (" + editing.TestType + "): '" + editing.Description +
                    "' by '" + Program.currentUser?.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Deleting suggestion " + editing.Id + " failed", ex);
                MessageBox.Show(this, string.Format(Res("DeleteFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Reload(0);
        }

        private void MoveSelected(int step)
        {
            List<SuggestionCatalog.Suggestion> listed = Listed;
            int position = listed.FindIndex(s => s.Id == editing.Id);
            int target = position + step;
            if (position < 0 || target < 0 || target >= listed.Count)
            {
                return;
            }
            try
            {
                SuggestionCatalog.Swap(databaseFile, listed[position], listed[target]);
            }
            catch (Exception ex)
            {
                _log.Error("Moving suggestion " + editing.Id + " failed", ex);
                MessageBox.Show(this, string.Format(Res("SaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Reload(editing.Id);
        }

        private void grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && editing.Id != 0)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                deleteButton_Click(sender, e);
            }
        }

        private Button CreateButton(string name, string resource, int tabIndex, EventHandler click, bool primary = false)
        {
            var button = new Button { Name = name, Text = Res(resource), Enabled = false, TabIndex = tabIndex };
            UserManagementStyle.StyleButton(button, primary);
            button.Click += click;
            return button;
        }

        private ComboBox CreateTestTypeBox(string name, int tabIndex)
        {
            var box = new ComboBox
            {
                Name = name, DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right,
                AccessibleName = Res("SuggestionTestType"), TabIndex = tabIndex
            };
            box.Items.AddRange(new object[] { Res("SuggestionStress"), Res("SuggestionRest") });
            box.SelectedIndex = 0;
            return box;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = UserManagementStyle.Text;
            BackColor = UserManagementStyle.Background;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 640);
            MinimumSize = new Size(860, 560);
            Name = "SuggestionEditor";
            Text = Res("SuggestionTitle");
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
                Text = Res("SuggestionSubtitle"), ForeColor = UserManagementStyle.Muted,
                Location = new Point(26, 53), AutoSize = true
            });
            layout.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));

            var list = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 16, 0)
            };
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var listHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            suggestionCount = new Label
            {
                Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
            };
            listHeader.Controls.Add(suggestionCount, 0, 0);
            listHeader.Controls.Add(new Label
            {
                Text = Res("SuggestionTestType") + "：", AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight
            }, 1, 0);
            listTestType = CreateTestTypeBox("listTestType", 0);
            listTestType.SelectedIndexChanged += listTestType_SelectedIndexChanged;
            listHeader.Controls.Add(listTestType, 2, 0);
            list.Controls.Add(listHeader, 0, 0);

            grid = new DataGridView
            {
                Name = "suggestionGrid", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = UserManagementStyle.Background,
                EnableHeadersVisualStyles = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeight = 38, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                TabIndex = 1
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = UserManagementStyle.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = UserManagementStyle.Muted;
            UserManagementStyle.StyleGridHeader(grid);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 237, 251);
            grid.DefaultCellStyle.SelectionForeColor = UserManagementStyle.Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 254);
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "typeColumn", HeaderText = Res("SuggestionType"), FillWeight = 22, SortMode = DataGridViewColumnSortMode.NotSortable
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "descriptionColumn", HeaderText = Res("SuggestionDescription"), FillWeight = 78, SortMode = DataGridViewColumnSortMode.NotSortable
            });
            grid.SelectionChanged += grid_SelectionChanged;
            grid.KeyDown += grid_KeyDown;
            list.Controls.Add(grid, 0, 1);
            list.Controls.Add(new Label
            {
                Text = Res("SuggestionSelectionHelp"), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, ForeColor = UserManagementStyle.Muted
            }, 0, 2);
            body.Controls.Add(list, 0, 0);

            var editCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10,
                BackColor = Color.White, Padding = new Padding(18), Margin = Padding.Empty
            };
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            editTitle = new Label { Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            editCard.Controls.Add(editTitle, 0, 0);
            editCard.Controls.Add(new Label { Text = Res("SuggestionTestType"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
            editTestType = CreateTestTypeBox("editTestType", 2);
            editTestType.Dock = DockStyle.Fill;
            editCard.Controls.Add(editTestType, 0, 2);
            editCard.Controls.Add(new Label { Text = Res("SuggestionType"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
            typeBox = new ComboBox
            {
                Name = "typeBox", Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown,
                MaxLength = SuggestionCatalog.MAX_TYPE_LENGTH, AccessibleName = Res("SuggestionType"), TabIndex = 3
            };
            editCard.Controls.Add(typeBox, 0, 4);
            editCard.Controls.Add(new Label
            {
                Text = Res("SuggestionTypeHelp"), Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted
            }, 0, 5);
            editCard.Controls.Add(new Label { Text = Res("SuggestionDescription"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 6);
            descriptionBox = new TextBox
            {
                Name = "descriptionBox", Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle, MaxLength = SuggestionCatalog.MAX_DESCRIPTION_LENGTH,
                AccessibleName = Res("SuggestionDescription"), TabIndex = 4
            };
            descriptionBox.TextChanged += (s, e) => UpdateSaveButton();
            editCard.Controls.Add(descriptionBox, 0, 7);
            saveButton = CreateButton("saveSuggestion", "Save", 5, saveButton_Click, true);
            saveButton.Anchor = AnchorStyles.Left;
            editCard.Controls.Add(saveButton, 0, 9);
            body.Controls.Add(editCard, 1, 0);
            layout.Controls.Add(body, 0, 1);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            addButton = CreateButton("addSuggestion", "SuggestionAdd", 6, addButton_Click);
            deleteButton = CreateButton("deleteSuggestion", "SuggestionDelete", 7, deleteButton_Click);
            deleteButton.ForeColor = Color.Firebrick;
            upButton = CreateButton("moveSuggestionUp", "SuggestionMoveUp", 8, (s, e) => MoveSelected(-1));
            downButton = CreateButton("moveSuggestionDown", "SuggestionMoveDown", 9, (s, e) => MoveSelected(1));
            actions.Controls.AddRange(new Control[] { addButton, deleteButton, upButton, downButton });
            footer.Controls.Add(actions, 0, 0);
            var closeButton = new Button
            {
                Text = Res("Close"), DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, TabIndex = 10
            };
            UserManagementStyle.StyleButton(closeButton);
            closeButton.Click += delegate { Close(); };
            footer.Controls.Add(closeButton, 1, 0);
            layout.Controls.Add(footer, 0, 2);
            CancelButton = closeButton;
            Controls.Add(layout);
            Load += SuggestionEditor_Load;
            ResumeLayout(false);
        }
    }
}
