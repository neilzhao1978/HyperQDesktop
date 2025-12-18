using BspUniform1.bspFileFormat;
using BspUniform1.WaveTools;
using iText.Commons.Utils;
using ScottPlot;
using ScottPlot.Plottable;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class HyperqTrends : Form
    {
        // Sampling: 6 points per minute (1 point = 10 seconds)
        private const int PointsPerMinute = 6;

        // Detection parameters (modifiable via TrackBars)
        private int SharpSmoothWin = 3;          // keep as a small integer or expose later
        private double paramMaxSpanMinutes = 3.0; // bound to trackBarTimeRange
        private double paramMinCumDrop = 0.08;  // bound to trackBarRelativeDrop (fraction)
        private double paramAbsDrop = 2.0;   // bound to trackBarAbsolutedDrop (μV)

        private const double EPS = 1e-12;
        private readonly ToolTip _toolTip = new ToolTip();

        // Segment to highlight
        public struct Segment
        {
            public int Start; // index of peak
            public int End;   // index of trough (or first crossing)
        }

        public static string ToTrimmedCsv(float[] values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            // If you don't want to enforce length 360, remove this check.

            int start = 0;
            int end = values.Length - 1;

            // Trim leading zeros
            while (start <= end && values[start] == 0f) start++;
            // Trim trailing zeros
            while (end >= start && values[end] == 0f) end--;

            // All zeros
            if (start > end) return string.Empty;

            var sb = new StringBuilder(capacity: (end - start + 1) * 8);
            for (int i = start; i <= end; i++)
            {
                if (i > start) sb.Append(',');
                sb.Append(values[i].ToString("R", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }

        public static List<Segment> DetectSharpDeclineSegmentsToTrough(
            double[] y,
            int smoothWin,
            double minCumDrop,
            int maxSpanPoints,
            double absDropThreshold,
            bool resetAfterEvent = true,
            bool isAnd = false)
        {
            const double EPS = 1e-12;
            var segments = new List<Segment>();
            if (y == null || y.Length < 2) return segments;

            var ys = (smoothWin <= 1) ? (double[])y.Clone() : MovingAverageCentered(y, smoothWin);

            int n = ys.Length;
            int peakIdx = 0;
            double peakVal = ys[0];

            for (int t = 1; t < n; t++)
            {
                if (ys[t] > peakVal)
                {
                    peakVal = ys[t];
                    peakIdx = t;
                    continue;
                }

                int windowEnd = Math.Min(n - 1, peakIdx + maxSpanPoints);
                if (t < windowEnd)
                    continue;

                int troughIdx = Math.Min(peakIdx + 1, windowEnd);
                double troughVal = ys[troughIdx];
                for (int j = peakIdx + 1; j <= windowEnd; j++)
                {
                    if (ys[j] < troughVal)
                    {
                        troughVal = ys[j];
                        troughIdx = j;
                    }
                }

                double denom = Math.Abs(peakVal) > 0 ? peakVal : (peakVal >= 0 ? EPS : -EPS);
                double absDrop = peakVal - troughVal;
                double relDrop = absDrop / denom;

                bool isSharp = (relDrop >= minCumDrop) || (absDrop >= absDropThreshold);

                if(isAnd)
                {
                    isSharp = (relDrop >= minCumDrop) && (absDrop >= absDropThreshold);
                }

                if (isSharp)
                {
                    segments.Add(new Segment { Start = peakIdx, End = troughIdx });

                    if (resetAfterEvent)
                    {
                        peakIdx = troughIdx;
                        peakVal = ys[troughIdx];
                    }

                    t = Math.Max(t, troughIdx);
                }
                else
                {
                    int newPeakIdx = peakIdx;
                    double newPeakVal = peakVal;
                    for (int j = peakIdx + 1; j <= windowEnd; j++)
                    {
                        if (ys[j] > newPeakVal)
                        {
                            newPeakVal = ys[j];
                            newPeakIdx = j;
                        }
                    }
                    peakIdx = newPeakIdx;
                    peakVal = newPeakVal;
                }
            }

            return segments;
        }

        private static double[] MovingAverageCentered(double[] x, int window)
        {
            if (window <= 1) return (double[])x.Clone();
            int n = x.Length;
            var y = new double[n];

            int left = (window - 1) / 2;
            int right = window - 1 - left;

            var ps = new double[n + 1];
            for (int i = 0; i < n; i++) ps[i + 1] = ps[i] + x[i];

            for (int i = 0; i < n; i++)
            {
                int start = Math.Max(0, i - left);
                int end = Math.Min(n - 1, i + right);
                double sum = ps[end + 1] - ps[start];
                int count = end - start + 1;
                y[i] = sum / Math.Max(1, count);
            }
            return y;
        }

        public HyperqTrends()
        {
            InitializeComponent();
        }
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private ExportExcelItem exportExcelItem = null;
        private HyperQTest hyperQTest = null;

        private string bspfileName = "";
        public string BspFileName { get => bspfileName; set => bspfileName = value; }

        private void hyperqTrends_Load(object sender, EventArgs e)
        {
            InitTrendParamControls();
            ShowHyperqStressTrend();
        }

        private void InitTrendParamControls()
        {
            // Time range in minutes: 0.5 .. 10.0 (0.1 min steps)
            trackBarTimeRange.Minimum = 5;    // 0.5 min
            trackBarTimeRange.Maximum = 60;  // 10.0 min
            trackBarTimeRange.TickFrequency = 5;
            trackBarTimeRange.SmallChange = 1;
            trackBarTimeRange.LargeChange = 5;
            trackBarTimeRange.Value = (int)Math.Round(paramMaxSpanMinutes * 10.0);

            // Relative drop in percent: 1% .. 80% (1% steps)
            trackBarRelativeDrop.Minimum = 1;
            trackBarRelativeDrop.Maximum = 80;
            trackBarRelativeDrop.TickFrequency = 5;
            trackBarRelativeDrop.SmallChange = 1;
            trackBarRelativeDrop.LargeChange = 5;
            trackBarRelativeDrop.Value = (int)Math.Round(paramMinCumDrop * 100.0);

            // Absolute drop in μV: 0.0 .. 5.0 (0.1 μV steps)
            trackBarAbsolutedDrop.Minimum = 0;
            trackBarAbsolutedDrop.Maximum = 50;
            trackBarAbsolutedDrop.TickFrequency = 5;
            trackBarAbsolutedDrop.SmallChange = 1;
            trackBarAbsolutedDrop.LargeChange = 5;
            trackBarAbsolutedDrop.Value = (int)Math.Round(paramAbsDrop * 10.0);

            // Avoid duplicate subscriptions if called more than once
            trackBarTimeRange.ValueChanged -= TrackBarParams_ValueChanged;
            trackBarRelativeDrop.ValueChanged -= TrackBarParams_ValueChanged;
            trackBarAbsolutedDrop.ValueChanged -= TrackBarParams_ValueChanged;

            trackBarTimeRange.ValueChanged += TrackBarParams_ValueChanged;
            trackBarRelativeDrop.ValueChanged += TrackBarParams_ValueChanged;
            trackBarAbsolutedDrop.ValueChanged += TrackBarParams_ValueChanged;

            UpdateTrackBarToolTips();
        }

        private void TrackBarParams_ValueChanged(object sender, EventArgs e)
        {
            // Pull values from TrackBars
            paramMaxSpanMinutes = trackBarTimeRange.Value / 10.0;     // minutes
            paramMinCumDrop = trackBarRelativeDrop.Value / 100.0; // fraction
            paramAbsDrop = trackBarAbsolutedDrop.Value / 10.0; // μV
            bool isAnd = this.checkBoxIsAnd.Checked;

            var param = new SharpParam
            {
                ParamMaxSpanMinutes = paramMaxSpanMinutes,
                ParamMinCumDrop = paramMinCumDrop,
                ParamAbsDrop = paramAbsDrop,
                IsAnd = this.checkBoxIsAnd.Checked
            };
            param.Save();

            UpdateTrackBarToolTips();

            if (this.hyperQTest != null)
                renderTrends(this.hyperQTest);
        }

        private void UpdateTrackBarToolTips()
        {
            if (_toolTip == null) return; // optional
            _toolTip.SetToolTip(trackBarTimeRange, $"{paramMaxSpanMinutes:F1} min");
            _toolTip.SetToolTip(trackBarRelativeDrop, $"{paramMinCumDrop:P0}");
            _toolTip.SetToolTip(trackBarAbsolutedDrop, $"{paramAbsDrop:F1} μV");
        }

        private void ShowHyperqStressTrend()
        {
            if (StringUtil.Equals(this.bspfileName, ""))
            {
                bspfileName = Program.mainForm.CurrentBspFileName;
            }
            var bspfileLoaded = bspfileName != null && bspfileName.Length > 0;
            if (!bspfileLoaded)
            {
                MessageBox.Show("No BSP file loaded. Please load a BSP file first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.exportExcelItem = Util.Instance.parseBspfile(bspfileName, out hyperQTest);

            this.labelHeadInfo.Text = string.Format("姓名:{0}         性别:{1}         年龄:{2}         身高:{3}         体重:{4}", exportExcelItem.Name, exportExcelItem.Gender, exportExcelItem.Age, exportExcelItem.Height, exportExcelItem.Weight);
            this.labelHeadInfo2.Text = string.Format("运动方案:{0}         运动时长:{1}         目标心率:{2}         最大心率:{3}         QRS持续时间:{4}", "BRUCE", exportExcelItem.ExerciseTime, exportExcelItem.TargetHr, exportExcelItem.MaxHeartRate, exportExcelItem.QrsDuration);

            renderTrends(hyperQTest);
        }

        private void renderTrends(HyperQTest hyperQTest)
        {
            renderDataInForm(hyperQTest, LeadName.I, ref this.formsPlotI);
            renderDataInForm(hyperQTest, LeadName.II, ref this.formsPlotIi);
            renderDataInForm(hyperQTest, LeadName.III, ref this.formsPlotIii);
            renderDataInForm(hyperQTest, LeadName.aVR, ref this.formsPlotAVR);
            renderDataInForm(hyperQTest, LeadName.aVL, ref this.formsPlotAVL);
            renderDataInForm(hyperQTest, LeadName.aVF, ref this.formsPlotAVF);
            renderDataInForm(hyperQTest, LeadName.V1, ref this.formsPlotV1);
            renderDataInForm(hyperQTest, LeadName.V2, ref this.formsPlotV2);
            renderDataInForm(hyperQTest, LeadName.V3, ref this.formsPlotV3);
            renderDataInForm(hyperQTest, LeadName.V4, ref this.formsPlotV4);
            renderDataInForm(hyperQTest, LeadName.V5, ref this.formsPlotV5);
            renderDataInForm(hyperQTest, LeadName.V6, ref this.formsPlotV6);
        }

        private IPlottable hrCurveShow = null;
        private void renderDataInForm(HyperQTest hyperQTest, LeadName leadName, ref FormsPlot plot)
        {

            List<float> data = hyperQTest.getCurve(leadName);
            var y = data.Where((item, index) => item > 0).ToArray();
            double[] dy = System.Array.ConvertAll(y, d => (double)d);

            var name  = hyperQTest.PatientInfos.PatientInfo.FirstName + " " + hyperQTest.PatientInfos.PatientInfo.UniqueId;

            var x = createArray<double>(0, dy.Length);
            double[] yPositions = { 0, 3, 6 };
            string[] yLabels = { "0", "3", "6" };

            double[] xPositions = null;
            string[] xLabels = null;

            IPlottable[] plottables = plot.Plot.GetPlottables();
            foreach (var item in plottables)
            {
                plot.Plot.Remove(item);
            }

            float maxPower;
            hyperQTest.getMaxPower(out maxPower);
            int startExecise = 0;
            int startRecovery = 0;
            hyperQTest.getExerciseTime(out startExecise, out startRecovery);

            plot.Plot.AddHorizontalSpan(-5, startExecise / 10);
            plot.Plot.AddHorizontalSpan(startExecise / 10, startRecovery / 10);
            plot.Plot.AddHorizontalSpan(startRecovery / 10, dy.Length + 5);
            createXLable(dy, out xPositions, out xLabels);
            plot.Plot.XAxis.ManualTickPositions(xPositions, xLabels);

            plot.Plot.SetAxisLimits(-5, dy.Length + 5, 0, maxPower + 1);

            Color lineColor = Color.Blue;

            if (hyperQTest.IsPositiveLead(leadName))
            {
                lineColor = Color.Red;
            }

            if (hyperQTest.IsBorderLead(leadName))
            {
                lineColor = Color.Yellow;
            }

            if (hyperQTest.IsNoiseLead(leadName))
            {
                lineColor = Color.Gray;
            }

            plot.Plot.AddSignal(System.Array.ConvertAll(dy, d => (double)d), 1, lineColor);
            bool isAnd = this.checkBoxIsAnd.Checked;

            if (this.checkBoxSharpDecline.Checked)
            {
                int maxSpanPts = (int)Math.Round(paramMaxSpanMinutes * PointsPerMinute);

                var segments = DetectSharpDeclineSegmentsToTrough(
                    dy,
                    smoothWin: SharpSmoothWin,
                    minCumDrop: paramMinCumDrop,
                    maxSpanPoints: maxSpanPts,
                    absDropThreshold: paramAbsDrop,
                    resetAfterEvent: true,
                    isAnd : isAnd
                    );

                foreach (var seg in segments)
                {
                    int s = Math.Max(0, seg.Start);
                    int e = Math.Min(dy.Length - 1, seg.End);
                    int len = e - s + 1;
                    if (len < 2) continue;

                    double[] xs = new double[len];
                    double[] ys = new double[len];
                    for (int i = 0; i < len; i++)
                    {
                        xs[i] = s + i;
                        ys[i] = dy[s + i];
                    }

                    plot.Plot.AddScatter(xs, ys, color: Color.Purple, lineWidth: 2, markerSize: 0);
                }
            }

            if (this.checkBoxShowHrCurve.Checked)
            {
                var hr = hyperQTest.getHeartRateCurve().Where((item, index) => item > 0).ToArray();
                hrCurveShow = plot.Plot.AddSignal(System.Array.ConvertAll(hr, d => (double)d));
                hrCurveShow.YAxisIndex = plot.Plot.RightAxis.AxisIndex;
                hrCurveShow.XAxisIndex = plot.Plot.XAxis.AxisIndex;

                plot.Plot.RightAxis.Ticks(true);
                plot.Plot.RightAxis.Color(Color.Green);
                plot.Plot.RightAxis.Label(leadName.ToString());
            }

            if (this.checkBoxShowRoiLine.Checked)
            {
                Double targetHr = Double.Parse(this.exportExcelItem.TargetHr);
                var hlineA = plot.Plot.AddHorizontalLine(targetHr);
                hlineA.YAxisIndex = 1;
                hlineA.PositionLabel = true;
                hlineA.PositionLabelOppositeAxis = true;
                hlineA.PositionLabelBackground = hlineA.Color;
            }

            if (this.checkBoxShowDecrease.Checked)
            {
                var abs = hyperQTest.getAbsoluteDeclineValue(leadName);
                var rel = hyperQTest.getRelativeDeclineValue(leadName);
                var label = String.Format("\u2193{0}%({1}μV)", rel, abs);
                Annotation annotation = new Annotation() { Label = label, Alignment = Alignment.UpperLeft };
                annotation.BackgroundColor = Color.Azure;

                annotation.Font.Name = "宋体";
                annotation.Font.Size = 20;
                plot.Plot.Add(annotation);
            }
            plot.Plot.XAxis.Grid(false);
            plot.Plot.Grid(color: Color.FromArgb(50, Color.Green));
            plot.Plot.Grid(lineStyle: LineStyle.Dot);
            plot.Plot.Grid(onTop: true);
            plot.Refresh();
        }

        private void createXLable(double[] values, out double[] xPositions, out string[] xLabels)
        {
            int minutes = values.Length * 10 / 60;
            List<double> positions = new List<double>();
            List<string> labels = new List<string>();
            for (int i = 0; i < minutes; i += 3)
            {
                positions.Add(Convert.ToDouble((i + 3) * 6));
                labels.Add(Convert.ToString(i));
            }
            xPositions = positions.ToArray();
            xLabels = labels.ToArray();
        }

        /*
        private void createYLable(float max, out double[] yPositions, out string[] yLabels)
        {
            int minutes = values.Length * 10 / 60;
            List<double> positions = new List<double>();
            List<string> labels = new List<string>();
            for (int i = 0; i < minutes; i += 3)
            {
                positions.Add(Convert.ToDouble((i + 3) * 6));
                labels.Add(Convert.ToString(i));
            }
            xPositions = positions.ToArray();
            xLabels = labels.ToArray();
        }
        */
        private T[] createArray<T>(int from, int to)
        {
            {
                T[] data = new T[to - from];
                for (int i = from; i < to; i++)
                {
                    data[i] = (T)Convert.ChangeType(i, typeof(T));
                }
                return data;
            }
        }

        private void checkBoxShowHrCurve_CheckedChanged(object sender, EventArgs e)
        {
            this.checkBoxShowRoiLine.Enabled = checkBoxShowHrCurve.Checked;
            if (!checkBoxShowHrCurve.Checked)
            {
                this.checkBoxShowRoiLine.Checked = false;
            }
            renderTrends(this.hyperQTest);
        }

        private void checkBoxShowRoiLine_CheckedChanged(object sender, EventArgs e)
        {
            renderTrends(this.hyperQTest);
        }

        private void checkBoxShowDecrease_CheckedChanged(object sender, EventArgs e)
        {
            renderTrends(this.hyperQTest);
        }

        private string ReadStringFromStream(Stream stream)
        {
            using (var reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }



        //create a file save dialog and return the destination file name
        private string getSaveFileName(string filter)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = filter;
            saveFileDialog.RestoreDirectory = true;

            //saveFileDialog.FileName = getOnlyFileName(trimExtention(Program.mainForm.CurrentXmlFileName)) + ".pdf";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                return saveFileDialog.FileName;
            }
            return null;
        }

        private void saveToPdf_Click(object sender, EventArgs e)
        {
            string pdfDest = getSaveFileName("pdf文件(*.pdf) | *.pdf");
            if (StringUtil.Equals(pdfDest, ""))
            {
                return;
            }
            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.pageTemplateToPdf.html"))
            {
                string htmlTemplate = ReadStringFromStream(fsRead);
                StringBuilder sb = new StringBuilder(htmlTemplate);
                string imageHtmlI = this.formsPlotI.Plot.GetImageHtml();
                string imageHtmlII = this.formsPlotIi.Plot.GetImageHtml();
                string imageHtmlIII = this.formsPlotIii.Plot.GetImageHtml();
                string imageHtmlAVR = this.formsPlotAVR.Plot.GetImageHtml();
                string imageHtmlAVL = this.formsPlotAVL.Plot.GetImageHtml();
                string imageHtmlAVF = this.formsPlotAVF.Plot.GetImageHtml();
                string imageHtmlV1 = this.formsPlotV1.Plot.GetImageHtml();
                string imageHtmlV2 = this.formsPlotV2.Plot.GetImageHtml();
                string imageHtmlV3 = this.formsPlotV3.Plot.GetImageHtml();
                string imageHtmlv4 = this.formsPlotV4.Plot.GetImageHtml();
                string imageHtmlV5 = this.formsPlotV5.Plot.GetImageHtml();
                string imageHtmlV6 = this.formsPlotV6.Plot.GetImageHtml();

                string trimDateTime(string dataTime) { return dataTime.Substring(0, dataTime.LastIndexOf(" ")); }
                string result = sb.Replace("img#1", imageHtmlI)
                .Replace("img#2", imageHtmlII)
                .Replace("img#3", imageHtmlIII)
                .Replace("img#aVR", imageHtmlAVR)
                .Replace("img#aVL", imageHtmlAVL)
                .Replace("img#aVF", imageHtmlAVF)
                .Replace("img#V1", imageHtmlV1)
                .Replace("img#V2", imageHtmlV2)
                .Replace("img#V3", imageHtmlV3)
                .Replace("img#V4", imageHtmlv4)
                .Replace("img#V5", imageHtmlV5)
                .Replace("img#V6", imageHtmlV6)
                .Replace("Text#name", this.exportExcelItem.Name)
                .Replace("Text#age", this.exportExcelItem.Age)
                .Replace("Text#gender", this.exportExcelItem.Gender)
                .Replace("Text#Height", this.exportExcelItem.Height)
                .Replace("Text#Weight", this.exportExcelItem.Weight)
                .Replace("Text#Protocol", "Bruce")
                .Replace("Text#Duration", this.exportExcelItem.ExerciseTime)
                .Replace("Text#MaxHr", this.exportExcelItem.MaxHeartRate)
                .Replace("Text#QRSDuration", this.exportExcelItem.QrsDuration)
                .Replace("Text#Result", "待诊断")
                .Replace("Text#Date", trimDateTime(this.exportExcelItem.StartTime))
                .Replace("Text#PositiveNum", this.exportExcelItem.NumberOfPositives)
                .ToString();

                string replaceExtention(string fileName, string extention)
                {
                    return fileName.Substring(0, fileName.LastIndexOf(".")) + extention;
                }
                string htmlFileName = replaceExtention(pdfDest, ".html");
                // save the result to file
                File.WriteAllText(htmlFileName, result);
                System.IO.FileInfo fi = new FileInfo(pdfDest);

                var doc = SetPdfDocument(result);
                doc.Save(pdfDest);
                MessageBox.Show("保存成功");
            }
        }

        private PdfDocument SetPdfDocument(string html)
        {
            var converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
            html = HttpUtility.HtmlDecode(html);

            return converter.ConvertHtmlString(html);
        }

        private string getDataPathFromConf()
        {
            bool hasFilePathKey = cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePathKey)
            {
                cfg.AppSettings.Settings.Add("FilePath", "");
            }
            return cfg.AppSettings.Settings["FilePath"].Value;
        }

        private void createEmptyFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
        private HyperqRestWave hyperqRestWave = null;
        private HyperqRestWave hyperqExcRestWave = null;
        private HyperqRestWave hyperqRecoverRestWave = null;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            string replaceExtention(string fileName, string extention)
            {
                return "new_" + fileName.Substring(0, fileName.LastIndexOf(".")) + extention;
            }

            string getOnlyFileName(string path)
            {
                return path.Substring(path.LastIndexOf("\\") + 1);
            }

            string getOnlyPath(string fileName)
            {
                return fileName.Substring(0, fileName.LastIndexOf("\\"));
            }

            CheckBox checkBox = (CheckBox)sender;
            if (!checkBox.Checked)
            {
                if (hyperqRestWave != null)
                {
                    hyperqRestWave.Close();
                    hyperqRestWave = null;
                }
                return;
            }

            string sourceFileName = Program.mdiHyperQ.CurrentXmlFileName;
            if (!File.Exists(sourceFileName))
            {
                return;
            }

            string targetXmlFileName = partialAnalyze(sourceFileName, FileExtractor.REST_SUFFIX, false, true);
            targetXmlFileName = targetXmlFileName.Replace("/", "\\");

            string restPartBspFileName = getOnlyPath(targetXmlFileName) + "\\" + replaceExtention(getOnlyFileName(targetXmlFileName), "_bsp");

            if (!File.Exists(restPartBspFileName))
            {
                Thread thread = Util.Instance.createRestAnalysisThread(targetXmlFileName, false, true);
                thread.Start();
                // OriginalSignaleGenerator.Instance.BatchOriginalWaveGenerate(targetXmlFileName);
                thread.Join();
            }
            if (this.hyperqRestWave == null)
            {
                this.hyperqRestWave = new HyperqRestWave();
                hyperqRestWave.StartPosition = FormStartPosition.Manual;
                hyperqRestWave.BspfileName = restPartBspFileName;
                hyperqRestWave.SourceFileName = targetXmlFileName;
                hyperqRestWave.MdiParent = this.MdiParent;
                hyperqRestWave.Text = "静息阶段平均高频";
                hyperqRestWave.Show();
            }
            else
            {
                hyperqRestWave.BringToFront();
            }
        }

        public string partialAnalyze(string fileName, string suffix, Boolean overwrite, Boolean quiet = false)
        {

            string latestFile = fileName;
            if (latestFile.Length == 0)
            {
                MessageBox.Show("请先打开一个测试。");
                return "";
            }
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("请确认是否删除了打开的文件。");
                return "";
            }
            bool alreadyDone = false;
            string recoverPeriodFileName = getPeroidFile(latestFile, suffix, overwrite, out alreadyDone);
            return recoverPeriodFileName;
        }

        private string getPeroidFile(string sourceFile, string suffix, Boolean overwrite, out Boolean alreadyDone)
        {
            FileExtractor.Instance.openFile(sourceFile);
            alreadyDone = false;
            if (!FileExtractor.Instance.isEdanFile())
            {
                MessageBox.Show("不支持的文件格式，请联系系统管理员。");
                return "";
            }

            FileExtractor.Instance.getExerciseRange();

            string targetFileName = Util.Instance.getTargetFileNameIfExists(sourceFile, suffix);
            bool alreadyHasFile = targetFileName.Length != 0;
            alreadyDone = alreadyHasFile;
            if (alreadyHasFile)
            {
                if (overwrite)
                {
                    FileInfo f = new FileInfo(targetFileName);
                    f.Delete();
                }
                else
                {
                    return targetFileName;
                }
            }

            string recoverPeriodFileName = FileExtractor.Instance.duplicateXmlFile(sourceFile, suffix);
            FileExtractor.Instance.clearRedundantInfo(recoverPeriodFileName, suffix);
            FileExtractor.Instance.addPatientNameWithSuffix(recoverPeriodFileName, suffix);
            return recoverPeriodFileName;
        }

        private void renderRestSignalRest(BspUniform1.bspFileFormat.HyperQTest hyperQTestRest)
        {
            renderDataInForm(hyperQTestRest, LeadName.I, ref this.formsPlotI);
            renderDataInForm(hyperQTestRest, LeadName.II, ref this.formsPlotIi);
            renderDataInForm(hyperQTestRest, LeadName.III, ref this.formsPlotIii);
            renderDataInForm(hyperQTestRest, LeadName.aVR, ref this.formsPlotAVR);
            renderDataInForm(hyperQTestRest, LeadName.aVL, ref this.formsPlotAVL);
            renderDataInForm(hyperQTestRest, LeadName.aVF, ref this.formsPlotAVF);
            renderDataInForm(hyperQTestRest, LeadName.V1, ref this.formsPlotV1);
            renderDataInForm(hyperQTestRest, LeadName.V2, ref this.formsPlotV2);
            renderDataInForm(hyperQTestRest, LeadName.V3, ref this.formsPlotV3);
            renderDataInForm(hyperQTestRest, LeadName.V4, ref this.formsPlotV4);
            renderDataInForm(hyperQTestRest, LeadName.V5, ref this.formsPlotV5);
            renderDataInForm(hyperQTestRest, LeadName.V6, ref this.formsPlotV6);
        }

        private void renderDataInForm(BspUniform1.bspFileFormat.HyperQTest hyperQTestRest, LeadName leadName, ref FormsPlot plot)
        {
            var data = hyperQTestRest.getSignal(leadName);
            var y = data.ToArray();
            double[] dy = System.Array.ConvertAll(y, d => (double)d);

            var x = createArray<double>(0, dy.Length);


            IPlottable[] plottables = plot.Plot.GetPlottables();
            foreach (var item in plottables)
            {
                plot.Plot.Remove(item);
            }

            Color lineColor = Color.Blue;
            plot.Plot.AddSignal(System.Array.ConvertAll(dy, d => (double)d), 1, lineColor);
            plot.Refresh();
        }

        private void checkBoxRecover_CheckedChanged(object sender, EventArgs e)
        {
            string replaceExtention(string fileName, string extention)
            {
                return "new_" + fileName.Substring(0, fileName.LastIndexOf(".")) + extention;
            }

            string getOnlyFileName(string path)
            {
                return path.Substring(path.LastIndexOf("\\") + 1);
            }

            string getOnlyPath(string fileName)
            {
                return fileName.Substring(0, fileName.LastIndexOf("\\"));
            }

            CheckBox checkBox = (CheckBox)sender;
            if (!checkBox.Checked)
            {
                if (hyperqRecoverRestWave != null)
                {
                    hyperqRecoverRestWave.Close();
                    hyperqRecoverRestWave = null;
                }
                return;
            }

            string sourceFileName = Program.mdiHyperQ.CurrentXmlFileName;
            if (!File.Exists(sourceFileName))
            {
                return;
            }

            string targetXmlFileName = partialAnalyze(sourceFileName, FileExtractor.RECOVER_SUFFIX, false, true);
            targetXmlFileName = targetXmlFileName.Replace("/", "\\");

            string restPartBspFileName = getOnlyPath(targetXmlFileName) + "\\" + replaceExtention(getOnlyFileName(targetXmlFileName), "_bsp");

            if (!File.Exists(restPartBspFileName))
            {
                Thread thread = Util.Instance.createRestAnalysisThread(targetXmlFileName, false, true);
                thread.Start();
                thread.Join();
            }
            if (this.hyperqRecoverRestWave == null)
            {
                this.hyperqRecoverRestWave = new HyperqRestWave();
                hyperqRecoverRestWave.StartPosition = FormStartPosition.Manual;
                hyperqRecoverRestWave.BspfileName = restPartBspFileName;
                hyperqRecoverRestWave.SourceFileName = targetXmlFileName;
                hyperqRecoverRestWave.MdiParent = this.MdiParent;
                hyperqRecoverRestWave.Text = "恢复阶段平均高频";
                hyperqRecoverRestWave.Show();
            }
            else
            {
                hyperqRecoverRestWave.BringToFront();
            }
        }

        private void checkBoxExe_CheckedChanged(object sender, EventArgs e)
        {
            string replaceExtention(string fileName, string extention)
            {
                return "new_" + fileName.Substring(0, fileName.LastIndexOf(".")) + extention;
            }

            string getOnlyFileName(string path)
            {
                return path.Substring(path.LastIndexOf("\\") + 1);
            }

            string getOnlyPath(string fileName)
            {
                return fileName.Substring(0, fileName.LastIndexOf("\\"));
            }

            CheckBox checkBox = (CheckBox)sender;
            if (!checkBox.Checked)
            {
                if (hyperqExcRestWave != null)
                {
                    hyperqExcRestWave.Close();
                    hyperqExcRestWave = null;
                }
                return;
            }

            string sourceFileName = Program.mdiHyperQ.CurrentXmlFileName;
            if (!File.Exists(sourceFileName))
            {
                return;
            }

            string targetXmlFileName = partialAnalyze(sourceFileName, FileExtractor.EXERCISE_SUFFIX, false, true);
            targetXmlFileName = targetXmlFileName.Replace("/", "\\");

            string restPartBspFileName = getOnlyPath(targetXmlFileName) + "\\" + replaceExtention(getOnlyFileName(targetXmlFileName), "_bsp");

            if (!File.Exists(restPartBspFileName))
            {
                Thread thread = Util.Instance.createRestAnalysisThread(targetXmlFileName, false, true);
                thread.Start();
                thread.Join();
            }
            if (this.hyperqExcRestWave == null)
            {
                this.hyperqExcRestWave = new HyperqRestWave();
                hyperqExcRestWave.StartPosition = FormStartPosition.Manual;
                hyperqExcRestWave.BspfileName = restPartBspFileName;
                hyperqExcRestWave.SourceFileName = targetXmlFileName;
                hyperqExcRestWave.MdiParent = this.MdiParent;
                hyperqExcRestWave.Text = "运动阶段平均高频";
                hyperqExcRestWave.Show();
            }
            else
            {
                hyperqExcRestWave.BringToFront();
            }
        }

        private void checkBoxSharpDecline_CheckedChanged(object sender, EventArgs e)
        {
            renderTrends(this.hyperQTest);
        }

        private void checkBoxIsAnd_CheckedChanged(object sender, EventArgs e)
        {
            var param = new SharpParam
            {
                ParamMaxSpanMinutes = paramMaxSpanMinutes,
                ParamMinCumDrop = paramMinCumDrop,
                ParamAbsDrop = paramAbsDrop,
                IsAnd = this.checkBoxIsAnd.Checked
            };
            param.Save();

            renderTrends(this.hyperQTest);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EcgDataProcessor processor = new EcgDataProcessor();
            var dataPath = getDataPathFromConf();
            processor.ExportDerivativesToJson(this.hyperQTest, dataPath, smoothWindowSize: 5);
            MessageBox.Show("斜率导出成功！");
        }
    }

}
