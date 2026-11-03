using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using HyperQAnalysis.Settings;
using Persistence.DataObj;

namespace HyperQAnalysis.Printouts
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
		protected Label topLabelProtocol_off;
		protected Label labelDuration;
		protected Label bspLabelPrt;
		protected Label bspLabeldur;
		protected Label labelMaxHRHeader;
		protected Label bspLabelmHR;
		protected Label labelQRS;
		protected Label labelRepQRSDur;
		private Label labelSummary;
		private Label labelSummaryDesc;
		protected Label bspLabelSummary;
		protected Label bspLabelHospital;
		protected Label labelHospitalName;
		protected Label bspLabelDept;
		protected Label labelDepartment;
		protected Label bspLabelOutpatient;
		protected Label labelOutpatientNo;
		protected Label bspLabelInpatient;
		protected Label labelInpatientNo;
		// The fields the four-row patient block adds (ID / 姓名 / 检查时间, 病床号, 检查结果),
		// made in CreateInfoLabels with the fonts of the designer's caption and value labels.
		protected Label bspLabelPatientId;
		protected Label labelPatientId;
		protected Label bspLabelPatientName;
		protected Label labelPatientName;
		protected Label bspLabelExamTime;
		protected Label labelExamTime;
		protected Label bspLabelBedNo;
		protected Label labelBedNo;
		protected Label bspLabelResult;
		protected Label labelResult;

		// The patient block (ArrangeInfo), in form units: the hospital name on its own line above
		// the report title, then five rows in four columns - ID/姓名/年龄/性别; 检查时间/申请科室/
		// 身高/体重; 门诊号/住院号/病床号/运动方案; 运动持续时间/最大心率/高频QRS时限; 检查结果 -
		// above the lead charts (y=261). The width is that of the chart grid.
		private const int INFO_LEFT = 88;
		private const int INFO_RIGHT = 1020;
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
			bspLabelPatientName = CreateInfoLabel("bspLabelPatientName", Texts.PatientName, caption: true);
			labelPatientName = CreateInfoLabel("labelPatientName", "", caption: false);
			bspLabelExamTime = CreateInfoLabel("bspLabelExamTime", Texts.ExaminationTime, caption: true);
			labelExamTime = CreateInfoLabel("labelExamTime", "", caption: false);
			bspLabelBedNo = CreateInfoLabel("bspLabelBedNo", Texts.BedNo, caption: true);
			labelBedNo = CreateInfoLabel("labelBedNo", "", caption: false);
			bspLabelResult = CreateInfoLabel("bspLabelResult", Texts.ExaminationResult, caption: true);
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
			int sec = testManager.StartRecovery - testManager.StartStress;
			labelDuration.Text = DateUtils.TimeToString(sec) + " " + Texts.LabelMinutes;
			int maxHR = DataManager.GetInstance().HRHandler.GetMaxHR();
			int maxHRPercent = -1;
			if (float.TryParse(labelAge.Text, out var ageValue) && ageValue > 0f)
			{
				maxHRPercent = (int)((float)maxHR / (220f - ageValue) * 100f);
			}
			if (maxHRPercent >= 0)
			{
				labelMaxHRHeader.Text = maxHR + " (" + maxHRPercent + "%)";
			}
			else
			{
				labelMaxHRHeader.Text = maxHR.ToString();
			}
			if (maxHRPercent >= 0 && maxHRPercent < 85)
			{
				labelMaxHRHeader.Font = new Font(labelMaxHRHeader.Font, FontStyle.Bold);
			}
			else
			{
				labelMaxHRHeader.Font = new Font(labelMaxHRHeader.Font, FontStyle.Regular);
			}
			labelSummary.Text = HyperQWin.LastHQSummaryText;
			labelSummaryDesc.Text = HyperQWin.LastHQSummaryDescriptionText;
			labelSummaryDesc.Visible = false;
			labelSummaryDesc.Text = "";
			labelQRS.Text = TestManager.GetInstance().GetQRSDuration() + $" {Texts.Milliseconds}";
			// ID, 姓名, 检查时间 and 检查结果 read exactly as on the main window's patient panel.
			labelPatientId.Text = MainWindowLabel(appWin, "patientId")?.Text ?? testManager.ShortPatientId;
			labelPatientName.Text = MainWindowLabel(appWin, "patientDisplayName")?.Text ?? "";
			labelExamTime.Text = MainWindowLabel(appWin, "examinationTime")?.Text ?? "";
			Label resultSummary = MainWindowLabel(appWin, "resultSummary");
			labelResult.Text = resultSummary?.Text ?? "";
			labelResult.ForeColor = resultSummary?.ForeColor ?? SystemColors.ControlText;
			RefreshExamInfo();
		}

		/// <summary>
		/// The exam info the print plugin published (TestManager.ExamInfo): hospital,
		/// department, visit numbers and 运动方案. The page is drawn from these labels when it
		/// prints, so the plugin calls this (through PrintForm.RefreshExamInfo) right before
		/// printing - the page was populated before the plugin had its values. Empty values
		/// leave the label blank; the caption is still printed.
		/// </summary>
		public void RefreshExamInfo()
		{
			TestManager testManager = TestManager.GetInstance();
			ExamInfo examInfo = testManager.ExamInfo;
			labelHospitalName.Text = examInfo.HospitalName;
			labelDepartment.Text = examInfo.Department;
			labelOutpatientNo.Text = examInfo.OutpatientNo;
			labelInpatientNo.Text = examInfo.InpatientNo;
			topLabelProtocol_off.Text = testManager.GetDisplayProtocol();
			labelBedNo.Text = examInfo.BedNo;
			ArrangeInfo();
		}

		/// <summary>
		/// Places the patient block (see INFO_LEFT). It runs whenever the values change, because
		/// the column widths follow the texts. The hospital name prints without a caption, and
		/// the old one-line "ID 姓名 日期" header (labelName) is left empty.
		/// </summary>
		private void ArrangeInfo()
		{
			labelName.Text = string.Empty;
			bspLabelHospital.Text = string.Empty;
			labelHospitalName.Font = new Font(labelHeader.Font.FontFamily, 14f, FontStyle.Bold);
			labelHospitalName.Location = new Point(INFO_LEFT, HOSPITAL_TOP);
			labelHeader.Location = new Point(INFO_LEFT, TITLE_TOP);
			bspLabelPrt.Text = Texts.ExerciseProtocol;
			// 门诊号, 住院号 and 病床号 come from the HIS / ENS and may be up to 16 characters, so
			// each has a column of its own with that much room (InfoGrid.Reserve). Six columns
			// with that room do not fit the page, so the block has four columns over five rows.
			InfoGrid.Reserve(labelOutpatientNo, VISIT_NUMBER_LENGTH);
			InfoGrid.Reserve(labelInpatientNo, VISIT_NUMBER_LENGTH);
			InfoGrid.Reserve(labelBedNo, VISIT_NUMBER_LENGTH);
			Label[][] rows = new Label[5][]
			{
				new Label[8] { bspLabelPatientId, labelPatientId, bspLabelPatientName, labelPatientName, bspLabelage, labelAge, bspLabelgen, labelGender },
				new Label[8] { bspLabelExamTime, labelExamTime, bspLabelDept, labelDepartment, bspLabelH, labelHeight, bspLabelW, labelWeight },
				new Label[8] { bspLabelOutpatient, labelOutpatientNo, bspLabelInpatient, labelInpatientNo, bspLabelBedNo, labelBedNo, bspLabelPrt, topLabelProtocol_off },
				new Label[6] { bspLabeldur, labelDuration, bspLabelmHR, labelMaxHRHeader, labelRepQRSDur, labelQRS },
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.Printouts.HeaderForm));
			this.labelHeight = new System.Windows.Forms.Label();
			this.labelWeight = new System.Windows.Forms.Label();
			this.labelGender = new System.Windows.Forms.Label();
			this.labelAge = new System.Windows.Forms.Label();
			this.bspLabelage = new System.Windows.Forms.Label();
			this.bspLabelH = new System.Windows.Forms.Label();
			this.bspLabelgen = new System.Windows.Forms.Label();
			this.bspLabelW = new System.Windows.Forms.Label();
			this.labelMaxHRHeader = new System.Windows.Forms.Label();
			this.bspLabelmHR = new System.Windows.Forms.Label();
			this.topLabelProtocol_off = new System.Windows.Forms.Label();
			this.labelDuration = new System.Windows.Forms.Label();
			this.bspLabelPrt = new System.Windows.Forms.Label();
			this.bspLabeldur = new System.Windows.Forms.Label();
			this.labelQRS = new System.Windows.Forms.Label();
			this.labelRepQRSDur = new System.Windows.Forms.Label();
			this.labelSummary = new System.Windows.Forms.Label();
			this.labelSummaryDesc = new System.Windows.Forms.Label();
			this.bspLabelSummary = new System.Windows.Forms.Label();
			this.bspLabelHospital = new System.Windows.Forms.Label();
			this.labelHospitalName = new System.Windows.Forms.Label();
			this.bspLabelDept = new System.Windows.Forms.Label();
			this.labelDepartment = new System.Windows.Forms.Label();
			this.bspLabelOutpatient = new System.Windows.Forms.Label();
			this.labelOutpatientNo = new System.Windows.Forms.Label();
			this.bspLabelInpatient = new System.Windows.Forms.Label();
			this.labelInpatientNo = new System.Windows.Forms.Label();
			base.SuspendLayout();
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
			componentResourceManager.ApplyResources(this.labelMaxHRHeader, "labelMaxHRHeader");
			this.labelMaxHRHeader.BackColor = System.Drawing.Color.Transparent;
			this.labelMaxHRHeader.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelMaxHRHeader.Name = "labelMaxHRHeader";
			componentResourceManager.ApplyResources(this.bspLabelmHR, "bspLabelmHR");
			this.bspLabelmHR.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelmHR.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelmHR.Name = "bspLabelmHR";
			componentResourceManager.ApplyResources(this.topLabelProtocol_off, "topLabelProtocol_off");
			this.topLabelProtocol_off.BackColor = System.Drawing.Color.Transparent;
			this.topLabelProtocol_off.ForeColor = System.Drawing.SystemColors.ControlText;
			this.topLabelProtocol_off.Name = "topLabelProtocol_off";
			componentResourceManager.ApplyResources(this.labelDuration, "labelDuration");
			this.labelDuration.BackColor = System.Drawing.Color.Transparent;
			this.labelDuration.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelDuration.Name = "labelDuration";
			componentResourceManager.ApplyResources(this.bspLabelPrt, "bspLabelPrt");
			this.bspLabelPrt.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelPrt.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelPrt.Name = "bspLabelPrt";
			componentResourceManager.ApplyResources(this.bspLabeldur, "bspLabeldur");
			this.bspLabeldur.BackColor = System.Drawing.Color.Transparent;
			this.bspLabeldur.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabeldur.Name = "bspLabeldur";
			componentResourceManager.ApplyResources(this.labelQRS, "labelQRS");
			this.labelQRS.BackColor = System.Drawing.Color.Transparent;
			this.labelQRS.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelQRS.Name = "labelQRS";
			componentResourceManager.ApplyResources(this.labelRepQRSDur, "labelRepQRSDur");
			this.labelRepQRSDur.BackColor = System.Drawing.Color.Transparent;
			this.labelRepQRSDur.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelRepQRSDur.Name = "labelRepQRSDur";
			componentResourceManager.ApplyResources(this.labelSummary, "labelSummary");
			this.labelSummary.Name = "labelSummary";
			this.labelSummary.ForeColor = System.Drawing.Color.Red;
			this.labelSummary.Text = "";
			this.labelSummary.Visible = false;
			componentResourceManager.ApplyResources(this.labelSummaryDesc, "labelSummaryDesc");
			this.labelSummaryDesc.Name = "labelSummaryDesc";
			this.labelSummaryDesc.ForeColor = System.Drawing.Color.Red;
			componentResourceManager.ApplyResources(this.bspLabelSummary, "label1");
			this.bspLabelSummary.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelSummary.ForeColor = System.Drawing.Color.Red;
			this.bspLabelSummary.Text = "";
			this.bspLabelSummary.Name = "bspLabelSummary";
			// ENS exam info block (医院名称 / 申请科室 / 门诊号 / 住院号). These eight labels have no
			// HeaderForm.resx entries, so their geometry is set here instead of through
			// ApplyResources; they fill the empty band between the patient/test block (rows at
			// y=105..174) and the HQ charts below (y=261), left of the HQ tables (x=593).
			// Fonts match the block above: captions 9pt regular, values 9pt bold. The values sit
			// at x=162/418 because the widest caption plus its "：" measures 67px from x=89/345.
			this.bspLabelHospital.AutoSize = true;
			this.bspLabelHospital.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelHospital.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelHospital.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelHospital.Location = new System.Drawing.Point(89, 185);
			this.bspLabelHospital.Name = "bspLabelHospital";
			this.bspLabelHospital.Text = "";
			this.labelHospitalName.AutoSize = true;
			this.labelHospitalName.BackColor = System.Drawing.Color.Transparent;
			this.labelHospitalName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelHospitalName.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelHospitalName.Location = new System.Drawing.Point(162, 185);
			this.labelHospitalName.Name = "labelHospitalName";
			this.labelHospitalName.Text = "";
			this.bspLabelDept.AutoSize = true;
			this.bspLabelDept.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelDept.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelDept.Location = new System.Drawing.Point(345, 185);
			this.bspLabelDept.Name = "bspLabelDept";
			this.bspLabelDept.Text = "";
			this.labelDepartment.AutoSize = true;
			this.labelDepartment.BackColor = System.Drawing.Color.Transparent;
			this.labelDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelDepartment.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelDepartment.Location = new System.Drawing.Point(418, 185);
			this.labelDepartment.Name = "labelDepartment";
			this.labelDepartment.Text = "";
			this.bspLabelOutpatient.AutoSize = true;
			this.bspLabelOutpatient.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelOutpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelOutpatient.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelOutpatient.Location = new System.Drawing.Point(89, 207);
			this.bspLabelOutpatient.Name = "bspLabelOutpatient";
			this.bspLabelOutpatient.Text = "";
			this.labelOutpatientNo.AutoSize = true;
			this.labelOutpatientNo.BackColor = System.Drawing.Color.Transparent;
			this.labelOutpatientNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelOutpatientNo.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelOutpatientNo.Location = new System.Drawing.Point(162, 207);
			this.labelOutpatientNo.Name = "labelOutpatientNo";
			this.labelOutpatientNo.Text = "";
			this.bspLabelInpatient.AutoSize = true;
			this.bspLabelInpatient.BackColor = System.Drawing.Color.Transparent;
			this.bspLabelInpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.bspLabelInpatient.ForeColor = System.Drawing.SystemColors.ControlText;
			this.bspLabelInpatient.Location = new System.Drawing.Point(345, 207);
			this.bspLabelInpatient.Name = "bspLabelInpatient";
			this.bspLabelInpatient.Text = "";
			this.labelInpatientNo.AutoSize = true;
			this.labelInpatientNo.BackColor = System.Drawing.Color.Transparent;
			this.labelInpatientNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold);
			this.labelInpatientNo.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelInpatientNo.Location = new System.Drawing.Point(418, 207);
			this.labelInpatientNo.Name = "labelInpatientNo";
			this.labelInpatientNo.Text = "";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.bspLabelSummary);
			base.Controls.Add(this.labelSummaryDesc);
			base.Controls.Add(this.labelHeight);
			base.Controls.Add(this.labelWeight);
			base.Controls.Add(this.bspLabelH);
			base.Controls.Add(this.bspLabelW);
			base.Controls.Add(this.labelGender);
			base.Controls.Add(this.labelAge);
			base.Controls.Add(this.bspLabelage);
			base.Controls.Add(this.bspLabelgen);
			base.Controls.Add(this.bspLabelPrt);
			base.Controls.Add(this.bspLabeldur);
			base.Controls.Add(this.bspLabelmHR);
			base.Controls.Add(this.labelRepQRSDur);
			base.Controls.Add(this.labelQRS);
			base.Controls.Add(this.labelMaxHRHeader);
			base.Controls.Add(this.labelDuration);
			base.Controls.Add(this.topLabelProtocol_off);
			base.Controls.Add(this.bspLabelHospital);
			base.Controls.Add(this.labelHospitalName);
			base.Controls.Add(this.bspLabelDept);
			base.Controls.Add(this.labelDepartment);
			base.Controls.Add(this.bspLabelOutpatient);
			base.Controls.Add(this.labelOutpatientNo);
			base.Controls.Add(this.bspLabelInpatient);
			base.Controls.Add(this.labelInpatientNo);
			base.Name = "HeaderForm";
			base.Controls.SetChildIndex(base.clinicAddr1, 0);
			base.Controls.SetChildIndex(this.topLabelProtocol_off, 0);
			base.Controls.SetChildIndex(this.labelDuration, 0);
			base.Controls.SetChildIndex(this.labelMaxHRHeader, 0);
			base.Controls.SetChildIndex(this.labelQRS, 0);
			base.Controls.SetChildIndex(this.labelRepQRSDur, 0);
			base.Controls.SetChildIndex(this.bspLabelmHR, 0);
			base.Controls.SetChildIndex(this.bspLabeldur, 0);
			base.Controls.SetChildIndex(this.bspLabelPrt, 0);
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
			base.Controls.SetChildIndex(this.labelSummaryDesc, 0);
			base.Controls.SetChildIndex(this.bspLabelSummary, 0);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
