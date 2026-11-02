using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using HyperQAnalysisRest;

namespace HyperQAnalysis.UI.Controls
{
	public class TestPatientInfoControl : UserControl
	{
		private IContainer components;
		private Label label1;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label8;
		private Label label9;
		private Label patientAge;
		private Label patientWeight;
		private Label patientHeight;
		private Label patientGender;
		private Label testDevice;
		private Label testQRSDuration;
		// ENS exam info (门诊号 / 住院号 / 医院名称 / 申请科室): a caption and a value label each.
		// The captions are always shown; a value the ENS lookup could not resolve stays blank.
		private Label labelOutpatientNo;
		private Label outpatientNo;
		private Label labelInpatientNo;
		private Label inpatientNo;
		private Label labelHospitalName;
		private Label hospitalName;
		private Label labelDepartment;
		private Label department;
		private TableLayoutPanel tableLayoutPanel;
		private readonly Label bedNo = new Label { Name = "bedNo" };
		private readonly Label heartRate = new Label { Name = "heartRate" };

		public string BedNo { get => bedNo.Text; set => bedNo.Text = value; }
		public string HeartRate { get => heartRate.Text; set => heartRate.Text = value; }

		internal void AttachInformationFields(InfoControl layout)
		{
			layout.AddField(label1, patientAge, 2, 0);
			layout.AddField(label2, patientGender, 3, 0);
			layout.AddField(labelHospitalName, hospitalName, 0, 1);
			layout.AddField(labelDepartment, department, 1, 1);
			layout.AddField(labelOutpatientNo, outpatientNo, 2, 1);
			layout.AddField(labelInpatientNo, inpatientNo, 3, 1);
			layout.AddField(new Label { Text = EnsTexts.BedNo }, bedNo, 4, 1);
			layout.AddField(label3, patientHeight, 0, 2);
			layout.AddField(label4, patientWeight, 1, 2);
			layout.AddField(new Label { Text = EnsTexts.HeartRate }, heartRate, 2, 2);
			label8.Text = EnsTexts.HfQrsDuration;
			layout.AddField(label8, testQRSDuration, 3, 2);
		}

		public string Age
		{
			get
			{
				return patientAge.Text;
			}
			set
			{
				patientAge.Text = value;
			}
		}

		public string Gender
		{
			get
			{
				return patientGender.Text;
			}
			set
			{
				patientGender.Text = value;
			}
		}

		public string Device
		{
			get
			{
				return testDevice.Text;
			}
			set
			{
				testDevice.Text = value;
			}
		}

		public string PatientHeight
		{
			get
			{
				return patientHeight.Text;
			}
			set
			{
				patientHeight.Text = value;
			}
		}

		public string PatientWeight
		{
			get
			{
				return patientWeight.Text;
			}
			set
			{
				patientWeight.Text = value;
			}
		}

		public string QRSDuration
		{
			get
			{
				return testQRSDuration.Text;
			}
			set
			{
				testQRSDuration.Text = value;
			}
		}

		public string OutpatientNo
		{
			get
			{
				return outpatientNo.Text;
			}
			set
			{
				outpatientNo.Text = value;
			}
		}

		public string InpatientNo
		{
			get
			{
				return inpatientNo.Text;
			}
			set
			{
				inpatientNo.Text = value;
			}
		}

		public string HospitalName
		{
			get
			{
				return hospitalName.Text;
			}
			set
			{
				hospitalName.Text = value;
			}
		}

		public string Department
		{
			get
			{
				return department.Text;
			}
			set
			{
				department.Text = value;
			}
		}

		public TestPatientInfoControl()
		{
			InitializeComponent();
			LoadResources();
		}

		private void LoadResources()
		{
			label1.Text = Texts.Age;
			label2.Text = Texts.Gender;
			label3.Text = Texts.Height;
			label4.Text = Texts.Weight;
			label8.Text = Texts.QRSDuration;
			label9.Text = Texts.Device;
			// The 设备 row always reads "BSP", never the recording's vendor. (The row is
			// hidden in this product - label9/testDevice are Visible = false - so this only
			// matters if it is ever shown.)
			testDevice.Text = HyperQWin.DISPLAYED_DEVICE_NAME;
			labelOutpatientNo.Text = EnsTexts.OutpatientNo + ":";
			labelInpatientNo.Text = EnsTexts.InpatientNo + ":";
			labelHospitalName.Text = EnsTexts.HospitalName + ":";
			labelDepartment.Text = EnsTexts.Department + ":";
		}

		public void InitLabels()
		{
			patientAge.Text = "";
			patientGender.Text = "";
			patientWeight.Text = "";
			patientHeight.Text = "";
			testQRSDuration.Text = "";
			testDevice.Text = HyperQWin.DISPLAYED_DEVICE_NAME;
			outpatientNo.Text = "";
			inpatientNo.Text = "";
			hospitalName.Text = "";
			department.Text = "";
			bedNo.Text = "";
			heartRate.Text = "";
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
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.testDevice = new System.Windows.Forms.Label();
			this.testQRSDuration = new System.Windows.Forms.Label();
			this.patientWeight = new System.Windows.Forms.Label();
			this.patientHeight = new System.Windows.Forms.Label();
			this.patientGender = new System.Windows.Forms.Label();
			this.patientAge = new System.Windows.Forms.Label();
			this.labelOutpatientNo = new System.Windows.Forms.Label();
			this.outpatientNo = new System.Windows.Forms.Label();
			this.labelInpatientNo = new System.Windows.Forms.Label();
			this.inpatientNo = new System.Windows.Forms.Label();
			this.labelHospitalName = new System.Windows.Forms.Label();
			this.hospitalName = new System.Windows.Forms.Label();
			this.labelDepartment = new System.Windows.Forms.Label();
			this.department = new System.Windows.Forms.Label();
			this.tableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			// Columns 4 and 5 hold the new 医院名称 / 申请科室 block. They already had (unused)
			// 20f styles here, widened to a caption column and a value column; being the last one,
			// column 5 also absorbs the panel's leftover width, so long Chinese names fit.
			// Column 3 goes 120f -> 130f: it now also carries the 门诊号 / 住院号 values, and a
			// 13-character visit id measures ~113px in Verdana 9.75pt, too close to 120f's edge.
			this.tableLayoutPanel.ColumnCount = 6;
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130f));
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.Controls.Add(this.labelOutpatientNo, 2, 1);
			this.tableLayoutPanel.Controls.Add(this.outpatientNo, 3, 1);
			this.tableLayoutPanel.Controls.Add(this.labelInpatientNo, 2, 2);
			this.tableLayoutPanel.Controls.Add(this.inpatientNo, 3, 2);
			this.tableLayoutPanel.Controls.Add(this.labelHospitalName, 4, 0);
			this.tableLayoutPanel.Controls.Add(this.hospitalName, 5, 0);
			this.tableLayoutPanel.Controls.Add(this.labelDepartment, 4, 1);
			this.tableLayoutPanel.Controls.Add(this.department, 5, 1);
			this.tableLayoutPanel.Controls.Add(this.label9, 2, 3);
			this.tableLayoutPanel.Controls.Add(this.label8, 2, 0);
			this.tableLayoutPanel.Controls.Add(this.label4, 0, 3);
			this.tableLayoutPanel.Controls.Add(this.label3, 0, 2);
			this.tableLayoutPanel.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel.Controls.Add(this.label1, 0, 0);
			this.tableLayoutPanel.Controls.Add(this.testDevice, 3, 3);
			this.tableLayoutPanel.Controls.Add(this.testQRSDuration, 3, 0);
			this.tableLayoutPanel.Controls.Add(this.patientWeight, 1, 3);
			this.tableLayoutPanel.Controls.Add(this.patientHeight, 1, 2);
			this.tableLayoutPanel.Controls.Add(this.patientGender, 1, 1);
			this.tableLayoutPanel.Controls.Add(this.patientAge, 1, 0);
			this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel.Name = "tableLayoutPanel";
			this.tableLayoutPanel.RowCount = 4;
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25f));
			this.tableLayoutPanel.Size = new System.Drawing.Size(886, 118);
			this.tableLayoutPanel.TabIndex = 0;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label9.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label9.Location = new System.Drawing.Point(189, 87);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(101, 31);
			this.label9.TabIndex = 8;
			this.label9.Text = "Device:";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label9.Visible = false;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label8.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label8.Location = new System.Drawing.Point(189, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(101, 29);
			this.label8.TabIndex = 7;
			this.label8.Text = "QRS Duration:";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label4.Location = new System.Drawing.Point(3, 87);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(60, 31);
			this.label4.TabIndex = 3;
			this.label4.Text = "Weight:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label3.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label3.Location = new System.Drawing.Point(3, 58);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(60, 29);
			this.label3.TabIndex = 2;
			this.label3.Text = "Height:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label2.Location = new System.Drawing.Point(3, 29);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(60, 29);
			this.label2.TabIndex = 1;
			this.label2.Text = "Gender:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label1.Location = new System.Drawing.Point(3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(60, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "Age:";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.testDevice.AutoSize = true;
			this.testDevice.Dock = System.Windows.Forms.DockStyle.Fill;
			this.testDevice.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.testDevice.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.testDevice.Location = new System.Drawing.Point(296, 87);
			this.testDevice.Name = "testDevice";
			this.testDevice.Size = new System.Drawing.Size(587, 31);
			this.testDevice.TabIndex = 259;
			this.testDevice.Text = "";
			this.testDevice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.testDevice.Visible = false;
			this.testQRSDuration.AutoSize = true;
			this.testQRSDuration.Dock = System.Windows.Forms.DockStyle.Fill;
			this.testQRSDuration.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.testQRSDuration.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.testQRSDuration.Location = new System.Drawing.Point(296, 0);
			this.testQRSDuration.Name = "testQRSDuration";
			this.testQRSDuration.Size = new System.Drawing.Size(587, 29);
			this.testQRSDuration.TabIndex = 258;
			this.testQRSDuration.Text = "";
			this.testQRSDuration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.patientWeight.AutoSize = true;
			this.patientWeight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientWeight.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.patientWeight.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.patientWeight.Location = new System.Drawing.Point(69, 87);
			this.patientWeight.Name = "patientWeight";
			this.patientWeight.Size = new System.Drawing.Size(114, 31);
			this.patientWeight.TabIndex = 254;
			this.patientWeight.Text = "";
			this.patientWeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.patientHeight.AutoSize = true;
			this.patientHeight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientHeight.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.patientHeight.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.patientHeight.Location = new System.Drawing.Point(69, 58);
			this.patientHeight.Name = "patientHeight";
			this.patientHeight.Size = new System.Drawing.Size(114, 29);
			this.patientHeight.TabIndex = 253;
			this.patientHeight.Text = "";
			this.patientHeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.patientGender.AutoSize = true;
			this.patientGender.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientGender.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.patientGender.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.patientGender.Location = new System.Drawing.Point(69, 29);
			this.patientGender.Name = "patientGender";
			this.patientGender.Size = new System.Drawing.Size(114, 29);
			this.patientGender.TabIndex = 252;
			this.patientGender.Text = "";
			this.patientGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.patientAge.AutoSize = true;
			this.patientAge.Dock = System.Windows.Forms.DockStyle.Fill;
			this.patientAge.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.patientAge.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.patientAge.Location = new System.Drawing.Point(69, 0);
			this.patientAge.Name = "patientAge";
			this.patientAge.Size = new System.Drawing.Size(114, 29);
			this.patientAge.TabIndex = 251;
			this.patientAge.Text = "";
			this.patientAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// ENS exam info labels. Same font / colours / docking as the block above, so the four
			// new rows read exactly like Age, Gender, Height and Weight.
			this.labelOutpatientNo.AutoSize = true;
			this.labelOutpatientNo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelOutpatientNo.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.labelOutpatientNo.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.labelOutpatientNo.Name = "labelOutpatientNo";
			this.labelOutpatientNo.TabIndex = 260;
			this.labelOutpatientNo.Text = "";
			this.labelOutpatientNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.outpatientNo.AutoSize = true;
			this.outpatientNo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.outpatientNo.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.outpatientNo.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.outpatientNo.Name = "outpatientNo";
			this.outpatientNo.TabIndex = 261;
			this.outpatientNo.Text = "";
			this.outpatientNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelInpatientNo.AutoSize = true;
			this.labelInpatientNo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelInpatientNo.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.labelInpatientNo.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.labelInpatientNo.Name = "labelInpatientNo";
			this.labelInpatientNo.TabIndex = 262;
			this.labelInpatientNo.Text = "";
			this.labelInpatientNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.inpatientNo.AutoSize = true;
			this.inpatientNo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.inpatientNo.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.inpatientNo.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.inpatientNo.Name = "inpatientNo";
			this.inpatientNo.TabIndex = 263;
			this.inpatientNo.Text = "";
			this.inpatientNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelHospitalName.AutoSize = true;
			this.labelHospitalName.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelHospitalName.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.labelHospitalName.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.labelHospitalName.Name = "labelHospitalName";
			this.labelHospitalName.TabIndex = 264;
			this.labelHospitalName.Text = "";
			this.labelHospitalName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.hospitalName.AutoSize = true;
			this.hospitalName.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hospitalName.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.hospitalName.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.hospitalName.Name = "hospitalName";
			this.hospitalName.TabIndex = 265;
			this.hospitalName.Text = "";
			this.hospitalName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelDepartment.AutoSize = true;
			this.labelDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
			this.labelDepartment.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.labelDepartment.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.labelDepartment.Name = "labelDepartment";
			this.labelDepartment.TabIndex = 266;
			this.labelDepartment.Text = "";
			this.labelDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.department.AutoSize = true;
			this.department.Dock = System.Windows.Forms.DockStyle.Fill;
			this.department.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.department.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.department.Name = "department";
			this.department.TabIndex = 267;
			this.department.Text = "";
			this.department.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.Controls.Add(this.tableLayoutPanel);
			base.Name = "TestPatientInfoControl";
			base.Size = new System.Drawing.Size(886, 118);
			this.tableLayoutPanel.ResumeLayout(false);
			this.tableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
