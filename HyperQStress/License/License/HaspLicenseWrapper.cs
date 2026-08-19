using System;
using System.Xml;
using log4net;

namespace License
{
	public class HaspLicenseWrapper
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(HaspLicenseWrapper));
		private static string KEY_MAX_COUNTER = "counter_fix";
		private static string KEY_CURR_COUNTER = "counter_var";
		private static string KEY_HASPID = "haspid";
		private static string KEY_EXP_DATE = "exp_date";
		private static long _testCounter = 0L;
		private static string _haspID = "";
		private static short _licenseMode = -1;

		public static long TestCounter
		{
			get
			{
				if (_testCounter == 0L && IsHaspConnected())
				{
					_testCounter = BytesArrayToInteger(HaspAdaptor.ReadMemory(0, 10));
				}
				return _testCounter;
			}
		}

		public static short LicenseMode
		{
			get
			{
				if (_licenseMode < 0 && IsHaspConnected())
				{
					_licenseMode = (short)BytesArrayToInteger(HaspAdaptor.ReadMemory(10, 2));
				}
				if (_licenseMode < 0)
				{
					// No dongle: the registry soft license has no mode bits, so
					// report Enterprise (all standard features enabled).
					return LicenseTypes.Enterprise;
				}
				return _licenseMode;
			}
		}

		public static bool DecrementCounter()
		{
			bool success = false;
			try
			{
				string info = "";
				success = HaspAdaptor.Connect(1, ref info);
				ParseCounterXML(info);
				HaspAdaptor.WriteMemory(IntegerToBytesArray(_testCounter, 10), 0, 10);
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				success = false;
			}
			return success;
		}

		public static DateTime ExpirationDate()
		{
			try
			{
				string secondsText = ParseXML(HaspAdaptor.HaspLicenseInfo(), KEY_EXP_DATE);
				long seconds = ((secondsText != "") ? Convert.ToInt64(secondsText) : 0);
				DateTime baseDate = HaspAdaptor.HASP_BASE_DATE;
				return baseDate.AddSeconds(seconds);
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return HaspAdaptor.HASP_BASE_DATE;
		}

		public static DateTime CurrentDateTime()
		{
			try
			{
				return HaspAdaptor.GetCurrentTime();
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return HaspAdaptor.HASP_BASE_DATE.AddDays(1.0);
		}

		public static bool IsHaspConnected()
		{
			// Dongle support removed — licensing is registry-only (RegistryHelper).
			return false;
		}

		public static string HaspNumber()
		{
			if (_haspID == "")
			{
				ParseKeyInfo(HaspAdaptor.HaspKeyInfo());
			}
			return _haspID;
		}

		private static void ParseCounterXML(string info)
		{
			string valueText = ParseXML(info, KEY_MAX_COUNTER);
			long maxCounter = ((valueText != "") ? Convert.ToInt64(valueText) : 0);
			valueText = ParseXML(info, KEY_CURR_COUNTER);
			long currCounter = ((valueText != "") ? Convert.ToInt64(valueText) : 0);
			_testCounter = maxCounter - currCounter;
		}

		private static void ParseKeyInfo(string info)
		{
			string haspId = ParseXML(info, KEY_HASPID);
			if (haspId != "")
			{
				_haspID = haspId;
			}
			else
			{
				_haspID = "";
			}
		}

		private static string BytesArrayToString(byte[] bytes)
		{
			if (bytes == null)
			{
				return "";
			}
			string chars = "";
			for (int i = 0; i < bytes.Length; i++)
			{
				chars += Convert.ToChar(bytes[i]);
			}
			return chars;
		}

		private static long BytesArrayToInteger(byte[] bytes)
		{
			long number = 0L;
			if (bytes != null)
			{
				try
				{
					number = Convert.ToInt64(BytesArrayToString(bytes));
				}
				catch (Exception ex)
				{
					_log.Error(ex);
				}
			}
			return number;
		}

		private static byte[] StringBytesArray(string value, int length)
		{
			byte[] bytes = new byte[length];
			for (int i = length; i > length - value.Length; i--)
			{
				bytes[i - 1] += Convert.ToByte(value[i - 1]);
			}
			return bytes;
		}

		private static byte[] IntegerToBytesArray(long value, int length)
		{
			string digits = value.ToString();
			if (digits.Length < length)
			{
				int padCount = length - digits.Length;
				for (int i = 0; i < padCount; i++)
				{
					digits = "0" + digits;
				}
			}
			return StringBytesArray(digits, length);
		}

		private static string ParseXML(string xml, string key)
		{
			if (xml == "")
			{
				return "";
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				return xmlDocument.GetElementsByTagName(key).Item(0).InnerText;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				return "";
			}
		}
	}
}
