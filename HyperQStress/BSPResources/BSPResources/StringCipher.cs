using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BSPResources
{
	internal static class StringCipher
	{
		private const int Keysize = 256;
		private const int DerivationIterations = 1000;

		public static string Encrypt(string plainText, string passPhrase)
		{
			byte[] saltBytes = Generate256BitsOfRandomEntropy();
			byte[] ivBytes = Generate256BitsOfRandomEntropy();
			byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
			using (Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(passPhrase, saltBytes, 1000))
			{
				byte[] keyBytes = keyDerivation.GetBytes(32);
				using (RijndaelManaged rijndaelCipher = new RijndaelManaged())
				{
					rijndaelCipher.BlockSize = 256;
					rijndaelCipher.Mode = CipherMode.CBC;
					rijndaelCipher.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform encryptor = rijndaelCipher.CreateEncryptor(keyBytes, ivBytes))
					{
						using (MemoryStream encryptedStream = new MemoryStream())
						{
							using (CryptoStream cryptoStream = new CryptoStream(encryptedStream, encryptor, CryptoStreamMode.Write))
							{
								cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
								cryptoStream.FlushFinalBlock();
								byte[] cipherTextBytes = saltBytes.Concat(ivBytes).ToArray().Concat(encryptedStream.ToArray())
									.ToArray();
								encryptedStream.Close();
								cryptoStream.Close();
								return Convert.ToBase64String(cipherTextBytes);
							}
						}
					}
				}
			}
		}

		public static string Decrypt(string cipherText, string passPhrase)
		{
			byte[] cipherTextWithSaltAndIv = Convert.FromBase64String(cipherText);
			byte[] salt = cipherTextWithSaltAndIv.Take(32).ToArray();
			byte[] ivBytes = cipherTextWithSaltAndIv.Skip(32).Take(32).ToArray();
			byte[] cipherTextBytes = cipherTextWithSaltAndIv.Skip(64).Take(cipherTextWithSaltAndIv.Length - 64).ToArray();
			using (Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(passPhrase, salt, 1000))
			{
				byte[] keyBytes = keyDerivation.GetBytes(32);
				using (RijndaelManaged rijndaelCipher = new RijndaelManaged())
				{
					rijndaelCipher.BlockSize = 256;
					rijndaelCipher.Mode = CipherMode.CBC;
					rijndaelCipher.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform decryptor = rijndaelCipher.CreateDecryptor(keyBytes, ivBytes))
					{
						using (MemoryStream cipherMemoryStream = new MemoryStream(cipherTextBytes))
						{
							using (CryptoStream cryptoStream = new CryptoStream(cipherMemoryStream, decryptor, CryptoStreamMode.Read))
							{
								byte[] plainTextBytes = new byte[cipherTextBytes.Length];
								int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
								cipherMemoryStream.Close();
								cryptoStream.Close();
								return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
							}
						}
					}
				}
			}
		}

		private static byte[] Generate256BitsOfRandomEntropy()
		{
			byte[] randomBytes = new byte[32];
			using (RNGCryptoServiceProvider rngProvider = new RNGCryptoServiceProvider())
			{
				rngProvider.GetBytes(randomBytes);
				return randomBytes;
			}
		}
	}
}
