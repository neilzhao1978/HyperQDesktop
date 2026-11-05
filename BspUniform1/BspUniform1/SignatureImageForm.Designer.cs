using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class SignatureImageForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox imageBox;
        private RadioButton cropTool;
        private RadioButton eraseTool;
        private Label brushCaption;
        private TrackBar brushSize;
        private Button applyCropButton;
        private Button autoCropButton;
        private CheckBox removeBackground;
        private Label strengthCaption;
        private TrackBar strength;
        private Timer strengthTimer;
        private Button undoButton;
        private Button resetButton;
        private Label hintLabel;
        private Label sizeLabel;
        private Button okButton;
        private Button cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                imageBox.Image = null;
                session.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.ForeColor = UserManagementStyle.Text;
            this.BackColor = UserManagementStyle.Background;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(900, 620);
            this.MinimumSize = new Size(760, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "SignatureImageForm";
            this.Text = UserManagementResources.Get("SignatureEditTitle");

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            header.Controls.Add(new Label
            {
                Text = this.Text, Font = new Font(Font.FontFamily, 19F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, AutoSize = true, Location = new Point(24, 12)
            });
            header.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("SignatureEditSubtitle"), AutoSize = true,
                ForeColor = UserManagementStyle.Muted, Location = new Point(26, 53)
            });
            layout.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));

            var pictureCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 2,
                Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0)
            };
            pictureCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pictureCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            imageBox = new PictureBox
            {
                Name = "imageBox", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = UserManagementStyle.Background, BorderStyle = BorderStyle.FixedSingle, TabStop = false,
                AccessibleName = UserManagementResources.Get("UserImage")
            };
            imageBox.MouseDown += this.imageBox_MouseDown;
            imageBox.MouseMove += this.imageBox_MouseMove;
            imageBox.MouseUp += this.imageBox_MouseUp;
            imageBox.MouseLeave += this.imageBox_MouseLeave;
            imageBox.Paint += this.imageBox_Paint;
            pictureCard.Controls.Add(imageBox, 0, 0);
            hintLabel = new Label
            {
                Name = "hintLabel", Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted,
                TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
            };
            pictureCard.Controls.Add(hintLabel, 0, 1);
            body.Controls.Add(pictureCard, 0, 0);

            var tools = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 2, RowCount = 12,
                Padding = new Padding(16), Margin = Padding.Empty
            };
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int row = 0; row < 11; row++)
            {
                tools.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            tools.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            cropTool = new RadioButton
            {
                Name = "cropTool", Text = UserManagementResources.Get("SignatureCrop"), AutoSize = true, Checked = true, TabIndex = 0
            };
            eraseTool = new RadioButton
            {
                Name = "eraseTool", Text = UserManagementResources.Get("SignatureErase"), AutoSize = true, TabIndex = 1
            };
            cropTool.CheckedChanged += this.tool_CheckedChanged;

            applyCropButton = new Button { Name = "applyCropButton", Text = UserManagementResources.Get("SignatureApplyCrop"), TabIndex = 2 };
            autoCropButton = new Button { Name = "autoCropButton", Text = UserManagementResources.Get("SignatureAutoCrop"), TabIndex = 3 };
            applyCropButton.Click += this.applyCropButton_Click;
            autoCropButton.Click += this.autoCropButton_Click;

            brushCaption = new Label { Text = UserManagementResources.Get("SignatureBrush"), AutoSize = true, Margin = new Padding(3, 10, 3, 0) };
            brushSize = new TrackBar
            {
                Name = "brushSize", Minimum = 4, Maximum = 60, Value = 20, TickStyle = TickStyle.None,
                Dock = DockStyle.Fill, BackColor = Color.White, TabIndex = 4
            };

            removeBackground = new CheckBox
            {
                Name = "removeBackground", Text = UserManagementResources.Get("SignatureRemoveBackground"), AutoSize = true,
                Font = new Font(Font, FontStyle.Bold), Margin = new Padding(3, 12, 3, 3), TabIndex = 5
            };
            removeBackground.CheckedChanged += this.removeBackground_CheckedChanged;
            strengthCaption = new Label { Text = UserManagementResources.Get("SignatureStrength"), AutoSize = true };
            strength = new TrackBar
            {
                Name = "strength", Minimum = 1, Maximum = 100, Value = 25, TickStyle = TickStyle.None,
                Dock = DockStyle.Fill, BackColor = Color.White, TabIndex = 6
            };
            strength.ValueChanged += this.strength_ValueChanged;
            strengthTimer = new Timer(this.components) { Interval = 150 };
            strengthTimer.Tick += this.strengthTimer_Tick;

            undoButton = new Button { Name = "undoButton", Text = UserManagementResources.Get("SignatureUndo"), TabIndex = 7 };
            resetButton = new Button { Name = "resetButton", Text = UserManagementResources.Get("SignatureReset"), TabIndex = 8 };
            undoButton.Click += this.undoButton_Click;
            resetButton.Click += this.resetButton_Click;

            foreach (Button button in new[] { applyCropButton, autoCropButton, undoButton, resetButton })
            {
                UserManagementStyle.StyleButton(button);
                button.MinimumSize = new Size(100, 36);
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(0, 3, 4, 3);
            }

            int line = 0;
            AddWhole(tools, new Label
            {
                Text = UserManagementResources.Get("SignatureTools"), AutoSize = true, Font = new Font(Font, FontStyle.Bold),
                Margin = new Padding(3, 0, 3, 6)
            }, line++);
            tools.Controls.Add(cropTool, 0, line);
            tools.Controls.Add(eraseTool, 1, line++);
            tools.Controls.Add(applyCropButton, 0, line);
            tools.Controls.Add(autoCropButton, 1, line++);
            AddWhole(tools, brushCaption, line++);
            AddWhole(tools, brushSize, line++);
            AddWhole(tools, removeBackground, line++);
            AddWhole(tools, strengthCaption, line++);
            AddWhole(tools, strength, line++);
            tools.Controls.Add(undoButton, 0, line);
            tools.Controls.Add(resetButton, 1, line++);
            sizeLabel = new Label { Name = "sizeLabel", AutoSize = true, ForeColor = UserManagementStyle.Muted, Margin = new Padding(3, 10, 3, 0) };
            AddWhole(tools, sizeLabel, line++);
            body.Controls.Add(tools, 1, 0);
            layout.Controls.Add(body, 0, 1);

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty, WrapContents = false
            };
            cancelButton = new Button { Text = UserManagementResources.Get("Cancel"), DialogResult = DialogResult.Cancel, TabIndex = 10 };
            okButton = new Button { Name = "okButton", Text = UserManagementResources.Get("SignatureUse"), TabIndex = 9 };
            UserManagementStyle.StyleButton(cancelButton);
            UserManagementStyle.StyleButton(okButton, true);
            okButton.Click += this.okButton_Click;
            footer.Controls.Add(cancelButton);
            footer.Controls.Add(okButton);
            layout.Controls.Add(footer, 0, 2);

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
            this.Controls.Add(layout);
            this.ResumeLayout(false);
        }

        private static void AddWhole(TableLayoutPanel panel, Control control, int row)
        {
            panel.Controls.Add(control, 0, row);
            panel.SetColumnSpan(control, 2);
        }
    }
}
