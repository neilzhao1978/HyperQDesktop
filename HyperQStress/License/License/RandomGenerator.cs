using System;
using System.Linq;
using System.Security.Cryptography;

namespace License
{
	internal class RandomGenerator
	{
		private static RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider();

		private static Random random = new Random();

		public static char GetRandomChar(string range)
		{
			int randomNumber = GetRandomNumber((byte)range.Length);
			return range[randomNumber - 1];
		}

		public static int GetRandomNumber(byte minValue, byte maxValue)
		{
			return GetRandomNumber((byte)(maxValue - minValue + 1)) + minValue - 1;
		}

		public static byte GetRandomNumber(byte maxValue)
		{
			if (maxValue <= 0)
			{
				throw new ArgumentOutOfRangeException("numberSides");
			}
			byte[] array = new byte[1];
			do
			{
				rngCsp.GetBytes(array);
			}
			while (!IsFairRoll(array[0], maxValue));
			return (byte)(array[0] % maxValue + 1);
		}

		public static string RandomString(int length)
		{
			return new string((from s in Enumerable.Repeat("ABCDEFGHJKLMNPQRSTUVWXYZ123456789abcdefghijkmnpqrstuvwxy", length)
				select s[random.Next(s.Length)]).ToArray());
		}

		private static bool IsFairRoll(byte roll, byte numSides)
		{
			int num = 255 / numSides;
			return roll < numSides * num;
		}
	}
}
