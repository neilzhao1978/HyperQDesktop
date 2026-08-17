using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using CommonUtils;

namespace License
{
	public class MachineId
	{
		public class Structure
		{
			public static int[] NetworkCharacters = new int[12]
			{
				8, 1, 11, 15, 7, 10, 17, 5, 12, 13,
				16, 6
			};

			public static int[] KeyHistory = new int[2] { 14, 3 };

			public static int ProductType = 2;

			public static int[] ProductVersion = new int[3] { 4, 9, 0 };

			public static int Length => NetworkCharacters.Length + ProductVersion.Length + KeyHistory.Length + 1;

			public static string ExtractString(string source, int[] structure)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < structure.Length; i++)
				{
					stringBuilder.Append(source[structure[i]]);
				}
				return stringBuilder.ToString();
			}

			public static char ExtractChar(string source, int position)
			{
				return source[position];
			}
		}

		public string Value { get; private set; }

		public string NetworkKey => Characters.SwapStringBack(Structure.ExtractString(Value, Structure.NetworkCharacters));

		public string CheckSum
		{
			get
			{
				string hexCheckSum = Helper.GetHexCheckSum(NetworkKey, 0);
				while (hexCheckSum.Length > 2)
				{
					hexCheckSum = Helper.GetHexCheckSum(hexCheckSum, 0);
				}
				return hexCheckSum.PadLeft(2, '0');
			}
		}

		public CommonUtils.Version ProductVersion
		{
			get
			{
				if (Value.Length >= Structure.ProductVersion.Max())
				{
					string text = Characters.SwapStringBack(Structure.ExtractString(Value, Structure.ProductVersion));
					string text2 = "";
					for (int i = 0; i < text.Length; i++)
					{
						text2 = text2 + Convert.ToInt32(text[i].ToString(), 16) + ".";
					}
					return new CommonUtils.Version(text2.Trim('.'));
				}
				return new CommonUtils.Version();
			}
		}

		public int KeyHistory
		{
			get
			{
				if (Value.Length >= Structure.KeyHistory.Max())
				{
					return Convert.ToInt32(Characters.SwapStringBack(Structure.ExtractString(Value, Structure.KeyHistory)), 16);
				}
				return 0;
			}
		}

		public ProductType ProductType => Characters.GetProductTypeByCharacter(Structure.ExtractChar(Value, Structure.ProductType));

		public bool MatchCheckSum(string checkSum)
		{
			string hexCheckSum = Helper.GetHexCheckSum(NetworkKey, 0);
			while (hexCheckSum.Length > 2)
			{
				hexCheckSum = Helper.GetHexCheckSum(hexCheckSum, 0);
			}
			hexCheckSum = hexCheckSum.PadLeft(2, '0');
			return hexCheckSum == checkSum;
		}

		public bool MatchValue(string value)
		{
			if (value.Length > 0)
			{
				return NetworkKey.StartsWith(value);
			}
			return false;
		}

		public MachineId(string value)
		{
			Value = value;
		}

		public static MachineId GetMachineId(ProductType type, CommonUtils.Version version)
		{
			string text = Characters.SwapString(GetNetworkKey());
			string text2 = Characters.SwapString(RegistryHelper.KeyHistoryCounter(type).ToString("X").PadLeft(2, '0'));
			string text3 = Characters.SwapString(char.Parse(version.Major.ToString("X")).ToString()) + Characters.SwapString(char.Parse(version.Minor.ToString("X")).ToString()) + Characters.SwapString(char.Parse(version.Build.ToString("X")).ToString());
			char characterByProductType = Characters.GetCharacterByProductType(type);
			StringBuilder stringBuilder = new StringBuilder("".PadLeft(Structure.Length));
			for (int i = 0; i < Structure.NetworkCharacters.Length; i++)
			{
				stringBuilder[Structure.NetworkCharacters[i]] = text[i];
			}
			for (int j = 0; j < Structure.KeyHistory.Length; j++)
			{
				stringBuilder[Structure.KeyHistory[j]] = text2[j];
			}
			stringBuilder[Structure.ProductType] = characterByProductType;
			for (int k = 0; k < Structure.ProductVersion.Length; k++)
			{
				stringBuilder[Structure.ProductVersion[k]] = text3[k];
			}
			return new MachineId(stringBuilder.ToString());
		}

		private static string GetNetworkKey()
		{
			IPGlobalProperties.GetIPGlobalProperties();
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			if (allNetworkInterfaces == null || allNetworkInterfaces.Length < 1)
			{
				return null;
			}
			NetworkInterface networkInterface = allNetworkInterfaces.Where((NetworkInterface i) => i.NetworkInterfaceType == NetworkInterfaceType.Ethernet).FirstOrDefault();
			if (networkInterface != null)
			{
				return networkInterface.GetPhysicalAddress().ToString();
			}
			return allNetworkInterfaces.Where((NetworkInterface i) => i.NetworkInterfaceType == NetworkInterfaceType.Wireless80211).FirstOrDefault()?.GetPhysicalAddress().ToString();
		}
	}
}
