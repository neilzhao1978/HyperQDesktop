namespace EcgDongshengWinForms.Forms
{
    partial class FrmReportInput
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblPhysicalExamNo = new System.Windows.Forms.Label();
            this.txtPhysicalExamNo = new System.Windows.Forms.TextBox();
            this.lblApplyNo = new System.Windows.Forms.Label();
            this.txtApplyNo = new System.Windows.Forms.TextBox();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lblGenderCode = new System.Windows.Forms.Label();
            this.cboGenderCode = new System.Windows.Forms.ComboBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblBirthday = new System.Windows.Forms.Label();
            this.panelBirthday = new System.Windows.Forms.FlowLayoutPanel();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.chkBirthdayNull = new System.Windows.Forms.CheckBox();
            this.lblBodyPart = new System.Windows.Forms.Label();
            this.txtBodyPart = new System.Windows.Forms.TextBox();
            this.lblExamItem = new System.Windows.Forms.Label();
            this.txtExamItem = new System.Windows.Forms.TextBox();
            this.lblExamTime = new System.Windows.Forms.Label();
            this.panelExamTime = new System.Windows.Forms.FlowLayoutPanel();
            this.dtpExamTime = new System.Windows.Forms.DateTimePicker();
            this.chkExamTimeNull = new System.Windows.Forms.CheckBox();
            this.lblReportDoctorName = new System.Windows.Forms.Label();
            this.txtReportDoctorName = new System.Windows.Forms.TextBox();
            this.lblExamDoctorName = new System.Windows.Forms.Label();
            this.txtExamDoctorName = new System.Windows.Forms.TextBox();
            this.lblExamDoctorCode = new System.Windows.Forms.Label();
            this.txtExamDoctorCode = new System.Windows.Forms.TextBox();
            this.lblAuditDoctorName = new System.Windows.Forms.Label();
            this.txtAuditDoctorName = new System.Windows.Forms.TextBox();
            this.lblAuditDoctorCode = new System.Windows.Forms.Label();
            this.txtAuditDoctorCode = new System.Windows.Forms.TextBox();
            this.lblAuditTime = new System.Windows.Forms.Label();
            this.dtpAuditTime = new System.Windows.Forms.DateTimePicker();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblConclusion = new System.Windows.Forms.Label();
            this.txtConclusion = new System.Windows.Forms.TextBox();
            this.lblReportUrl = new System.Windows.Forms.Label();
            this.grpReportUrl = new System.Windows.Forms.GroupBox();
            this.panelReportUrl = new System.Windows.Forms.TableLayoutPanel();
            this.txtReportUrl = new System.Windows.Forms.TextBox();
            this.lblAutoMatchWarning = new System.Windows.Forms.Label();
            this.btnSelectReportFile = new System.Windows.Forms.Button();
            this.btnMergeReportFiles = new System.Windows.Forms.Button();
            this.btnPreviewReportFile = new System.Windows.Forms.Button();
            this.btnAutoMatchReportFile = new System.Windows.Forms.Button();
            this.lblPositiveFlag = new System.Windows.Forms.Label();
            this.cboPositiveFlag = new System.Windows.Forms.ComboBox();
            this.lblReportId = new System.Windows.Forms.Label();
            this.txtReportId = new System.Windows.Forms.TextBox();
            this.spacerOk = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelBirthday.SuspendLayout();
            this.panelExamTime.SuspendLayout();
            this.grpReportUrl.SuspendLayout();
            this.panelReportUrl.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.ColumnCount = 2;
            this.panelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.panelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelMain.Controls.Add(this.lblPhysicalExamNo, 0, 0);
            this.panelMain.Controls.Add(this.txtPhysicalExamNo, 1, 0);
            this.panelMain.Controls.Add(this.lblApplyNo, 0, 1);
            this.panelMain.Controls.Add(this.txtApplyNo, 1, 1);
            this.panelMain.Controls.Add(this.lblPatientName, 0, 2);
            this.panelMain.Controls.Add(this.txtPatientName, 1, 2);
            this.panelMain.Controls.Add(this.lblGenderCode, 0, 3);
            this.panelMain.Controls.Add(this.cboGenderCode, 1, 3);
            this.panelMain.Controls.Add(this.lblAge, 0, 4);
            this.panelMain.Controls.Add(this.txtAge, 1, 4);
            this.panelMain.Controls.Add(this.lblBirthday, 0, 5);
            this.panelMain.Controls.Add(this.panelBirthday, 1, 5);
            this.panelMain.Controls.Add(this.lblBodyPart, 0, 6);
            this.panelMain.Controls.Add(this.txtBodyPart, 1, 6);
            this.panelMain.Controls.Add(this.lblExamItem, 0, 7);
            this.panelMain.Controls.Add(this.txtExamItem, 1, 7);
            this.panelMain.Controls.Add(this.lblExamTime, 0, 8);
            this.panelMain.Controls.Add(this.panelExamTime, 1, 8);
            this.panelMain.Controls.Add(this.lblReportDoctorName, 0, 9);
            this.panelMain.Controls.Add(this.txtReportDoctorName, 1, 9);
            this.panelMain.Controls.Add(this.lblExamDoctorName, 0, 10);
            this.panelMain.Controls.Add(this.txtExamDoctorName, 1, 10);
            this.panelMain.Controls.Add(this.lblExamDoctorCode, 0, 11);
            this.panelMain.Controls.Add(this.txtExamDoctorCode, 1, 11);
            this.panelMain.Controls.Add(this.lblAuditDoctorName, 0, 12);
            this.panelMain.Controls.Add(this.txtAuditDoctorName, 1, 12);
            this.panelMain.Controls.Add(this.lblAuditDoctorCode, 0, 13);
            this.panelMain.Controls.Add(this.txtAuditDoctorCode, 1, 13);
            this.panelMain.Controls.Add(this.lblAuditTime, 0, 14);
            this.panelMain.Controls.Add(this.dtpAuditTime, 1, 14);
            this.panelMain.Controls.Add(this.lblDescription, 0, 15);
            this.panelMain.Controls.Add(this.txtDescription, 1, 15);
            this.panelMain.Controls.Add(this.lblConclusion, 0, 16);
            this.panelMain.Controls.Add(this.txtConclusion, 1, 16);
            this.panelMain.Controls.Add(this.lblReportUrl, 0, 17);
            this.panelMain.Controls.Add(this.grpReportUrl, 1, 17);
            this.panelMain.Controls.Add(this.lblPositiveFlag, 0, 18);
            this.panelMain.Controls.Add(this.cboPositiveFlag, 1, 18);
            this.panelMain.Controls.Add(this.lblReportId, 0, 19);
            this.panelMain.Controls.Add(this.txtReportId, 1, 19);
            this.panelMain.Controls.Add(this.spacerOk, 0, 20);
            this.panelMain.Controls.Add(this.panelActions, 1, 20);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(10);
            this.panelMain.RowCount = 21;
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.panelMain.Size = new System.Drawing.Size(760, 880);
            this.panelMain.TabIndex = 0;
            // 
            // lblPhysicalExamNo
            // 
            this.lblPhysicalExamNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhysicalExamNo.Location = new System.Drawing.Point(13, 10);
            this.lblPhysicalExamNo.Name = "lblPhysicalExamNo";
            this.lblPhysicalExamNo.Size = new System.Drawing.Size(144, 32);
            this.lblPhysicalExamNo.TabIndex = 0;
            this.lblPhysicalExamNo.Text = "p0 体检流水号：";
            this.lblPhysicalExamNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPhysicalExamNo
            // 
            this.txtPhysicalExamNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhysicalExamNo.Enabled = false;
            this.txtPhysicalExamNo.Location = new System.Drawing.Point(163, 13);
            this.txtPhysicalExamNo.Name = "txtPhysicalExamNo";
            this.txtPhysicalExamNo.Size = new System.Drawing.Size(584, 20);
            this.txtPhysicalExamNo.TabIndex = 0;
            // 
            // lblApplyNo
            // 
            this.lblApplyNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplyNo.Location = new System.Drawing.Point(13, 42);
            this.lblApplyNo.Name = "lblApplyNo";
            this.lblApplyNo.Size = new System.Drawing.Size(144, 32);
            this.lblApplyNo.TabIndex = 1;
            this.lblApplyNo.Text = "p1 项目唯一号：";
            this.lblApplyNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtApplyNo
            // 
            this.txtApplyNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApplyNo.Enabled = false;
            this.txtApplyNo.Location = new System.Drawing.Point(163, 45);
            this.txtApplyNo.Name = "txtApplyNo";
            this.txtApplyNo.Size = new System.Drawing.Size(584, 20);
            this.txtApplyNo.TabIndex = 1;
            // 
            // lblPatientName
            // 
            this.lblPatientName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPatientName.Location = new System.Drawing.Point(13, 74);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.Size = new System.Drawing.Size(144, 32);
            this.lblPatientName.TabIndex = 2;
            this.lblPatientName.Text = "p3 姓名：";
            this.lblPatientName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatientName
            // 
            this.txtPatientName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPatientName.Enabled = false;
            this.txtPatientName.Location = new System.Drawing.Point(163, 77);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(584, 20);
            this.txtPatientName.TabIndex = 2;
            // 
            // lblGenderCode
            // 
            this.lblGenderCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGenderCode.Location = new System.Drawing.Point(13, 106);
            this.lblGenderCode.Name = "lblGenderCode";
            this.lblGenderCode.Size = new System.Drawing.Size(144, 32);
            this.lblGenderCode.TabIndex = 3;
            this.lblGenderCode.Text = "p4 性别：";
            this.lblGenderCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboGenderCode
            // 
            this.cboGenderCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboGenderCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGenderCode.Enabled = false;
            this.cboGenderCode.FormattingEnabled = true;
            this.cboGenderCode.Items.AddRange(new object[] {
            "1 - 男",
            "2 - 女"});
            this.cboGenderCode.Location = new System.Drawing.Point(163, 109);
            this.cboGenderCode.Name = "cboGenderCode";
            this.cboGenderCode.Size = new System.Drawing.Size(584, 21);
            this.cboGenderCode.TabIndex = 3;
            // 
            // lblAge
            // 
            this.lblAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAge.Location = new System.Drawing.Point(13, 138);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(144, 32);
            this.lblAge.TabIndex = 4;
            this.lblAge.Text = "nl 年龄：";
            this.lblAge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAge
            // 
            this.txtAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAge.Enabled = false;
            this.txtAge.Location = new System.Drawing.Point(163, 141);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(584, 20);
            this.txtAge.TabIndex = 4;
            // 
            // lblBirthday
            // 
            this.lblBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBirthday.Location = new System.Drawing.Point(13, 170);
            this.lblBirthday.Name = "lblBirthday";
            this.lblBirthday.Size = new System.Drawing.Size(144, 32);
            this.lblBirthday.TabIndex = 5;
            this.lblBirthday.Text = "p5 出生日期：";
            this.lblBirthday.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelBirthday
            // 
            this.panelBirthday.Controls.Add(this.dtpBirthday);
            this.panelBirthday.Controls.Add(this.chkBirthdayNull);
            this.panelBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBirthday.Location = new System.Drawing.Point(163, 173);
            this.panelBirthday.Name = "panelBirthday";
            this.panelBirthday.Size = new System.Drawing.Size(584, 26);
            this.panelBirthday.TabIndex = 5;
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.CustomFormat = "yyyy年MM月dd日";
            this.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthday.Location = new System.Drawing.Point(0, 3);
            this.dtpBirthday.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(150, 20);
            this.dtpBirthday.TabIndex = 5;
            // 
            // chkBirthdayNull
            // 
            this.chkBirthdayNull.Enabled = false;
            this.chkBirthdayNull.Location = new System.Drawing.Point(165, 3);
            this.chkBirthdayNull.Name = "chkBirthdayNull";
            this.chkBirthdayNull.Size = new System.Drawing.Size(74, 20);
            this.chkBirthdayNull.TabIndex = 6;
            this.chkBirthdayNull.Text = "空值";
            this.chkBirthdayNull.UseVisualStyleBackColor = true;
            this.chkBirthdayNull.CheckedChanged += new System.EventHandler(this.chkBirthdayNull_CheckedChanged);
            // 
            // lblBodyPart
            // 
            this.lblBodyPart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBodyPart.Location = new System.Drawing.Point(13, 202);
            this.lblBodyPart.Name = "lblBodyPart";
            this.lblBodyPart.Size = new System.Drawing.Size(144, 32);
            this.lblBodyPart.TabIndex = 6;
            this.lblBodyPart.Text = "p6 检查部位：";
            this.lblBodyPart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtBodyPart
            // 
            this.txtBodyPart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBodyPart.Location = new System.Drawing.Point(163, 205);
            this.txtBodyPart.Name = "txtBodyPart";
            this.txtBodyPart.Size = new System.Drawing.Size(584, 20);
            this.txtBodyPart.TabIndex = 6;
            // 
            // lblExamItem
            // 
            this.lblExamItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamItem.Location = new System.Drawing.Point(13, 234);
            this.lblExamItem.Name = "lblExamItem";
            this.lblExamItem.Size = new System.Drawing.Size(144, 32);
            this.lblExamItem.TabIndex = 7;
            this.lblExamItem.Text = "p7 检查项目：";
            this.lblExamItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtExamItem
            // 
            this.txtExamItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamItem.Location = new System.Drawing.Point(163, 237);
            this.txtExamItem.Name = "txtExamItem";
            this.txtExamItem.Size = new System.Drawing.Size(584, 20);
            this.txtExamItem.TabIndex = 7;
            // 
            // lblExamTime
            // 
            this.lblExamTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamTime.Location = new System.Drawing.Point(13, 266);
            this.lblExamTime.Name = "lblExamTime";
            this.lblExamTime.Size = new System.Drawing.Size(144, 32);
            this.lblExamTime.TabIndex = 8;
            this.lblExamTime.Text = "p8 检查时间：";
            this.lblExamTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelExamTime
            // 
            this.panelExamTime.Controls.Add(this.dtpExamTime);
            this.panelExamTime.Controls.Add(this.chkExamTimeNull);
            this.panelExamTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExamTime.Location = new System.Drawing.Point(163, 269);
            this.panelExamTime.Name = "panelExamTime";
            this.panelExamTime.Size = new System.Drawing.Size(584, 26);
            this.panelExamTime.TabIndex = 8;
            // 
            // dtpExamTime
            // 
            this.dtpExamTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpExamTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExamTime.Location = new System.Drawing.Point(0, 3);
            this.dtpExamTime.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.dtpExamTime.Name = "dtpExamTime";
            this.dtpExamTime.Size = new System.Drawing.Size(160, 20);
            this.dtpExamTime.TabIndex = 8;
            // 
            // chkExamTimeNull
            // 
            this.chkExamTimeNull.Location = new System.Drawing.Point(175, 3);
            this.chkExamTimeNull.Name = "chkExamTimeNull";
            this.chkExamTimeNull.Size = new System.Drawing.Size(74, 20);
            this.chkExamTimeNull.TabIndex = 9;
            this.chkExamTimeNull.Text = "空值";
            this.chkExamTimeNull.UseVisualStyleBackColor = true;
            this.chkExamTimeNull.CheckedChanged += new System.EventHandler(this.chkExamTimeNull_CheckedChanged);
            // 
            // lblReportDoctorName
            // 
            this.lblReportDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportDoctorName.Location = new System.Drawing.Point(13, 298);
            this.lblReportDoctorName.Name = "lblReportDoctorName";
            this.lblReportDoctorName.Size = new System.Drawing.Size(144, 32);
            this.lblReportDoctorName.TabIndex = 9;
            this.lblReportDoctorName.Text = "p9 报告医生：";
            this.lblReportDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtReportDoctorName
            // 
            this.txtReportDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportDoctorName.Location = new System.Drawing.Point(163, 301);
            this.txtReportDoctorName.Name = "txtReportDoctorName";
            this.txtReportDoctorName.Size = new System.Drawing.Size(584, 20);
            this.txtReportDoctorName.TabIndex = 9;
            // 
            // lblExamDoctorName
            // 
            this.lblExamDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamDoctorName.Location = new System.Drawing.Point(13, 330);
            this.lblExamDoctorName.Name = "lblExamDoctorName";
            this.lblExamDoctorName.Size = new System.Drawing.Size(144, 32);
            this.lblExamDoctorName.TabIndex = 10;
            this.lblExamDoctorName.Text = "p10 检查医生：";
            this.lblExamDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtExamDoctorName
            // 
            this.txtExamDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDoctorName.Location = new System.Drawing.Point(163, 333);
            this.txtExamDoctorName.Name = "txtExamDoctorName";
            this.txtExamDoctorName.Size = new System.Drawing.Size(584, 20);
            this.txtExamDoctorName.TabIndex = 10;
            // 
            // lblExamDoctorCode
            // 
            this.lblExamDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamDoctorCode.Location = new System.Drawing.Point(13, 362);
            this.lblExamDoctorCode.Name = "lblExamDoctorCode";
            this.lblExamDoctorCode.Size = new System.Drawing.Size(144, 32);
            this.lblExamDoctorCode.TabIndex = 11;
            this.lblExamDoctorCode.Text = "jcysbm 检查医生编码：";
            this.lblExamDoctorCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtExamDoctorCode
            // 
            this.txtExamDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDoctorCode.Location = new System.Drawing.Point(163, 365);
            this.txtExamDoctorCode.Name = "txtExamDoctorCode";
            this.txtExamDoctorCode.Size = new System.Drawing.Size(584, 20);
            this.txtExamDoctorCode.TabIndex = 11;
            // 
            // lblAuditDoctorName
            // 
            this.lblAuditDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditDoctorName.Location = new System.Drawing.Point(13, 394);
            this.lblAuditDoctorName.Name = "lblAuditDoctorName";
            this.lblAuditDoctorName.Size = new System.Drawing.Size(144, 32);
            this.lblAuditDoctorName.TabIndex = 12;
            this.lblAuditDoctorName.Text = "p11 审核医生：";
            this.lblAuditDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAuditDoctorName
            // 
            this.txtAuditDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuditDoctorName.Location = new System.Drawing.Point(163, 397);
            this.txtAuditDoctorName.Name = "txtAuditDoctorName";
            this.txtAuditDoctorName.Size = new System.Drawing.Size(584, 20);
            this.txtAuditDoctorName.TabIndex = 12;
            // 
            // lblAuditDoctorCode
            // 
            this.lblAuditDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditDoctorCode.Location = new System.Drawing.Point(13, 426);
            this.lblAuditDoctorCode.Name = "lblAuditDoctorCode";
            this.lblAuditDoctorCode.Size = new System.Drawing.Size(144, 32);
            this.lblAuditDoctorCode.TabIndex = 13;
            this.lblAuditDoctorCode.Text = "shysbm 审核医生编码：";
            this.lblAuditDoctorCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAuditDoctorCode
            // 
            this.txtAuditDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuditDoctorCode.Location = new System.Drawing.Point(163, 429);
            this.txtAuditDoctorCode.Name = "txtAuditDoctorCode";
            this.txtAuditDoctorCode.Size = new System.Drawing.Size(584, 20);
            this.txtAuditDoctorCode.TabIndex = 13;
            // 
            // lblAuditTime
            // 
            this.lblAuditTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditTime.Location = new System.Drawing.Point(13, 458);
            this.lblAuditTime.Name = "lblAuditTime";
            this.lblAuditTime.Size = new System.Drawing.Size(144, 32);
            this.lblAuditTime.TabIndex = 14;
            this.lblAuditTime.Text = "p12 审核时间：";
            this.lblAuditTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpAuditTime
            // 
            this.dtpAuditTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpAuditTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpAuditTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAuditTime.Location = new System.Drawing.Point(163, 461);
            this.dtpAuditTime.Name = "dtpAuditTime";
            this.dtpAuditTime.Size = new System.Drawing.Size(584, 20);
            this.dtpAuditTime.TabIndex = 14;
            // 
            // lblDescription
            // 
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescription.Location = new System.Drawing.Point(13, 490);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(144, 72);
            this.lblDescription.TabIndex = 15;
            this.lblDescription.Text = "p14 检查描述：";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDescription
            // 
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.Location = new System.Drawing.Point(163, 493);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(584, 66);
            this.txtDescription.TabIndex = 15;
            // 
            // lblConclusion
            // 
            this.lblConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConclusion.Location = new System.Drawing.Point(13, 562);
            this.lblConclusion.Name = "lblConclusion";
            this.lblConclusion.Size = new System.Drawing.Size(144, 72);
            this.lblConclusion.TabIndex = 16;
            this.lblConclusion.Text = "p15 报告结论：";
            this.lblConclusion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtConclusion
            // 
            this.txtConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConclusion.Location = new System.Drawing.Point(163, 565);
            this.txtConclusion.Multiline = true;
            this.txtConclusion.Name = "txtConclusion";
            this.txtConclusion.Size = new System.Drawing.Size(584, 66);
            this.txtConclusion.TabIndex = 16;
            // 
            // lblReportUrl
            // 
            this.lblReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportUrl.Location = new System.Drawing.Point(13, 634);
            this.lblReportUrl.Name = "lblReportUrl";
            this.lblReportUrl.Size = new System.Drawing.Size(144, 88);
            this.lblReportUrl.TabIndex = 17;
            this.lblReportUrl.Text = "p16 报告文件：";
            this.lblReportUrl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpReportUrl
            // 
            this.grpReportUrl.Controls.Add(this.panelReportUrl);
            this.grpReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReportUrl.Location = new System.Drawing.Point(163, 637);
            this.grpReportUrl.Name = "grpReportUrl";
            this.grpReportUrl.Padding = new System.Windows.Forms.Padding(6);
            this.grpReportUrl.Size = new System.Drawing.Size(584, 82);
            this.grpReportUrl.TabIndex = 17;
            this.grpReportUrl.TabStop = false;
            // 
            // panelReportUrl
            // 
            this.panelReportUrl.ColumnCount = 6;
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.panelReportUrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.panelReportUrl.Controls.Add(this.txtReportUrl, 0, 0);
            this.panelReportUrl.Controls.Add(this.lblAutoMatchWarning, 1, 1);
            this.panelReportUrl.Controls.Add(this.btnSelectReportFile, 2, 1);
            this.panelReportUrl.Controls.Add(this.btnMergeReportFiles, 3, 1);
            this.panelReportUrl.Controls.Add(this.btnPreviewReportFile, 4, 1);
            this.panelReportUrl.Controls.Add(this.btnAutoMatchReportFile, 5, 1);
            this.panelReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReportUrl.Location = new System.Drawing.Point(6, 19);
            this.panelReportUrl.Name = "panelReportUrl";
            this.panelReportUrl.RowCount = 2;
            this.panelReportUrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.panelReportUrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.panelReportUrl.Size = new System.Drawing.Size(572, 57);
            this.panelReportUrl.TabIndex = 17;
            // 
            // txtReportUrl
            // 
            this.panelReportUrl.SetColumnSpan(this.txtReportUrl, 6);
            this.txtReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportUrl.Location = new System.Drawing.Point(0, 3);
            this.txtReportUrl.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtReportUrl.Name = "txtReportUrl";
            this.txtReportUrl.Size = new System.Drawing.Size(572, 20);
            this.txtReportUrl.TabIndex = 17;
            this.txtReportUrl.TextChanged += new System.EventHandler(this.txtReportUrl_TextChanged);
            // 
            // lblAutoMatchWarning
            // 
            this.lblAutoMatchWarning.AutoEllipsis = true;
            this.lblAutoMatchWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutoMatchWarning.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblAutoMatchWarning.Location = new System.Drawing.Point(185, 29);
            this.lblAutoMatchWarning.Name = "lblAutoMatchWarning";
            this.lblAutoMatchWarning.Size = new System.Drawing.Size(110, 28);
            this.lblAutoMatchWarning.TabIndex = 22;
            this.lblAutoMatchWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSelectReportFile
            // 
            this.btnSelectReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectReportFile.Location = new System.Drawing.Point(301, 29);
            this.btnSelectReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnSelectReportFile.Name = "btnSelectReportFile";
            this.btnSelectReportFile.Size = new System.Drawing.Size(75, 28);
            this.btnSelectReportFile.TabIndex = 19;
            this.btnSelectReportFile.Text = "选择文件";
            this.btnSelectReportFile.UseVisualStyleBackColor = true;
            this.btnSelectReportFile.Click += new System.EventHandler(this.btnSelectReportFile_Click);
            // 
            // btnMergeReportFiles
            // 
            this.btnMergeReportFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMergeReportFiles.Enabled = false;
            this.btnMergeReportFiles.Location = new System.Drawing.Point(379, 29);
            this.btnMergeReportFiles.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnMergeReportFiles.Name = "btnMergeReportFiles";
            this.btnMergeReportFiles.Size = new System.Drawing.Size(67, 28);
            this.btnMergeReportFiles.TabIndex = 18;
            this.btnMergeReportFiles.Text = "合并文件";
            this.btnMergeReportFiles.UseVisualStyleBackColor = true;
            this.btnMergeReportFiles.Click += new System.EventHandler(this.btnMergeReportFiles_Click);
            // 
            // btnPreviewReportFile
            // 
            this.btnPreviewReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPreviewReportFile.Location = new System.Drawing.Point(449, 29);
            this.btnPreviewReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnPreviewReportFile.Name = "btnPreviewReportFile";
            this.btnPreviewReportFile.Size = new System.Drawing.Size(53, 28);
            this.btnPreviewReportFile.TabIndex = 20;
            this.btnPreviewReportFile.Text = "预览";
            this.btnPreviewReportFile.UseVisualStyleBackColor = true;
            this.btnPreviewReportFile.Click += new System.EventHandler(this.btnPreviewReportFile_Click);
            // 
            // btnAutoMatchReportFile
            // 
            this.btnAutoMatchReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAutoMatchReportFile.Location = new System.Drawing.Point(505, 29);
            this.btnAutoMatchReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnAutoMatchReportFile.Name = "btnAutoMatchReportFile";
            this.btnAutoMatchReportFile.Size = new System.Drawing.Size(67, 28);
            this.btnAutoMatchReportFile.TabIndex = 21;
            this.btnAutoMatchReportFile.Text = "自动匹配";
            this.btnAutoMatchReportFile.UseVisualStyleBackColor = true;
            this.btnAutoMatchReportFile.Click += new System.EventHandler(this.btnAutoMatchReportFile_Click);
            // 
            // lblPositiveFlag
            // 
            this.lblPositiveFlag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPositiveFlag.Location = new System.Drawing.Point(13, 722);
            this.lblPositiveFlag.Name = "lblPositiveFlag";
            this.lblPositiveFlag.Size = new System.Drawing.Size(144, 32);
            this.lblPositiveFlag.TabIndex = 18;
            this.lblPositiveFlag.Text = "p17 阴阳值：";
            this.lblPositiveFlag.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboPositiveFlag
            // 
            this.cboPositiveFlag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPositiveFlag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPositiveFlag.FormattingEnabled = true;
            this.cboPositiveFlag.Items.AddRange(new object[] {
            "0 - 阴性",
            "1 - 阳性",
            "2 - 重大阳性/危急值"});
            this.cboPositiveFlag.Location = new System.Drawing.Point(163, 725);
            this.cboPositiveFlag.Name = "cboPositiveFlag";
            this.cboPositiveFlag.Size = new System.Drawing.Size(584, 21);
            this.cboPositiveFlag.TabIndex = 18;
            // 
            // lblReportId
            // 
            this.lblReportId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportId.Location = new System.Drawing.Point(13, 754);
            this.lblReportId.Name = "lblReportId";
            this.lblReportId.Size = new System.Drawing.Size(144, 32);
            this.lblReportId.TabIndex = 19;
            this.lblReportId.Text = "pacsid 报告ID：";
            this.lblReportId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtReportId
            // 
            this.txtReportId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportId.Location = new System.Drawing.Point(163, 757);
            this.txtReportId.Name = "txtReportId";
            this.txtReportId.Size = new System.Drawing.Size(584, 20);
            this.txtReportId.TabIndex = 19;
            // 
            // spacerOk
            // 
            this.spacerOk.Location = new System.Drawing.Point(13, 786);
            this.spacerOk.Name = "spacerOk";
            this.spacerOk.Size = new System.Drawing.Size(144, 20);
            this.spacerOk.TabIndex = 20;
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnOk);
            this.panelActions.Controls.Add(this.btnClose);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelActions.Location = new System.Drawing.Point(163, 789);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(584, 78);
            this.panelActions.TabIndex = 20;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(470, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(111, 28);
            this.btnOk.TabIndex = 20;
            this.btnOk.Text = "保存结果";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(386, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(78, 28);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmReportInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 880);
            this.Controls.Add(this.panelMain);
            this.Name = "FrmReportInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "填写 view_pacsresult 数据";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelBirthday.ResumeLayout(false);
            this.panelExamTime.ResumeLayout(false);
            this.grpReportUrl.ResumeLayout(false);
            this.panelReportUrl.ResumeLayout(false);
            this.panelReportUrl.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel panelMain;
        private System.Windows.Forms.Label lblPhysicalExamNo;
        private System.Windows.Forms.TextBox txtPhysicalExamNo;
        private System.Windows.Forms.Label lblApplyNo;
        private System.Windows.Forms.TextBox txtApplyNo;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label lblGenderCode;
        private System.Windows.Forms.ComboBox cboGenderCode;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblBirthday;
        private System.Windows.Forms.FlowLayoutPanel panelBirthday;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.CheckBox chkBirthdayNull;
        private System.Windows.Forms.Label lblBodyPart;
        private System.Windows.Forms.TextBox txtBodyPart;
        private System.Windows.Forms.Label lblExamItem;
        private System.Windows.Forms.TextBox txtExamItem;
        private System.Windows.Forms.Label lblExamTime;
        private System.Windows.Forms.FlowLayoutPanel panelExamTime;
        private System.Windows.Forms.DateTimePicker dtpExamTime;
        private System.Windows.Forms.CheckBox chkExamTimeNull;
        private System.Windows.Forms.Label lblReportDoctorName;
        private System.Windows.Forms.TextBox txtReportDoctorName;
        private System.Windows.Forms.Label lblExamDoctorName;
        private System.Windows.Forms.TextBox txtExamDoctorName;
        private System.Windows.Forms.Label lblExamDoctorCode;
        private System.Windows.Forms.TextBox txtExamDoctorCode;
        private System.Windows.Forms.Label lblAuditDoctorName;
        private System.Windows.Forms.TextBox txtAuditDoctorName;
        private System.Windows.Forms.Label lblAuditDoctorCode;
        private System.Windows.Forms.TextBox txtAuditDoctorCode;
        private System.Windows.Forms.Label lblAuditTime;
        private System.Windows.Forms.DateTimePicker dtpAuditTime;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblConclusion;
        private System.Windows.Forms.TextBox txtConclusion;
        private System.Windows.Forms.Label lblReportUrl;
        private System.Windows.Forms.GroupBox grpReportUrl;
        private System.Windows.Forms.TableLayoutPanel panelReportUrl;
        private System.Windows.Forms.TextBox txtReportUrl;
        private System.Windows.Forms.Button btnMergeReportFiles;
        private System.Windows.Forms.Button btnSelectReportFile;
        private System.Windows.Forms.Label lblAutoMatchWarning;
        private System.Windows.Forms.Button btnPreviewReportFile;
        private System.Windows.Forms.Button btnAutoMatchReportFile;
        private System.Windows.Forms.Label lblPositiveFlag;
        private System.Windows.Forms.ComboBox cboPositiveFlag;
        private System.Windows.Forms.Label lblReportId;
        private System.Windows.Forms.TextBox txtReportId;
        private System.Windows.Forms.Label spacerOk;
        private System.Windows.Forms.FlowLayoutPanel panelActions;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOk;
    }
}
