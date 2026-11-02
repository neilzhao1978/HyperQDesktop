namespace HyperQAnalysis.Utils
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

     class Encryption
    {
        public static string Sha256(string text)
        {
            StringBuilder builder = new StringBuilder();
            foreach (byte num2 in new SHA256Managed().ComputeHash(Encoding.UTF8.GetBytes(text)))
            {
                builder.Append(num2.ToString("x2"));
            }
            return builder.ToString();
        }
    }
}

