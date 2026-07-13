using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using ChartFX.WinForms.Adornments;
using GUIUtils;
using HyperQAnalysisRest.Settings;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts
{
	public class HeaderForm : PageHeaderForm
	{
		private IContainer components;
		protected Label labelHeight;
		protected Label labelWeight;
		protected Label labelGender;
		protected Label labelAge;
		protected Label bspLabelage;
		protected Label bspLabelH;
		protected Label bspLabelgen;
		protected Label bspLabelW;
		protected Label labelHQSummary;
		protected Label bspLabelHQSummary;
		protected Label labelQRS;
		protected Label labelRepQRSDur;
		private RestHQGraph graphHQLeadI;
		private RestHQGraph graphHQLeadAVR;
		private RestHQGraph graphHQLeadV4;
		private RestHQGraph graphHQLeadV1;
		private RestHQGraph graphHQLeadV5;
		private RestHQGraph graphHQLeadV2;
		private RestHQGraph graphHQLeadAVL;
		private RestHQGraph graphHQLeadII;
		private RestHQGraph graphHQLeadV6;
		private RestHQGraph graphHQLeadV3;
		private RestHQGraph graphHQLeadAVF;
		private RestHQGraph graphHQLeadIII;
		private Label labelSummaryDesc;

		public HeaderForm()
		{
			InitializeComponent();
		}

		public override string GetDisplayName()
		{
			return "";
		}

		protected override void PopulateControls(Control parent, HyperQWin appWin)
		{
			base.PopulateControls(parent, appWin);
			TestManager testManager = TestManager.GetInstance();
			PatientInfo patientInfo = testManager.PatientInfo;
			_ = testManager.AnalysisTestInfo.StartTime;
			int patientAge = testManager.GetPatientAge();
			labelAge.Text = ((patientAge <= 150) ? patientAge.ToString() : "");
			if (patientInfo.IsMale)
			{
				labelGender.Text = Texts.Male;
			}
			else
			{
				labelGender.Text = Texts.Female;
			}
			string weightText = string.Empty;
			float weight = patientInfo.Weight;
			if (weight > 0f)
			{
				weightText = Localization.CultureWeightStr(weight);
			}
			labelWeight.Text = weightText;
			string heightText = string.Empty;
			float height = patientInfo.Height;
			if (height > 0f)
			{
				heightText = Localization.CultureHeightStr(height);
			}
			labelHeight.Text = heightText;
			_ = testManager.StartRecovery;
			_ = testManager.StartStress;
			labelSummaryDesc.Text = HyperQWin.LastHQSummaryDescriptionText;
			labelQRS.Text = TestManager.GetInstance().GetQRSDuration() + $" {Texts.Milliseconds}";
		}

		private void labelHeader_Click(object sender, EventArgs e)
		{
		}

		private void doctorName_Click(object sender, EventArgs e)
		{
		}

		private void bspLabelHQSummary_Click(object sender, EventArgs e)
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
			ChartFX.WinForms.Adornments.SolidBackground solidBackground = new ChartFX.WinForms.Adornments.SolidBackground();
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.Printouts.HeaderForm));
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
			this.graphHQLeadI = new GUIUtils.RestHQGraph();
			this.labelHeight = new System.Windows.Forms.Label();
			this.labelWeight = new System.Windows.Forms.Label();
			this.labelGender = new System.Windows.Forms.Label();
			this.labelAge = new System.Windows.Forms.Label();
			this.bspLabelage = new System.Windows.Forms.Label();
			this.bspLabelH = new System.Windows.Forms.Label();
			this.bspLabelgen = new System.Windows.Forms.Label();
			this.bspLabelW = new System.Windows.Forms.Label();
			this.labelHQSummary = new System.Windows.Forms.Label();
			this.bspLabelHQSummary = new System.Windows.Forms.Label();
			this.labelQRS = new System.Windows.Forms.Label();
			this.labelRepQRSDur = new System.Windows.Forms.Label();
			this.graphHQLeadAVR = new GUIUtils.RestHQGraph();
			this.graphHQLeadV4 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV1 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV5 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV2 = new GUIUtils.RestHQGraph();
			this.graphHQLeadAVL = new GUIUtils.RestHQGraph();
			this.graphHQLeadII = new GUIUtils.RestHQGraph();
			this.graphHQLeadV6 = new GUIUtils.RestHQGraph();
			this.graphHQLeadV3 = new GUIUtils.RestHQGraph();
			this.graphHQLeadAVF = new GUIUtils.RestHQGraph();
			this.graphHQLeadIII = new GUIUtils.RestHQGraph();
			this.labelSummaryDesc = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadI).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVR).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVL).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadII).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV6).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVF).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadIII).BeginInit();
			base.SuspendLayout();
			base.labelHeader.Click += new System.EventHandler(labelHeader_Click);
			this.graphHQLeadI.AxisX.Visible = false;
			solidBackground.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadI.Background = solidBackground;
			this.graphHQLeadI.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadI.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadI, "graphHQLeadI");
			this.graphHQLeadI.Name = "graphHQLeadI";
			componentResourceManager.ApplyResources(this.labelHeight, "labelHeight");
			this.labelHeight.BackColor = System.Drawing.Color.Transparent;
			this.labelHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelHeight.Name = "labelHeight";
			componentResourceManager.ApplyResources(this.labelWeight, "labelWeight");
			this.labelWeight.BackColor = System.Drawing.Color.Transparent;
			this.labelWeight.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelWeight.Name = "labelWeight";
			componentResourceManager.ApplyResources(this.labelGender, "labelGender");
			this.labelGender.BackColor = System.Drawing.Color.Transparent;
			this.labelGender.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelGender.Name = "labelGender";
			componentResourceManager.ApplyResources(this.labelAge, "labelAge");
			this.labelAge.BackColor = System.Drawing.Color.Transparent;
			this.labelAge.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelAge.Name = "labelAge";
			componentResourceManager.ApplyResources(this.bspLabelage, "bspLabelage");
			this.bspLabelage.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.bspLabelage.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelage.Name = "bspLabelage";
			componentResourceManager.ApplyResources(this.bspLabelH, "bspLabelH");
			this.bspLabelH.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelH.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelH.Name = "bspLabelH";
			componentResourceManager.ApplyResources(this.bspLabelgen, "bspLabelgen");
			this.bspLabelgen.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelgen.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelgen.Name = "bspLabelgen";
			componentResourceManager.ApplyResources(this.bspLabelW, "bspLabelW");
			this.bspLabelW.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelW.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelW.Name = "bspLabelW";
			componentResourceManager.ApplyResources(this.labelHQSummary, "labelHQSummary");
			this.labelHQSummary.BackColor = System.Drawing.Color.Transparent;
			this.labelHQSummary.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelHQSummary.Name = "labelHQSummary";
			componentResourceManager.ApplyResources(this.bspLabelHQSummary, "bspLabelHQSummary");
			this.bspLabelHQSummary.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelHQSummary.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelHQSummary.Name = "bspLabelHQSummary";
			this.bspLabelHQSummary.Visible = false;
			this.bspLabelHQSummary.Click += new System.EventHandler(bspLabelHQSummary_Click);
			componentResourceManager.ApplyResources(this.labelQRS, "labelQRS");
			this.labelQRS.BackColor = System.Drawing.Color.Transparent;
			this.labelQRS.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelQRS.Name = "labelQRS";
			componentResourceManager.ApplyResources(this.labelRepQRSDur, "labelRepQRSDur");
			this.labelRepQRSDur.BackColor = System.Drawing.Color.Transparent;
			this.labelRepQRSDur.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelRepQRSDur.Name = "labelRepQRSDur";
			this.graphHQLeadAVR.AxisX.Visible = false;
			solidBackground2.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadAVR.Background = solidBackground2;
			this.graphHQLeadAVR.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVR.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadAVR, "graphHQLeadAVR");
			this.graphHQLeadAVR.Name = "graphHQLeadAVR";
			this.graphHQLeadV4.AxisX.Visible = false;
			solidBackground3.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV4.Background = solidBackground3;
			this.graphHQLeadV4.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV4.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV4, "graphHQLeadV4");
			this.graphHQLeadV4.Name = "graphHQLeadV4";
			this.graphHQLeadV1.AxisX.Visible = false;
			solidBackground4.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV1.Background = solidBackground4;
			this.graphHQLeadV1.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV1.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV1, "graphHQLeadV1");
			this.graphHQLeadV1.Name = "graphHQLeadV1";
			this.graphHQLeadV5.AxisX.Visible = false;
			solidBackground5.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV5.Background = solidBackground5;
			this.graphHQLeadV5.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV5.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV5, "graphHQLeadV5");
			this.graphHQLeadV5.Name = "graphHQLeadV5";
			this.graphHQLeadV2.AxisX.Visible = false;
			solidBackground6.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV2.Background = solidBackground6;
			this.graphHQLeadV2.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV2.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV2, "graphHQLeadV2");
			this.graphHQLeadV2.Name = "graphHQLeadV2";
			this.graphHQLeadAVL.AxisX.Visible = false;
			solidBackground7.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadAVL.Background = solidBackground7;
			this.graphHQLeadAVL.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVL.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadAVL, "graphHQLeadAVL");
			this.graphHQLeadAVL.Name = "graphHQLeadAVL";
			this.graphHQLeadII.AxisX.Visible = false;
			solidBackground8.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadII.Background = solidBackground8;
			this.graphHQLeadII.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadII, "graphHQLeadII");
			this.graphHQLeadII.Name = "graphHQLeadII";
			this.graphHQLeadV6.AxisX.Visible = false;
			solidBackground9.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV6.Background = solidBackground9;
			this.graphHQLeadV6.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV6.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV6, "graphHQLeadV6");
			this.graphHQLeadV6.Name = "graphHQLeadV6";
			this.graphHQLeadV3.AxisX.Visible = false;
			solidBackground10.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadV3.Background = solidBackground10;
			this.graphHQLeadV3.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadV3.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadV3, "graphHQLeadV3");
			this.graphHQLeadV3.Name = "graphHQLeadV3";
			this.graphHQLeadAVF.AxisX.Visible = false;
			solidBackground11.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadAVF.Background = solidBackground11;
			this.graphHQLeadAVF.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadAVF.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadAVF, "graphHQLeadAVF");
			this.graphHQLeadAVF.Name = "graphHQLeadAVF";
			this.graphHQLeadIII.AxisX.Visible = false;
			solidBackground12.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadIII.Background = solidBackground12;
			this.graphHQLeadIII.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadIII.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadIII, "graphHQLeadIII");
			this.graphHQLeadIII.Name = "graphHQLeadIII";
			componentResourceManager.ApplyResources(this.labelSummaryDesc, "labelSummaryDesc");
			this.labelSummaryDesc.Name = "labelSummaryDesc";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.labelSummaryDesc);
			base.Controls.Add(this.graphHQLeadV6);
			base.Controls.Add(this.graphHQLeadV3);
			base.Controls.Add(this.graphHQLeadAVF);
			base.Controls.Add(this.graphHQLeadIII);
			base.Controls.Add(this.graphHQLeadV5);
			base.Controls.Add(this.graphHQLeadV2);
			base.Controls.Add(this.graphHQLeadAVL);
			base.Controls.Add(this.graphHQLeadII);
			base.Controls.Add(this.graphHQLeadV4);
			base.Controls.Add(this.graphHQLeadV1);
			base.Controls.Add(this.graphHQLeadAVR);
			base.Controls.Add(this.graphHQLeadI);
			base.Controls.Add(this.labelHeight);
			base.Controls.Add(this.labelWeight);
			base.Controls.Add(this.bspLabelH);
			base.Controls.Add(this.bspLabelW);
			base.Controls.Add(this.labelGender);
			base.Controls.Add(this.labelAge);
			base.Controls.Add(this.bspLabelage);
			base.Controls.Add(this.bspLabelgen);
			base.Controls.Add(this.bspLabelHQSummary);
			base.Controls.Add(this.labelRepQRSDur);
			base.Controls.Add(this.labelQRS);
			base.Controls.Add(this.labelHQSummary);
			base.Name = "HeaderForm";
			base.Controls.SetChildIndex(base.clinicAddr1, 0);
			base.Controls.SetChildIndex(this.labelHQSummary, 0);
			base.Controls.SetChildIndex(this.labelQRS, 0);
			base.Controls.SetChildIndex(this.labelRepQRSDur, 0);
			base.Controls.SetChildIndex(this.bspLabelHQSummary, 0);
			base.Controls.SetChildIndex(this.bspLabelgen, 0);
			base.Controls.SetChildIndex(this.bspLabelage, 0);
			base.Controls.SetChildIndex(this.labelAge, 0);
			base.Controls.SetChildIndex(this.labelGender, 0);
			base.Controls.SetChildIndex(this.bspLabelW, 0);
			base.Controls.SetChildIndex(this.bspLabelH, 0);
			base.Controls.SetChildIndex(this.labelWeight, 0);
			base.Controls.SetChildIndex(this.labelHeight, 0);
			base.Controls.SetChildIndex(base.labelHeader, 0);
			base.Controls.SetChildIndex(base.labelName, 0);
			base.Controls.SetChildIndex(base.clinic, 0);
			base.Controls.SetChildIndex(this.graphHQLeadI, 0);
			base.Controls.SetChildIndex(this.graphHQLeadAVR, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV1, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV4, 0);
			base.Controls.SetChildIndex(this.graphHQLeadII, 0);
			base.Controls.SetChildIndex(this.graphHQLeadAVL, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV2, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV5, 0);
			base.Controls.SetChildIndex(this.graphHQLeadIII, 0);
			base.Controls.SetChildIndex(this.graphHQLeadAVF, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV3, 0);
			base.Controls.SetChildIndex(this.graphHQLeadV6, 0);
			base.Controls.SetChildIndex(this.labelSummaryDesc, 0);
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadI).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVR).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVL).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadII).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV6).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadV3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadAVF).EndInit();
			((System.ComponentModel.ISupportInitialize)this.graphHQLeadIII).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
