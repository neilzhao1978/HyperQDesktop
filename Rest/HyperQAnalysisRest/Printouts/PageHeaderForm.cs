using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HyperQAnalysisRest.Printouts.Controls;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Printouts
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
			PatientInfo patientInfo = TestManager.GetInstance().PatientInfo;
			string nameText = string.Empty;
			string dateTimeText = string.Empty;
			if (TestManager.GetInstance().AnalysisTestInfo != null)
			{
				if (patientInfo.FirstName != null)
				{
					nameText = nameText + "姓名：" + patientInfo.FirstName + " ";
				}
				DateTime startTime = TestManager.GetInstance().AnalysisTestInfo.StartTime;
				if (startTime.Year == 1)
				{
					startTime = DateTime.Now;
				}
				dateTimeText = startTime.ToString("yyyy/MM/dd HH:mm");
			}
			labelName.Text = nameText.Trim() + "      " + dateTimeText;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.Printouts.PageHeaderForm));
			this.labelHeader = new System.Windows.Forms.Label();
			this.labelName = new System.Windows.Forms.Label();
			this.clinic = new HyperQAnalysisRest.Printouts.Controls.Clinic();
			this.clinicAddr1 = new HyperQAnalysisRest.Printouts.Controls.ClinicAddr();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.labelHeader, "labelHeader");
			this.labelHeader.Name = "labelHeader";
			componentResourceManager.ApplyResources(this.labelName, "labelName");
			this.labelName.BackColor = System.Drawing.Color.Transparent;
			this.labelName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.labelName.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelName.Name = "labelName";
			componentResourceManager.ApplyResources(this.clinic, "clinic");
			this.clinic.Name = "clinic";
			componentResourceManager.ApplyResources(this.clinicAddr1, "clinicAddr1");
			this.clinicAddr1.Name = "clinicAddr1";
			componentResourceManager.ApplyResources(this, "$this");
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
