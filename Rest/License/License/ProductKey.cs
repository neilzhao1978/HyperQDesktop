using System;
using System.Text;
using System.Text.RegularExpressions;

namespace License
{
	public class ProductKey
	{
		private class Structure
		{
			public static int[] CheckSum = new int[2] { 3, 15 };
			public static int[] TestCounter = new int[4] { 9, 5, 13, 1 };
			public static int[] MachineId = new int[7] { 0, 14, 2, 4, 12, 10, 8 };
			public static int[] KeyHistory = new int[2] { 7, 11 };
			public static int ProductType = 6;
			public static int Length => CheckSum.Length + TestCounter.Length + MachineId.Length + KeyHistory.Length + 1;

			public static string ExtractString(string source, int[] structure)
			{
				StringBuilder builder = new StringBuilder();
				for (int i = 0; i < structure.Length; i++)
				{
					builder.Append(source[structure[i]]);
				}
				return builder.ToString();
			}

			public static char ExtractChar(string source, int position)
			{
				return source[position];
			}
		}

		public string Value { get; set; }

		public string Pretify => Regex.Replace(Value, ".{4}", "$0-").Substring(0, Value.Length + (Value.Length / 4 - 1));
		private string CheckSum => Characters.GetStringFromRandomizedHexString(Structure.ExtractString(Value, Structure.CheckSum));
		public ProductType ProductType => Characters.GetProductTypeByCharacter(Characters.GetCharFromRandomizedHex(Structure.ExtractChar(Value, Structure.ProductType)));
		private int KeyHistory => Characters.GetNumberFromRandomizedNumberString(Structure.ExtractString(Value, Structure.KeyHistory));
		private string MachineIdKey => Characters.GetStringFromRandomizedHexString(Structure.ExtractString(Value, Structure.MachineId));
		public int TestCount => Characters.GetNumberFromRandomizedNumberString(Structure.ExtractString(Value, Structure.TestCounter));
		public bool IsUnlimitedTests => TestCount < 0;
		public static int ProductKeyLength => Structure.Length;

		public ProductKey(string value)
		{
			Value = value.Replace("-", "");
		}

		public static bool Validate(ProductKey productKey, MachineId machineId)
		{
			if (IsMasterKey(productKey.Value))
			{
				return true;
			}
			// A mistyped key is simply invalid: a wrong length (e.g. a '-' typed into a box) or a
			// character outside the key alphabets made Match throw IndexOutOfRange / Format exceptions,
			// which crashed the licence dialog with an unhandled-exception box.
			if (productKey.Value == null || productKey.Value.Length != ProductKeyLength)
			{
				return false;
			}
			try
			{
				return Match(productKey, machineId);
			}
			catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is IndexOutOfRangeException || ex is ArgumentException)
			{
				return false;
			}
		}

		public static bool Match(ProductKey productKey, MachineId machineId)
		{
			bool checkSumMatch = machineId.MatchCheckSum(productKey.CheckSum);
			bool productTypeMatch = productKey.ProductType == machineId.ProductType;
			bool keyHistoryMatch = productKey.KeyHistory == machineId.KeyHistory;
			bool machineIdMatch = machineId.MatchValue(productKey.MachineIdKey);
			return checkSumMatch && productTypeMatch && keyHistoryMatch && machineIdMatch;
		}

		public static bool IsMasterKey(string key)
		{
			return key.Replace("-", "") == "Bsp1bSp2bsP3BSP4bsp5";
		}

		public override string ToString()
		{
			return Pretify;
		}
	}
}
