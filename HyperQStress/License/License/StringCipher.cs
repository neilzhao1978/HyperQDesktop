using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace License
{
	public static class StringCipher
	{
		private const int Keysize = 256;
		private const int DerivationIterations = 1000;

		public static string Encrypt(string plainText, string passPhrase)
		{
			byte[] saltBytes = Generate256BitsOfRandomEntropy();
			byte[] ivBytes = Generate256BitsOfRandomEntropy();
			byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
			using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, saltBytes, 1000))
			{
				byte[] keyBytes = rfc2898DeriveBytes.GetBytes(32);
				using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
				{
					rijndaelManaged.BlockSize = 256;
					rijndaelManaged.Mode = CipherMode.CBC;
					rijndaelManaged.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform transform = rijndaelManaged.CreateEncryptor(keyBytes, ivBytes))
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
							{
								cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
								cryptoStream.FlushFinalBlock();
								byte[] cipherBytes = saltBytes.Concat(ivBytes).ToArray().Concat(memoryStream.ToArray())
									.ToArray();
								memoryStream.Close();
								cryptoStream.Close();
								return Convert.ToBase64String(cipherBytes);
							}
						}
					}
				}
			}
		}

		public static string Decrypt(string cipherText, string passPhrase)
		{
			byte[] cipherBytes = Convert.FromBase64String(cipherText);
			byte[] salt = cipherBytes.Take(32).ToArray();
			byte[] rgbIV = cipherBytes.Skip(32).Take(32).ToArray();
			byte[] cipherTextBytes = cipherBytes.Skip(64).Take(cipherBytes.Length - 64).ToArray();
			using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, salt, 1000))
			{
				byte[] keyBytes = rfc2898DeriveBytes.GetBytes(32);
				using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
				{
					rijndaelManaged.BlockSize = 256;
					rijndaelManaged.Mode = CipherMode.CBC;
					rijndaelManaged.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform transform = rijndaelManaged.CreateDecryptor(keyBytes, rgbIV))
					{
						using (MemoryStream memoryStream = new MemoryStream(cipherTextBytes))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read))
							{
								byte[] plainTextBytes = new byte[cipherTextBytes.Length];
								int count = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
								memoryStream.Close();
								cryptoStream.Close();
								return Encoding.UTF8.GetString(plainTextBytes, 0, count);
							}
						}
					}
				}
			}
		}

		private static byte[] Generate256BitsOfRandomEntropy()
		{
			byte[] randomBytes = new byte[32];
			using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
			{
				rNGCryptoServiceProvider.GetBytes(randomBytes);
				return randomBytes;
			}
		}
	}
}
