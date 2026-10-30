using System.Drawing;
using System.Windows.Forms;

namespace StressExamSplitter
{
    partial class SplitterForm
    {
        private System.ComponentModel.IContainer components;
        private TextBox filePath;
        private Button browseButton;
        private Label summary;
        private DualMarkerSlider timeline;
        private NumericUpDown startSeconds;
        private NumericUpDown endSeconds;
        private Button resetButton;
        private Label[] phaseDetails;
        private Label[] outputNames;
        private Label status;
        private ProgressBar progress;
        private Button exportButton;
        private Button openFolderButton;
        private ToolTip toolTip;
        private static readonly Color Accent = Color.FromArgb(42, 104, 190);
        private static readonly Color Muted = Color.FromArgb(94, 111, 132);

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            SuspendLayout();
            Font = new Font("Microsoft YaHei UI", 9F);
            ForeColor = Color.FromArgb(32, 47, 65);
            BackColor = Color.FromArgb(244, 247, 251);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 770);
            MinimumSize = new Size(920, 812);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "SplitterForm";
            Text = UiText.Get("Title");
            AllowDrop = true;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 154));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            header.Controls.Add(new Label
            {
                Text = Text, Font = new Font(Font.FontFamily, 19F, FontStyle.Bold), ForeColor = Accent,
                Location = new Point(24, 12), AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = UiText.Get("Subtitle"), ForeColor = Muted, Location = new Point(26, 53), AutoSize = true
            });
            layout.Controls.Add(header, 0, 0);

            var input = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3,
                Margin = new Padding(24, 12, 24, 4)
            };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            input.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            input.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            input.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            input.Controls.Add(new Label { Text = UiText.Get("Input"), AutoSize = true, Font = new Font(Font, FontStyle.Bold) }, 0, 0);
            filePath = new TextBox { Name = "filePath", Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White, TabIndex = 0 };
            browseButton = CreateButton("Browse", false);
            browseButton.Name = "browseButton";
            browseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            browseButton.TabIndex = 1;
            browseButton.Click += browseButton_Click;
            input.Controls.Add(filePath, 0, 1);
            input.Controls.Add(browseButton, 1, 1);
            summary = new Label { Text = UiText.Get("DropHint"), Dock = DockStyle.Fill, ForeColor = Muted, AutoSize = true };
            input.Controls.Add(summary, 0, 2);
            input.SetColumnSpan(summary, 2);
            layout.Controls.Add(input, 0, 1);

            var timelineCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 0), Margin = new Padding(24, 8, 24, 0)
            };
            timelineCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            timelineCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            timelineCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            timelineCard.Controls.Add(new Label { Text = UiText.Get("Timeline"), AutoSize = true, Font = new Font(Font, FontStyle.Bold) }, 0, 0);
            timelineCard.Controls.Add(new Label { Text = UiText.Get("TimelineHint"), AutoSize = true, ForeColor = Muted }, 0, 1);
            timeline = new DualMarkerSlider
            {
                Name = "timeline", Dock = DockStyle.Fill, ForeColor = Muted, Enabled = false,
                FormatValue = value => "—"
            };
            timeline.ValuesChanged += timeline_ValuesChanged;
            timelineCard.Controls.Add(timeline, 0, 2);
            layout.Controls.Add(timelineCard, 0, 2);

            var markers = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Margin = new Padding(40, 12, 40, 6)
            };
            markers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            markers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            markers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            markers.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            markers.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            markers.Controls.Add(new Label { Text = UiText.Get("Start"), AutoSize = true }, 0, 0);
            markers.Controls.Add(new Label { Text = UiText.Get("End"), AutoSize = true }, 1, 0);
            startSeconds = new NumericUpDown
            {
                Name = "startSeconds", DecimalPlaces = 3, Increment = 0.1m, Width = 200,
                ThousandsSeparator = false, Enabled = false, TabIndex = 0
            };
            endSeconds = new NumericUpDown
            {
                Name = "endSeconds", DecimalPlaces = 3, Increment = 0.1m, Width = 200,
                ThousandsSeparator = false, Enabled = false, TabIndex = 1
            };
            startSeconds.ValueChanged += markerSeconds_ValueChanged;
            endSeconds.ValueChanged += markerSeconds_ValueChanged;
            markers.Controls.Add(startSeconds, 0, 1);
            markers.Controls.Add(endSeconds, 1, 1);
            resetButton = CreateButton("Reset", false);
            resetButton.Name = "resetButton";
            resetButton.Enabled = false;
            resetButton.TabIndex = 2;
            resetButton.Click += resetButton_Click;
            markers.Controls.Add(resetButton, 2, 1);
            layout.Controls.Add(markers, 0, 3);

            var output = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3, Margin = new Padding(24, 8, 24, 0)
            };
            for (int i = 0; i < 3; i++) output.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
            output.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            output.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            output.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            var outputTitle = new Label { Text = UiText.Get("Output"), AutoSize = true, Font = new Font(Font, FontStyle.Bold) };
            output.Controls.Add(outputTitle, 0, 0);
            output.SetColumnSpan(outputTitle, 3);
            phaseDetails = new Label[3];
            outputNames = new Label[3];
            string[] names = { "Rest", "Exercise", "Recovery" };
            Color[] colors = { DualMarkerSlider.RestColor, DualMarkerSlider.ExerciseColor, DualMarkerSlider.RecoveryColor };
            for (int i = 0; i < 3; i++)
            {
                var card = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White,
                    Padding = new Padding(12, 6, 12, 4), Margin = new Padding(i == 0 ? 0 : 6, 0, i == 2 ? 0 : 6, 0)
                };
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
                card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
                card.Controls.Add(new Label { Text = UiText.Get(names[i]), ForeColor = colors[i], Font = new Font(Font, FontStyle.Bold), AutoSize = true }, 0, 0);
                phaseDetails[i] = new Label { Dock = DockStyle.Fill, AutoSize = true, ForeColor = Muted, Text = "—" };
                outputNames[i] = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, Text = "—" };
                card.Controls.Add(phaseDetails[i], 0, 1);
                card.Controls.Add(outputNames[i], 0, 2);
                output.Controls.Add(card, i, 1);
            }
            var outputHint = new Label { Text = UiText.Get("OutputHint"), ForeColor = Muted, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
            output.Controls.Add(outputHint, 0, 2);
            output.SetColumnSpan(outputHint, 3);
            layout.Controls.Add(output, 0, 4);

            var feedback = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(24, 12, 24, 8) };
            feedback.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            feedback.RowStyles.Add(new RowStyle(SizeType.Absolute, 6));
            status = new Label { Name = "status", Text = UiText.Get("DropHint"), Dock = DockStyle.Fill, ForeColor = Accent };
            progress = new ProgressBar { Dock = DockStyle.Fill, Visible = false, Margin = Padding.Empty };
            feedback.Controls.Add(status, 0, 0);
            feedback.Controls.Add(progress, 0, 1);
            layout.Controls.Add(feedback, 0, 5);

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 12), Margin = Padding.Empty, WrapContents = false
            };
            exportButton = CreateButton("Export", true);
            exportButton.Name = "exportButton";
            exportButton.Enabled = false;
            exportButton.TabIndex = 0;
            openFolderButton = CreateButton("OpenFolder", false);
            openFolderButton.Name = "openFolderButton";
            openFolderButton.Enabled = false;
            openFolderButton.TabIndex = 1;
            exportButton.Click += exportButton_Click;
            openFolderButton.Click += openFolderButton_Click;
            footer.Controls.Add(exportButton);
            footer.Controls.Add(openFolderButton);
            layout.Controls.Add(footer, 0, 6);
            Controls.Add(layout);
            DragEnter += SplitterForm_DragEnter;
            DragDrop += SplitterForm_DragDrop;
            ResumeLayout(false);
        }

        private Button CreateButton(string resource, bool primary)
        {
            var button = new Button
            {
                Text = UiText.Get(resource), AutoSize = true, MinimumSize = new Size(125, 34),
                FlatStyle = FlatStyle.Flat, Padding = new Padding(12, 3, 12, 3),
                BackColor = primary ? Accent : Color.White,
                ForeColor = primary ? Color.White : ForeColor, UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(210, 220, 231);
            return button;
        }
    }
}
