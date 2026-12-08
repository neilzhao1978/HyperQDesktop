using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// Checks the shared Stress and Rest soft-license counters and pops a native Windows tray/toast
    /// notification at most once per calendar day when either counter is below the configured threshold.
    /// Coordinates with HyperQAnalysisAgent via %ProgramData%\BSP\HyperQ\license_notify_date.txt so the
    /// user never receives duplicate daily popups.
    /// </summary>
    internal static class LowLicenseNotifier
    {
        public const string ThresholdKey = "LicenseLowThreshold";
        public const int DefaultThreshold = 20;
        public const int MaxThreshold = 9999;

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(LowLicenseNotifier));
        private static readonly global::CommonUtils.Version StressVersion = new global::CommonUtils.Version("3.1.1");
        private static readonly global::CommonUtils.Version RestVersion = new global::CommonUtils.Version("2.0.4");

        private static Timer _timer;
        private static NotifyIcon _notifyIcon;

        public static string StampFilePath
        {
            get
            {
                string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                if (string.IsNullOrWhiteSpace(programData))
                {
                    programData = @"C:\ProgramData";
                }
                return Path.Combine(programData, "BSP", "HyperQ", "license_notify_date.txt");
            }
        }

        public static int GetThreshold(Configuration cfg = null)
        {
            string raw = null;
            if (cfg != null)
            {
                raw = cfg.AppSettings.Settings[ThresholdKey]?.Value;
            }
            if (raw == null)
            {
                raw = ConfigurationManager.AppSettings[ThresholdKey];
            }
            int value;
            if (!int.TryParse((raw ?? "").Trim(), out value))
            {
                return DefaultThreshold;
            }
            if (value < 0)
            {
                return 0;
            }
            if (value > MaxThreshold)
            {
                return MaxThreshold;
            }
            return value;
        }

        public static void Start()
        {
            Stop();
            _timer = new Timer();
            // Short initial delay so the main window is shown before the first check.
            _timer.Interval = 2500;
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        public static void Stop()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= OnTimerTick;
                _timer.Dispose();
                _timer = null;
            }
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _notifyIcon = null;
            }
        }

        public static void CheckNow()
        {
            try
            {
                int threshold = GetThreshold();
                if (threshold <= 0)
                {
                    return;
                }

                string message = BuildLowLicenseMessage(threshold);
                if (string.IsNullOrEmpty(message))
                {
                    return;
                }

                if (!TryClaimDailyNotification())
                {
                    return;
                }

                ShowWindowsNotification("HyperQ 授权余量提醒", message);
                _log.Warn("Low-license Windows notification shown: " + message);
            }
            catch (Exception ex)
            {
                _log.Warn("Low-license check failed: " + ex.Message);
            }
        }

        private static void OnTimerTick(object sender, EventArgs e)
        {
            if (_timer != null && _timer.Interval != 60000)
            {
                _timer.Interval = 60000;
            }
            CheckNow();
        }

        private static string BuildLowLicenseMessage(int threshold)
        {
            List<string> parts = new List<string>();

            bool stressOk;
            int stressCount = global::License.RegistryHelper.GetTestCounter(global::License.ProductType.Stress, StressVersion, out stressOk);
            if (stressOk && stressCount >= 0 && stressCount < threshold)
            {
                parts.Add("运动分析剩余 " + stressCount + " 次");
            }

            bool restOk;
            int restCount = global::License.RegistryHelper.GetTestCounter(global::License.ProductType.Rest, RestVersion, out restOk);
            if (restOk && restCount >= 0 && restCount < threshold)
            {
                parts.Add("静息分析剩余 " + restCount + " 次");
            }

            if (parts.Count == 0)
            {
                return null;
            }

            return string.Join("，", parts) + "（低于提醒阈值 " + threshold + " 次），请及时联系补充授权。";
        }

        private static bool TryClaimDailyNotification()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string path = StampFilePath;
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                using (var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                {
                    using (var reader = new StreamReader(fs, Encoding.UTF8, true, 128, true))
                    {
                        string existing = (reader.ReadToEnd() ?? "").Trim();
                        if (string.Equals(existing, today, StringComparison.Ordinal))
                        {
                            return false;
                        }
                    }
                    fs.SetLength(0);
                    fs.Position = 0;
                    byte[] bytes = Encoding.UTF8.GetBytes(today);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Flush();
                    return true;
                }
            }
            catch (IOException)
            {
                // Another process (e.g. HyperQAnalysisAgent) is updating the stamp right now.
                return false;
            }
            catch (Exception ex)
            {
                _log.Warn("Cannot update daily license notification stamp: " + ex.Message);
                return false;
            }
        }

        private static void ShowWindowsNotification(string title, string message)
        {
            if (_notifyIcon == null)
            {
                Icon icon = null;
                try
                {
                    icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
                catch
                {
                }
                _notifyIcon = new NotifyIcon
                {
                    Icon = icon ?? SystemIcons.Warning,
                    Text = "HyperQ 授权提醒",
                    Visible = true
                };
            }
            _notifyIcon.Visible = true;
            _notifyIcon.ShowBalloonTip(10000, title, message, ToolTipIcon.Warning);
        }
    }
}
