namespace HyperQAnalysis.Settings
{
    using AlgorithmInterface;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.IO;
    using System.Text;
    using System.Text.RegularExpressions;

    public class BSPAppSettings
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(BSPAppSettings));
        public static string[] LEAD_NAMES = new string[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" };
        public static int NUM_LEADS = 12;
        public static int LONG_AVE_LEN = 0x177; //375
        public static float HQ_MinAbsReduction = 1f;
        public static int HQ_MinRelReduction = 50;
        public static int HQ_MaxQRSROI = 0x77;
        public static int HQ_MinOfSHRLeadsForSHRPatient = 3;
        public static int HQ_MinValidLeadForNonSignificant = 9;
        public static int HQ_TimeFrameStartShift = -100;
        public static int HQ_TimeFrameEndShift = 20;
        public static int FILTER_Powerline = 50;
        public static string SHORT_DATE_FORMAT = "dd/MM/yyyy";
        public static string DEFAULT_DATA_DIR = @"C:\Temp";
        private static string CURRENT_DATA_DIR = @"C:\Temp";
        private static string LICENSE_ID = "NULL";
        private static string PWD = "NULL";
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

        public static string GetCurrentFilesDirectory()
        {
            return CURRENT_DATA_DIR;
        }

        public static StressTestHistory GetCurrHistorySetting(int index)
        {
            return new StressTestHistory { 
                Index = index,
                AbsReduction = HQ_MinAbsReduction,
                RelReduction = HQ_MinRelReduction,
                MaxQRS = HQ_MaxQRSROI,
                MinPosLeads = HQ_MinOfSHRLeadsForSHRPatient,
                MinValidLeads = HQ_MinValidLeadForNonSignificant,
                OnSet = HQ_TimeFrameStartShift,
                OffSet = HQ_TimeFrameEndShift,
                PowerLineFilter = FILTER_Powerline
            };
        }

        public static StressTestHistory GetEmptyHistorySetting(int index, DateTime oldDT)
        {
            return new StressTestHistory { 
                Index = index,
                AbsReduction = -1f,
                RelReduction = -1,
                MaxQRS = -1,
                MinPosLeads = -1,
                MinValidLeads = -1,
                OnSet = -1,
                OffSet = -1,
                PowerLineFilter = -1,
                Created = oldDT
            };
        }

        public static string GetHelpFile()
        {
            return Path.Combine(GetRunDir(), "../Help/HyperQ Analyzer Help.chm");
        }

        public static string GetLicenseID()
        {
            return LICENSE_ID;
        }

        public static string GetPropFile()
        {
            return Path.Combine(GetRunDir(), "../config/bsp.properties");
        }

        public static string GetPwd()
        {
            return PWD;
        }

        public static string GetRunDir()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        private static void InitSettings()
        {
            StreamReader reader = null;
            try
            {
                string str;
                reader = new StreamReader(GetPropFile());
                while ((str = reader.ReadLine()) != null)
                {
                    try
                    {
                        char[] separator = new char[] { ' ', '\t' };
                        string[] strArray = str.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                        if (strArray.Length >= 2)
                        {
                            string str2 = strArray[0];
                            int index = str.IndexOf(strArray[1]);
                            string s = str.Substring(index).Trim();
                            if (str2.ToUpper().Equals("HQ_ABS_REDUCTION"))
                            {
                                HQ_MinAbsReduction = float.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_REL_REDUCTION"))
                            {
                                HQ_MinRelReduction = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_MAX_QRS"))
                            {
                                HQ_MaxQRSROI = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_MIN_POS_LEADS"))
                            {
                                HQ_MinOfSHRLeadsForSHRPatient = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_MIN_VALID_LEADS"))
                            {
                                HQ_MinValidLeadForNonSignificant = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_ONSET"))
                            {
                                HQ_TimeFrameStartShift = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("HQ_OFFSET"))
                            {
                                HQ_TimeFrameEndShift = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("FILTER_POWERLINE"))
                            {
                                FILTER_Powerline = int.Parse(s);
                            }
                            else if (str2.ToUpper().Equals("SHORT_DATE_FORMAT"))
                            {
                                SHORT_DATE_FORMAT = s;
                            }
                            else if (str2.ToUpper().Equals("FILES_DIRECTORY"))
                            {
                                CURRENT_DATA_DIR = s;
                            }
                            else if (str2.ToUpper().Equals("LICENSE"))
                            {
                                LICENSE_ID = s;
                            }
                            else if (str2.ToUpper().Equals("SETTING_PASSWORD"))
                            {
                                PWD = s;
                            }
                        }
                        continue;
                    }
                    catch (Exception exception)
                    {
                        _log.Error(exception.Message + " - Failed to parse:" + str);
                        continue;
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }

        public static void SetHistoryPropertyToEngine(StressTestHistory stressTestHistory)
        {
            HyperQEngineAdaptor hyperQEngineAdaptor = HyperQEngineAdaptor.GetInstance();
            SettingName2AlgorithmIdConverter converter1 = new SettingName2AlgorithmIdConverter();
            int idForName = converter1.GetIdForName("HQ_MinAbsReduction");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, stressTestHistory.AbsReduction);
            }
            idForName = converter1.GetIdForName("HQ_MinRelReduction");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.RelReduction);
            }
            idForName = converter1.GetIdForName("HQ_MaxQRSROI");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.MaxQRS);
            }
            idForName = converter1.GetIdForName("HQ_MinValidLeadForNonSignificant");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.MinValidLeads);
            }
            idForName = converter1.GetIdForName("HQ_MinOfSHRLeadsForSHRPatient");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.MinPosLeads);
            }
            idForName = converter1.GetIdForName("HQ_TimeFrameStartShift");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.OnSet);
            }
            idForName = converter1.GetIdForName("HQ_TimeFrameEndShift");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) stressTestHistory.OffSet);
            }
        }

        public static void SetPropertyToEngine()
        {
            HyperQEngineAdaptor hyperQEngineAdaptor = HyperQEngineAdaptor.GetInstance();
            SettingName2AlgorithmIdConverter converter1 = new SettingName2AlgorithmIdConverter();
            int idForName = converter1.GetIdForName("HQ_MinAbsReduction");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, HQ_MinAbsReduction);
            }
            idForName = converter1.GetIdForName("HQ_MinRelReduction");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_MinRelReduction);
            }
            idForName = converter1.GetIdForName("HQ_MaxQRSROI");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_MaxQRSROI);
            }
            idForName = converter1.GetIdForName("HQ_MinValidLeadForNonSignificant");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_MinValidLeadForNonSignificant);
            }
            idForName = converter1.GetIdForName("HQ_MinOfSHRLeadsForSHRPatient");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_MinOfSHRLeadsForSHRPatient);
            }
            idForName = converter1.GetIdForName("HQ_TimeFrameStartShift");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_TimeFrameStartShift);
            }
            idForName = converter1.GetIdForName("HQ_TimeFrameEndShift");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) HQ_TimeFrameEndShift);
            }
            idForName = converter1.GetIdForName("ECG_Powerline5060");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) FILTER_Powerline);
            }
            idForName = converter1.GetIdForName("HQ_AdjLowHRAlg");
            if (idForName != -1)
            {
                hyperQEngineAdaptor.SetParam(idForName, (float) 1f);
            }
        }

        public static bool UpdateSettingParam(string param, int type)
        {
            string str = null;
            switch (type)
            {
                case 0:
                    CURRENT_DATA_DIR = param;
                    str = "FILES_DIRECTORY";
                    break;

                case 1:
                    HQ_MinAbsReduction = float.Parse(param);
                    str = "HQ_ABS_REDUCTION";
                    break;

                case 2:
                    HQ_MinRelReduction = int.Parse(param);
                    str = "HQ_REL_REDUCTION";
                    break;

                case 3:
                    HQ_MinOfSHRLeadsForSHRPatient = int.Parse(param);
                    str = "HQ_MIN_POS_LEADS";
                    break;

                case 4:
                    HQ_MinValidLeadForNonSignificant = int.Parse(param);
                    str = "HQ_MIN_VALID_LEADS";
                    break;

                case 5:
                    HQ_TimeFrameStartShift = int.Parse(param);
                    str = "HQ_ONSET";
                    break;

                case 6:
                    HQ_TimeFrameEndShift = int.Parse(param);
                    str = "HQ_OFFSET";
                    break;

                case 7:
                    FILTER_Powerline = int.Parse(param);
                    str = "FILTER_POWERLINE";
                    break;

                case 8:
                    HQ_MaxQRSROI = int.Parse(param);
                    str = "HQ_MAX_QRS";
                    break;

                case 9:
                    SHORT_DATE_FORMAT = param;
                    str = "SHORT_DATE_FORMAT";
                    break;

                case 10:
                    LICENSE_ID = param;
                    str = "LICENSE";
                    break;
            }
            bool flag = true;
            try
            {
                FileStream stream = new FileStream(GetPropFile(), FileMode.Open, FileAccess.Read);
                StreamReader reader = new StreamReader(stream);
                StringBuilder builder = new StringBuilder();
                string input = reader.ReadToEnd();
                if (input.Contains(str))
                {
                    foreach (string str3 in Regex.Split(input, "\r\n|\r|\n"))
                    {
                        if (str3.Contains(str))
                        {
                            builder.AppendLine(str + " " + param);
                        }
                        else
                        {
                            builder.AppendLine(str3);
                        }
                    }
                }
                else
                {
                    char[] chArray1 = new char[] { '\r', '\n' };
                    builder.AppendLine(input.TrimEnd(chArray1));
                    builder.Append(str + " " + param);
                }
                reader.Close();
                stream.Close();
                StreamWriter writer = new StreamWriter(new FileStream(GetPropFile(), FileMode.Truncate, FileAccess.Write));
                char[] trimChars = new char[] { '\n' };
                writer.Write(builder.ToString().Trim(trimChars));
                writer.Close();
                stream.Close();
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                flag = false;
            }
            return flag;
        }

        public static void UpdateSettings()
        {
            InitSettings();
            SetPropertyToEngine();
        }

        public class Defaults
        {
            public const int NUM_LEADS = 12;
            public const int HQ_MaxQRSROI = 0x77;
            public const float HQ_MinAbsReduction = 1f;
            public const int HQ_MinRelReduction = 50;
            public const int HQ_MinOfSHRLeadsForSHRPatient = 3;
            public const int HQ_MinValidLeadForNonSignificant = 9;
            public const int HQ_TimeFrameStartShift = -100;
            public const int HQ_TimeFrameEndShift = 20;
            public const int FILTER_Powerline = 50;
            public const string SHORT_DATE_FORMAT = "dd/MM/yyyy";
        }
    }
}

