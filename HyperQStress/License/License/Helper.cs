using System;
using System.Text.RegularExpressions;
using CommonUtils;
using log4net;

namespace License
{
	public class Helper
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(Helper));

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
			int sum = 0;
			for (int i = 0; i < source.Length; i++)
			{
				sum += Convert.ToInt32("0x" + source[i], 16);
			}
			string hex = sum.ToString("X");
			if (numberOfDigits > 0 && hex.Length > numberOfDigits)
			{
				hex = hex.Substring(hex.Length - numberOfDigits);
			}
			return hex;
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
				_log.Info($"License resolved from registry: UnlimitedSoftware ({productType} v{productVersion})");
				return LicenseTypes.UnlimitedSoftware;
			}
			bool success;
			int testCounter = RegistryHelper.GetTestCounter(productType, productVersion, out success);
			if (!success)
			{
				_log.Warn($"No registry license found for {productType} v{productVersion}");
				return LicenseTypes.NoLicense;
			}
			if (testCounter > 0)
			{
				counter = testCounter;
				_log.Info($"License resolved from registry: LimitedSoftware, {testCounter} test(s) remaining ({productType} v{productVersion})");
				return LicenseTypes.LimitedSoftware;
			}
			_log.Warn($"Registry license for {productType} v{productVersion} has no tests remaining");
			return LicenseTypes.NoLicense;
		}
	}
}
