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
					success = int.TryParse(StringCipher.Decrypt(registryValue, KEY), out var parsed);
					if (success)
					{
						return parsed;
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
			int index = 0;
			string keyValue = "";
			while (!keyValue.Equals("NA"))
			{
				keyValue = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (index + 1).ToString(), out var success);
				if (!success || keyValue == "")
				{
					break;
				}
				if (keyValue == productKey.Value)
				{
					return true;
				}
				index++;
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
			int counter = GetTestCounter(productType, version, out success);
			if (success)
			{
				if (counter == 0)
				{
					success = false;
					return 0;
				}
				if (counter > 0)
				{
					counter--;
				}
				if (counter >= 0)
				{
					SetTestCounter(productType, version, counter);
				}
			}
			return 0;
		}

		public static int GetNextAvailableProductKeyIndex()
		{
			int index = 0;
			string keyValue = "";
			while (!keyValue.Equals("NA"))
			{
				keyValue = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (index + 1).ToString(), out var success);
				if (!success || keyValue == "")
				{
					break;
				}
				index++;
			}
			return index + 1;
		}

		public static int KeyHistoryCounter(ProductType productType)
		{
			int index = 0;
			int count = 0;
			string keyValue = "";
			while (!keyValue.Equals("NA"))
			{
				keyValue = Values.GetDecryptedStringValue("Software\\WNP Config\\Outlets Diffs", (index + 1).ToString(), out var success);
				if (!success || keyValue == "")
				{
					break;
				}
				if (new ProductKey(keyValue).ProductType == productType)
				{
					count++;
				}
				index++;
			}
			return count;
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
					int counter = GetTestCounter(productType, productVersion, out var success);
					if (!success)
					{
						counter = 0;
					}
					counter += productKey.TestCount;
					SetTestCounter(productType, productVersion, counter);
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
