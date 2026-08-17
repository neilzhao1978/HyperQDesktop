using System;
using System.IO;
using System.Text;
using Aladdin.HASP;
using log4net;

namespace License
{
	public class HaspAdaptor
	{
		public static DateTime HASP_BASE_DATE = new DateTime(1970, 1, 1);

		private static readonly ILog _log = LogManager.GetLogger(typeof(HaspAdaptor));

		private const string vendorCodeString = "4PMFPiEsTVOCinNUgvrwrgbWHhAlmTa5Jf/wH1BMesccD7Bn0KEFNSWBY8lGQfEmqa7fc+8Ufe5YCSRodvMF64CMaMj8AcxhlBQaIq/v/putCwEEb39d6mk+EkBy/OxHMBoBnuTZD+iCSSOjhJ9OcMpj2ZONMuuW64RgBWPZTY9HSG56P+Ow/bQxyvPi0z6WhPD8nVyVTlxQx2j9V+8H3pLVIqT2Qrnbx7dNU4nNgpxVdP8oOWtTw/Kcz5RvspUTVXSWSJ08DeucRVjGpdC5Yx+bIDrNLAKlGjbL1D4EEaqqftn8RCeswW+Qu4VaU8JWXRIuT8OLHrbGYp7EK6LGykFsX1R3yQrDklYrxzpqV67Fk6Ya9XUQJJ5d1g2lIfo+4EqM5PehagpnQPTgYSSlG1VoKvyWTY7xz0At/v30F6ytnp5aSZ0C1BgwZPY4ImYwlFtbPyTItwLQVasQfn3YzsZSWkSy3p5BL28s8y+B+KNHVG6NRDGDpZiiv0yoMspj68/THGDu9UdaHHgex0lDz63E8XKrieU/FjSk3duNpFD7Kf6lxYZz5NgFBS/8lf0USeNnmIWuofMSXo/wPx+jTDLqJm8HMJ6RhYlZ8fxNYsNGTujBMSKfcN1Rp3VabwGd1tZHTZ+psMO7WxQ7OCBdYhSRIPtgeswTFOcVOOng0jwa63ArxVn/EGV8QGlOWhegxNhV/O05jHgLazdKV133nA0DwHENpl3w0vrZR7grNRLnpUovOI5BuLtl1HIACnMIcI699EWw6614ftnWQNEi7pQXZU0Pqru2bRzHVweMUcG7IC2Okq3lskVatCgfot4Own7Ce6hjW5zrp92SSPwOOQDC2iBTpOykPh9zSj4Ad+dY7tCbfCERrSGqGWC8Mhe2ok4BKCUF72bzKJ0DuZobumCSXAPZykGtBCcN0kZS3zU=";

		private static Hasp Connect(HaspFeature feature)
		{
			try
			{
				FeatureOptions add = FeatureOptions.NotRemote;
				feature.SetOptions(add, FeatureOptions.Default);
				Hasp hasp = new Hasp(feature);
				HaspStatus haspStatus = hasp.Login("4PMFPiEsTVOCinNUgvrwrgbWHhAlmTa5Jf/wH1BMesccD7Bn0KEFNSWBY8lGQfEmqa7fc+8Ufe5YCSRodvMF64CMaMj8AcxhlBQaIq/v/putCwEEb39d6mk+EkBy/OxHMBoBnuTZD+iCSSOjhJ9OcMpj2ZONMuuW64RgBWPZTY9HSG56P+Ow/bQxyvPi0z6WhPD8nVyVTlxQx2j9V+8H3pLVIqT2Qrnbx7dNU4nNgpxVdP8oOWtTw/Kcz5RvspUTVXSWSJ08DeucRVjGpdC5Yx+bIDrNLAKlGjbL1D4EEaqqftn8RCeswW+Qu4VaU8JWXRIuT8OLHrbGYp7EK6LGykFsX1R3yQrDklYrxzpqV67Fk6Ya9XUQJJ5d1g2lIfo+4EqM5PehagpnQPTgYSSlG1VoKvyWTY7xz0At/v30F6ytnp5aSZ0C1BgwZPY4ImYwlFtbPyTItwLQVasQfn3YzsZSWkSy3p5BL28s8y+B+KNHVG6NRDGDpZiiv0yoMspj68/THGDu9UdaHHgex0lDz63E8XKrieU/FjSk3duNpFD7Kf6lxYZz5NgFBS/8lf0USeNnmIWuofMSXo/wPx+jTDLqJm8HMJ6RhYlZ8fxNYsNGTujBMSKfcN1Rp3VabwGd1tZHTZ+psMO7WxQ7OCBdYhSRIPtgeswTFOcVOOng0jwa63ArxVn/EGV8QGlOWhegxNhV/O05jHgLazdKV133nA0DwHENpl3w0vrZR7grNRLnpUovOI5BuLtl1HIACnMIcI699EWw6614ftnWQNEi7pQXZU0Pqru2bRzHVweMUcG7IC2Okq3lskVatCgfot4Own7Ce6hjW5zrp92SSPwOOQDC2iBTpOykPh9zSj4Ad+dY7tCbfCERrSGqGWC8Mhe2ok4BKCUF72bzKJ0DuZobumCSXAPZykGtBCcN0kZS3zU=");
				bool num = hasp.IsLoggedIn();
				if (!num)
				{
					_log.Error("Hasp not connected: " + haspStatus);
				}
				return num ? hasp : null;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return null;
			}
		}

		private static void Disconnect(Hasp hasp)
		{
			hasp.Logout();
			hasp.Dispose();
		}

		public static bool Connect(int program)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.FromFeature(program));
				bool num = hasp != null;
				if (num)
				{
					Disconnect(hasp);
				}
				return num;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public static bool Connect(int program, ref string info)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.FromFeature(program));
				bool result = hasp.IsLoggedIn();
				hasp.GetSessionInfo(Hasp.SessionInfo, ref info);
				Disconnect(hasp);
				return result;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public static string HaspKeyInfo()
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.FromProgNum(0));
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return "";
				}
				string info = "";
				hasp.GetSessionInfo(Hasp.KeyInfo, ref info);
				Disconnect(hasp);
				return info;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return "";
			}
		}

		public static string HaspLicenseInfo()
		{
			try
			{
				string info = "";
				string format = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><haspformat root=\"hasp_info\"><feature><attribute name=\"id\" /><element name=\"license\" /></feature></haspformat>";
				Hasp.GetInfo("<?xml version=\"1.0\" encoding=\"UTF-8\" ?><haspscope/>", format, "4PMFPiEsTVOCinNUgvrwrgbWHhAlmTa5Jf/wH1BMesccD7Bn0KEFNSWBY8lGQfEmqa7fc+8Ufe5YCSRodvMF64CMaMj8AcxhlBQaIq/v/putCwEEb39d6mk+EkBy/OxHMBoBnuTZD+iCSSOjhJ9OcMpj2ZONMuuW64RgBWPZTY9HSG56P+Ow/bQxyvPi0z6WhPD8nVyVTlxQx2j9V+8H3pLVIqT2Qrnbx7dNU4nNgpxVdP8oOWtTw/Kcz5RvspUTVXSWSJ08DeucRVjGpdC5Yx+bIDrNLAKlGjbL1D4EEaqqftn8RCeswW+Qu4VaU8JWXRIuT8OLHrbGYp7EK6LGykFsX1R3yQrDklYrxzpqV67Fk6Ya9XUQJJ5d1g2lIfo+4EqM5PehagpnQPTgYSSlG1VoKvyWTY7xz0At/v30F6ytnp5aSZ0C1BgwZPY4ImYwlFtbPyTItwLQVasQfn3YzsZSWkSy3p5BL28s8y+B+KNHVG6NRDGDpZiiv0yoMspj68/THGDu9UdaHHgex0lDz63E8XKrieU/FjSk3duNpFD7Kf6lxYZz5NgFBS/8lf0USeNnmIWuofMSXo/wPx+jTDLqJm8HMJ6RhYlZ8fxNYsNGTujBMSKfcN1Rp3VabwGd1tZHTZ+psMO7WxQ7OCBdYhSRIPtgeswTFOcVOOng0jwa63ArxVn/EGV8QGlOWhegxNhV/O05jHgLazdKV133nA0DwHENpl3w0vrZR7grNRLnpUovOI5BuLtl1HIACnMIcI699EWw6614ftnWQNEi7pQXZU0Pqru2bRzHVweMUcG7IC2Okq3lskVatCgfot4Own7Ce6hjW5zrp92SSPwOOQDC2iBTpOykPh9zSj4Ad+dY7tCbfCERrSGqGWC8Mhe2ok4BKCUF72bzKJ0DuZobumCSXAPZykGtBCcN0kZS3zU=", ref info);
				return info;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return "";
			}
		}

		public static DateTime GetCurrentTime()
		{
			DateTime rtc = HASP_BASE_DATE.AddDays(1.0);
			try
			{
				Hasp hasp = Connect(HaspFeature.FromProgNum(0));
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return rtc;
				}
				hasp.GetRtc(ref rtc);
				Disconnect(hasp);
				return rtc;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return rtc;
			}
		}

		public static byte[] ReadMemory(int offset, int length)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return null;
				}
				HaspFile file = hasp.GetFile(HaspFileId.ReadWrite);
				if (!file.IsLoggedIn())
				{
					return null;
				}
				int size = 0;
				if (file.FileSize(ref size) != 0 && size < offset + length)
				{
					return null;
				}
				byte[] array = new byte[size];
				HaspStatus haspStatus = file.Read(array, 0, offset + length);
				byte[] array2 = new byte[length];
				Array.Copy(array, offset, array2, 0, length);
				if (haspStatus != 0)
				{
					return null;
				}
				Disconnect(hasp);
				return array2;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return null;
			}
		}

		public static bool WriteMemory(byte[] bytes, int offset, int length)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return false;
				}
				HaspFile file = hasp.GetFile(HaspFileId.ReadWrite);
				if (!file.IsLoggedIn())
				{
					return false;
				}
				int size = 0;
				if (file.FileSize(ref size) != 0 && size < offset + length)
				{
					return false;
				}
				if (file.Write(bytes, offset, length) != 0)
				{
					return false;
				}
				Disconnect(hasp);
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public static bool CreateC2VFile(Stream file)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return false;
				}
				string info = "";
				hasp.GetSessionInfo(Hasp.UpdateInfo, ref info);
				StreamWriter streamWriter = new StreamWriter(file);
				streamWriter.Write(info);
				streamWriter.Close();
				file.Close();
				Disconnect(hasp);
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public static bool LoadV2CFile(Stream file)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (hasp == null || !hasp.IsLoggedIn())
				{
					return false;
				}
				StreamReader streamReader = new StreamReader(file);
				char[] array = new char[(int)file.Length];
				streamReader.Read(array, 0, array.Length);
				string updateXml = new string(array);
				streamReader.Close();
				file.Close();
				string acknowledgeXml = null;
				if (Hasp.Update(updateXml, ref acknowledgeXml) != 0)
				{
					return false;
				}
				Disconnect(hasp);
				return true;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return false;
			}
		}

		public static string Encrypt(string text)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (null == hasp || !hasp.IsLoggedIn())
				{
					return "";
				}
				if (text.Length < 16)
				{
					text = CompleteWithZeros(text);
				}
				byte[] bytes = Encoding.Default.GetBytes(text);
				text = ((hasp.Encrypt(bytes) != 0) ? "" : Encoding.Default.GetString(bytes));
				Disconnect(hasp);
				return text;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return "";
			}
		}

		public static string Decrypt(string text)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.Default);
				if (null == hasp || !hasp.IsLoggedIn())
				{
					return "";
				}
				byte[] bytes = Encoding.Default.GetBytes(text);
				if (hasp.Decrypt(bytes) == HaspStatus.StatusOk)
				{
					text = Encoding.Default.GetString(bytes);
					text = RemoveZeros(text);
				}
				else
				{
					text = "";
				}
				Disconnect(hasp);
				return text;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return "";
			}
		}

		private static string CompleteWithZeros(string str)
		{
			return "0000000000000000".Insert(16, str).Remove(0, str.Length);
		}

		private static string RemoveZeros(string str)
		{
			if (str == "")
			{
				return "";
			}
			string text = str;
			while (text.Length > 1 && text[0] == '0')
			{
				text = text.Remove(0, 1);
			}
			return text;
		}
	}
}
