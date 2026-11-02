namespace ZoeHisConnector.Forms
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

        #region Windows Form Designer generated code

        /// <summary>
        /// 只创建控件和设置基本属性（设计器可解析）。
        /// 行布局在 FrmReportInput.BuildLayout() 里完成，设计器打开时看到的是空页签，属正常。
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPatient = new System.Windows.Forms.TabPage();
            this.panelPatient = new System.Windows.Forms.TableLayoutPanel();
            this.tabExam = new System.Windows.Forms.TabPage();
            this.panelExam = new System.Windows.Forms.TableLayoutPanel();
            this.tabResult = new System.Windows.Forms.TabPage();
            this.panelResult = new System.Windows.Forms.TableLayoutPanel();
            this.panelActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtPatientId = new System.Windows.Forms.TextBox();
            this.txtVisitNo = new System.Windows.Forms.TextBox();
            this.cboVisitType = new System.Windows.Forms.ComboBox();
            this.cboEmergencyFlag = new System.Windows.Forms.ComboBox();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.cboPatientSex = new System.Windows.Forms.ComboBox();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.chkBirthdayNull = new System.Windows.Forms.CheckBox();
            this.txtPatientAge = new System.Windows.Forms.TextBox();
            this.txtBedNo = new System.Windows.Forms.TextBox();
            this.txtDiagnoseCode = new System.Windows.Forms.TextBox();
            this.txtDiagnoseName = new System.Windows.Forms.TextBox();
            this.txtMedicalHistory = new System.Windows.Forms.TextBox();
            this.txtApplyNos = new System.Windows.Forms.TextBox();
            this.txtApplyOperator = new System.Windows.Forms.TextBox();
            this.txtApplyDeptCode = new System.Windows.Forms.TextBox();
            this.txtApplyDeptName = new System.Windows.Forms.TextBox();
            this.dtpApplyTime = new System.Windows.Forms.DateTimePicker();
            this.chkApplyTimeNull = new System.Windows.Forms.CheckBox();
            this.txtReportNo = new System.Windows.Forms.TextBox();
            this.txtReportTitle = new System.Windows.Forms.TextBox();
            this.txtSubjectClass = new System.Windows.Forms.TextBox();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtExamMethod = new System.Windows.Forms.TextBox();
            this.txtExamPart = new System.Windows.Forms.TextBox();
            this.txtExamPartDesc = new System.Windows.Forms.TextBox();
            this.txtExamPurpose = new System.Windows.Forms.TextBox();
            this.txtExamDevice = new System.Windows.Forms.TextBox();
            this.txtExamDeviceName = new System.Windows.Forms.TextBox();
            this.dtpRegisterTime = new System.Windows.Forms.DateTimePicker();
            this.chkRegisterTimeNull = new System.Windows.Forms.CheckBox();
            this.txtRegisterOperator = new System.Windows.Forms.TextBox();
            this.dtpExamTime = new System.Windows.Forms.DateTimePicker();
            this.chkExamTimeNull = new System.Windows.Forms.CheckBox();
            this.txtExamDept = new System.Windows.Forms.TextBox();
            this.txtExamOperator = new System.Windows.Forms.TextBox();
            this.dtpReportTime = new System.Windows.Forms.DateTimePicker();
            this.chkReportTimeNull = new System.Windows.Forms.CheckBox();
            this.txtReportOperator = new System.Windows.Forms.TextBox();
            this.dtpAuditTime = new System.Windows.Forms.DateTimePicker();
            this.chkAuditTimeNull = new System.Windows.Forms.CheckBox();
            this.txtAuditOperator = new System.Windows.Forms.TextBox();
            this.dtpPrintTime = new System.Windows.Forms.DateTimePicker();
            this.chkPrintTimeNull = new System.Windows.Forms.CheckBox();
            this.txtPrintOperator = new System.Windows.Forms.TextBox();
            this.txtVisitStateDesc = new System.Windows.Forms.TextBox();
            this.txtExamImgDesc = new System.Windows.Forms.TextBox();
            this.txtExamResult = new System.Windows.Forms.TextBox();
            this.cboAbnormalFlag = new System.Windows.Forms.ComboBox();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.grpReportUrl = new System.Windows.Forms.GroupBox();
            this.panelReportUrl = new System.Windows.Forms.TableLayoutPanel();
            this.txtReportUrl = new System.Windows.Forms.TextBox();
            this.lblAutoMatchWarning = new System.Windows.Forms.Label();
            this.btnSelectReportFile = new System.Windows.Forms.Button();
            this.btnMergeReportFiles = new System.Windows.Forms.Button();
            this.btnPreviewReportFile = new System.Windows.Forms.Button();
            this.btnAutoMatchReportFile = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPatient.SuspendLayout();
            this.tabExam.SuspendLayout();
            this.tabResult.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.grpReportUrl.SuspendLayout();
            this.panelReportUrl.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPatient);
            this.tabControl.Controls.Add(this.tabExam);
            this.tabControl.Controls.Add(this.tabResult);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(820, 719);
            this.tabControl.TabIndex = 0;
            // 
            // tabPatient
            // 
            this.tabPatient.Controls.Add(this.panelPatient);
            this.tabPatient.Location = new System.Drawing.Point(4, 22);
            this.tabPatient.Name = "tabPatient";
            this.tabPatient.Padding = new System.Windows.Forms.Padding(6);
            this.tabPatient.Size = new System.Drawing.Size(812, 693);
            this.tabPatient.TabIndex = 0;
            this.tabPatient.Text = "患者与申请";
            this.tabPatient.UseVisualStyleBackColor = true;
            // 
            // panelPatient
            // 
            this.panelPatient.AutoScroll = true;
            this.panelPatient.ColumnCount = 2;
            this.panelPatient.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.panelPatient.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelPatient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPatient.Location = new System.Drawing.Point(6, 6);
            this.panelPatient.Name = "panelPatient";
            this.panelPatient.Padding = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.panelPatient.RowCount = 1;
            this.panelPatient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 610F));
            this.panelPatient.Size = new System.Drawing.Size(800, 681);
            this.panelPatient.TabIndex = 0;
            // 
            // tabExam
            // 
            this.tabExam.Controls.Add(this.panelExam);
            this.tabExam.Location = new System.Drawing.Point(4, 22);
            this.tabExam.Name = "tabExam";
            this.tabExam.Padding = new System.Windows.Forms.Padding(6);
            this.tabExam.Size = new System.Drawing.Size(812, 693);
            this.tabExam.TabIndex = 1;
            this.tabExam.Text = "检查与报告";
            this.tabExam.UseVisualStyleBackColor = true;
            // 
            // panelExam
            // 
            this.panelExam.AutoScroll = true;
            this.panelExam.ColumnCount = 2;
            this.panelExam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.panelExam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelExam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExam.Location = new System.Drawing.Point(6, 6);
            this.panelExam.Name = "panelExam";
            this.panelExam.Padding = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.panelExam.RowCount = 1;
            this.panelExam.Size = new System.Drawing.Size(800, 681);
            this.panelExam.TabIndex = 0;
            // 
            // tabResult
            // 
            this.tabResult.Controls.Add(this.panelResult);
            this.tabResult.Location = new System.Drawing.Point(4, 22);
            this.tabResult.Name = "tabResult";
            this.tabResult.Padding = new System.Windows.Forms.Padding(6);
            this.tabResult.Size = new System.Drawing.Size(812, 693);
            this.tabResult.TabIndex = 2;
            this.tabResult.Text = "结果与报告文件";
            this.tabResult.UseVisualStyleBackColor = true;
            // 
            // panelResult
            // 
            this.panelResult.AutoScroll = true;
            this.panelResult.ColumnCount = 2;
            this.panelResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.panelResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResult.Location = new System.Drawing.Point(6, 6);
            this.panelResult.Name = "panelResult";
            this.panelResult.Padding = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.panelResult.RowCount = 1;
            this.panelResult.Size = new System.Drawing.Size(800, 681);
            this.panelResult.TabIndex = 0;
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnOk);
            this.panelActions.Controls.Add(this.btnClose);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelActions.Location = new System.Drawing.Point(0, 719);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.panelActions.Size = new System.Drawing.Size(820, 44);
            this.panelActions.TabIndex = 1;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(690, 9);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(111, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "发送报告";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(606, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(78, 28);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtPatientId
            // 
            this.txtPatientId.Location = new System.Drawing.Point(0, 0);
            this.txtPatientId.Name = "txtPatientId";
            this.txtPatientId.Size = new System.Drawing.Size(100, 20);
            this.txtPatientId.TabIndex = 0;
            // 
            // txtVisitNo
            // 
            this.txtVisitNo.Location = new System.Drawing.Point(0, 0);
            this.txtVisitNo.Name = "txtVisitNo";
            this.txtVisitNo.Size = new System.Drawing.Size(100, 20);
            this.txtVisitNo.TabIndex = 0;
            // 
            // cboVisitType
            // 
            this.cboVisitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVisitType.Items.AddRange(new object[] {
            "1 - 门诊",
            "2 - 住院",
            "3 - 体检"});
            this.cboVisitType.Location = new System.Drawing.Point(0, 0);
            this.cboVisitType.Name = "cboVisitType";
            this.cboVisitType.Size = new System.Drawing.Size(121, 21);
            this.cboVisitType.TabIndex = 0;
            // 
            // cboEmergencyFlag
            // 
            this.cboEmergencyFlag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmergencyFlag.Items.AddRange(new object[] {
            "0 - 普通",
            "1 - 急诊"});
            this.cboEmergencyFlag.Location = new System.Drawing.Point(0, 0);
            this.cboEmergencyFlag.Name = "cboEmergencyFlag";
            this.cboEmergencyFlag.Size = new System.Drawing.Size(121, 21);
            this.cboEmergencyFlag.TabIndex = 0;
            // 
            // txtPatientName
            // 
            this.txtPatientName.Location = new System.Drawing.Point(0, 0);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(100, 20);
            this.txtPatientName.TabIndex = 0;
            // 
            // cboPatientSex
            // 
            this.cboPatientSex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPatientSex.Items.AddRange(new object[] {
            "0 - 男",
            "1 - 女",
            "8 - 未定",
            "9 - 未知"});
            this.cboPatientSex.Location = new System.Drawing.Point(0, 0);
            this.cboPatientSex.Name = "cboPatientSex";
            this.cboPatientSex.Size = new System.Drawing.Size(121, 21);
            this.cboPatientSex.TabIndex = 0;
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.CustomFormat = "yyyy-MM-dd";
            this.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthday.Location = new System.Drawing.Point(0, 0);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(200, 20);
            this.dtpBirthday.TabIndex = 0;
            // 
            // chkBirthdayNull
            // 
            this.chkBirthdayNull.AutoSize = true;
            this.chkBirthdayNull.Location = new System.Drawing.Point(0, 0);
            this.chkBirthdayNull.Name = "chkBirthdayNull";
            this.chkBirthdayNull.Size = new System.Drawing.Size(104, 24);
            this.chkBirthdayNull.TabIndex = 0;
            this.chkBirthdayNull.Text = "空";
            // 
            // txtPatientAge
            // 
            this.txtPatientAge.Location = new System.Drawing.Point(0, 0);
            this.txtPatientAge.Name = "txtPatientAge";
            this.txtPatientAge.Size = new System.Drawing.Size(100, 20);
            this.txtPatientAge.TabIndex = 0;
            // 
            // txtBedNo
            // 
            this.txtBedNo.Location = new System.Drawing.Point(0, 0);
            this.txtBedNo.Name = "txtBedNo";
            this.txtBedNo.Size = new System.Drawing.Size(100, 20);
            this.txtBedNo.TabIndex = 0;
            // 
            // txtDiagnoseCode
            // 
            this.txtDiagnoseCode.Location = new System.Drawing.Point(0, 0);
            this.txtDiagnoseCode.Name = "txtDiagnoseCode";
            this.txtDiagnoseCode.Size = new System.Drawing.Size(100, 20);
            this.txtDiagnoseCode.TabIndex = 0;
            // 
            // txtDiagnoseName
            // 
            this.txtDiagnoseName.Location = new System.Drawing.Point(0, 0);
            this.txtDiagnoseName.Name = "txtDiagnoseName";
            this.txtDiagnoseName.Size = new System.Drawing.Size(100, 20);
            this.txtDiagnoseName.TabIndex = 0;
            // 
            // txtMedicalHistory
            // 
            this.txtMedicalHistory.Location = new System.Drawing.Point(0, 0);
            this.txtMedicalHistory.Multiline = true;
            this.txtMedicalHistory.Name = "txtMedicalHistory";
            this.txtMedicalHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMedicalHistory.Size = new System.Drawing.Size(100, 20);
            this.txtMedicalHistory.TabIndex = 0;
            // 
            // txtApplyNos
            // 
            this.txtApplyNos.Location = new System.Drawing.Point(0, 0);
            this.txtApplyNos.Name = "txtApplyNos";
            this.txtApplyNos.Size = new System.Drawing.Size(100, 20);
            this.txtApplyNos.TabIndex = 0;
            // 
            // txtApplyOperator
            // 
            this.txtApplyOperator.Location = new System.Drawing.Point(0, 0);
            this.txtApplyOperator.Name = "txtApplyOperator";
            this.txtApplyOperator.Size = new System.Drawing.Size(100, 20);
            this.txtApplyOperator.TabIndex = 0;
            // 
            // txtApplyDeptCode
            // 
            this.txtApplyDeptCode.Location = new System.Drawing.Point(0, 0);
            this.txtApplyDeptCode.Name = "txtApplyDeptCode";
            this.txtApplyDeptCode.Size = new System.Drawing.Size(100, 20);
            this.txtApplyDeptCode.TabIndex = 0;
            // 
            // txtApplyDeptName
            // 
            this.txtApplyDeptName.Location = new System.Drawing.Point(0, 0);
            this.txtApplyDeptName.Name = "txtApplyDeptName";
            this.txtApplyDeptName.Size = new System.Drawing.Size(100, 20);
            this.txtApplyDeptName.TabIndex = 0;
            // 
            // dtpApplyTime
            // 
            this.dtpApplyTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpApplyTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApplyTime.Location = new System.Drawing.Point(0, 0);
            this.dtpApplyTime.Name = "dtpApplyTime";
            this.dtpApplyTime.Size = new System.Drawing.Size(200, 20);
            this.dtpApplyTime.TabIndex = 0;
            // 
            // chkApplyTimeNull
            // 
            this.chkApplyTimeNull.AutoSize = true;
            this.chkApplyTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkApplyTimeNull.Name = "chkApplyTimeNull";
            this.chkApplyTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkApplyTimeNull.TabIndex = 0;
            this.chkApplyTimeNull.Text = "空";
            // 
            // txtReportNo
            // 
            this.txtReportNo.Location = new System.Drawing.Point(0, 0);
            this.txtReportNo.Name = "txtReportNo";
            this.txtReportNo.Size = new System.Drawing.Size(100, 20);
            this.txtReportNo.TabIndex = 0;
            // 
            // txtReportTitle
            // 
            this.txtReportTitle.Location = new System.Drawing.Point(0, 0);
            this.txtReportTitle.Name = "txtReportTitle";
            this.txtReportTitle.Size = new System.Drawing.Size(100, 20);
            this.txtReportTitle.TabIndex = 0;
            // 
            // txtSubjectClass
            // 
            this.txtSubjectClass.Location = new System.Drawing.Point(0, 0);
            this.txtSubjectClass.Name = "txtSubjectClass";
            this.txtSubjectClass.Size = new System.Drawing.Size(100, 20);
            this.txtSubjectClass.TabIndex = 0;
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(0, 0);
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.Size = new System.Drawing.Size(100, 20);
            this.txtItemCode.TabIndex = 0;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(0, 0);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(100, 20);
            this.txtItemName.TabIndex = 0;
            // 
            // txtExamMethod
            // 
            this.txtExamMethod.Location = new System.Drawing.Point(0, 0);
            this.txtExamMethod.Name = "txtExamMethod";
            this.txtExamMethod.Size = new System.Drawing.Size(100, 20);
            this.txtExamMethod.TabIndex = 0;
            // 
            // txtExamPart
            // 
            this.txtExamPart.Location = new System.Drawing.Point(0, 0);
            this.txtExamPart.Name = "txtExamPart";
            this.txtExamPart.Size = new System.Drawing.Size(100, 20);
            this.txtExamPart.TabIndex = 0;
            // 
            // txtExamPartDesc
            // 
            this.txtExamPartDesc.Location = new System.Drawing.Point(0, 0);
            this.txtExamPartDesc.Name = "txtExamPartDesc";
            this.txtExamPartDesc.Size = new System.Drawing.Size(100, 20);
            this.txtExamPartDesc.TabIndex = 0;
            // 
            // txtExamPurpose
            // 
            this.txtExamPurpose.Location = new System.Drawing.Point(0, 0);
            this.txtExamPurpose.Name = "txtExamPurpose";
            this.txtExamPurpose.Size = new System.Drawing.Size(100, 20);
            this.txtExamPurpose.TabIndex = 0;
            // 
            // txtExamDevice
            // 
            this.txtExamDevice.Location = new System.Drawing.Point(0, 0);
            this.txtExamDevice.Name = "txtExamDevice";
            this.txtExamDevice.Size = new System.Drawing.Size(100, 20);
            this.txtExamDevice.TabIndex = 0;
            // 
            // txtExamDeviceName
            // 
            this.txtExamDeviceName.Location = new System.Drawing.Point(0, 0);
            this.txtExamDeviceName.Name = "txtExamDeviceName";
            this.txtExamDeviceName.Size = new System.Drawing.Size(100, 20);
            this.txtExamDeviceName.TabIndex = 0;
            // 
            // dtpRegisterTime
            // 
            this.dtpRegisterTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpRegisterTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegisterTime.Location = new System.Drawing.Point(0, 0);
            this.dtpRegisterTime.Name = "dtpRegisterTime";
            this.dtpRegisterTime.Size = new System.Drawing.Size(200, 20);
            this.dtpRegisterTime.TabIndex = 0;
            // 
            // chkRegisterTimeNull
            // 
            this.chkRegisterTimeNull.AutoSize = true;
            this.chkRegisterTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkRegisterTimeNull.Name = "chkRegisterTimeNull";
            this.chkRegisterTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkRegisterTimeNull.TabIndex = 0;
            this.chkRegisterTimeNull.Text = "空";
            // 
            // txtRegisterOperator
            // 
            this.txtRegisterOperator.Location = new System.Drawing.Point(0, 0);
            this.txtRegisterOperator.Name = "txtRegisterOperator";
            this.txtRegisterOperator.Size = new System.Drawing.Size(100, 20);
            this.txtRegisterOperator.TabIndex = 0;
            // 
            // dtpExamTime
            // 
            this.dtpExamTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpExamTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExamTime.Location = new System.Drawing.Point(0, 0);
            this.dtpExamTime.Name = "dtpExamTime";
            this.dtpExamTime.Size = new System.Drawing.Size(200, 20);
            this.dtpExamTime.TabIndex = 0;
            // 
            // chkExamTimeNull
            // 
            this.chkExamTimeNull.AutoSize = true;
            this.chkExamTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkExamTimeNull.Name = "chkExamTimeNull";
            this.chkExamTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkExamTimeNull.TabIndex = 0;
            this.chkExamTimeNull.Text = "空";
            // 
            // txtExamDept
            // 
            this.txtExamDept.Location = new System.Drawing.Point(0, 0);
            this.txtExamDept.Name = "txtExamDept";
            this.txtExamDept.Size = new System.Drawing.Size(100, 20);
            this.txtExamDept.TabIndex = 0;
            // 
            // txtExamOperator
            // 
            this.txtExamOperator.Location = new System.Drawing.Point(0, 0);
            this.txtExamOperator.Name = "txtExamOperator";
            this.txtExamOperator.Size = new System.Drawing.Size(100, 20);
            this.txtExamOperator.TabIndex = 0;
            // 
            // dtpReportTime
            // 
            this.dtpReportTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpReportTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReportTime.Location = new System.Drawing.Point(0, 0);
            this.dtpReportTime.Name = "dtpReportTime";
            this.dtpReportTime.Size = new System.Drawing.Size(200, 20);
            this.dtpReportTime.TabIndex = 0;
            // 
            // chkReportTimeNull
            // 
            this.chkReportTimeNull.AutoSize = true;
            this.chkReportTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkReportTimeNull.Name = "chkReportTimeNull";
            this.chkReportTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkReportTimeNull.TabIndex = 0;
            this.chkReportTimeNull.Text = "空";
            // 
            // txtReportOperator
            // 
            this.txtReportOperator.Location = new System.Drawing.Point(0, 0);
            this.txtReportOperator.Name = "txtReportOperator";
            this.txtReportOperator.Size = new System.Drawing.Size(100, 20);
            this.txtReportOperator.TabIndex = 0;
            // 
            // dtpAuditTime
            // 
            this.dtpAuditTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpAuditTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAuditTime.Location = new System.Drawing.Point(0, 0);
            this.dtpAuditTime.Name = "dtpAuditTime";
            this.dtpAuditTime.Size = new System.Drawing.Size(200, 20);
            this.dtpAuditTime.TabIndex = 0;
            // 
            // chkAuditTimeNull
            // 
            this.chkAuditTimeNull.AutoSize = true;
            this.chkAuditTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkAuditTimeNull.Name = "chkAuditTimeNull";
            this.chkAuditTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkAuditTimeNull.TabIndex = 0;
            this.chkAuditTimeNull.Text = "空";
            // 
            // txtAuditOperator
            // 
            this.txtAuditOperator.Location = new System.Drawing.Point(0, 0);
            this.txtAuditOperator.Name = "txtAuditOperator";
            this.txtAuditOperator.Size = new System.Drawing.Size(100, 20);
            this.txtAuditOperator.TabIndex = 0;
            // 
            // dtpPrintTime
            // 
            this.dtpPrintTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpPrintTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPrintTime.Location = new System.Drawing.Point(0, 0);
            this.dtpPrintTime.Name = "dtpPrintTime";
            this.dtpPrintTime.Size = new System.Drawing.Size(200, 20);
            this.dtpPrintTime.TabIndex = 0;
            // 
            // chkPrintTimeNull
            // 
            this.chkPrintTimeNull.AutoSize = true;
            this.chkPrintTimeNull.Location = new System.Drawing.Point(0, 0);
            this.chkPrintTimeNull.Name = "chkPrintTimeNull";
            this.chkPrintTimeNull.Size = new System.Drawing.Size(104, 24);
            this.chkPrintTimeNull.TabIndex = 0;
            this.chkPrintTimeNull.Text = "空";
            // 
            // txtPrintOperator
            // 
            this.txtPrintOperator.Location = new System.Drawing.Point(0, 0);
            this.txtPrintOperator.Name = "txtPrintOperator";
            this.txtPrintOperator.Size = new System.Drawing.Size(100, 20);
            this.txtPrintOperator.TabIndex = 0;
            // 
            // txtVisitStateDesc
            // 
            this.txtVisitStateDesc.Location = new System.Drawing.Point(0, 0);
            this.txtVisitStateDesc.Multiline = true;
            this.txtVisitStateDesc.Name = "txtVisitStateDesc";
            this.txtVisitStateDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtVisitStateDesc.Size = new System.Drawing.Size(100, 20);
            this.txtVisitStateDesc.TabIndex = 0;
            // 
            // txtExamImgDesc
            // 
            this.txtExamImgDesc.Location = new System.Drawing.Point(0, 0);
            this.txtExamImgDesc.Multiline = true;
            this.txtExamImgDesc.Name = "txtExamImgDesc";
            this.txtExamImgDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExamImgDesc.Size = new System.Drawing.Size(100, 20);
            this.txtExamImgDesc.TabIndex = 0;
            // 
            // txtExamResult
            // 
            this.txtExamResult.Location = new System.Drawing.Point(0, 0);
            this.txtExamResult.Multiline = true;
            this.txtExamResult.Name = "txtExamResult";
            this.txtExamResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExamResult.Size = new System.Drawing.Size(100, 20);
            this.txtExamResult.TabIndex = 0;
            // 
            // cboAbnormalFlag
            // 
            this.cboAbnormalFlag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbnormalFlag.Items.AddRange(new object[] {
            "",
            "0 - 正常",
            "1 - 异常"});
            this.cboAbnormalFlag.Location = new System.Drawing.Point(0, 0);
            this.cboAbnormalFlag.Name = "cboAbnormalFlag";
            this.cboAbnormalFlag.Size = new System.Drawing.Size(121, 21);
            this.cboAbnormalFlag.TabIndex = 0;
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(0, 0);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(100, 20);
            this.txtRemark.TabIndex = 0;
            // 
            // grpReportUrl
            // 
            this.grpReportUrl.Controls.Add(this.panelReportUrl);
            this.grpReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReportUrl.Location = new System.Drawing.Point(0, 0);
            this.grpReportUrl.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.grpReportUrl.Name = "grpReportUrl";
            this.grpReportUrl.Padding = new System.Windows.Forms.Padding(6);
            this.grpReportUrl.Size = new System.Drawing.Size(200, 100);
            this.grpReportUrl.TabIndex = 0;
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
            this.panelReportUrl.Size = new System.Drawing.Size(188, 75);
            this.panelReportUrl.TabIndex = 0;
            // 
            // txtReportUrl
            // 
            this.panelReportUrl.SetColumnSpan(this.txtReportUrl, 6);
            this.txtReportUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportUrl.Location = new System.Drawing.Point(0, 3);
            this.txtReportUrl.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtReportUrl.Name = "txtReportUrl";
            this.txtReportUrl.Size = new System.Drawing.Size(188, 20);
            this.txtReportUrl.TabIndex = 0;
            this.txtReportUrl.TextChanged += new System.EventHandler(this.txtReportUrl_TextChanged);
            // 
            // lblAutoMatchWarning
            // 
            this.lblAutoMatchWarning.AutoEllipsis = true;
            this.lblAutoMatchWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutoMatchWarning.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblAutoMatchWarning.Location = new System.Drawing.Point(-199, 29);
            this.lblAutoMatchWarning.Name = "lblAutoMatchWarning";
            this.lblAutoMatchWarning.Size = new System.Drawing.Size(110, 46);
            this.lblAutoMatchWarning.TabIndex = 1;
            this.lblAutoMatchWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSelectReportFile
            // 
            this.btnSelectReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectReportFile.Location = new System.Drawing.Point(-83, 29);
            this.btnSelectReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnSelectReportFile.Name = "btnSelectReportFile";
            this.btnSelectReportFile.Size = new System.Drawing.Size(75, 46);
            this.btnSelectReportFile.TabIndex = 2;
            this.btnSelectReportFile.Text = "选择文件";
            this.btnSelectReportFile.UseVisualStyleBackColor = true;
            this.btnSelectReportFile.Click += new System.EventHandler(this.btnSelectReportFile_Click);
            // 
            // btnMergeReportFiles
            // 
            this.btnMergeReportFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMergeReportFiles.Enabled = false;
            this.btnMergeReportFiles.Location = new System.Drawing.Point(-5, 29);
            this.btnMergeReportFiles.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnMergeReportFiles.Name = "btnMergeReportFiles";
            this.btnMergeReportFiles.Size = new System.Drawing.Size(67, 46);
            this.btnMergeReportFiles.TabIndex = 3;
            this.btnMergeReportFiles.Text = "合并文件";
            this.btnMergeReportFiles.UseVisualStyleBackColor = true;
            this.btnMergeReportFiles.Click += new System.EventHandler(this.btnMergeReportFiles_Click);
            // 
            // btnPreviewReportFile
            // 
            this.btnPreviewReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPreviewReportFile.Location = new System.Drawing.Point(65, 29);
            this.btnPreviewReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnPreviewReportFile.Name = "btnPreviewReportFile";
            this.btnPreviewReportFile.Size = new System.Drawing.Size(53, 46);
            this.btnPreviewReportFile.TabIndex = 4;
            this.btnPreviewReportFile.Text = "预览";
            this.btnPreviewReportFile.UseVisualStyleBackColor = true;
            this.btnPreviewReportFile.Click += new System.EventHandler(this.btnPreviewReportFile_Click);
            // 
            // btnAutoMatchReportFile
            // 
            this.btnAutoMatchReportFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAutoMatchReportFile.Location = new System.Drawing.Point(121, 29);
            this.btnAutoMatchReportFile.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnAutoMatchReportFile.Name = "btnAutoMatchReportFile";
            this.btnAutoMatchReportFile.Size = new System.Drawing.Size(67, 46);
            this.btnAutoMatchReportFile.TabIndex = 5;
            this.btnAutoMatchReportFile.Text = "自动匹配";
            this.btnAutoMatchReportFile.UseVisualStyleBackColor = true;
            this.btnAutoMatchReportFile.Click += new System.EventHandler(this.btnAutoMatchReportFile_Click);
            // 
            // FrmReportInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 763);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelActions);
            this.MinimumSize = new System.Drawing.Size(700, 560);
            this.Name = "FrmReportInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "发送心电报告（SendEcgReport）";
            this.tabControl.ResumeLayout(false);
            this.tabPatient.ResumeLayout(false);
            this.tabExam.ResumeLayout(false);
            this.tabResult.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.grpReportUrl.ResumeLayout(false);
            this.panelReportUrl.ResumeLayout(false);
            this.panelReportUrl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPatient;
        private System.Windows.Forms.TabPage tabExam;
        private System.Windows.Forms.TabPage tabResult;
        private System.Windows.Forms.TableLayoutPanel panelPatient;
        private System.Windows.Forms.TableLayoutPanel panelExam;
        private System.Windows.Forms.TableLayoutPanel panelResult;
        private System.Windows.Forms.FlowLayoutPanel panelActions;
        private System.Windows.Forms.TextBox txtPatientId;
        private System.Windows.Forms.TextBox txtVisitNo;
        private System.Windows.Forms.ComboBox cboVisitType;
        private System.Windows.Forms.ComboBox cboEmergencyFlag;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.ComboBox cboPatientSex;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.CheckBox chkBirthdayNull;
        private System.Windows.Forms.TextBox txtPatientAge;
        private System.Windows.Forms.TextBox txtBedNo;
        private System.Windows.Forms.TextBox txtDiagnoseCode;
        private System.Windows.Forms.TextBox txtDiagnoseName;
        private System.Windows.Forms.TextBox txtMedicalHistory;
        private System.Windows.Forms.TextBox txtApplyNos;
        private System.Windows.Forms.TextBox txtApplyOperator;
        private System.Windows.Forms.TextBox txtApplyDeptCode;
        private System.Windows.Forms.TextBox txtApplyDeptName;
        private System.Windows.Forms.DateTimePicker dtpApplyTime;
        private System.Windows.Forms.CheckBox chkApplyTimeNull;
        private System.Windows.Forms.TextBox txtReportNo;
        private System.Windows.Forms.TextBox txtReportTitle;
        private System.Windows.Forms.TextBox txtSubjectClass;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtExamMethod;
        private System.Windows.Forms.TextBox txtExamPart;
        private System.Windows.Forms.TextBox txtExamPartDesc;
        private System.Windows.Forms.TextBox txtExamPurpose;
        private System.Windows.Forms.TextBox txtExamDevice;
        private System.Windows.Forms.TextBox txtExamDeviceName;
        private System.Windows.Forms.DateTimePicker dtpRegisterTime;
        private System.Windows.Forms.CheckBox chkRegisterTimeNull;
        private System.Windows.Forms.TextBox txtRegisterOperator;
        private System.Windows.Forms.DateTimePicker dtpExamTime;
        private System.Windows.Forms.CheckBox chkExamTimeNull;
        private System.Windows.Forms.TextBox txtExamDept;
        private System.Windows.Forms.TextBox txtExamOperator;
        private System.Windows.Forms.DateTimePicker dtpReportTime;
        private System.Windows.Forms.CheckBox chkReportTimeNull;
        private System.Windows.Forms.TextBox txtReportOperator;
        private System.Windows.Forms.DateTimePicker dtpAuditTime;
        private System.Windows.Forms.CheckBox chkAuditTimeNull;
        private System.Windows.Forms.TextBox txtAuditOperator;
        private System.Windows.Forms.DateTimePicker dtpPrintTime;
        private System.Windows.Forms.CheckBox chkPrintTimeNull;
        private System.Windows.Forms.TextBox txtPrintOperator;
        private System.Windows.Forms.TextBox txtVisitStateDesc;
        private System.Windows.Forms.TextBox txtExamImgDesc;
        private System.Windows.Forms.TextBox txtExamResult;
        private System.Windows.Forms.ComboBox cboAbnormalFlag;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.GroupBox grpReportUrl;
        private System.Windows.Forms.TableLayoutPanel panelReportUrl;
        private System.Windows.Forms.TextBox txtReportUrl;
        private System.Windows.Forms.Label lblAutoMatchWarning;
        private System.Windows.Forms.Button btnSelectReportFile;
        private System.Windows.Forms.Button btnMergeReportFiles;
        private System.Windows.Forms.Button btnPreviewReportFile;
        private System.Windows.Forms.Button btnAutoMatchReportFile;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnClose;
    }
}
