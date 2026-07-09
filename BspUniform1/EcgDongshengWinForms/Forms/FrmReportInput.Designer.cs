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
            this.btnMergeReportFiles = new System.Windows.Forms.Button();
            this.btnSelectReportFile = new System.Windows.Forms.Button();
            this.lblAutoMatchWarning = new System.Windows.Forms.Label();
            this.btnPreviewReportFile = new System.Windows.Forms.Button();
            this.btnAutoMatchReportFile = new System.Windows.Forms.Button();
            this.lblPositiveFlag = new System.Windows.Forms.Label();
            this.cboPositiveFlag = new System.Windows.Forms.ComboBox();
            this.lblReportId = new System.Windows.Forms.Label();
            this.txtReportId = new System.Windows.Forms.TextBox();
            this.spacerOk = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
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
            // labels and fields
            // 
            ConfigureLabel(this.lblPhysicalExamNo, "p0 体检流水号：");
            ConfigureTextBox(this.txtPhysicalExamNo, 0);
            this.txtPhysicalExamNo.Enabled = false;
            ConfigureLabel(this.lblApplyNo, "p1 项目唯一号：");
            ConfigureTextBox(this.txtApplyNo, 1);
            this.txtApplyNo.Enabled = false;
            ConfigureLabel(this.lblPatientName, "p3 姓名：");
            ConfigureTextBox(this.txtPatientName, 2);
            this.txtPatientName.Enabled = false;
            ConfigureLabel(this.lblGenderCode, "p4 性别：");
            ConfigureLabel(this.lblAge, "nl 年龄：");
            ConfigureTextBox(this.txtAge, 4);
            this.txtAge.Enabled = false;
            ConfigureLabel(this.lblBirthday, "p5 出生日期：");
            ConfigureLabel(this.lblBodyPart, "p6 检查部位：");
            ConfigureTextBox(this.txtBodyPart, 6);
            ConfigureLabel(this.lblExamItem, "p7 检查项目：");
            ConfigureTextBox(this.txtExamItem, 7);
            ConfigureLabel(this.lblExamTime, "p8 检查时间：");
            ConfigureLabel(this.lblReportDoctorName, "p9 报告医生：");
            ConfigureTextBox(this.txtReportDoctorName, 9);
            ConfigureLabel(this.lblExamDoctorName, "p10 检查医生：");
            ConfigureTextBox(this.txtExamDoctorName, 10);
            ConfigureLabel(this.lblExamDoctorCode, "jcysbm 检查医生编码：");
            ConfigureTextBox(this.txtExamDoctorCode, 11);
            ConfigureLabel(this.lblAuditDoctorName, "p11 审核医生：");
            ConfigureTextBox(this.txtAuditDoctorName, 12);
            ConfigureLabel(this.lblAuditDoctorCode, "shysbm 审核医生编码：");
            ConfigureTextBox(this.txtAuditDoctorCode, 13);
            ConfigureLabel(this.lblAuditTime, "p12 审核时间：");
            ConfigureLabel(this.lblDescription, "p14 检查描述：");
            ConfigureTextBox(this.txtDescription, 15, true);
            ConfigureLabel(this.lblConclusion, "p15 报告结论：");
            ConfigureTextBox(this.txtConclusion, 16, true);
            ConfigureLabel(this.lblReportUrl, "p16 报告文件：");
            ConfigureLabel(this.lblPositiveFlag, "p17 阴阳值：");
            ConfigureLabel(this.lblReportId, "pacsid 报告ID：");
            ConfigureTextBox(this.txtReportId, 19);
            // 
            // panelBirthday
            // 
            this.panelBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBirthday.Location = new System.Drawing.Point(163, 173);
            this.panelBirthday.Name = "panelBirthday";
            this.panelBirthday.Size = new System.Drawing.Size(474, 26);
            this.panelBirthday.TabIndex = 5;
            this.panelBirthday.Controls.Add(this.dtpBirthday);
            this.panelBirthday.Controls.Add(this.chkBirthdayNull);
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
            this.chkBirthdayNull.Location = new System.Drawing.Point(162, 3);
            this.chkBirthdayNull.Name = "chkBirthdayNull";
            this.chkBirthdayNull.Size = new System.Drawing.Size(74, 20);
            this.chkBirthdayNull.TabIndex = 6;
            this.chkBirthdayNull.Text = "空值";
            this.chkBirthdayNull.UseVisualStyleBackColor = true;
            this.chkBirthdayNull.CheckedChanged += new System.EventHandler(this.chkBirthdayNull_CheckedChanged);
            this.chkBirthdayNull.Enabled = false;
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
            this.cboGenderCode.Size = new System.Drawing.Size(474, 21);
            this.cboGenderCode.TabIndex = 3;
            // 
            // panelExamTime
            // 
            this.panelExamTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExamTime.Location = new System.Drawing.Point(163, 269);
            this.panelExamTime.Name = "panelExamTime";
            this.panelExamTime.Size = new System.Drawing.Size(474, 26);
            this.panelExamTime.TabIndex = 8;
            this.panelExamTime.Controls.Add(this.dtpExamTime);
            this.panelExamTime.Controls.Add(this.chkExamTimeNull);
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
            this.chkExamTimeNull.Location = new System.Drawing.Point(172, 3);
            this.chkExamTimeNull.Name = "chkExamTimeNull";
            this.chkExamTimeNull.Size = new System.Drawing.Size(74, 20);
            this.chkExamTimeNull.TabIndex = 9;
            this.chkExamTimeNull.Text = "空值";
            this.chkExamTimeNull.UseVisualStyleBackColor = true;
            this.chkExamTimeNull.CheckedChanged += new System.EventHandler(this.chkExamTimeNull_CheckedChanged);
            // 
            // dtpAuditTime
            // 
            this.dtpAuditTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpAuditTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpAuditTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAuditTime.Location = new System.Drawing.Point(163, 461);
            this.dtpAuditTime.Name = "dtpAuditTime";
            this.dtpAuditTime.Size = new System.Drawing.Size(474, 20);
            this.dtpAuditTime.TabIndex = 14;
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
            this.panelReportUrl.SetColumnSpan(this.txtReportUrl, 6);
            this.panelReportUrl.Size = new System.Drawing.Size(462, 63);
            this.panelReportUrl.TabIndex = 17;
            // 
            // grpReportUrl
            // 
            this.grpReportUrl.Controls.Add(this.panelReportUrl);
            this.grpReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReportUrl.Location = new System.Drawing.Point(163, 605);
            this.grpReportUrl.Name = "grpReportUrl";
            this.grpReportUrl.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpReportUrl.Size = new System.Drawing.Size(474, 82);
            this.grpReportUrl.TabIndex = 17;
            this.grpReportUrl.TabStop = false;
            // 
            // txtReportUrl
            // 
            this.txtReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportUrl.Location = new System.Drawing.Point(0, 3);
            this.txtReportUrl.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtReportUrl.Name = "txtReportUrl";
            this.txtReportUrl.Size = new System.Drawing.Size(462, 20);
            this.txtReportUrl.TabIndex = 17;
            this.txtReportUrl.TextChanged += new System.EventHandler(this.txtReportUrl_TextChanged);
            // 
            // btnMergeReportFiles
            // 
            this.btnMergeReportFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMergeReportFiles.Enabled = false;
            this.btnMergeReportFiles.Location = new System.Drawing.Point(339, 29);
            this.btnMergeReportFiles.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnMergeReportFiles.Name = "btnMergeReportFiles";
            this.btnMergeReportFiles.Size = new System.Drawing.Size(67, 26);
            this.btnMergeReportFiles.TabIndex = 18;
            this.btnMergeReportFiles.Text = "合并文件";
            this.btnMergeReportFiles.UseVisualStyleBackColor = true;
            this.btnMergeReportFiles.Click += new System.EventHandler(this.btnMergeReportFiles_Click);
            // 
            // btnSelectReportFile
            // 
            this.btnSelectReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectReportFile.Location = new System.Drawing.Point(261, 29);
            this.btnSelectReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnSelectReportFile.Name = "btnSelectReportFile";
            this.btnSelectReportFile.Size = new System.Drawing.Size(75, 26);
            this.btnSelectReportFile.TabIndex = 19;
            this.btnSelectReportFile.Text = "选择文件";
            this.btnSelectReportFile.UseVisualStyleBackColor = true;
            this.btnSelectReportFile.Click += new System.EventHandler(this.btnSelectReportFile_Click);
            // 
            // lblAutoMatchWarning
            // 
            this.lblAutoMatchWarning.AutoEllipsis = true;
            this.lblAutoMatchWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutoMatchWarning.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblAutoMatchWarning.Location = new System.Drawing.Point(145, 29);
            this.lblAutoMatchWarning.Name = "lblAutoMatchWarning";
            this.lblAutoMatchWarning.Size = new System.Drawing.Size(110, 26);
            this.lblAutoMatchWarning.TabIndex = 22;
            this.lblAutoMatchWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPreviewReportFile
            // 
            this.btnPreviewReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPreviewReportFile.Location = new System.Drawing.Point(409, 29);
            this.btnPreviewReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnPreviewReportFile.Name = "btnPreviewReportFile";
            this.btnPreviewReportFile.Size = new System.Drawing.Size(53, 26);
            this.btnPreviewReportFile.TabIndex = 20;
            this.btnPreviewReportFile.Text = "预览";
            this.btnPreviewReportFile.UseVisualStyleBackColor = true;
            this.btnPreviewReportFile.Click += new System.EventHandler(this.btnPreviewReportFile_Click);
            // 
            // btnAutoMatchReportFile
            // 
            this.btnAutoMatchReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAutoMatchReportFile.Location = new System.Drawing.Point(465, 29);
            this.btnAutoMatchReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnAutoMatchReportFile.Name = "btnAutoMatchReportFile";
            this.btnAutoMatchReportFile.Size = new System.Drawing.Size(67, 26);
            this.btnAutoMatchReportFile.TabIndex = 21;
            this.btnAutoMatchReportFile.Text = "自动匹配";
            this.btnAutoMatchReportFile.UseVisualStyleBackColor = true;
            this.btnAutoMatchReportFile.Click += new System.EventHandler(this.btnAutoMatchReportFile_Click);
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
            this.cboPositiveFlag.Location = new System.Drawing.Point(163, 693);
            this.cboPositiveFlag.Name = "cboPositiveFlag";
            this.cboPositiveFlag.Size = new System.Drawing.Size(474, 21);
            this.cboPositiveFlag.TabIndex = 18;
            // 
            // spacerOk
            // 
            this.spacerOk.Location = new System.Drawing.Point(13, 746);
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
            this.panelActions.Location = new System.Drawing.Point(163, 749);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(474, 36);
            this.panelActions.TabIndex = 20;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(276, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(78, 28);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(360, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(111, 28);
            this.btnOk.TabIndex = 20;
            this.btnOk.Text = "保存结果";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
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

        private static void ConfigureLabel(System.Windows.Forms.Label label, string text)
        {
            label.Dock = System.Windows.Forms.DockStyle.Fill;
            label.Text = text;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        }

        private static void ConfigureTextBox(System.Windows.Forms.TextBox textBox, int tabIndex, bool multiline = false)
        {
            textBox.Dock = System.Windows.Forms.DockStyle.Fill;
            textBox.Multiline = multiline;
            textBox.TabIndex = tabIndex;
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
