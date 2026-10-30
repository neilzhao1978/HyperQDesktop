using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StressExamSplitter
{
    public partial class SplitterForm : Form
    {
        private readonly string initialPath;
        private StressExam exam;
        private bool busy;
        private bool syncingMarkers;

        public SplitterForm() : this(null) { }

        public SplitterForm(string path)
        {
            initialPath = path;
            InitializeComponent();
            SetBusy(false);
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!string.IsNullOrWhiteSpace(initialPath)) await LoadExamAsync(initialPath);
        }

        private async void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Filter = UiText.Get("FileFilter"), Title = UiText.Get("Input"),
                CheckFileExists = true, Multiselect = false, RestoreDirectory = true
            })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) await LoadExamAsync(dialog.FileName);
            }
        }

        internal async Task LoadExamAsync(string path)
        {
            if (busy) return;
            exam = null;
            filePath.Text = path;
            summary.Text = "";
            timeline.FormatValue = value => "—";
            timeline.Invalidate();
            foreach (Label label in outputNames) label.Text = "—";
            foreach (Label label in phaseDetails) label.Text = "—";
            SetBusy(true);
            progress.Style = ProgressBarStyle.Marquee;
            status.Text = UiText.Get("Loading");
            try
            {
                exam = await Task.Run(() => StressExam.Load(path));
                filePath.Text = exam.SourcePath;
                summary.Text = UiText.Format("Summary", exam.ChannelCount, exam.SamplesPerSecond, FormatElapsed(exam.DurationSeconds));
                syncingMarkers = true;
                try
                {
                    startSeconds.Maximum = endSeconds.Maximum = decimal.Ceiling(exam.DurationSeconds * 1000) / 1000;
                    StressExam loadedExam = exam;
                    timeline.FormatValue = value => FormatElapsed(value * loadedExam.SampleIntervalSeconds);
                    timeline.SmallChange = Math.Max(1, (int)Math.Min(int.MaxValue / 10, decimal.Round(0.1m / exam.SampleIntervalSeconds)));
                    timeline.SetRange(exam.SampleCount, exam.ExerciseStartSample, exam.ExerciseEndSample);
                }
                finally { syncingMarkers = false; }
                UpdateMarkers();
                status.Text = UiText.Get(exam.HasExerciseRange ? "Detected" : "RangeMissing");
                if (exam.AssumedSampleRate) status.Text += " " + UiText.Get("AssumedRate");
            }
            catch (Exception ex)
            {
                exam = null;
                ShowError(ex);
            }
            finally { SetBusy(false); }
        }

        private void timeline_ValuesChanged(object sender, EventArgs e)
        {
            if (!syncingMarkers && exam != null) UpdateMarkers();
        }

        private void markerSeconds_ValueChanged(object sender, EventArgs e)
        {
            if (syncingMarkers || exam == null) return;
            var input = (NumericUpDown)sender;
            int value = (int)Math.Min(exam.SampleCount, decimal.Round(input.Value / exam.SampleIntervalSeconds, 0, MidpointRounding.AwayFromZero));
            if (input == startSeconds) timeline.MoveLower(value);
            else timeline.MoveUpper(value);
            UpdateMarkers();
        }

        private void UpdateMarkers()
        {
            syncingMarkers = true;
            try
            {
                startSeconds.Value = decimal.Round(timeline.LowerValue * exam.SampleIntervalSeconds, 3);
                endSeconds.Value = decimal.Round(timeline.UpperValue * exam.SampleIntervalSeconds, 3);
                int[] boundaries = { 0, timeline.LowerValue, timeline.UpperValue, exam.SampleCount };
                string[] paths = exam.GetOutputPaths();
                for (int i = 0; i < 3; i++)
                {
                    decimal start = boundaries[i] * exam.SampleIntervalSeconds;
                    decimal end = boundaries[i + 1] * exam.SampleIntervalSeconds;
                    phaseDetails[i].Text = UiText.Format("PhaseDetails", FormatElapsed(start), FormatElapsed(end), FormatElapsed(end - start));
                    outputNames[i].Text = Path.GetFileName(paths[i]);
                    toolTip.SetToolTip(outputNames[i], paths[i]);
                }
            }
            finally { syncingMarkers = false; }
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            if (exam == null) return;
            timeline.SetRange(exam.SampleCount, exam.ExerciseStartSample, exam.ExerciseEndSample);
            UpdateMarkers();
        }

        private async void exportButton_Click(object sender, EventArgs e)
        {
            if (busy || exam == null) return;
            string[] existing = exam.GetOutputPaths().Where(File.Exists).ToArray();
            bool overwrite = existing.Length > 0;
            if (overwrite && MessageBox.Show(this, UiText.Format("Overwrite", string.Join(Environment.NewLine, existing.Select(Path.GetFileName))),
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int start = timeline.LowerValue;
            int end = timeline.UpperValue;
            StressExam source = exam;
            SetBusy(true);
            progress.Style = ProgressBarStyle.Continuous;
            progress.Value = 0;
            status.Text = UiText.Get("Exporting");
            var progressUpdates = new Progress<int>(value => progress.Value = value);
            try
            {
                await Task.Run(() => source.Split(start, end, overwrite, progressUpdates));
                status.Text = UiText.Get("Complete");
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private void openFolderButton_Click(object sender, EventArgs e)
        {
            if (exam == null) return;
            try { Process.Start(new ProcessStartInfo(Path.GetDirectoryName(exam.SourcePath)) { UseShellExecute = true }); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void SetBusy(bool value)
        {
            busy = value;
            bool ready = !busy && exam != null;
            browseButton.Enabled = !busy;
            timeline.Enabled = startSeconds.Enabled = endSeconds.Enabled = resetButton.Enabled = ready;
            exportButton.Enabled = openFolderButton.Enabled = ready;
            progress.Visible = busy;
            UseWaitCursor = busy;
        }

        private void ShowError(Exception ex)
        {
            status.Text = UiText.Format("Error", ex.Message);
            MessageBox.Show(this, status.Text, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (busy) { e.Cancel = true; status.Text = UiText.Get("BusyClose"); }
            base.OnFormClosing(e);
        }

        private void SplitterForm_DragEnter(object sender, DragEventArgs e)
        {
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            e.Effect = !busy && paths?.Length == 1 && string.Equals(Path.GetExtension(paths[0]), ".xml", StringComparison.OrdinalIgnoreCase)
                ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void SplitterForm_DragDrop(object sender, DragEventArgs e)
        {
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (!busy && paths?.Length == 1) await LoadExamAsync(paths[0]);
        }

        internal static string FormatElapsed(decimal seconds)
        {
            long total = (long)decimal.Round(seconds * 1000);
            return (total / 60000).ToString("00") + ":" + (total / 1000 % 60).ToString("00") + "." + (total % 1000).ToString("000");
        }
    }
}
