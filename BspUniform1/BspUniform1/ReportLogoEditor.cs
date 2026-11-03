using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 设置 → 数据管理 → 报告 LOGO: the logo the two analyzers print in the top-left corner of
    /// their reports (ReportLogoStore, table report_logo in user.db). 在报告上显示 LOGO turns it
    /// on or off; 选择图片… sets the site's own picture (a hospital logo), 使用默认 LOGO goes
    /// back to the analyzers' 毕胜普 HyperQ logo. 保存 writes to the database at once, and an
    /// analyzer uses it from the next report it prints. Built like MedicineEditor.
    /// </summary>
    public class ReportLogoEditor : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportLogoEditor));

        private readonly string databaseFile;
        // What the dialog shows and 保存 writes; Image null means the analyzers' logo.
        private ReportLogoStore.LogoSetting setting = new ReportLogoStore.LogoSetting();
        private bool filling;

        private CheckBox showLogo;
        private PictureBox preview;
        private Label previewStatus;
        private Button chooseButton;
        private Button defaultButton;
        private Button saveButton;

        public ReportLogoEditor() : this(DbConn.DBFile)
        {
        }

        internal ReportLogoEditor(string databaseFile)
        {
            this.databaseFile = databaseFile;
            InitializeComponent();
        }

        private static string Res(string name)
        {
            return UserManagementResources.Get(name);
        }

        private void ReportLogoEditor_Load(object sender, EventArgs e)
        {
            try
            {
                setting = ReportLogoStore.Load(databaseFile);
            }
            catch (Exception ex)
            {
                _log.Error("Loading the report logo from " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(Res("LogoLoadFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                saveButton.Enabled = false;
                chooseButton.Enabled = false;
                defaultButton.Enabled = false;
                showLogo.Enabled = false;
            }
            filling = true;
            showLogo.Checked = setting.Show;
            filling = false;
            ShowSetting();
            saveButton.Enabled = false;
        }

        // The preview and the line under it, from setting.
        private void ShowSetting()
        {
            Image image = null;
            string status;
            if (setting.Image != null)
            {
                try
                {
                    image = ReportLogoStore.CreatePreview(setting.Image);
                }
                catch (Exception ex)
                {
                    _log.Warn("The stored report logo cannot be shown", ex);
                }
                status = Res("LogoCustom");
            }
            else
            {
                string defaultFile = FindDefaultLogo();
                if (defaultFile != null)
                {
                    try
                    {
                        image = ReportLogoStore.CreatePreview(File.ReadAllBytes(defaultFile));
                    }
                    catch (Exception ex)
                    {
                        _log.Warn("The default report logo " + defaultFile + " cannot be shown", ex);
                    }
                }
                status = Res("LogoDefault");
            }
            if (!setting.Show)
            {
                status = Res("LogoHidden");
            }
            UserManagementStyle.SetPreview(preview, image);
            preview.Enabled = setting.Show;
            previewStatus.Text = status;
            defaultButton.Enabled = setting.Image != null;
        }

        // The analyzers' own logo (Templates\report_logo.png) in the package layout, for the
        // preview only: stresslib / restlib next to the launcher, else the analyzer folders.
        private static string FindDefaultLogo()
        {
            string launcherFolder = Application.StartupPath;
            foreach (string candidate in new[]
            {
                Path.Combine(launcherFolder, "stresslib", "Templates", "report_logo.png"),
                Path.Combine(launcherFolder, "restlib", "Templates", "report_logo.png"),
                Path.Combine(launcherFolder, "..", "Analyzer Stress", "bin", "Templates", "report_logo.png"),
                Path.Combine(launcherFolder, "..", "Analyzer Rest", "bin", "Templates", "report_logo.png")
            })
            {
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }
            }
            return null;
        }

        private void showLogo_CheckedChanged(object sender, EventArgs e)
        {
            if (filling) return;
            setting.Show = showLogo.Checked;
            ShowSetting();
            saveButton.Enabled = true;
        }

        private void chooseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = Res("LogoDialogTitle"),
                Filter = Res("LogoDialogFilter"),
                CheckFileExists = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                Cursor = Cursors.WaitCursor;
                try
                {
                    setting.Image = ReportLogoStore.ReadAsPng(dialog.FileName);
                    _log.Info("Report logo chosen: " + Path.GetFileName(dialog.FileName) +
                        " (" + setting.Image.Length + " bytes as PNG)");
                }
                catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
            if (!setting.Show)
            {
                // Choosing a picture means it is to be printed.
                filling = true;
                showLogo.Checked = setting.Show = true;
                filling = false;
            }
            ShowSetting();
            saveButton.Enabled = true;
        }

        private void defaultButton_Click(object sender, EventArgs e)
        {
            setting.Image = null;
            ShowSetting();
            saveButton.Enabled = true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                ReportLogoStore.Save(databaseFile, setting);
                _log.Info("Report logo saved by '" + Program.currentUser?.TelNum + "': " +
                    (!setting.Show ? "hidden" : setting.Image != null ? "custom picture" : "default logo"));
                saveButton.Enabled = false;
                MessageBox.Show(this, Res("LogoSaved"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _log.Error("Saving the report logo to " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(Res("LogoSaveFailed"), ex.Message), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (saveButton.Enabled && e.CloseReason == CloseReason.UserClosing &&
                MessageBox.Show(this, Res("LogoUnsaved"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UserManagementStyle.SetPreview(preview, null);
            base.OnFormClosed(e);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = UserManagementStyle.Text;
            BackColor = UserManagementStyle.Background;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 520);
            MinimumSize = new Size(560, 480);
            Name = "ReportLogoEditor";
            Text = Res("LogoTitle");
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
                Text = Res("LogoSubtitle"), ForeColor = UserManagementStyle.Muted,
                Location = new Point(26, 53), AutoSize = true
            });
            layout.Controls.Add(header, 0, 0);

            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5,
                BackColor = Color.White, Padding = new Padding(18), Margin = new Padding(20)
            };
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            showLogo = new CheckBox
            {
                Name = "showLogo", Text = Res("LogoShow"), AutoSize = true, Anchor = AnchorStyles.Left,
                Font = new Font(Font, FontStyle.Bold), TabIndex = 0
            };
            showLogo.CheckedChanged += showLogo_CheckedChanged;
            card.Controls.Add(showLogo, 0, 0);
            preview = new PictureBox
            {
                Name = "logoPreview", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, Margin = new Padding(0, 4, 0, 4)
            };
            card.Controls.Add(preview, 0, 1);
            previewStatus = new Label { Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted, TextAlign = ContentAlignment.MiddleLeft };
            card.Controls.Add(previewStatus, 0, 2);
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = Padding.Empty
            };
            chooseButton = new Button { Name = "chooseLogo", Text = Res("LogoChoose"), TabIndex = 1, Margin = new Padding(0, 4, 8, 4) };
            UserManagementStyle.StyleButton(chooseButton);
            chooseButton.Click += chooseButton_Click;
            defaultButton = new Button { Name = "defaultLogo", Text = Res("LogoUseDefault"), TabIndex = 2, Margin = new Padding(0, 4, 8, 4) };
            UserManagementStyle.StyleButton(defaultButton);
            defaultButton.Click += defaultButton_Click;
            buttons.Controls.Add(chooseButton);
            buttons.Controls.Add(defaultButton);
            card.Controls.Add(buttons, 0, 3);
            card.Controls.Add(new Label
            {
                Text = Res("LogoHelp"), Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted
            }, 0, 4);
            layout.Controls.Add(card, 0, 1);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var actions = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = Padding.Empty };
            var closeButton = new Button { Name = "closeLogo", Text = Res("Close"), DialogResult = DialogResult.Cancel, TabIndex = 4, Margin = new Padding(0, 0, 8, 0) };
            UserManagementStyle.StyleButton(closeButton);
            saveButton = new Button { Name = "saveLogo", Text = Res("Save"), Enabled = false, TabIndex = 3, Margin = Padding.Empty };
            UserManagementStyle.StyleButton(saveButton, true);
            saveButton.Click += saveButton_Click;
            actions.Controls.Add(closeButton);
            actions.Controls.Add(saveButton);
            footer.Controls.Add(actions, 1, 0);
            layout.Controls.Add(footer, 0, 2);

            CancelButton = closeButton;
            Controls.Add(layout);
            Load += ReportLogoEditor_Load;
            ResumeLayout(false);
        }
    }
}
