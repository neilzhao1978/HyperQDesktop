namespace HyperQAnalysis
{
    using CommonUtils;
    using log4net;
    using PdfSharp.Drawing.BarCodes;
    using Persistence;
    using Persistence.DataObj;
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Configuration;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;

     class StoreTests
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(StoreTests));
        public static string FILE_SUFFIX = "_bsp";
        public static string ECG_FILE_EXT = ".FUL";
        public static string META_FILE_EXT = ".xml";
        public static string VIS_FILE_EXT = "_vis.xml";
        private static string TEST_TAG = "HyperQTest";

        public static string GetFileName(string file)
        {
            if (file.EndsWith("_bsp"))
            {
                return Path.GetFileName(file);
            }
            return (Path.GetFileNameWithoutExtension(file) + FILE_SUFFIX);
        }

        public static string GetFulFile(string xmlFile)
        {
            string[] strArray = Regex.Split(File.ReadAllText(xmlFile), ".ful<");
            if (strArray.Length != 0)
            {
                char[] separator = new char[] { '>' };
                string[] strArray2 = strArray[0].Split(separator);
                char[] chArray2 = new char[] { '\\' };
                string[] strArray3 = xmlFile.Split(chArray2);
                return xmlFile.Replace(strArray3[strArray3.Length - 1], strArray2[strArray2.Length - 1] + ".ful");
            }
            return "";
        }

        public static bool Load(string filename, out AnalysisTestInfo testInfo, out Persistence.DataObj.PatientInfo patientInfo, out ClinicInfo clinicInfo, out HQTrend hqTrend, out HRTrend hrTrend, out LongAveECGData longAveECGData, out List<StressTestHistory> stressTestHistorys, out ExerciseEcg exerciseEcg, out List<LeadResult> leadResults)
        {
            bool flag = true;
            testInfo = null;
            hqTrend = null;
            hrTrend = null;
            patientInfo = null;
            clinicInfo = null;
            longAveECGData = null;
            exerciseEcg = null;
            stressTestHistorys = new List<StressTestHistory>();
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.ConformanceLevel = ConformanceLevel.Fragment;
            XmlLayer instance = XmlLayer.GetInstance();
            leadResults = new List<LeadResult>();
            try
            {
                using (XmlReader reader = XmlReader.Create(filename, settings))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType!= XmlNodeType.Element)
                        {
                            continue;
                        }
                        string str = reader.Name;
                        while ((reader.Read() && (reader.NodeType != XmlNodeType.EndElement)) && !reader.Name.Equals(str))
                        {
                            BaseDataObject obj2;
                            if ((reader.NodeType == XmlNodeType.Element) && instance.ReadObject(reader, out obj2))
                            {
                                if (obj2 is AnalysisTestInfo)
                                {
                                    testInfo = (AnalysisTestInfo) obj2;
                                }
                                else
                                {
                                    if (obj2 is Persistence.DataObj.PatientInfo)
                                    {
                                        patientInfo = (Persistence.DataObj.PatientInfo) obj2;
                                        continue;
                                    }
                                    if (obj2 is ClinicInfo)
                                    {
                                        clinicInfo = (ClinicInfo) obj2;
                                        continue;
                                    }
                                    if (obj2 is HQTrend)
                                    {
                                        hqTrend = (HQTrend) obj2;
                                        continue;
                                    }
                                    if (obj2 is HRTrend)
                                    {
                                        hrTrend = (HRTrend) obj2;
                                        continue;
                                    }
                                    if (obj2 is LongAveECGData)
                                    {
                                        longAveECGData = (LongAveECGData) obj2;
                                        continue;
                                    }
                                    if (obj2 is StressTestHistory)
                                    {
                                        stressTestHistorys.Add((StressTestHistory) obj2);
                                        continue;
                                    }
                                    if (obj2 is ExerciseEcg)
                                    {
                                        exerciseEcg = (ExerciseEcg) obj2;
                                        continue;
                                    }
                                    if (obj2 is LeadResult)
                                    {
                                        leadResults.Add((LeadResult) obj2);
                                    }
                                }
                            }
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception exception)
            {
                _log.Error("Error in importing file " + filename, exception);
                flag = false;
            }
            return flag;
        }



        public static bool Save(ref AnalysisTestInfo testInfo, ref Persistence.DataObj.PatientInfo patientInfo, ref ClinicInfo clinicInfo, ref HQTrend hqTrend, ref HRTrend hrTrend, string patientMetaFile, List<StressTestHistory> stressTestHistorys, LongAveECGData longAveECGData, ExerciseEcg exerciseECG, List<LeadResult> leadResults, out string bspFile)
        {
            bool flag = true;
            bspFile = string.Empty;
            try
            {
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent=(true);
                settings.OmitXmlDeclaration=(true);
                settings.NewLineOnAttributes=(true);
                settings.Encoding=(Encoding.UTF8);
                settings.ConformanceLevel= ConformanceLevel.Fragment;
                if ((patientInfo == null) || (patientInfo.Id == null))
                {
                    return flag;
                }
                string directoryName = Path.GetDirectoryName(patientMetaFile);
                bspFile = Path.Combine(directoryName, GetFileName(patientMetaFile));
                using (XmlWriter writer = XmlWriter.Create(bspFile, settings))
                {
                    writer.WriteStartElement(TEST_TAG);
                    writer.WriteStartElement(typeof(AnalysisTestInfo).Name + "s");
                    testInfo.Export(writer);
                    writer.WriteEndElement();
                    writer.WriteStartElement(typeof(Persistence.DataObj.PatientInfo).Name + "s");
                    patientInfo.Export(writer);
                    writer.WriteEndElement();
                    writer.WriteStartElement(typeof(ClinicInfo).Name + "s");
                    clinicInfo.Export(writer);
                    writer.WriteEndElement();
                    writer.WriteStartElement(typeof(HQTrend).Name + "s");
                    hqTrend.Export(writer);
                    writer.WriteEndElement();
                    writer.WriteStartElement(typeof(HRTrend).Name + "s");
                    hrTrend.Export(writer);
                    writer.WriteEndElement();
                    if (longAveECGData != null)
                    {
                        writer.WriteStartElement(typeof(LongAveECGData).Name + "s");
                        longAveECGData.Export(writer);
                        writer.WriteEndElement();
                    }
                    for (int i = 0; i < stressTestHistorys.Count; i++)
                    {
                        writer.WriteStartElement(typeof(StressTestHistory).Name + "s");
                        stressTestHistorys[i].Export(writer);
                        writer.WriteEndElement();
                    }
                    writer.WriteStartElement(typeof(LeadResult).Name + "s");
                    for (int j = 0; j < leadResults.Count; j++)
                    {
                        leadResults[j].Export(writer);
                    }
                    writer.WriteEndElement();
                    if (exerciseECG != null)
                    {
                        writer.WriteStartElement(typeof(ExerciseEcg).Name + "s");
                        exerciseECG.Export(writer);
                        writer.WriteEndElement();
                    }
                    writer.Close();
                }
            }
            catch (Exception exception)
            {
                _log.Error("Error in exporting tests", exception);
                flag = false;
            }
            return flag;
        }

        public static OrderedDictionary SavedTestsList(string path)
        {
            return new MatchFiles(path, false).GetAllPatients();
        }
    }
}

