using System.Security.Cryptography;
using System.Text;

namespace HyperQAnalysis.Utils
{
	internal class Encryption
	{
		public static string Sha256(string text)
		{
			SHA256Managed sHA256Managed = new SHA256Managed();
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = sHA256Managed.ComputeHash(Encoding.UTF8.GetBytes(text));
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
	}
}
