using System;
using System.Linq;
using System.Text;
using Helper;
using System.Collections;
using System.Xml;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Configuration;

namespace BspUniform1
{
    public sealed class FileExtractor
    {
        public const string REST_SUFFIX = "_rest";
        public const string EXERCISE_SUFFIX = "_exe";
        public const string RECOVER_SUFFIX = "_rec";

        private const string XML_NAME_SPACE_URI = "urn:hl7-org:v3";
        private const string NAME_SPACE_PREFIX = "d";
        private const string EXERCISE_RANG_PATH = "/AnnotatedECG/effectiveTime";
        private const string EXERCISE_ECG_DIGITS_PATH = "/AnnotatedECG/component/series/component/sequenceSet/component/sequence/value/digits";
        private const string PATIENT_NAME_PATH = "/AnnotatedECG/componentOf/timepointEvent/componentOf/subjectAssignment/subject/trialSubject/subjectDemographicPerson/name";

        private const string EDAN_ID_PATH = "/AnnotatedECG/component/series/author/seriesAuthor/manufacturerOrganization/id";

        private const int THRESHOLD_OF_EXERCISE_FILE_SIZE = 30 * 1024 * 1024;
        private const int SAMPLE_RATE = 1000;
        private const int SAMPLE_NUM_OF_THREE_MIN = 3 * 60 * 1000;
        private static Hashtable ht = new Hashtable();

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(FileExtractor));

        private Tuple<int, int> excerciseRangeTuple;

        private XmlNamespaceManager nsmgr;

        private FileExtractor() { }
        
        private System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        
        private static readonly FileExtractor singleInstance = new FileExtractor();

        public static FileExtractor Instance
        {
            get
            {
                return singleInstance;
            }
        }

        public void openFile(string targetFile)
        {
            XmlHelper.GetInstance.open(targetFile);
            nsmgr = new XmlNamespaceManager(XmlHelper.GetInstance.XmlDoc.NameTable);
            nsmgr.AddNamespace(NAME_SPACE_PREFIX, XML_NAME_SPACE_URI);
        }

        public bool isEdanFile()
        {
            string xPathOfExerciseWithNamespace = addNamespageIntoPath(NAME_SPACE_PREFIX, EDAN_ID_PATH);
            XmlNode xmlNode = XmlHelper.GetInstance.GetXmlNode(xPathOfExerciseWithNamespace, nsmgr);
            if (xmlNode == null)
            {
                return false;
            }
            XmlAttribute xmlAttribute = xmlNode.Attributes["root"];
            return xmlAttribute.InnerText.Contains("1.3.6.1.4.1.34556");
        }

        public Tuple<int,int> getExerciseRange()
        {
            string xPathOfExerciseWithNamespace = addNamespageIntoPath(NAME_SPACE_PREFIX, EXERCISE_RANG_PATH);
            XmlNode xmlNode = XmlHelper.GetInstance.GetXmlNode(xPathOfExerciseWithNamespace, nsmgr);

            XmlAttribute xmlAttribute = xmlNode.LastChild.Attributes["value"];
           //  XmlAttribute xmlAttribute = xmlNode.Attributes["value"];
            
            string innerText = xmlAttribute.InnerText;
            string[] exerciserange = innerText.Split(' ');
            string exerciseBgn = exerciserange[0].Trim();
            string exerciseEnd = exerciserange[1].Trim();
            
            excerciseRangeTuple = new Tuple<int, int>(Int32.Parse(exerciseBgn), Int32.Parse(exerciseEnd));
            return excerciseRangeTuple;
        }

        public string duplicateXmlFile(string sourceXmlFile, string suffix)
        {
            FileInfo sourceFileInfo = new FileInfo(sourceXmlFile);
            if (!sourceFileInfo.Exists)
            {
                throw new Exception("Source file doesn't exist.");
            }
            string md5 = GetMD5HashFromFile(sourceXmlFile);

            string path = sourceFileInfo.DirectoryName + "/" + md5 + "/";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string destinationFileName = path + sourceFileInfo.Name.Replace(".", suffix+".");

            sourceFileInfo.CopyTo(destinationFileName, true);
            _log.Info("Copied " + sourceXmlFile + " to " + destinationFileName + " for the " + suffix + " part");
            return destinationFileName;
        }

        public static string GetMD5HashFromFile(string fileName)
        {
            try
            {
                FileStream file = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
                byte[] retVal = md5.ComputeHash(file);
                file.Close();

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < retVal.Length; i++)
                {
                    sb.Append(retVal[i].ToString("x2"));
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("GetMD5HashFromFile() fail,error:" + ex.Message);
            }
        }

        private void parseInputFile()
        {
            // Helper.XmlHelper.GetXmlAttribute()
        }

        public void separate(string sourceFile)
        {

        }
        public string getRestPeriodFile(string targetFile)
        {
            return null; 
        }

        public string clearRedundantInfo(string sourceXmlFile, string suffix)
        {
            FileInfo sourceFileInfo = new FileInfo(sourceXmlFile);
            if (!sourceFileInfo.Exists)
            {
                throw new Exception("File doesn't exists " + sourceXmlFile + " Make sure it was generated successfully.");
            }

            bool restFileAlreadyGenerated = sourceFileInfo.Length <= THRESHOLD_OF_EXERCISE_FILE_SIZE;
            if (restFileAlreadyGenerated)
            {
                return sourceXmlFile;
            }

            int exerciseBgn = excerciseRangeTuple.Item1 * SAMPLE_RATE;
            int exerciseEnd = excerciseRangeTuple.Item2 * SAMPLE_RATE;
            _log.Info("Cutting " + sourceXmlFile + " down to its " + suffix + " part (exercise " + excerciseRangeTuple.Item1 + "-" + excerciseRangeTuple.Item2 + " s)");

            if(FileExtractor.REST_SUFFIX.Equals(suffix))
            {
                extraNeedEcgData(sourceXmlFile, 0, exerciseBgn);
            } 
            else if (FileExtractor.EXERCISE_SUFFIX.Equals(suffix))
            {
                extraNeedEcgData(sourceXmlFile, exerciseEnd - MainForm.EXE_RANGE*1000, exerciseEnd);
            } 
            else if (FileExtractor.RECOVER_SUFFIX.Equals(suffix))
            {
                extraNeedEcgData(sourceXmlFile, exerciseEnd, int.MaxValue);
            }

            return sourceXmlFile;
        }

        private string extraNeedEcgData(string ecgFile, int bgnPlace, int endPlace)
        {
            XmlHelper.GetInstance.open(ecgFile);
            string xPathOfEcgDataWithNamespace = addNamespageIntoPath(NAME_SPACE_PREFIX, EXERCISE_ECG_DIGITS_PATH);
            XmlNodeList xmlNodes = XmlHelper.GetInstance.GetXmlNodeList(xPathOfEcgDataWithNamespace, nsmgr);

            foreach (XmlNode item in xmlNodes)
            {
                string[] orgValues = item.InnerText.Split(' ');
                string[] useful = orgValues.Skip((int)bgnPlace).Take(endPlace- bgnPlace).ToArray();
                item.InnerText = string.Join(" ", useful);
            }

            XmlHelper.GetInstance.XmlDoc.Save(ecgFile);

            return ecgFile;
        }

        public string addPatientNameWithSuffix(string sourceXmlFile, string suffix)
        {
            XmlHelper.GetInstance.open(sourceXmlFile);
            string xPathOfPatientNameWithNamespace = addNamespageIntoPath(NAME_SPACE_PREFIX, PATIENT_NAME_PATH);
            XmlNode xmlNode = XmlHelper.GetInstance.GetXmlNode(xPathOfPatientNameWithNamespace, nsmgr);
            xmlNode.InnerText += suffix;

            XmlHelper.GetInstance.XmlDoc.Save(sourceXmlFile);
            return "";
        }

        private static string addNamespageIntoPath(string nspace, string path) 
        {
            if (nspace.Length == 0) return path;
            return path.Replace("/", "/" + nspace + ":");
        }
        public void batchPartialAnalyze(string suffix, Boolean overwrite, Boolean quiet = false)
        {
            // get current data path
            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }
            string dataPath = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);

            // get all xml files
            DirectoryInfo dir = new DirectoryInfo(dataPath);
            FileInfo[] files = dir.GetFiles("*.xml");
            if (files.Length == 0)
            {
                MessageBox.Show("没有找到xml文件。");
                return;
            }

            List<FileInfo> largeFiles = new List<FileInfo>();
            _log.Info("Batch split/analysis of the " + suffix + " part: " + files.Length + " xml file(s) in " + dataPath + ", overwrite=" + overwrite);

            foreach (FileInfo file in files)
            {
                try
                {
                    if (Util.Instance.GetFileType(file.FullName) == ECG_TYPE.STRESS)
                    {
                        bool alreadyDone = false;
                        string partFileName = getPartFile(file.FullName, suffix, overwrite, out alreadyDone);
                        if (!alreadyDone)
                        {
                            Util.Instance.openRest(partFileName, false, quiet);
                        }
                        else
                        {
                            _log.Info("Skipped (" + suffix + " part already done): " + file.FullName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Splitting " + file.FullName + " (" + suffix + ") failed", ex);
                    continue;
                }
            }
            _log.Info("Batch split/analysis of the " + suffix + " part finished");
            return;
        }

        private string getPartFile(string sourceFile, string suffix, Boolean overwrite, out Boolean alreadyDone)
        {
            FileExtractor.Instance.openFile(sourceFile);
            alreadyDone = false;
            if (!FileExtractor.Instance.isEdanFile())
            {
                // MessageBox.Show("不支持的文件格式，请联系系统管理员。");
                return "";
            }

            FileExtractor.Instance.getExerciseRange();

            string targetFileName = Util.Instance.getTargetFileNameIfExists(sourceFile, suffix);
            bool alreadyHasFile = targetFileName.Length != 0;
            alreadyDone = alreadyHasFile;
            if (alreadyHasFile)
            {
                if (overwrite)
                {
                    FileInfo f = new FileInfo(targetFileName);
                    f.Delete();
                }
                else
                {
                    return targetFileName;
                }
            }

            string recoverPeriodFileName = FileExtractor.Instance.duplicateXmlFile(sourceFile, suffix);
            FileExtractor.Instance.clearRedundantInfo(recoverPeriodFileName, suffix);
            FileExtractor.Instance.addPatientNameWithSuffix(recoverPeriodFileName, suffix);
            return recoverPeriodFileName;
        }

        static void Main(string[] args)
        {
            Console.Out.WriteLine("hello.");
        }
    }
}
