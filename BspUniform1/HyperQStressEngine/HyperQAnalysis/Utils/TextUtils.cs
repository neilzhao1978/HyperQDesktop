namespace HyperQAnalysis.Utils
{
    using System;
    using System.Linq;

     class TextUtils
    {
        private static string allowedCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

        public static bool ValidatePasswordRestrictions(string password)
        {
            if (((password == null) || (password.Length < 8)) || ((password == null) || (password.Length > 20)))
            {
                return false;
            }
            for (int i = 0; i < password.Length; i++)
            {
                if (!Enumerable.Contains<char>(allowedCharacters, password[i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}

