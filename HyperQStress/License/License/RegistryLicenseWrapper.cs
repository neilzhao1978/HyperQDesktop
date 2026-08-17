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
				string value2 = HaspAdaptor.Encrypt(value.ToString());
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("TestCounter"), value2);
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
				string value2 = HaspAdaptor.Encrypt(value);
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("HaspNumber"), value2);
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
				int num = value;
				string text = num.ToString();
				text = HaspAdaptor.Encrypt(text);
				RegistryUtils.SetRegistryValue("Software\\BSP\\HyperQ Stress\\Config", HaspAdaptor.Encrypt("LicenseMode"), text);
			}
		}
	}
}
