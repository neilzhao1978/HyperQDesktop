using System;
using CommonUtils;

namespace License
{
	public class RegistryLicenseWrapper
	{
		public const string ROOT_KEY_HYPERQ = "Software\\BSP\\HyperQ Stress\\Config";

		public static long TestCounter
		{
			get
			{
				try
				{
					return Convert.ToInt64(HaspAdaptor.Decrypt(RegistryUtils.GetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("TestCounter"), "")));
				}
				catch
				{
					return -1L;
				}
			}
			set
			{
				string encrypted = HaspAdaptor.Encrypt(value.ToString());
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("TestCounter"), encrypted);
			}
		}

		public static string HaspNumber
		{
			get
			{
				return HaspAdaptor.Decrypt(RegistryUtils.GetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("HaspNumber"), ""));
			}
			set
			{
				string encrypted = HaspAdaptor.Encrypt(value);
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("HaspNumber"), encrypted);
			}
		}

		public static short LicenseMode
		{
			get
			{
				return (short)Convert.ToInt32(HaspAdaptor.Decrypt(RegistryUtils.GetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("LicenseMode"), "0")));
			}
			set
			{
				int mode = value;
				string encrypted = mode.ToString();
				encrypted = HaspAdaptor.Encrypt(encrypted);
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("LicenseMode"), encrypted);
			}
		}
	}
}
