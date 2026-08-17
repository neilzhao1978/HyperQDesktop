using CommonUtils;

namespace License
{
	public class RegistryHelper
	{
		public class Keys
		{
			public const string STRESS_TEST_COUNTER_PATH = "Software\\BSP\\HyperQ Stress-emu";

			public const string REST_TEST_COUNTER_PATH = "Software\\BSP\\HyperQ Rest-emu";

			public const string TEST_COUNTER_KEY = "Index {0}";

			public const string FREE_TESTS_INDICATOR_PATH = "Software\\WNP Config";

			public const string STRESS_FREE_TESTS_INDICATOR_KEY = "Version 3";

			public const string REST_FREE_TESTS_INDICATOR_KEY = "Version 4";

			public const string PRODUCT_HISTORY_PATH = "Software\\WNP Config\\Outlets Diffs";

			public static string GetTestCounterPath(ProductType productType)
			{
				if (productType != ProductType.Stress)
				{
					return "Software\\BSP\\HyperQ Rest-emu";
				}
				return "Software\\BSP\\HyperQ Stress-emu";
			}

			public static string GetTestCounterKey(Version version)
			{
				return $"Index {Characters.SwapString(version.Major.ToString()) + Characters.SwapString(version.Minor.ToString())}";
			}

			public static string GetFreeTestsIndicatorKey(ProductType productType)
			{
				if (productType != ProductType.Stress)
				{
					return "Version 4";
				}
				return "Version 3";
			}
		}

		public class Values
		{
			private static string KEY = "pzoldxcxcdskl245940tulfgngsdfgkjhfgkg";

			public static bool ValueExists(string keyPath, string keyName)
			{
				return RegistryUtils.GetRegistryValue(keyPath, keyName, "NA") != "NA";
			}

			public static string GetDecryptedStringValue(string keyPath, string keyName, out bool success)
			{
				string registryValue = RegistryUtils.GetRegistryValue(keyPath, keyName, "NA");
				success = registryValue != "NA";
				if (success)
				{
					return StringCipher.Decrypt(registryValue, KEY);
				}
				return "";
			}

			public static int GetDecryptedIntValue(string keyPath, string keyName, out bool success)
			{
				string registryValue = RegistryUtils.GetRegistryValue(keyPath, keyName, "NA");
				success = registryValue != "NA";
				if (success)
				{
					success = int.TryParse(StringCipher.Decrypt(registryValue, KEY), out var result);
					if (success)
					{
						return result;
					}
				}
				return -1;
			}

			public static void SetEncryptedValue(string keyPath, string keyName, int value)
			{
				SetEncryptedValue(keyPath, keyName, value.ToString());
			}

			public static void SetEncryptedValue(string keyPath, string keyName, string value)
			{
				RegistryUtils.SetRegistryValue(keyPath, keyName, StringCipher.Encrypt(value, KEY));
			}
		}

		public enum ApplyKeyResult
		{
			OK,
			InvalidKey,
			KeyAlreadyExists,
			RegistryFailure
		}

		public static int GetTestCounter(ProductType productType, Version version, out bool success)
		{
			return Values.GetDecryptedIntValue(Keys.GetTestCounterPath(productType), Keys.GetTestCounterKey(version), out success);
		}

		public static bool UseTest(ProductType productType, Version version, out int numberOfTests)
		{
			numberOfTests = 0;
			if (HasAvailableTests(productType, version))
			{
				if (HasUnlimitedTests(productType, version))
				{
					numberOfTests = 1000;
					return true;
				}
				bool success;
				int testCounter = GetTestCounter(productType, version, out success);
				if (success)
				{
					SetTestCounter(productType, version, testCounter - 1);
					numberOfTests = testCounter - 1;
					return true;
				}
				return false;
			}
			return false;
		}

		public static bool HasAvailableTests(ProductType productType, Version version)
		{
			bool success;
			return GetTestCounter(productType, version, out success) != 0 && success;
		}

		public static bool HasUnlimitedTests(ProductType productType, Version version)
		{
			bool success;
			return GetTestCounter(productType, version, out success) < 0 && success;
		}

		public static bool HasProductKey(ProductKey productKey)
		{
			int num = 0;
			string text = "";
			while (!text.Equals("NA"))
			{
				text = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (num + 1).ToString(), out var success);
				if (!success || text == "")
				{
					break;
				}
				if (text == productKey.Value)
				{
					return true;
				}
				num++;
			}
			return false;
		}

		private static void SetTestCounter(ProductType productType, Version version, int value)
		{
			Values.SetEncryptedValue(Keys.GetTestCounterPath(productType), Keys.GetTestCounterKey(version), value);
		}

		public static bool SetFreeTests(ProductType productType, Version version, int value)
		{
			if (IsFreeTestsAvailable(productType))
			{
				SetTestCounter(productType, version, value);
				Values.SetEncryptedValue("Software\\WNP Config", Keys.GetFreeTestsIndicatorKey(productType), "OK");
				return true;
			}
			return false;
		}

		private static void SetUnlimitedTests(ProductType productType, Version version)
		{
			SetTestCounter(productType, version, -1);
		}

		public static bool IsFreeTestsAvailable(ProductType productType)
		{
			return !Values.ValueExists("Software\\WNP Config", Keys.GetFreeTestsIndicatorKey(productType));
		}

		public static int RetrieveTestCounter(ProductType productType, Version version, out bool success)
		{
			int num = GetTestCounter(productType, version, out success);
			if (success)
			{
				if (num == 0)
				{
					success = false;
					return 0;
				}
				if (num > 0)
				{
					num--;
				}
				if (num >= 0)
				{
					SetTestCounter(productType, version, num);
				}
			}
			return 0;
		}

		public static int GetNextAvailableProductKeyIndex()
		{
			int num = 0;
			string text = "";
			while (!text.Equals("NA"))
			{
				text = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (num + 1).ToString(), out var success);
				if (!success || text == "")
				{
					break;
				}
				num++;
			}
			return num + 1;
		}

		public static int KeyHistoryCounter(ProductType productType)
		{
			int num = 0;
			int num2 = 0;
			string text = "";
			while (!text.Equals("NA"))
			{
				text = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (num + 1).ToString(), out var success);
				if (!success || text == "")
				{
					break;
				}
				if (new ProductKey(text).ProductType == productType)
				{
					num2++;
				}
				num++;
			}
			return num2;
		}

		private static bool AddProductKey(ProductKey productKey)
		{
			try
			{
				Values.SetEncryptedValue("Software\\WNP Config\\Outlets Diffs", GetNextAvailableProductKeyIndex().ToString(), productKey.Value);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static ApplyKeyResult ApplyProductKey(ProductKey productKey, ProductType productType, Version productVersion)
		{
			MachineId machineId = MachineId.GetMachineId(productType, productVersion);
			if (!ProductKey.Validate(productKey, machineId))
			{
				return ApplyKeyResult.InvalidKey;
			}
			if (HasProductKey(productKey))
			{
				return ApplyKeyResult.KeyAlreadyExists;
			}
			if (!HasUnlimitedTests(productType, productVersion))
			{
				if (productKey.IsUnlimitedTests)
				{
					SetUnlimitedTests(productType, productVersion);
				}
				else
				{
					int num = GetTestCounter(productType, productVersion, out var success);
					if (!success)
					{
						num = 0;
					}
					num += productKey.TestCount;
					SetTestCounter(productType, productVersion, num);
				}
			}
			if (AddProductKey(productKey))
			{
				return ApplyKeyResult.OK;
			}
			return ApplyKeyResult.RegistryFailure;
		}
	}
}
