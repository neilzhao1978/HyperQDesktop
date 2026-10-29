using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Printouts.Controls;

namespace HyperQAnalysis.Printouts
{
	public class HyperQSummaryForm : HeaderForm
	{
		// Separator printed after 医院名称 / 申请科室 / 门诊号 / 住院号.
		private const string ENS_CAPTION_SEPARATOR = "：";

		protected static HyperQSummaryManager _HQSummaryManager;
		private IContainer components;
		private Label labeltime11;
		private Label labeltime12;
		private Label labeltime13;
		private Label labeltime14;
		private PictureBox pictureBoxHQ1;
		private PictureBox pictureBoxHQ2;
		private PictureBox pictureBoxHQ3;
		private HQGraphControl hqchartI;
		private HQGraphControl hqchartaVR;
		private HQGraphControl hqchartV4;
		private HQGraphControl hqchartV1;
		private HQGraphControl hqchartV5;
		private HQGraphControl hqchartV2;
		private HQGraphControl hqchartaVL;
		private HQGraphControl hqchartII;
		private HQGraphControl hqchartV6;
		private HQGraphControl hqchartV3;
		private HQGraphControl hqchartaVF;
		private HQGraphControl hqchartIII;
		private HQTableSummary hqTableSummary1;
		private DataGridViewTextBoxColumn Collead1;
		private DataGridViewTextBoxColumn ColRel1;
		private DataGridViewTextBoxColumn ColAbs1;
		private HQTableSummary hqTableSummary2;
		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
		private Label labelHyperQAbs;
		private Label labeHyperQlRel;
		private Label labelHyperTable;
		private Label labelHyperQAbs1;
		private Label labeHyperQlRel1;

		public HyperQSummaryForm()
		{
			InitializeComponent();
			LoadResources();
			RemoveReductionTable();
		}

		// The 高频QRS时间强度变化 table (relative/absolute drop per lead) is no longer printed: the
		// patient block uses the full width, and each chart already shows its lead's drop.
		// PrintForm draws every child control whatever its Visible, so the table is taken off the page.
		private void RemoveReductionTable()
		{
			Control[] table = new Control[7] { hqTableSummary1, hqTableSummary2, labelHyperTable, labeHyperQlRel, labelHyperQAbs, labeHyperQlRel1, labelHyperQAbs1 };
			foreach (Control control in table)
			{
				base.Controls.Remove(control);
				control.Dispose();
			}
		}

		private void LoadResources()
		{
			bspLabelage.Text = Texts.Age;
			bspLabelgen.Text = Texts.Gender;
			bspLabelW.Text = Texts.Weight;
			bspLabelH.Text = Texts.Height;
			bspLabelPrt.Text = Texts.Protocol;
			bspLabeldur.Text = Texts.TestDuration;
			bspLabelmHR.Text = Texts.MaxHR;
			labelRepQRSDur.Text = Texts.QRSDuration;
			// The four ENS captions carry no colon of their own (they have no .lang entry, so
			// Texts falls back to the bare Chinese default, unlike 年龄:/性别: above), so one is
			// appended here - the value labels sit 10px further right to keep the gap.
			bspLabelHospital.Text = Texts.HospitalName + ENS_CAPTION_SEPARATOR;
			bspLabelDept.Text = Texts.Department + ENS_CAPTION_SEPARATOR;
			bspLabelOutpatient.Text = Texts.OutpatientNo + ENS_CAPTION_SEPARATOR;
			bspLabelInpatient.Text = Texts.InpatientNo + ENS_CAPTION_SEPARATOR;
			labelHyperTable.Text = Texts.HyperQReduction;
			labeltime11.Text = Texts.TimeMinutes;
			labeltime12.Text = Texts.TimeMinutes;
			labeltime13.Text = Texts.TimeMinutes;
			labeltime14.Text = Texts.TimeMinutes;
			labelHeader.Text = Texts.HyperQSummary;
		}

		public override PrintManager GetPrintManager()
		{
			return _HQSummaryManager;
		}

		public void UpdatePositive()
		{
		}

		private void label1_Click(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.Printouts.HyperQSummaryForm));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.labeltime11 = new System.Windows.Forms.Label();
			this.labeltime12 = new System.Windows.Forms.Label();
			this.labeltime13 = new System.Windows.Forms.Label();
			this.labeltime14 = new System.Windows.Forms.Label();
			this.pictureBoxHQ1 = new System.Windows.Forms.PictureBox();
			this.pictureBoxHQ2 = new System.Windows.Forms.PictureBox();
			this.pictureBoxHQ3 = new System.Windows.Forms.PictureBox();
			this.hqchartI = new GUIUtils.HQGraphControl();
			this.hqchartaVR = new GUIUtils.HQGraphControl();
			this.hqchartV4 = new GUIUtils.HQGraphControl();
			this.hqchartV1 = new GUIUtils.HQGraphControl();
			this.hqchartV5 = new GUIUtils.HQGraphControl();
			this.hqchartV2 = new GUIUtils.HQGraphControl();
			this.hqchartaVL = new GUIUtils.HQGraphControl();
			this.hqchartII = new GUIUtils.HQGraphControl();
			this.hqchartV6 = new GUIUtils.HQGraphControl();
			this.hqchartV3 = new GUIUtils.HQGraphControl();
			this.hqchartaVF = new GUIUtils.HQGraphControl();
			this.hqchartIII = new GUIUtils.HQGraphControl();
			this.hqTableSummary1 = new HyperQAnalysis.Printouts.Controls.HQTableSummary();
			this.Collead1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColRel1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColAbs1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.hqTableSummary2 = new HyperQAnalysis.Printouts.Controls.HQTableSummary();
			this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.labelHyperQAbs = new System.Windows.Forms.Label();
			this.labeHyperQlRel = new System.Windows.Forms.Label();
			this.labelHyperTable = new System.Windows.Forms.Label();
			this.labelHyperQAbs1 = new System.Windows.Forms.Label();
			this.labeHyperQlRel1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.hqTableSummary1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.hqTableSummary2).BeginInit();
			base.SuspendLayout();
			resources.ApplyResources(base.topLabelProtocol_off, "topLabelProtocol_off");
			resources.ApplyResources(base.labelDuration, "labelDuration");
			resources.ApplyResources(base.labelMaxHRHeader, "labelMaxHRHeader");
			resources.ApplyResources(base.labelQRS, "labelQRS");
			resources.ApplyResources(base.labelHeader, "labelHeader");
			resources.ApplyResources(this.labeltime11, "labeltime11");
			this.labeltime11.Name = "labeltime11";
			resources.ApplyResources(this.labeltime12, "labeltime12");
			this.labeltime12.Name = "labeltime12";
			resources.ApplyResources(this.labeltime13, "labeltime13");
			this.labeltime13.Name = "labeltime13";
			resources.ApplyResources(this.labeltime14, "labeltime14");
			this.labeltime14.Name = "labeltime14";
			resources.ApplyResources(this.pictureBoxHQ1, "pictureBoxHQ1");
			this.pictureBoxHQ1.Name = "pictureBoxHQ1";
			this.pictureBoxHQ1.TabStop = false;
			resources.ApplyResources(this.pictureBoxHQ2, "pictureBoxHQ2");
			this.pictureBoxHQ2.Name = "pictureBoxHQ2";
			this.pictureBoxHQ2.TabStop = false;
			resources.ApplyResources(this.pictureBoxHQ3, "pictureBoxHQ3");
			this.pictureBoxHQ3.Name = "pictureBoxHQ3";
			this.pictureBoxHQ3.TabStop = false;
			this.hqchartI.BackColor = System.Drawing.Color.Transparent;
			this.hqchartI.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartI, "hqchartI");
			this.hqchartI.Name = "hqchartI";
			this.hqchartaVR.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVR.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartaVR, "hqchartaVR");
			this.hqchartaVR.Name = "hqchartaVR";
			this.hqchartV4.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV4.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV4, "hqchartV4");
			this.hqchartV4.Name = "hqchartV4";
			this.hqchartV1.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV1.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV1, "hqchartV1");
			this.hqchartV1.Name = "hqchartV1";
			this.hqchartV5.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV5.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV5, "hqchartV5");
			this.hqchartV5.Name = "hqchartV5";
			this.hqchartV2.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV2.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV2, "hqchartV2");
			this.hqchartV2.Name = "hqchartV2";
			this.hqchartaVL.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVL.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartaVL, "hqchartaVL");
			this.hqchartaVL.Name = "hqchartaVL";
			this.hqchartII.BackColor = System.Drawing.Color.Transparent;
			this.hqchartII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartII, "hqchartII");
			this.hqchartII.Name = "hqchartII";
			this.hqchartV6.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV6.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV6, "hqchartV6");
			this.hqchartV6.Name = "hqchartV6";
			this.hqchartV3.BackColor = System.Drawing.Color.Transparent;
			this.hqchartV3.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartV3, "hqchartV3");
			this.hqchartV3.Name = "hqchartV3";
			this.hqchartaVF.BackColor = System.Drawing.Color.Transparent;
			this.hqchartaVF.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartaVF, "hqchartaVF");
			this.hqchartaVF.Name = "hqchartaVF";
			this.hqchartIII.BackColor = System.Drawing.Color.Transparent;
			this.hqchartIII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			resources.ApplyResources(this.hqchartIII, "hqchartIII");
			this.hqchartIII.Name = "hqchartIII";
			this.hqTableSummary1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
			dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.hqTableSummary1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.hqTableSummary1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.hqTableSummary1.ColumnHeadersVisible = false;
			this.hqTableSummary1.Columns.AddRange(this.Collead1, this.ColRel1, this.ColAbs1);
			this.hqTableSummary1.EnableHeadersVisualStyles = false;
			this.hqTableSummary1.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
			this.hqTableSummary1.LeadSet = HyperQAnalysis.Printouts.Controls.HQTableSummary.LEAD_SET.I_aVF;
			resources.ApplyResources(this.hqTableSummary1, "hqTableSummary1");
			this.hqTableSummary1.MultiSelect = false;
			this.hqTableSummary1.Name = "hqTableSummary1";
			this.hqTableSummary1.RowHeadersVisible = false;
			this.hqTableSummary1.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.hqTableSummary1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
			this.hqTableSummary1.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
			this.hqTableSummary1.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			resources.ApplyResources(this.Collead1, "Collead1");
			this.Collead1.Name = "Collead1";
			resources.ApplyResources(this.ColRel1, "ColRel1");
			this.ColRel1.Name = "ColRel1";
			resources.ApplyResources(this.ColAbs1, "ColAbs1");
			this.ColAbs1.Name = "ColAbs1";
			this.hqTableSummary2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.hqTableSummary2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.hqTableSummary2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.hqTableSummary2.ColumnHeadersVisible = false;
			this.hqTableSummary2.Columns.AddRange(this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3);
			this.hqTableSummary2.EnableHeadersVisualStyles = false;
			this.hqTableSummary2.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
			this.hqTableSummary2.LeadSet = HyperQAnalysis.Printouts.Controls.HQTableSummary.LEAD_SET.V1_V6;
			resources.ApplyResources(this.hqTableSummary2, "hqTableSummary2");
			this.hqTableSummary2.MultiSelect = false;
			this.hqTableSummary2.Name = "hqTableSummary2";
			this.hqTableSummary2.RowHeadersVisible = false;
			this.hqTableSummary2.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.hqTableSummary2.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
			this.hqTableSummary2.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
			this.hqTableSummary2.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			resources.ApplyResources(this.labelHyperQAbs, "labelHyperQAbs");
			this.labelHyperQAbs.Name = "labelHyperQAbs";
			resources.ApplyResources(this.labeHyperQlRel, "labeHyperQlRel");
			this.labeHyperQlRel.Name = "labeHyperQlRel";
			resources.ApplyResources(this.labelHyperTable, "labelHyperTable");
			this.labelHyperTable.Name = "labelHyperTable";
			resources.ApplyResources(this.labelHyperQAbs1, "labelHyperQAbs1");
			this.labelHyperQAbs1.Name = "labelHyperQAbs1";
			resources.ApplyResources(this.labeHyperQlRel1, "labeHyperQlRel1");
			this.labeHyperQlRel1.Name = "labeHyperQlRel1";
			resources.ApplyResources(this, "$this");
			this.labelHyperQAbs.Text = "绝对下降(μV)";
			this.labelHyperQAbs1.Text = "绝对下降(μV)";
			this.labeHyperQlRel.Text = "相对下降(%)";
			this.labeHyperQlRel1.Text = "相对下降(%)";
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.labelHyperQAbs1);
			base.Controls.Add(this.labeHyperQlRel1);
			base.Controls.Add(this.labelHyperQAbs);
			base.Controls.Add(this.labeHyperQlRel);
			base.Controls.Add(this.labelHyperTable);
			base.Controls.Add(this.hqTableSummary2);
			base.Controls.Add(this.hqTableSummary1);
			base.Controls.Add(this.hqchartV6);
			base.Controls.Add(this.hqchartV3);
			base.Controls.Add(this.hqchartaVF);
			base.Controls.Add(this.hqchartIII);
			base.Controls.Add(this.hqchartV5);
			base.Controls.Add(this.hqchartV2);
			base.Controls.Add(this.hqchartaVL);
			base.Controls.Add(this.hqchartII);
			base.Controls.Add(this.hqchartV4);
			base.Controls.Add(this.hqchartV1);
			base.Controls.Add(this.hqchartaVR);
			base.Controls.Add(this.hqchartI);
			base.Controls.Add(this.labeltime11);
			base.Controls.Add(this.labeltime14);
			base.Controls.Add(this.labeltime13);
			base.Controls.Add(this.labeltime12);
			base.Controls.Add(this.pictureBoxHQ3);
			base.Controls.Add(this.pictureBoxHQ2);
			base.Controls.Add(this.pictureBoxHQ1);
			base.Name = "HyperQSummaryForm";
			base.Controls.SetChildIndex(base.bspLabelSummary, 0);
			base.Controls.SetChildIndex(base.labelRepQRSDur, 0);
			base.Controls.SetChildIndex(base.labelQRS, 0);
			base.Controls.SetChildIndex(base.bspLabelgen, 0);
			base.Controls.SetChildIndex(base.bspLabelage, 0);
			base.Controls.SetChildIndex(base.labelAge, 0);
			base.Controls.SetChildIndex(base.labelGender, 0);
			base.Controls.SetChildIndex(base.bspLabelmHR, 0);
			base.Controls.SetChildIndex(base.bspLabelW, 0);
			base.Controls.SetChildIndex(base.bspLabelH, 0);
			base.Controls.SetChildIndex(base.labelMaxHRHeader, 0);
			base.Controls.SetChildIndex(base.labelWeight, 0);
			base.Controls.SetChildIndex(base.bspLabeldur, 0);
			base.Controls.SetChildIndex(base.labelDuration, 0);
			base.Controls.SetChildIndex(base.labelHeight, 0);
			base.Controls.SetChildIndex(base.bspLabelPrt, 0);
			base.Controls.SetChildIndex(base.topLabelProtocol_off, 0);
			base.Controls.SetChildIndex(this.pictureBoxHQ1, 0);
			base.Controls.SetChildIndex(this.pictureBoxHQ2, 0);
			base.Controls.SetChildIndex(this.pictureBoxHQ3, 0);
			base.Controls.SetChildIndex(this.labeltime12, 0);
			base.Controls.SetChildIndex(this.labeltime13, 0);
			base.Controls.SetChildIndex(this.labeltime14, 0);
			base.Controls.SetChildIndex(this.labeltime11, 0);
			base.Controls.SetChildIndex(this.hqchartI, 0);
			base.Controls.SetChildIndex(base.labelHeader, 0);
			base.Controls.SetChildIndex(base.labelName, 0);
			base.Controls.SetChildIndex(base.clinic, 0);
			base.Controls.SetChildIndex(base.clinicAddr1, 0);
			base.Controls.SetChildIndex(this.hqchartaVR, 0);
			base.Controls.SetChildIndex(this.hqchartV1, 0);
			base.Controls.SetChildIndex(this.hqchartV4, 0);
			base.Controls.SetChildIndex(this.hqchartII, 0);
			base.Controls.SetChildIndex(this.hqchartaVL, 0);
			base.Controls.SetChildIndex(this.hqchartV2, 0);
			base.Controls.SetChildIndex(this.hqchartV5, 0);
			base.Controls.SetChildIndex(this.hqchartIII, 0);
			base.Controls.SetChildIndex(this.hqchartaVF, 0);
			base.Controls.SetChildIndex(this.hqchartV3, 0);
			base.Controls.SetChildIndex(this.hqchartV6, 0);
			base.Controls.SetChildIndex(this.hqTableSummary1, 0);
			base.Controls.SetChildIndex(this.hqTableSummary2, 0);
			base.Controls.SetChildIndex(this.labelHyperTable, 0);
			base.Controls.SetChildIndex(this.labeHyperQlRel, 0);
			base.Controls.SetChildIndex(this.labelHyperQAbs, 0);
			base.Controls.SetChildIndex(this.labeHyperQlRel1, 0);
			base.Controls.SetChildIndex(this.labelHyperQAbs1, 0);
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHQ3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.hqTableSummary1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.hqTableSummary2).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		static HyperQSummaryForm()
		{
			_HQSummaryManager = new HyperQSummaryManager();
		}
	}
}
