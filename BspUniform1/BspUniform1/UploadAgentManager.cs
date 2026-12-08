using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace BspUniform1
{
    internal sealed class AgentServiceStatus
    {
        public bool IsInstalled { get; set; }
        public ServiceControllerStatus? ServiceStatus { get; set; }
        public bool IsDisabled { get; set; }
        public string ImagePath { get; set; }
        public string InstallLocation { get; set; }
        public string WebUiUrl { get; set; }
        public string InstallScriptPath { get; set; }
        public string UninstallScriptPath { get; set; }

        public bool IsRunning => IsInstalled && ServiceStatus == ServiceControllerStatus.Running;
        public bool CanInstall => !string.IsNullOrEmpty(InstallScriptPath) && File.Exists(InstallScriptPath);
        public bool CanUninstall => IsInstalled && !string.IsNullOrEmpty(UninstallScriptPath) && File.Exists(UninstallScriptPath);
    }

    internal sealed class AgentActionResult
    {
        public bool Succeeded { get; set; }
        public bool Cancelled { get; set; }
        public int ExitCode { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Inspects and controls a HyperQ Windows agent service (HyperQUploadAgent / HyperQAnalysisAgent)
    /// and its PowerShell installer scripts.
    /// </summary>
    internal sealed class AgentServiceManager
    {
        private const int ErrorCancelled = 1223;
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(AgentServiceManager));

        public static readonly AgentServiceManager UploadAgent = new AgentServiceManager(
            serviceName: "HyperQUploadAgent",
            folderName: "upload-agent",
            exeName: "upload-agent.exe",
            defaultWebUiUrl: "http://127.0.0.1:9001/",
            toolLabel: "自动上传工具",
            serviceLabel: "自动上传服务",
            linkLauncherConfig: false);

        public static readonly AgentServiceManager AnalysisAgent = new AgentServiceManager(
            serviceName: "HyperQAnalysisAgent",
            folderName: "analysis-agent",
            exeName: "analysis-agent.exe",
            defaultWebUiUrl: "http://127.0.0.1:9002/",
            toolLabel: "自动分析工具",
            serviceLabel: "自动分析服务",
            linkLauncherConfig: true);

        public string ServiceName { get; }
        public string FolderName { get; }
        public string ExeName { get; }
        public string DefaultWebUiUrl { get; }
        public string ToolLabel { get; }
        public string ServiceLabel { get; }
        public bool LinkLauncherConfig { get; }

        private string ServiceRegistryKey => @"SYSTEM\CurrentControlSet\Services\" + ServiceName;
        private string UninstallRegistryKey => @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + ServiceName;

        private AgentServiceManager(string serviceName, string folderName, string exeName,
            string defaultWebUiUrl, string toolLabel, string serviceLabel, bool linkLauncherConfig)
        {
            ServiceName = serviceName;
            FolderName = folderName;
            ExeName = exeName;
            DefaultWebUiUrl = defaultWebUiUrl;
            ToolLabel = toolLabel;
            ServiceLabel = serviceLabel;
            LinkLauncherConfig = linkLauncherConfig;
        }

        public AgentServiceStatus GetStatus()
        {
            var status = new AgentServiceStatus
            {
                WebUiUrl = DefaultWebUiUrl
            };

            string installerDir = FindInstallerDirectory();
            if (!string.IsNullOrEmpty(installerDir))
            {
                string installScript = Path.Combine(installerDir, "install.ps1");
                if (File.Exists(installScript))
                {
                    status.InstallScriptPath = installScript;
                }
            }

            try
            {
                using (var sc = new ServiceController(ServiceName))
                {
                    status.ServiceStatus = sc.Status;
                    status.IsInstalled = true;
                }
            }
            catch (InvalidOperationException)
            {
                status.IsInstalled = false;
            }
            catch (Win32Exception)
            {
                status.IsInstalled = false;
            }

            ReadRegistryMetadata(status);

            string installedUninstall = !string.IsNullOrEmpty(status.InstallLocation)
                ? Path.Combine(status.InstallLocation, "uninstall.ps1")
                : null;
            if (!string.IsNullOrEmpty(installedUninstall) && File.Exists(installedUninstall))
            {
                status.UninstallScriptPath = installedUninstall;
            }
            else if (!string.IsNullOrEmpty(installerDir))
            {
                string fallbackUninstall = Path.Combine(installerDir, "uninstall.ps1");
                if (File.Exists(fallbackUninstall))
                {
                    status.UninstallScriptPath = fallbackUninstall;
                }
            }

            return status;
        }

        public AgentActionResult Install(string installScriptPath)
        {
            if (string.IsNullOrEmpty(installScriptPath) || !File.Exists(installScriptPath))
            {
                return new AgentActionResult
                {
                    Succeeded = false,
                    Message = "未找到" + ToolLabel + "安装脚本（install.ps1）。"
                };
            }

            string args = string.Format("-NoProfile -ExecutionPolicy Bypass -File \"{0}\" -NoBrowser", installScriptPath);
            if (LinkLauncherConfig)
            {
                string bspConfig = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
                if (!string.IsNullOrEmpty(bspConfig) && File.Exists(bspConfig))
                {
                    args += string.Format(" -BspConfig \"{0}\"", Path.GetFullPath(bspConfig));
                }
                try
                {
                    string sid = WindowsIdentity.GetCurrent()?.User?.Value;
                    if (!string.IsNullOrEmpty(sid) && !string.Equals(sid, "S-1-5-18", StringComparison.OrdinalIgnoreCase))
                    {
                        args += string.Format(" -UserSid \"{0}\"", sid);
                    }
                }
                catch
                {
                }
            }
            _log.Info("Installing " + ServiceName + " via: " + installScriptPath);
            AgentActionResult result = RunElevatedPowerShell(args, Path.GetDirectoryName(installScriptPath));
            if (result.Cancelled)
            {
                return result;
            }
            if (result.ExitCode == 0)
            {
                result.Succeeded = true;
                result.Message = ToolLabel + "安装成功，服务已启动。";
            }
            else if (result.ExitCode == 2)
            {
                result.Succeeded = true;
                result.Message = ToolLabel + "已安装，但管理页面暂未响应，请稍后刷新状态。";
            }
            else
            {
                result.Succeeded = false;
                result.Message = "安装未完成（退出代码 " + result.ExitCode + "）。";
            }
            return result;
        }

        public AgentActionResult Uninstall(string uninstallScriptPath)
        {
            if (string.IsNullOrEmpty(uninstallScriptPath) || !File.Exists(uninstallScriptPath))
            {
                return new AgentActionResult
                {
                    Succeeded = false,
                    Message = "未找到" + ToolLabel + "卸载脚本（uninstall.ps1）。"
                };
            }

            string args = string.Format("-NoProfile -ExecutionPolicy Bypass -File \"{0}\"", uninstallScriptPath);
            _log.Info("Uninstalling " + ServiceName + " via: " + uninstallScriptPath);
            AgentActionResult result = RunElevatedPowerShell(args, Path.GetDirectoryName(uninstallScriptPath));
            if (result.Cancelled)
            {
                return result;
            }
            if (result.ExitCode == 0)
            {
                result.Succeeded = true;
                result.Message = ToolLabel + "已卸载。";
            }
            else
            {
                result.Succeeded = false;
                result.Message = "卸载未完成（退出代码 " + result.ExitCode + "）。";
            }
            return result;
        }

        public AgentActionResult EnableService()
        {
            string script =
                "$ErrorActionPreference = 'Stop'; " +
                "& sc.exe config " + ServiceName + " start= delayed-auto | Out-Null; " +
                "if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }; " +
                "$svc = Get-Service -Name " + ServiceName + "; " +
                "if ($svc.Status -ne 'Running') { Start-Service -Name " + ServiceName + "; $svc.WaitForStatus('Running', [TimeSpan]::FromSeconds(30)) }";
            _log.Info("Enabling and starting service " + ServiceName);
            AgentActionResult result = RunElevatedPowerShell("-NoProfile -Command \"" + script + "\"", null);
            if (result.Cancelled)
            {
                return result;
            }
            result.Succeeded = result.ExitCode == 0;
            result.Message = result.Succeeded
                ? ServiceLabel + "已启用并启动。"
                : "启用服务失败（退出代码 " + result.ExitCode + "）。";
            return result;
        }

        public AgentActionResult DisableService()
        {
            string script =
                "$ErrorActionPreference = 'Stop'; " +
                "$svc = Get-Service -Name " + ServiceName + " -ErrorAction SilentlyContinue; " +
                "if ($svc -and $svc.Status -ne 'Stopped') { Stop-Service -Name " + ServiceName + " -Force; $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(30)) }; " +
                "& sc.exe config " + ServiceName + " start= disabled | Out-Null; " +
                "exit $LASTEXITCODE";
            _log.Info("Stopping and disabling service " + ServiceName);
            AgentActionResult result = RunElevatedPowerShell("-NoProfile -Command \"" + script + "\"", null);
            if (result.Cancelled)
            {
                return result;
            }
            result.Succeeded = result.ExitCode == 0;
            result.Message = result.Succeeded
                ? ServiceLabel + "已停止并禁用。"
                : "禁用服务失败（退出代码 " + result.ExitCode + "）。";
            return result;
        }

        public void OpenWebUi(string url)
        {
            string target = string.IsNullOrWhiteSpace(url) ? DefaultWebUiUrl : url;
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }

        private AgentActionResult RunElevatedPowerShell(string arguments, string workingDirectory)
        {
            string powershell = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                @"WindowsPowerShell\v1.0\powershell.exe");
            if (!File.Exists(powershell))
            {
                powershell = "powershell.exe";
            }

            var psi = new ProcessStartInfo
            {
                FileName = powershell,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };
            if (!string.IsNullOrEmpty(workingDirectory) && Directory.Exists(workingDirectory))
            {
                psi.WorkingDirectory = workingDirectory;
            }

            try
            {
                using (Process proc = Process.Start(psi))
                {
                    if (proc == null)
                    {
                        return new AgentActionResult { Succeeded = false, ExitCode = -1, Message = "无法启动 PowerShell。" };
                    }
                    proc.WaitForExit();
                    return new AgentActionResult { ExitCode = proc.ExitCode };
                }
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
            {
                _log.Info("User cancelled UAC elevation for " + ServiceName + " operation.");
                return new AgentActionResult
                {
                    Succeeded = false,
                    Cancelled = true,
                    ExitCode = ErrorCancelled,
                    Message = "已取消管理员授权，操作未执行。"
                };
            }
            catch (Exception ex)
            {
                _log.Error(ServiceName + " operation failed.", ex);
                return new AgentActionResult
                {
                    Succeeded = false,
                    ExitCode = -1,
                    Message = "操作失败：" + ex.Message
                };
            }
        }

        private void ReadRegistryMetadata(AgentServiceStatus status)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(ServiceRegistryKey, false))
                {
                    if (key != null)
                    {
                        object startVal = key.GetValue("Start");
                        if (startVal is int startInt)
                        {
                            status.IsDisabled = startInt == 4;
                        }
                        string imagePath = key.GetValue("ImagePath") as string;
                        status.ImagePath = imagePath;
                        status.WebUiUrl = ParseWebUiUrl(imagePath);
                        string exePath = ExtractExecutablePath(imagePath);
                        if (!string.IsNullOrEmpty(exePath))
                        {
                            status.InstallLocation = Path.GetDirectoryName(exePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Failed to read service registry metadata for " + ServiceName, ex);
            }

            if (string.IsNullOrEmpty(status.InstallLocation))
            {
                try
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(UninstallRegistryKey, false))
                    {
                        if (key != null)
                        {
                            status.InstallLocation = key.GetValue("InstallLocation") as string;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        private string FindInstallerDirectory()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                // Shipped package layout: HyperBio HyperQ Analyzer\System\ -> ..\<folderName>\
                Path.GetFullPath(Path.Combine(baseDir, "..", FolderName)),
                // Adjacent folder next to the launcher
                Path.GetFullPath(Path.Combine(baseDir, FolderName)),
                // Dev checkout layout
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\..\..", FolderName, "installer"))
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(Path.Combine(candidate, "install.ps1")) &&
                    File.Exists(Path.Combine(candidate, ExeName)))
                {
                    return candidate;
                }
            }
            return null;
        }

        private static string ExtractExecutablePath(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return null;
            }
            string trimmed = imagePath.Trim();
            if (trimmed.StartsWith("\"", StringComparison.Ordinal))
            {
                int closing = trimmed.IndexOf('"', 1);
                return closing > 1 ? trimmed.Substring(1, closing - 1) : null;
            }
            int space = trimmed.IndexOf(' ');
            return space > 0 ? trimmed.Substring(0, space) : trimmed;
        }

        private string ParseWebUiUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return DefaultWebUiUrl;
            }
            Match match = Regex.Match(imagePath, @"(?:^|\s)-listen(?:=|\s+)""?([^\s""]+)""?", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                return DefaultWebUiUrl;
            }
            string listen = match.Groups[1].Value.Trim();
            if (listen.StartsWith(":", StringComparison.Ordinal))
            {
                return "http://127.0.0.1" + listen + "/";
            }
            if (listen.StartsWith("0.0.0.0:", StringComparison.Ordinal))
            {
                return "http://127.0.0.1:" + listen.Substring("0.0.0.0:".Length) + "/";
            }
            if (listen.StartsWith("[::]:", StringComparison.Ordinal))
            {
                return "http://127.0.0.1:" + listen.Substring("[::]:".Length) + "/";
            }
            return "http://" + listen.TrimEnd('/') + "/";
        }
    }
}
