using System;
using System.Text;
using System.Text.RegularExpressions;
using License;

namespace LicenseGenerator
{
	// What the 18-character machine id (the string the customer copies out of
	// the analyzer's license dialog with 复制身份识别号) carries, decoded through
	// License.MachineId so the generator and the analyzer agree by construction.
	public sealed class MachineInfo
	{
		// The normalized 18-character machine id as typed.
		public string Value;

		// 12 hex digits: the MAC of the first Ethernet (else first Wi-Fi) adapter.
		public string NetworkKey;

		// 2 hex digits: the sum of NetworkKey's hex digits.
		public string CheckSum;

		// Stress ('B' at position 2) or Rest ('C').
		public ProductType ProductType;

		// Product keys already applied for this product on that machine.
		public int KeysApplied;

		// Analyzer version that produced the id (not part of the key; it only
		// selects the registry counter the key is added to).
		public CommonUtils.Version ProductVersion;

		public string FormattedMac
		{
			get
			{
				return Regex.Replace(NetworkKey, ".{2}(?!$)", "$0-");
			}
		}
	}

	public static class KeyGenerator
	{
		public const int UnlimitedTests = -1;

		// TestCounter is four decimal digits in the key.
		public const int MaxTestCount = 9999;

		// KeyHistory is two decimal digits in the key (two HEX digits in the
		// machine id, so an id can carry a count the key cannot).
		public const int MaxKeysApplied = 99;

		// Character positions inside the 16-character product key. These mirror
		// the PRIVATE License.ProductKey.Structure tables (ProductKey exposes only
		// the decoding side), so Generate() proves every key against
		// ProductKey.Match before handing it out: if the two ever drift apart,
		// generation fails loudly instead of issuing keys the analyzer rejects.
		private static readonly int[] CheckSumPositions = { 3, 15 };
		private static readonly int[] TestCounterPositions = { 9, 5, 13, 1 };
		private static readonly int[] MachineIdPositions = { 0, 14, 2, 4, 12, 10, 8 };
		private static readonly int[] KeyHistoryPositions = { 7, 11 };
		private const int ProductTypePosition = 6;

		private static readonly Regex HexDigits = new Regex("^[0-9A-F]+$");

		// Strips whitespace and dashes and upper-cases: the id alphabet is
		// digits and capitals only, and support staff paste it from mails.
		public static string Normalize(string text)
		{
			if (text == null)
			{
				return "";
			}
			return Regex.Replace(text, "[\\s-]", "").ToUpperInvariant();
		}

		public static MachineInfo Parse(string text, out string error)
		{
			error = null;
			string value = Normalize(text);
			if (value.Length == 0)
			{
				error = "请输入分析软件许可证对话框中显示的身份识别号。";
				return null;
			}
			if (value.Length != MachineId.Structure.Length)
			{
				error = string.Format("身份识别号必须为 {0} 个字符，当前为 {1} 个字符。", MachineId.Structure.Length, value.Length);
				return null;
			}
			MachineId machineId = new MachineId(value);
			string networkKey = machineId.NetworkKey;
			// SwapStringBack yields '\0' for a character outside its alphabet, so
			// an id that is not really an id shows up here as non-hex.
			if (networkKey.Length != MachineId.Structure.NetworkCharacters.Length || !HexDigits.IsMatch(networkKey))
			{
				error = "身份识别号无效: 网络部分无法解析为 MAC 地址。";
				return null;
			}
			if (machineId.ProductType == ProductType.NA)
			{
				error = "身份识别号无效: 产品类型字符未知。";
				return null;
			}
			MachineInfo info = new MachineInfo();
			info.Value = value;
			info.NetworkKey = networkKey;
			info.ProductType = machineId.ProductType;
			try
			{
				info.CheckSum = machineId.CheckSum;
				info.KeysApplied = machineId.KeyHistory;
				info.ProductVersion = machineId.ProductVersion;
			}
			catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is OverflowException)
			{
				error = "身份识别号无效: 版本或密钥历史部分无法解析。";
				return null;
			}
			return info;
		}

		// Returns the raw 16-character key (no dashes). testCount is 1..MaxTestCount,
		// or UnlimitedTests for a key that sets the counter to -1.
		public static string Generate(MachineInfo info, int testCount)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (testCount != UnlimitedTests && (testCount < 1 || testCount > MaxTestCount))
			{
				throw new ArgumentOutOfRangeException("testCount", string.Format("测试次数必须为 1-{0}，或使用 {1} 表示不限次数。", MaxTestCount, UnlimitedTests));
			}
			if (info.KeysApplied > MaxKeysApplied)
			{
				throw new InvalidOperationException(string.Format("该机器已应用 {0} 个密钥；当前密钥格式最多只能编码 {1} 个。", info.KeysApplied, MaxKeysApplied));
			}

			// Each field is spelled with the randomized alphabets of
			// License.Characters, exactly as ProductKey decodes them.
			string checkSum = Characters.RandomizeHexString(info.CheckSum);
			string testCounter = Characters.RandomizeNumberString(testCount == UnlimitedTests ? "----" : testCount.ToString("D4"));
			string machinePart = Characters.RandomizeHexString(info.NetworkKey.Substring(0, MachineIdPositions.Length));
			string keyHistory = Characters.RandomizeNumberString(info.KeysApplied.ToString("D2"));
			string productType = Characters.RandomizeHexString(Characters.GetCharacterByProductType(info.ProductType).ToString());

			StringBuilder builder = new StringBuilder("".PadLeft(ProductKey.ProductKeyLength));
			Place(builder, CheckSumPositions, checkSum);
			Place(builder, TestCounterPositions, testCounter);
			Place(builder, MachineIdPositions, machinePart);
			Place(builder, KeyHistoryPositions, keyHistory);
			builder[ProductTypePosition] = productType[0];
			string key = builder.ToString();

			// Prove it with the analyzer's own validator before handing it out.
			ProductKey productKey = new ProductKey(key);
			bool countMatches = (testCount == UnlimitedTests) ? productKey.IsUnlimitedTests : (productKey.TestCount == testCount);
			if (!ProductKey.Match(productKey, new MachineId(info.Value)) || !countMatches)
			{
				throw new InvalidOperationException("生成的密钥未通过 License.ProductKey 验证: KeyGenerator 中的位置表已与 License.ProductKey.Structure 不匹配。");
			}
			return key;
		}

		// XXXX-XXXX-XXXX-XXXX, the form the paste handler of the license dialog
		// splits into its four boxes.
		public static string Format(string key)
		{
			return new ProductKey(key).Pretify;
		}

		private static void Place(StringBuilder builder, int[] positions, string characters)
		{
			for (int i = 0; i < positions.Length; i++)
			{
				builder[positions[i]] = characters[i];
			}
		}
	}
}
