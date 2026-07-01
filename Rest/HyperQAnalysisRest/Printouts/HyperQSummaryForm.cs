using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using ChartFX.WinForms.Adornments;
using GUIUtils;

namespace HyperQAnalysisRest.Printouts
{
	public class HyperQSummaryForm : HeaderForm
	{
		protected static HyperQSummaryManager _HQSummaryManager;

		private IContainer components;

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

		public HyperQSummaryForm()
		{
			InitializeComponent();
			LoadResources();
		}

		private void LoadResources()
		{
			bspLabelage.Text = Texts.Age;
			bspLabelgen.Text = Texts.Gender;
			bspLabelW.Text = Texts.Weight;
			bspLabelH.Text = Texts.Height;
			labelRepQRSDur.Text = Texts.QRSDuration;
			labelHeader.Text = Texts.HyperQSummary;
		}

		public override PrintManager GetPrintManager()
		{
			return _HQSummaryManager;
		}

		public void UpdatePositive()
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.Printouts.HyperQSummaryForm));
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
			this.graphHQLeadI = new GUIUtils.RestHQGraph();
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
			componentResourceManager.ApplyResources(base.labelHeight, "labelHeight");
			componentResourceManager.ApplyResources(base.labelWeight, "labelWeight");
			componentResourceManager.ApplyResources(base.labelGender, "labelGender");
			componentResourceManager.ApplyResources(base.labelAge, "labelAge");
			componentResourceManager.ApplyResources(base.bspLabelage, "bspLabelage");
			componentResourceManager.ApplyResources(base.bspLabelH, "bspLabelH");
			componentResourceManager.ApplyResources(base.bspLabelgen, "bspLabelgen");
			componentResourceManager.ApplyResources(base.bspLabelW, "bspLabelW");
			componentResourceManager.ApplyResources(base.labelHQSummary, "labelHQSummary");
			componentResourceManager.ApplyResources(base.bspLabelHQSummary, "bspLabelHQSummary");
			componentResourceManager.ApplyResources(base.labelQRS, "labelQRS");
			componentResourceManager.ApplyResources(base.labelRepQRSDur, "labelRepQRSDur");
			base.bspLabelHQSummary.Visible = false;
			this.graphHQLeadI.AxisX.Visible = false;
			solidBackground.AssemblyName = "ChartFX.WinForms.Adornments";
			this.graphHQLeadI.Background = solidBackground;
			this.graphHQLeadI.Border = new ChartFX.WinForms.Adornments.SimpleBorder(ChartFX.WinForms.Adornments.SimpleBorderType.Color, System.Drawing.Color.FromArgb(109, 125, 138));
			this.graphHQLeadI.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			componentResourceManager.ApplyResources(this.graphHQLeadI, "graphHQLeadI");
			this.graphHQLeadI.Name = "graphHQLeadI";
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
			componentResourceManager.ApplyResources(base.labelName, "labelName");
			componentResourceManager.ApplyResources(base.clinic, "clinic");
			componentResourceManager.ApplyResources(base.clinicAddr1, "clinicAddr1");
			componentResourceManager.ApplyResources(base.labelHeader, "labelHeader");
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Name = "HyperQSummaryForm";
			base.Controls.SetChildIndex(base.clinicAddr1, 0);
			base.Controls.SetChildIndex(base.labelHQSummary, 0);
			base.Controls.SetChildIndex(base.labelQRS, 0);
			base.Controls.SetChildIndex(base.labelRepQRSDur, 0);
			base.Controls.SetChildIndex(base.bspLabelHQSummary, 0);
			base.Controls.SetChildIndex(base.bspLabelgen, 0);
			base.Controls.SetChildIndex(base.bspLabelage, 0);
			base.Controls.SetChildIndex(base.labelAge, 0);
			base.Controls.SetChildIndex(base.labelGender, 0);
			base.Controls.SetChildIndex(base.bspLabelW, 0);
			base.Controls.SetChildIndex(base.bspLabelH, 0);
			base.Controls.SetChildIndex(base.labelWeight, 0);
			base.Controls.SetChildIndex(base.labelHeight, 0);
			base.Controls.SetChildIndex(base.labelHeader, 0);
			base.Controls.SetChildIndex(base.labelName, 0);
			base.Controls.SetChildIndex(base.clinic, 0);
			base.Controls.Add(this.graphHQLeadI);
			base.Controls.Add(this.graphHQLeadAVR);
			base.Controls.Add(this.graphHQLeadV1);
			base.Controls.Add(this.graphHQLeadV4);
			base.Controls.Add(this.graphHQLeadII);
			base.Controls.Add(this.graphHQLeadAVL);
			base.Controls.Add(this.graphHQLeadV2);
			base.Controls.Add(this.graphHQLeadV5);
			base.Controls.Add(this.graphHQLeadIII);
			base.Controls.Add(this.graphHQLeadAVF);
			base.Controls.Add(this.graphHQLeadV3);
			base.Controls.Add(this.graphHQLeadV6);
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

		static HyperQSummaryForm()
		{
			_HQSummaryManager = new HyperQSummaryManager();
		}
	}
}
