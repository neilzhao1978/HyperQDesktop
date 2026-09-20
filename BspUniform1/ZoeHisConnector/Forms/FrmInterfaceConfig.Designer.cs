#nullable disable
namespace ZoeHisConnector.Forms;

partial class FrmInterfaceConfig
{
    private System.ComponentModel.IContainer components = null;

    private TabControl tabControl;
    private TabPage tabPlatform;
    private TabPage tabBusiness;
    private TabPage tabStorage;
    private TableLayoutPanel panelPlatform;
    private TableLayoutPanel panelBusiness;
    private TableLayoutPanel panelStorage;
    private TableLayoutPanel panelActions;

    // 集成平台
    private TextBox txtHost;
    private NumericUpDown numPort;
    private TextBox txtPath;
    private CheckBox chkHttps;
    private TextBox txtMethodName;
    private TextBox txtNamespace;
    private ComboBox cboSoapVersion;
    private TextBox txtSoapAction;
    private TextBox txtCertificate;
    private TextBox txtCallOperator;
    private TextBox txtSenderId;
    private TextBox txtReceiverId;
    private ComboBox cboProcessingCode;
    private NumericUpDown numTimeout;
    private CheckBox chkLogMessages;

    // 业务参数
    private TextBox txtOrgCode;
    private TextBox txtExamDeptCode;
    private TextBox txtExamDeptName;
    private TextBox txtSubjectClass;
    private TextBox txtExamItemCode;
    private TextBox txtExamItemName;
    private ComboBox cboVisitType;
    private NumericUpDown numQueryDays;
    private NumericUpDown numPageSize;
    private TextBox txtExamDoctorName;
    private TextBox txtExamDoctorCode;
    private TextBox txtAuditDoctorName;
    private TextBox txtAuditDoctorCode;
    private TextBox txtReportDoctorName;
    private TextBox txtReportDoctorCode;
    private TextBox txtRegisteredCode;
    private TextBox txtRegisteredName;
    private TextBox txtCancelledCode;
    private TextBox txtCancelledName;
    private TextBox txtReportedCode;
    private TextBox txtReportedName;
    private TextBox txtReportPhysicalPath;
    private Button btnSelectReportPhysicalPath;

    // 报告存储中心
    private CheckBox chkStorageEnabled;
    private TextBox txtStorageRoot;
    private TextBox txtStorageModality;
    private TextBox txtStorageUser;
    private TextBox txtStoragePassword;
    private CheckBox chkShowPassword;
    private CheckBox chkPreferJpg;

    // 底部
    private Label lblTestResult;
    private Button btnTest;
    private Button btnDebug;
    private Button btnVerifyDoctors;
    private Label lblDoctorCheck;
    private Button btnSave;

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
    /// 只创建控件并设置基本属性；行布局在 FrmInterfaceConfig.BuildLayout() 里完成。
    /// </summary>
    private void InitializeComponent()
    {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPlatform = new System.Windows.Forms.TabPage();
            this.tabBusiness = new System.Windows.Forms.TabPage();
            this.tabStorage = new System.Windows.Forms.TabPage();
            this.panelPlatform = new System.Windows.Forms.TableLayoutPanel();
            this.panelBusiness = new System.Windows.Forms.TableLayoutPanel();
            this.panelStorage = new System.Windows.Forms.TableLayoutPanel();
            this.panelActions = new System.Windows.Forms.TableLayoutPanel();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.chkHttps = new System.Windows.Forms.CheckBox();
            this.txtMethodName = new System.Windows.Forms.TextBox();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.cboSoapVersion = new System.Windows.Forms.ComboBox();
            this.txtSoapAction = new System.Windows.Forms.TextBox();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.txtCallOperator = new System.Windows.Forms.TextBox();
            this.txtSenderId = new System.Windows.Forms.TextBox();
            this.txtReceiverId = new System.Windows.Forms.TextBox();
            this.cboProcessingCode = new System.Windows.Forms.ComboBox();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.chkLogMessages = new System.Windows.Forms.CheckBox();
            this.txtOrgCode = new System.Windows.Forms.TextBox();
            this.txtExamDeptCode = new System.Windows.Forms.TextBox();
            this.txtExamDeptName = new System.Windows.Forms.TextBox();
            this.txtSubjectClass = new System.Windows.Forms.TextBox();
            this.txtExamItemCode = new System.Windows.Forms.TextBox();
            this.txtExamItemName = new System.Windows.Forms.TextBox();
            this.cboVisitType = new System.Windows.Forms.ComboBox();
            this.numQueryDays = new System.Windows.Forms.NumericUpDown();
            this.numPageSize = new System.Windows.Forms.NumericUpDown();
            this.txtExamDoctorName = new System.Windows.Forms.TextBox();
            this.txtExamDoctorCode = new System.Windows.Forms.TextBox();
            this.txtAuditDoctorName = new System.Windows.Forms.TextBox();
            this.txtAuditDoctorCode = new System.Windows.Forms.TextBox();
            this.txtReportDoctorName = new System.Windows.Forms.TextBox();
            this.txtReportDoctorCode = new System.Windows.Forms.TextBox();
            this.txtRegisteredCode = new System.Windows.Forms.TextBox();
            this.txtRegisteredName = new System.Windows.Forms.TextBox();
            this.txtCancelledCode = new System.Windows.Forms.TextBox();
            this.txtCancelledName = new System.Windows.Forms.TextBox();
            this.txtReportedCode = new System.Windows.Forms.TextBox();
            this.txtReportedName = new System.Windows.Forms.TextBox();
            this.txtReportPhysicalPath = new System.Windows.Forms.TextBox();
            this.btnSelectReportPhysicalPath = new System.Windows.Forms.Button();
            this.chkStorageEnabled = new System.Windows.Forms.CheckBox();
            this.txtStorageRoot = new System.Windows.Forms.TextBox();
            this.txtStorageModality = new System.Windows.Forms.TextBox();
            this.txtStorageUser = new System.Windows.Forms.TextBox();
            this.txtStoragePassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.chkPreferJpg = new System.Windows.Forms.CheckBox();
            this.lblTestResult = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnDebug = new System.Windows.Forms.Button();
            this.btnVerifyDoctors = new System.Windows.Forms.Button();
            this.lblDoctorCheck = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPlatform.SuspendLayout();
            this.tabBusiness.SuspendLayout();
            this.tabStorage.SuspendLayout();
            this.panelPlatform.SuspendLayout();
            this.panelBusiness.SuspendLayout();
            this.panelStorage.SuspendLayout();
            this.panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQueryDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).BeginInit();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabPlatform);
            this.tabControl.Controls.Add(this.tabBusiness);
            this.tabControl.Controls.Add(this.tabStorage);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.TabIndex = 0;
            //
            // tabPlatform
            //
            this.tabPlatform.Controls.Add(this.panelPlatform);
            this.tabPlatform.Name = "tabPlatform";
            this.tabPlatform.Padding = new System.Windows.Forms.Padding(6);
            this.tabPlatform.Text = "集成平台";
            this.tabPlatform.UseVisualStyleBackColor = true;
            //
            // tabBusiness
            //
            this.tabBusiness.Controls.Add(this.panelBusiness);
            this.tabBusiness.Name = "tabBusiness";
            this.tabBusiness.Padding = new System.Windows.Forms.Padding(6);
            this.tabBusiness.Text = "业务参数";
            this.tabBusiness.UseVisualStyleBackColor = true;
            //
            // tabStorage
            //
            this.tabStorage.Controls.Add(this.panelStorage);
            this.tabStorage.Name = "tabStorage";
            this.tabStorage.Padding = new System.Windows.Forms.Padding(6);
            this.tabStorage.Text = "报告存储中心";
            this.tabStorage.UseVisualStyleBackColor = true;
            //
            // panelPlatform
            //
            this.panelPlatform.ColumnCount = 2;
            this.panelPlatform.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.panelPlatform.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelPlatform.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlatform.Name = "panelPlatform";
            this.panelPlatform.Padding = new System.Windows.Forms.Padding(4);
            this.panelPlatform.TabIndex = 0;
            //
            // txtHost
            //
            this.txtHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHost.Name = "txtHost";
            //
            // numPort
            //
            this.numPort.Dock = System.Windows.Forms.DockStyle.Left;
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Value = new decimal(new int[] { 8080, 0, 0, 0 });
            this.numPort.Width = 120;
            //
            // txtPath
            //
            this.txtPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPath.Name = "txtPath";
            //
            // chkHttps
            //
            this.chkHttps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkHttps.Name = "chkHttps";
            this.chkHttps.Text = "使用 HTTPS";
            this.chkHttps.UseVisualStyleBackColor = true;
            //
            // txtMethodName
            //
            this.txtMethodName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMethodName.Name = "txtMethodName";
            //
            // txtNamespace
            //
            this.txtNamespace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNamespace.Name = "txtNamespace";
            //
            // cboSoapVersion
            //
            this.cboSoapVersion.Dock = System.Windows.Forms.DockStyle.Left;
            this.cboSoapVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoapVersion.Items.AddRange(new object[] { "1.1", "1.2" });
            this.cboSoapVersion.Name = "cboSoapVersion";
            this.cboSoapVersion.Width = 120;
            //
            // txtSoapAction
            //
            this.txtSoapAction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoapAction.Name = "txtSoapAction";
            //
            // txtCertificate
            //
            this.txtCertificate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCertificate.Name = "txtCertificate";
            //
            // txtCallOperator
            //
            this.txtCallOperator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCallOperator.Name = "txtCallOperator";
            //
            // txtSenderId
            //
            this.txtSenderId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSenderId.Name = "txtSenderId";
            //
            // txtReceiverId
            //
            this.txtReceiverId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReceiverId.Name = "txtReceiverId";
            //
            // cboProcessingCode
            //
            this.cboProcessingCode.Dock = System.Windows.Forms.DockStyle.Left;
            this.cboProcessingCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProcessingCode.Items.AddRange(new object[] { "P", "D", "T" });
            this.cboProcessingCode.Name = "cboProcessingCode";
            this.cboProcessingCode.Width = 120;
            //
            // numTimeout
            //
            this.numTimeout.Dock = System.Windows.Forms.DockStyle.Left;
            this.numTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numTimeout.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.numTimeout.Width = 120;
            //
            // chkLogMessages
            //
            this.chkLogMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkLogMessages.Name = "chkLogMessages";
            this.chkLogMessages.Text = "把完整请求/响应报文写入日志（含患者信息，联调后请关闭）";
            this.chkLogMessages.UseVisualStyleBackColor = true;
            //
            // panelBusiness
            //
            this.panelBusiness.ColumnCount = 2;
            this.panelBusiness.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.panelBusiness.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBusiness.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBusiness.Name = "panelBusiness";
            this.panelBusiness.Padding = new System.Windows.Forms.Padding(4);
            this.panelBusiness.TabIndex = 0;
            //
            // txtOrgCode / txtExamDept* / txtSubjectClass
            //
            this.txtOrgCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOrgCode.Name = "txtOrgCode";
            this.txtExamDeptCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDeptCode.Name = "txtExamDeptCode";
            this.txtExamDeptName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDeptName.Name = "txtExamDeptName";
            this.txtSubjectClass.Dock = System.Windows.Forms.DockStyle.Left;
            this.txtSubjectClass.Name = "txtSubjectClass";
            this.txtSubjectClass.Width = 120;
            //
            // cboVisitType
            //
            this.cboVisitType.Dock = System.Windows.Forms.DockStyle.Left;
            this.cboVisitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVisitType.Items.AddRange(new object[] { "1", "2", "3" });
            this.cboVisitType.Name = "cboVisitType";
            this.cboVisitType.Width = 120;
            //
            // numQueryDays / numPageSize
            //
            this.numQueryDays.Dock = System.Windows.Forms.DockStyle.Left;
            this.numQueryDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numQueryDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQueryDays.Name = "numQueryDays";
            this.numQueryDays.Value = new decimal(new int[] { 7, 0, 0, 0 });
            this.numQueryDays.Width = 120;
            this.numPageSize.Dock = System.Windows.Forms.DockStyle.Left;
            this.numPageSize.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numPageSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageSize.Name = "numPageSize";
            this.numPageSize.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numPageSize.Width = 120;
            //
            // doctor / status text boxes
            //
            this.txtExamItemCode.Name = "txtExamItemCode";
            this.txtExamItemName.Name = "txtExamItemName";
            this.txtExamDoctorName.Name = "txtExamDoctorName";
            this.txtExamDoctorCode.Name = "txtExamDoctorCode";
            this.txtAuditDoctorName.Name = "txtAuditDoctorName";
            this.txtAuditDoctorCode.Name = "txtAuditDoctorCode";
            this.txtReportDoctorName.Name = "txtReportDoctorName";
            this.txtReportDoctorCode.Name = "txtReportDoctorCode";
            this.txtRegisteredCode.Name = "txtRegisteredCode";
            this.txtRegisteredName.Name = "txtRegisteredName";
            this.txtCancelledCode.Name = "txtCancelledCode";
            this.txtCancelledName.Name = "txtCancelledName";
            this.txtReportedCode.Name = "txtReportedCode";
            this.txtReportedName.Name = "txtReportedName";
            //
            // txtReportPhysicalPath / btnSelectReportPhysicalPath
            //
            this.txtReportPhysicalPath.Name = "txtReportPhysicalPath";
            this.btnSelectReportPhysicalPath.Name = "btnSelectReportPhysicalPath";
            this.btnSelectReportPhysicalPath.Text = "选择目录";
            this.btnSelectReportPhysicalPath.UseVisualStyleBackColor = true;
            this.btnSelectReportPhysicalPath.Click += new System.EventHandler(this.btnSelectReportPhysicalPath_Click);
            //
            // panelStorage
            //
            this.panelStorage.ColumnCount = 2;
            this.panelStorage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.panelStorage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelStorage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStorage.Name = "panelStorage";
            this.panelStorage.Padding = new System.Windows.Forms.Padding(4);
            this.panelStorage.TabIndex = 0;
            //
            // storage controls
            //
            this.chkStorageEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkStorageEnabled.Name = "chkStorageEnabled";
            this.chkStorageEnabled.Text = "启用报告存储中心上传";
            this.chkStorageEnabled.UseVisualStyleBackColor = true;
            this.txtStorageRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStorageRoot.Name = "txtStorageRoot";
            this.txtStorageModality.Dock = System.Windows.Forms.DockStyle.Left;
            this.txtStorageModality.Name = "txtStorageModality";
            this.txtStorageModality.Width = 120;
            this.txtStorageUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStorageUser.Name = "txtStorageUser";
            this.txtStoragePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStoragePassword.Name = "txtStoragePassword";
            this.txtStoragePassword.UseSystemPasswordChar = true;
            this.chkShowPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Text = "显示口令";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            this.chkPreferJpg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPreferJpg.Name = "chkPreferJpg";
            this.chkPreferJpg.Text = "JPG 优先（同时存在 PDF 和 JPG 时推送 JPG 地址）";
            this.chkPreferJpg.UseVisualStyleBackColor = true;
            //
            // panelActions
            //
            this.panelActions.ColumnCount = 4;
            this.panelActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.panelActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.panelActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.panelActions.Controls.Add(this.lblTestResult, 0, 0);
            this.panelActions.Controls.Add(this.btnTest, 1, 0);
            this.panelActions.Controls.Add(this.btnDebug, 2, 0);
            this.panelActions.Controls.Add(this.btnSave, 3, 0);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Height = 46;
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.panelActions.RowCount = 1;
            this.panelActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelActions.TabIndex = 1;
            //
            // lblTestResult
            //
            this.lblTestResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTestResult.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTestResult.Name = "lblTestResult";
            this.lblTestResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnVerifyDoctors / lblDoctorCheck
            //
            this.btnVerifyDoctors.Name = "btnVerifyDoctors";
            this.btnVerifyDoctors.Size = new System.Drawing.Size(140, 24);
            this.btnVerifyDoctors.Text = "从平台校验医生";
            this.btnVerifyDoctors.UseVisualStyleBackColor = true;
            this.btnVerifyDoctors.Click += new System.EventHandler(this.btnVerifyDoctors_Click);
            this.lblDoctorCheck.AutoEllipsis = true;
            this.lblDoctorCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoctorCheck.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDoctorCheck.Name = "lblDoctorCheck";
            this.lblDoctorCheck.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnTest / btnDebug / btnSave
            //
            this.btnTest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTest.Name = "btnTest";
            this.btnTest.Text = "测试连接";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.btnDebug.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDebug.Name = "btnDebug";
            this.btnDebug.Text = "接口联调";
            this.btnDebug.UseVisualStyleBackColor = true;
            this.btnDebug.Click += new System.EventHandler(this.btnDebug_Click);
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // FrmInterfaceConfig
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 600);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelActions);
            this.MinimumSize = new System.Drawing.Size(600, 520);
            this.Name = "FrmInterfaceConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "接口配置";
            this.tabControl.ResumeLayout(false);
            this.tabPlatform.ResumeLayout(false);
            this.tabBusiness.ResumeLayout(false);
            this.tabStorage.ResumeLayout(false);
            this.panelPlatform.ResumeLayout(false);
            this.panelBusiness.ResumeLayout(false);
            this.panelStorage.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQueryDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).EndInit();
            this.ResumeLayout(false);
    }

    #endregion

}
