using System;
using System.Collections.Generic;
using License;
using Microsoft.Win32;

namespace LicenseGenerator
{
	// One license counter of the analyzer on THIS PC. The analyzer keeps one
	// counter per product and per major.minor version, as an encrypted string
	// value "Index <swapped major><swapped minor>" under
	// HKCU\Software\BSP\HyperQ Stress-emu (or Rest-emu); see
	// RegistryHelper.Keys.GetTestCounterKey. A product with no counter at all
	// is reported as a single row with Found == false.
	public sealed class LocalLicense
	{
		public ProductType ProductType;

		// "3.1" decoded from the value name, or "? (<raw>)" if it does not decode.
		public string Version;

		// The registry value name, e.g. "Index C3".
		public string ValueName;

		// True when a counter value exists for this product.
		public bool Found;

		// True when the value decrypted and parsed as a number.
		public bool Readable;

		// -1 = unlimited, 0 = exhausted (the analyzer asks for a new key).
		public int TestsLeft;

		// Product keys stored for this product (RegistryHelper.KeyHistoryCounter),
		// i.e. the value the next machine id will carry as its key history.
		public int KeysApplied;

		public string TestsLeftText
		{
			get
			{
				if (!Found)
				{
					return "无许可证";
				}
				if (!Readable)
				{
					return "无法读取";
				}
				if (TestsLeft < 0)
				{
					return "不限次数";
				}
				return TestsLeft.ToString();
			}
		}
	}

	public static class LocalLicenseReader
	{
		private const string CounterPrefix = "Index ";

		// Reads the counters of both products for the current Windows user, the
		// way RegistryHelper.GetTestCounter does (HKCU, StringCipher-encrypted).
		public static List<LocalLicense> Read()
		{
			List<LocalLicense> result = new List<LocalLicense>();
			foreach (ProductType productType in new ProductType[] { ProductType.Stress, ProductType.Rest })
			{
				string path = RegistryHelper.Keys.GetTestCounterPath(productType);
				int keysApplied = CountAppliedKeys(productType);
				int found = 0;
				using (RegistryKey key = Registry.CurrentUser.OpenSubKey(path))
				{
					if (key != null)
					{
						foreach (string name in key.GetValueNames())
						{
							if (!name.StartsWith(CounterPrefix, StringComparison.Ordinal))
							{
								continue;
							}
							LocalLicense license = new LocalLicense();
							license.ProductType = productType;
							license.ValueName = name;
							license.Version = DecodeVersion(name.Substring(CounterPrefix.Length));
							license.KeysApplied = keysApplied;
							license.Found = true;
							try
							{
								bool success;
								license.TestsLeft = RegistryHelper.Values.GetDecryptedIntValue(path, name, out success);
								license.Readable = success;
							}
							catch (Exception)
							{
								// A value that is not a StringCipher blob throws
								// inside Decrypt; report it rather than abort.
								license.Readable = false;
							}
							result.Add(license);
							found++;
						}
					}
				}
				if (found == 0)
				{
					LocalLicense none = new LocalLicense();
					none.ProductType = productType;
					none.Version = "-";
					none.ValueName = "";
					none.KeysApplied = keysApplied;
					none.Found = false;
					result.Add(none);
				}
			}
			return result;
		}

		private static int CountAppliedKeys(ProductType productType)
		{
			try
			{
				return RegistryHelper.KeyHistoryCounter(productType);
			}
			catch (Exception)
			{
				// A corrupt entry under Outlets Diffs makes ProductKey index
				// past the end of the string; the count is then unknown.
				return -1;
			}
		}

		// "C3" -> "3.1": the name carries SwapString(major) + SwapString(minor).
		private static string DecodeVersion(string encoded)
		{
			string decoded = Characters.SwapStringBack(encoded);
			if (decoded.Length == 2 && char.IsDigit(decoded[0]) && char.IsDigit(decoded[1]))
			{
				return decoded[0] + "." + decoded[1];
			}
			return "? (" + encoded + ")";
		}
	}
}
