using BspUniform1.bspFileFormat;
using HyperQAnalysis;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace BspUniform1
{
    public class Util
    {
        public const string BoyingExeFileName = "TeleECGU.exe";
        public const string EdanExeFileName = "ECG Workstation.exe";
        public const string AcdAnalysisExeFileName = "bsp.exe";
        public const string MiAnalysisExeFileName = "bsp_mi.exe";
        public const string RestDataWaveRecog = "rest_data_wave_recog.exe";
        public const string RestCalcEngine = "./restlib/HyperQAnalysisRest.exe";
        public const string StressCalcEngine = "./stresslib/HyperQAnalysis.exe";
        public const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        public const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;


        public ECG_TYPE GetFileType(string latestFile)
        {
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("The file doesn't exist. Please check it.");
                return ECG_TYPE.ALL;
            }

            bool hasFulFile = SearchForFulFiles(latestFile);
            if (hasFulFile)
            {
                bool hasExeciseString = CheckForStringInXmlFile(latestFile, "<rectype>EXERCISE_ECG</rectype>");
                if (hasExeciseString)
                {
                    return ECG_TYPE.STRESS;
                }
                else
                {
                    return ECG_TYPE.REST;
                }
            }

            if (fileInfo.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
            {
                return ECG_TYPE.STRESS;
            }

            if (fileInfo.Length < THRESHOLD_OF_EXE_ECG_FILE_SIZE && fileInfo.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
            {
                return ECG_TYPE.REST;
            }

            if(fileInfo.Length < THRESHOLD_OF_REST_ECG_FILE_SIZE && fileInfo.Name.ToLower().EndsWith("_rest.xml"))
            {
                return ECG_TYPE.REST;
            }

            return ECG_TYPE.ALL;
        }

        public bool isSchiller(string inputXmlFilePath)
        {
            bool hasFulFile = SearchForFulFiles(inputXmlFilePath);
            if(hasFulFile)
            {
                bool isSchiller = CheckForStringInXmlFile(inputXmlFilePath, "<com.xiriuz.sema.xml.schillerEDI.SchillerEDI>");
                return isSchiller;
            }
            return false;
        }

        private bool SearchForFulFiles(string inputXmlFilePath)
        {
            string directoryPath = Path.GetDirectoryName(inputXmlFilePath);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputXmlFilePath);

            string[] fulFiles = Directory.GetFiles(directoryPath, $"{fileNameWithoutExtension}.ful");

            if (fulFiles.Length > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool CheckForStringInXmlFile(string filePath, string searchString)
        {
            bool containsString = false;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(filePath);

                string xmlContent = xmlDoc.InnerXml;

                if (xmlContent.Contains(searchString))
                {
                    containsString = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while reading the XML file: " + ex.Message);
            }

            return containsString;
        }

        public string getLatestEcgFile(ECG_TYPE type)
        {
            //TODO get the parsing file.
            return "latestFile";
        }

        public string ChangeInputFilenameSuffix(string inputfileName, string newSuffix)
        {
            string suffix = getFileNameSuffix(inputfileName).ToLower();
            if (suffix == "")
            {
                return inputfileName + newSuffix;
            }
            string outputFileName = inputfileName.ToLower().Replace(suffix, newSuffix);
            return outputFileName;
        }

        private string getFileNameSuffix(string inputfileName)
        {
            var indexOfDot = inputfileName.LastIndexOf('.');
            if (indexOfDot == -1)
            {
                return "";
            }

            string suffix = inputfileName.Substring(inputfileName.LastIndexOf("."));
            return suffix;
        }

        private bool isFileConverted(string targetFile)
        {
            string pureFileName = Path.GetFileName(targetFile);
            
            string pureFileNameWithoutSuffix = pureFileName.Substring(0, pureFileName.LastIndexOf("."));
            string newFullFileName = "new_" + pureFileNameWithoutSuffix + ".ful";
            return File.Exists(Path.GetDirectoryName(targetFile)+ "/"+newFullFileName);
        }

        public void KillProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }

        public void WaitForFileReadyWithTimeLimitation(string filePath, int timeLimitation)
        {
            int time = 0;
            while (time < timeLimitation * 10)
            {
                if (File.Exists(filePath) && !IsFileLocked(filePath))
                {
                    break;
                }
                Application.DoEvents();
                Thread.Sleep(100);
                time++;
            }
        }

        public bool IsFileExists(string pathName)
        {
            return File.Exists(pathName);
        }
        
        public bool IsFileLocked(string pathName)
        {
            try
            {
                if (!File.Exists(pathName))
                {
                    return false;
                }

                using (var fs = new FileStream(pathName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    fs.Close();
                }
            }
            catch
            {
                return true;
            }
            return false;
        }

        public string SetToString(HashSet<LeadName> leadNames)
        {
            string result = "";
            foreach (LeadName leadName in leadNames)
            {
                result += leadName.ToString() + ",";
            }
            result = result.TrimEnd(',');
            return result;
        }

        public string ConvertImageToBase64(string imagePath)
        {
            Image image = Image.FromFile(imagePath);
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] imageBytes = ms.ToArray();
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }

        private bool isFileLocked(string fileName)
        {
            FileStream stream = null;
            try
            {
                stream = File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return true;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return false;
        }

        private void waitWhenFileisLocked(string fileName, int timeLimitation = 60)
        {
            int time = 0;
            while (time < timeLimitation * 10 )
            {
                if (!isFileLocked(fileName))
                {
                    return ;
                }
                Application.DoEvents();
                Thread.Sleep(100);
                time++;
            }
            throw new Exception("File is locked");
        }


        public string getTargetFileNameIfExists(string sourceFile, string suffix)
        {
            // waitWhenFileisLocked(sourceFile);
            string md5 = FileExtractor.GetMD5HashFromFile(sourceFile);

            FileInfo sourceFileInfo = new FileInfo(sourceFile);
            string path = sourceFileInfo.DirectoryName + "/" + md5 + "/";
            if (!Directory.Exists(path))
            {
                return "";
            }

            string destinationFileName = path + sourceFileInfo.Name.Replace(".", suffix + ".");
            FileInfo destinationFileNameFileInfo = new FileInfo(destinationFileName);
            if (destinationFileNameFileInfo.Exists)
            {
                return destinationFileName;
            }
            else
            {
                return "";
            }
        }
        static object locker = new object();


        public Thread StartRestWaveRecgThread(string bspFilname, out string jsonFileName)
        {
            // remove path from bspFilename
            string bspFilenameTemp = Path.GetFileName(bspFilname);
            string waveTypeJsonFileName = Path.GetDirectoryName(bspFilname) + "\\" + "rest_wave_result-" + Path.GetFileNameWithoutExtension(bspFilenameTemp) + ".json";
            jsonFileName = waveTypeJsonFileName;
            //test if the json file exists
            if (File.Exists(waveTypeJsonFileName))
            {
                return null;
            }

            Thread thread = new Thread(() => startRestWaveRecgAnalysis(RestDataWaveRecog, bspFilname));
            thread.Start();
            return thread;
        }

        private void startRestWaveRecgAnalysis(string restWaveAnalysisPath, string inputfile)
        {
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(restWaveAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = restWaveAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = string.Format(" --bspfile \"{0}\"", inputfile);
            pro.Start();
            pro.WaitForExit();
        }

        private void startAcdAnalysis(string acdAnalysisPath, string inputfile, string output)
        {
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(acdAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = acdAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile, output);
            pro.Start();
            pro.WaitForExit();
        }
        
        private string createExeArguments(string input, string output)
        {
            return string.Format(" -i \"{0}\" -o \"{1}\"", input, output);
        }

        /// <summary>
        /// 将XML转换成实体对象
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="strXML">XML</param>
        private T DeSerializer<T>(string strXML) where T : class
        {
            try
            {
                using (StringReader sr = new StringReader(strXML))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(T));
                    return serializer.Deserialize(sr) as T;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("将XML转换成实体对象异常", ex);
            }
        }

        void parseStressWaveType(string fullJsonFileName, out  StressWaveTypeResult stressWaveTypeResult)
        {
            string jsonContent = File.ReadAllText(fullJsonFileName);
            stressWaveTypeResult = JsonConvert.DeserializeObject<StressWaveTypeResult>(jsonContent);
            return;
        }

        private class HyperQAnalysisDllReader
        {
            string _fileName = "";
            public HyperQAnalysisDllReader(string fileName)
            {
                this._fileName = fileName;
                TestManager.GetInstance().Load(fileName,false);
                this.hqHandler = DataManager.GetInstance().HQHandler;
            }
            
            private HQHandler hqHandler = null;

            public string MaxVoltageTime(int lead)
            {
                var index = hqHandler.GetRCQMaxInd(lead);
                return index * 10 + "";
            }
            public string MaxVoltage(int lead)
            {
                var index = hqHandler.GetRCQMaxInd(lead);
                var rmsData = hqHandler.GetRMSData(lead, index);
                return rmsData.ToString();
            }
            public string MinVoltage(int lead)
            {
                var index = hqHandler.GetRCQMinInd(lead);
                if (index < 0) return "0";
                var rmsData = hqHandler.GetRMSData(lead, index);
                
                return rmsData+"";
            }
            public string MinVoltageTime(int lead)
            {
                var index = hqHandler.GetRCQMinInd(lead);
                return index * 10 + "";
            }
        }

        public ExportExcelItem parseBspfile(string fullName,out HyperQTest hyperQTest)
        {
            HyperQAnalysisDllReader hyperQAnalysisDllReader = new HyperQAnalysisDllReader(fullName);

            ExportExcelItem exportExcelItem = new ExportExcelItem();
            string contents = File.ReadAllText(fullName);
            contents = contents.Replace("NaN", "0");
            hyperQTest = DeSerializer<HyperQTest>(contents);
            // TODO test if the hyperQTest has the lead result node. If not, create and populate it.
            if (hyperQTest.LeadResults == null)
            {
                hyperQTest.FillLeadResultForOldVersion();
            }
            exportExcelItem.Id = hyperQTest.PatientInfos.PatientInfo.Id.val;
            exportExcelItem.Name = hyperQTest.PatientInfos.PatientInfo.FirstName.val;
            exportExcelItem.StartTime = hyperQTest.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
            exportExcelItem.Gender = hyperQTest.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
            DateTime dt = DateTime.Parse(hyperQTest.PatientInfos.PatientInfo.BirthDate.val);
            string age = PublicClass.CalculationDate.calculationDate(dt, DateTime.Now);
            exportExcelItem.Age = age;
            exportExcelItem.Height = hyperQTest.PatientInfos.PatientInfo.Height.val.ToString();
            exportExcelItem.Weight = hyperQTest.PatientInfos.PatientInfo.Weight.val.ToString();
            int startExecise = 0;
            int startRecovery = 0;
            exportExcelItem.ExerciseTime = hyperQTest.getExerciseTime(out startExecise, out startRecovery);
            exportExcelItem.MaxHeartRate = hyperQTest.getMaxHeartRate();
            exportExcelItem.hrCurve = hyperQTest.getHeartRateCurve();

            exportExcelItem.PostpeakRecoveryHeartRate = hyperQTest.getPostpeakRecoveryHeartRate();
            exportExcelItem.AverageRestHeartRate = hyperQTest.getAverageRestHeartRate();
            exportExcelItem.MaxHeartRatePercentage = hyperQTest.getMaxHeartRatePercentage(int.Parse(age));
            exportExcelItem.QrsDuration = hyperQTest.getQrsDuration();
            float maxPower = 0.0f;
            exportExcelItem.MaxPower = hyperQTest.getMaxPower(out maxPower);
            exportExcelItem.NumberOfPositives = hyperQTest.getNumberOfPositives();
            exportExcelItem.PositiveLeads = hyperQTest.getPositiveLeads();
            exportExcelItem.NumberOfBorders = hyperQTest.getNumberOfBorders();
            exportExcelItem.BorderLeads = hyperQTest.getBorderLeads();
            exportExcelItem.NumberOfNoise = hyperQTest.getNumberOfNoise();
            exportExcelItem.NoiseLeads = hyperQTest.getNoiseLeads();
            exportExcelItem.HyperQConclusions = hyperQTest.getHyperQConclusions();

            exportExcelItem.IRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.I);
            exportExcelItem.IAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.I);
            exportExcelItem.IInitialVoltage = hyperQTest.getInitialVoltage(LeadName.I);
            exportExcelItem.IMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.I);
            exportExcelItem.IMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.I);
            exportExcelItem.IMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.I);
            exportExcelItem.IMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.I);
            exportExcelItem.IAverageVoltage = hyperQTest.getAverageVoltage(LeadName.I);

            exportExcelItem.IiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.II);
            exportExcelItem.IiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.II);
            exportExcelItem.IiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.II);
            exportExcelItem.IiMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.II);
            exportExcelItem.IiMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.II);
            exportExcelItem.IiMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.II);
            exportExcelItem.IiMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.II);
            exportExcelItem.IiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.II);
            
            exportExcelItem.IiiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.III);
            exportExcelItem.IiiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.III);
            exportExcelItem.IiiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.III);
            exportExcelItem.IiiMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.III);
            exportExcelItem.IiiMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.III);
            exportExcelItem.IiiMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.III);
            exportExcelItem.IiiMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.III);
            exportExcelItem.IiiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.III);

            exportExcelItem.AvlRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVL);
            exportExcelItem.AvlAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVL);
            exportExcelItem.AvlInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVL);
            exportExcelItem.AvlMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVL);
            exportExcelItem.AvlMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVL);
            exportExcelItem.AvlMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVL);
            exportExcelItem.AvlMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVL);
            exportExcelItem.AvlAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVL);

            exportExcelItem.AvrRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVR);
            exportExcelItem.AvrAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVR);
            exportExcelItem.AvrInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVR);
            exportExcelItem.AvrMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVR);
            exportExcelItem.AvrMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVR);
            exportExcelItem.AvrMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVR);
            exportExcelItem.AvrMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVR);
            exportExcelItem.AvrAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVR);

            exportExcelItem.AvfRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVF);
            exportExcelItem.AvfAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVF);
            exportExcelItem.AvfInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVF);
            exportExcelItem.AvfMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVF);
            exportExcelItem.AvfMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVF);
            exportExcelItem.AvfMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVF);
            exportExcelItem.AvfMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVF);
            exportExcelItem.AvfAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVF);

            exportExcelItem.V1RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V1);
            exportExcelItem.V1AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V1);
            exportExcelItem.V1InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V1);
            exportExcelItem.V1MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V1);
            exportExcelItem.V1MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V1);
            exportExcelItem.V1MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V1);
            exportExcelItem.V1MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V1);
            exportExcelItem.V1AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V1);

            exportExcelItem.V2RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V2);
            exportExcelItem.V2AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V2);
            exportExcelItem.V2InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V2);
            exportExcelItem.V2MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V2);
            exportExcelItem.V2MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V2);
            exportExcelItem.V2MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V2);
            exportExcelItem.V2MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V2);
            exportExcelItem.V2AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V2);

            exportExcelItem.V3RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V3);
            exportExcelItem.V3AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V3);
            exportExcelItem.V3InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V3);
            exportExcelItem.V3MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V3);
            exportExcelItem.V3MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V3);
            exportExcelItem.V3MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V3);
            exportExcelItem.V3MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V3);
            exportExcelItem.V3AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V3);

            exportExcelItem.V4RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V4);
            exportExcelItem.V4AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V4);
            exportExcelItem.V4InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V4);
            exportExcelItem.V4MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V4);
            exportExcelItem.V4MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V4);
            exportExcelItem.V4MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V4);
            exportExcelItem.V4MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V4);
            exportExcelItem.V4AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V4);

            exportExcelItem.V5RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V5);
            exportExcelItem.V5AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V5);
            exportExcelItem.V5InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V5);
            exportExcelItem.V5MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V5);
            exportExcelItem.V5MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V5);
            exportExcelItem.V5MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V5);
            exportExcelItem.V5MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V5);
            exportExcelItem.V5AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V5);

            exportExcelItem.V6RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V6);
            exportExcelItem.V6AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V6);
            exportExcelItem.V6InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V6);
            exportExcelItem.V6MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V6);
            exportExcelItem.V6MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V6);
            exportExcelItem.V6MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V6);
            exportExcelItem.V6MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V6);
            exportExcelItem.V6AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V6);

            exportExcelItem.curveI = hyperQTest.getCurve(LeadName.I);
            exportExcelItem.curveII = hyperQTest.getCurve(LeadName.II);
            exportExcelItem.curveIII = hyperQTest.getCurve(LeadName.III);
            exportExcelItem.curveAVF = hyperQTest.getCurve(LeadName.aVF);
            exportExcelItem.curveAVL = hyperQTest.getCurve(LeadName.aVL);
            exportExcelItem.curveAVR = hyperQTest.getCurve(LeadName.aVR);            
            exportExcelItem.curveV1 = hyperQTest.getCurve(LeadName.V1);
            exportExcelItem.curveV2 = hyperQTest.getCurve(LeadName.V2);
            exportExcelItem.curveV3 = hyperQTest.getCurve(LeadName.V3);
            exportExcelItem.curveV4 = hyperQTest.getCurve(LeadName.V4);
            exportExcelItem.curveV5 = hyperQTest.getCurve(LeadName.V5);
            exportExcelItem.curveV6 = hyperQTest.getCurve(LeadName.V6);

            exportExcelItem.IRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.I);
            exportExcelItem.IiRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.II);
            exportExcelItem.IiiRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.III);
            exportExcelItem.AvfRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVR);
            exportExcelItem.V1RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V1);
            exportExcelItem.V2RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V2);
            exportExcelItem.V3RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V3);
            exportExcelItem.V4RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V4);
            exportExcelItem.V5RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V5);
            exportExcelItem.V6RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V6);

            exportExcelItem.IExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.I);
            exportExcelItem.IiExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.II);
            exportExcelItem.IiiExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.III);
            exportExcelItem.AvfExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVR);
            exportExcelItem.V1ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V1);
            exportExcelItem.V2ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V2);
            exportExcelItem.V3ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V3);
            exportExcelItem.V4ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V4);
            exportExcelItem.V5ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V5);
            exportExcelItem.V6ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V6);

            exportExcelItem.IRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.I);
            exportExcelItem.IiRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.II);
            exportExcelItem.IiiRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.III);
            exportExcelItem.AvfRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVR);
            exportExcelItem.V1RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V1);
            exportExcelItem.V2RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V2);
            exportExcelItem.V3RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V3);
            exportExcelItem.V4RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V4);
            exportExcelItem.V5RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V5);
            exportExcelItem.V6RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V6);
        
            // whole range
            exportExcelItem.IMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.I);
            exportExcelItem.IiMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.II);
            exportExcelItem.IiiMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.III);
            exportExcelItem.AvfMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVF);
            exportExcelItem.AvlMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVL);
            exportExcelItem.AvrMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVR);
            exportExcelItem.V1MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V1);
            exportExcelItem.V2MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V2);
            exportExcelItem.V3MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V3);
            exportExcelItem.V4MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V4);
            exportExcelItem.V5MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V5);
            exportExcelItem.V6MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V6);

            exportExcelItem.IMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.I) +"";
            exportExcelItem.IiMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V1)+"";
            exportExcelItem.V2MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V2)+"";
            exportExcelItem.V3MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V3)+"";
            exportExcelItem.V4MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V4)+"";
            exportExcelItem.V5MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V5)+"";
            exportExcelItem.V6MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V6) + "";

            exportExcelItem.IMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.I);
            exportExcelItem.IiMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.II);
            exportExcelItem.IiiMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.III);
            exportExcelItem.AvfMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVF);
            exportExcelItem.AvlMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVL);
            exportExcelItem.AvrMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVR);
            exportExcelItem.V1MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V1);
            exportExcelItem.V2MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V2);
            exportExcelItem.V3MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V3);
            exportExcelItem.V4MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V4);
            exportExcelItem.V5MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V5);
            exportExcelItem.V6MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V6);

            //////////////////
            exportExcelItem.IMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.I) + "";
            exportExcelItem.IiMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V6) + "";

            // rest range

            string intString(float f, int deci = 0)
            {
                return string.Format("{0:f2}", f);
            }

            exportExcelItem.IMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInRest =   hyperQTest.getRestMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.  IMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.I));
            exportExcelItem. IiMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVR));
            exportExcelItem. V1MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V1));
            exportExcelItem. V2MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V2));
            exportExcelItem. V3MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V3));
            exportExcelItem. V4MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V4));
            exportExcelItem. V5MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInRest =  intString(hyperQTest.getRestMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInRest =   hyperQTest.getRestMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V6) + "";


            //////////////////exe

            exportExcelItem.IMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.IMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.I));
            exportExcelItem.IiMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVR));
            exportExcelItem.V1MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V1));
            exportExcelItem.V2MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V2));
            exportExcelItem.V3MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V3));
            exportExcelItem.V4MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V4));
            exportExcelItem.V5MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V6) + "";

            //////////////////recover

            exportExcelItem.IMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInRecover = intString(hyperQTest. getRecoveryMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInRecover =   hyperQTest.getRecoveryMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.IMinVoltageInRecover =   intString(hyperQTest.getRecoveryMinVoltage(LeadName.I));
            exportExcelItem.IiMinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVR));
            exportExcelItem.V1MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V1));
            exportExcelItem.V2MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V2));
            exportExcelItem.V3MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V3));
            exportExcelItem.V4MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V4));
            exportExcelItem.V5MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInRecover =   hyperQTest.getRecoveryMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V6) + "";

            // change input file name to json
            var inputJsonFileName = fullName + ".json";

            if(File.Exists(inputJsonFileName))
            {
                StressWaveTypeResult stressWaveTypeResult;
                parseStressWaveType(inputJsonFileName, out stressWaveTypeResult);
                exportExcelItem.IWaveType = stressWaveTypeResult.I[0];
                exportExcelItem.IiWaveType = stressWaveTypeResult.II[0];
                exportExcelItem.IiiWaveType = stressWaveTypeResult.III[0];
                exportExcelItem.AvlWaveType = stressWaveTypeResult.aVL[0];
                exportExcelItem.AvrWaveType = stressWaveTypeResult.aVR[0];
                exportExcelItem.AvfWaveType = stressWaveTypeResult.aVF[0];
                exportExcelItem.V1WaveType = stressWaveTypeResult.V1[0];
                exportExcelItem.V2WaveType = stressWaveTypeResult.V2[0];
                exportExcelItem.V3WaveType = stressWaveTypeResult.V3[0];
                exportExcelItem.V4WaveType = stressWaveTypeResult.V4[0];
                exportExcelItem.V5WaveType = stressWaveTypeResult.V5[0];
                exportExcelItem.V6WaveType = stressWaveTypeResult.V6[0];
            }
            else
            {
                Console.WriteLine("no wave file found.");
            }
            
            var inputMiJsonFileName = fullName + "_mi.json";
            if (File.Exists(inputMiJsonFileName))
            {
                // read inputMiJsonFileName into string
                var inputMiJsonString = File.ReadAllText(inputMiJsonFileName);
                exportExcelItem.MiResultOfAnn = inputMiJsonString;
            }
            else
            {
                exportExcelItem.MiResultOfAnn = "";
                Console.WriteLine("no wave file found.");
            }
            return exportExcelItem;
        }

        public void ExecuteReg(string regPath)
        {
            if (File.Exists(regPath))
            {
                regPath = @"""" + regPath + @"""";
                Process.Start("regedit", string.Format(" /s {0}", regPath));
            }
        }

        public string getAssemblyPath()
        {
            string modulePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            modulePath = modulePath.Substring(0, modulePath.LastIndexOf('\\'));
            return modulePath;
        }

        private string RemoveLeadingNewFromFile(string fullPath)
        {
            // Extract the directory from the path
            string directory = Path.GetDirectoryName(fullPath);

            // Extract the file name from the path
            string fileName = Path.GetFileName(fullPath);

            const string prefix = "new_";

            // Check if the file name starts with "new_"
            if (fileName.StartsWith(prefix))
            {
                // Remove the "new_" prefix
                fileName = fileName.Substring(prefix.Length);
            }

            // Reconstruct the full path with the modified file name
            string modifiedFullPath = Path.Combine(directory, fileName);
            return modifiedFullPath;
        }

        private string ReadValueFromXml(string xmlFilePath, string xpath)
        {
            XmlDocument xmlDoc = new XmlDocument();

            // Load the XML file
            xmlDoc.Load(xmlFilePath);

            // Create a namespace manager
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("a", "urn:hl7-org:v3"); // Replace with your actual namespace URI

            // Select the node using XPath
            XmlNode node = xmlDoc.SelectSingleNode(xpath, nsmgr);

            // Return the value if the node exists
            return node?.Value ?? "Node not found";
        }


        private string ReadValueFromXmlBoi(string xmlFilePath)
        {
            XmlDocument xmlDoc = new XmlDocument();

            // Load the XML file
            xmlDoc.Load(xmlFilePath);

            // If your file uses a specific namespace (e.g., "urn:hl7-org:v3"), you must register it:  
            var nsMgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsMgr.AddNamespace("a", "urn:hl7-org:v3");
            // Adjust the namespace string if yours differs (for example, from the aECG file).  

            // XPath explanation:  
            //   //a:annotation  
            //       Looks for any <a:annotation> node, in any location.  
            //   [a:code/@code='MDC_ECG_HEART_RATE']  
            //       Only match those annotation nodes whose child <a:code> node has the attribute code="MDC_ECG_HEART_RATE".  
            //   /a:value/@value  
            //       From that <annotation> node, go to <a:value> and get the attribute named "value".  

            string xPath = "//a:annotation[a:code/@code='MDC_ECG_HEART_RATE']/a:value/@value";

            // Find the desired attribute node  
            var valueAttributeNode = xmlDoc.SelectSingleNode(xPath, nsMgr);

            if (valueAttributeNode != null)
            {
                // Read the heart rate   
                string heartRate = valueAttributeNode.Value;
                Console.WriteLine("Heart Rate: " + heartRate);
                return heartRate;
            }
            else
            {
                Console.WriteLine("Heart Rate node not found.");
                return "Node not found";
            }
        }

        public string GetHeartRateFromHL7aEcg(string filePath)
        {
            try
            {
                // Load the XML document
                XmlDocument xmlDoc = new XmlDocument();
                var xmlFileName = "";
                // Change the suffix to .xml
                if (filePath.EndsWith("_bsp"))
                {
                    xmlFileName = filePath.Substring(0, filePath.Length - 4) + ".xml";
                }
                xmlFileName = RemoveLeadingNewFromFile(xmlFileName);


                // test if xmlFileName exists
                if (!File.Exists(xmlFileName))
                {
                    Console.WriteLine("File not found: " + xmlFileName);
                    return "noXmlFileFound";
                }

                string result = "";
                if (xmlFileName.ToLower().Contains("hl7"))
                {
                    result = ReadValueFromXmlBoi(xmlFileName);
                }
                else
                {
                    string xpath = "/a:AnnotatedECG/a:component/a:series/a:derivation/a:derivedSeries/a:subjectOf/a:annotationSet/a:component/a:annotation/a:component[5]/a:annotation/a:value/@value";
                    result = ReadValueFromXml(xmlFileName, xpath);
                }

                return result;


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading XML: " + ex.Message);
            }
            return ""; // Return null if heart rate is not found or in case of an error
        }

        public string getCurrentExeFilePath()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\";
        }
        /// <summary>
        /// ///////////////////////////////create singleton
        /// </summary>
        private static Util instance = null;
        private static object obj = new object();

        private Util() {}

        public static Util Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new Util();
                        }
                    }
                }
                return instance;
            }
        }
    }
}
