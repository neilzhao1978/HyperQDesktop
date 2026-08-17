using System.Linq;

namespace HyperQAnalysis.Utils
{
	internal class TextUtils
	{
		private static string allowedCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

		public static bool ValidatePasswordRestrictions(string password)
		{
			if (password != null && password.Length >= 8 && password != null && password.Length <= 20)
			{
				for (int i = 0; i < password.Length; i++)
				{
					if (!allowedCharacters.Contains(password[i]))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
	}
}
