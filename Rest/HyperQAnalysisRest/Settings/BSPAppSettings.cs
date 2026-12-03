using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using AlgorithmInterface;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest.Settings
{
	public class BSPAppSettings
	{
		public class Defaults
		{
			public const int NUM_LEADS = 12;
			public const float HQ_RAZThreshold = 8f;
			public const float HQ_Borderline = 5f;
			public const bool HQ_ColorCurves = true;
			public const bool HQ_AgeThreshold = false;
			public const bool UseCustomICMI = false;
			public const float MaxPeakRatio = 3f;
			public const int HQ_MinPosLeads = 4;
			public const string DATE_FORMAT = "yyyy-MM-dd";
			public const int FILTER_Powerline = 50;
			public const int HQ_MaxQRSROI = 200;
			public const int PRINT_PAGES = 2;
		}

		private static readonly ILog _log;
		public static string[] LEAD_NAMES;
		public static int NUM_LEADS;
		public static int LONG_AVE_LEN;
		public static string DATE_FORMAT;
		public static string DEFAULT_DATA_DIR;
		private static string CURRENT_DATA_DIR;
		private static string LICENSE_ID;
		private static string PWD;
		public static float HQ_NoiseAvg;
		public static float HQ_RAZThreshold;
		public static float HQ_Borderline;
		public static bool HQ_ColorCurves;
		// HQ_AGE_THRESHOLD: 1 = the 一级关注 threshold follows the patient's age (共识标准, LeadThreshold);
		// 0 (default since 2026-12-03, also when missing) = HQ_RAZ_THRESHOLD for every age (企业标准).
		public static bool HQ_AgeThreshold;
		public static bool UseCustomICMI;
		public static float MaxPeakRatio;
		public static int HQ_MinPosLeads;
		public static int HQ_MaxQRSROI;
		public static int PRINT_PAGES;
		public static int FILTER_Powerline;
		public static int MinDiskSpaceMb;
		public static int MinRAMMb;
		public const int TYPE_DATA_DIR = 0;
		public const int TYPE_RAZ_THRESHOLD = 1;
		public const int TYPE_MIN_POS_LEADS = 2;
		public const int TYPE_DATE_FORMAT = 3;
		public const int TYPE_POWER_LINE_FILTER = 4;
		public const int TYPE_MAX_QRS = 5;
		public const int TYPE_LICENSE_ID = 6;
		public const int TYPE_MIN_DISK_SPACE = 7;
		public const int TYPE_MIN_RAM = 8;
		public const int AGE_TH_ICMI = 220;
		public const int ICMI_PT_LEAD_TH_AGE_CORR = 221;
		public const int ICMI_PT_LEAD_TH_AGE_STEEP = 222;
		private static string stressChars;
		private static string restChars;

		public static void UpdateSettings()
		{
			InitSettings();
			SetPropertyToEngine();
		}

		public static string GetCurrentFilesDirectory()
		{
			return CURRENT_DATA_DIR;
		}

		public static string GetLicenseID()
		{
			return LICENSE_ID;
		}

		public static string GetPwd()
		{
			return PWD;
		}

		public static bool IsRestKey(string key)
		{
			if (!string.IsNullOrEmpty(key) && key.Length > 13)
			{
				return restChars.Contains(key.Replace("-", "")[13].ToString());
			}
			return false;
		}

		public static bool IsStressKey(string key)
		{
			if (!string.IsNullOrEmpty(key) && key.Length > 13)
			{
				return stressChars.Contains(key.Replace("-", "")[13].ToString());
			}
			return false;
		}

		public static string GetCleanKey(string key)
		{
			key = key.Replace("-", "");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < key.Length; i++)
			{
				if (i != 1 && i != 3 && i != 9 && i != 13)
				{
					stringBuilder.Append(key[i]);
				}
			}
			return stringBuilder.ToString();
		}

		public static bool UpdateSettingParam(string param, int type)
		{
			string propertyKey = null;
			switch (type)
			{
			case 0:
				CURRENT_DATA_DIR = param;
				propertyKey = "FILES_DIRECTORY";
				break;
			case 1:
				HQ_RAZThreshold = float.Parse(param);
				propertyKey = "HQ_RAZ_THRESHOLD";
				break;
			case 2:
				HQ_MinPosLeads = int.Parse(param);
				propertyKey = "HQ_MIN_POS_LEADS";
				break;
			case 3:
				DATE_FORMAT = param;
				propertyKey = "DATE_FORMAT";
				break;
			case 4:
				FILTER_Powerline = int.Parse(param);
				propertyKey = "FILTER_POWERLINE";
				break;
			case 5:
				HQ_MaxQRSROI = int.Parse(param);
				propertyKey = "HQ_MAX_QRS";
				break;
			case 6:
				LICENSE_ID = param;
				propertyKey = "LICENSE";
				break;
			case 7:
				MinDiskSpaceMb = int.Parse(param);
				propertyKey = "MIN_DISK_SPACE_MB";
				break;
			case 8:
				MinRAMMb = int.Parse(param);
				propertyKey = "MIN_RAM_SPACE_MB";
				break;
			}
			bool success = true;
			try
			{
				FileStream fileStream = new FileStream(GetPropFile(), FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string fileContent = streamReader.ReadToEnd();
				streamReader.Close();
				fileStream.Close();
				StreamWriter streamWriter = new StreamWriter(new FileStream(GetPropFile(), FileMode.Truncate, FileAccess.Write));
				streamWriter.Write(SetPropertyLine(fileContent, propertyKey, param));
				streamWriter.Close();
				fileStream.Close();
				_log.Info("Setting changed: " + propertyKey + " = " + ((propertyKey == "LICENSE") ? "(hidden)" : param) + " (" + GetPropFile() + ")");
			}
			catch (Exception ex)
			{
				_log.Error("Failed to save setting " + propertyKey, ex);
				success = false;
			}
			return success;
		}

		// bsp.properties holds one "KEY value" pair per line, the value running to the end of the
		// line. A line whose first non-blank character is '#' is a comment: every reader ignores
		// it (its first word is no key) and saving a setting keeps it, like blank lines. A '#'
		// after a value is part of the value (a password or path may contain one).
		private static string LineKey(string line)
		{
			string trimmed = line.Trim();
			if (trimmed.Length == 0 || trimmed[0] == '#')
			{
				return null;
			}
			int end = trimmed.IndexOfAny(new char[2] { ' ', '\t' });
			return (end < 0) ? trimmed : trimmed.Substring(0, end);
		}

		// The file's text with every line of key set to "key value", or that line appended when
		// there is none; all other lines, comments and blank lines included, stay as they are.
		private static string SetPropertyLine(string fileContents, string key, string value)
		{
			StringBuilder contentBuilder = new StringBuilder();
			bool written = false;
			foreach (string line in Regex.Split(fileContents, "\r\n|\r|\n"))
			{
				if (string.Equals(LineKey(line), key, StringComparison.OrdinalIgnoreCase))
				{
					contentBuilder.AppendLine(key + " " + value);
					written = true;
				}
				else
				{
					contentBuilder.AppendLine(line);
				}
			}
			string text = contentBuilder.ToString().TrimEnd('\r', '\n');
			if (!written)
			{
				text = ((text.Length > 0) ? (text + Environment.NewLine) : "") + key + " " + value;
			}
			return text;
		}

		public const string LANGUAGE_KEY = "LANGUAGE";

		// The interface language: always Chinese (2026-11-05). A LANGUAGE line in bsp.properties or a
		// "language" app setting from an older version is ignored; the en / cn start argument still works.
		public static string GetLanguage()
		{
			return "cn";
		}

		// A key's value straight from bsp.properties, without InitSettings (the language is
		// needed before it); null when the key is missing or empty or the file cannot be read.
		public static string ReadProperty(string key)
		{
			try
			{
				string propFile = GetPropFile();
				if (!File.Exists(propFile))
				{
					return null;
				}
				foreach (string line in File.ReadAllLines(propFile))
				{
					if (string.Equals(LineKey(line), key, StringComparison.OrdinalIgnoreCase))
					{
						string value = line.Trim().Substring(key.Length).Trim();
						return (value.Length == 0) ? null : value;
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		// Writes "key value" into bsp.properties; comments and every other line stay.
		public static bool SaveProperty(string key, string value)
		{
			try
			{
				string propFile = GetPropFile();
				string fileContents = File.Exists(propFile) ? File.ReadAllText(propFile) : string.Empty;
				File.WriteAllText(propFile, SetPropertyLine(fileContents, key, value));
				_log.Info("Setting changed: " + key + " = " + value + " (" + propFile + ")");
				return true;
			}
			catch (Exception ex)
			{
				_log.Error("Failed to save setting " + key, ex);
				return false;
			}
		}

		public static string GetPropFile()
		{
			return Path.Combine(GetRunDir(), "../config/bsp.properties");
		}

		public static string GetMacAddress()
		{
			string macAddress = "";
			byte[] addressBytes = NetworkInterface.GetAllNetworkInterfaces()[0].GetPhysicalAddress().GetAddressBytes();
			for (int i = 0; i < addressBytes.Length; i++)
			{
				macAddress += addressBytes[i].ToString("X2");
				if (i != addressBytes.Length - 1)
				{
					macAddress += "-";
				}
			}
			return macAddress;
		}

		public static string GetHelpFile()
		{
			return Path.Combine(GetRunDir(), "../Help/HyperQ Analyzer Rest Help.chm");
		}

		public static bool IsMasterKey(string key)
		{
			return key == "YHHH-GBVA-L1ZE-BC7L";
		}

		public static string GetRunDir()
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}

		public static string GetRunDrive()
		{
			string runDir = GetRunDir();
			return runDir.Substring(0, runDir.IndexOf(":"));
		}

		public static RestTestHistory GetCurrHistorySetting(int index)
		{
			return new RestTestHistory
			{
				Index = index,
				RazThreshold = HQ_RAZThreshold,
				MinPositiveLeads = HQ_MinPosLeads,
				PowerLine = FILTER_Powerline,
				MaxQRS = HQ_MaxQRSROI
			};
		}

		public static RestTestHistory GetEmptyHistorySetting(int index, DateTime oldDT)
		{
			return new RestTestHistory
			{
				Index = index,
				RazThreshold = -1f,
				MinPositiveLeads = -1,
				PowerLine = -1,
				MaxQRS = -1,
				Created = oldDT
			};
		}

		private static void SetPropertyToEngine()
		{
			HyperQEngineAdaptor engine = HyperQEngineAdaptor.GetInstance();
			SettingName2AlgorithmIdConverter settingName2AlgorithmIdConverter = new SettingName2AlgorithmIdConverter();
			int idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_RAZThreshold");
			if (idForName != -1)
			{
				engine.SetParam(idForName, HQ_RAZThreshold);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MaxQRSROI");
			if (idForName != -1)
			{
				engine.SetParam(idForName, HQ_MaxQRSROI);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_NoiseAvg");
			if (idForName != -1)
			{
				engine.SetParam(idForName, HQ_NoiseAvg);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("ECG_Powerline5060");
			if (idForName != -1)
			{
				engine.SetParam(idForName, FILTER_Powerline);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_AdjLowHRAlg");
			if (idForName != -1)
			{
				engine.SetParam(idForName, 1f);
			}
		}

		private static char GetRandomChar()
		{
			string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			int index = 0;
			try
			{
				index = new Random().Next(0, 35);
			}
			catch
			{
				index = 7;
			}
			return chars[index];
		}

		private static void CastCharAndAppend(StringBuilder sb, char ch)
		{
			switch (ch)
			{
			case '0':
				sb.Append('H');
				break;
			case '1':
				sb.Append('M');
				break;
			case '2':
				sb.Append('V');
				break;
			case '3':
				sb.Append('W');
				break;
			case '4':
				sb.Append('O');
				break;
			case '5':
				sb.Append('Y');
				break;
			case '6':
				sb.Append('C');
				break;
			case '7':
				sb.Append('Q');
				break;
			case '8':
				sb.Append('F');
				break;
			case '9':
				sb.Append('D');
				break;
			case 'A':
				sb.Append('S');
				break;
			case 'B':
				sb.Append('R');
				break;
			case 'C':
				sb.Append('6');
				break;
			case 'D':
				sb.Append('9');
				break;
			case 'E':
				sb.Append('P');
				break;
			case 'F':
				sb.Append('8');
				break;
			case 'G':
				sb.Append('L');
				break;
			case 'H':
				sb.Append('0');
				break;
			case 'I':
				sb.Append('N');
				break;
			case 'J':
				sb.Append('T');
				break;
			case 'K':
				sb.Append('Z');
				break;
			case 'L':
				sb.Append('G');
				break;
			case 'M':
				sb.Append('1');
				break;
			case 'N':
				sb.Append('I');
				break;
			case 'O':
				sb.Append('4');
				break;
			case 'P':
				sb.Append('E');
				break;
			case 'Q':
				sb.Append('7');
				break;
			case 'R':
				sb.Append('B');
				break;
			case 'S':
				sb.Append('A');
				break;
			case 'T':
				sb.Append('J');
				break;
			case 'U':
				sb.Append('X');
				break;
			case 'V':
				sb.Append('2');
				break;
			case 'W':
				sb.Append('3');
				break;
			case 'X':
				sb.Append('U');
				break;
			case 'Y':
				sb.Append('5');
				break;
			case 'Z':
				sb.Append('K');
				break;
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				break;
			}
		}

		public static string MacAddressToLicenseID(string macAddr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < macAddr.Length; i++)
			{
				CastCharAndAppend(stringBuilder, macAddr[i]);
			}
			stringBuilder.Insert(1, GetRandomChar());
			stringBuilder.Insert(5, GetRandomChar());
			stringBuilder.Insert(8, GetRandomChar());
			stringBuilder.Insert(12, GetRandomChar());
			stringBuilder.Insert(4, '-');
			stringBuilder.Insert(9, '-');
			stringBuilder.Insert(14, '-');
			return stringBuilder.ToString();
		}

		public static string CPUIDToLicenseID(string CPUID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < CPUID.Length; i++)
			{
				if (i == 1 || i == 3 || i == 9 || i == 13)
				{
					stringBuilder.Append(GetRandomChar());
				}
				else
				{
					CastCharAndAppend(stringBuilder, CPUID[i]);
				}
			}
			stringBuilder.Insert(4, '-');
			stringBuilder.Insert(9, '-');
			stringBuilder.Insert(14, '-');
			return stringBuilder.ToString();
		}

		public static string LicenseIDToMacAddress(string licID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < licID.Length; i++)
			{
				switch (i)
				{
				case 0:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 2:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 3:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 5:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 7:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 8:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 11:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 12:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 13:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 16:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 17:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				case 18:
					CastCharAndAppend(stringBuilder, licID[i]);
					break;
				}
			}
			stringBuilder.Insert(2, '-');
			stringBuilder.Insert(5, '-');
			stringBuilder.Insert(8, '-');
			stringBuilder.Insert(11, '-');
			stringBuilder.Insert(14, '-');
			return stringBuilder.ToString();
		}

		public static void InitSettings()
		{
			PRINT_PAGES = Defaults.PRINT_PAGES;
			StreamReader streamReader = null;
			try
			{
				streamReader = new StreamReader(GetPropFile());
				string line;
				while ((line = streamReader.ReadLine()) != null)
				{
					try
					{
						char[] separator = new char[2] { ' ', '\t' };
						string[] parts = line.Split(separator, StringSplitOptions.RemoveEmptyEntries);
						if (parts.Length >= 2)
						{
							string settingName = parts[0];
							int startIndex = line.IndexOf(parts[1]);
							string settingValue = line.Substring(startIndex).Trim();
							if (settingName.ToUpper().Equals("HQ_RAZ_THRESHOLD"))
							{
								HQ_RAZThreshold = float.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("HQ_BORDERLINE"))
							{
								HQ_Borderline = float.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("HQ_AGE_THRESHOLD"))
							{
								HQ_AgeThreshold = settingValue.Trim() != "0" && !settingValue.Trim().Equals("false", StringComparison.OrdinalIgnoreCase);
							}
							else if (settingName.ToUpper().Equals("HQ_COLOR_CURVES"))
							{
								HQ_ColorCurves = settingValue.Trim() != "0" && !settingValue.Trim().Equals("false", StringComparison.OrdinalIgnoreCase);
							}
							else if (settingName.ToUpper().Equals("USE_CUSTOM_ICMI"))
							{
								UseCustomICMI = settingValue.Trim() == "1" || settingValue.Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
							}
							else if (settingName.ToUpper().Equals("HQ_MAX_PEAK_RATIO"))
							{
								MaxPeakRatio = float.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("HQ_NoiseAvg"))
							{
								HQ_NoiseAvg = float.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("HQ_MIN_POS_LEADS"))
							{
								HQ_MinPosLeads = int.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("HQ_MAX_QRS"))
							{
								HQ_MaxQRSROI = int.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("FILTER_POWERLINE"))
							{
								FILTER_Powerline = int.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("DATE_FORMAT"))
							{
								DATE_FORMAT = settingValue;
							}
							else if (settingName.ToUpper().Equals("FILES_DIRECTORY"))
							{
								CURRENT_DATA_DIR = settingValue;
							}
							else if (settingName.ToUpper().Equals("PRINT_PAGES"))
							{
								int printPages;
								if (int.TryParse(settingValue, out printPages) && (printPages == 1 || printPages == 2))
								{
									PRINT_PAGES = printPages;
								}
								else
								{
									PRINT_PAGES = Defaults.PRINT_PAGES;
									_log.Warn("PRINT_PAGES must be 1 or 2; using 2.");
								}
							}
							else if (settingName.ToUpper().Equals("LICENSE"))
							{
								LICENSE_ID = settingValue;
							}
							else if (settingName.ToUpper().Equals("SETTING_PASSWORD"))
							{
								PWD = settingValue;
							}
							else if (settingName.ToUpper().Equals("MIN_DISK_SPACE_MB"))
							{
								MinDiskSpaceMb = int.Parse(settingValue);
							}
							else if (settingName.ToUpper().Equals("MIN_RAM_SPACE_MB"))
							{
								MinRAMMb = int.Parse(settingValue);
							}
						}
					}
					catch (Exception ex)
					{
						_log.Error(ex.Message + " - Failed to parse:" + line);
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			finally
			{
				streamReader?.Close();
			}
		}

		static BSPAppSettings()
		{
			_log = LogManager.GetLogger(typeof(BSPAppSettings));
			LEAD_NAMES = new string[12]
			{
				"I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4",
				"V5", "V6"
			};
			NUM_LEADS = 12;
			LONG_AVE_LEN = 375;
			DATE_FORMAT = "yyyy-MM-dd";
			DEFAULT_DATA_DIR = "C:\\Temp";
			CURRENT_DATA_DIR = "C:\\Temp";
			LICENSE_ID = "NULL";
			PWD = "NULL";
			HQ_NoiseAvg = float.Parse("0");
			HQ_RAZThreshold = 8f;
			HQ_Borderline = 5f;
			HQ_ColorCurves = true;
			HQ_AgeThreshold = false;
			UseCustomICMI = false;
			MaxPeakRatio = 3f;
			HQ_MinPosLeads = 4;
			HQ_MaxQRSROI = 200;
			PRINT_PAGES = Defaults.PRINT_PAGES;
			FILTER_Powerline = 50;
			MinDiskSpaceMb = 200;
			MinRAMMb = 20;
			stressChars = "ACEGIKMOQSUWY02468";
			restChars = "BDFHJLNPRTVXZ13579";
		}
	}
}
