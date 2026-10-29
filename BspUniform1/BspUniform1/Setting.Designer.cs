using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class Setting
    {
        private IContainer components = null;
        private TextBox textBoxEdanPath;
        private TextBox textBoxStressHyperQPath;
        private TextBox textBoxRestHyperQPath;
        private TextBox textBoxAcdPath;
        private TextBox textBoxFilePath;
        private TextBox textBoxHisConnectorPath;
        private TextBox textBoxPdfFilesPath;
        private ComboBox comboBoxUiType;
        private ToolTip toolTipPath;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            var resources = new ComponentResourceManager(typeof(Setting));
            this.toolTipPath = new ToolTip(this.components)
            {
                AutoPopDelay = 20000, InitialDelay = 300, ReshowDelay = 100,
                ShowAlways = true
            };
            this.SuspendLayout();
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.ForeColor = UserManagementStyle.Text;
            this.BackColor = UserManagementStyle.Background;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(900, 752);
            this.MinimumSize = new Size(780, 620);
            this.Name = "Setting";
            this.Text = resources.GetString("SettingsTitle");
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            var layout = new TableLayoutPanel
            {
                Name = "settingsLayout", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 3, Margin = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(24, 10, 24, 10), Margin = Padding.Empty
            };
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            header.Controls.Add(new Label
            {
                Text = this.Text, Dock = DockStyle.Fill, AutoSize = true,
                Font = new Font(this.Font.FontFamily, 19F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            header.Controls.Add(new Label
            {
                Text = resources.GetString("SettingsSubtitle"), Dock = DockStyle.Fill,
                AutoSize = true, ForeColor = UserManagementStyle.Muted,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);
            layout.Controls.Add(header, 0, 0);

            var scroll = new Panel
            {
                Name = "settingsScroll", Dock = DockStyle.Fill, AutoScroll = true,
                Padding = new Padding(20), Margin = Padding.Empty, TabIndex = 0
            };
            var sections = new TableLayoutPanel
            {
                Name = "settingsSections", Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, RowCount = 3,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            sections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int row = 0; row < 3; row++)
            {
                sections.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            TableLayoutPanel applicationPaths = CreateSettingsPathGrid("applicationPaths", 4);
            AddSettingsPath(applicationPaths, 0, "textBoxEdanPath", resources.GetString("WorkstationPath"),
                resources.GetString("Browse"), this.EdanPath_Click, out this.textBoxEdanPath);
            AddSettingsPath(applicationPaths, 1, "textBoxStressHyperQPath", resources.GetString("StressPath"),
                resources.GetString("Browse"), this.HyperQPath_Click, out this.textBoxStressHyperQPath);
            AddSettingsPath(applicationPaths, 2, "textBoxRestHyperQPath", resources.GetString("RestPath"),
                resources.GetString("Browse"), this.restPathSetting, out this.textBoxRestHyperQPath);
            AddSettingsPath(applicationPaths, 3, "textBoxAcdPath", resources.GetString("AcdPath"),
                resources.GetString("Browse"), this.button5_Click, out this.textBoxAcdPath);
            sections.Controls.Add(CreateSettingsCard("applicationsCard", resources.GetString("ApplicationsTitle"),
                applicationPaths, 0), 0, 0);

            TableLayoutPanel storagePaths = CreateSettingsPathGrid("storagePaths", 3);
            AddSettingsPath(storagePaths, 0, "textBoxFilePath", resources.GetString("DataPath"),
                resources.GetString("Browse"), this.filePathSetting_Click, out this.textBoxFilePath);
            AddSettingsPath(storagePaths, 1, "textBoxPdfFilesPath", resources.GetString("PdfPath"),
                resources.GetString("Browse"), this.buttonPdfFilesPath_Click, out this.textBoxPdfFilesPath);
            AddSettingsPath(storagePaths, 2, "textBoxHisConnectorPath", resources.GetString("HisPath"),
                resources.GetString("Browse"), this.buttonHisConnectorPath_Click, out this.textBoxHisConnectorPath);
            sections.Controls.Add(CreateSettingsCard("storageCard", resources.GetString("StorageTitle"),
                storagePaths, 1), 0, 1);

            var preferences = new TableLayoutPanel
            {
                Name = "preferences", Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 4, RowCount = 3, Margin = Padding.Empty
            };
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            preferences.Controls.Add(CreateSettingsLabel(resources.GetString("InterfaceType")), 0, 0);
            this.comboBoxUiType = new ComboBox
            {
                Name = "comboBoxUiType", DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 4, 24, 4),
                AccessibleName = resources.GetString("InterfaceType"), TabIndex = 0
            };
            this.comboBoxUiType.Items.AddRange(new object[] { Program.UiTypeChangsha, Program.UiTypeXiangxi });
            preferences.Controls.Add(this.comboBoxUiType, 1, 0);
            preferences.Controls.Add(CreateSettingsLabel(resources.GetString("UserDatabase")), 2, 0);
            Button editUsers = CreateSettingsButton("editUsers", resources.GetString("ManageUsers"), this.Edit_Click);
            editUsers.TabIndex = 1;
            preferences.Controls.Add(editUsers, 3, 0);
            // The analyzers' 48小时内用药 candidates, in the same user.db (MedicineEditor).
            preferences.Controls.Add(CreateSettingsLabel(resources.GetString("MedicineDatabase")), 2, 1);
            Button editMedicines = CreateSettingsButton("editMedicines", resources.GetString("ManageMedicines"), this.EditMedicines_Click);
            editMedicines.TabIndex = 2;
            preferences.Controls.Add(editMedicines, 3, 1);
            // The conclusion suggestions of both analyzers' print windows, also in user.db (SuggestionEditor).
            preferences.Controls.Add(CreateSettingsLabel(resources.GetString("SuggestionDatabase")), 2, 2);
            Button editSuggestions = CreateSettingsButton("editSuggestions", resources.GetString("ManageSuggestions"), this.EditSuggestions_Click);
            editSuggestions.TabIndex = 3;
            preferences.Controls.Add(editSuggestions, 3, 2);
            TableLayoutPanel preferencesCard = CreateSettingsCard("preferencesCard", resources.GetString("PreferencesTitle"),
                preferences, 2);
            preferencesCard.Margin = Padding.Empty;
            sections.Controls.Add(preferencesCard, 0, 2);
            scroll.Controls.Add(sections);
            layout.Controls.Add(scroll, 0, 1);

            var footer = new TableLayoutPanel
            {
                Name = "settingsFooter", Dock = DockStyle.Fill, BackColor = Color.White,
                ColumnCount = 2, RowCount = 2, Padding = new Padding(20, 6, 20, 12),
                Margin = Padding.Empty, TabIndex = 1
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
            footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var restartNotice = new Label
            {
                Name = "restartNotice", Text = resources.GetString("RestartNotice"),
                Dock = DockStyle.Fill, AutoSize = true, ForeColor = UserManagementStyle.Muted,
                TextAlign = ContentAlignment.MiddleLeft
            };
            restartNotice.Click += this.label4_Click;
            restartNotice.DoubleClick += this.label4_DoubleClick;
            footer.Controls.Add(restartNotice, 0, 0);
            footer.SetColumnSpan(restartNotice, 2);
            Button restoreDefaults = CreateSettingsButton("restoreDefaults", resources.GetString("RestoreDefaults"), this.defaultValue_Click);
            restoreDefaults.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            restoreDefaults.TabIndex = 0;
            footer.Controls.Add(restoreDefaults, 0, 1);

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Margin = Padding.Empty, TabIndex = 1
            };
            Button save = CreateSettingsButton("saveSettings", resources.GetString("Save"), this.save_Click, true);
            save.TabIndex = 1;
            Button cancel = CreateSettingsButton("cancelSettings", resources.GetString("Cancel"), this.cancle_Click);
            cancel.DialogResult = DialogResult.Cancel;
            cancel.TabIndex = 0;
            actions.Controls.Add(save);
            actions.Controls.Add(cancel);
            footer.Controls.Add(actions, 1, 1);
            layout.Controls.Add(footer, 0, 2);
            this.AcceptButton = save;
            this.CancelButton = cancel;
            this.Controls.Add(layout);
            this.Load += this.Setting_Load;
            this.ResumeLayout(false);
        }

        private TableLayoutPanel CreateSettingsCard(string name, string title, Control content, int tabIndex)
        {
            var card = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(18, 12, 18, 12),
                Margin = new Padding(0, 0, 0, 12), TabIndex = tabIndex
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Controls.Add(new Label
            {
                Text = title, AutoSize = true, Dock = DockStyle.Fill, Margin = Padding.Empty,
                Font = new Font(this.Font, FontStyle.Bold), ForeColor = UserManagementStyle.Accent,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            card.Controls.Add(content, 0, 1);
            return card;
        }

        private TableLayoutPanel CreateSettingsPathGrid(string name, int rows)
        {
            var grid = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 3, RowCount = rows, Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108));
            for (int row = 0; row < rows; row++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            }
            return grid;
        }

        private void AddSettingsPath(TableLayoutPanel grid, int row, string name, string label,
            string browseText, EventHandler browseClick, out TextBox textBox)
        {
            Label fieldLabel = CreateSettingsLabel(label);
            fieldLabel.TabIndex = row * 3;
            grid.Controls.Add(fieldLabel, 0, row);
            textBox = new TextBox
            {
                Name = name, ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(247, 250, 253), ForeColor = UserManagementStyle.Text,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 4, 12, 4),
                AccessibleName = label, TabIndex = row * 3 + 1
            };
            grid.Controls.Add(textBox, 1, row);
            Button browse = CreateSettingsButton(name + "Browse", browseText, browseClick);
            browse.AccessibleName = label + " " + browseText;
            browse.TabIndex = row * 3 + 2;
            grid.Controls.Add(browse, 2, row);
        }

        private Label CreateSettingsLabel(string text)
        {
            return new Label
            {
                Text = text, Dock = DockStyle.Fill, AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
            };
        }

        private Button CreateSettingsButton(string name, string text, EventHandler click, bool primary = false)
        {
            var button = new Button
            {
                Name = name, Text = text, Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 4, 4)
            };
            UserManagementStyle.StyleButton(button, primary);
            button.Click += click;
            return button;
        }
    }
}
