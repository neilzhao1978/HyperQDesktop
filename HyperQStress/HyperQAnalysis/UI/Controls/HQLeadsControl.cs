using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;

namespace HyperQAnalysis.UI.Controls
{
	public class HQLeadsControl : UserControl
	{
		private readonly Control[] _graphHQControls;

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel;

		private HQGraphControl hqchartI;

		private HQGraphControl hqchartII;

		private HQGraphControl hqchartIII;

		private HQGraphControl hqchartaVR;

		private HQGraphControl hqchartaVL;

		private HQGraphControl hqchartaVF;

		private HQGraphControl hqchartV1;

		private HQGraphControl hqchartV2;

		private HQGraphControl hqchartV3;

		private HQGraphControl hqchartV4;

		private HQGraphControl hqchartV5;

		private HQGraphControl hqchartV6;

		private BSPVerticalLabel bspHQLabel3;

		private BSPVerticalLabel bspVerticalLabel1;

		private BSPVerticalLabel bspVerticalLabel2;

		private Label labelhqtime2;

		private Label label1;

		private Label label2;

		private Label label3;

		public Control[] GraphHQControls => _graphHQControls;

		public HQLeadsControl()
		{
			InitializeComponent();
			_graphHQControls = new Control[12]
			{
				hqchartI, hqchartII, hqchartIII, hqchartaVR, hqchartaVL, hqchartaVF, hqchartV1, hqchartV2, hqchartV3, hqchartV4,
				hqchartV5, hqchartV6
			};
			LoadResources();
		}

		private void LoadResources()
		{
			labelhqtime2.Text = Texts.TimeMinutes;
			label1.Text = Texts.TimeMinutes;
			label2.Text = Texts.TimeMinutes;
			label3.Text = Texts.TimeMinutes;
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
			this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
			this.labelhqtime2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.hqchartI = new GUIUtils.HQGraphControl();
			this.hqchartaVR = new GUIUtils.HQGraphControl();
			this.hqchartV1 = new GUIUtils.HQGraphControl();
			this.hqchartV4 = new GUIUtils.HQGraphControl();
			this.hqchartII = new GUIUtils.HQGraphControl();
			this.hqchartaVL = new GUIUtils.HQGraphControl();
			this.hqchartV2 = new GUIUtils.HQGraphControl();
			this.hqchartV5 = new GUIUtils.HQGraphControl();
			this.hqchartIII = new GUIUtils.HQGraphControl();
			this.hqchartaVF = new GUIUtils.HQGraphControl();
			this.hqchartV3 = new GUIUtils.HQGraphControl();
			this.hqchartV6 = new GUIUtils.HQGraphControl();
			this.bspHQLabel3 = new GUIUtils.BSPVerticalLabel();
			this.bspVerticalLabel1 = new GUIUtils.BSPVerticalLabel();
			this.bspVerticalLabel2 = new GUIUtils.BSPVerticalLabel();
			this.tableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel.ColumnCount = 6;
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.54909f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72545f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72545f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72545f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.72545f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 4.54909f));
			this.tableLayoutPanel.Controls.Add(this.hqchartI, 1, 1);
			this.tableLayoutPanel.Controls.Add(this.hqchartaVR, 2, 1);
			this.tableLayoutPanel.Controls.Add(this.hqchartV1, 3, 1);
			this.tableLayoutPanel.Controls.Add(this.hqchartV4, 4, 1);
			this.tableLayoutPanel.Controls.Add(this.hqchartII, 1, 2);
			this.tableLayoutPanel.Controls.Add(this.hqchartaVL, 2, 2);
			this.tableLayoutPanel.Controls.Add(this.hqchartV2, 3, 2);
			this.tableLayoutPanel.Controls.Add(this.hqchartV5, 4, 2);
			this.tableLayoutPanel.Controls.Add(this.hqchartIII, 1, 3);
			this.tableLayoutPanel.Controls.Add(this.hqchartaVF, 2, 3);
			this.tableLayoutPanel.Controls.Add(this.hqchartV3, 3, 3);
			this.tableLayoutPanel.Controls.Add(this.hqchartV6, 4, 3);
			this.tableLayoutPanel.Controls.Add(this.bspHQLabel3, 0, 1);
			this.tableLayoutPanel.Controls.Add(this.bspVerticalLabel1, 0, 2);
			this.tableLayoutPanel.Controls.Add(this.bspVerticalLabel2, 0, 3);
			this.tableLayoutPanel.Controls.Add(this.labelhqtime2, 1, 4);
			this.tableLayoutPanel.Controls.Add(this.label1, 2, 4);
			this.tableLayoutPanel.Controls.Add(this.label2, 3, 4);
			this.tableLayoutPanel.Controls.Add(this.label3, 4, 4);
			this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel.Name = "tableLayoutPanel";
			this.tableLayoutPanel.RowCount = 5;
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel.Size = new System.Drawing.Size(800, 350);
			this.tableLayoutPanel.TabIndex = 0;
			this.labelhqtime2.AutoSize = true;
			this.labelhqtime2.BackColor = System.Drawing.Color.Transparent;
			this.labelhqtime2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelhqtime2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.labelhqtime2.Location = new System.Drawing.Point(39, 329);
			this.labelhqtime2.Name = "labelhqtime2";
			this.labelhqtime2.Size = new System.Drawing.Size(175, 21);
			this.labelhqtime2.TabIndex = 242;
			this.labelhqtime2.Text = "Time (min)";
			this.labelhqtime2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(220, 329);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(175, 21);
			this.label1.TabIndex = 242;
			this.label1.Text = "Time (min)";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(401, 329);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(175, 21);
			this.label2.TabIndex = 242;
			this.label2.Text = "Time (min)";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(582, 329);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(175, 21);
			this.label3.TabIndex = 242;
			this.label3.Text = "Time (min)";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.hqchartI.BackColor = System.Drawing.Color.Transparent;
			this.hqchartI.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartI.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.hqchartI.Location = new System.Drawing.Point(39, 32);
			this.hqchartI.Name = "hqchartI";
			this.hqchartI.Size = new System.Drawing.Size(175, 94);
			this.hqchartI.TabIndex = 0;
			this.hqchartaVR.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVR.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartaVR.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.hqchartaVR.Location = new System.Drawing.Point(220, 32);
			this.hqchartaVR.Name = "hqchartaVR";
			this.hqchartaVR.Size = new System.Drawing.Size(175, 94);
			this.hqchartaVR.TabIndex = 0;
			this.hqchartV1.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV1.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.hqchartV1.Location = new System.Drawing.Point(401, 32);
			this.hqchartV1.Name = "hqchartV1";
			this.hqchartV1.Size = new System.Drawing.Size(175, 94);
			this.hqchartV1.TabIndex = 0;
			this.hqchartV4.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV4.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.hqchartV4.Location = new System.Drawing.Point(582, 32);
			this.hqchartV4.Name = "hqchartV4";
			this.hqchartV4.Size = new System.Drawing.Size(175, 94);
			this.hqchartV4.TabIndex = 0;
			this.hqchartII.BackColor = System.Drawing.Color.Transparent;
			this.hqchartII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_2;
			this.hqchartII.Location = new System.Drawing.Point(39, 132);
			this.hqchartII.Name = "hqchartII";
			this.hqchartII.Size = new System.Drawing.Size(175, 94);
			this.hqchartII.TabIndex = 0;
			this.hqchartaVL.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVL.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartaVL.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_2;
			this.hqchartaVL.Location = new System.Drawing.Point(220, 132);
			this.hqchartaVL.Name = "hqchartaVL";
			this.hqchartaVL.Size = new System.Drawing.Size(175, 94);
			this.hqchartaVL.TabIndex = 0;
			this.hqchartV2.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV2.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_2;
			this.hqchartV2.Location = new System.Drawing.Point(401, 132);
			this.hqchartV2.Name = "hqchartV2";
			this.hqchartV2.Size = new System.Drawing.Size(175, 94);
			this.hqchartV2.TabIndex = 0;
			this.hqchartV5.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV5.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_2;
			this.hqchartV5.Location = new System.Drawing.Point(582, 132);
			this.hqchartV5.Name = "hqchartV5";
			this.hqchartV5.Size = new System.Drawing.Size(175, 94);
			this.hqchartV5.TabIndex = 0;
			this.hqchartIII.BackColor = System.Drawing.Color.Transparent;
			this.hqchartIII.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartIII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_3;
			this.hqchartIII.Location = new System.Drawing.Point(39, 232);
			this.hqchartIII.Name = "hqchartIII";
			this.hqchartIII.Size = new System.Drawing.Size(175, 94);
			this.hqchartIII.TabIndex = 0;
			this.hqchartaVF.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVF.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartaVF.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_3;
			this.hqchartaVF.Location = new System.Drawing.Point(220, 232);
			this.hqchartaVF.Name = "hqchartaVF";
			this.hqchartaVF.Size = new System.Drawing.Size(175, 94);
			this.hqchartaVF.TabIndex = 0;
			this.hqchartV3.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV3.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_3;
			this.hqchartV3.Location = new System.Drawing.Point(401, 232);
			this.hqchartV3.Name = "hqchartV3";
			this.hqchartV3.Size = new System.Drawing.Size(175, 94);
			this.hqchartV3.TabIndex = 0;
			this.hqchartV6.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqchartV6.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_3;
			this.hqchartV6.Location = new System.Drawing.Point(582, 232);
			this.hqchartV6.Name = "hqchartV6";
			this.hqchartV6.Size = new System.Drawing.Size(175, 94);
			this.hqchartV6.TabIndex = 0;
			this.bspHQLabel3.AntiAlias = true;
			this.bspHQLabel3.BackColor = System.Drawing.Color.Transparent;
			this.bspHQLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.bspHQLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.bspHQLabel3.LeftDirection = false;
			this.bspHQLabel3.Location = new System.Drawing.Point(3, 29);
			this.bspHQLabel3.Name = "bspHQLabel3";
			this.bspHQLabel3.Size = new System.Drawing.Size(30, 100);
			this.bspHQLabel3.TabIndex = 170;
			this.bspHQLabel3.Text = "HF-QRS (μV)";
			this.bspHQLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.bspVerticalLabel1.AntiAlias = true;
			this.bspVerticalLabel1.BackColor = System.Drawing.Color.Transparent;
			this.bspVerticalLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.bspVerticalLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.bspVerticalLabel1.LeftDirection = false;
			this.bspVerticalLabel1.Location = new System.Drawing.Point(3, 129);
			this.bspVerticalLabel1.Name = "bspVerticalLabel1";
			this.bspVerticalLabel1.Size = new System.Drawing.Size(30, 100);
			this.bspVerticalLabel1.TabIndex = 170;
			this.bspVerticalLabel1.Text = "HF-QRS (μV)";
			this.bspVerticalLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.bspVerticalLabel2.AntiAlias = true;
			this.bspVerticalLabel2.BackColor = System.Drawing.Color.Transparent;
			this.bspVerticalLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.bspVerticalLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.bspVerticalLabel2.LeftDirection = false;
			this.bspVerticalLabel2.Location = new System.Drawing.Point(3, 229);
			this.bspVerticalLabel2.Name = "bspVerticalLabel2";
			this.bspVerticalLabel2.Size = new System.Drawing.Size(30, 100);
			this.bspVerticalLabel2.TabIndex = 170;
			this.bspVerticalLabel2.Text = "HF-QRS (μV)";
			this.bspVerticalLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutPanel);
			base.Name = "HQLeadsControl";
			base.Size = new System.Drawing.Size(800, 350);
			this.tableLayoutPanel.ResumeLayout(false);
			this.tableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
