using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using GUIUtils;
using log4net;

namespace HyperQAnalysisRest
{
	// The analyzer runs only when started while a user is logged in to the launcher
	// (BspUniform1). The launcher publishes the login when it succeeds and withdraws it when it
	// exits (BspUniform1's LoginSession):
	//   %ProgramData%\BSP\HyperQ\Login\session.xml
	//       <LoginSession version="1" user="…" role="…" loginTime="…" machine="…"
	//                     processId="…" processStart="…" signature="…" />
	// A session counts only while the launcher process that wrote it is still running (process
	// id, name and start time), so a file left by a crash or copied in does not open the
	// analyzer. Without one the analyzer says so, offers to start the launcher when it finds it
	// in the package layout, and exits.
	// The undocumented -hqlab switch skips the check (development, service); keep it out of
	// customer docs. The CLIs (HyperQAnalysisRestCli, HyperQReportRestCli) do not use this check.
	// The Stress and Rest analyzers carry the same file.
	internal static class LauncherGate
	{
		internal const string BypassSwitch = "-hqlab";

		// The launcher user (用户名) this analyzer was started under, for the main window's 当前用户;
		// null when the check was skipped (-hqlab) or not run.
		internal static string CurrentUser { get; private set; }

		private const string LauncherProcessName = "BspUniform1";
		private const string LauncherExe = "BspUniform1.exe";
		private const string SessionFileName = "session.xml";

		private static string SessionFile => Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BSP", "HyperQ", "Login", SessionFileName);

		/// <summary>The arguments without the bypass switch, so the startup parsing never sees it.</summary>
		internal static string[] StripBypass(string[] args, out bool bypass)
		{
			bypass = args != null && args.Any((string a) => string.Equals(a, BypassSwitch, StringComparison.OrdinalIgnoreCase));
			if (!bypass)
			{
				return args;
			}
			return args.Where((string a) => !string.Equals(a, BypassSwitch, StringComparison.OrdinalIgnoreCase)).ToArray();
		}

		/// <summary>
		/// True when the analyzer may start: a user is logged in to a running launcher, or the
		/// check is bypassed. Otherwise tells the user (unless hidden) and returns false.
		/// </summary>
		internal static bool Check(bool bypass, bool hiddenMode, string language, ILog log)
		{
			if (bypass)
			{
				log.Warn("Launcher login check skipped (" + BypassSwitch + ")");
				return true;
			}
			string user;
			if (TryReadLogin(log, out user))
			{
				log.Info("Started from the launcher; logged-in user '" + user + "'");
				CurrentUser = user;
				return true;
			}

			bool english = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase);
			bool launcherRunning = IsLauncherProcessRunning();
			string launcher = launcherRunning ? null : FindLauncher();
			log.Warn("Not started: no user is logged in to the launcher (" + LauncherExe + " "
				+ (launcherRunning ? "is running, nobody logged in" : (launcher != null ? "found at " + launcher : "not found")) + ")");
			if (hiddenMode)
			{
				return false;
			}

			string title = english ? "HyperQ" : "HyperQ 分析软件";
			string message = english
				? "Please start HyperQ Analysis from the HyperQ main program and log in there."
				: "请通过 HyperQ 主程序启动分析软件，并先在主程序中登录。";
			if (launcherRunning)
			{
				message += english
					? "\r\n\r\nThe main program is running; log in to it and open the test from there."
					: "\r\n\r\n主程序已在运行，请在主程序中登录后再打开测试。";
				BSPMessageBox.Show(message, title, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Warning);
				return false;
			}
			if (launcher == null)
			{
				BSPMessageBox.Show(message, title, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Warning);
				return false;
			}
			message += english ? "\r\n\r\nStart the main program now?" : "\r\n\r\n是否现在启动主程序？";
			if (BSPMessageBox.Show(message, title, BSPMessageBox.MessageBoxButtons.YesNo, BSPMessageBox.MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				try
				{
					Process.Start(new ProcessStartInfo(launcher)
					{
						UseShellExecute = true,
						WorkingDirectory = Path.GetDirectoryName(launcher)
					})?.Dispose();
					log.Info("Started the launcher " + launcher);
				}
				catch (Exception ex)
				{
					log.Error("Could not start the launcher " + launcher, ex);
				}
			}
			return false;
		}

		// The launcher's login, if a user is logged in to a launcher that is still running.
		private static bool TryReadLogin(ILog log, out string user)
		{
			user = null;
			string file = SessionFile;
			try
			{
				if (!File.Exists(file))
				{
					return false;
				}
				XElement root = XDocument.Load(file).Root;
				int processId;
				int.TryParse((string)root.Attribute("processId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out processId);
				DateTime processStart;
				bool hasStart = DateTime.TryParse((string)root.Attribute("processStart"), CultureInfo.InvariantCulture,
					DateTimeStyles.RoundtripKind, out processStart);
				if (!IsLauncherRunning(processId, hasStart ? processStart.ToUniversalTime() : (DateTime?)null))
				{
					log.Warn("Launcher login session " + file + " is stale (launcher process " + processId + " is gone)");
					return false;
				}
				user = (string)root.Attribute("user") ?? string.Empty;
				return true;
			}
			catch (Exception ex)
			{
				log.Warn("Could not read the launcher login session " + file, ex);
				return false;
			}
		}

		// Same process id, the launcher's name, and - where Windows lets us read it - the same
		// start time, so a reused process id does not count.
		private static bool IsLauncherRunning(int processId, DateTime? processStartUtc)
		{
			if (processId <= 0) return false;
			try
			{
				using (Process process = Process.GetProcessById(processId))
				{
					if (!string.Equals(process.ProcessName, LauncherProcessName, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					if (processStartUtc.HasValue)
					{
						try
						{
							return Math.Abs((process.StartTime.ToUniversalTime() - processStartUtc.Value).TotalSeconds) < 2;
						}
						catch (Win32Exception) { }             // an elevated launcher, read by a normal process
						catch (InvalidOperationException) { }
					}
					return true;
				}
			}
			catch (ArgumentException)
			{
				return false;   // no such process
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}

		private static bool IsLauncherProcessRunning()
		{
			Process[] processes = Process.GetProcessesByName(LauncherProcessName);
			foreach (Process process in processes)
			{
				process.Dispose();
			}
			return processes.Length > 0;
		}

		// The launcher in the shipped layout: System\BspUniform1.exe beside "Analyzer Stress\bin"
		// and "Analyzer Rest\bin", or one folder up from System\stresslib and System\restlib.
		private static string FindLauncher()
		{
			string exeDir = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
			string[] candidates = new string[2]
			{
				Path.Combine(exeDir, "..", "..", "System", LauncherExe),
				Path.Combine(exeDir, "..", LauncherExe)
			};
			foreach (string candidate in candidates)
			{
				string full = Path.GetFullPath(candidate);
				if (File.Exists(full))
				{
					return full;
				}
			}
			return null;
		}
	}
}
