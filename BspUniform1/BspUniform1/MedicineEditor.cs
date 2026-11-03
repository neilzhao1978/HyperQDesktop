using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 设置 → 药品管理: the candidate medicines of the analyzers' 48小时内用药 field
    /// (MedicineCatalog, table medicine in user.db). The list is on the left, filtered by name
    /// or pinyin initials; the selected medicine is edited on the right. 新增药品 starts a new
    /// entry there. Every save and delete goes to the database at once, and an analyzer reads
    /// the list each time its print window opens. Built like UserEditor.
    /// </summary>
    public class MedicineEditor : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(MedicineEditor));

        private readonly string databaseFile;
        private List<MedicineCatalog.Medicine> medicines = new List<MedicineCatalog.Medicine>();
        // The medicine in the edit card; Id 0 is a new one.
        private MedicineCatalog.Medicine editing = new MedicineCatalog.Medicine();
        // Set once the initials were typed by hand, so a later name change keeps them.
        private bool initialsEdited;
        private bool filling;

        private Label medicineCount;
        private TextBox searchBox;
        private DataGridView grid;
        private Label editTitle;
        private TextBox nameBox;
        private TextBox initialsBox;
        private Button saveButton;
        private Button addButton;
        private Button deleteButton;

        public MedicineEditor() : this(DbConn.DBFile)
        {
        }

        internal MedicineEditor(string databaseFile)
        {
            this.databaseFile = databaseFile;
            InitializeComponent();
        }

        private static string Res(string name)
        {
            return UserManagementResources.Get(name);
        }

        private void MedicineEditor_Load(object sender, EventArgs e)
        {
            MedicineCatalog.EnsureTable(databaseFile);
            Reload(0);
        }

        // Reloads the list and selects the medicine with that id (0: none, a new entry).
        private void Reload(long selectId)
        {
            try
            {
                medicines = MedicineCatalog.Load(databaseFile);
                addButton.Enabled = true;
            }
            catch (Exception ex)
            {
                _log.Error("Loading the medicine list from " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(Res("MedicineLoadFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                medicines = new List<MedicineCatalog.Medicine>();
                addButton.Enabled = false;
            }
            FillGrid(selectId);
        }

        // keepEditing: a search that hides the medicine being edited leaves the edit card alone.
        private void FillGrid(long selectId, bool keepEditing = false)
        {
            string filter = searchBox.Text.Trim();
            filling = true;
            grid.Rows.Clear();
            foreach (MedicineCatalog.Medicine medicine in medicines.Where(m => Matches(m, filter)))
            {
                int index = grid.Rows.Add(medicine.Name, medicine.Initials);
                grid.Rows[index].Tag = medicine;
            }
            grid.ClearSelection();
            filling = false;
            medicineCount.Text = string.Format(Res("MedicineCount"), medicines.Count);
            DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => ((MedicineCatalog.Medicine)r.Tag).Id == selectId && selectId != 0);
            if (row != null)
            {
                row.Selected = true;
                grid.CurrentCell = row.Cells[0];
            }
            if (row != null)
            {
                Edit((MedicineCatalog.Medicine)row.Tag);
            }
            else if (!keepEditing)
            {
                Edit(new MedicineCatalog.Medicine());
            }
        }

        private static bool Matches(MedicineCatalog.Medicine medicine, string filter)
        {
            return filter.Length == 0 ||
                medicine.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                medicine.Initials.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void Edit(MedicineCatalog.Medicine medicine)
        {
            editing = medicine;
            filling = true;
            nameBox.Text = medicine.Name ?? "";
            initialsBox.Text = medicine.Initials ?? "";
            filling = false;
            // A stored entry keeps its initials unless they are retyped.
            initialsEdited = medicine.Id != 0;
            editTitle.Text = Res(medicine.Id == 0 ? "MedicineAdd" : "MedicineEdit");
            deleteButton.Enabled = medicine.Id != 0;
            UpdateSaveButton();
        }

        private void UpdateSaveButton()
        {
            saveButton.Enabled = addButton.Enabled && nameBox.Text.Trim().Length > 0;
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!filling && grid.SelectedRows.Count > 0)
            {
                Edit((MedicineCatalog.Medicine)grid.SelectedRows[0].Tag);
            }
        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {
            if (!filling && !initialsEdited)
            {
                filling = true;
                initialsBox.Text = PinyinInitials.Of(nameBox.Text);
                filling = false;
            }
            UpdateSaveButton();
        }

        private void initialsBox_TextChanged(object sender, EventArgs e)
        {
            if (!filling)
            {
                // Cleared: generate from the name again.
                initialsEdited = initialsBox.Text.Length > 0;
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            grid.ClearSelection();
            Edit(new MedicineCatalog.Medicine());
            nameBox.Focus();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            string initials = new string(initialsBox.Text.Where(char.IsLetterOrDigit)
                .Where(c => c < 128).Select(char.ToUpperInvariant).ToArray());
            if (initials.Length == 0)
            {
                initials = PinyinInitials.Of(name);
            }
            if (name.Length == 0)
            {
                MessageBox.Show(this, Res("MedicineEnterName"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (name.Length > MedicineCatalog.MAX_NAME_LENGTH)
            {
                MessageBox.Show(this, Res("MedicineNameTooLong"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (medicines.Any(m => m.Id != editing.Id && string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, string.Format(Res("MedicineDuplicate"), name), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var medicine = new MedicineCatalog.Medicine { Id = editing.Id, Name = name, Initials = initials };
            try
            {
                MedicineCatalog.Save(databaseFile, medicine);
                _log.Info((editing.Id == 0 ? "Medicine added: '" : "Medicine changed: '" + editing.Name + "' -> '") +
                    name + "' (" + initials + ") by '" + Program.currentUser?.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Saving medicine '" + name + "' failed", ex);
                MessageBox.Show(this, string.Format(Res("SaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            searchBox.Text = "";
            Reload(medicine.Id);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (editing.Id == 0)
            {
                return;
            }
            if (MessageBox.Show(this, string.Format(Res("MedicineDeleteConfirm"), editing.Name), Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                MedicineCatalog.Delete(databaseFile, editing.Id);
                _log.Info("Medicine deleted: '" + editing.Name + "' by '" + Program.currentUser?.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Deleting medicine '" + editing.Name + "' failed", ex);
                MessageBox.Show(this, string.Format(Res("DeleteFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Reload(0);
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

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = UserManagementStyle.Text;
            BackColor = UserManagementStyle.Background;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(860, 580);
            MinimumSize = new Size(780, 540);
            Name = "MedicineEditor";
            Text = Res("MedicineTitle");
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
                Text = Res("MedicineSubtitle"), ForeColor = UserManagementStyle.Muted,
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
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var listHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            medicineCount = new Label
            {
                Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
            };
            listHeader.Controls.Add(medicineCount, 0, 0);
            listHeader.Controls.Add(new Label
            {
                Text = Res("MedicineSearch"), AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight
            }, 1, 0);
            searchBox = new TextBox
            {
                Name = "searchBox", Anchor = AnchorStyles.Left | AnchorStyles.Right, BorderStyle = BorderStyle.FixedSingle,
                AccessibleName = Res("MedicineSearch"), TabIndex = 0
            };
            searchBox.TextChanged += (s, e) => FillGrid(editing.Id, true);
            listHeader.Controls.Add(searchBox, 2, 0);
            list.Controls.Add(listHeader, 0, 0);

            grid = new DataGridView
            {
                Name = "medicineGrid", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = UserManagementStyle.Background,
                EnableHeadersVisualStyles = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 38, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                TabIndex = 1
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = UserManagementStyle.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = UserManagementStyle.Muted;
            UserManagementStyle.StyleGridHeader(grid);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 237, 251);
            grid.DefaultCellStyle.SelectionForeColor = UserManagementStyle.Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 254);
            grid.RowTemplate.Height = 34;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "nameColumn", HeaderText = Res("MedicineName"), FillWeight = 62 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "initialsColumn", HeaderText = Res("MedicineInitials"), FillWeight = 38 });
            grid.SelectionChanged += grid_SelectionChanged;
            grid.KeyDown += grid_KeyDown;
            list.Controls.Add(grid, 0, 1);
            list.Controls.Add(new Label
            {
                Text = Res("MedicineSelectionHelp"), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, ForeColor = UserManagementStyle.Muted
            }, 0, 2);
            body.Controls.Add(list, 0, 0);

            var editCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8,
                BackColor = Color.White, Padding = new Padding(18), Margin = Padding.Empty
            };
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            editCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            editTitle = new Label { Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            editCard.Controls.Add(editTitle, 0, 0);
            editCard.Controls.Add(new Label { Text = Res("MedicineName"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
            nameBox = new TextBox
            {
                Name = "nameBox", Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle,
                MaxLength = MedicineCatalog.MAX_NAME_LENGTH, AccessibleName = Res("MedicineName"), TabIndex = 2
            };
            nameBox.TextChanged += nameBox_TextChanged;
            editCard.Controls.Add(nameBox, 0, 2);
            editCard.Controls.Add(new Label { Text = Res("MedicineInitials"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
            initialsBox = new TextBox
            {
                Name = "initialsBox", Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle,
                CharacterCasing = CharacterCasing.Upper, MaxLength = MedicineCatalog.MAX_NAME_LENGTH,
                AccessibleName = Res("MedicineInitials"), TabIndex = 3
            };
            initialsBox.TextChanged += initialsBox_TextChanged;
            editCard.Controls.Add(initialsBox, 0, 4);
            editCard.Controls.Add(new Label
            {
                Text = Res("MedicineInitialsHelp"), Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted
            }, 0, 5);
            saveButton = new Button { Name = "saveMedicine", Text = Res("Save"), Enabled = false, TabIndex = 4, Anchor = AnchorStyles.Left };
            UserManagementStyle.StyleButton(saveButton, true);
            saveButton.Click += saveButton_Click;
            editCard.Controls.Add(saveButton, 0, 7);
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
            addButton = new Button { Name = "addMedicine", Text = Res("MedicineAdd"), Enabled = false, TabIndex = 5 };
            deleteButton = new Button { Name = "deleteMedicine", Text = Res("MedicineDelete"), Enabled = false, TabIndex = 6 };
            UserManagementStyle.StyleButton(addButton);
            UserManagementStyle.StyleButton(deleteButton);
            deleteButton.ForeColor = Color.Firebrick;
            addButton.Click += addButton_Click;
            deleteButton.Click += deleteButton_Click;
            actions.Controls.Add(addButton);
            actions.Controls.Add(deleteButton);
            footer.Controls.Add(actions, 0, 0);
            var closeButton = new Button
            {
                Text = Res("Close"), DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, TabIndex = 7
            };
            UserManagementStyle.StyleButton(closeButton);
            closeButton.Click += delegate { Close(); };
            footer.Controls.Add(closeButton, 1, 0);
            layout.Controls.Add(footer, 0, 2);
            CancelButton = closeButton;
            Controls.Add(layout);
            Load += MedicineEditor_Load;
            ResumeLayout(false);
        }
    }
}
