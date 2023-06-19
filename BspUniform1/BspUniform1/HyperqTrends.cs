using BspUniform1.bspFileFormat;
using ECGConversion.ECGDemographics;
using NPOI.HPSF;
using NPOI.SS.Formula.Functions;
using ScottPlot;
using ScottPlot.Plottable;
using ScottPlot.Renderable;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BspUniform1
{
    public partial class HyperqTrends : Form
    {
        public HyperqTrends()
        {
            InitializeComponent();
        }

        private ExportExcelItem exportExcelItem = null;
        private HyperQTest hyperQTest = null;

        private void hyperqTrends_Load(object sender, EventArgs e)
        {

            var bspfileName = Program.mainForm.CurrentBspFileName;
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
    }
}
