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

			public const string SHORT_DATE_FORMAT = "dd/MM/yyyy";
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

		public static string SHORT_DATE_FORMAT;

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
			string text = null;
			switch (type)
			{
			case 0:
				CURRENT_DATA_DIR = param;
				text = "FILES_DIRECTORY";
				break;
			case 1:
				HQ_MinAbsReduction = float.Parse(param);
				text = "HQ_ABS_REDUCTION";
				break;
			case 2:
				HQ_MinRelReduction = int.Parse(param);
				text = "HQ_REL_REDUCTION";
				break;
			case 3:
				HQ_MinOfSHRLeadsForSHRPatient = int.Parse(param);
				text = "HQ_MIN_POS_LEADS";
				break;
			case 4:
				HQ_MinValidLeadForNonSignificant = int.Parse(param);
				text = "HQ_MIN_VALID_LEADS";
				break;
			case 5:
				HQ_TimeFrameStartShift = int.Parse(param);
				text = "HQ_ONSET";
				break;
			case 6:
				HQ_TimeFrameEndShift = int.Parse(param);
				text = "HQ_OFFSET";
				break;
			case 7:
				FILTER_Powerline = int.Parse(param);
				text = "FILTER_POWERLINE";
				break;
			case 8:
				HQ_MaxQRSROI = int.Parse(param);
				text = "HQ_MAX_QRS";
				break;
			case 9:
				SHORT_DATE_FORMAT = param;
				text = "SHORT_DATE_FORMAT";
				break;
			case 10:
				LICENSE_ID = param;
				text = "LICENSE";
				break;
			case 11:
				param = Encryption.Sha256(param);
				PASSWORD = param;
				text = "PASSWORD";
				break;
			case 12:
				USERNAME = param;
				text = "USERNAME";
				break;
			case 13:
				PROTOCOL_NAME = param;
				text = "PROTOCOL";
				break;
			}
			bool result = true;
			try
			{
				string propFile = GetPropFile();
				if (!File.Exists(propFile))
				{
					File.Create(propFile).Close();
				}
				FileStream fileStream = new FileStream(propFile, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				StringBuilder stringBuilder = new StringBuilder();
				string text2 = streamReader.ReadToEnd();
				if (text2.Contains(text))
				{
					string[] array = Regex.Split(text2, "\r\n|\r|\n");
					foreach (string text3 in array)
					{
						if (text3.Trim().StartsWith(text))
						{
							stringBuilder.AppendLine(text + " " + param);
						}
						else if (!string.IsNullOrEmpty(text3))
						{
							stringBuilder.AppendLine(text3);
						}
					}
				}
				else
				{
					stringBuilder.AppendLine(text2.TrimEnd('\r', '\n'));
					stringBuilder.Append(text + " " + param);
				}
				streamReader.Close();
				fileStream.Close();
				StreamWriter streamWriter = new StreamWriter(new FileStream(propFile, FileMode.Truncate, FileAccess.Write));
				streamWriter.Write(stringBuilder.ToString().Trim('\n'));
				streamWriter.Close();
			}
			catch (Exception message)
			{
				_log.Error(message);
				result = false;
			}
			return result;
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
			StreamReader streamReader = null;
			try
			{
				streamReader = new StreamReader(GetPropFile());
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					try
					{
						char[] separator = new char[2] { ' ', '\t' };
						string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length >= 2)
						{
							string text2 = array[0];
							int startIndex = text.IndexOf(array[1]);
							string text3 = text.Substring(startIndex).Trim();
							if (text2.ToUpper().Equals("HQ_ABS_REDUCTION"))
							{
								HQ_MinAbsReduction = float.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_REL_REDUCTION"))
							{
								HQ_MinRelReduction = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_MAX_QRS"))
							{
								HQ_MaxQRSROI = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_MIN_POS_LEADS"))
							{
								HQ_MinOfSHRLeadsForSHRPatient = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_MIN_VALID_LEADS"))
							{
								HQ_MinValidLeadForNonSignificant = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_ONSET"))
							{
								HQ_TimeFrameStartShift = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("HQ_OFFSET"))
							{
								HQ_TimeFrameEndShift = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("FILTER_POWERLINE"))
							{
								FILTER_Powerline = int.Parse(text3);
							}
							else if (text2.ToUpper().Equals("SHORT_DATE_FORMAT"))
							{
								SHORT_DATE_FORMAT = text3;
							}
							else if (text2.ToUpper().Equals("FILES_DIRECTORY"))
							{
								CURRENT_DATA_DIR = text3;
							}
							else if (text2.ToUpper().Equals("LICENSE"))
							{
								LICENSE_ID = text3;
							}
							else if (text2.ToUpper().Equals("SETTING_PASSWORD"))
							{
								PWD = text3;
							}
							else if (text2.ToUpper().Equals("PASSWORD"))
							{
								PASSWORD = text3;
							}
							else if (text2.ToUpper().Equals("USERNAME"))
							{
								USERNAME = text3;
							}
							else if (text2.ToUpper().Equals("PROTOCOL"))
							{
								PROTOCOL_NAME = text3;
							}
						}
					}
					catch (Exception ex)
					{
						_log.Error(ex.Message + " - Failed to parse:" + text);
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
			return Encryption.Sha256(password) == PASSWORD;
		}

		public static bool MatchLogin(string username, string password)
		{
			if (USERNAME == username)
			{
				return Encryption.Sha256(password) == PASSWORD;
			}
			return false;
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
			PROTOCOL_NAME = "Bruce";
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
			SHORT_DATE_FORMAT = "dd/MM/yyyy";
			DEFAULT_DATA_DIR = "C:\\Temp";
			CURRENT_DATA_DIR = "C:\\Temp";
			LICENSE_ID = "NULL";
			PASSWORD = Encryption.Sha256("HyperQ");
			USERNAME = "BSP";
			PWD = "HyperQ";
		}
	}
}
