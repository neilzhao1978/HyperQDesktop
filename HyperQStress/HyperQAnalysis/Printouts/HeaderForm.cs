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
			topLabelProtocol_off.Text = (examInfo.Protocol.Length > 0) ? examInfo.Protocol : (testManager.AnalysisTestInfo?.Protocol ?? "");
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
