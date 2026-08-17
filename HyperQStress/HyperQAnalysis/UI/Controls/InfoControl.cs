using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HyperQAnalysis.Properties;

namespace HyperQAnalysis.UI.Controls
{
	public class InfoControl : UserControl
	{
		private IContainer components;

		private TableLayoutPanel tableLayoutPanel;

		private Label patientName;

		private PictureBox pictureBoxPatient_off;

		private TestPatientInfoControl testPatientInfoControl;

		private HQResultControl hqResultControl;

		public string PatientName
		{
			get
			{
				return patientName.Text;
			}
			set
			{
				patientName.Text = value.ToString();
			}
		}

		public TestPatientInfoControl Info => testPatientInfoControl;

		public HQResultControl Result => hqResultControl;

		public bool IsShown
		{
			get
			{
				return tableLayoutPanel.Visible;
			}
			set
			{
				tableLayoutPanel.Visible = value;
			}
		}

		public InfoControl()
		{
			InitializeComponent();
		}

		public void InitLabels()
		{
			Info.InitLabels();
			Result.InitLabels();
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
			this.patientName = new System.Windows.Forms.Label();
			this.pictureBoxPatient_off = new System.Windows.Forms.PictureBox();
			this.testPatientInfoControl = new HyperQAnalysis.UI.Controls.TestPatientInfoControl();
			this.hqResultControl = new HyperQAnalysis.UI.Controls.HQResultControl();
			this.tableLayoutPanel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxPatient_off).BeginInit();
			base.SuspendLayout();
			this.tableLayoutPanel.ColumnCount = 5;
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.907723f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.057502f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.96949f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.15756f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.907723f));
			this.tableLayoutPanel.Controls.Add(this.patientName, 2, 0);
			this.tableLayoutPanel.Controls.Add(this.pictureBoxPatient_off, 1, 0);
			this.tableLayoutPanel.Controls.Add(this.testPatientInfoControl, 1, 1);
			this.tableLayoutPanel.Controls.Add(this.hqResultControl, 3, 1);
			this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel.Name = "tableLayoutPanel";
			this.tableLayoutPanel.RowCount = 3;
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26.8455f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.43043f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.72407f));
			this.tableLayoutPanel.Size = new System.Drawing.Size(1000, 311);
			this.tableLayoutPanel.TabIndex = 0;
			this.patientName.AutoSize = true;
			this.patientName.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientName.Font = new System.Drawing.Font("Verdana", 11.25f);
			this.patientName.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.patientName.Location = new System.Drawing.Point(132, 0);
			this.patientName.Name = "patientName";
			this.patientName.Size = new System.Drawing.Size(453, 83);
			this.patientName.TabIndex = 250;
			this.patientName.Text = "Name";
			this.patientName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.pictureBoxPatient_off.BackColor = System.Drawing.Color.Transparent;
			this.pictureBoxPatient_off.BackgroundImage = HyperQAnalysis.Properties.Resources.patinet;
			this.pictureBoxPatient_off.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.pictureBoxPatient_off.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pictureBoxPatient_off.ErrorImage = null;
			this.pictureBoxPatient_off.ImageLocation = "Center";
			this.pictureBoxPatient_off.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.pictureBoxPatient_off.InitialImage = null;
			this.pictureBoxPatient_off.Location = new System.Drawing.Point(72, 3);
			this.pictureBoxPatient_off.Name = "pictureBoxPatient_off";
			this.pictureBoxPatient_off.Size = new System.Drawing.Size(54, 77);
			this.pictureBoxPatient_off.TabIndex = 249;
			this.pictureBoxPatient_off.TabStop = false;
			this.testPatientInfoControl.Age = "55";
			this.testPatientInfoControl.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel.SetColumnSpan(this.testPatientInfoControl, 2);
			this.testPatientInfoControl.Device = "Schiller";
			this.testPatientInfoControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.testPatientInfoControl.Duration = "05:05 min";
			this.testPatientInfoControl.Gender = "Male";
			this.testPatientInfoControl.Location = new System.Drawing.Point(73, 88);
			this.testPatientInfoControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.testPatientInfoControl.MaxHR = "114 (79%)";
			this.testPatientInfoControl.Name = "testPatientInfoControl";
			this.testPatientInfoControl.PatientHeight = "172 cm";
			this.testPatientInfoControl.PatientWeight = "76 kg";
			this.testPatientInfoControl.Protocol = "Atemis_n";
			this.testPatientInfoControl.QRSDuration = "104 ms";
			this.tableLayoutPanel.SetRowSpan(this.testPatientInfoControl, 2);
			this.testPatientInfoControl.Size = new System.Drawing.Size(511, 218);
			this.testPatientInfoControl.TabIndex = 266;
			this.hqResultControl.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel.SetColumnSpan(this.hqResultControl, 2);
			this.hqResultControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqResultControl.HQDescription = "Invalid test onset/offset points";
			this.hqResultControl.HQPositiveLeads = "I, II, II, IV, V (5 Leads)";
			this.hqResultControl.HQResult = "HyperQ Changes within Normal Range";
			this.hqResultControl.Location = new System.Drawing.Point(592, 88);
			this.hqResultControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.hqResultControl.Name = "hqResultControl";
			this.tableLayoutPanel.SetRowSpan(this.hqResultControl, 2);
			this.hqResultControl.Size = new System.Drawing.Size(404, 218);
			this.hqResultControl.TabIndex = 267;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.Controls.Add(this.tableLayoutPanel);
			base.Name = "InfoControl";
			base.Size = new System.Drawing.Size(1000, 311);
			this.tableLayoutPanel.ResumeLayout(false);
			this.tableLayoutPanel.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxPatient_off).EndInit();
			base.ResumeLayout(false);
		}
	}
}
