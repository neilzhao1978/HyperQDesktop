using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace License
{
	public class Characters
	{
		private static Dictionary<ProductType, char> productTypeCharacters;
		private static Dictionary<char, char> swapLetters;
		private static Dictionary<char, string> hexCharacters;
		private static Dictionary<char, string> numberCharacters;

		static Characters()
		{
			productTypeCharacters = new Dictionary<ProductType, char>();
			productTypeCharacters[ProductType.Stress] = 'B';
			productTypeCharacters[ProductType.Rest] = 'C';
			productTypeCharacters[ProductType.NA] = 'E';
			swapLetters = new Dictionary<char, char>();
			swapLetters['0'] = '6';
			swapLetters['1'] = '3';
			swapLetters['2'] = '9';
			swapLetters['3'] = 'C';
			swapLetters['4'] = 'A';
			swapLetters['5'] = '7';
			swapLetters['6'] = 'B';
			swapLetters['7'] = '5';
			swapLetters['8'] = 'F';
			swapLetters['9'] = '4';
			swapLetters['A'] = '2';
			swapLetters['B'] = '8';
			swapLetters['C'] = 'E';
			swapLetters['D'] = 'W';
			swapLetters['E'] = 'U';
			swapLetters['F'] = 'P';
			swapLetters['G'] = 'X';
			swapLetters['H'] = 'S';
			swapLetters['I'] = 'D';
			swapLetters['J'] = 'T';
			swapLetters['K'] = 'J';
			swapLetters['L'] = 'K';
			swapLetters['M'] = 'N';
			swapLetters['N'] = 'R';
			swapLetters['O'] = 'H';
			swapLetters['P'] = 'I';
			swapLetters['Q'] = 'Y';
			swapLetters['R'] = 'Q';
			swapLetters['S'] = 'M';
			swapLetters['T'] = 'L';
			swapLetters['U'] = 'Z';
			swapLetters['V'] = 'V';
			swapLetters['W'] = 'G';
			hexCharacters = new Dictionary<char, string>();
			hexCharacters['0'] = "diJR";
			hexCharacters['1'] = "tyGW";
			hexCharacters['2'] = "ns7F";
			hexCharacters['3'] = "MVU";
			hexCharacters['4'] = "m8LX";
			hexCharacters['5'] = "aw2S";
			hexCharacters['6'] = "pCN";
			hexCharacters['7'] = "fPY";
			hexCharacters['8'] = "kvA";
			hexCharacters['9'] = "cu5B";
			hexCharacters['A'] = "eqz4";
			hexCharacters['B'] = "rDK";
			hexCharacters['C'] = "hx3T";
			hexCharacters['D'] = "j9Q";
			hexCharacters['E'] = "bEHZ";
			hexCharacters['F'] = "go6";
			numberCharacters = new Dictionary<char, string>();
			numberCharacters['0'] = "ikov4T";
			numberCharacters['1'] = "f6DIRV";
			numberCharacters['2'] = "n58EK";
			numberCharacters['3'] = "euCZ";
			numberCharacters['4'] = "sxGJM";
			numberCharacters['5'] = "brz3Q";
			numberCharacters['6'] = "mqHPX";
			numberCharacters['7'] = "ht9F";
			numberCharacters['8'] = "c27ASW";
			numberCharacters['9'] = "awyNU";
			numberCharacters['-'] = "gjpBLY";
		}

		public static string SwapString(string letters)
		{
			StringBuilder builder = new StringBuilder();
			foreach (char letter in letters)
			{
				builder.Append(swapLetters[letter]);
			}
			return builder.ToString();
		}

		public static string SwapStringBack(string swappedString)
		{
			StringBuilder builder = new StringBuilder();
			foreach (char letter in swappedString)
			{
				builder.Append(swapLetters.FirstOrDefault((KeyValuePair<char, char> x) => x.Value == letter).Key);
			}
			return builder.ToString();
		}

		public static char GetCharFromRandomizedNumber(char randNum)
		{
			return numberCharacters.FirstOrDefault((KeyValuePair<char, string> x) => x.Value.Contains(randNum)).Key;
		}

		public static char GetCharFromRandomizedHex(char randHex)
		{
			return hexCharacters.FirstOrDefault((KeyValuePair<char, string> x) => x.Value.Contains(randHex)).Key;
		}

		public static char GetCharacterByProductType(ProductType productType)
		{
			return productTypeCharacters[productType];
		}

		public static ProductType GetProductTypeByCharacter(char character)
		{
			return productTypeCharacters.FirstOrDefault((KeyValuePair<ProductType, char> x) => x.Value == character).Key;
		}

		public static string RandomizeHexString(string hexString)
		{
			string randomized = "";
			for (int i = 0; i < hexString.Length; i++)
			{
				randomized += RandomGenerator.GetRandomChar(hexCharacters[hexString[i]]);
			}
			return randomized;
		}

		public static string RandomizeNumberString(string numString)
		{
			string randomized = "";
			for (int i = 0; i < numString.Length; i++)
			{
				randomized += RandomGenerator.GetRandomChar(numberCharacters[numString[i]]);
			}
			return randomized;
		}

		public static string GetStringFromRandomizedHexString(string hexString)
		{
			string decoded = "";
			for (int i = 0; i < hexString.Length; i++)
			{
				decoded += GetCharFromRandomizedHex(hexString[i]);
			}
			return decoded;
		}

		public static int GetNumberFromRandomizedNumberString(string numString)
		{
			string decoded = "";
			for (int i = 0; i < numString.Length; i++)
			{
				decoded += GetCharFromRandomizedNumber(numString[i]);
			}
			if (!(decoded == "----"))
			{
				return int.Parse(decoded);
			}
			return -1;
		}
	}
}
