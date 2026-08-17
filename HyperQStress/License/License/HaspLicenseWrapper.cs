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
				try
				{
					return _licenseMode;
				}
				catch (Exception)
				{
					return LicenseTypes.Enterprise;
				}
			}
		}

		public static bool DecrementCounter()
		{
			bool flag = false;
			try
			{
				string info = "";
				flag = HaspAdaptor.Connect(1, ref info);
				ParseCounterXML(info);
				HaspAdaptor.WriteMemory(IntegerToBytesArray(_testCounter, 10), 0, 10);
			}
			catch (Exception message)
			{
				_log.Error(message);
				flag = false;
			}
			return flag;
		}

		public static DateTime ExpirationDate()
		{
			try
			{
				string text = ParseXML(HaspAdaptor.HaspLicenseInfo(), KEY_EXP_DATE);
				long num = ((text != "") ? Convert.ToInt64(text) : 0);
				DateTime hASP_BASE_DATE = HaspAdaptor.HASP_BASE_DATE;
				return hASP_BASE_DATE.AddSeconds(num);
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			return HaspAdaptor.HASP_BASE_DATE;
		}

		public static DateTime CurrentDateTime()
		{
			try
			{
				return HaspAdaptor.GetCurrentTime();
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			return HaspAdaptor.HASP_BASE_DATE.AddDays(1.0);
		}

		public static bool IsHaspConnected()
		{
			return HaspAdaptor.Connect(0);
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
			string text = ParseXML(info, KEY_MAX_COUNTER);
			long num = ((text != "") ? Convert.ToInt64(text) : 0);
			text = ParseXML(info, KEY_CURR_COUNTER);
			long num2 = ((text != "") ? Convert.ToInt64(text) : 0);
			_testCounter = num - num2;
		}

		private static void ParseKeyInfo(string info)
		{
			string text = ParseXML(info, KEY_HASPID);
			if (text != "")
			{
				_haspID = text;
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
			string text = "";
			for (int i = 0; i < bytes.Length; i++)
			{
				text += Convert.ToChar(bytes[i]);
			}
			return text;
		}

		private static long BytesArrayToInteger(byte[] bytes)
		{
			long result = 0L;
			if (bytes != null)
			{
				try
				{
					result = Convert.ToInt64(BytesArrayToString(bytes));
				}
				catch (Exception message)
				{
					_log.Error(message);
				}
			}
			return result;
		}

		private static byte[] StringBytesArray(string value, int length)
		{
			byte[] array = new byte[length];
			for (int num = length; num > length - value.Length; num--)
			{
				array[num - 1] += Convert.ToByte(value[num - 1]);
			}
			return array;
		}

		private static byte[] IntegerToBytesArray(long value, int length)
		{
			string text = value.ToString();
			if (text.Length < length)
			{
				int num = length - text.Length;
				for (int i = 0; i < num; i++)
				{
					text = "0" + text;
				}
			}
			return StringBytesArray(text, length);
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
			catch (Exception message)
			{
				_log.Error(message);
				return "";
			}
		}
	}
}
