using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HyperQAnalysis.Printouts.Controls;
using HyperQAnalysis.Settings;
using Persistence.DataObj;

namespace HyperQAnalysis.Printouts
{
	public class PageHeaderForm : BasePrintForm
	{
		private IContainer components;
		protected Label labelName;
		protected Clinic clinic;
		protected ClinicAddr clinicAddr1;
		protected Label labelHeader;

		public PageHeaderForm()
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
			string patientText = string.Empty;
			string startTimeText = string.Empty;
			if (testManager.AnalysisTestInfo != null)
			{
				// The same short id the patient panel shows - only the segment the hospital uses,
				// not the whole "1.<id>.<date>.<time>" string the Edan XML carries.
				patientText = testManager.ShortPatientId;
				if (patientInfo.FirstName != null)
				{
					patientText = patientText + "     " + patientInfo.FirstName + " ";
				}
				if (patientInfo.LastName != null)
				{
					patientText += patientInfo.LastName;
				}
				DateTime startTime = testManager.AnalysisTestInfo.StartTime;
				if (startTime.Year == 1)
				{
					startTime = DateTime.Now;
				}
				startTimeText = startTime.ToString(BSPAppSettings.SHORT_DATE_FORMAT + " HH:mm", System.Globalization.CultureInfo.InvariantCulture);
			}
			labelName.Text = patientText.Trim() + "      " + startTimeText;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.Printouts.PageHeaderForm));
			this.labelHeader = new System.Windows.Forms.Label();
			this.labelName = new System.Windows.Forms.Label();
			this.clinic = new HyperQAnalysis.Printouts.Controls.Clinic();
			this.clinicAddr1 = new HyperQAnalysis.Printouts.Controls.ClinicAddr();
			base.SuspendLayout();
			resources.ApplyResources(this.labelHeader, "labelHeader");
			this.labelHeader.Name = "labelHeader";
			resources.ApplyResources(this.labelName, "labelName");
			this.labelName.BackColor = System.Drawing.Color.Transparent;
			this.labelName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.labelName.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelName.Name = "labelName";
			resources.ApplyResources(this.clinic, "clinic");
			this.clinic.Name = "clinic";
			resources.ApplyResources(this.clinicAddr1, "clinicAddr1");
			this.clinicAddr1.Name = "clinicAddr1";
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.clinicAddr1);
			base.Controls.Add(this.clinic);
			base.Controls.Add(this.labelName);
			base.Controls.Add(this.labelHeader);
			base.Name = "PageHeaderForm";
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
