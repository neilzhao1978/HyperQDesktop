using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Forms;

public class FrmInterfaceConfig : Form
{
    private readonly InterfaceConfig _config;
    private TextBox txtConnectionString = null!;
    private TextBox txtDeviceType = null!;
    private TextBox txtRegisterApiUrl = null!;
    private TextBox txtReportPhysicalPath = null!;
    private TextBox txtReportUrlPrefix = null!;
    private NumericUpDown numPolling = null!;
    private CheckBox chkUseHttpRegister = null!;
    private CheckBox chkUseMock = null!;

    public FrmInterfaceConfig(InterfaceConfig config)
    {
        _config = config;
        InitializeComponent();
        LoadConfig();
    }

    private void InitializeComponent()
    {
        Text = "接口配置";
        Width = 760;
        Height = 430;
        StartPosition = FormStartPosition.CenterParent;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            Padding = new Padding(12)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        txtConnectionString = AddRow(panel, 0, "数据库连接串：");
        txtDeviceType = AddRow(panel, 1, "设备类型dysb：");
        txtRegisterApiUrl = AddRow(panel, 2, "登记接口地址：");
        txtReportPhysicalPath = AddRow(panel, 3, "报告物理目录：");
        txtReportUrlPrefix = AddRow(panel, 4, "报告URL前缀：");

        panel.Controls.Add(new Label { Text = "轮询间隔秒：", TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill }, 0, 5);
        numPolling = new NumericUpDown { Minimum = 5, Maximum = 3600, Dock = DockStyle.Fill };
        panel.Controls.Add(numPolling, 1, 5);

        chkUseHttpRegister = new CheckBox { Text = "使用HTTP接口回传登记状态", Dock = DockStyle.Fill };
        panel.Controls.Add(new Label(), 0, 6);
        panel.Controls.Add(chkUseHttpRegister, 1, 6);

        chkUseMock = new CheckBox { Text = "使用Mock数据演示，不连接真实数据库", Dock = DockStyle.Fill };
        panel.Controls.Add(new Label(), 0, 7);
        panel.Controls.Add(chkUseMock, 1, 7);

        var btnSave = new Button { Text = "保存", Width = 100, Height = 32, Anchor = AnchorStyles.Right };
        btnSave.Click += (_, _) => SaveConfig();
        panel.Controls.Add(new Label(), 0, 8);
        panel.Controls.Add(btnSave, 1, 8);

        Controls.Add(panel);
    }

    private static TextBox AddRow(TableLayoutPanel panel, int row, string label)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        panel.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill }, 0, row);
        var textBox = new TextBox { Dock = DockStyle.Fill };
        panel.Controls.Add(textBox, 1, row);
        return textBox;
    }

    private void LoadConfig()
    {
        txtConnectionString.Text = _config.ConnectionString;
        txtDeviceType.Text = _config.DeviceType;
        txtRegisterApiUrl.Text = _config.RegisterStatusApiUrl;
        txtReportPhysicalPath.Text = _config.ReportPhysicalPath;
        txtReportUrlPrefix.Text = _config.ReportUrlPrefix;
        numPolling.Value = _config.PollingIntervalSeconds;
        chkUseHttpRegister.Checked = _config.UseHttpRegisterStatus;
        chkUseMock.Checked = _config.UseMockRepository;
    }

    private void SaveConfig()
    {
        _config.ConnectionString = txtConnectionString.Text.Trim();
        _config.DeviceType = txtDeviceType.Text.Trim();
        _config.RegisterStatusApiUrl = txtRegisterApiUrl.Text.Trim();
        _config.ReportPhysicalPath = txtReportPhysicalPath.Text.Trim();
        _config.ReportUrlPrefix = txtReportUrlPrefix.Text.Trim();
        _config.PollingIntervalSeconds = Convert.ToInt32(numPolling.Value);
        _config.UseHttpRegisterStatus = chkUseHttpRegister.Checked;
        _config.UseMockRepository = chkUseMock.Checked;
        _config.Save("appsettings.json");
        MessageBox.Show("配置已保存。重启程序后完整生效。", "提示");
        DialogResult = DialogResult.OK;
        Close();
    }
}
