using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace BspUniform1
{
    internal sealed class UploadAgentStatus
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

    internal sealed class UploadAgentActionResult
    {
        public bool Succeeded { get; set; }
        public bool Cancelled { get; set; }
        public int ExitCode { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Inspects and controls the HyperQUploadAgent Windows service and its installer scripts.
    /// </summary>
    internal static class UploadAgentManager
    {
        public const string ServiceName = "HyperQUploadAgent";
        private const string ServiceRegistryKey = @"SYSTEM\CurrentControlSet\Services\" + ServiceName;
        private const string UninstallRegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + ServiceName;
        private const string DefaultWebUiUrl = "http://127.0.0.1:9001/";
        private const int ErrorCancelled = 1223;

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(UploadAgentManager));

        public static UploadAgentStatus GetStatus()
        {
            var status = new UploadAgentStatus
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

        public static UploadAgentActionResult Install(string installScriptPath)
        {
            if (string.IsNullOrEmpty(installScriptPath) || !File.Exists(installScriptPath))
            {
                return new UploadAgentActionResult
                {
                    Succeeded = false,
                    Message = "未找到自动上传工具安装脚本（install.ps1）。"
                };
            }

            string args = string.Format("-NoProfile -ExecutionPolicy Bypass -File \"{0}\" -NoBrowser", installScriptPath);
            _log.Info("Installing Upload Agent via: " + installScriptPath);
            UploadAgentActionResult result = RunElevatedPowerShell(args, Path.GetDirectoryName(installScriptPath));
            if (result.Cancelled)
            {
                return result;
            }
            if (result.ExitCode == 0)
            {
                result.Succeeded = true;
                result.Message = "自动上传工具安装成功，服务已启动。";
            }
            else if (result.ExitCode == 2)
            {
                result.Succeeded = true;
                result.Message = "自动上传工具已安装，但管理页面暂未响应，请稍后刷新状态。";
            }
            else
            {
                result.Succeeded = false;
                result.Message = "安装未完成（退出代码 " + result.ExitCode + "）。";
            }
            return result;
        }

        public static UploadAgentActionResult Uninstall(string uninstallScriptPath)
        {
            if (string.IsNullOrEmpty(uninstallScriptPath) || !File.Exists(uninstallScriptPath))
            {
                return new UploadAgentActionResult
                {
                    Succeeded = false,
                    Message = "未找到自动上传工具卸载脚本（uninstall.ps1）。"
                };
            }

            string args = string.Format("-NoProfile -ExecutionPolicy Bypass -File \"{0}\"", uninstallScriptPath);
            _log.Info("Uninstalling Upload Agent via: " + uninstallScriptPath);
            UploadAgentActionResult result = RunElevatedPowerShell(args, Path.GetDirectoryName(uninstallScriptPath));
            if (result.Cancelled)
            {
                return result;
            }
            if (result.ExitCode == 0)
            {
                result.Succeeded = true;
                result.Message = "自动上传工具已卸载。";
            }
            else
            {
                result.Succeeded = false;
                result.Message = "卸载未完成（退出代码 " + result.ExitCode + "）。";
            }
            return result;
        }

        public static UploadAgentActionResult EnableService()
        {
            const string script =
                "$ErrorActionPreference = 'Stop'; " +
                "& sc.exe config HyperQUploadAgent start= delayed-auto | Out-Null; " +
                "if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }; " +
                "$svc = Get-Service -Name HyperQUploadAgent; " +
                "if ($svc.Status -ne 'Running') { Start-Service -Name HyperQUploadAgent; $svc.WaitForStatus('Running', [TimeSpan]::FromSeconds(30)) }";
            _log.Info("Enabling and starting service " + ServiceName);
            UploadAgentActionResult result = RunElevatedPowerShell("-NoProfile -Command \"" + script + "\"", null);
            if (result.Cancelled)
            {
                return result;
            }
            result.Succeeded = result.ExitCode == 0;
            result.Message = result.Succeeded
                ? "自动上传服务已启用并启动。"
                : "启用服务失败（退出代码 " + result.ExitCode + "）。";
            return result;
        }

        public static UploadAgentActionResult DisableService()
        {
            const string script =
                "$ErrorActionPreference = 'Stop'; " +
                "$svc = Get-Service -Name HyperQUploadAgent -ErrorAction SilentlyContinue; " +
                "if ($svc -and $svc.Status -ne 'Stopped') { Stop-Service -Name HyperQUploadAgent -Force; $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(30)) }; " +
                "& sc.exe config HyperQUploadAgent start= disabled | Out-Null; " +
                "exit $LASTEXITCODE";
            _log.Info("Stopping and disabling service " + ServiceName);
            UploadAgentActionResult result = RunElevatedPowerShell("-NoProfile -Command \"" + script + "\"", null);
            if (result.Cancelled)
            {
                return result;
            }
            result.Succeeded = result.ExitCode == 0;
            result.Message = result.Succeeded
                ? "自动上传服务已停止并禁用。"
                : "禁用服务失败（退出代码 " + result.ExitCode + "）。";
            return result;
        }

        public static void OpenWebUi(string url)
        {
            string target = string.IsNullOrWhiteSpace(url) ? DefaultWebUiUrl : url;
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }

        private static UploadAgentActionResult RunElevatedPowerShell(string arguments, string workingDirectory)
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
                        return new UploadAgentActionResult { Succeeded = false, ExitCode = -1, Message = "无法启动 PowerShell。" };
                    }
                    proc.WaitForExit();
                    return new UploadAgentActionResult { ExitCode = proc.ExitCode };
                }
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
            {
                _log.Info("User cancelled UAC elevation for Upload Agent operation.");
                return new UploadAgentActionResult
                {
                    Succeeded = false,
                    Cancelled = true,
                    ExitCode = ErrorCancelled,
                    Message = "已取消管理员授权，操作未执行。"
                };
            }
            catch (Exception ex)
            {
                _log.Error("Upload Agent operation failed.", ex);
                return new UploadAgentActionResult
                {
                    Succeeded = false,
                    ExitCode = -1,
                    Message = "操作失败：" + ex.Message
                };
            }
        }

        private static void ReadRegistryMetadata(UploadAgentStatus status)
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

        private static string FindInstallerDirectory()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                // Shipped package layout: HyperBio HyperQ Analyzer\System\ -> ..\upload-agent\
                Path.GetFullPath(Path.Combine(baseDir, @"..\upload-agent")),
                // Adjacent folder next to the launcher
                Path.GetFullPath(Path.Combine(baseDir, "upload-agent")),
                // Dev checkout layout: BspUniform1\BspUniform1\bin\x64\<Config>\net48\ -> ..\..\..\..\..\upload-agent\installer
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\..\..\upload-agent\installer"))
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(Path.Combine(candidate, "install.ps1")) &&
                    File.Exists(Path.Combine(candidate, "upload-agent.exe")))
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

        private static string ParseWebUiUrl(string imagePath)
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
