using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GUIUtils;
using GUIUtils.BSPChart;

namespace HyperQAnalysisRest.UI.Controls
{
	public class HQRestGraphs : UserControl
	{
		private ECGChart[] _graphECGControls;

		private IContainer components;

		private TableLayoutPanel tableLayoutGraphs;

		private ECGChart graphECGLeadI;

		private ECGChart graphECGLeadIII;

		private ECGChart graphECGLeadII;

		private ECGChart graphECGLeadAVF;

		private ECGChart graphECGLeadAVR;

		private ECGChart graphECGLeadAVL;

		private ECGChart graphECGLeadV1;

		private ECGChart graphECGLeadV2;

		private ECGChart graphECGLeadV3;

		private ECGChart graphECGLeadV4;

		private ECGChart graphECGLeadV5;

		private ECGChart graphECGLeadV6;

		private BSPLabel labelTotalTime1;

		private Panel panelTimeElapsed;

		private BSPLabel labelElapsed2;

		private BSPVerticalLabel bspLabelscale;

		private Panel panelFilters;

		private BSPCheckBox checkBoxBaseline;

		private BSPLabel labelecgFilters;

		private BSPCheckBox checkBoxEMG;

		private BSPCheckBox checkBox5060Hz;

		public ECGChart[] GraphHQControls => _graphECGControls;

		public BSPLabel TotalTime => labelTotalTime1;

		public HQRestGraphs()
		{
			InitializeComponent();
			_graphECGControls = new ECGChart[12]
			{
				graphECGLeadI, graphECGLeadII, graphECGLeadIII, graphECGLeadAVR, graphECGLeadAVL, graphECGLeadAVF, graphECGLeadV1, graphECGLeadV2, graphECGLeadV3, graphECGLeadV4,
				graphECGLeadV5, graphECGLeadV6
			};
		}

		private void checkBoxEMG_CheckedChanged(object sender, EventArgs e)
		{
			_ = checkBoxEMG.Checked;
		}

		private void checkBox5060Hz_CheckedChanged(object sender, EventArgs e)
		{
			_ = checkBoxBaseline.Checked;
		}

		private void checkBoxBaseline_CheckedChanged(object sender, EventArgs e)
		{
			_ = checkBox5060Hz.Checked;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Controls.HQRestGraphs));
			this.tableLayoutGraphs = new System.Windows.Forms.TableLayoutPanel();
			this.bspLabelscale = new GUIUtils.BSPVerticalLabel();
			this.graphECGLeadII = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadIII = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadI = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadAVR = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadAVL = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadAVF = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV1 = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV2 = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV3 = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV4 = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV5 = new GUIUtils.BSPChart.ECGChart();
			this.graphECGLeadV6 = new GUIUtils.BSPChart.ECGChart();
			this.panelTimeElapsed = new System.Windows.Forms.Panel();
			this.labelTotalTime1 = new GUIUtils.BSPLabel();
			this.labelElapsed2 = new GUIUtils.BSPLabel();
			this.panelFilters = new System.Windows.Forms.Panel();
			this.checkBoxBaseline = new GUIUtils.BSPCheckBox();
			this.labelecgFilters = new GUIUtils.BSPLabel();
			this.checkBoxEMG = new GUIUtils.BSPCheckBox();
			this.checkBox5060Hz = new GUIUtils.BSPCheckBox();
			this.tableLayoutGraphs.SuspendLayout();
			this.panelTimeElapsed.SuspendLayout();
			this.panelFilters.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutGraphs.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutGraphs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.tableLayoutGraphs.ColumnCount = 6;
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.545124f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72835f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.549669f));
			this.tableLayoutGraphs.Controls.Add(this.bspLabelscale, 5, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadII, 1, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadIII, 1, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadI, 1, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadAVR, 2, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadAVL, 2, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadAVF, 2, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV1, 3, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV2, 3, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV3, 3, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV4, 4, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV5, 4, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphECGLeadV6, 4, 3);
			this.tableLayoutGraphs.Controls.Add(this.panelTimeElapsed, 4, 0);
			this.tableLayoutGraphs.Controls.Add(this.panelFilters, 1, 0);
			this.tableLayoutGraphs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutGraphs.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutGraphs.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutGraphs.Name = "tableLayoutGraphs";
			this.tableLayoutGraphs.RowCount = 5;
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31f));
			this.tableLayoutGraphs.Size = new System.Drawing.Size(1200, 538);
			this.tableLayoutGraphs.TabIndex = 1;
			this.bspLabelscale.Anchor = System.Windows.Forms.AnchorStyles.Right;
			this.bspLabelscale.AntiAlias = true;
			this.bspLabelscale.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelscale.CausesValidation = false;
			this.bspLabelscale.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.bspLabelscale.ForeColor = System.Drawing.Color.FromArgb(199, 234, 251);
			this.bspLabelscale.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.bspLabelscale.LeftDirection = false;
			this.bspLabelscale.Location = new System.Drawing.Point(1154, 243);
			this.bspLabelscale.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.bspLabelscale.Name = "bspLabelscale";
			this.tableLayoutGraphs.SetRowSpan(this.bspLabelscale, 3);
			this.bspLabelscale.Size = new System.Drawing.Size(42, 251);
			this.bspLabelscale.TabIndex = 278;
			this.bspLabelscale.Text = "25mm/s  10mm/mV ";
			this.bspLabelscale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.graphECGLeadII.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadII.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadII.CleanSpace = 20;
			this.graphECGLeadII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadII.Location = new System.Drawing.Point(58, 204);
			this.graphECGLeadII.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadII.Name = "graphECGLeadII";
			this.graphECGLeadII.NotesCount = 0;
			this.graphECGLeadII.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadII.RealTimeMode = true;
			this.graphECGLeadII.ShowZoomCursor = false;
			this.graphECGLeadII.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadII.TabIndex = 264;
			this.graphECGLeadII.Text = "II";
			this.graphECGLeadII.XScale = 2f;
			this.graphECGLeadII.YScale = 2f;
			this.graphECGLeadIII.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadIII.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadIII.CleanSpace = 20;
			this.graphECGLeadIII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadIII.Location = new System.Drawing.Point(58, 358);
			this.graphECGLeadIII.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadIII.Name = "graphECGLeadIII";
			this.graphECGLeadIII.NotesCount = 0;
			this.graphECGLeadIII.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadIII.RealTimeMode = true;
			this.graphECGLeadIII.ShowZoomCursor = false;
			this.graphECGLeadIII.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadIII.TabIndex = 265;
			this.graphECGLeadIII.Text = "III";
			this.graphECGLeadIII.XScale = 2f;
			this.graphECGLeadIII.YScale = 2f;
			this.graphECGLeadI.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadI.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadI.CleanSpace = 20;
			this.graphECGLeadI.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadI.Location = new System.Drawing.Point(58, 50);
			this.graphECGLeadI.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadI.Name = "graphECGLeadI";
			this.graphECGLeadI.NotesCount = 0;
			this.graphECGLeadI.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadI.RealTimeMode = true;
			this.graphECGLeadI.ShowZoomCursor = false;
			this.graphECGLeadI.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadI.TabIndex = 263;
			this.graphECGLeadI.Text = "I";
			this.graphECGLeadI.XScale = 2f;
			this.graphECGLeadI.YScale = 2f;
			this.graphECGLeadAVR.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadAVR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadAVR.CleanSpace = 20;
			this.graphECGLeadAVR.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadAVR.Location = new System.Drawing.Point(330, 50);
			this.graphECGLeadAVR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVR.Name = "graphECGLeadAVR";
			this.graphECGLeadAVR.NotesCount = 0;
			this.graphECGLeadAVR.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVR.RealTimeMode = true;
			this.graphECGLeadAVR.ShowZoomCursor = false;
			this.graphECGLeadAVR.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadAVR.TabIndex = 266;
			this.graphECGLeadAVR.Text = "aVR";
			this.graphECGLeadAVR.XScale = 2f;
			this.graphECGLeadAVR.YScale = 2f;
			this.graphECGLeadAVL.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadAVL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadAVL.CleanSpace = 20;
			this.graphECGLeadAVL.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadAVL.Location = new System.Drawing.Point(330, 204);
			this.graphECGLeadAVL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVL.Name = "graphECGLeadAVL";
			this.graphECGLeadAVL.NotesCount = 0;
			this.graphECGLeadAVL.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVL.RealTimeMode = true;
			this.graphECGLeadAVL.ShowZoomCursor = false;
			this.graphECGLeadAVL.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadAVL.TabIndex = 267;
			this.graphECGLeadAVL.Text = "aVL";
			this.graphECGLeadAVL.XScale = 2f;
			this.graphECGLeadAVL.YScale = 2f;
			this.graphECGLeadAVF.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadAVF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadAVF.CleanSpace = 20;
			this.graphECGLeadAVF.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadAVF.Location = new System.Drawing.Point(330, 358);
			this.graphECGLeadAVF.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVF.Name = "graphECGLeadAVF";
			this.graphECGLeadAVF.NotesCount = 0;
			this.graphECGLeadAVF.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadAVF.RealTimeMode = true;
			this.graphECGLeadAVF.ShowZoomCursor = false;
			this.graphECGLeadAVF.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadAVF.TabIndex = 268;
			this.graphECGLeadAVF.Text = "aVF";
			this.graphECGLeadAVF.XScale = 2f;
			this.graphECGLeadAVF.YScale = 2f;
			this.graphECGLeadV1.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV1.CleanSpace = 20;
			this.graphECGLeadV1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV1.Location = new System.Drawing.Point(602, 50);
			this.graphECGLeadV1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV1.Name = "graphECGLeadV1";
			this.graphECGLeadV1.NotesCount = 0;
			this.graphECGLeadV1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV1.RealTimeMode = true;
			this.graphECGLeadV1.ShowZoomCursor = false;
			this.graphECGLeadV1.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV1.TabIndex = 269;
			this.graphECGLeadV1.Text = "V1";
			this.graphECGLeadV1.XScale = 2f;
			this.graphECGLeadV1.YScale = 2f;
			this.graphECGLeadV2.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV2.CleanSpace = 20;
			this.graphECGLeadV2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV2.Location = new System.Drawing.Point(602, 204);
			this.graphECGLeadV2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV2.Name = "graphECGLeadV2";
			this.graphECGLeadV2.NotesCount = 0;
			this.graphECGLeadV2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV2.RealTimeMode = true;
			this.graphECGLeadV2.ShowZoomCursor = false;
			this.graphECGLeadV2.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV2.TabIndex = 270;
			this.graphECGLeadV2.Text = "V2";
			this.graphECGLeadV2.XScale = 2f;
			this.graphECGLeadV2.YScale = 2f;
			this.graphECGLeadV3.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV3.CleanSpace = 20;
			this.graphECGLeadV3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV3.Location = new System.Drawing.Point(602, 358);
			this.graphECGLeadV3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV3.Name = "graphECGLeadV3";
			this.graphECGLeadV3.NotesCount = 0;
			this.graphECGLeadV3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV3.RealTimeMode = true;
			this.graphECGLeadV3.ShowZoomCursor = false;
			this.graphECGLeadV3.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV3.TabIndex = 271;
			this.graphECGLeadV3.Text = "V3";
			this.graphECGLeadV3.XScale = 2f;
			this.graphECGLeadV3.YScale = 2f;
			this.graphECGLeadV4.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV4.CleanSpace = 20;
			this.graphECGLeadV4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV4.Location = new System.Drawing.Point(874, 50);
			this.graphECGLeadV4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV4.Name = "graphECGLeadV4";
			this.graphECGLeadV4.NotesCount = 0;
			this.graphECGLeadV4.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV4.RealTimeMode = true;
			this.graphECGLeadV4.ShowZoomCursor = false;
			this.graphECGLeadV4.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV4.TabIndex = 272;
			this.graphECGLeadV4.Text = "V4";
			this.graphECGLeadV4.XScale = 2f;
			this.graphECGLeadV4.YScale = 2f;
			this.graphECGLeadV5.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV5.CleanSpace = 20;
			this.graphECGLeadV5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV5.Location = new System.Drawing.Point(874, 204);
			this.graphECGLeadV5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV5.Name = "graphECGLeadV5";
			this.graphECGLeadV5.NotesCount = 0;
			this.graphECGLeadV5.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV5.RealTimeMode = true;
			this.graphECGLeadV5.ShowZoomCursor = false;
			this.graphECGLeadV5.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV5.TabIndex = 273;
			this.graphECGLeadV5.Text = "V5";
			this.graphECGLeadV5.XScale = 2f;
			this.graphECGLeadV5.YScale = 2f;
			this.graphECGLeadV6.BackColor = System.Drawing.Color.Transparent;
			this.graphECGLeadV6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.graphECGLeadV6.CleanSpace = 20;
			this.graphECGLeadV6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphECGLeadV6.Location = new System.Drawing.Point(874, 358);
			this.graphECGLeadV6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV6.Name = "graphECGLeadV6";
			this.graphECGLeadV6.NotesCount = 0;
			this.graphECGLeadV6.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.graphECGLeadV6.RealTimeMode = true;
			this.graphECGLeadV6.ShowZoomCursor = false;
			this.graphECGLeadV6.Size = new System.Drawing.Size(264, 144);
			this.graphECGLeadV6.TabIndex = 274;
			this.graphECGLeadV6.Text = "V6";
			this.graphECGLeadV6.XScale = 2f;
			this.graphECGLeadV6.YScale = 2f;
			this.panelTimeElapsed.Controls.Add(this.labelTotalTime1);
			this.panelTimeElapsed.Controls.Add(this.labelElapsed2);
			this.panelTimeElapsed.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelTimeElapsed.Location = new System.Drawing.Point(874, 5);
			this.panelTimeElapsed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.panelTimeElapsed.Name = "panelTimeElapsed";
			this.panelTimeElapsed.Size = new System.Drawing.Size(264, 35);
			this.panelTimeElapsed.TabIndex = 277;
			this.labelTotalTime1.AntiAlias = true;
			this.labelTotalTime1.AutoSize = true;
			this.labelTotalTime1.BackColor = System.Drawing.Color.Transparent;
			this.labelTotalTime1.Cursor = System.Windows.Forms.Cursors.Default;
			this.labelTotalTime1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelTotalTime1.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelTotalTime1.ForeColor = System.Drawing.Color.White;
			this.labelTotalTime1.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelTotalTime1.ImagePosition");
			this.labelTotalTime1.Location = new System.Drawing.Point(116, 0);
			this.labelTotalTime1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelTotalTime1.Name = "labelTotalTime1";
			this.labelTotalTime1.Size = new System.Drawing.Size(84, 29);
			this.labelTotalTime1.TabIndex = 275;
			this.labelTotalTime1.Text = "00:00";
			this.labelElapsed2.AntiAlias = true;
			this.labelElapsed2.AutoSize = true;
			this.labelElapsed2.Cursor = System.Windows.Forms.Cursors.Default;
			this.labelElapsed2.Dock = System.Windows.Forms.DockStyle.Left;
			this.labelElapsed2.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelElapsed2.ForeColor = System.Drawing.Color.White;
			this.labelElapsed2.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelElapsed2.ImagePosition");
			this.labelElapsed2.Location = new System.Drawing.Point(0, 0);
			this.labelElapsed2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelElapsed2.Name = "labelElapsed2";
			this.labelElapsed2.Size = new System.Drawing.Size(116, 29);
			this.labelElapsed2.TabIndex = 276;
			this.labelElapsed2.Text = "Elapsed:";
			this.tableLayoutGraphs.SetColumnSpan(this.panelFilters, 3);
			this.panelFilters.Controls.Add(this.checkBoxBaseline);
			this.panelFilters.Controls.Add(this.labelecgFilters);
			this.panelFilters.Controls.Add(this.checkBoxEMG);
			this.panelFilters.Controls.Add(this.checkBox5060Hz);
			this.panelFilters.Location = new System.Drawing.Point(58, 5);
			this.panelFilters.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.panelFilters.Name = "panelFilters";
			this.panelFilters.Size = new System.Drawing.Size(806, 35);
			this.panelFilters.TabIndex = 284;
			this.panelFilters.Visible = false;
			this.checkBoxBaseline.AntiAliasText = true;
			this.checkBoxBaseline.AutoSize = true;
			this.checkBoxBaseline.BackColor = System.Drawing.Color.Transparent;
			this.checkBoxBaseline.Font = new System.Drawing.Font("Verdana", 9f);
			this.checkBoxBaseline.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
			this.checkBoxBaseline.Image = null;
			this.checkBoxBaseline.ImageCheckedInactive = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageCheckedInactive");
			this.checkBoxBaseline.ImageCheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageCheckedMouseOver");
			this.checkBoxBaseline.ImageCheckedNormal = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageCheckedNormal");
			this.checkBoxBaseline.ImageCheckedPressed = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageCheckedPressed");
			this.checkBoxBaseline.ImageUncheckedInactive = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageUncheckedInactive");
			this.checkBoxBaseline.ImageUncheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageUncheckedMouseOver");
			this.checkBoxBaseline.ImageUncheckedNormal = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageUncheckedNormal");
			this.checkBoxBaseline.ImageUncheckedPressed = (System.Drawing.Image)resources.GetObject("checkBoxBaseline.ImageUncheckedPressed");
			this.checkBoxBaseline.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.checkBoxBaseline.Location = new System.Drawing.Point(210, 5);
			this.checkBoxBaseline.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.checkBoxBaseline.Modified = false;
			this.checkBoxBaseline.Name = "checkBoxBaseline";
			this.checkBoxBaseline.Size = new System.Drawing.Size(111, 26);
			this.checkBoxBaseline.TabIndex = 280;
			this.checkBoxBaseline.Text = "Baseline";
			this.checkBoxBaseline.UseVisualStyleBackColor = true;
			this.checkBoxBaseline.CheckedChanged += new System.EventHandler(checkBoxBaseline_CheckedChanged);
			this.labelecgFilters.AntiAlias = true;
			this.labelecgFilters.AutoSize = true;
			this.labelecgFilters.BackColor = System.Drawing.Color.Transparent;
			this.labelecgFilters.Cursor = System.Windows.Forms.Cursors.Default;
			this.labelecgFilters.Font = new System.Drawing.Font("Verdana", 9f);
			this.labelecgFilters.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
			this.labelecgFilters.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelecgFilters.ImagePosition");
			this.labelecgFilters.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.labelecgFilters.Location = new System.Drawing.Point(0, 6);
			this.labelecgFilters.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelecgFilters.Name = "labelecgFilters";
			this.labelecgFilters.Size = new System.Drawing.Size(79, 22);
			this.labelecgFilters.TabIndex = 282;
			this.labelecgFilters.Text = "Filters: ";
			this.checkBoxEMG.AntiAliasText = true;
			this.checkBoxEMG.AutoSize = true;
			this.checkBoxEMG.BackColor = System.Drawing.Color.Transparent;
			this.checkBoxEMG.Font = new System.Drawing.Font("Verdana", 9f);
			this.checkBoxEMG.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
			this.checkBoxEMG.Image = null;
			this.checkBoxEMG.ImageCheckedInactive = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageCheckedInactive");
			this.checkBoxEMG.ImageCheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageCheckedMouseOver");
			this.checkBoxEMG.ImageCheckedNormal = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageCheckedNormal");
			this.checkBoxEMG.ImageCheckedPressed = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageCheckedPressed");
			this.checkBoxEMG.ImageUncheckedInactive = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageUncheckedInactive");
			this.checkBoxEMG.ImageUncheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageUncheckedMouseOver");
			this.checkBoxEMG.ImageUncheckedNormal = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageUncheckedNormal");
			this.checkBoxEMG.ImageUncheckedPressed = (System.Drawing.Image)resources.GetObject("checkBoxEMG.ImageUncheckedPressed");
			this.checkBoxEMG.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.checkBoxEMG.Location = new System.Drawing.Point(90, 5);
			this.checkBoxEMG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.checkBoxEMG.Modified = false;
			this.checkBoxEMG.Name = "checkBoxEMG";
			this.checkBoxEMG.Size = new System.Drawing.Size(76, 26);
			this.checkBoxEMG.TabIndex = 279;
			this.checkBoxEMG.Text = "EMG";
			this.checkBoxEMG.UseVisualStyleBackColor = true;
			this.checkBoxEMG.CheckedChanged += new System.EventHandler(checkBoxEMG_CheckedChanged);
			this.checkBox5060Hz.AntiAliasText = true;
			this.checkBox5060Hz.AutoSize = true;
			this.checkBox5060Hz.BackColor = System.Drawing.Color.Transparent;
			this.checkBox5060Hz.Font = new System.Drawing.Font("Verdana", 9f);
			this.checkBox5060Hz.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
			this.checkBox5060Hz.Image = null;
			this.checkBox5060Hz.ImageCheckedInactive = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageCheckedInactive");
			this.checkBox5060Hz.ImageCheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageCheckedMouseOver");
			this.checkBox5060Hz.ImageCheckedNormal = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageCheckedNormal");
			this.checkBox5060Hz.ImageCheckedPressed = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageCheckedPressed");
			this.checkBox5060Hz.ImageUncheckedInactive = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageUncheckedInactive");
			this.checkBox5060Hz.ImageUncheckedMouseOver = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageUncheckedMouseOver");
			this.checkBox5060Hz.ImageUncheckedNormal = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageUncheckedNormal");
			this.checkBox5060Hz.ImageUncheckedPressed = (System.Drawing.Image)resources.GetObject("checkBox5060Hz.ImageUncheckedPressed");
			this.checkBox5060Hz.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.checkBox5060Hz.Location = new System.Drawing.Point(356, 5);
			this.checkBox5060Hz.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.checkBox5060Hz.Modified = false;
			this.checkBox5060Hz.Name = "checkBox5060Hz";
			this.checkBox5060Hz.Size = new System.Drawing.Size(117, 26);
			this.checkBox5060Hz.TabIndex = 281;
			this.checkBox5060Hz.Text = "50/60 Hz";
			this.checkBox5060Hz.UseVisualStyleBackColor = true;
			this.checkBox5060Hz.CheckedChanged += new System.EventHandler(checkBox5060Hz_CheckedChanged);
			base.AutoScaleDimensions = new System.Drawing.SizeF(9f, 20f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutGraphs);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "HQRestGraphs";
			base.Size = new System.Drawing.Size(1200, 538);
			this.tableLayoutGraphs.ResumeLayout(false);
			this.panelTimeElapsed.ResumeLayout(false);
			this.panelTimeElapsed.PerformLayout();
			this.panelFilters.ResumeLayout(false);
			this.panelFilters.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
