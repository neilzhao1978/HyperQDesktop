using System.Security.Cryptography;
using System.Text;

namespace HyperQAnalysis.Utils
{
	internal class Encryption
	{
		public static string Sha256(string text)
		{
			SHA256Managed sha256 = new SHA256Managed();
			StringBuilder hexBuilder = new StringBuilder();
			byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
			foreach (byte hashByte in hash)
			{
				hexBuilder.Append(hashByte.ToString("x2"));
			}
			return hexBuilder.ToString();
		}
	}
}
