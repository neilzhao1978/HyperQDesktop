using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using AlgorithmInterface;
using HyperQAnalysis.Utils;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.Settings
{
	public class BSPAppSettings
	{
		public class Defaults
		{
			public const int NUM_LEADS = 12;
			public const int HQ_MaxQRSROI = 119;
			public const float HQ_MinAbsReduction = 1f;
			public const int HQ_MinRelReduction = 50;
			public const int HQ_MinOfSHRLeadsForSHRPatient = 3;
			public const int HQ_MinValidLeadForNonSignificant = 9;
			public const int HQ_TimeFrameStartShift = -100;
			public const int HQ_TimeFrameEndShift = 20;
			public const int FILTER_Powerline = 50;
			public const bool HQ_ColorCurves = true;
			public const int PRINT_PAGES = 2;
			public const string SHORT_DATE_FORMAT = "yyyy-MM-dd";
			public const int MinDiskSpaceMb = 200;
			public const int MinRAMMb = 20;
		}

		private static readonly ILog _log;
		public static string[] LEAD_NAMES;
		public static int NUM_LEADS;
		public static int LONG_AVE_LEN;
		public static float HQ_MinAbsReduction;
		public static int HQ_MinRelReduction;
		public static int HQ_MaxQRSROI;
		public static int HQ_MinOfSHRLeadsForSHRPatient;
		public static int HQ_MinValidLeadForNonSignificant;
		public static int HQ_TimeFrameStartShift;
		public static int HQ_TimeFrameEndShift;
		public static int FILTER_Powerline;
		public static bool HQ_ColorCurves;
		public static int PRINT_PAGES;
		public static string SHORT_DATE_FORMAT;
		// Startup check (Program.CheckFreeSpace): the least free disk space / RAM in MB.
		public static int MinDiskSpaceMb;
		public static int MinRAMMb;
		public static string DEFAULT_DATA_DIR;
		private static string CURRENT_DATA_DIR;
		private static string LICENSE_ID;
		private static string PASSWORD;
		private static string USERNAME;
		private static string PWD;
		public const int TYPE_DATA_DIR = 0;
		public const int TYPE_ABS_REDUCTION = 1;
		public const int TYPE_REL_REDUCTION = 2;
		public const int TYPE_MIN_POS_LEADS = 3;
		public const int TYPE_VALID_POS_LEADS = 4;
		public const int TYPE_ONSET = 5;
		public const int TYPE_OFFSET = 6;
		public const int TYPE_POWER_LINE_FILTER = 7;
		public const int TYPE_MAX_QRS = 8;
		public const int TYPE_DATE_FORMAT = 9;
		public const int TYPE_LICENSE_ID = 10;
		public const int TYPE_PASSWORD = 11;
		public const int TYPE_USERNAME = 12;
		public static string PROTOCOL_NAME;
		public const int TYPE_PROTOCOL = 13;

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

		public static bool UpdateSettingParam(string param, int type)
		{
			string key = null;
			switch (type)
			{
			case 0:
				CURRENT_DATA_DIR = param;
				key = "FILES_DIRECTORY";
				break;
			case 1:
				HQ_MinAbsReduction = float.Parse(param);
				key = "HQ_ABS_REDUCTION";
				break;
			case 2:
				HQ_MinRelReduction = int.Parse(param);
				key = "HQ_REL_REDUCTION";
				break;
			case 3:
				HQ_MinOfSHRLeadsForSHRPatient = int.Parse(param);
				key = "HQ_MIN_POS_LEADS";
				break;
			case 4:
				HQ_MinValidLeadForNonSignificant = int.Parse(param);
				key = "HQ_MIN_VALID_LEADS";
				break;
			case 5:
				HQ_TimeFrameStartShift = int.Parse(param);
				key = "HQ_ONSET";
				break;
			case 6:
				HQ_TimeFrameEndShift = int.Parse(param);
				key = "HQ_OFFSET";
				break;
			case 7:
				FILTER_Powerline = int.Parse(param);
				key = "FILTER_POWERLINE";
				break;
			case 8:
				HQ_MaxQRSROI = int.Parse(param);
				key = "HQ_MAX_QRS";
				break;
			case 9:
				SHORT_DATE_FORMAT = param;
				key = "SHORT_DATE_FORMAT";
				break;
			case 10:
				LICENSE_ID = param;
				key = "LICENSE";
				break;
			case 11:
				param = Encryption.Sha256(param);
				PASSWORD = param;
				key = "PASSWORD";
				break;
			case 12:
				USERNAME = param;
				key = "USERNAME";
				break;
			case 13:
				PROTOCOL_NAME = param;
				key = "PROTOCOL";
				break;
			}
			bool success = true;
			try
			{
				string propFile = GetPropFile();
				if (!File.Exists(propFile))
				{
					File.Create(propFile).Close();
				}
				FileStream fileStream = new FileStream(propFile, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string fileContents = streamReader.ReadToEnd();
				streamReader.Close();
				fileStream.Close();
				StreamWriter streamWriter = new StreamWriter(new FileStream(propFile, FileMode.Truncate, FileAccess.Write));
				streamWriter.Write(SetPropertyLine(fileContents, key, param));
				streamWriter.Close();
				_log.Info("Setting changed: " + key + " = " + ((key == "PASSWORD" || key == "LICENSE") ? "(hidden)" : param) + " (" + propFile + ")");
			}
			catch (Exception message)
			{
				_log.Error("Failed to save setting " + key, message);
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

		// The interface language (cn / en): LANGUAGE in bsp.properties, else the "language" app
		// setting the exe config held before it moved here (2026-10-31), else Chinese.
		public static string GetLanguage()
		{
			return ReadProperty(LANGUAGE_KEY) ?? System.Configuration.ConfigurationManager.AppSettings["language"] ?? "cn";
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

		public static string GetHelpFile()
		{
			return Path.Combine(GetRunDir(), "../Help/HyperQ Analyzer Help.chm");
		}

		public static string GetRunDir()
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}

		public static StressTestHistory GetEmptyHistorySetting(int index, DateTime oldDT)
		{
			return new StressTestHistory
			{
				Index = index,
				AbsReduction = -1f,
				AbsReductionThr = -1f,
				RelReduction = -1,
				RelReductionThr = -1f,
				MaxQRS = -1,
				MinPosLeads = -1,
				MinValidLeads = -1,
				OnSet = -1,
				OffSet = -1,
				PowerLineFilter = -1,
				Created = oldDT
			};
		}

		public static StressTestHistory GetCurrHistorySetting(int index)
		{
			return new StressTestHistory
			{
				Index = index,
				AbsReduction = HQ_MinAbsReduction,
				AbsReductionThr = HQ_MinAbsReduction,
				RelReduction = HQ_MinRelReduction,
				RelReductionThr = HQ_MinRelReduction,
				MaxQRS = HQ_MaxQRSROI,
				MinPosLeads = HQ_MinOfSHRLeadsForSHRPatient,
				MinValidLeads = HQ_MinValidLeadForNonSignificant,
				OnSet = HQ_TimeFrameStartShift,
				OffSet = HQ_TimeFrameEndShift,
				PowerLineFilter = FILTER_Powerline
			};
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
							string key = parts[0];
							int startIndex = line.IndexOf(parts[1]);
							string settingValue = line.Substring(startIndex).Trim();
							if (key.ToUpper().Equals("HQ_ABS_REDUCTION"))
							{
								HQ_MinAbsReduction = float.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_REL_REDUCTION"))
							{
								HQ_MinRelReduction = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_MAX_QRS"))
							{
								HQ_MaxQRSROI = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_MIN_POS_LEADS"))
							{
								HQ_MinOfSHRLeadsForSHRPatient = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_MIN_VALID_LEADS"))
							{
								HQ_MinValidLeadForNonSignificant = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_ONSET"))
							{
								HQ_TimeFrameStartShift = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_OFFSET"))
							{
								HQ_TimeFrameEndShift = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("FILTER_POWERLINE"))
							{
								FILTER_Powerline = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("HQ_COLOR_CURVES"))
							{
								HQ_ColorCurves = settingValue.Trim() != "0" && !settingValue.Trim().Equals("false", StringComparison.OrdinalIgnoreCase);
							}
							else if (key.ToUpper().Equals("SHORT_DATE_FORMAT"))
							{
								SHORT_DATE_FORMAT = settingValue;
							}
							else if (key.ToUpper().Equals("FILES_DIRECTORY"))
							{
								CURRENT_DATA_DIR = settingValue;
							}
							else if (key.ToUpper().Equals("PRINT_PAGES"))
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
							else if (key.ToUpper().Equals("LICENSE"))
							{
								LICENSE_ID = settingValue;
							}
							else if (key.ToUpper().Equals("SETTING_PASSWORD"))
							{
								PWD = settingValue;
							}
							else if (key.ToUpper().Equals("MIN_DISK_SPACE_MB"))
							{
								MinDiskSpaceMb = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("MIN_RAM_SPACE_MB"))
							{
								MinRAMMb = int.Parse(settingValue);
							}
							else if (key.ToUpper().Equals("PASSWORD"))
							{
								PASSWORD = settingValue;
							}
							else if (key.ToUpper().Equals("USERNAME"))
							{
								USERNAME = settingValue;
							}
							else if (key.ToUpper().Equals("PROTOCOL"))
							{
								PROTOCOL_NAME = settingValue;
							}
						}
						else if (parts.Length == 1 && parts[0].ToUpper().Equals("PROTOCOL"))
						{
							// "PROTOCOL" with no value: no default protocol (the template's default).
							PROTOCOL_NAME = "";
						}
					}
					catch (Exception ex)
					{
						_log.Error(ex.Message + " - Failed to parse:" + line);
					}
				}
			}
			catch
			{
			}
			finally
			{
				streamReader?.Close();
			}
		}

		public static string GetPwd()
		{
			return PWD;
		}

		public static string GetPassword()
		{
			return PASSWORD;
		}

		public static bool MatchLogin(string password)
		{
			bool flag = Encryption.Sha256(password) == PASSWORD;
			_log.Info(flag ? "Password check passed" : "Password check FAILED");
			return flag;
		}

		public static bool MatchLogin(string username, string password)
		{
			bool flag = USERNAME == username && Encryption.Sha256(password) == PASSWORD;
			_log.Info((flag ? "Login succeeded" : "Login FAILED") + " for user '" + username + "'");
			return flag;
		}

		public static void SetHistoryPropertyToEngine(StressTestHistory stressTestHistory)
		{
			HyperQEngineAdaptor instance = HyperQEngineAdaptor.GetInstance();
			int idForName = new SettingName2AlgorithmIdConverter().GetIdForName("HQ_MinAbsReduction");
			if (idForName != -1)
			{
				instance.SetParam(idForName, stressTestHistory.AbsReduction);
			}
		}

		public static void SetPropertyToEngine()
		{
			HyperQEngineAdaptor instance = HyperQEngineAdaptor.GetInstance();
			SettingName2AlgorithmIdConverter settingName2AlgorithmIdConverter = new SettingName2AlgorithmIdConverter();
			int idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MinAbsReduction");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_MinAbsReduction);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MinRelReduction");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_MinRelReduction);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MaxQRSROI");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_MaxQRSROI);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MinValidLeadForNonSignificant");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_MinValidLeadForNonSignificant);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_MinOfSHRLeadsForSHRPatient");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_MinOfSHRLeadsForSHRPatient);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_TimeFrameStartShift");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_TimeFrameStartShift);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_TimeFrameEndShift");
			if (idForName != -1)
			{
				instance.SetParam(idForName, HQ_TimeFrameEndShift);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("ECG_Powerline5060");
			if (idForName != -1)
			{
				instance.SetParam(idForName, FILTER_Powerline);
			}
			idForName = settingName2AlgorithmIdConverter.GetIdForName("HQ_AdjLowHRAlg");
			if (idForName != -1)
			{
				instance.SetParam(idForName, 1f);
			}
		}

		static BSPAppSettings()
		{
			PROTOCOL_NAME = "";
			_log = LogManager.GetLogger(typeof(BSPAppSettings));
			LEAD_NAMES = new string[12]
			{
				"I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4",
				"V5", "V6"
			};
			NUM_LEADS = 12;
			LONG_AVE_LEN = 375;
			HQ_MinAbsReduction = 1f;
			HQ_MinRelReduction = 50;
			HQ_MaxQRSROI = 119;
			HQ_MinOfSHRLeadsForSHRPatient = 3;
			HQ_MinValidLeadForNonSignificant = 9;
			HQ_TimeFrameStartShift = -100;
			HQ_TimeFrameEndShift = 20;
			FILTER_Powerline = 50;
			HQ_ColorCurves = true;
			PRINT_PAGES = Defaults.PRINT_PAGES;
			SHORT_DATE_FORMAT = "yyyy-MM-dd";
			MinDiskSpaceMb = Defaults.MinDiskSpaceMb;
			MinRAMMb = Defaults.MinRAMMb;
			DEFAULT_DATA_DIR = "C:\\Temp";
			CURRENT_DATA_DIR = "C:\\Temp";
			LICENSE_ID = "NULL";
			PASSWORD = Encryption.Sha256("HyperQ");
			USERNAME = "BSP";
			PWD = "HyperQ";
		}
	}
}
