using System;
using System.Security.Principal;
using Microsoft.Win32;

namespace License
{
	/// <summary>
	/// Resolves the soft-license registry hive. Normal user processes always use HKCU
	/// (<see cref="Registry.CurrentUser"/>). When a CLI runs inside a LocalSystem Windows service
	/// (such as HyperQAnalysisAgent), HKCU points at HKEY_USERS\.DEFAULT instead of the desktop
	/// user's hive, so we open HKEY_USERS\&lt;User-SID&gt; to share the same Stress/Rest license counter
	/// and charged-recordings ledger with the desktop analyzers.
	/// </summary>
	internal static class LicenseUserHive
	{
		public const string SidEnvironmentVariable = "HYPERQ_LICENSE_USER_SID";

		public static RegistryKey OpenSubKey(string subKeyPath, bool writable = false)
		{
			string sid = ResolveServiceTargetSid();
			if (sid != null)
			{
				return Registry.Users.OpenSubKey(sid + "\\" + subKeyPath, writable);
			}
			return Registry.CurrentUser.OpenSubKey(subKeyPath, writable);
		}

		public static RegistryKey CreateSubKey(string subKeyPath)
		{
			string sid = ResolveServiceTargetSid();
			if (sid != null)
			{
				return Registry.Users.CreateSubKey(sid + "\\" + subKeyPath);
			}
			return Registry.CurrentUser.CreateSubKey(subKeyPath);
		}

		public static string GetStringValue(string keyPath, string valueName, string defaultValue)
		{
			using (RegistryKey key = OpenSubKey(keyPath, writable: false))
			{
				object val = key?.GetValue(valueName);
				return val != null ? val.ToString() : defaultValue;
			}
		}

		public static void SetStringValue(string keyPath, string valueName, string value)
		{
			using (RegistryKey key = CreateSubKey(keyPath))
			{
				key?.SetValue(valueName, value, RegistryValueKind.String);
			}
		}

		private static string ResolveServiceTargetSid()
		{
			try
			{
				using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
				{
					if (identity == null || !identity.IsSystem)
					{
						return null;
					}
				}
			}
			catch
			{
				return null;
			}

			try
			{
				string configuredSid = (Environment.GetEnvironmentVariable(SidEnvironmentVariable) ?? "").Trim();
				if (configuredSid.Length > 0 && HiveExists(configuredSid))
				{
					return configuredSid;
				}

				string fallbackUserSid = null;
				foreach (string name in Registry.Users.GetSubKeyNames())
				{
					if (!name.StartsWith("S-1-5-21-", StringComparison.OrdinalIgnoreCase) ||
					    name.EndsWith("_Classes", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (fallbackUserSid == null)
					{
						fallbackUserSid = name;
					}
					if (HasBspLicenseSubKey(name))
					{
						return name;
					}
				}
				return fallbackUserSid;
			}
			catch
			{
				return null;
			}
		}

		private static bool HiveExists(string sid)
		{
			using (RegistryKey key = Registry.Users.OpenSubKey(sid, writable: false))
			{
				return key != null;
			}
		}

		private static bool HasBspLicenseSubKey(string sid)
		{
			using (RegistryKey stress = Registry.Users.OpenSubKey(sid + "\\" + RegistryHelper.Keys.STRESS_TEST_COUNTER_PATH, writable: false))
			{
				if (stress != null)
				{
					return true;
				}
			}
			using (RegistryKey rest = Registry.Users.OpenSubKey(sid + "\\" + RegistryHelper.Keys.REST_TEST_COUNTER_PATH, writable: false))
			{
				return rest != null;
			}
		}
	}
}
