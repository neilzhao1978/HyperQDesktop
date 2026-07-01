using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using GUIUtils;

namespace HyperQAnalysisRest.UI.Controls
{
	public class HQRestResultGraphs : UserControl
	{
		private static readonly string SZ_GreekMu = "(" + new string('μ', 1) + "V)";

		private RestHQGraph[] _graphECGControls;

		private IContainer components;

		private TableLayoutPanel tableLayoutGraphs;

		private BSPVerticalLabel bspLabelRMS;

		private RestHQGraph graphHQLeadI;

		private RestHQGraph graphHQLeadIII;

		private RestHQGraph graphHQLeadII;

		private RestHQGraph graphHQLeadAVF;

		private RestHQGraph graphHQLeadAVR;

		private RestHQGraph graphHQLeadAVL;

		private RestHQGraph graphHQLeadV1;

		private RestHQGraph graphHQLeadV2;

		private RestHQGraph graphHQLeadV3;

		private RestHQGraph graphHQLeadV4;

		private RestHQGraph graphHQLeadV5;

		private RestHQGraph graphHQLeadV6;

		private Panel panelTimeElapsed;

		public RestHQGraph[] GraphHQControls => _graphECGControls;

		public BSPVerticalLabel RMSLabel => bspLabelRMS;

		public HQRestResultGraphs()
		{
			InitializeComponent();
			bspLabelRMS.Text = "HyperQ " + SZ_GreekMu + "    ";
			_graphECGControls = new RestHQGraph[12]
			{
				graphHQLeadI, graphHQLeadII, graphHQLeadIII, graphHQLeadAVR, graphHQLeadAVL, graphHQLeadAVF, graphHQLeadV1, graphHQLeadV2, graphHQLeadV3, graphHQLeadV4,
				graphHQLeadV5, graphHQLeadV6
			};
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
			ChartFX.WinForms.Adornments.SolidBackground solidBackground = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground2 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground3 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground4 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground5 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground6 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground7 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground8 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground9 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground10 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground11 = new ChartFX.WinForms.Adornments.SolidBackground();
			ChartFX.WinForms.Adornments.SolidBackground solidBackground12 = new ChartFX.WinForms.Adornments.SolidBackground();
			this.tableLayoutGraphs = new System.Windows.Forms.TableLayoutPanel();
			this.bspLabelRMS = new GUIUtils.BSPVerticalLabel();
			this.panelTimeElapsed = new System.Windows.Forms.Panel();
			this.graphHQLeadII = new GUIUtils.RestHQGraph();
			this.graphHQLeadIII = new GUIUtils.RestHQGraph();
			this.graphHQLeadI = new GUIUtils.RestHQGraph();
			this.graphHQLeadAVR = new GUIUtils.RestHQGraph();
			this.graphHQLeadAVL = new GUIUtils.RestHQGraph();
			this.graphHQLeadAVF = new GUIUtils.RestHQGraph();
			this.graphHQLeadV1 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV2 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV3 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV5 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV6 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV4 = new GUIUtils.RestHQGraph();
			this.tableLayoutGraphs.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadII).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadIII).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadI).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVR).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVL).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVF).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV6).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV4).BeginInit();
			base.SuspendLayout();
			this.tableLayoutGraphs.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutGraphs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutGraphs.CausesValidation = false;
			this.tableLayoutGraphs.ColumnCount = 6;
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.545124f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72562f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72835f));
			this.tableLayoutGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.549669f));
			this.tableLayoutGraphs.Controls.Add(this.bspLabelRMS, 0, 1);
			this.tableLayoutGraphs.Controls.Add(this.panelTimeElapsed, 4, 0);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadII, 1, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadIII, 1, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadI, 1, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadAVR, 2, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadAVL, 2, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadAVF, 2, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV1, 3, 1);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV2, 3, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV3, 3, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV5, 4, 2);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV6, 4, 3);
			this.tableLayoutGraphs.Controls.Add(this.graphHQLeadV4, 4, 1);
			this.tableLayoutGraphs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutGraphs.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutGraphs.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutGraphs.Name = "tableLayoutGraphs";
			this.tableLayoutGraphs.RowCount = 5;
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutGraphs.Size = new System.Drawing.Size(800, 350);
			this.tableLayoutGraphs.TabIndex = 1;
			this.bspLabelRMS.Anchor = System.Windows.Forms.AnchorStyles.Right;
			this.bspLabelRMS.AntiAlias = true;
			this.bspLabelRMS.AutoSize = true;
			this.bspLabelRMS.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelRMS.CausesValidation = false;
			this.bspLabelRMS.Font = new System.Drawing.Font("Verdana", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.bspLabelRMS.ForeColor = System.Drawing.Color.FromArgb(199, 234, 251);
			this.bspLabelRMS.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.bspLabelRMS.LeftDirection = false;
			this.bspLabelRMS.Location = new System.Drawing.Point(5, 143);
			this.bspLabelRMS.Name = "bspLabelRMS";
			this.tableLayoutGraphs.SetRowSpan(this.bspLabelRMS, 3);
			this.bspLabelRMS.Size = new System.Drawing.Size(28, 72);
			this.bspLabelRMS.TabIndex = 262;
			this.bspLabelRMS.Text = "HyperQ   ";
			this.bspLabelRMS.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			this.panelTimeElapsed.BackColor = System.Drawing.Color.Transparent;
			this.panelTimeElapsed.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelTimeElapsed.Location = new System.Drawing.Point(582, 3);
			this.panelTimeElapsed.Name = "panelTimeElapsed";
			this.panelTimeElapsed.Size = new System.Drawing.Size(175, 23);
			this.panelTimeElapsed.TabIndex = 278;
			this.graphHQLeadII.AxisX.Visible = false;
			this.graphHQLeadII.BackColor = System.Drawing.Color.White;
			solidBackground.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground.Color = System.Drawing.Color.White;
			this.graphHQLeadII.Background = solidBackground;
			this.graphHQLeadII.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadII.CausesValidation = false;
			this.graphHQLeadII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadII.Highlight.Dimmed = false;
			this.graphHQLeadII.Highlight.Enabled = false;
			this.graphHQLeadII.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadII.Location = new System.Drawing.Point(39, 132);
			this.graphHQLeadII.Name = "graphHQLeadII";
			this.graphHQLeadII.Padding = new System.Windows.Forms.Padding(1);
			this.graphHQLeadII.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadII.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadII.TabIndex = 264;
			this.graphHQLeadIII.AxisX.Visible = false;
			this.graphHQLeadIII.BackColor = System.Drawing.Color.White;
			solidBackground2.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground2.Color = System.Drawing.Color.White;
			this.graphHQLeadIII.Background = solidBackground2;
			this.graphHQLeadIII.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadIII.CausesValidation = false;
			this.graphHQLeadIII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadIII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadIII.Highlight.Dimmed = false;
			this.graphHQLeadIII.Highlight.Enabled = false;
			this.graphHQLeadIII.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadIII.Location = new System.Drawing.Point(39, 232);
			this.graphHQLeadIII.Name = "graphHQLeadIII";
			this.graphHQLeadIII.Padding = new System.Windows.Forms.Padding(1);
			this.graphHQLeadIII.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadIII.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadIII.TabIndex = 265;
			this.graphHQLeadI.AxisX.Grids.Major.Color = System.Drawing.Color.FromArgb(195, 200, 204);
			this.graphHQLeadI.AxisX.Grids.Major.Visible = false;
			this.graphHQLeadI.AxisX.Visible = false;
			this.graphHQLeadI.AxisY.Grids.Major.Color = System.Drawing.Color.FromArgb(195, 200, 204);
			this.graphHQLeadI.AxisY2.Line.Color = System.Drawing.Color.FromArgb(195, 200, 204);
			this.graphHQLeadI.BackColor = System.Drawing.Color.White;
			solidBackground3.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground3.Color = System.Drawing.Color.White;
			this.graphHQLeadI.Background = solidBackground3;
			this.graphHQLeadI.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadI.CausesValidation = false;
			this.graphHQLeadI.DataGrid.BackColorHeader = System.Drawing.Color.FromArgb(109, 125, 138);
			this.graphHQLeadI.DataGrid.HorizontalGridColor = System.Drawing.Color.FromArgb(195, 200, 204);
			this.graphHQLeadI.DataGrid.VerticalGridColor = System.Drawing.Color.FromArgb(195, 200, 204);
			this.graphHQLeadI.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadI.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadI.Highlight.Dimmed = false;
			this.graphHQLeadI.Highlight.Enabled = false;
			this.graphHQLeadI.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadI.Location = new System.Drawing.Point(39, 32);
			this.graphHQLeadI.Name = "graphHQLeadI";
			this.graphHQLeadI.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadI.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadI.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadI.TabIndex = 263;
			this.graphHQLeadAVR.AxisX.Visible = false;
			this.graphHQLeadAVR.BackColor = System.Drawing.Color.White;
			solidBackground4.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground4.Color = System.Drawing.Color.White;
			this.graphHQLeadAVR.Background = solidBackground4;
			this.graphHQLeadAVR.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVR.CausesValidation = false;
			this.graphHQLeadAVR.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadAVR.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadAVR.Highlight.Dimmed = false;
			this.graphHQLeadAVR.Highlight.Enabled = false;
			this.graphHQLeadAVR.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadAVR.Location = new System.Drawing.Point(220, 32);
			this.graphHQLeadAVR.Name = "graphHQLeadAVR";
			this.graphHQLeadAVR.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadAVR.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadAVR.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadAVR.TabIndex = 266;
			this.graphHQLeadAVL.AxisX.Visible = false;
			this.graphHQLeadAVL.BackColor = System.Drawing.Color.White;
			solidBackground5.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground5.Color = System.Drawing.Color.White;
			this.graphHQLeadAVL.Background = solidBackground5;
			this.graphHQLeadAVL.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVL.CausesValidation = false;
			this.graphHQLeadAVL.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadAVL.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadAVL.Highlight.Dimmed = false;
			this.graphHQLeadAVL.Highlight.Enabled = false;
			this.graphHQLeadAVL.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadAVL.Location = new System.Drawing.Point(220, 132);
			this.graphHQLeadAVL.Name = "graphHQLeadAVL";
			this.graphHQLeadAVL.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadAVL.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadAVL.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadAVL.TabIndex = 267;
			this.graphHQLeadAVF.AxisX.Visible = false;
			this.graphHQLeadAVF.BackColor = System.Drawing.Color.White;
			solidBackground6.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground6.Color = System.Drawing.Color.White;
			this.graphHQLeadAVF.Background = solidBackground6;
			this.graphHQLeadAVF.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVF.CausesValidation = false;
			this.graphHQLeadAVF.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadAVF.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadAVF.Highlight.Dimmed = false;
			this.graphHQLeadAVF.Highlight.Enabled = false;
			this.graphHQLeadAVF.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadAVF.Location = new System.Drawing.Point(220, 232);
			this.graphHQLeadAVF.Name = "graphHQLeadAVF";
			this.graphHQLeadAVF.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadAVF.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadAVF.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadAVF.TabIndex = 268;
			this.graphHQLeadV1.AxisX.Visible = false;
			this.graphHQLeadV1.BackColor = System.Drawing.Color.White;
			solidBackground7.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground7.Color = System.Drawing.Color.White;
			this.graphHQLeadV1.Background = solidBackground7;
			this.graphHQLeadV1.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV1.CausesValidation = false;
			this.graphHQLeadV1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV1.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV1.Highlight.Dimmed = false;
			this.graphHQLeadV1.Highlight.Enabled = false;
			this.graphHQLeadV1.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV1.Location = new System.Drawing.Point(401, 32);
			this.graphHQLeadV1.Name = "graphHQLeadV1";
			this.graphHQLeadV1.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV1.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV1.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV1.TabIndex = 269;
			this.graphHQLeadV2.AxisX.Visible = false;
			this.graphHQLeadV2.BackColor = System.Drawing.Color.White;
			solidBackground8.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground8.Color = System.Drawing.Color.White;
			this.graphHQLeadV2.Background = solidBackground8;
			this.graphHQLeadV2.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV2.CausesValidation = false;
			this.graphHQLeadV2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV2.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV2.Highlight.Dimmed = false;
			this.graphHQLeadV2.Highlight.Enabled = false;
			this.graphHQLeadV2.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV2.Location = new System.Drawing.Point(401, 132);
			this.graphHQLeadV2.Name = "graphHQLeadV2";
			this.graphHQLeadV2.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV2.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV2.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV2.TabIndex = 270;
			this.graphHQLeadV3.AxisX.Visible = false;
			this.graphHQLeadV3.BackColor = System.Drawing.Color.White;
			solidBackground9.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground9.Color = System.Drawing.Color.White;
			this.graphHQLeadV3.Background = solidBackground9;
			this.graphHQLeadV3.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV3.CausesValidation = false;
			this.graphHQLeadV3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV3.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV3.Highlight.Dimmed = false;
			this.graphHQLeadV3.Highlight.Enabled = false;
			this.graphHQLeadV3.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV3.Location = new System.Drawing.Point(401, 232);
			this.graphHQLeadV3.Name = "graphHQLeadV3";
			this.graphHQLeadV3.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV3.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV3.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV3.TabIndex = 271;
			this.graphHQLeadV5.AxisX.Visible = false;
			this.graphHQLeadV5.BackColor = System.Drawing.Color.White;
			solidBackground10.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground10.Color = System.Drawing.Color.White;
			this.graphHQLeadV5.Background = solidBackground10;
			this.graphHQLeadV5.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV5.CausesValidation = false;
			this.graphHQLeadV5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV5.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV5.Highlight.Dimmed = false;
			this.graphHQLeadV5.Highlight.Enabled = false;
			this.graphHQLeadV5.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV5.Location = new System.Drawing.Point(582, 132);
			this.graphHQLeadV5.Name = "graphHQLeadV5";
			this.graphHQLeadV5.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV5.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV5.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV5.TabIndex = 273;
			this.graphHQLeadV6.AxisX.Visible = false;
			this.graphHQLeadV6.BackColor = System.Drawing.Color.White;
			solidBackground11.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground11.Color = System.Drawing.Color.White;
			this.graphHQLeadV6.Background = solidBackground11;
			this.graphHQLeadV6.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV6.CausesValidation = false;
			this.graphHQLeadV6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV6.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV6.Highlight.Dimmed = false;
			this.graphHQLeadV6.Highlight.Enabled = false;
			this.graphHQLeadV6.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV6.Location = new System.Drawing.Point(582, 232);
			this.graphHQLeadV6.Name = "graphHQLeadV6";
			this.graphHQLeadV6.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV6.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV6.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV6.TabIndex = 274;
			this.graphHQLeadV4.AxisX.Visible = false;
			this.graphHQLeadV4.BackColor = System.Drawing.Color.White;
			solidBackground12.AssemblyName = "ChartFX.WinForms.Adornments";
			solidBackground12.Color = System.Drawing.Color.White;
			this.graphHQLeadV4.Background = solidBackground12;
			this.graphHQLeadV4.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV4.CausesValidation = false;
			this.graphHQLeadV4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.graphHQLeadV4.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.graphHQLeadV4.Highlight.Dimmed = false;
			this.graphHQLeadV4.Highlight.Enabled = false;
			this.graphHQLeadV4.Highlight.Speed = ChartFX.WinForms.HighlightSpeed.Fast;
			this.graphHQLeadV4.Location = new System.Drawing.Point(582, 32);
			this.graphHQLeadV4.Name = "graphHQLeadV4";
			this.graphHQLeadV4.Padding = new System.Windows.Forms.Padding(3);
			this.graphHQLeadV4.PlotAreaColor = System.Drawing.Color.White;
			this.graphHQLeadV4.Size = new System.Drawing.Size(175, 94);
			this.graphHQLeadV4.TabIndex = 272;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutGraphs);
			base.Name = "HQRestResultGraphs";
			base.Size = new System.Drawing.Size(800, 350);
			this.tableLayoutGraphs.ResumeLayout(false);
			this.tableLayoutGraphs.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadII).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadIII).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadI).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVR).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVL).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVF).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV6).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV4).EndInit();
			base.ResumeLayout(false);
		}
	}
}
