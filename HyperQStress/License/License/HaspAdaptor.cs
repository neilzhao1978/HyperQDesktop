using System;
using System.IO;

namespace License
{
	// HASP dongle support removed: the application is licensed through the
	// registry soft license only (RegistryHelper / ProductKey under
	// HKCU\Software\BSP\HyperQ Stress-emu). Every method reports "no dongle"
	// immediately instead of calling into the Aladdin HASP runtime, so no
	// connection attempts (and no LocalCommErr log spam) happen anymore.
	// The public surface is kept so existing callers still compile.
	public class HaspAdaptor
	{
		public static DateTime HASP_BASE_DATE = new DateTime(1970, 1, 1);

		public static bool Connect(int program)
		{
			return false;
		}

		public static bool Connect(int program, ref string info)
		{
			return false;
		}

		public static string HaspKeyInfo()
		{
			return "";
		}

		public static string HaspLicenseInfo()
		{
			return "";
		}

		public static DateTime GetCurrentTime()
		{
			return HASP_BASE_DATE.AddDays(1.0);
		}

		public static byte[] ReadMemory(int offset, int length)
		{
			return null;
		}

		public static bool WriteMemory(byte[] bytes, int offset, int length)
		{
			return false;
		}

		public static bool CreateC2VFile(Stream file)
		{
			return false;
		}

		public static bool LoadV2CFile(Stream file)
		{
			return false;
		}

		public static string Encrypt(string text)
		{
			return "";
		}

		public static string Decrypt(string text)
		{
			return "";
		}
	}
}
