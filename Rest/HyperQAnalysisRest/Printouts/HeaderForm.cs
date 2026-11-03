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
		// Separator printed after 医院名称 / 申请科室 / 门诊号 / 住院号. The four captions have no
		// .lang entry, so EnsTexts falls back to the bare Chinese default - unlike 年龄: / 性别:,
		// whose colon comes from the .lang value itself.
		private const string ENS_CAPTION_SEPARATOR = "：";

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
		// ENS exam info (医院名称 / 申请科室 / 门诊号 / 住院号): a caption and a value label each.
		protected Label bspLabelHospital;
		protected Label labelHospitalName;
		protected Label bspLabelDept;
		protected Label labelDepartment;
		protected Label bspLabelOutpatient;
		protected Label labelOutpatientNo;
		protected Label bspLabelInpatient;
		protected Label labelInpatientNo;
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
		// The fields the four-row patient block adds (ID / 姓名 / 检查时间, 病床号, 心率, 检查结果),
		// made in CreateInfoLabels with the fonts of the designer's caption and value labels.
		protected Label bspLabelPatientId;
		protected Label labelPatientId;
		protected Label bspLabelPatientName;
		protected Label labelPatientName;
		protected Label bspLabelExamTime;
		protected Label labelExamTime;
		protected Label bspLabelBedNo;
		protected Label labelBedNo;
		protected Label bspLabelHeartRate;
		protected Label labelHeartRate;
		protected Label bspLabelResult;
		protected Label labelResult;

		// The patient block (ArrangeInfo), in form units: the hospital name on its own line above
		// the report title, then four rows - ID/姓名/年龄/性别/检查时间; 申请科室/门诊号/住院号/
		// 病床号; 身高/体重/心率/高频QRS时限; 检查结果 - above the lead charts (y=232). The width
		// is that of the chart grid. The Stress analyzer's page has more fields and uses five rows
		// in four columns instead (2026-11-03).
		private const int INFO_LEFT = 52;
		private const int INFO_RIGHT = 1051;
		private const int HOSPITAL_TOP = 46;
		private const int TITLE_TOP = 72;
		private const int ROWS_TOP = 106;
		private const int ROW_HEIGHT = 26;
		// The longest 门诊号 / 住院号 / 病床号 the block keeps room for.
		private const int VISIT_NUMBER_LENGTH = 16;

		public HeaderForm()
		{
			InitializeComponent();
			CreateInfoLabels();
		}

		private void CreateInfoLabels()
		{
			bspLabelPatientId = CreateInfoLabel("bspLabelPatientId", "ID", caption: true);
			labelPatientId = CreateInfoLabel("labelPatientId", "", caption: false);
			bspLabelPatientName = CreateInfoLabel("bspLabelPatientName", EnsTexts.PatientName, caption: true);
			labelPatientName = CreateInfoLabel("labelPatientName", "", caption: false);
			bspLabelExamTime = CreateInfoLabel("bspLabelExamTime", EnsTexts.ExaminationTime, caption: true);
			labelExamTime = CreateInfoLabel("labelExamTime", "", caption: false);
			bspLabelBedNo = CreateInfoLabel("bspLabelBedNo", EnsTexts.BedNo, caption: true);
			labelBedNo = CreateInfoLabel("labelBedNo", "", caption: false);
			bspLabelHeartRate = CreateInfoLabel("bspLabelHeartRate", EnsTexts.HeartRate, caption: true);
			labelHeartRate = CreateInfoLabel("labelHeartRate", "", caption: false);
			bspLabelResult = CreateInfoLabel("bspLabelResult", EnsTexts.ExaminationResult, caption: true);
			labelResult = CreateInfoLabel("labelResult", "", caption: false);
		}

		private Label CreateInfoLabel(string name, string text, bool caption)
		{
			Label label = new Label();
			label.AutoSize = true;
			label.BackColor = Color.Transparent;
			label.Font = (caption ? bspLabelage.Font : labelAge.Font);
			label.ForeColor = SystemColors.ControlText;
			label.Name = name;
			label.Text = text;
			base.Controls.Add(label);
			return label;
		}

		// The main window's label of that name (HyperQWin.Components), or null.
		private static Label MainWindowLabel(HyperQWin appWin, string name)
		{
			return appWin?.Components[name] as Label;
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
			// ENS exam info. The values are transient on TestManager (not part of the _bsp record),
			// and stay empty until the print plugin has published them - the caption is still printed.
			bspLabelHospital.Text = EnsTexts.HospitalName + ENS_CAPTION_SEPARATOR;
			bspLabelDept.Text = EnsTexts.Department + ENS_CAPTION_SEPARATOR;
			bspLabelOutpatient.Text = EnsTexts.OutpatientNo + ENS_CAPTION_SEPARATOR;
			bspLabelInpatient.Text = EnsTexts.InpatientNo + ENS_CAPTION_SEPARATOR;
			// ID, 姓名, 检查时间, 心率 and 检查结果 read exactly as on the main window's patient panel.
			labelPatientId.Text = MainWindowLabel(appWin, "patientId")?.Text ?? "";
			labelPatientName.Text = MainWindowLabel(appWin, "patientDisplayName")?.Text ?? "";
			labelExamTime.Text = MainWindowLabel(appWin, "examinationTime")?.Text ?? "";
			labelHeartRate.Text = MainWindowLabel(appWin, "heartRate")?.Text ?? "";
			Label resultSummary = MainWindowLabel(appWin, "resultSummary");
			labelResult.Text = resultSummary?.Text ?? "";
			labelResult.ForeColor = resultSummary?.ForeColor ?? SystemColors.ControlText;
			RefreshExamInfo();
		}

		/// <summary>
		/// The exam info the print plugin published (TestManager.ExamInfo): hospital,
		/// department and visit numbers. The page is drawn from these labels when it prints, so
		/// the plugin calls this (through PrintForm.RefreshExamInfo) right before printing - the
		/// page was populated before the plugin had its values.
		/// </summary>
		public void RefreshExamInfo()
		{
			ExamInfo examInfo = TestManager.GetInstance().ExamInfo;
			labelHospitalName.Text = examInfo.HospitalName;
			labelDepartment.Text = examInfo.Department;
			labelOutpatientNo.Text = examInfo.OutpatientNo;
			labelInpatientNo.Text = examInfo.InpatientNo;
			labelBedNo.Text = examInfo.BedNo;
			ArrangeInfo();
		}

		/// <summary>
		/// Places the patient block (see INFO_LEFT). It runs whenever the values change, because
		/// the column widths follow the texts; the plugin's last RefreshExamInfo comes right
		/// before PrintForm walks the control tree, so nothing moves the labels after it. The
		/// hospital name prints without a caption; the old one-line "姓名 日期" header
		/// (labelName) and the unused HQ-summary value are left empty.
		/// </summary>
		private void ArrangeInfo()
		{
			labelName.Text = string.Empty;
			labelHQSummary.Text = string.Empty;
			bspLabelHospital.Text = string.Empty;
			labelHospitalName.Font = new Font(labelHeader.Font.FontFamily, 14f, FontStyle.Bold);
			labelHospitalName.Location = new Point(INFO_LEFT, HOSPITAL_TOP);
			labelHeader.Location = new Point(INFO_LEFT, TITLE_TOP);
			// 门诊号, 住院号 and 病床号 come from the HIS / ENS and may be up to 16 characters: their
			// columns keep that much room (InfoGrid.Reserve). The five columns still fit the page.
			InfoGrid.Reserve(labelOutpatientNo, VISIT_NUMBER_LENGTH);
			InfoGrid.Reserve(labelInpatientNo, VISIT_NUMBER_LENGTH);
			InfoGrid.Reserve(labelBedNo, VISIT_NUMBER_LENGTH);
			Label[][] rows = new Label[4][]
			{
				new Label[10] { bspLabelPatientId, labelPatientId, bspLabelPatientName, labelPatientName, bspLabelage, labelAge, bspLabelgen, labelGender, bspLabelExamTime, labelExamTime },
				new Label[8] { bspLabelDept, labelDepartment, bspLabelOutpatient, labelOutpatientNo, bspLabelInpatient, labelInpatientNo, bspLabelBedNo, labelBedNo },
				new Label[8] { bspLabelH, labelHeight, bspLabelW, labelWeight, bspLabelHeartRate, labelHeartRate, labelRepQRSDur, labelQRS },
				new Label[2] { bspLabelResult, labelResult }
			};
			foreach (Label[] row in rows)
			{
				for (int i = 0; i < row.Length; i += 2)
				{
					row[i].Text = InfoGrid.Caption(row[i].Text);
				}
			}
			InfoGrid.Arrange(INFO_LEFT, INFO_RIGHT, ROWS_TOP, ROW_HEIGHT, rows);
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
			this.bspLabelHospital = new System.Windows.Forms.Label();
			this.labelHospitalName = new System.Windows.Forms.Label();
			this.bspLabelDept = new System.Windows.Forms.Label();
			this.labelDepartment = new System.Windows.Forms.Label();
			this.bspLabelOutpatient = new System.Windows.Forms.Label();
			this.labelOutpatientNo = new System.Windows.Forms.Label();
			this.bspLabelInpatient = new System.Windows.Forms.Label();
			this.labelInpatientNo = new System.Windows.Forms.Label();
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
			// ENS exam info block (医院名称 / 申请科室 / 门诊号 / 住院号). These eight labels have no
			// HeaderForm.resx entries, so their appearance is set here instead of through
			// ApplyResources; fonts match the block above (captions 9pt regular, values 9pt bold).
			// The locations below are only the design-time defaults - they fill the empty right
			// half of the header, on the 身高 (y=159) and 高频QRS时限 (y=177) rows, continuing the
			// caption/value column pitch of the patient/test block (x=89/181, x=318/407) with a
			// third pair at x=547/636 - and are recomputed from the laid-out bounds of that block
			// by LayoutEnsLabels() just before printing.
			this.bspLabelHospital.AutoSize = true;
			this.bspLabelHospital.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelHospital.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelHospital.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelHospital.Location = new System.Drawing.Point(318, 159);
			this.bspLabelHospital.Name = "bspLabelHospital";
			this.bspLabelHospital.Text = "";
			this.labelHospitalName.AutoSize = true;
			this.labelHospitalName.BackColor = System.Drawing.Color.Transparent;
			this.labelHospitalName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelHospitalName.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelHospitalName.Location = new System.Drawing.Point(407, 159);
			this.labelHospitalName.Name = "labelHospitalName";
			this.labelHospitalName.Text = "";
			this.bspLabelDept.AutoSize = true;
			this.bspLabelDept.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelDept.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelDept.Location = new System.Drawing.Point(547, 159);
			this.bspLabelDept.Name = "bspLabelDept";
			this.bspLabelDept.Text = "";
			this.labelDepartment.AutoSize = true;
			this.labelDepartment.BackColor = System.Drawing.Color.Transparent;
			this.labelDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelDepartment.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelDepartment.Location = new System.Drawing.Point(636, 159);
			this.labelDepartment.Name = "labelDepartment";
			this.labelDepartment.Text = "";
			this.bspLabelOutpatient.AutoSize = true;
			this.bspLabelOutpatient.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelOutpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelOutpatient.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelOutpatient.Location = new System.Drawing.Point(318, 177);
			this.bspLabelOutpatient.Name = "bspLabelOutpatient";
			this.bspLabelOutpatient.Text = "";
			this.labelOutpatientNo.AutoSize = true;
			this.labelOutpatientNo.BackColor = System.Drawing.Color.Transparent;
			this.labelOutpatientNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelOutpatientNo.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelOutpatientNo.Location = new System.Drawing.Point(407, 177);
			this.labelOutpatientNo.Name = "labelOutpatientNo";
			this.labelOutpatientNo.Text = "";
			this.bspLabelInpatient.AutoSize = true;
			this.bspLabelInpatient.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelInpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelInpatient.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelInpatient.Location = new System.Drawing.Point(547, 177);
			this.bspLabelInpatient.Name = "bspLabelInpatient";
			this.bspLabelInpatient.Text = "";
			this.labelInpatientNo.AutoSize = true;
			this.labelInpatientNo.BackColor = System.Drawing.Color.Transparent;
			this.labelInpatientNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelInpatientNo.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelInpatientNo.Location = new System.Drawing.Point(636, 177);
			this.labelInpatientNo.Name = "labelInpatientNo";
			this.labelInpatientNo.Text = "";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.bspLabelHospital);
			base.Controls.Add(this.labelHospitalName);
			base.Controls.Add(this.bspLabelDept);
			base.Controls.Add(this.labelDepartment);
			base.Controls.Add(this.bspLabelOutpatient);
			base.Controls.Add(this.labelOutpatientNo);
			base.Controls.Add(this.bspLabelInpatient);
			base.Controls.Add(this.labelInpatientNo);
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
