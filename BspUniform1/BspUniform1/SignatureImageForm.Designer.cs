using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class SignatureImageForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox imageBox;
        private PictureBox previewBox;
        private Label hintLabel;
        private TrackBar strength;
        private Timer strengthTimer;
        private Button replaceButton;
        private Button resetButton;
        private CheckBox eraseTool;
        private Button undoButton;
        private Label brushCaption;
        private TrackBar brushSize;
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
            this.BackColor = Color.White;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(720, 680);
            this.MinimumSize = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "SignatureImageForm";
            this.Text = UserManagementResources.Get("SignatureEditTitle");

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, Padding = new Padding(16, 12, 16, 12), Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            hintLabel = new Label
            {
                Name = "hintLabel", AutoSize = true, ForeColor = UserManagementStyle.Muted, Margin = new Padding(0, 0, 0, 8)
            };
            layout.Controls.Add(hintLabel, 0, 0);

            imageBox = new PictureBox
            {
                Name = "imageBox", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = UserManagementStyle.Background, BorderStyle = BorderStyle.FixedSingle, TabStop = false,
                Margin = new Padding(0, 0, 0, 8), Cursor = Cursors.Cross,
                AccessibleName = UserManagementResources.Get("UserImage")
            };
            imageBox.MouseDown += this.imageBox_MouseDown;
            imageBox.MouseMove += this.imageBox_MouseMove;
            imageBox.MouseUp += this.imageBox_MouseUp;
            imageBox.MouseLeave += this.imageBox_MouseLeave;
            imageBox.Paint += this.imageBox_Paint;
            layout.Controls.Add(imageBox, 0, 1);

            // Zoom mode has no image to zoom here; it makes the box redraw when it is resized.
            previewBox = new PictureBox
            {
                Name = "previewBox", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle, TabStop = false, Margin = new Padding(0, 0, 0, 8)
            };
            previewBox.Paint += this.previewBox_Paint;
            layout.Controls.Add(previewBox, 0, 2);

            var strengthRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            strengthRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            strengthRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            strengthRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            strengthRow.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("SignatureStrength"), AutoSize = true, Anchor = AnchorStyles.Left
            }, 0, 0);
            strength = new TrackBar
            {
                Name = "strength", Minimum = 1, Maximum = 100, Value = SignatureEditSession.DefaultStrength,
                TickStyle = TickStyle.None, Dock = DockStyle.Fill, BackColor = Color.White, TabIndex = 0
            };
            strength.ValueChanged += this.strength_ValueChanged;
            strengthRow.Controls.Add(strength, 1, 0);
            layout.Controls.Add(strengthRow, 0, 3);
            strengthTimer = new Timer(this.components) { Interval = 150 };
            strengthTimer.Tick += this.strengthTimer_Tick;

            layout.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("SignatureStrengthHint"), AutoSize = true,
                ForeColor = UserManagementStyle.Muted, Margin = new Padding(0, 0, 0, 8)
            }, 0, 4);

            var tools = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = Padding.Empty
            };
            replaceButton = new Button { Name = "replaceButton", Text = UserManagementResources.Get("SignatureReplace"), TabIndex = 1 };
            resetButton = new Button { Name = "resetButton", Text = UserManagementResources.Get("SignatureReset"), TabIndex = 2 };
            undoButton = new Button { Name = "undoButton", Text = UserManagementResources.Get("SignatureUndo"), TabIndex = 4 };
            replaceButton.Click += this.replaceButton_Click;
            resetButton.Click += this.resetButton_Click;
            undoButton.Click += this.undoButton_Click;
            foreach (Button button in new[] { replaceButton, resetButton })
            {
                UserManagementStyle.StyleButton(button);
                button.Margin = new Padding(0, 0, 8, 4);
            }
            UserManagementStyle.StyleButton(undoButton);
            undoButton.Margin = new Padding(0, 0, 8, 4);
            eraseTool = new CheckBox
            {
                Name = "eraseTool", Text = UserManagementResources.Get("SignatureErase"), Appearance = Appearance.Button,
                FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(104, 36),
                Margin = new Padding(0, 0, 8, 4), TabIndex = 3
            };
            eraseTool.FlatAppearance.BorderColor = Color.FromArgb(210, 220, 231);
            eraseTool.FlatAppearance.CheckedBackColor = Color.FromArgb(214, 228, 243);
            eraseTool.CheckedChanged += this.eraseTool_CheckedChanged;
            brushCaption = new Label
            {
                Text = UserManagementResources.Get("SignatureBrush"), AutoSize = true, Margin = new Padding(0, 9, 2, 0)
            };
            brushSize = new TrackBar
            {
                Name = "brushSize", Minimum = 4, Maximum = 60, Value = 20, TickStyle = TickStyle.None,
                Width = 110, BackColor = Color.White, Margin = new Padding(0, 4, 0, 0), TabIndex = 5
            };
            tools.Controls.Add(replaceButton);
            tools.Controls.Add(resetButton);
            tools.Controls.Add(eraseTool);
            tools.Controls.Add(undoButton);
            tools.Controls.Add(brushCaption);
            tools.Controls.Add(brushSize);
            layout.Controls.Add(tools, 0, 5);

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0, 6, 0, 0), WrapContents = false
            };
            okButton = new Button { Name = "okButton", Text = UserManagementResources.Get("SignatureUse"), TabIndex = 6 };
            cancelButton = new Button { Text = UserManagementResources.Get("SignatureClose"), DialogResult = DialogResult.Cancel, TabIndex = 7 };
            UserManagementStyle.StyleButton(okButton, true);
            UserManagementStyle.StyleButton(cancelButton);
            okButton.Margin = new Padding(8, 0, 0, 0);
            cancelButton.Margin = new Padding(8, 0, 0, 0);
            okButton.Click += this.okButton_Click;
            footer.Controls.Add(okButton);
            footer.Controls.Add(cancelButton);
            layout.Controls.Add(footer, 0, 6);

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
            this.Controls.Add(layout);
            this.ResumeLayout(false);
        }
    }
}
