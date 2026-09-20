namespace ZoeHisConnector.Forms
{
    partial class FrmPacsWorklist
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.topPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnUploadReport = new System.Windows.Forms.Button();
            this.btnPreviousPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnNextPage = new System.Windows.Forms.Button();
            this.chkFilterSent = new System.Windows.Forms.CheckBox();
            this.chkRecentOnly = new System.Windows.Forms.CheckBox();
            this.cboRecentDays = new System.Windows.Forms.ComboBox();
            this.lblRecentDays = new System.Windows.Forms.Label();
            this.btnConfig = new System.Windows.Forms.Button();
            this.dgvApplyList = new System.Windows.Forms.DataGridView();
            this.colPhysicalExamNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApplyNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGenderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBirthday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProjectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegisterStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApplyTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplyList)).BeginInit();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.btnRefresh);
            this.topPanel.Controls.Add(this.btnRegister);
            this.topPanel.Controls.Add(this.btnUploadReport);
            this.topPanel.Controls.Add(this.btnPreviousPage);
            this.topPanel.Controls.Add(this.lblPageInfo);
            this.topPanel.Controls.Add(this.btnNextPage);
            this.topPanel.Controls.Add(this.chkFilterSent);
            this.topPanel.Controls.Add(this.chkRecentOnly);
            this.topPanel.Controls.Add(this.cboRecentDays);
            this.topPanel.Controls.Add(this.lblRecentDays);
            this.topPanel.Controls.Add(this.btnConfig);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(7);
            this.topPanel.Size = new System.Drawing.Size(1200, 42);
            this.topPanel.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(10, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(103, 26);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新待检";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(119, 10);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(103, 26);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "登记";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnUploadReport
            // 
            this.btnUploadReport.Location = new System.Drawing.Point(228, 10);
            this.btnUploadReport.Name = "btnUploadReport";
            this.btnUploadReport.Size = new System.Drawing.Size(103, 26);
            this.btnUploadReport.TabIndex = 2;
            this.btnUploadReport.Text = "上传PDF报告";
            this.btnUploadReport.UseVisualStyleBackColor = true;
            this.btnUploadReport.Click += new System.EventHandler(this.btnUploadReport_Click);
            // 
            // btnPreviousPage
            // 
            this.btnPreviousPage.Location = new System.Drawing.Point(337, 10);
            this.btnPreviousPage.Name = "btnPreviousPage";
            this.btnPreviousPage.Size = new System.Drawing.Size(74, 26);
            this.btnPreviousPage.TabIndex = 3;
            this.btnPreviousPage.Text = "上一页";
            this.btnPreviousPage.UseVisualStyleBackColor = true;
            this.btnPreviousPage.Click += new System.EventHandler(this.btnPreviousPage_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Location = new System.Drawing.Point(417, 7);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(86, 33);
            this.lblPageInfo.TabIndex = 4;
            this.lblPageInfo.Text = "第 1/1 页";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            this.btnNextPage.Location = new System.Drawing.Point(509, 10);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(74, 26);
            this.btnNextPage.TabIndex = 5;
            this.btnNextPage.Text = "下一页";
            this.btnNextPage.UseVisualStyleBackColor = true;
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // chkFilterSent
            // 
            this.chkFilterSent.Location = new System.Drawing.Point(589, 10);
            this.chkFilterSent.Name = "chkFilterSent";
            this.chkFilterSent.Size = new System.Drawing.Size(94, 26);
            this.chkFilterSent.TabIndex = 6;
            this.chkFilterSent.Text = "过滤已发送";
            this.chkFilterSent.UseVisualStyleBackColor = true;
            this.chkFilterSent.CheckedChanged += new System.EventHandler(this.chkFilterSent_CheckedChanged);
            // 
            // chkRecentOnly
            // 
            this.chkRecentOnly.Checked = true;
            this.chkRecentOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRecentOnly.Location = new System.Drawing.Point(689, 10);
            this.chkRecentOnly.Name = "chkRecentOnly";
            this.chkRecentOnly.Size = new System.Drawing.Size(82, 26);
            this.chkRecentOnly.TabIndex = 7;
            this.chkRecentOnly.Text = "只看最近";
            this.chkRecentOnly.UseVisualStyleBackColor = true;
            this.chkRecentOnly.CheckedChanged += new System.EventHandler(this.chkRecentOnly_CheckedChanged);
            // 
            // cboRecentDays
            // 
            this.cboRecentDays.FormattingEnabled = true;
            this.cboRecentDays.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7"});
            this.cboRecentDays.Location = new System.Drawing.Point(777, 10);
            this.cboRecentDays.Name = "cboRecentDays";
            this.cboRecentDays.Size = new System.Drawing.Size(54, 21);
            this.cboRecentDays.TabIndex = 8;
            this.cboRecentDays.Text = "1";
            this.cboRecentDays.SelectedIndexChanged += new System.EventHandler(this.cboRecentDays_SelectedIndexChanged);
            this.cboRecentDays.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboRecentDays_KeyDown);
            this.cboRecentDays.Leave += new System.EventHandler(this.cboRecentDays_Leave);
            // 
            // lblRecentDays
            // 
            this.lblRecentDays.Location = new System.Drawing.Point(837, 7);
            this.lblRecentDays.Name = "lblRecentDays";
            this.lblRecentDays.Size = new System.Drawing.Size(52, 33);
            this.lblRecentDays.TabIndex = 9;
            this.lblRecentDays.Text = "天数据";
            this.lblRecentDays.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnConfig
            // 
            this.btnConfig.Location = new System.Drawing.Point(895, 10);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(103, 26);
            this.btnConfig.TabIndex = 10;
            this.btnConfig.Text = "接口配置";
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // dgvApplyList
            // 
            this.dgvApplyList.AllowUserToAddRows = false;
            this.dgvApplyList.AllowUserToDeleteRows = false;
            this.dgvApplyList.AutoGenerateColumns = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvApplyList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvApplyList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplyList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPhysicalExamNo,
            this.colApplyNo,
            this.colPatientName,
            this.colGenderCode,
            this.colBirthday,
            this.colPhone,
            this.colProjectName,
            this.colRegisterStatus,
            this.colReportFile,
            this.colApplyTime});
            this.dgvApplyList.DataSource = this.bindingSource;
            this.dgvApplyList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvApplyList.Location = new System.Drawing.Point(0, 42);
            this.dgvApplyList.MultiSelect = false;
            this.dgvApplyList.Name = "dgvApplyList";
            this.dgvApplyList.ReadOnly = true;
            this.dgvApplyList.RowHeadersWidth = 24;
            this.dgvApplyList.RowTemplate.Height = 23;
            this.dgvApplyList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplyList.Size = new System.Drawing.Size(1200, 634);
            this.dgvApplyList.TabIndex = 1;
            this.dgvApplyList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvApplyList_CellDoubleClick);
            this.dgvApplyList.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvApplyList_CellFormatting);
            this.dgvApplyList.SelectionChanged += new System.EventHandler(this.dgvApplyList_SelectionChanged);
            // 
            // colPhysicalExamNo
            // 
            this.colPhysicalExamNo.DataPropertyName = "PhysicalExamNo";
            this.colPhysicalExamNo.HeaderText = "门诊号/住院号";
            this.colPhysicalExamNo.Name = "colPhysicalExamNo";
            this.colPhysicalExamNo.ReadOnly = true;
            this.colPhysicalExamNo.Width = 110;
            // 
            // colApplyNo
            // 
            this.colApplyNo.DataPropertyName = "ApplyNo";
            this.colApplyNo.HeaderText = "申请号";
            this.colApplyNo.Name = "colApplyNo";
            this.colApplyNo.ReadOnly = true;
            this.colApplyNo.Width = 110;
            // 
            // colPatientName
            // 
            this.colPatientName.DataPropertyName = "PatientName";
            this.colPatientName.HeaderText = "姓名";
            this.colPatientName.Name = "colPatientName";
            this.colPatientName.ReadOnly = true;
            this.colPatientName.Width = 80;
            // 
            // colGenderCode
            // 
            this.colGenderCode.DataPropertyName = "GenderCode";
            this.colGenderCode.HeaderText = "性别";
            this.colGenderCode.Name = "colGenderCode";
            this.colGenderCode.ReadOnly = true;
            this.colGenderCode.Width = 60;
            // 
            // colBirthday
            // 
            this.colBirthday.DataPropertyName = "Birthday";
            dataGridViewCellStyle3.Format = "yyyy年MM月dd日";
            this.colBirthday.DefaultCellStyle = dataGridViewCellStyle3;
            this.colBirthday.HeaderText = "出生日期";
            this.colBirthday.Name = "colBirthday";
            this.colBirthday.ReadOnly = true;
            this.colBirthday.Width = 115;
            // 
            // colPhone
            // 
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.HeaderText = "联系电话";
            this.colPhone.Name = "colPhone";
            this.colPhone.ReadOnly = true;
            this.colPhone.Width = 110;
            // 
            // colProjectName
            // 
            this.colProjectName.DataPropertyName = "ProjectName";
            this.colProjectName.HeaderText = "检查项目";
            this.colProjectName.Name = "colProjectName";
            this.colProjectName.ReadOnly = true;
            this.colProjectName.Width = 150;
            // 
            // colRegisterStatus
            // 
            this.colRegisterStatus.DataPropertyName = "RegisterStatus";
            this.colRegisterStatus.HeaderText = "登记状态";
            this.colRegisterStatus.Name = "colRegisterStatus";
            this.colRegisterStatus.ReadOnly = true;
            this.colRegisterStatus.Width = 90;
            // 
            // colReportFile
            // 
            this.colReportFile.DataPropertyName = "ReportFile";
            this.colReportFile.HeaderText = "报告文件";
            this.colReportFile.Name = "colReportFile";
            this.colReportFile.ReadOnly = true;
            this.colReportFile.Width = 160;
            // 
            // colApplyTime
            // 
            this.colApplyTime.DataPropertyName = "ApplyTime";
            dataGridViewCellStyle4.Format = "yyyy年MM月dd日 HH:mm:ss";
            this.colApplyTime.DefaultCellStyle = dataGridViewCellStyle4;
            this.colApplyTime.HeaderText = "申请时间";
            this.colApplyTime.Name = "colApplyTime";
            this.colApplyTime.ReadOnly = true;
            this.colApplyTime.Width = 175;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 676);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1200, 24);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmPacsWorklist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.dgvApplyList);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.lblStatus);
            this.Name = "FrmPacsWorklist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zoe互联互通检查系统-HyperQ接口";
            this.Load += new System.EventHandler(this.FrmPacsWorklist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            this.topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplyList)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.BindingSource bindingSource;
        private System.Windows.Forms.FlowLayoutPanel topPanel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnUploadReport;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnPreviousPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.CheckBox chkFilterSent;
        private System.Windows.Forms.CheckBox chkRecentOnly;
        private System.Windows.Forms.ComboBox cboRecentDays;
        private System.Windows.Forms.Label lblRecentDays;
        private System.Windows.Forms.DataGridView dgvApplyList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhysicalExamNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplyNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGenderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBirthday;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProjectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegisterStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportFile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplyTime;
        private System.Windows.Forms.Label lblStatus;
    }
}
