using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Forms;

public partial class FrmInterfaceConfig : Form
{
    private const string DefaultReportPhysicalPath = @"C:\inetpub\wwwroot\hyperQReport";
    private const string OldDefaultReportPhysicalPath = @"D:\IIS\ecgreport";
    private const string OldDefaultReportUrlPrefix = "http://127.0.0.1/ecgreport";

    private readonly InterfaceConfig _config;

    public FrmInterfaceConfig() : this(new InterfaceConfig())
    {
    }

    public FrmInterfaceConfig(InterfaceConfig config)
    {
        _config = config;
        InitializeComponent();
        LoadConfig();
    }

    private void LoadConfig()
    {
        txtConnectionString.Text = _config.SqlServerConnectionString;
        txtDeviceType.Text = _config.DeviceType;
        txtRegisterApiUrl.Text = _config.RegisterStatusApiUrl;
        txtReportPhysicalPath.Text = GetDisplayReportPhysicalPath(_config.ReportPhysicalPath);
        txtReportUrlPrefix.Text = GetDisplayReportUrlPrefix(_config.ReportUrlPrefix);
        numPolling.Value = _config.PollingIntervalSeconds;
        numPageSize.Value = Math.Max(_config.PageSize, 1);
        txtExamDoctorName.Text = _config.ExamDoctorName;
        txtExamDoctorCode.Text = _config.ExamDoctorCode;
        txtAuditDoctorName.Text = _config.AuditDoctorName;
        txtAuditDoctorCode.Text = _config.AuditDoctorCode;
        txtReportDoctorName.Text = _config.ReportDoctorName;
        txtReportDoctorCode.Text = _config.ReportDoctorCode;
        chkUseHttpRegister.Checked = _config.UseHttpRegisterStatus;
        chkUseMock.Checked = _config.UseMockRepository;
    }

    private void SaveConfig()
    {
        var deviceTypes = InterfaceConfig.ParseDeviceTypes(txtDeviceType.Text);
        if (deviceTypes.Count == 0)
        {
            MessageBox.Show("设备类型不能为空，多个设备类型之间用\";\"分隔。", "提示");
            return;
        }

        _config.SqlServerConnectionString = txtConnectionString.Text.Trim();
        _config.DeviceType = string.Join(";", deviceTypes);
        _config.RegisterStatusApiUrl = txtRegisterApiUrl.Text.Trim();
        _config.ReportPhysicalPath = txtReportPhysicalPath.Text.Trim();
        _config.ReportUrlPrefix = txtReportUrlPrefix.Text.Trim();
        _config.PollingIntervalSeconds = Convert.ToInt32(numPolling.Value);
        _config.PageSize = Convert.ToInt32(numPageSize.Value);
        _config.ExamDoctorName = txtExamDoctorName.Text.Trim();
        _config.ExamDoctorCode = txtExamDoctorCode.Text.Trim();
        _config.AuditDoctorName = txtAuditDoctorName.Text.Trim();
        _config.AuditDoctorCode = txtAuditDoctorCode.Text.Trim();
        _config.ReportDoctorName = txtReportDoctorName.Text.Trim();
        _config.ReportDoctorCode = txtReportDoctorCode.Text.Trim();
        _config.UseHttpRegisterStatus = chkUseHttpRegister.Checked;
        _config.UseMockRepository = chkUseMock.Checked;
        _config.Save("appsettings.json");
        MessageBox.Show("配置已保存。重启程序后完整生效。", "提示");
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        SaveConfig();
    }

    private void btnSelectReportPhysicalPath_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "选择报告物理目录",
            ShowNewFolderButton = true
        };

        var currentPath = Environment.ExpandEnvironmentVariables(txtReportPhysicalPath.Text.Trim());
        if (!string.IsNullOrWhiteSpace(currentPath) && Directory.Exists(currentPath))
        {
            dialog.SelectedPath = currentPath;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtReportPhysicalPath.Text = dialog.SelectedPath;
        }
    }

    private void btnInstallIis_Click(object? sender, EventArgs e)
    {
        if (IsIisInstalled())
        {
            MessageBox.Show("IIS 已安装。", "提示");
            return;
        }

        var confirm = MessageBox.Show(
            "未检测到 IIS。是否以管理员权限安装 IIS 和静态内容支持？",
            "安装/检查 IIS",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "dism.exe",
                Arguments = "/Online /Enable-Feature /FeatureName:IIS-WebServerRole /FeatureName:IIS-WebServer /FeatureName:IIS-CommonHttpFeatures /FeatureName:IIS-StaticContent /All /NoRestart",
                UseShellExecute = true,
                Verb = "runas"
            });

            MessageBox.Show("已启动 IIS 安装程序。请在管理员确认窗口中允许，并等待安装完成。", "提示");
        }
        catch (Exception ex)
        {
            MessageBox.Show("启动 IIS 安装失败：" + ex.Message, "错误");
        }
    }

    private void lnkManual_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        var manualUrl = txtReportUrlPrefix.Text.Trim().TrimEnd('/') + "/index.html";
        if (string.IsNullOrWhiteSpace(txtReportUrlPrefix.Text))
        {
            manualUrl = GetDisplayReportUrlPrefix(string.Empty).TrimEnd('/') + "/index.html";
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = manualUrl,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("打开使用手册失败：" + ex.Message, "错误");
        }
    }

    private static bool IsIisInstalled()
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dism.exe",
                    Arguments = "/Online /Get-FeatureInfo /FeatureName:IIS-WebServerRole",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            output += process.StandardError.ReadToEnd();
            process.WaitForExit();

            return IsDismFeatureEnabled(output);
        }
        catch
        {
            return false;
        }
    }

    private static bool IsDismFeatureEnabled(string dismOutput)
    {
        var lines = dismOutput.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("State", StringComparison.OrdinalIgnoreCase) &&
                !trimmed.StartsWith("状态", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return trimmed.IndexOf("Enabled", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   trimmed.Contains("已启用");
        }

        return false;
    }

    private static string GetDisplayReportPhysicalPath(string configuredPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath) ||
            string.Equals(configuredPath.Trim(), OldDefaultReportPhysicalPath, StringComparison.OrdinalIgnoreCase))
        {
            return DefaultReportPhysicalPath;
        }

        return configuredPath;
    }

    private static string GetDisplayReportUrlPrefix(string configuredUrl)
    {
        var localIp = GetLocalIPv4Address();
        var defaultUrl = $"http://{localIp}/hyperQReport";
        if (string.IsNullOrWhiteSpace(configuredUrl) ||
            string.Equals(configuredUrl.Trim(), OldDefaultReportUrlPrefix, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(configuredUrl.Trim(), "http://127.0.0.1/hyperQReport", StringComparison.OrdinalIgnoreCase))
        {
            return defaultUrl;
        }

        return configuredUrl;
    }

    private static string GetLocalIPv4Address()
    {
        try
        {
            foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (networkInterface.OperationalStatus != OperationalStatus.Up ||
                    networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                {
                    continue;
                }

                foreach (var address in networkInterface.GetIPProperties().UnicastAddresses)
                {
                    if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                    {
                        continue;
                    }

                    var ip = address.Address;
                    if (IPAddress.IsLoopback(ip) || ip.ToString().StartsWith("169.254.", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    return ip.ToString();
                }
            }
        }
        catch
        {
            // Fall back below.
        }

        return "127.0.0.1";
    }

    private void FrmInterfaceConfig_Load(object sender, EventArgs e)
    {

    }
}
