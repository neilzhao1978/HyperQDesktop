namespace HyperQAnalysis.TestMetaDataParsers
{
    using CommonUtils;
    using HyperQAnalysis;
    using HyperQAnalysis.Settings;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Xml;

     class SchillerMetaDataParser : TestMetaDataParser
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(SchillerMetaDataParser));
        private static readonly string PATIENT_DATA = "PATDATA";
        private static readonly string ID = "ID";
        private static readonly string LAST_NAME = "LASTNAME";
        private static readonly string FIRST_NAME = "FIRSTNAME";
        private static readonly string BIRTH_DATE = "BIRTHDATE";
        private static readonly string GENDER = "GENDER";
        private static readonly string FEMALE = "FEMALE";
        private static readonly string VALUE = "VALUE";
        private static readonly string NAME = "NAME";
        private static readonly string WEIGHT = "WEIGHT";
        private static readonly string HEIGHT = "HEIGHT";
        private static readonly string UNIT = "UNIT";
        private static readonly string EXAM_DESCRIPTION = "EXAMDESCRIPT";
        private static readonly string DATE = "DATE";
        private static readonly string TIME = "TIME";
        private static readonly string EVENT_DATA = "EVENTDATA";
        private static readonly string EVENT = "EVENT";
        private static readonly string OFFSET = "OFFSET";
        private static readonly string ANNOTATION_GLOBAL = "ANNOTATION_GLOBAL";
        private static readonly string STRESS = "STRESS";
        private static readonly string RECOVERY = "RECOVERY";
        private static readonly string REASON = "REASON";
        private static readonly string STEP = "STEP";
        private static readonly string AQUIRING_INSTITUTE = "AQUIRING_INSTITUTE";
        private static readonly string ANALYZING_USER = "ANALYZING_USER";
        private static readonly string EXECPROT = "EXECPROT";
        private static readonly string LOCATION = "LOCATION";
        private static readonly string STEPTYPE = "STEPTYPE";
        private static readonly string STARTDATETIME = "STARTDATETIME";
        private static readonly string IDU = "IDU";
        private static readonly string WAVEDATA = "WAVEDATA";
        private static readonly string EXTERNAL_REFERENCE = "EXTERNALREFERENCES";
        private static readonly int REST_TIME = 150;

        public SchillerMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref Persistence.DataObj.PatientInfo patientInfo, ref ClinicInfo clinicInfo) : base(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo)
        {
            base.Type = DeviceType.Schiller;
            testInfo.TestDevice = base.Type.ToString();
        }

        private static float GetHeight(string val, string unit)
        {
            float num2;
            float num = 0f;
            if (float.TryParse(val, out num2))
            {
                if (unit.ToUpper().Equals("CM"))
                {
                    return num2;
                }
                num = (float) (((double) (num2 * 100f)) / 3.28084);
                Localization.HEIGHT_UNIT_CM = false;
            }
            return num;
        }

        private static float GetWeight(string val, string unit)
        {
            float num2;
            float num = 0f;
            if (float.TryParse(val, out num2))
            {
                if (unit.ToUpper().Equals("KG"))
                {
                    return num2;
                }
                num = num2 / 2.204623f;
                Localization.WEIGHT_UNIT_KG = false;
            }
            return num;
        }

        public override bool Parse(bool isSavedTest)
        {
            base._textReader = new XmlTextReader(base.MetaDataFilename);
            base._textReader.WhitespaceHandling = ((WhitespaceHandling) WhitespaceHandling.None);
            bool flag = true;
            try
            {
                base._textReader.Read();
                while (base._textReader.Read() && !base._textReader.EOF)
                {
                    base._textReader.MoveToElement();
                    if (base._textReader.Name.ToUpper().Equals(PATIENT_DATA))
                    {
                        this.ParsePatientInfo();
                    }
                    XmlNodeType type = base._textReader.NodeType;
                    if (base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        this.ParseTestInfo();
                    }
                    type = base._textReader.NodeType;
                    if (base._textReader.Name.ToUpper().Equals(EVENT_DATA) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        if (isSavedTest)
                        {
                            this.ParseFulFileName();
                        }
                        else
                        {
                            this.ParseTestData();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
                flag = false;
            }
            finally
            {
                if (base._textReader != null)
                {
                    base._textReader.Close();
                }
            }
            return flag;
        }

        private static DateTime ParseDateTime(string date, string time)
        {
            DateTime minValue = DateTime.MinValue;
            bool flag = false;
            bool flag2 = false;
            if (date != string.Empty)
            {
                CultureInfo provider = new CultureInfo("en-ZA");
                DateTime result = new DateTime();
                if (DateTime.TryParseExact(date, "yyyyMMdd", provider, DateTimeStyles.None, out result))
                {
                    minValue = result;
                }
                else
                {
                    _log.Error("Problem in date format, cannot convert to date");
                }
            }
            if (time != string.Empty)
            {
                int num;
                int num2;
                int num3;
                flag = int.TryParse(time.Substring(2, 2), out num2);
                flag2 = int.TryParse(time.Substring(4, 2), out num3);
                if ((int.TryParse(time.Substring(0, 2), out num) & flag) & flag2)
                {
                    return minValue.AddHours((double) num).AddMinutes((double) num2).AddSeconds((double) num3);
                }
                _log.Error("Problem in time format, cannot convert to time");
            }
            return minValue;
        }

        private void ParseFulFileName()
        {
            XmlNodeType type = base._textReader.NodeType;
            while (!base._textReader.EOF && (!base._textReader.Name.ToUpper().Equals(EVENT_DATA) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))))
            {
                while (!base._textReader.Name.ToUpper().Equals(EXTERNAL_REFERENCE))
                {
                    if (base._textReader.EOF)
                    {
                        break;
                    }
                    base._textReader.Read();
                }
                base._textReader.Read();
                if (!base._textReader.Name.ToUpper().Equals(WAVEDATA) || base._textReader.EOF)
                {
                    break;
                }
            }
            if (!base._textReader.EOF)
            {
                base.EcgDataFile = base._textReader.Value;
            }
        }

        private void ParsePatientInfo()
        {
            XmlNodeType type = base._textReader.NodeType;
            while ((((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) || !base._textReader.Name.ToUpper().Equals(PATIENT_DATA)) && (!base._textReader.Name.ToUpper().Equals(PATIENT_DATA) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && !base._textReader.EOF)
            {
                base._textReader.Read();
                type = base._textReader.NodeType;
                if (type == ((XmlNodeType) ((int) XmlNodeType.Element)))
                {
                    if (base._textReader.Name.ToUpper().Equals(ID))
                    {
                        base._textReader.Read();
                        base._patientInfo.Id = base._textReader.Value;
                    }
                    if (base._textReader.Name.ToUpper().Equals(LAST_NAME))
                    {
                        base._textReader.Read();
                        base._patientInfo.LastName = base._textReader.Value;
                    }
                    if (base._textReader.Name.ToUpper().Equals(FIRST_NAME))
                    {
                        base._textReader.Read();
                        base._patientInfo.FirstName = base._textReader.Value;
                    }
                    if (base._textReader.Name.ToUpper().Equals(BIRTH_DATE))
                    {
                        base._textReader.Read();
                        string str = string.Empty;
                        DateTime time = ParseDateTime(base._textReader.Value, str);
                        if (time != DateTime.MinValue)
                        {
                            base._patientInfo.BirthDate = time;
                        }
                    }
                    if (base._textReader.Name.ToUpper().Equals(GENDER))
                    {
                        base._textReader.Read();
                        if (base._textReader.Value.Equals(FEMALE))
                        {
                            base._patientInfo.IsMale = false;
                        }
                        else
                        {
                            base._patientInfo.IsMale = true;
                        }
                    }
                    if (base._textReader.Name.ToUpper().Equals(WEIGHT))
                    {
                        base._textReader.Read();
                        while (!base._textReader.Name.ToUpper().Equals(WEIGHT) && !base._textReader.Name.ToUpper().Equals(VALUE))
                        {
                            base._textReader.Read();
                        }
                        if (base._textReader.Name.ToUpper().Equals(VALUE))
                        {
                            base._textReader.Read();
                            string val = base._textReader.Value;
                            string unit = string.Empty;
                            while (!base._textReader.Name.ToUpper().Equals(WEIGHT) && !base._textReader.Name.ToUpper().Equals(UNIT))
                            {
                                base._textReader.Read();
                            }
                            if (base._textReader.Name.ToUpper().Equals(UNIT))
                            {
                                base._textReader.Read();
                                unit = base._textReader.Value;
                            }
                            base._patientInfo.Weight = GetWeight(val, unit);
                        }
                    }
                    if (base._textReader.Name.ToUpper().Equals(HEIGHT))
                    {
                        base._textReader.Read();
                        while (!base._textReader.Name.ToUpper().Equals(HEIGHT) && !base._textReader.Name.ToUpper().Equals(VALUE))
                        {
                            base._textReader.Read();
                        }
                        if (base._textReader.Name.ToUpper().Equals(VALUE))
                        {
                            base._textReader.Read();
                            string val = base._textReader.Value;
                            string unit = string.Empty;
                            while (!base._textReader.Name.ToUpper().Equals(HEIGHT) && !base._textReader.Name.ToUpper().Equals(UNIT))
                            {
                                base._textReader.Read();
                            }
                            if (base._textReader.Name.ToUpper().Equals(UNIT))
                            {
                                base._textReader.Read();
                                unit = base._textReader.Value;
                            }
                            base._patientInfo.Height = GetHeight(val, unit);
                        }
                        else
                        {
                            _log.Error("problem in patient height format, cannot convert to float");
                        }
                    }
                }
            }
        }

        private void ParseTestData()
        {
            List<EventData> list = new List<EventData>();
            XmlNodeType type = base._textReader.NodeType;
            while (!base._textReader.EOF && (!base._textReader.Name.ToUpper().Equals(EVENT_DATA) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))))
            {
                EventData item = new EventData();
                bool flag3 = true;
                while (!base._textReader.Name.ToUpper().Equals(EVENT) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                    if (base._textReader.Name.ToUpper().Equals(EVENT_DATA) && (type == ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        flag3 = false;
                        break;
                    }
                }
                if (flag3)
                {
                    while (!base._textReader.Name.ToUpper().Equals(EVENT) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(OFFSET))
                        {
                            int num;
                            base._textReader.Read();
                            if (int.TryParse(base._textReader.Value, out num))
                            {
                                num /= 0x3e8;
                            }
                            item._offset = num;
                        }
                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(REASON))
                        {
                            base._textReader.Read();
                            item._reason = base._textReader.Value;
                        }
                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(STEP))
                        {
                            int num2;
                            base._textReader.Read();
                            if (int.TryParse(base._textReader.Value, out num2))
                            {
                                item._step = num2;
                            }
                        }
                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(WAVEDATA))
                        {
                            while ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) || !base._textReader.Name.ToUpper().Equals(WAVEDATA))
                            {
                                base._textReader.Read();
                                type = base._textReader.NodeType;
                                if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(EXTERNAL_REFERENCE))
                                {
                                    base._textReader.Read();
                                    type = base._textReader.NodeType;
                                    if ((base._textReader.Value != null) && (base._textReader.Value.Length > 0))
                                    {
                                        base.EcgDataFile = base._textReader.Value;
                                    }
                                }
                            }
                        }
                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(ANNOTATION_GLOBAL))
                        {
                            while ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) || !base._textReader.Name.ToUpper().Equals(ANNOTATION_GLOBAL))
                            {
                                base._textReader.Read();
                                type = base._textReader.NodeType;
                                if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(NAME))
                                {
                                    base._textReader.Read();
                                    if (base._textReader.Value.ToUpper().Equals(EXECPROT))
                                    {
                                        while (((type == ((XmlNodeType) ((int) XmlNodeType.EndElement))) || !base._textReader.Name.ToUpper().Equals(VALUE)) && !base._textReader.EOF)
                                        {
                                            base._textReader.Read();
                                            type = base._textReader.NodeType;
                                        }
                                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(VALUE))
                                        {
                                            base._textReader.Read();
                                            base._testInfo.Protocol = base._textReader.Value;
                                        }
                                    }
                                    else if (base._textReader.Value.ToUpper().Equals(STEPTYPE))
                                    {
                                        while (((type == ((XmlNodeType) ((int) XmlNodeType.EndElement))) || !base._textReader.Name.ToUpper().Equals(VALUE)) && !base._textReader.EOF)
                                        {
                                            base._textReader.Read();
                                            type = base._textReader.NodeType;
                                        }
                                        if ((type != ((XmlNodeType) ((int) XmlNodeType.EndElement))) && base._textReader.Name.ToUpper().Equals(VALUE))
                                        {
                                            base._textReader.Read();
                                            item._stepType = base._textReader.Value;
                                        }
                                    }
                                }
                            }
                        }
                        if (base._textReader.Name.ToUpper().Equals(EVENT_DATA) && (type == ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                        {
                            break;
                        }
                        base._textReader.Read();
                        type = base._textReader.NodeType;
                    }
                    list.Add(item);
                }
            }
            bool flag = false;
            bool flag2 = false;
            for (int i = 0; i < list.Count; i++)
            {
                EventData data2 = list[i];
                if (!flag && data2._stepType.ToUpper().Equals(STRESS))
                {
                    base._testInfo.StartStress = data2._offset;
                    flag = true;
                }
                if (!flag2 && data2._stepType.ToUpper().Equals(RECOVERY))
                {
                    base._testInfo.StartRecovery = data2._offset;
                    flag2 = true;
                }
            }
            base.StartTimeInFile = base._testInfo.StartStress - REST_TIME;
            base.StartTimeInFile = Math.Max(0, base.StartTimeInFile);
            base._testInfo.StartTime = base._testInfo.StartTime.AddSeconds((double) base.StartTimeInFile);
            base._testInfo.EndTime = base._testInfo.StartTime.AddSeconds((double) (Enumerable.Last<EventData>(list)._offset - base.StartTimeInFile));
            base._testInfo.StartStress -= base.StartTimeInFile;
            base._testInfo.StartRecovery -= base.StartTimeInFile;
        }

        private void ParseTestInfo()
        {
            string date = string.Empty;
            string str2 = string.Empty;
            base._testInfo.TestType = "Rest";
            base._textReader.Read();
            XmlNodeType type = base._textReader.NodeType;
            while ((!base._textReader.Name.ToUpper().Equals(DATE) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && ((!base._textReader.Name.ToUpper().Equals(STARTDATETIME) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) || base._textReader.EOF))
            {
                base._textReader.Read();
            }
            if (base._textReader.Name.ToUpper().Equals(DATE) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
            {
                base._textReader.Read();
                date = base._textReader.Value;
                base._textReader.Read();
                type = base._textReader.NodeType;
                while (((!base._textReader.Name.ToUpper().Equals(TIME) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(STARTDATETIME) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && ((!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && !base._textReader.EOF))
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                }
                if (base._textReader.Name.ToUpper().Equals(TIME) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                    str2 = base._textReader.Value;
                }
                DateTime time = ParseDateTime(date, str2);
                if (time != DateTime.MinValue)
                {
                    base._testInfo.Created = time;
                    base._testInfo.StartTime = time;
                }
            }
            while (((!base._textReader.Name.ToUpper().Equals(LOCATION) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.EOF && (!base._textReader.Name.ToUpper().Equals(IDU) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))))) && (!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))))
            {
                base._textReader.Read();
                if (base._textReader.Value == "EXERCISE_ECG")
                {
                    base._testInfo.TestType = "Stress";
                }
                type = base._textReader.NodeType;
            }
            if (base._textReader.Name.ToUpper().Equals(LOCATION) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
            {
                while (((!base._textReader.Name.ToUpper().Equals(ID) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(LOCATION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && ((!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && !base._textReader.EOF))
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                }
                if (base._textReader.Name.ToUpper().Equals(ID) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                    base._clinicInfo.Address = base._textReader.Value;
                }
            }
            while (((!base._textReader.Name.ToUpper().Equals(IDU) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && !base._textReader.EOF)
            {
                base._textReader.Read();
                type = base._textReader.NodeType;
            }
            if (base._textReader.Name.ToUpper().Equals(IDU) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
            {
                while (((!base._textReader.Name.ToUpper().Equals(IDU) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && !base._textReader.EOF)
                {
                    base._textReader.Read();
                    type = base._textReader.NodeType;
                    if (base._textReader.Name.ToUpper().Equals(AQUIRING_INSTITUTE) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        while (((!base._textReader.Name.ToUpper().Equals(ID) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(IDU) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && ((!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && !base._textReader.EOF))
                        {
                            base._textReader.Read();
                            type = base._textReader.NodeType;
                        }
                        if (base._textReader.Name.ToUpper().Equals(ID) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                        {
                            base._textReader.Read();
                            type = base._textReader.NodeType;
                            base._clinicInfo.Name = base._textReader.Value;
                        }
                    }
                    if (base._textReader.Name.ToUpper().Equals(ANALYZING_USER) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                    {
                        base._textReader.Read();
                        while (((!base._textReader.Name.ToUpper().Equals(ID) || (type == ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && (!base._textReader.Name.ToUpper().Equals(IDU) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))) && ((!base._textReader.Name.ToUpper().Equals(EXAM_DESCRIPTION) || (type != ((XmlNodeType) ((int) XmlNodeType.EndElement)))) && !base._textReader.EOF))
                        {
                            base._textReader.Read();
                            type = base._textReader.NodeType;
                        }
                        if (base._textReader.Name.ToUpper().Equals(ID) && (type != ((XmlNodeType) ((int) XmlNodeType.EndElement))))
                        {
                            base._textReader.Read();
                            type = base._textReader.NodeType;
                            base._clinicInfo.PhysicianFirstName = base._textReader.Value;
                        }
                    }
                }
            }
        }
    }
}

