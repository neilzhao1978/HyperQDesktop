using System;
using System.Collections.Generic;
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
        private TextBox textBoxFilePath;
        private TextBox textBoxStressDataPath;
        private TextBox textBoxRestDataPath;
        private TextBox textBoxHisConnectorPath;
        private TextBox textBoxPdfFilesPath;
        private ComboBox comboBoxUiType;
        private ToolTip toolTipPath;
        private TableLayoutPanel uploadAgentPage;
        private Label labelUploadAgentStatus;
        private Label labelUploadAgentPackageHint;
        private Label labelUploadAgentFeedback;
        private Button buttonUploadAgentInstall;
        private Button buttonUploadAgentUninstall;
        private Button buttonUploadAgentEnable;
        private Button buttonUploadAgentDisable;
        private Button buttonUploadAgentOpenUi;
        private Button buttonUploadAgentRefresh;

        // Anyone but an administrator gets the 数据管理 lists only: no user management, no other
        // page, and nothing to save, because those lists are saved as they are edited.
        private readonly bool listsOnly = !UserRoles.IsAdmin(Program.currentUser?.Role);

        // The pages and their navigation buttons, in the same order.
        private readonly List<Control> settingsPages = new List<Control>();
        private readonly List<Button> navigationButtons = new List<Button>();
        // Each path box's status line (PathKind and the label), filled by UpdatePathHint.
        private readonly Dictionary<TextBox, Label> pathHints = new Dictionary<TextBox, Label>();
        private readonly Dictionary<TextBox, PathKind> pathKinds = new Dictionary<TextBox, PathKind>();

        private static readonly Color NavigationSelected = Color.FromArgb(232, 241, 251);
        private static readonly Color Border = Color.FromArgb(223, 230, 238);

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Settings with a navigation list on the left and one page per topic on the right:
        /// 程序路径 (the analyzers and side tools), 数据与报告 (data, the Stress and Rest
        /// analyzers' data folders, PDF and HIS connector),
        /// 界面 (UiType) and 数据管理 (the user.db editors, the report logo among them). The path settings are editable text
        /// boxes with 浏览… and a status line saying whether the file or folder exists; the
        /// footer saves or discards the app settings. The control names Setting.cs uses are
        /// unchanged.
        /// </summary>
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
            this.ClientSize = new Size(940, 640);
            this.MinimumSize = new Size(860, 600);
            this.Name = "Setting";
            this.Text = resources.GetString("SettingsTitle");
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            var layout = new TableLayoutPanel
            {
                Name = "settingsLayout", Dock = DockStyle.Fill,
                ColumnCount = 2, RowCount = 2, Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));

            // ---- navigation ----
            var navigation = new TableLayoutPanel
            {
                Name = "settingsNavigation", Dock = DockStyle.Fill, BackColor = Color.White,
                ColumnCount = 1, RowCount = 8, Padding = new Padding(12, 18, 12, 12), Margin = Padding.Empty
            };
            navigation.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            navigation.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            for (int i = 0; i < 5; i++)
            {
                navigation.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            }
            navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            navigation.Controls.Add(new Label
            {
                Text = this.Text, Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 0),
                Font = new Font(this.Font.FontFamily, 18F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            navigation.Controls.Add(new Label
            {
                Text = resources.GetString("SettingsSubtitle"), Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 8),
                ForeColor = UserManagementStyle.Muted, TextAlign = ContentAlignment.TopLeft
            }, 0, 1);

            // ---- pages ----
            var pageHost = new Panel { Name = "settingsPages", Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty, Padding = new Padding(28, 22, 28, 12) };

            TableLayoutPanel pathsPage = CreatePage("pathsPage", resources.GetString("NavPaths"), resources.GetString("NavPathsDescription"));
            TableLayoutPanel pathsCard = CreateCard("pathsCard");
            AddPathField(pathsCard, "textBoxEdanPath", resources.GetString("WorkstationPath"), PathKind.File, resources, this.EdanPath_Click, out this.textBoxEdanPath);
            AddPathField(pathsCard, "textBoxStressHyperQPath", resources.GetString("StressPath"), PathKind.File, resources, this.HyperQPath_Click, out this.textBoxStressHyperQPath);
            AddPathField(pathsCard, "textBoxRestHyperQPath", resources.GetString("RestPath"), PathKind.File, resources, this.restPathSetting, out this.textBoxRestHyperQPath);
            AddToPage(pathsPage, pathsCard);

            TableLayoutPanel dataPage = CreatePage("dataPage", resources.GetString("NavData"), resources.GetString("NavDataDescription"));
            TableLayoutPanel dataCard = CreateCard("dataCard");
            AddPathField(dataCard, "textBoxFilePath", resources.GetString("DataPath"), PathKind.Folder, resources, this.filePathSetting_Click, out this.textBoxFilePath);
            AddPathField(dataCard, "textBoxStressDataPath", resources.GetString("StressDataPath"), PathKind.AnalyzerDataFolder, resources, this.buttonStressDataPath_Click, out this.textBoxStressDataPath);
            AddPathField(dataCard, "textBoxRestDataPath", resources.GetString("RestDataPath"), PathKind.AnalyzerDataFolder, resources, this.buttonRestDataPath_Click, out this.textBoxRestDataPath);
            AddPathField(dataCard, "textBoxPdfFilesPath", resources.GetString("PdfPath"), PathKind.Folder, resources, this.buttonPdfFilesPath_Click, out this.textBoxPdfFilesPath);
            AddPathField(dataCard, "textBoxHisConnectorPath", resources.GetString("HisPath"), PathKind.File, resources, this.buttonHisConnectorPath_Click, out this.textBoxHisConnectorPath);
            AddToPage(dataPage, dataCard);

            TableLayoutPanel interfacePage = CreatePage("interfacePage", resources.GetString("NavInterface"), resources.GetString("NavInterfaceDescription"));
            TableLayoutPanel interfaceCard = CreateCard("interfaceCard");
            interfaceCard.Controls.Add(CreateFieldCaption(resources.GetString("InterfaceType")));
            this.comboBoxUiType = new ComboBox
            {
                Name = "comboBoxUiType", DropDownStyle = ComboBoxStyle.DropDownList, Width = 260,
                Margin = new Padding(0, 4, 0, 4), AccessibleName = resources.GetString("InterfaceType")
            };
            this.comboBoxUiType.Items.AddRange(new object[] { Program.UiTypeChangsha, Program.UiTypeXiangxi });
            interfaceCard.Controls.Add(this.comboBoxUiType);
            interfaceCard.Controls.Add(CreateHint(resources.GetString("UiTypeHelp")));
            AddToPage(interfacePage, interfaceCard);

            this.uploadAgentPage = CreatePage("uploadAgentPage", resources.GetString("NavUploadAgent"), resources.GetString("NavUploadAgentDescription"));
            TableLayoutPanel uploadStatusCard = CreateCard("uploadAgentStatusCard");
            uploadStatusCard.Controls.Add(CreateFieldCaption(resources.GetString("UploadAgentStatusTitle")));
            this.labelUploadAgentStatus = new Label
            {
                Name = "labelUploadAgentStatus", AutoSize = true, Margin = new Padding(0, 4, 0, 4),
                Font = new Font(this.Font.FontFamily, 10.5F, FontStyle.Bold), ForeColor = UserManagementStyle.Muted
            };
            uploadStatusCard.Controls.Add(this.labelUploadAgentStatus);
            this.labelUploadAgentPackageHint = CreateHint("");
            uploadStatusCard.Controls.Add(this.labelUploadAgentPackageHint);
            var statusActions = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, Margin = new Padding(0, 2, 0, 6)
            };
            this.buttonUploadAgentOpenUi = CreateSettingsButton("buttonUploadAgentOpenUi", resources.GetString("UploadAgentOpenWebUi"), this.buttonUploadAgentOpenUi_Click);
            this.buttonUploadAgentRefresh = CreateSettingsButton("buttonUploadAgentRefresh", resources.GetString("UploadAgentRefresh"), this.buttonUploadAgentRefresh_Click);
            this.buttonUploadAgentRefresh.Margin = new Padding(8, 4, 4, 4);
            statusActions.Controls.Add(this.buttonUploadAgentOpenUi);
            statusActions.Controls.Add(this.buttonUploadAgentRefresh);
            uploadStatusCard.Controls.Add(statusActions);
            this.labelUploadAgentFeedback = CreateHint("");
            this.labelUploadAgentFeedback.Margin = new Padding(0, 2, 0, 4);
            uploadStatusCard.Controls.Add(this.labelUploadAgentFeedback);
            AddToPage(this.uploadAgentPage, uploadStatusCard);

            TableLayoutPanel uploadControlCard = CreateCard("uploadAgentControlCard");
            uploadControlCard.Controls.Add(CreateFieldCaption(resources.GetString("UploadAgentToolsTitle")));
            uploadControlCard.Controls.Add(CreateHint(resources.GetString("UploadAgentToolsDescription")));
            var installActions = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, Margin = new Padding(0, 0, 0, 12)
            };
            this.buttonUploadAgentInstall = CreateSettingsButton("buttonUploadAgentInstall", resources.GetString("UploadAgentInstall"), this.buttonUploadAgentInstall_Click, true);
            this.buttonUploadAgentUninstall = CreateSettingsButton("buttonUploadAgentUninstall", resources.GetString("UploadAgentUninstall"), this.buttonUploadAgentUninstall_Click);
            this.buttonUploadAgentUninstall.Margin = new Padding(8, 4, 4, 4);
            installActions.Controls.Add(this.buttonUploadAgentInstall);
            installActions.Controls.Add(this.buttonUploadAgentUninstall);
            uploadControlCard.Controls.Add(installActions);

            uploadControlCard.Controls.Add(CreateFieldCaption(resources.GetString("UploadAgentServiceTitle")));
            uploadControlCard.Controls.Add(CreateHint(resources.GetString("UploadAgentServiceDescription")));
            var serviceActions = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, Margin = new Padding(0, 0, 0, 4)
            };
            this.buttonUploadAgentEnable = CreateSettingsButton("buttonUploadAgentEnable", resources.GetString("UploadAgentEnable"), this.buttonUploadAgentEnable_Click, true);
            this.buttonUploadAgentDisable = CreateSettingsButton("buttonUploadAgentDisable", resources.GetString("UploadAgentDisable"), this.buttonUploadAgentDisable_Click);
            this.buttonUploadAgentDisable.Margin = new Padding(8, 4, 4, 4);
            serviceActions.Controls.Add(this.buttonUploadAgentEnable);
            serviceActions.Controls.Add(this.buttonUploadAgentDisable);
            uploadControlCard.Controls.Add(serviceActions);
            AddToPage(this.uploadAgentPage, uploadControlCard);

            TableLayoutPanel databasePage = CreatePage("databasePage", resources.GetString("NavDatabase"), resources.GetString("NavDatabaseDescription"));
            if (!this.listsOnly)
            {
                AddToPage(databasePage, CreateDatabaseTile("usersTile", resources.GetString("ManageUsers"),
                    resources.GetString("UsersDescription"), this.Edit_Click));
            }
            AddToPage(databasePage, CreateDatabaseTile("medicinesTile", resources.GetString("ManageMedicines"),
                resources.GetString("MedicinesDescription"), this.EditMedicines_Click));
            AddToPage(databasePage, CreateDatabaseTile("suggestionsTile", resources.GetString("ManageSuggestions"),
                resources.GetString("SuggestionsDescription"), this.EditSuggestions_Click));
            AddToPage(databasePage, CreateDatabaseTile("stressWaveformsTile", resources.GetString("ManageStressWaveforms"),
                resources.GetString("StressWaveformsDescription"), this.EditStressWaveforms_Click));
            AddToPage(databasePage, CreateDatabaseTile("restWaveformsTile", resources.GetString("ManageRestWaveforms"),
                resources.GetString("RestWaveformsDescription"), this.EditRestWaveforms_Click));
            AddToPage(databasePage, CreateDatabaseTile("reportLogoTile", resources.GetString("ManageReportLogo"),
                resources.GetString("ReportLogoDescription"), this.EditReportLogo_Click));

            string[] pageTitles = { resources.GetString("NavPaths"), resources.GetString("NavData"),
                resources.GetString("NavInterface"), resources.GetString("NavUploadAgent"), resources.GetString("NavDatabase") };
            Control[] pages = { pathsPage, dataPage, interfacePage, this.uploadAgentPage, databasePage };
            int firstPage = this.listsOnly ? Array.IndexOf(pages, databasePage) : 0;
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = i == firstPage;
                pageHost.Controls.Add(pages[i]);
                this.settingsPages.Add(pages[i]);
                Button navigationButton = CreateNavigationButton("nav" + pages[i].Name, pageTitles[i], i);
                this.navigationButtons.Add(navigationButton);
                // SelectPage goes through every button, so a page out of reach keeps one, unshown.
                if (i >= firstPage)
                {
                    navigation.Controls.Add(navigationButton, 0, 2 + i - firstPage);
                }
            }
            layout.Controls.Add(navigation, 0, 0);
            layout.SetRowSpan(navigation, 2);
            layout.Controls.Add(pageHost, 1, 0);

            // ---- footer ----
            var footer = new TableLayoutPanel
            {
                Name = "settingsFooter", Dock = DockStyle.Fill, BackColor = Color.White,
                ColumnCount = 3, RowCount = 1, Padding = new Padding(24, 14, 24, 14), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Button restoreDefaults = CreateSettingsButton("restoreDefaults", resources.GetString("RestoreDefaults"), this.defaultValue_Click);
            footer.Controls.Add(restoreDefaults, 0, 0);
            var restartNotice = new Label
            {
                Name = "restartNotice", Text = resources.GetString("RestartNotice"),
                Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted,
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(12, 0, 12, 0)
            };
            restartNotice.Click += this.label4_Click;
            restartNotice.DoubleClick += this.label4_DoubleClick;
            footer.Controls.Add(restartNotice, 1, 0);
            var actions = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false, Margin = Padding.Empty
            };
            Button cancel = CreateSettingsButton("cancelSettings", resources.GetString("Cancel"), this.cancle_Click);
            cancel.DialogResult = DialogResult.Cancel;
            Button save = CreateSettingsButton("saveSettings", resources.GetString("Save"), this.save_Click, true);
            save.Margin = new Padding(8, 0, 0, 0);
            cancel.Margin = Padding.Empty;
            actions.Controls.Add(cancel);
            actions.Controls.Add(save);
            footer.Controls.Add(actions, 2, 0);
            footer.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Border), 0, 0, footer.Width, 0);
            layout.Controls.Add(footer, 1, 1);
            if (this.listsOnly)
            {
                restoreDefaults.Visible = false;
                restartNotice.Visible = false;
                save.Visible = false;
                cancel.Text = resources.GetString("Close");
            }
            else
            {
                this.AcceptButton = save;
            }

            this.CancelButton = cancel;
            this.Controls.Add(layout);
            this.Load += this.Setting_Load;
            this.ResumeLayout(false);
            SelectPage(firstPage);
        }

        private enum PathKind
        {
            File,
            Folder,
            // An analyzer's data folder: empty means the data folder (FilePath) above.
            AnalyzerDataFolder
        }

        private void SelectPage(int index)
        {
            for (int i = 0; i < this.settingsPages.Count; i++)
            {
                bool selected = i == index;
                this.settingsPages[i].Visible = selected;
                Button button = this.navigationButtons[i];
                button.BackColor = selected ? NavigationSelected : Color.White;
                button.ForeColor = selected ? UserManagementStyle.Accent : UserManagementStyle.Text;
                button.Font = new Font(this.Font, selected ? FontStyle.Bold : FontStyle.Regular);
                button.Invalidate();
            }
            if (index >= 0 && index < this.settingsPages.Count && this.settingsPages[index] == this.uploadAgentPage)
            {
                RefreshUploadAgentStatus();
            }
        }

        private Button CreateNavigationButton(string name, string text, int index)
        {
            var button = new Button
            {
                Name = name, Text = text, Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2),
                FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0), BackColor = Color.White, Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false, TabIndex = index
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 247, 252);
            button.FlatAppearance.MouseDownBackColor = NavigationSelected;
            // The selected page's button has an accent bar on its left edge.
            button.Paint += (s, e) =>
            {
                if (this.settingsPages.Count > index && this.settingsPages[index].Visible)
                {
                    using (var brush = new SolidBrush(UserManagementStyle.Accent))
                    {
                        e.Graphics.FillRectangle(brush, 0, 8, 4, button.Height - 16);
                    }
                }
            };
            button.Click += (s, e) => SelectPage(index);
            return button;
        }

        // A page: its title and description, then its cards stacked from the top.
        private TableLayoutPanel CreatePage(string name, string title, string description)
        {
            var page = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.Controls.Add(new Label
            {
                Text = title, AutoSize = true, Margin = new Padding(0, 0, 0, 4),
                Font = new Font(this.Font.FontFamily, 14F, FontStyle.Bold), ForeColor = UserManagementStyle.Text
            }, 0, 0);
            page.Controls.Add(new Label
            {
                Text = description, AutoSize = true, Margin = new Padding(0, 0, 0, 16),
                ForeColor = UserManagementStyle.Muted, MaximumSize = new Size(640, 0)
            }, 0, 1);
            return page;
        }

        private static void AddToPage(TableLayoutPanel page, Control content)
        {
            page.RowCount++;
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.Controls.Add(content, 0, page.RowCount - 1);
        }

        // A white card whose fields stack top to bottom.
        private static TableLayoutPanel CreateCard(string name)
        {
            var card = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, BackColor = Color.White, Padding = new Padding(20, 14, 20, 10),
                Margin = new Padding(0, 0, 0, 12), GrowStyle = TableLayoutPanelGrowStyle.AddRows
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return card;
        }

        private Label CreateFieldCaption(string text)
        {
            return new Label
            {
                Text = text, AutoSize = true, Margin = new Padding(0, 4, 0, 4),
                Font = new Font(this.Font, FontStyle.Bold)
            };
        }

        private static Label CreateHint(string text)
        {
            return new Label
            {
                Text = text, AutoSize = true, Margin = new Padding(0, 0, 0, 10),
                ForeColor = UserManagementStyle.Muted, MaximumSize = new Size(600, 0)
            };
        }

        // Caption, then the path box with 浏览…, then its status line (UpdatePathHint).
        private void AddPathField(TableLayoutPanel card, string name, string caption, PathKind kind,
            ComponentResourceManager resources, EventHandler browseClick, out TextBox textBox)
        {
            card.Controls.Add(CreateFieldCaption(caption));
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            textBox = new TextBox
            {
                Name = name, BorderStyle = BorderStyle.FixedSingle, ForeColor = UserManagementStyle.Text,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 4, 10, 4),
                AccessibleName = caption
            };
            row.Controls.Add(textBox, 0, 0);
            Button browse = CreateSettingsButton(name + "Browse", resources.GetString("Browse"), browseClick);
            browse.AccessibleName = caption + " " + browse.Text;
            browse.Margin = Padding.Empty;
            // As tall as the box beside it, not the dialog-button height StyleButton gives.
            browse.MinimumSize = new Size(96, textBox.PreferredHeight + 4);
            browse.Padding = new Padding(10, 0, 10, 0);
            browse.AutoSize = false;
            browse.Size = browse.MinimumSize;
            browse.Anchor = AnchorStyles.Left;
            row.Controls.Add(browse, 1, 0);
            card.Controls.Add(row);
            Label hint = CreateHint("");
            hint.AutoEllipsis = true;
            hint.AutoSize = false;
            hint.Dock = DockStyle.Top;
            hint.Height = 20;
            hint.Margin = new Padding(0, 2, 0, 6);
            hint.MaximumSize = Size.Empty;
            card.Controls.Add(hint);
            this.pathHints[textBox] = hint;
            this.pathKinds[textBox] = kind;
        }

        // One of the user.db editors: its name and what it holds, and the button that opens it.
        private TableLayoutPanel CreateDatabaseTile(string name, string title, string description, EventHandler click)
        {
            var tile = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(20, 14, 20, 14), Margin = new Padding(0, 0, 0, 12)
            };
            tile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tile.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tile.Controls.Add(new Label
            {
                Text = title, AutoSize = true, Margin = new Padding(0, 0, 0, 4),
                Font = new Font(this.Font.FontFamily, 10.5F, FontStyle.Bold), ForeColor = UserManagementStyle.Text
            }, 0, 0);
            tile.Controls.Add(new Label
            {
                Text = description, AutoSize = true, Margin = Padding.Empty, ForeColor = UserManagementStyle.Muted
            }, 0, 1);
            Button open = CreateSettingsButton(name + "Open", title + "…", click);
            open.Anchor = AnchorStyles.Right;
            open.Margin = new Padding(16, 0, 0, 0);
            tile.Controls.Add(open, 1, 0);
            tile.SetRowSpan(open, 2);
            return tile;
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
