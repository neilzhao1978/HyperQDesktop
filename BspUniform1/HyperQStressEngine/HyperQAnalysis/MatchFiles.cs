namespace HyperQAnalysis
{
    using CommonUtils;
    using HyperQAnalysis.Settings;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.IO;

    public class MatchFiles
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(MatchFiles));
        private OrderedDictionary filesList = new OrderedDictionary();
        private Hashtable _unmatcedhRaw = new Hashtable();

        public MatchFiles(string path, bool bRemOldFile)
        {
            string str = Path.Combine(path, "Patients.csv");
            try
            {
                if (bRemOldFile)
                {
                    File.Delete(str);
                }
                this.filesList.Clear();
                this._unmatcedhRaw.Clear();
                Hashtable hashtable = new Hashtable();
                bool flag = false;
                if (File.Exists(str))
                {
                    using (StreamReader reader = File.OpenText(str))
                    {
                        string str2 = string.Empty;
                        while (((str2 = reader.ReadLine()) != null) && !flag)
                        {
                            try
                            {
                                if (str2.Length > 0)
                                {
                                    List<string> list = new List<string>();
                                    char[] separator = new char[] { ',' };
                                    list.AddRange(str2.Split(separator));
                                    if ((list.Count == 8) && list[5].EndsWith(".ful"))
                                    {
                                        list.Add(DeviceType.Schiller.ToString());
                                    }
                                    if (list.Count == 9)
                                    {
                                        string id = list[0];
                                        string str4 = list[4];
                                        string str5 = list[5];
                                        string date = list[3];
                                        if (File.Exists(str4) && (string.IsNullOrEmpty(str5) || File.Exists(str5)))
                                        {
                                            this.filesList.Add(str4, string.Join(",", list.ToArray()));
                                            this.GenerateKey(id, date);
                                            hashtable.Add(str5, str5);
                                        }
                                    }
                                }
                                else
                                {
                                    flag = true;
                                }
                                continue;
                            }
                            catch (Exception exception)
                            {
                                _log.Warn(exception);
                                continue;
                            }
                        }
                        reader.Close();
                        if (flag)
                        {
                            File.Delete(str);
                        }
                    }
                }
                foreach (FileInfo info in FileCommands.GetFilesInDir(path, "*" + StoreTests.ECG_FILE_EXT))
                {
                    if (!hashtable.ContainsKey(info.FullName))
                    {
                        this._unmatcedhRaw.Add(info.Name, info.FullName);
                    }
                }
                using (StreamWriter writer = new StreamWriter(str, true))
                {
                    foreach (FileInfo info2 in FileCommands.GetFilesInDir(path, "*" + StoreTests.META_FILE_EXT, StoreTests.VIS_FILE_EXT))
                    {
                        if (!this.filesList.Contains(info2.FullName))
                        {
                            TestFilesInfo patientData = this.GetPatientData(info2.FullName);
                            if (patientData != null)
                            {
                                string str7 = patientData.ToCsv();
                                this.filesList.Add(info2.FullName, str7);
                                writer.WriteLine(str7);
                            }
                        }
                    }
                    writer.Close();
                }
            }
            catch (Exception exception2)
            {
                _log.Error(exception2);
            }
        }

        private string GenerateKey(string id, string date)
        {
            return (id + "|" + date);
        }

        public OrderedDictionary GetAllPatients()
        {
            OrderedDictionary dictionary = new OrderedDictionary();
            foreach (string str in this.filesList.Keys)
            {
                if (this.IsValidRecord(this.filesList[str].ToString()))
                {
                    dictionary.Add(str, this.filesList[str]);
                }
            }
            return dictionary;
        }

        private TestFilesInfo GetPatientData(string patientFilename)
        {
            string format = BSPAppSettings.SHORT_DATE_FORMAT.Contains("/") ? BSPAppSettings.SHORT_DATE_FORMAT.Replace("/", "'/'") : BSPAppSettings.SHORT_DATE_FORMAT;
            string str2 = BSPAppSettings.SHORT_DATE_FORMAT;
            Path.GetExtension(patientFilename);
            AnalysisTestInfo testInfo = new AnalysisTestInfo();
            Persistence.DataObj.PatientInfo patientInfo = new Persistence.DataObj.PatientInfo();
            ClinicInfo clinicInfo = new ClinicInfo();
            TestMetaData data = new TestMetaData(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
            if (data.Parse(true))
            {
                FileInfo info4 = new FileInfo(patientFilename);
                string str3 = !string.IsNullOrEmpty(data.EcgDataFile) ? Path.Combine(info4.DirectoryName, data.EcgDataFile) : "";
                return new TestFilesInfo { 
                    Id = patientInfo.Id,
                    FirstName = patientInfo.FirstName,
                    LastName = patientInfo.LastName,
                    Date = testInfo.StartTime.ToString(format),
                    PatientFilename = patientFilename,
                    DataFilename = ((data.DeviceType == DeviceType.Biomedical) || (data.DeviceType == DeviceType.Edan)) ? patientFilename : str3,
                    DateFormat = str2,
                    TestType = testInfo.TestType,
                    DeviceType = data.DeviceType
                };
            }
            _log.Error("Error parsing the meta data file for file : " + patientFilename);
            return null;
        }

        private bool IsValidRecord(string record)
        {
            if (record.Length == 0)
            {
                return false;
            }
            char[] separator = new char[] { ',' };
            string[] strArray = record.Split(separator);
            if (strArray.Length < 3)
            {
                return false;
            }
            if (strArray[strArray.Length - 2] != "Stress")
            {
                return false;
            }
            return true;
        }

        public static void UpdatePatientECGFile(int lineIndex, string path, string ecgFilename)
        {
            string str = Path.Combine(path, "Patients.csv");
            string[] contents = File.ReadAllLines(str);
            char[] separator = new char[] { ',' };
            string[] strArray2 = contents[lineIndex].Split(separator);
            strArray2[5] = ecgFilename;
            contents[lineIndex] = string.Join(",", strArray2);
            File.WriteAllLines(str, contents);
        }

        public static void UpdatePatientECGFile(string path, string ecgFilename, string infoFilename)
        {
            string str = Path.Combine(path, "Patients.csv");
            string[] contents = File.ReadAllLines(str);
            for (int i = 0; i < contents.Length; i++)
            {
                char[] separator = new char[] { ',' };
                string[] strArray2 = contents[i].Split(separator);
                if (strArray2[4] == infoFilename)
                {
                    strArray2[5] = ecgFilename;
                    contents[i] = string.Join(",", strArray2);
                    File.WriteAllLines(str, contents);
                    return;
                }
            }
        }
    }
}

