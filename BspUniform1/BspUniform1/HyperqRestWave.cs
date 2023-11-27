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

namespace BspUniform1
{
    public partial class HyperqRestWave : Form
    {
        public HyperqRestWave()
        {
            InitializeComponent();
        }
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private ExportExcelItemRest exportExcelItemRest = null;
        BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;

        private void hyperqRest_Load(object sender, EventArgs e)
        {
            ShowHyperqRestQrs();
        }

        private string sourceFileName = "";
        public string SourceFileName
        {
            get => sourceFileName; set => sourceFileName = value;
        }

        private string bspfileName = "";
        public string BspfileName
        {
            get => bspfileName; set => bspfileName = value;
        }

        private void ShowHyperqRestQrs()
        {
            if(this.sourceFileName.Length == 0)
            {
                sourceFileName = Program.mainForm.CurrentXmlFileName;
            }
            if (!File.Exists(sourceFileName))
            {
                return;
            }
            if(this.bspfileName.Length == 0)
            {
                this.bspfileName = Program.mainForm.CurrentBspFileName;
            }

            ECG_TYPE ecgType = Util.Instance.GetFileType(sourceFileName);
            if(ecgType != ECG_TYPE.REST)
            {
                MessageBox.Show("当前文件不是静息心电图文件");
                return;
            }
            var bspfileLoaded = bspfileName != null && bspfileName.Length > 0;
            if (!bspfileLoaded)
            {
                Util.Instance.createRestAnalysisThread(sourceFileName);
            }

            const int TimeLimitation = 120;
            Util.Instance.WaitForFileReadyWithTimeLimitation(bspfileName, TimeLimitation);

            exportExcelItemRest = Util.Instance.parseRestBspfile(bspfileName, out hyperQRestTest);
            this.labelHeadInfo.Text = string.Format("姓名:{0}         性别:{1}         年龄:{2}         身高:{3}         体重:{4}", exportExcelItemRest.Name, exportExcelItemRest.Gender, exportExcelItemRest.Age, exportExcelItemRest.Height, exportExcelItemRest.Weight);
            this.labelHeadInfo2.Text = string.Format("QRS持续时间:{0}", exportExcelItemRest.QrsDuration);

            renderRestSignalRest(hyperQRestTest);
        }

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
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.pageTemplateToPdfRest.html"))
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
                .Replace("Text#name", this.exportExcelItemRest.Name)
                .Replace("Text#age", this.exportExcelItemRest.Age)
                .Replace("Text#gender", this.exportExcelItemRest.Gender)
                .Replace("Text#Height", this.exportExcelItemRest.Height)
                .Replace("Text#Weight", this.exportExcelItemRest.Weight)
                .Replace("Text#Duration", this.exportExcelItemRest.QrsDuration)
                .Replace("Text#Result", "待诊断")
                .Replace("Text#Date", trimDateTime(this.exportExcelItemRest.StartTime))
                .Replace("Text#PositiveNum", this.exportExcelItemRest.NumberOfPositives)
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

        private IPlottable hrCurveShow = null;

        private int getMaxPosion(List<double> curve)
        {
            int maxPosion = 0;
            double max = curve[0];
            for (int i = 0; i < curve.Count; i++)
            {
                if (curve[i] > max)
                {
                    max = curve[i];
                    maxPosion = i;
                }
            }
            return maxPosion;
        }

        private int getMaxPosion(double[] curve)
        {
            List<double> curveList = new List<double>(curve);
            return getMaxPosion(curveList);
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
            plot.Plot.RightAxis.Color(Color.Green);
            plot.Plot.RightAxis.Label(leadName.ToString());

            if (this.checkBoxShowEnvolope.Checked)
            {
                List<float> envolopData = hyperQTestRest.getEnvolope(leadName);
                // convert envolop data to double list 
                double[] envolopDataDouble = System.Array.ConvertAll(envolopData.ToArray(), d => (double)d);
                List<Double> envolopDataDoubleList = new List<double>(envolopDataDouble);

                // get max position
                int maxPosionOfEnvolop = getMaxPosion(envolopDataDoubleList);

                // get max position of signal
                int maxPositionOfSignal = getMaxPosion(dy);

                int offset = maxPositionOfSignal - maxPosionOfEnvolop;

                var xs = DataGen.Consecutive(envolopDataDoubleList.Count);
                xs = System.Array.ConvertAll(xs, d => d + offset);

                hrCurveShow = plot.Plot.AddScatterLines(xs, 
                    System.Array.ConvertAll(envolopDataDoubleList.ToArray(), d => (Double)d),
                    Color.Red,
                    3,
                    LineStyle.Solid,
                    null
                    );

                hrCurveShow.XAxisIndex = plot.Plot.XAxis.AxisIndex;

                
                var abs = hyperQTestRest.getHfmi(leadName);

                var label = String.Format("{0}", abs);
                Annotation annotation = new Annotation() { Label = label, Alignment = Alignment.UpperRight };
                annotation.BackgroundColor = Color.Azure;

                annotation.Font.Name = "宋体";
                annotation.Font.Size = 15;
                plot.Plot.Add(annotation);

            }
            plot.Refresh();
        }

        private void checkBoxShowEnvolope_CheckedChanged(object sender, EventArgs e)
        {
            renderRestSignalRest(hyperQRestTest);
        }

        private void checkBoxEcg_CheckedChanged(object sender, EventArgs e)
        {
            if(this.checkBoxEcg.Checked)
            {
                Util.Instance.KillProcess("ecgview1");
                Util.Instance.OpenRestEcg(sourceFileName);
            } else
            {
                Util.Instance.KillProcess("ecgview1");
            }
        }
    }

}
