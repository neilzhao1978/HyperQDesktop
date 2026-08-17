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
				FeatureOptions options = FeatureOptions.NotRemote;
				feature.SetOptions(options, FeatureOptions.Default);
				Hasp hasp = new Hasp(feature);
				HaspStatus haspStatus = hasp.Login("4PMFPiEsTVOCinNUgvrwrgbWHhAlmTa5Jf/wH1BMesccD7Bn0KEFNSWBY8lGQfEmqa7fc+8Ufe5YCSRodvMF64CMaMj8AcxhlBQaIq/v/putCwEEb39d6mk+EkBy/OxHMBoBnuTZD+iCSSOjhJ9OcMpj2ZONMuuW64RgBWPZTY9HSG56P+Ow/bQxyvPi0z6WhPD8nVyVTlxQx2j9V+8H3pLVIqT2Qrnbx7dNU4nNgpxVdP8oOWtTw/Kcz5RvspUTVXSWSJ08DeucRVjGpdC5Yx+bIDrNLAKlGjbL1D4EEaqqftn8RCeswW+Qu4VaU8JWXRIuT8OLHrbGYp7EK6LGykFsX1R3yQrDklYrxzpqV67Fk6Ya9XUQJJ5d1g2lIfo+4EqM5PehagpnQPTgYSSlG1VoKvyWTY7xz0At/v30F6ytnp5aSZ0C1BgwZPY4ImYwlFtbPyTItwLQVasQfn3YzsZSWkSy3p5BL28s8y+B+KNHVG6NRDGDpZiiv0yoMspj68/THGDu9UdaHHgex0lDz63E8XKrieU/FjSk3duNpFD7Kf6lxYZz5NgFBS/8lf0USeNnmIWuofMSXo/wPx+jTDLqJm8HMJ6RhYlZ8fxNYsNGTujBMSKfcN1Rp3VabwGd1tZHTZ+psMO7WxQ7OCBdYhSRIPtgeswTFOcVOOng0jwa63ArxVn/EGV8QGlOWhegxNhV/O05jHgLazdKV133nA0DwHENpl3w0vrZR7grNRLnpUovOI5BuLtl1HIACnMIcI699EWw6614ftnWQNEi7pQXZU0Pqru2bRzHVweMUcG7IC2Okq3lskVatCgfot4Own7Ce6hjW5zrp92SSPwOOQDC2iBTpOykPh9zSj4Ad+dY7tCbfCERrSGqGWC8Mhe2ok4BKCUF72bzKJ0DuZobumCSXAPZykGtBCcN0kZS3zU=");
				bool loggedIn = hasp.IsLoggedIn();
				if (!loggedIn)
				{
					_log.Error("Hasp not connected: " + haspStatus);
				}
				return loggedIn ? hasp : null;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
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
				bool connected = hasp != null;
				if (connected)
				{
					Disconnect(hasp);
				}
				return connected;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				return false;
			}
		}

		public static bool Connect(int program, ref string info)
		{
			try
			{
				Hasp hasp = Connect(HaspFeature.FromFeature(program));
				bool loggedIn = hasp.IsLoggedIn();
				hasp.GetSessionInfo(Hasp.SessionInfo, ref info);
				Disconnect(hasp);
				return loggedIn;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
				byte[] buffer = new byte[size];
				HaspStatus haspStatus = file.Read(buffer, 0, offset + length);
				byte[] data = new byte[length];
				Array.Copy(buffer, offset, data, 0, length);
				if (haspStatus != 0)
				{
					return null;
				}
				Disconnect(hasp);
				return data;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
				char[] buffer = new char[(int)file.Length];
				streamReader.Read(buffer, 0, buffer.Length);
				string updateXml = new string(buffer);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			catch (Exception ex)
			{
				_log.Error(ex);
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
			string trimmed = str;
			while (trimmed.Length > 1 && trimmed[0] == '0')
			{
				trimmed = trimmed.Remove(0, 1);
			}
			return trimmed;
		}
	}
}
