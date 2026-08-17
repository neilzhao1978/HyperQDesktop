using System;
using Microsoft.Win32;

namespace CommonUtils
{
	public class RegistryUtils
	{
		public static void SetRegistryValue(string KeyPath, string KeyName, string Value)
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(KeyPath, writable: true);
			if (registryKey == null)
			{
				registryKey = Registry.CurrentUser.CreateSubKey(KeyPath);
			}
			if (registryKey != null)
			{
				registryKey.SetValue(KeyName, Value);
				registryKey.Close();
			}
		}

		public static string GetRegistryValue(string KeyPath, string KeyName, string defaultValue)
		{
			object registryObject = GetRegistryObject(KeyPath, KeyName);
			if (registryObject == null)
			{
				return defaultValue;
			}
			return (string)registryObject;
		}

		public static int GetRegistryValue(string KeyPath, string KeyName, int defaultValue)
		{
			int intValue = defaultValue;
			object registryObject = GetRegistryObject(KeyPath, KeyName);
			if (registryObject != null)
			{
				intValue = ((!(registryObject is int)) ? Convert.ToInt32(registryObject) : ((int)registryObject));
			}
			return intValue;
		}

		private static object GetRegistryObject(string KeyPath, string KeyName)
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(KeyPath);
			object registryValue = registryKey?.GetValue(KeyName);
			if (registryValue != null)
			{
				registryKey.Close();
			}
			return registryValue;
		}
	}
}
