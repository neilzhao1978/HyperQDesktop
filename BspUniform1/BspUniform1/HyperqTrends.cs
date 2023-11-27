using BspUniform1.bspFileFormat;
using MathNet.Numerics;
using ScottPlot;
using ScottPlot.Plottable;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iText.Html2pdf;
using NPOI.SS.Formula.Functions;
using iText.Html2pdf.Resolver.Font;
using System.Configuration;
using System.Reflection;
using System.Text;
using iText.Html2pdf.Attach;
using iText.Layout;
using iText.StyledXmlParser.Node;
using iText.Html2pdf.Attach.Impl.Tags;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using System.Security.Policy;
using System.Threading;
using iText.Html2pdf.Attach.Impl;
using iText.Html2pdf.Css.Apply.Impl;
using iText.StyledXmlParser.Css.Media;
using System.Resources;
using System.Diagnostics;
using iText.Commons.Utils;

namespace BspUniform1
{
    public partial class HyperqTrends : Form
    {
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
            ShowHyperqStressTrend();
        }

        private void ShowHyperqStressTrend()
        {
            if(StringUtil.Equals(this.bspfileName, ""))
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
        private void renderDataInForm(HyperQTest hyperQTest, LeadName leadName,ref FormsPlot plot)
        {

            var data = hyperQTest.getCurve(leadName);
            var y = data.Where((item, index) => item > 0).ToArray();
            double[] dy = System.Array.ConvertAll(y, d => (double)d);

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

            plot.Plot.AddSignal(System.Array.ConvertAll(dy, d => (double)d),1, lineColor);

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
            int minutes = values.Length*10/60;
            List<double> positions = new List<double>();
            List<string> labels = new List<string>();
            for(int i = 0;i < minutes; i+=3)
            {
                positions.Add(Convert.ToDouble((i+3)*6));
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
            var provider = new DefaultFontProvider(true, true, true);

            string pdfDest = getSaveFileName("pdf文件(*.pdf) | *.pdf");
            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.pageTemplateToPdf.html"))
            {
                string htmlTemplate = ReadStringFromStream(fsRead);
                StringBuilder sb = new StringBuilder(htmlTemplate);
                string imageHtmlI = this.formsPlotI.Plot.GetImageHTML();
                string imageHtmlII = this.formsPlotIi.Plot.GetImageHTML();
                string imageHtmlIII = this.formsPlotIii.Plot.GetImageHTML();
                string imageHtmlAVR = this.formsPlotAVR.Plot.GetImageHTML();
                string imageHtmlAVL = this.formsPlotAVL.Plot.GetImageHTML();
                string imageHtmlAVF = this.formsPlotAVF.Plot.GetImageHTML();
                string imageHtmlV1 = this.formsPlotV1.Plot.GetImageHTML();
                string imageHtmlV2 = this.formsPlotV2.Plot.GetImageHTML();
                string imageHtmlV3 = this.formsPlotV3.Plot.GetImageHTML();
                string imageHtmlv4 = this.formsPlotV4.Plot.GetImageHTML();
                string imageHtmlV5 = this.formsPlotV5.Plot.GetImageHTML();
                string imageHtmlV6 = this.formsPlotV6.Plot.GetImageHTML();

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
                System.IO.FileInfo fi = new FileInfo(pdfDest);  //例 outFile = "d:\newQuotation.pdf"
                PdfWriter writer = new PdfWriter(fi);

                PdfDocument pdf = new PdfDocument(writer);
                PageSize a4 = PageSize.A4;
                a4.ApplyMargins(20, 20, 20, 20, false);     //if true the rectangle will expand, otherwise it will shrink
                pdf.SetDefaultPageSize(a4);
                ConverterProperties prop = new ConverterProperties();
                
                prop.SetFontProvider(provider);
                var p = new DefaultTagWorkerFactory();
                var css = new DefaultCssApplierFactory();
                MediaDeviceDescription mediaDeviceDescription
                    = new MediaDeviceDescription(MediaType.PRINT);
                mediaDeviceDescription.SetWidth(a4.GetWidth());
                prop.SetMediaDeviceDescription(mediaDeviceDescription);
                prop.SetTagWorkerFactory(p);
                prop.SetCssApplierFactory(css);

                HtmlConverter.ConvertToPdf(result, pdf, prop);
            }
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
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }
        }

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
            
            string getOnlyPath(string fileName) { 
                return fileName.Substring(0, fileName.LastIndexOf("\\")); 
            }
            
            CheckBox checkBox = (CheckBox)sender;
            if(!checkBox.Checked)
            {
                this.checkBoxShowHrCurve.Enabled = true;
                this.checkBoxShowRoiLine.Enabled = true;
                this.checkBoxShowDecrease.Enabled = true;
                
                renderTrends(this.hyperQTest);
                return;
            }

            string sourceFileName = Program.mainForm.CurrentXmlFileName;
            if (!File.Exists(sourceFileName))
            {
                return;
            }
            
            string targetXmlFileName = Program.mainForm.partialAnalyze(FileExtractor.REST_SUFFIX, false, true);
            targetXmlFileName = targetXmlFileName.Replace("/", "\\");

            string restPartBspFileName = getOnlyPath(targetXmlFileName) + "\\" + replaceExtention(getOnlyFileName(targetXmlFileName), "_bsp");
            
            const int TimeLimitation = 120;
            Util.Instance.WaitForFileReadyWithTimeLimitation(restPartBspFileName, TimeLimitation);
            BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
            ExportExcelItemRest exportExcelItemRest = Util.Instance.parseRestBspfile(restPartBspFileName, out hyperQRestTest);
            renderRestSignalRest(hyperQRestTest);
            this.checkBoxShowHrCurve.Enabled = false;
            this.checkBoxShowRoiLine.Enabled = false;
            this.checkBoxShowDecrease.Enabled = false;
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
    }

}
