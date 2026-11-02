namespace EcgDongshengWinForms.Forms;

partial class FrmInterfaceConfig
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel panelMain = null!;
    private TextBox txtConnectionString = null!;
    private TextBox txtDeviceType = null!;
    private TextBox txtRegisterApiUrl = null!;
    private TextBox txtReportPhysicalPath = null!;
    private Button btnSelectReportPhysicalPath = null!;
    private TextBox txtReportUrlPrefix = null!;
    private NumericUpDown numPolling = null!;
    private NumericUpDown numPageSize = null!;
    private TextBox txtExamDoctorName = null!;
    private TextBox txtExamDoctorCode = null!;
    private TextBox txtAuditDoctorName = null!;
    private TextBox txtAuditDoctorCode = null!;
    private TextBox txtReportDoctorName = null!;
    private TextBox txtReportDoctorCode = null!;
    private CheckBox chkUseHttpRegister = null!;
    private CheckBox chkUseMock = null!;
    private LinkLabel lnkManual = null!;
    private Button btnInstallIis = null!;
    private Button btnSave = null!;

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
            this.lblConnectionString = new System.Windows.Forms.Label();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.lblDeviceType = new System.Windows.Forms.Label();
            this.txtDeviceType = new System.Windows.Forms.TextBox();
            this.lblRegisterApiUrl = new System.Windows.Forms.Label();
            this.txtRegisterApiUrl = new System.Windows.Forms.TextBox();
            this.lblReportPhysicalPath = new System.Windows.Forms.Label();
            this.panelReportPhysicalPath = new System.Windows.Forms.TableLayoutPanel();
            this.txtReportPhysicalPath = new System.Windows.Forms.TextBox();
            this.btnSelectReportPhysicalPath = new System.Windows.Forms.Button();
            this.lblReportUrlPrefix = new System.Windows.Forms.Label();
            this.txtReportUrlPrefix = new System.Windows.Forms.TextBox();
            this.lblPolling = new System.Windows.Forms.Label();
            this.numPolling = new System.Windows.Forms.NumericUpDown();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.numPageSize = new System.Windows.Forms.NumericUpDown();
            this.lblExamDoctor = new System.Windows.Forms.Label();
            this.panelExamDoctor = new System.Windows.Forms.TableLayoutPanel();
            this.lblExamDoctorName = new System.Windows.Forms.Label();
            this.txtExamDoctorName = new System.Windows.Forms.TextBox();
            this.lblExamDoctorCode = new System.Windows.Forms.Label();
            this.txtExamDoctorCode = new System.Windows.Forms.TextBox();
            this.lblAuditDoctor = new System.Windows.Forms.Label();
            this.panelAuditDoctor = new System.Windows.Forms.TableLayoutPanel();
            this.lblAuditDoctorName = new System.Windows.Forms.Label();
            this.txtAuditDoctorName = new System.Windows.Forms.TextBox();
            this.lblAuditDoctorCode = new System.Windows.Forms.Label();
            this.txtAuditDoctorCode = new System.Windows.Forms.TextBox();
            this.lblReportDoctor = new System.Windows.Forms.Label();
            this.panelReportDoctor = new System.Windows.Forms.TableLayoutPanel();
            this.lblReportDoctorName = new System.Windows.Forms.Label();
            this.txtReportDoctorName = new System.Windows.Forms.TextBox();
            this.lblReportDoctorCode = new System.Windows.Forms.Label();
            this.txtReportDoctorCode = new System.Windows.Forms.TextBox();
            this.spacerHttpRegister = new System.Windows.Forms.Label();
            this.chkUseHttpRegister = new System.Windows.Forms.CheckBox();
            this.spacerMock = new System.Windows.Forms.Label();
            this.chkUseMock = new System.Windows.Forms.CheckBox();
            this.lblManual = new System.Windows.Forms.Label();
            this.lnkManual = new System.Windows.Forms.LinkLabel();
            this.spacerSave = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInstallIis = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelReportPhysicalPath.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPolling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).BeginInit();
            this.panelExamDoctor.SuspendLayout();
            this.panelAuditDoctor.SuspendLayout();
            this.panelReportDoctor.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.ColumnCount = 2;
            this.panelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.panelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelMain.Controls.Add(this.lblConnectionString, 0, 0);
            this.panelMain.Controls.Add(this.txtConnectionString, 1, 0);
            this.panelMain.Controls.Add(this.lblDeviceType, 0, 1);
            this.panelMain.Controls.Add(this.txtDeviceType, 1, 1);
            this.panelMain.Controls.Add(this.lblRegisterApiUrl, 0, 2);
            this.panelMain.Controls.Add(this.txtRegisterApiUrl, 1, 2);
            this.panelMain.Controls.Add(this.lblReportPhysicalPath, 0, 3);
            this.panelMain.Controls.Add(this.panelReportPhysicalPath, 1, 3);
            this.panelMain.Controls.Add(this.lblReportUrlPrefix, 0, 4);
            this.panelMain.Controls.Add(this.txtReportUrlPrefix, 1, 4);
            this.panelMain.Controls.Add(this.lblPolling, 0, 5);
            this.panelMain.Controls.Add(this.numPolling, 1, 5);
            this.panelMain.Controls.Add(this.lblPageSize, 0, 6);
            this.panelMain.Controls.Add(this.numPageSize, 1, 6);
            this.panelMain.Controls.Add(this.lblExamDoctor, 0, 7);
            this.panelMain.Controls.Add(this.panelExamDoctor, 1, 7);
            this.panelMain.Controls.Add(this.lblAuditDoctor, 0, 8);
            this.panelMain.Controls.Add(this.panelAuditDoctor, 1, 8);
            this.panelMain.Controls.Add(this.lblReportDoctor, 0, 9);
            this.panelMain.Controls.Add(this.panelReportDoctor, 1, 9);
            this.panelMain.Controls.Add(this.spacerHttpRegister, 0, 10);
            this.panelMain.Controls.Add(this.chkUseHttpRegister, 1, 10);
            this.panelMain.Controls.Add(this.spacerMock, 0, 11);
            this.panelMain.Controls.Add(this.chkUseMock, 1, 11);
            this.panelMain.Controls.Add(this.lblManual, 0, 12);
            this.panelMain.Controls.Add(this.lnkManual, 1, 12);
            this.panelMain.Controls.Add(this.spacerSave, 0, 13);
            this.panelMain.Controls.Add(this.panelActions, 1, 13);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(10);
            this.panelMain.RowCount = 14;
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.panelMain.Size = new System.Drawing.Size(651, 505);
            this.panelMain.TabIndex = 0;
            // 
            // lblConnectionString
            // 
            this.lblConnectionString.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnectionString.Location = new System.Drawing.Point(13, 10);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(123, 33);
            this.lblConnectionString.TabIndex = 0;
            this.lblConnectionString.Text = "数据库连接串：";
            this.lblConnectionString.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtConnectionString
            // 
            this.txtConnectionString.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConnectionString.Location = new System.Drawing.Point(142, 13);
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.Size = new System.Drawing.Size(496, 20);
            this.txtConnectionString.TabIndex = 0;
            // 
            // lblDeviceType
            // 
            this.lblDeviceType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDeviceType.Location = new System.Drawing.Point(13, 43);
            this.lblDeviceType.Name = "lblDeviceType";
            this.lblDeviceType.Size = new System.Drawing.Size(123, 33);
            this.lblDeviceType.TabIndex = 1;
            this.lblDeviceType.Text = "设备类型dysb(;分隔)：";
            this.lblDeviceType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDeviceType
            // 
            this.txtDeviceType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDeviceType.Location = new System.Drawing.Point(142, 46);
            this.txtDeviceType.Name = "txtDeviceType";
            this.txtDeviceType.Size = new System.Drawing.Size(496, 20);
            this.txtDeviceType.TabIndex = 1;
            // 
            // lblRegisterApiUrl
            // 
            this.lblRegisterApiUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRegisterApiUrl.Location = new System.Drawing.Point(13, 76);
            this.lblRegisterApiUrl.Name = "lblRegisterApiUrl";
            this.lblRegisterApiUrl.Size = new System.Drawing.Size(123, 33);
            this.lblRegisterApiUrl.TabIndex = 2;
            this.lblRegisterApiUrl.Text = "登记接口地址：";
            this.lblRegisterApiUrl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRegisterApiUrl
            // 
            this.txtRegisterApiUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRegisterApiUrl.Location = new System.Drawing.Point(142, 79);
            this.txtRegisterApiUrl.Name = "txtRegisterApiUrl";
            this.txtRegisterApiUrl.Size = new System.Drawing.Size(496, 20);
            this.txtRegisterApiUrl.TabIndex = 2;
            // 
            // lblReportPhysicalPath
            // 
            this.lblReportPhysicalPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportPhysicalPath.Location = new System.Drawing.Point(13, 109);
            this.lblReportPhysicalPath.Name = "lblReportPhysicalPath";
            this.lblReportPhysicalPath.Size = new System.Drawing.Size(123, 33);
            this.lblReportPhysicalPath.TabIndex = 3;
            this.lblReportPhysicalPath.Text = "报告物理目录：";
            this.lblReportPhysicalPath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelReportPhysicalPath
            // 
            this.panelReportPhysicalPath.ColumnCount = 2;
            this.panelReportPhysicalPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelReportPhysicalPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.panelReportPhysicalPath.Controls.Add(this.txtReportPhysicalPath, 0, 0);
            this.panelReportPhysicalPath.Controls.Add(this.btnSelectReportPhysicalPath, 1, 0);
            this.panelReportPhysicalPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReportPhysicalPath.Location = new System.Drawing.Point(142, 112);
            this.panelReportPhysicalPath.Name = "panelReportPhysicalPath";
            this.panelReportPhysicalPath.RowCount = 1;
            this.panelReportPhysicalPath.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelReportPhysicalPath.Size = new System.Drawing.Size(496, 27);
            this.panelReportPhysicalPath.TabIndex = 3;
            // 
            // txtReportPhysicalPath
            // 
            this.txtReportPhysicalPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportPhysicalPath.Location = new System.Drawing.Point(0, 3);
            this.txtReportPhysicalPath.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.txtReportPhysicalPath.Name = "txtReportPhysicalPath";
            this.txtReportPhysicalPath.Size = new System.Drawing.Size(398, 20);
            this.txtReportPhysicalPath.TabIndex = 3;
            // 
            // btnSelectReportPhysicalPath
            // 
            this.btnSelectReportPhysicalPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectReportPhysicalPath.Location = new System.Drawing.Point(407, 0);
            this.btnSelectReportPhysicalPath.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnSelectReportPhysicalPath.Name = "btnSelectReportPhysicalPath";
            this.btnSelectReportPhysicalPath.Size = new System.Drawing.Size(89, 27);
            this.btnSelectReportPhysicalPath.TabIndex = 4;
            this.btnSelectReportPhysicalPath.Text = "选择目录";
            this.btnSelectReportPhysicalPath.UseVisualStyleBackColor = true;
            this.btnSelectReportPhysicalPath.Click += new System.EventHandler(this.btnSelectReportPhysicalPath_Click);
            // 
            // lblReportUrlPrefix
            // 
            this.lblReportUrlPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportUrlPrefix.Location = new System.Drawing.Point(13, 142);
            this.lblReportUrlPrefix.Name = "lblReportUrlPrefix";
            this.lblReportUrlPrefix.Size = new System.Drawing.Size(123, 33);
            this.lblReportUrlPrefix.TabIndex = 4;
            this.lblReportUrlPrefix.Text = "报告URL前缀：";
            this.lblReportUrlPrefix.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtReportUrlPrefix
            // 
            this.txtReportUrlPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportUrlPrefix.Location = new System.Drawing.Point(142, 145);
            this.txtReportUrlPrefix.Name = "txtReportUrlPrefix";
            this.txtReportUrlPrefix.Size = new System.Drawing.Size(496, 20);
            this.txtReportUrlPrefix.TabIndex = 4;
            // 
            // lblPolling
            // 
            this.lblPolling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPolling.Location = new System.Drawing.Point(13, 175);
            this.lblPolling.Name = "lblPolling";
            this.lblPolling.Size = new System.Drawing.Size(123, 33);
            this.lblPolling.TabIndex = 5;
            this.lblPolling.Text = "轮询间隔秒：";
            this.lblPolling.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numPolling
            // 
            this.numPolling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPolling.Location = new System.Drawing.Point(142, 178);
            this.numPolling.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numPolling.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numPolling.Name = "numPolling";
            this.numPolling.Size = new System.Drawing.Size(496, 20);
            this.numPolling.TabIndex = 5;
            this.numPolling.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblPageSize
            // 
            this.lblPageSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageSize.Location = new System.Drawing.Point(13, 208);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(123, 33);
            this.lblPageSize.TabIndex = 6;
            this.lblPageSize.Text = "每页查询条数：";
            this.lblPageSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numPageSize
            // 
            this.numPageSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPageSize.Location = new System.Drawing.Point(142, 211);
            this.numPageSize.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numPageSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPageSize.Name = "numPageSize";
            this.numPageSize.Size = new System.Drawing.Size(496, 20);
            this.numPageSize.TabIndex = 6;
            this.numPageSize.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblExamDoctor
            // 
            this.lblExamDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamDoctor.Location = new System.Drawing.Point(13, 241);
            this.lblExamDoctor.Name = "lblExamDoctor";
            this.lblExamDoctor.Size = new System.Drawing.Size(123, 33);
            this.lblExamDoctor.TabIndex = 7;
            this.lblExamDoctor.Text = "检查医生：";
            this.lblExamDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelExamDoctor
            // 
            this.panelExamDoctor.ColumnCount = 4;
            this.panelExamDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelExamDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelExamDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelExamDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelExamDoctor.Controls.Add(this.lblExamDoctorName, 0, 0);
            this.panelExamDoctor.Controls.Add(this.txtExamDoctorName, 1, 0);
            this.panelExamDoctor.Controls.Add(this.lblExamDoctorCode, 2, 0);
            this.panelExamDoctor.Controls.Add(this.txtExamDoctorCode, 3, 0);
            this.panelExamDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExamDoctor.Location = new System.Drawing.Point(142, 244);
            this.panelExamDoctor.Name = "panelExamDoctor";
            this.panelExamDoctor.RowCount = 1;
            this.panelExamDoctor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelExamDoctor.Size = new System.Drawing.Size(496, 27);
            this.panelExamDoctor.TabIndex = 7;
            // 
            // lblExamDoctorName
            // 
            this.lblExamDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamDoctorName.Location = new System.Drawing.Point(0, 0);
            this.lblExamDoctorName.Margin = new System.Windows.Forms.Padding(0);
            this.lblExamDoctorName.Name = "lblExamDoctorName";
            this.lblExamDoctorName.Size = new System.Drawing.Size(44, 27);
            this.lblExamDoctorName.TabIndex = 0;
            this.lblExamDoctorName.Text = "姓名";
            this.lblExamDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtExamDoctorName
            // 
            this.txtExamDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDoctorName.Location = new System.Drawing.Point(47, 3);
            this.txtExamDoctorName.Name = "txtExamDoctorName";
            this.txtExamDoctorName.Size = new System.Drawing.Size(198, 20);
            this.txtExamDoctorName.TabIndex = 7;
            // 
            // lblExamDoctorCode
            // 
            this.lblExamDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExamDoctorCode.Location = new System.Drawing.Point(248, 0);
            this.lblExamDoctorCode.Margin = new System.Windows.Forms.Padding(0);
            this.lblExamDoctorCode.Name = "lblExamDoctorCode";
            this.lblExamDoctorCode.Size = new System.Drawing.Size(44, 27);
            this.lblExamDoctorCode.TabIndex = 2;
            this.lblExamDoctorCode.Text = "编码";
            this.lblExamDoctorCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtExamDoctorCode
            // 
            this.txtExamDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExamDoctorCode.Location = new System.Drawing.Point(295, 3);
            this.txtExamDoctorCode.Name = "txtExamDoctorCode";
            this.txtExamDoctorCode.Size = new System.Drawing.Size(198, 20);
            this.txtExamDoctorCode.TabIndex = 8;
            // 
            // lblAuditDoctor
            // 
            this.lblAuditDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditDoctor.Location = new System.Drawing.Point(13, 274);
            this.lblAuditDoctor.Name = "lblAuditDoctor";
            this.lblAuditDoctor.Size = new System.Drawing.Size(123, 33);
            this.lblAuditDoctor.TabIndex = 8;
            this.lblAuditDoctor.Text = "审核医生：";
            this.lblAuditDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelAuditDoctor
            // 
            this.panelAuditDoctor.ColumnCount = 4;
            this.panelAuditDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelAuditDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelAuditDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelAuditDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelAuditDoctor.Controls.Add(this.lblAuditDoctorName, 0, 0);
            this.panelAuditDoctor.Controls.Add(this.txtAuditDoctorName, 1, 0);
            this.panelAuditDoctor.Controls.Add(this.lblAuditDoctorCode, 2, 0);
            this.panelAuditDoctor.Controls.Add(this.txtAuditDoctorCode, 3, 0);
            this.panelAuditDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAuditDoctor.Location = new System.Drawing.Point(142, 277);
            this.panelAuditDoctor.Name = "panelAuditDoctor";
            this.panelAuditDoctor.RowCount = 1;
            this.panelAuditDoctor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelAuditDoctor.Size = new System.Drawing.Size(496, 27);
            this.panelAuditDoctor.TabIndex = 8;
            // 
            // lblAuditDoctorName
            // 
            this.lblAuditDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditDoctorName.Location = new System.Drawing.Point(0, 0);
            this.lblAuditDoctorName.Margin = new System.Windows.Forms.Padding(0);
            this.lblAuditDoctorName.Name = "lblAuditDoctorName";
            this.lblAuditDoctorName.Size = new System.Drawing.Size(44, 27);
            this.lblAuditDoctorName.TabIndex = 0;
            this.lblAuditDoctorName.Text = "姓名";
            this.lblAuditDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAuditDoctorName
            // 
            this.txtAuditDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuditDoctorName.Location = new System.Drawing.Point(47, 3);
            this.txtAuditDoctorName.Name = "txtAuditDoctorName";
            this.txtAuditDoctorName.Size = new System.Drawing.Size(198, 20);
            this.txtAuditDoctorName.TabIndex = 9;
            // 
            // lblAuditDoctorCode
            // 
            this.lblAuditDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditDoctorCode.Location = new System.Drawing.Point(248, 0);
            this.lblAuditDoctorCode.Margin = new System.Windows.Forms.Padding(0);
            this.lblAuditDoctorCode.Name = "lblAuditDoctorCode";
            this.lblAuditDoctorCode.Size = new System.Drawing.Size(44, 27);
            this.lblAuditDoctorCode.TabIndex = 2;
            this.lblAuditDoctorCode.Text = "编码";
            this.lblAuditDoctorCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAuditDoctorCode
            // 
            this.txtAuditDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuditDoctorCode.Location = new System.Drawing.Point(295, 3);
            this.txtAuditDoctorCode.Name = "txtAuditDoctorCode";
            this.txtAuditDoctorCode.Size = new System.Drawing.Size(198, 20);
            this.txtAuditDoctorCode.TabIndex = 10;
            // 
            // lblReportDoctor
            // 
            this.lblReportDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportDoctor.Location = new System.Drawing.Point(13, 307);
            this.lblReportDoctor.Name = "lblReportDoctor";
            this.lblReportDoctor.Size = new System.Drawing.Size(123, 33);
            this.lblReportDoctor.TabIndex = 9;
            this.lblReportDoctor.Text = "报告医生：";
            this.lblReportDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelReportDoctor
            // 
            this.panelReportDoctor.ColumnCount = 4;
            this.panelReportDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelReportDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelReportDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.panelReportDoctor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelReportDoctor.Controls.Add(this.lblReportDoctorName, 0, 0);
            this.panelReportDoctor.Controls.Add(this.txtReportDoctorName, 1, 0);
            this.panelReportDoctor.Controls.Add(this.lblReportDoctorCode, 2, 0);
            this.panelReportDoctor.Controls.Add(this.txtReportDoctorCode, 3, 0);
            this.panelReportDoctor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReportDoctor.Location = new System.Drawing.Point(142, 310);
            this.panelReportDoctor.Name = "panelReportDoctor";
            this.panelReportDoctor.RowCount = 1;
            this.panelReportDoctor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelReportDoctor.Size = new System.Drawing.Size(496, 27);
            this.panelReportDoctor.TabIndex = 9;
            // 
            // lblReportDoctorName
            // 
            this.lblReportDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportDoctorName.Location = new System.Drawing.Point(0, 0);
            this.lblReportDoctorName.Margin = new System.Windows.Forms.Padding(0);
            this.lblReportDoctorName.Name = "lblReportDoctorName";
            this.lblReportDoctorName.Size = new System.Drawing.Size(44, 27);
            this.lblReportDoctorName.TabIndex = 0;
            this.lblReportDoctorName.Text = "姓名";
            this.lblReportDoctorName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReportDoctorName
            // 
            this.txtReportDoctorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportDoctorName.Location = new System.Drawing.Point(47, 3);
            this.txtReportDoctorName.Name = "txtReportDoctorName";
            this.txtReportDoctorName.Size = new System.Drawing.Size(198, 20);
            this.txtReportDoctorName.TabIndex = 11;
            // 
            // lblReportDoctorCode
            // 
            this.lblReportDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportDoctorCode.Location = new System.Drawing.Point(248, 0);
            this.lblReportDoctorCode.Margin = new System.Windows.Forms.Padding(0);
            this.lblReportDoctorCode.Name = "lblReportDoctorCode";
            this.lblReportDoctorCode.Size = new System.Drawing.Size(44, 27);
            this.lblReportDoctorCode.TabIndex = 2;
            this.lblReportDoctorCode.Text = "编码";
            this.lblReportDoctorCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReportDoctorCode
            // 
            this.txtReportDoctorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReportDoctorCode.Location = new System.Drawing.Point(295, 3);
            this.txtReportDoctorCode.Name = "txtReportDoctorCode";
            this.txtReportDoctorCode.Size = new System.Drawing.Size(198, 20);
            this.txtReportDoctorCode.TabIndex = 12;
            // 
            // spacerHttpRegister
            // 
            this.spacerHttpRegister.Location = new System.Drawing.Point(13, 340);
            this.spacerHttpRegister.Name = "spacerHttpRegister";
            this.spacerHttpRegister.Size = new System.Drawing.Size(86, 20);
            this.spacerHttpRegister.TabIndex = 10;
            // 
            // chkUseHttpRegister
            // 
            this.chkUseHttpRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseHttpRegister.Location = new System.Drawing.Point(142, 343);
            this.chkUseHttpRegister.Name = "chkUseHttpRegister";
            this.chkUseHttpRegister.Size = new System.Drawing.Size(496, 27);
            this.chkUseHttpRegister.TabIndex = 13;
            this.chkUseHttpRegister.Text = "使用HTTP接口回传登记状态";
            this.chkUseHttpRegister.UseVisualStyleBackColor = true;
            // 
            // spacerMock
            // 
            this.spacerMock.Location = new System.Drawing.Point(13, 373);
            this.spacerMock.Name = "spacerMock";
            this.spacerMock.Size = new System.Drawing.Size(86, 20);
            this.spacerMock.TabIndex = 11;
            // 
            // chkUseMock
            // 
            this.chkUseMock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseMock.Location = new System.Drawing.Point(142, 376);
            this.chkUseMock.Name = "chkUseMock";
            this.chkUseMock.Size = new System.Drawing.Size(496, 27);
            this.chkUseMock.TabIndex = 14;
            this.chkUseMock.Text = "使用Mock数据演示，不连接真实数据库";
            this.chkUseMock.UseVisualStyleBackColor = true;
            // 
            // lblManual
            // 
            this.lblManual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblManual.Location = new System.Drawing.Point(13, 406);
            this.lblManual.Name = "lblManual";
            this.lblManual.Size = new System.Drawing.Size(123, 33);
            this.lblManual.TabIndex = 12;
            this.lblManual.Text = "使用手册：";
            this.lblManual.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lnkManual
            // 
            this.lnkManual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lnkManual.Location = new System.Drawing.Point(142, 406);
            this.lnkManual.Name = "lnkManual";
            this.lnkManual.Size = new System.Drawing.Size(496, 33);
            this.lnkManual.TabIndex = 15;
            this.lnkManual.TabStop = true;
            this.lnkManual.Text = "打开 HyperQ 接口使用手册";
            this.lnkManual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lnkManual.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkManual_LinkClicked);
            // 
            // spacerSave
            // 
            this.spacerSave.Location = new System.Drawing.Point(13, 439);
            this.spacerSave.Name = "spacerSave";
            this.spacerSave.Size = new System.Drawing.Size(86, 20);
            this.spacerSave.TabIndex = 13;
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnInstallIis);
            this.panelActions.Controls.Add(this.btnSave);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelActions.Location = new System.Drawing.Point(142, 442);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(496, 50);
            this.panelActions.TabIndex = 16;
            // 
            // btnInstallIis
            // 
            this.btnInstallIis.Location = new System.Drawing.Point(367, 3);
            this.btnInstallIis.Name = "btnInstallIis";
            this.btnInstallIis.Size = new System.Drawing.Size(126, 28);
            this.btnInstallIis.TabIndex = 18;
            this.btnInstallIis.Text = "安装/检查 IIS";
            this.btnInstallIis.UseVisualStyleBackColor = true;
            this.btnInstallIis.Click += new System.EventHandler(this.btnInstallIis_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(275, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(86, 28);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmInterfaceConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 505);
            this.Controls.Add(this.panelMain);
            this.Name = "FrmInterfaceConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "接口配置";
            this.Load += new System.EventHandler(this.FrmInterfaceConfig_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelReportPhysicalPath.ResumeLayout(false);
            this.panelReportPhysicalPath.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPolling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).EndInit();
            this.panelExamDoctor.ResumeLayout(false);
            this.panelExamDoctor.PerformLayout();
            this.panelAuditDoctor.ResumeLayout(false);
            this.panelAuditDoctor.PerformLayout();
            this.panelReportDoctor.ResumeLayout(false);
            this.panelReportDoctor.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);

    }

    private Label lblConnectionString;
    private Label lblDeviceType;
    private Label lblRegisterApiUrl;
    private Label lblReportPhysicalPath;
    private TableLayoutPanel panelReportPhysicalPath;
    private Label lblReportUrlPrefix;
    private Label lblPolling;
    private Label lblPageSize;
    private Label lblExamDoctor;
    private TableLayoutPanel panelExamDoctor;
    private Label lblExamDoctorName;
    private Label lblExamDoctorCode;
    private Label lblAuditDoctor;
    private TableLayoutPanel panelAuditDoctor;
    private Label lblAuditDoctorName;
    private Label lblAuditDoctorCode;
    private Label lblReportDoctor;
    private TableLayoutPanel panelReportDoctor;
    private Label lblReportDoctorName;
    private Label lblReportDoctorCode;
    private Label spacerHttpRegister;
    private Label spacerMock;
    private Label lblManual;
    private Label spacerSave;
    private FlowLayoutPanel panelActions;
}
