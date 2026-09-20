using System.Net.Http;
using System.Text;
using ZoeHisConnector.Interop.Models;
using System.Net.Sockets;
using ZoeHisConnector.Interop;
using ZoeHisConnector.Models;

namespace ZoeHisConnector.Forms;

/// <summary>
/// 接口配置：互联互通集成平台 WebService 地址、凭证、业务参数与报告存储中心。
/// 不再配置数据库，所有数据都来自集成平台。
/// </summary>
public partial class FrmInterfaceConfig : Form
{
    private const string DefaultReportPhysicalPath = @"C:\inetpub\wwwroot\hyperQReport";

    private readonly InterfaceConfig _config;

    public FrmInterfaceConfig() : this(new InterfaceConfig())
    {
    }

    public FrmInterfaceConfig(InterfaceConfig config)
    {
        _config = config;
        InitializeComponent();
        BuildLayout();
        LoadConfig();
    }

    // ---------- 加载 ----------

    private void LoadConfig()
    {
        var o = _config.Interop;

        LoadServiceUrl(o.ServiceUrl);
        txtMethodName.Text = o.MethodName;
        txtNamespace.Text = o.ServiceNamespace;
        SelectOrAdd(cboSoapVersion, o.SoapVersion);
        txtSoapAction.Text = o.SoapAction;
        txtCertificate.Text = o.Certificate;
        txtCallOperator.Text = o.CallOperator;
        txtSenderId.Text = o.SenderId;
        txtReceiverId.Text = o.ReceiverId;
        SelectOrAdd(cboProcessingCode, o.ProcessingCode);
        numTimeout.Value = Clamp(o.TimeoutSeconds, numTimeout);
        chkLogMessages.Checked = o.LogMessages;

        txtOrgCode.Text = o.OrgCode;
        txtExamDeptCode.Text = o.ExamDeptCode;
        txtExamDeptName.Text = o.ExamDeptName;
        txtSubjectClass.Text = o.SubjectClass;
        txtExamItemCode.Text = o.ExamItemCode;
        txtExamItemName.Text = o.ExamItemName;
        SelectOrAdd(cboVisitType, o.DefaultVisitType);
        numQueryDays.Value = Clamp(o.DefaultQueryDays, numQueryDays);
        numPageSize.Value = Clamp(_config.PageSize, numPageSize);
        txtExamDoctorName.Text = _config.ExamDoctorName;
        txtExamDoctorCode.Text = _config.ExamDoctorCode;
        txtAuditDoctorName.Text = _config.AuditDoctorName;
        txtAuditDoctorCode.Text = _config.AuditDoctorCode;
        txtReportDoctorName.Text = _config.ReportDoctorName;
        txtReportDoctorCode.Text = _config.ReportDoctorCode;
        txtRegisteredCode.Text = o.StatusCodes.RegisteredCode;
        txtRegisteredName.Text = o.StatusCodes.RegisteredName;
        txtCancelledCode.Text = o.StatusCodes.CancelledCode;
        txtCancelledName.Text = o.StatusCodes.CancelledName;
        txtReportedCode.Text = o.StatusCodes.ReportedCode;
        txtReportedName.Text = o.StatusCodes.ReportedName;
        txtReportPhysicalPath.Text = string.IsNullOrWhiteSpace(_config.ReportPhysicalPath)
            ? DefaultReportPhysicalPath
            : _config.ReportPhysicalPath;

        var s = o.ReportStorage;
        chkStorageEnabled.Checked = s.Enabled;
        txtStorageRoot.Text = s.RootUnc;
        txtStorageModality.Text = s.Modality;
        txtStorageUser.Text = s.UserName;
        txtStoragePassword.Text = s.Password;
        chkPreferJpg.Checked = s.PreferJpg;
    }

    /// <summary>把 ServiceUrl 拆成 协议 / 地址 / 端口 / 路径 显示。</summary>
    private void LoadServiceUrl(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            chkHttps.Checked = uri.Scheme == Uri.UriSchemeHttps;
            txtHost.Text = uri.Host;
            numPort.Value = Clamp(uri.Port, numPort);
            txtPath.Text = uri.PathAndQuery;
            return;
        }

        chkHttps.Checked = false;
        txtHost.Text = url;
        numPort.Value = 80;
        txtPath.Text = "/";
    }

    // ---------- 保存 ----------

    private void SaveConfig()
    {
        if (string.IsNullOrWhiteSpace(txtHost.Text))
        {
            MessageBox.Show("请填写集成平台服务器地址。", "提示");
            tabControl.SelectedTab = tabPlatform;
            txtHost.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtCertificate.Text))
        {
            var go = MessageBox.Show(
                "接口凭证为空，平台通常会拒绝调用。是否仍然保存？",
                "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (go != DialogResult.Yes)
                return;
        }

        ApplyTo(_config.Interop);
        _config.PageSize = Convert.ToInt32(numPageSize.Value);
        _config.ExamDoctorName = txtExamDoctorName.Text.Trim();
        _config.ExamDoctorCode = txtExamDoctorCode.Text.Trim();
        _config.AuditDoctorName = txtAuditDoctorName.Text.Trim();
        _config.AuditDoctorCode = txtAuditDoctorCode.Text.Trim();
        _config.ReportDoctorName = txtReportDoctorName.Text.Trim();
        _config.ReportDoctorCode = txtReportDoctorCode.Text.Trim();
        _config.ReportPhysicalPath = txtReportPhysicalPath.Text.Trim();

        _config.Save("appsettings.json");
        MessageBox.Show("配置已保存。重启程序后完整生效。", "提示");
        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>把界面上的值写进 InteropOptions（保存与联调共用）。</summary>
    private void ApplyTo(InteropOptions o)
    {
        o.ServiceUrl = ComposeServiceUrl();
        o.MethodName = txtMethodName.Text.Trim();
        o.ServiceNamespace = txtNamespace.Text.Trim();
        o.SoapVersion = cboSoapVersion.Text.Trim();
        o.SoapAction = txtSoapAction.Text.Trim();
        o.Certificate = txtCertificate.Text.Trim();
        o.CallOperator = txtCallOperator.Text.Trim();
        o.SenderId = txtSenderId.Text.Trim();
        o.ReceiverId = txtReceiverId.Text.Trim();
        o.ProcessingCode = cboProcessingCode.Text.Trim();
        o.TimeoutSeconds = Convert.ToInt32(numTimeout.Value);
        o.LogMessages = chkLogMessages.Checked;

        o.OrgCode = txtOrgCode.Text.Trim();
        o.ExamDeptCode = txtExamDeptCode.Text.Trim();
        o.ExamDeptName = txtExamDeptName.Text.Trim();
        o.SubjectClass = txtSubjectClass.Text.Trim();
        o.ExamItemCode = txtExamItemCode.Text.Trim();
        o.ExamItemName = txtExamItemName.Text.Trim();
        o.DefaultVisitType = cboVisitType.Text.Trim();
        o.DefaultQueryDays = Convert.ToInt32(numQueryDays.Value);
        o.StatusCodes.RegisteredCode = txtRegisteredCode.Text.Trim();
        o.StatusCodes.RegisteredName = txtRegisteredName.Text.Trim();
        o.StatusCodes.CancelledCode = txtCancelledCode.Text.Trim();
        o.StatusCodes.CancelledName = txtCancelledName.Text.Trim();
        o.StatusCodes.ReportedCode = txtReportedCode.Text.Trim();
        o.StatusCodes.ReportedName = txtReportedName.Text.Trim();

        o.ReportStorage.Enabled = chkStorageEnabled.Checked;
        o.ReportStorage.RootUnc = txtStorageRoot.Text.Trim();
        o.ReportStorage.Modality = txtStorageModality.Text.Trim();
        o.ReportStorage.UserName = txtStorageUser.Text.Trim();
        o.ReportStorage.Password = txtStoragePassword.Text;
        o.ReportStorage.PreferJpg = chkPreferJpg.Checked;
    }

    private string ComposeServiceUrl()
    {
        var host = txtHost.Text.Trim();
        if (string.IsNullOrWhiteSpace(host))
            return string.Empty;

        var scheme = chkHttps.Checked ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
        var path = txtPath.Text.Trim();
        if (!path.StartsWith("/", StringComparison.Ordinal))
            path = "/" + path;

        return $"{scheme}://{host}:{(int)numPort.Value}{path}";
    }

    // ---------- 按钮 ----------

    private void btnSave_Click(object? sender, EventArgs e) => SaveConfig();

    private async void btnTest_Click(object? sender, EventArgs e)
    {
        var host = txtHost.Text.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            lblTestResult.Text = "请先填写服务器地址。";
            return;
        }

        var port = (int)numPort.Value;
        var url = ComposeServiceUrl();

        btnTest.Enabled = false;
        lblTestResult.Text = $"正在连接 {host}:{port} …";

        try
        {
            using (var tcp = new TcpClient())
            {
                var connect = tcp.ConnectAsync(host, port);
                if (await Task.WhenAny(connect, Task.Delay(5000)) != connect)
                    throw new TimeoutException("5 秒内无法连接到该端口");
                await connect;
            }

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var wsdlUrl = url.Contains("?") ? url : url + "?wsdl";
            using var response = await http.GetAsync(wsdlUrl);
            var body = await response.Content.ReadAsStringAsync();
            var hasWsdl = body.IndexOf("definitions", StringComparison.OrdinalIgnoreCase) >= 0;

            lblTestResult.Text = hasWsdl
                ? $"连接成功，已取得 WSDL（HTTP {(int)response.StatusCode}）。"
                : $"端口连通，HTTP {(int)response.StatusCode}，但未识别到 WSDL，请核对服务路径。";
        }
        catch (Exception ex)
        {
            lblTestResult.Text = "连接失败：" + ex.Message;
        }
        finally
        {
            btnTest.Enabled = true;
        }
    }

    /// <summary>
    /// 用平台 ProviderInfoQuery 逐个核对检查 / 审核 / 报告医生：
    /// 有编码按编码查、比对姓名；只有姓名按姓名查、补编码。用的是界面上当前的值，不必先保存。
    /// </summary>
    private async void btnVerifyDoctors_Click(object? sender, EventArgs e)
    {
        var options = new InteropOptions();
        ApplyTo(options);
        if (string.IsNullOrWhiteSpace(options.ServiceUrl))
        {
            lblDoctorCheck.Text = "请先在「集成平台」页填写服务器地址。";
            return;
        }

        var doctors = new (string Role, TextBox Name, TextBox Code)[]
        {
            ("检查医生", txtExamDoctorName, txtExamDoctorCode),
            ("审核医生", txtAuditDoctorName, txtAuditDoctorCode),
            ("报告医生", txtReportDoctorName, txtReportDoctorCode)
        };

        btnVerifyDoctors.Enabled = false;
        lblDoctorCheck.Text = "正在查询平台…";
        var report = new StringBuilder();
        var problems = 0;

        try
        {
            using var client = new InteropClient(options);

            foreach (var (role, nameBox, codeBox) in doctors)
            {
                var name = nameBox.Text.Trim();
                var code = codeBox.Text.Trim();
                if (name.Length == 0 && code.Length == 0)
                    continue;

                if (code.Length > 0)
                {
                    var hits = await client.Directory.QueryProvidersAsync(new ProviderQuery { ProviderId = code });
                    var hit = hits.FirstOrDefault(h => string.Equals(h.ProviderId, code, StringComparison.OrdinalIgnoreCase))
                              ?? hits.FirstOrDefault();
                    if (hit is null)
                    {
                        problems++;
                        report.AppendLine($"✗ {role}：平台没有工号 {code}。");
                    }
                    else if (string.Equals(hit.Name, name, StringComparison.Ordinal))
                    {
                        report.AppendLine($"✓ {role}：{name} / {code}（{hit.DeptName} {hit.TitleName}）一致。");
                    }
                    else
                    {
                        problems++;
                        report.AppendLine($"✗ {role}：工号 {code} 在平台是「{hit.Name}」（{hit.DeptName}），界面填的是「{name}」。");
                        if (Ask($"{role}：工号 {code} 在平台登记的姓名是「{hit.Name}」，是否用它替换「{name}」？"))
                            nameBox.Text = hit.Name;
                    }
                }
                else
                {
                    var hits = (await client.Directory.QueryProvidersAsync(new ProviderQuery { ProviderName = name }))
                        .Where(h => string.Equals(h.Name, name, StringComparison.Ordinal))
                        .ToList();
                    if (hits.Count == 1)
                    {
                        report.AppendLine($"✓ {role}：{name} 在平台工号为 {hits[0].ProviderId}（{hits[0].DeptName}），已填入。");
                        codeBox.Text = hits[0].ProviderId;
                    }
                    else if (hits.Count == 0)
                    {
                        problems++;
                        report.AppendLine($"✗ {role}：平台没有姓名为「{name}」的人员。");
                    }
                    else
                    {
                        problems++;
                        report.AppendLine($"? {role}：平台有 {hits.Count} 个「{name}」，请手工填编码：" +
                                          string.Join("；", hits.Select(h => $"{h.ProviderId}（{h.DeptName}）")));
                    }
                }
            }

            if (report.Length == 0)
                report.AppendLine("三个医生都没有填写，无需校验。");

            lblDoctorCheck.Text = problems == 0 ? "医生信息与平台一致。" : $"有 {problems} 处不一致，见提示。";
            MessageBox.Show(this, report.ToString(), "从平台校验医生",
                MessageBoxButtons.OK, problems == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            lblDoctorCheck.Text = "查询失败：" + ex.Message;
            MessageBox.Show(this, ex.Message, "从平台校验医生", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnVerifyDoctors.Enabled = true;
        }
    }

    private bool Ask(string question) =>
        MessageBox.Show(this, question, "从平台校验医生", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void btnDebug_Click(object? sender, EventArgs e)
    {
        // 用界面上当前的值联调，不要求先保存。
        var options = new InteropOptions();
        ApplyTo(options);

        using var form = new FrmInteropTest(options);
        form.ShowDialog(this);
    }

    private void btnSelectReportPhysicalPath_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "选择本地报告目录",
            ShowNewFolderButton = true
        };

        var currentPath = Environment.ExpandEnvironmentVariables(txtReportPhysicalPath.Text.Trim());
        if (!string.IsNullOrWhiteSpace(currentPath) && Directory.Exists(currentPath))
            dialog.SelectedPath = currentPath;

        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtReportPhysicalPath.Text = dialog.SelectedPath;
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e) =>
        txtStoragePassword.UseSystemPasswordChar = !chkShowPassword.Checked;

    // ---------- 辅助 ----------

    private static void SelectOrAdd(ComboBox combo, string value)
    {
        var text = value?.Trim() ?? string.Empty;
        var index = combo.FindStringExact(text);
        if (index < 0 && text.Length > 0)
            index = combo.Items.Add(text);
        combo.SelectedIndex = index < 0 ? 0 : index;
    }

    private static decimal Clamp(int value, NumericUpDown control) =>
        Math.Min(Math.Max(value, control.Minimum), control.Maximum);

    // ---------- 行布局（设计器不能解析辅助方法，所以不放在 InitializeComponent 里） ----------

    private void BuildLayout()
    {
        // 设计器保存时可能给空面板补占位 RowStyle，先清掉再按行添加。
        foreach (var panel in new[] { panelPlatform, panelBusiness, panelStorage })
        {
            panel.Controls.Clear();
            panel.RowStyles.Clear();
            panel.RowCount = 0;
        }

        AddRow(this.panelPlatform, 0, "服务器地址：", this.txtHost);
        AddRow(this.panelPlatform, 1, "端口：", this.numPort);
        AddRow(this.panelPlatform, 2, "服务路径：", this.txtPath);
        AddRow(this.panelPlatform, 3, null, this.chkHttps);
        AddRow(this.panelPlatform, 4, "SOAP 方法名：", this.txtMethodName);
        AddRow(this.panelPlatform, 5, "SOAP 命名空间：", this.txtNamespace);
        AddRow(this.panelPlatform, 6, "SOAP 版本：", this.cboSoapVersion);
        AddRow(this.panelPlatform, 7, "SOAPAction：", this.txtSoapAction);
        AddRow(this.panelPlatform, 8, "接口凭证：", this.txtCertificate);
        AddRow(this.panelPlatform, 9, "调用操作者：", this.txtCallOperator);
        AddRow(this.panelPlatform, 10, "发送方标识：", this.txtSenderId);
        AddRow(this.panelPlatform, 11, "接收方标识：", this.txtReceiverId);
        AddRow(this.panelPlatform, 12, "处理模式：", this.cboProcessingCode);
        AddRow(this.panelPlatform, 13, "超时（秒）：", this.numTimeout);
        AddRow(this.panelPlatform, 14, null, this.chkLogMessages);
        this.panelPlatform.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panelPlatform.RowCount = 16;
        AddRow(this.panelBusiness, 0, "机构代码：", this.txtOrgCode);
        AddRow(this.panelBusiness, 1, "执行科室编码：", this.txtExamDeptCode);
        AddRow(this.panelBusiness, 2, "执行科室名称：", this.txtExamDeptName);
        AddRow(this.panelBusiness, 3, "检查类别代码：", this.txtSubjectClass);
        AddRow(this.panelBusiness, 4, "检查项目：", PairPanel("代码", this.txtExamItemCode, "名称", this.txtExamItemName));
        AddRow(this.panelBusiness, 5, "默认就诊类型：", this.cboVisitType);
        AddRow(this.panelBusiness, 6, "默认查询天数：", this.numQueryDays);
        AddRow(this.panelBusiness, 7, "每页查询条数：", this.numPageSize);
        AddRow(this.panelBusiness, 8, "检查医生：", PairPanel("姓名", this.txtExamDoctorName, "编码", this.txtExamDoctorCode));
        AddRow(this.panelBusiness, 9, "审核医生：", PairPanel("姓名", this.txtAuditDoctorName, "编码", this.txtAuditDoctorCode));
        AddRow(this.panelBusiness, 10, "报告医生：", PairPanel("姓名", this.txtReportDoctorName, "编码", this.txtReportDoctorCode));
        AddRow(this.panelBusiness, 11, null, ButtonPanel(this.btnVerifyDoctors, this.lblDoctorCheck));
        AddRow(this.panelBusiness, 12, "登记状态：", PairPanel("代码", this.txtRegisteredCode, "名称", this.txtRegisteredName));
        AddRow(this.panelBusiness, 13, "取消登记状态：", PairPanel("代码", this.txtCancelledCode, "名称", this.txtCancelledName));
        AddRow(this.panelBusiness, 14, "已出报告状态：", PairPanel("代码", this.txtReportedCode, "名称", this.txtReportedName));
        AddRow(this.panelBusiness, 15, "本地报告目录：", BrowsePanel(this.txtReportPhysicalPath, this.btnSelectReportPhysicalPath));
        this.panelBusiness.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panelBusiness.RowCount = 17;
        AddRow(this.panelStorage, 0, null, this.chkStorageEnabled);
        AddRow(this.panelStorage, 1, "存储中心根目录：", this.txtStorageRoot);
        AddRow(this.panelStorage, 2, "模态子目录：", this.txtStorageModality);
        AddRow(this.panelStorage, 3, "共享账号：", this.txtStorageUser);
        AddRow(this.panelStorage, 4, "共享口令：", this.txtStoragePassword);
        AddRow(this.panelStorage, 5, null, this.chkShowPassword);
        AddRow(this.panelStorage, 6, null, this.chkPreferJpg);
        var lblStorageHint = new System.Windows.Forms.Label();
        lblStorageHint.AutoSize = true;
        lblStorageHint.ForeColor = System.Drawing.SystemColors.GrayText;
        lblStorageHint.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
        lblStorageHint.Text = "报告审核后先上传到  \\\\服务器\\报告存储中心\\模态\\yyyyMMdd\\报告号\\报告文件，\r\n" +
                              "再把该路径通过 SendEcgReport 的 reportPdfurl 推送给集成平台。\r\n" +
                              "口令建议填 %ZOE_STORAGE_PWD% 由系统环境变量提供，不要明文保存。";
        this.panelStorage.Controls.Add(lblStorageHint, 1, 7);
        this.panelStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panelStorage.RowCount = 8;
    }

    /// <summary>在两列表格里加一行：左边标签（可空），右边控件。</summary>
    private static void AddRow(TableLayoutPanel panel, int row, string? label, Control control)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

        if (label is not null)
        {
            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = label,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };
            panel.Controls.Add(lbl, 0, row);
        }

        control.Margin = new Padding(3, 4, 3, 3);
        panel.Controls.Add(control, 1, row);
    }

    /// <summary>「标签 文本框 标签 文本框」一行两组。</summary>
    private static TableLayoutPanel PairPanel(string label1, TextBox text1, string label2, TextBox text2)
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        panel.Controls.Add(new Label { Text = label1, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Margin = new Padding(0) }, 0, 0);
        text1.Dock = DockStyle.Fill;
        text1.Margin = new Padding(0, 1, 6, 1);
        panel.Controls.Add(text1, 1, 0);
        panel.Controls.Add(new Label { Text = label2, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Margin = new Padding(0) }, 2, 0);
        text2.Dock = DockStyle.Fill;
        text2.Margin = new Padding(0, 1, 0, 1);
        panel.Controls.Add(text2, 3, 0);
        return panel;
    }

    /// <summary>「文本框 + 选择目录按钮」一行。</summary>
    /// <summary>「按钮 + 结果文字」一行。</summary>
    private static TableLayoutPanel ButtonPanel(Button button, Label label)
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        button.Margin = new Padding(0, 1, 6, 1);
        panel.Controls.Add(button, 0, 0);
        label.Margin = new Padding(0);
        panel.Controls.Add(label, 1, 0);
        return panel;
    }

    private static TableLayoutPanel BrowsePanel(TextBox text, Button button)
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        text.Dock = DockStyle.Fill;
        text.Margin = new Padding(0, 1, 6, 1);
        panel.Controls.Add(text, 0, 0);
        button.Dock = DockStyle.Fill;
        button.Margin = new Padding(0);
        panel.Controls.Add(button, 1, 0);
        return panel;
    }
}
