using System;
using System.Text.RegularExpressions;
using CommonUtils;

namespace License
{
	public class Helper
	{
		public enum LicenseTypes
		{
			NoLicense,
			UnlimitedSoftware,
			UnlimitedDongle,
			LimitedSoftware,
			LimitedDongle
		}

		public static string GetHexCheckSum(string source, int numberOfDigits)
		{
			int num = 0;
			for (int i = 0; i < source.Length; i++)
			{
				num += Convert.ToInt32("0x" + source[i], 16);
			}
			string text = num.ToString("X");
			if (numberOfDigits > 0 && text.Length > numberOfDigits)
			{
				text = text.Substring(text.Length - numberOfDigits);
			}
			return text;
		}

		public static bool IsValidCpuId(string cpuId)
		{
			if (string.IsNullOrEmpty(cpuId) || cpuId.Length != 18)
			{
				return false;
			}
			return IsHex(cpuId);
		}

		public static char NumToChar(int number)
		{
			if (number < 10)
			{
				return char.Parse(number.ToString());
			}
			if (number <= 35)
			{
				return (char)(number + 55);
			}
			if (number <= 61)
			{
				return (char)(number + 61);
			}
			return '!';
		}

		public static bool IsHex(string hex)
		{
			return Regex.IsMatch(hex, "\\A\\b[0-9a-fA-F]+\\b\\Z");
		}

		public static bool IsNumber(string number)
		{
			return Regex.IsMatch(number, "^\\d+$");
		}

		public static LicenseTypes GetLicenseType(ProductType productType, out long counter, CommonUtils.Version productVersion)
		{
			counter = -1L;
			if (BSPLicense.IsHaspConnected() && BSPLicense.CanDoTest())
			{
				long remainedTestNumber = BSPLicense.RemainedTestNumber;
				if (remainedTestNumber == BSPLicense.UNLIMETED_TEST_COUNT)
				{
					return LicenseTypes.UnlimitedDongle;
				}
				if (remainedTestNumber > 0)
				{
					counter = remainedTestNumber;
					return LicenseTypes.LimitedDongle;
				}
			}
			if (RegistryHelper.HasUnlimitedTests(productType, productVersion))
			{
				return LicenseTypes.UnlimitedSoftware;
			}
			bool success;
			int testCounter = RegistryHelper.GetTestCounter(productType, productVersion, out success);
			if (!success)
			{
				return LicenseTypes.NoLicense;
			}
			if (testCounter > 0)
			{
				counter = testCounter;
				return LicenseTypes.LimitedSoftware;
			}
			return LicenseTypes.NoLicense;
		}
	}
}
