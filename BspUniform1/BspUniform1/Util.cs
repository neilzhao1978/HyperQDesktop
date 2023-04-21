using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BspUniform1
{
    internal class Util
    {
        public const string BoyingExeFileName = "TeleECGU.exe";
        public const string EdanExeFileName = "ECG Workstation.exe";
        public const string AcdAnalysisExeFileName = "bsp.exe";

        public const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        public const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;

        public Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public ECG_TYPE GetFileType(string latestFile)
        {
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("The file doesn't exist. Please check it.");
                return ECG_TYPE.ALL;
            }

            if (fileInfo.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
            {
                return ECG_TYPE.EXERCISE;
            }

            if (fileInfo.Length < THRESHOLD_OF_EXE_ECG_FILE_SIZE && fileInfo.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
            {
                return ECG_TYPE.REST;
            }

            throw new ArgumentException();
        }

        public string getLatestEcgFile(ECG_TYPE type)
        {
            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            string latestFile = searchLatestFile(filePath, type).ToLower();
            if (latestFile.Length == 0)
            {
                MessageBox.Show("没有在指定的文件夹下找到心电文件，请联系系统管理员。");
                return "";
            }
            return latestFile;
        }

        private string searchLatestFile(string path, ECG_TYPE type)
        {
            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length != 0;

            if (!hasFile || !info.Exists)
            {
                return "";
            }

            List<FileInfo> files = null;
            if (type == ECG_TYPE.EXERCISE)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else if (type == ECG_TYPE.REST)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE && x.Length <= Util.THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE)
                    .ToList();
            }


            if (files == null || files.Count == 0)
            {
                return "";
            }
            FileInfo newestFile = files.OrderBy(n => n.LastWriteTime).Last();
            return newestFile.FullName;
        }

        public Thread createRestAnalysisThread(bool toPrint = false, string targetFile = null)
        {
            string hyperqRestExePath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.REST);
            }

            thread = new Thread(() => Util.Instance.openRest(targetFile, toPrint));
            return thread;
        }

        public void openRest(string targetFile, bool forPrint = false)
        {
            bool fileAlreadyConverted = isFileConverted(targetFile);
            if(fileAlreadyConverted)
            {
                openConvertedRest(targetFile, forPrint);
            }
            else
            {
                analyzeRestWithConvertor(targetFile);
            }
        }

        public string ChangeInputFilenameSuffix(string inputfileName, string newSuffix)
        {
            string suffix = getFileNameSuffix(inputfileName).ToLower();
            string outputFileName = inputfileName.ToLower().Replace(suffix, newSuffix);
            return outputFileName;
        }

        private string getFileNameSuffix(string inputfileName)
        {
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

        private void openConvertedRest(string targetFile, bool forPrint = false)
        {

            string hyperqRestExePath = cfg.AppSettings.Settings["HyperQRestPath"].Value;
            Process pro = new Process();
            string workpath = Path.GetDirectoryName(hyperqRestExePath);

            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.CreateNoWindow = true;
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = hyperqRestExePath;
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";

            string pureFileName = Path.GetFileName(targetFile);
            // remove suffix
            string pureFileNameWithoutSuffix = pureFileName.Substring(0, pureFileName.LastIndexOf("."));

            string newXmlFileName = "new_" + pureFileNameWithoutSuffix + ".xml";
            string newFullFileName = "new_" + pureFileNameWithoutSuffix + ".ful";

            newXmlFileName = targetFile.Replace(pureFileName, newXmlFileName);
            newFullFileName = targetFile.Replace(pureFileName, newFullFileName);

            pro.StartInfo.Arguments = newXmlFileName + " " + newFullFileName;
            if(forPrint)
            {
                pro.StartInfo.Arguments += " -h -p ";
            }

            pro.Start();
            pro.WaitForExit();
        }

        private void analyzeRestWithConvertor(string targetFile)
        {
            string hyperqRestExePath = cfg.AppSettings.Settings["HyperQRestPath"].Value;

            Process pro = new Process();
            string workpath = Path.GetDirectoryName(hyperqRestExePath);
            if (!File.Exists(workpath + "\\edan_boying_hq.exe"))
            {
                MessageBox.Show("请将文件转换器复制到可执行文件目录。");
                return;
            }
            if (targetFile.Contains(" "))
            {
                MessageBox.Show("文件名中存在空格。");
                return;
            }
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = "edan_boying_hq.exe"; //启动的程序路径
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (" -i ") + targetFile + " -t " + @".\template.xml" + " -o " + @".\HyperQAnalysisRest.exe ";

            pro.Start();
            pro.WaitForExit();
        }

        public void KillProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }

        public string getExeFileName()
        {
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"].Value;
            if (exeFile == null || exeFile.Length == 0)
            {
                return "edan";
            }
            if (exeFile.Contains(Util.BoyingExeFileName))
            {
                return "bio";
            }
            if (exeFile.Contains(Util.EdanExeFileName))
            {
                return "edan";
            }
            return "OTHER";
        }

        public Thread createStressAnalysisThread(string targetFile = null, bool toPrint = false )
        {
            string hyperqRestExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.EXERCISE);
            }

            thread = new Thread(() => Util.Instance.openStress(targetFile, toPrint));
            return thread;
        }

        public Thread createRestAnalysisThread(string targetFile)
        {
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.REST);
            }
            thread = new Thread(() => Util.Instance.openRest(targetFile));
            return thread;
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

        public void openStress(string targetFile, bool forPrint = false)
        {
            string hyperQStressExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
            bool isEdan = getExeFileName().Contains("edan");
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(hyperQStressExePath);

            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressExePath; //启动的程序路径
            //pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (isEdan ? " -edan " : " -bio ") + (forPrint ? " -p -h " : "") + "\"" + targetFile + "\"";
            if (!forPrint)
            {
                KillProcess("HyperQAnalysis");
            }
            pro.Start();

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
