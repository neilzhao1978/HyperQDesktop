using BspUniform1.bspFileFormat;
using Microsoft.Win32;
using NPOI.OpenXml4Net.OPC;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace BspUniform1
{
    public partial class MainForm : Form
    {

        private string BoyingExeFileName = "TeleECGU.exe";
        private string EdanExeFileName = "ECG Workstation.exe";
        private string AcdAnalysisExeFileName = "bsp.exe";

        public const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        private const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;

        public static int EXE_RANGE = 180;

        private System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public AcdResultForm acdResultForm = new AcdResultForm();

        public MainForm()
        {
            InitializeComponent();
        }

        private string getExeFileName()
        {
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"].Value;
            if (exeFile == null || exeFile.Length == 0)
            {
                return "edan";
            }
            if (exeFile.Contains(BoyingExeFileName))
            {
                return "bio";
            }
            if (exeFile.Contains(EdanExeFileName))
            {
                return "edan";
            }
            return "OTHER";
        }

        private void startEdan_Click(object sender, EventArgs e)
        {
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"].Value;
            bool hasExeFileKey = exeFile != null;
            if (!hasExeFileKey)
            {
                MessageBox.Show("没有设置心电工作站路径。");
                return;
            }

            bool exeFileExists = File.Exists(exeFile);
            if (!exeFileExists)
            {
                MessageBox.Show("指定的心电工作站执行文件路径错误，找不到可执行文件。");
                return;
            }

            string workpath = Path.GetDirectoryName(exeFile);

            Process pro = new Process();//打开程序B
            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = exeFile; //启动的程序路径
            pro.Start();
        }

        private const int TimeLimitation = 120;

        private void startHyperQ_Click(object sender, EventArgs e)
        {

            string hyperqExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
            string hyperQRestPath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;

            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }

            string latestFile = getLatestEcgFile(ECG_TYPE.ALL);
            if(latestFile.Length <= 0)
            {
                return;
            }

            waitWhenFileLocked(latestFile);
            string bspFilename = changeInputFilenameSuffix(latestFile, "_bsp");
            
            ECG_TYPE ecgType = getFileType(latestFile);

            acdResultForm.Hide();

            string acdPath = AcdPathConfiged() ?
                this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value : getCurrentExeFilePath() + AcdAnalysisExeFileName;
            string jsonFileName = changeInputFilenameSuffix(latestFile, ".json");

            if (File.Exists(jsonFileName))
            {
                File.Delete(jsonFileName);
            }

            if (ecgType == ECG_TYPE.REST)
            {
                startRestThread(hyperQRestPath, latestFile);
                // get file name of path 
                string pureFileName = Path.GetFileName(latestFile);
                // remove suffix
                string pureFileNameWithoutSuffix = pureFileName.Substring(0, pureFileName.LastIndexOf("."));

                string newFileName = "new_" + pureFileNameWithoutSuffix;

                bspFilename = bspFilename.Replace(pureFileNameWithoutSuffix, newFileName);

                waitForFileReadyWithTimeLimitation(bspFilename, TimeLimitation);
                IExportExcelItem exportRestExcelItemRest = parseRestBspfile(bspFilename);
                createAnEmptyJsonFile(jsonFileName);

                showAcdResultFormOfFile(jsonFileName, exportRestExcelItemRest);
            }
            else if (ecgType == ECG_TYPE.EXERCISE)
            {
                startStressThread(hyperqExePath, latestFile);
                waitForFileReadyWithTimeLimitation(bspFilename, TimeLimitation);
                Thread thread = startAcdThread(acdPath, bspFilename, jsonFileName);

                IExportExcelItem exportExcelItem = parseBspfile(bspFilename);
                thread.Join();
                showAcdResultFormOfFile(jsonFileName, exportExcelItem);
            }
            else
            {
                MessageBox.Show("Something is wrong if you see me.");
            }
        }

        private void createAnEmptyJsonFile(string jsonFileName)
        {
            File.WriteAllText(jsonFileName, "{}");
        }

            public string getCurrentExeFilePath()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\";
        }

        private void waitForFileReadyWithTimeLimitation(string filePath, int timeLimitation)
        {
            int time = 0;
            while (time < timeLimitation*10)
            {
                if (File.Exists(filePath) && !isFileLocked(filePath))
                {
                    break;
                }
                Application.DoEvents();
                Thread.Sleep(100);
                time++;
            }
        }
        private void startStressThread(string exePath, string latestFile)
        {
            Thread thread = new Thread(() => startStressAnalyze(exePath, latestFile));
            thread.Start();
        }

        private void startRestThread(string exePath, string latestFile)
        {
            Thread thread = new Thread(() => startRestAnalyze(exePath, latestFile));
            thread.Start();
        }

        public void startStressThreadForPrint()
        {
            string hyperqExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
            string latestFile = getLatestEcgFile(ECG_TYPE.EXERCISE);
            Thread thread = new Thread(() => startStressAnalyze(hyperqExePath, latestFile, true));
            thread.Start();
        }

        public void startRestThreadForPrint ()
        {
            string hyperqRestExePath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;
            string latestFile = getLatestEcgFile(ECG_TYPE.REST);
            Thread thread = new Thread(() => startRestPrint(hyperqRestExePath, latestFile, true));
            thread.Start();
        }


        public void startRestPrint(string hyperQRestPath, string targetFile, bool forPrint = false)
        {
            Process pro = new Process();
            string workpath = Path.GetDirectoryName(hyperQRestPath);

            pro.StartInfo.UseShellExecute = true; 
            pro.StartInfo.CreateNoWindow = true; 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = hyperQRestPath; 
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";

            string pureFileName = Path.GetFileName(targetFile);
            // remove suffix
            string pureFileNameWithoutSuffix = pureFileName.Substring(0, pureFileName.LastIndexOf("."));

            string newXmlFileName = "new_" + pureFileNameWithoutSuffix + ".xml";
            string newFullFileName = "new_" + pureFileNameWithoutSuffix + ".ful";

            newXmlFileName = targetFile.Replace(pureFileName, newXmlFileName);
            newFullFileName = targetFile.Replace(pureFileName, newFullFileName);

            pro.StartInfo.Arguments = newXmlFileName + " " + newFullFileName + " -h -p ";

            pro.Start();
            pro.WaitForExit();

        }

        private Thread startAcdThread(string exePath, string bspFilname, string jsonFileName)
        {
            Thread thread = new Thread(() => startAcdAnalysis(exePath, bspFilname, jsonFileName));
            thread.Start();
            return thread;
        }

        private void showAcdResultFormOfFile(string jsonFileName, IExportExcelItem exportExcelItem)
        {

            acdResultForm.setExportExcelItem(exportExcelItem);
            acdResultForm.setJsonFileName(jsonFileName);
            acdResultForm.TopMost = true;
            acdResultForm.MyParentForm = this;
            if (this.showToolbox.Checked)
            {
                acdResultForm.Show();
            }
        }

        public bool AcdPathConfiged()
        {
            if (this.cfg.AppSettings.Settings["AcdAnalysisPath"] == null) return false;
            string acdPath = this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value;
            return acdPath != null && acdPath.Length > 0;
        }
        public string changeInputFilenameSuffix(string inputfileName, string newSuffix)
        {
            string suffix = getFileNameSuffix(inputfileName);
            string outputFileName = inputfileName.ToLower().Replace(suffix, newSuffix);
            return outputFileName;
        }

        private string getFileNameSuffix(string inputfileName)
        {
            string suffix = inputfileName.Substring(inputfileName.LastIndexOf("."));
            return suffix;
        }

        public void startStressAnalyze(string hyperQStressPath, string targetFile, bool forPrint=false)
        {
            bool isEdan = getExeFileName().Contains("edan");
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(hyperQStressPath);

            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressPath; //启动的程序路径
            //pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (isEdan ? " -edan " : " -bio ") + (forPrint?" -p -h ":"") +"\"" + targetFile + "\"";
            if(!forPrint)
            {
                killProcess("HyperQAnalysis");
            }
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
            return string.Format(" -i {0} -o {1}", input, output);
        }

        private void startRestAnalyze(string hyperQRestPath, string targetFile)
        {
            string t = hyperQRestPath;
            Process pro = new Process();
            string workpath = Path.GetDirectoryName(t);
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
            // pro.StartInfo.UseShellExecute = false;
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (" -i ") + targetFile + " -t " + @".\template.xml" + " -o " + @".\HyperQAnalysisRest.exe ";
            killProcess("HyperQAnalysisRest");
            pro.Start();
            pro.WaitForExit();
        }

        private void startProcessHide() { }

        private void killProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }

        public ECG_TYPE getFileType(string latestFile)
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

        private void waitWhenFileLocked(string latestFile)
        {
            int loopCount = 0;
            while (isFileLocked(latestFile))
            {
                Thread.Sleep(100);
                loopCount++;
                if (loopCount > 100)
                {
                    MessageBox.Show("心电文件被锁定，请检查是否被其他程序打开。");
                    return;
                }
            }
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

        public bool isFileLocked(string pathName)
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

        private void startSetting_Click(object sender, EventArgs e)
        {
            Setting formSetting = new Setting();
            formSetting.ShowDialog();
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
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else if (type == ECG_TYPE.REST)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE && x.Length <= THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
                    .ToList();
            }


            if (files == null || files.Count == 0)
            {
                return "";
            }
            FileInfo newestFile = files.OrderBy(n => n.LastWriteTime).Last();
            return newestFile.FullName;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (isAdmin(Program.currentUser))
            {
                this.startSetting.Enabled = true;
            }
            else
            {
                this.startSetting.Enabled = false;
            }
            if (this.cfg.AppSettings.Settings["FilePath"] == null)
            {
                setLabelDataPath(@"C:\");
            }
            else
            {
                setLabelDataPath(this.cfg.AppSettings.Settings["FilePath"].Value);
            }

        }

        public void setLabelDataPath(string dataPath)
        {
            this.labelDataPath.Text = "当前数据路径：" + dataPath;
        }

        private bool isAdmin(User user)
        {
            return user.Role.Equals("admin");
        }

        private void help_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Enabled = true;
            about.ShowDialog();
        }

        private void dataCollect_Click(object sender, EventArgs e)
        {
            // DataCollection dataCollection = new DataCollection();
            // dataCollection.Show();
        }

        private void startBoying_MouseHover(object sender, EventArgs e)
        {
            this.startBoying.Image = Properties.Resources.bt01_xuanfu;
            this.label2.Text = "启动心电工作站,采集心电信号数据。";
        }

        private void startHyperQ_MouseHover(object sender, EventArgs e)
        {
            this.startHyperQ.Image = Properties.Resources.bt02_xuanfu;
            this.label2.Text = "启动心电数据分析软件，分析心电信号。";
        }

        private void startSetting_MouseHover(object sender, EventArgs e)
        {
            this.startSetting.Image = Properties.Resources.bt03_xuanfu;
            this.label2.Text = "设置相关配置，仅系统管理员可用。";
        }

        private void help_MouseHover(object sender, EventArgs e)
        {
            this.help.Image = Properties.Resources.bt04_xuanfu;
            this.label2.Text = "本系统产品信息。";
        }

        private void startBoying_MouseLeave(object sender, EventArgs e)
        {
            this.startBoying.Image = Properties.Resources.bt01;
            this.label2.Text = "";
        }

        private void startHyperQ_MouseLeave(object sender, EventArgs e)
        {
            this.startHyperQ.Image = Properties.Resources.bt02;
            this.label2.Text = "";
        }

        private void startSetting_MouseLeave(object sender, EventArgs e)
        {
            this.startSetting.Image = Properties.Resources.bt03;
            this.label2.Text = "";
        }

        private void help_MouseLeave(object sender, EventArgs e)
        {
            this.label2.Text = "";
            this.help.Image = Properties.Resources.bt04;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            int hyperQProcessNum = Program.getProccessNum(Program.hyperqExecFileName);
            int edanSe1515Num = Program.getProccessNum(Program.edanSe1515);

            Boolean canQuit = hyperQProcessNum == 0 && edanSe1515Num == 0;
            if (!canQuit)
            {
                MessageBox.Show("心电工作站或者心电分析软件没有关闭，主界面不能退出。");
                e.Cancel = true;
            }
        }

        private void startHyperQ_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("程序将从最近采集的运动心电图中提取静息阶段的心电图，并展示其高频部分，耗时一分钟左右。你确定要开始吗？", "提示", MessageBoxButtons.OKCancel);
            if (DialogResult.Cancel == result)
            {
                return;
            }
            partialAnalyze(FileExtractor.REST_SUFFIX, false);

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //DialogResult result = MessageBox.Show("程序将从最近采集的运动心电图中提取运动阶段的心电图，并展示其高频部分，耗时一分钟左右。你确定要开始吗？", "提示", MessageBoxButtons.OKCancel);

            RangeSetting rangeSetting = new RangeSetting();
            rangeSetting.numericUpDown1.Value = EXE_RANGE;
            rangeSetting.ShowDialog(this);

            if (DialogResult.Cancel == rangeSetting.DialogResult)
            {
                return;
            }
            EXE_RANGE = (int)rangeSetting.numericUpDown1.Value;
            Boolean needOverwrite = rangeSetting.isChanged;
            rangeSetting.Dispose();


            partialAnalyze(FileExtractor.EXERCISE_SUFFIX, needOverwrite);

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("程序将从最近采集的运动心电图中提取恢复阶段的心电图，并展示其高频部分，耗时一分钟左右。你确定要开始吗？", "提示", MessageBoxButtons.OKCancel);

            if (DialogResult.Cancel == result)
            {
                return;
            }
            partialAnalyze(FileExtractor.RECOVER_SUFFIX, false);

        }

        private void partialAnalyze(string suffix, Boolean overwrite)
        {

            string latestFile = getLatestEcgFile(ECG_TYPE.EXERCISE);
            if (latestFile.Length == 0)
            {
                return;
            }
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("文件不存在，请联系系统管理员。");
                return;
            }

            string recoverPeriodFileName = getPeroidFile(latestFile, suffix, overwrite);
            string hyperQRestPath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;
            startRestAnalyze(hyperQRestPath, recoverPeriodFileName);
        }

        private string getPeroidFile(string sourceFile, string suffix, Boolean overwrite)
        {
            FileExtractor.GetInstance.openFile(sourceFile);

            if (!FileExtractor.GetInstance.isEdanFile())
            {
                MessageBox.Show("不支持的文件格式，请联系系统管理员。");
                return "";
            }

            FileExtractor.GetInstance.getExerciseRange();

            string targetFileName = getTargetFileNameIfExists(sourceFile, suffix);
            bool alreadyHasFile = targetFileName.Length != 0;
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

            string recoverPeriodFileName = FileExtractor.GetInstance.duplicateXmlFile(sourceFile, suffix);
            FileExtractor.GetInstance.clearRedundantInfo(recoverPeriodFileName, suffix);
            FileExtractor.GetInstance.addPatientNameWithSuffix(recoverPeriodFileName, suffix);
            return recoverPeriodFileName;
        }

        private static string getTargetFileNameIfExists(string sourceFile, string suffix)
        {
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

        public String GetDefaultWebBrowserFilePath()
        {
            string _BrowserKey1 = @"Software\Clients\StartmenuInternet\";
            string _BrowserKey2 = @"\shell\open\command";

            RegistryKey _RegistryKey = Registry.CurrentUser.OpenSubKey(_BrowserKey1, false);
            if (_RegistryKey == null)
                _RegistryKey = Registry.LocalMachine.OpenSubKey(_BrowserKey1, false);
            String _Result = _RegistryKey.GetValue("").ToString();
            _RegistryKey.Close();

            _RegistryKey = Registry.LocalMachine.OpenSubKey(_BrowserKey1 + _Result + _BrowserKey2);
            _Result = _RegistryKey.GetValue("").ToString();
            _RegistryKey.Close();

            if (_Result.Contains("\""))
            {
                _Result = _Result.TrimStart('"');
                _Result = _Result.Substring(0, _Result.IndexOf('"'));
            }
            return _Result;
        }

        internal string GetSystemDefaultBrowser()
        {
            string name = string.Empty;
            RegistryKey regKey = null;

            try
            {
                //set the registry key we want to open
                regKey = Registry.ClassesRoot.OpenSubKey("HTTP\\shell\\open\\command", false);

                //get rid of the enclosing quotes
                name = regKey.GetValue(null).ToString().ToLower().Replace("" + (char)34, "");

                //check to see if the value ends with .exe (this way we can remove any command line arguments)
                if (!name.EndsWith("exe"))
                    //get rid of all command line arguments (anything after the .exe must go)
                    name = name.Substring(0, name.LastIndexOf(".exe") + 4);

            }
            catch (Exception ex)
            {
                name = string.Format("ERROR: An exception of type: {0} occurred in method: {1} in the following module: {2}", ex.GetType(), ex.TargetSite, this.GetType());
            }
            finally
            {
                //check and see if the key is still open, if so
                //then close it
                if (regKey != null)
                    regKey.Close();
            }
            //return the value
            return name;

        }
        private void UploadFile(string latestFile)
        {
            MessageBox.Show("开始上传文件", "文件上传", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            Thread.Sleep(5000);
            // HttpUploadFile("","");
            MessageBox.Show("上传文件成功", "文件上传", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

        }

        public static string HttpUploadFile(string url, string path)
        {
            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            CookieContainer cookieContainer = new CookieContainer();
            request.CookieContainer = cookieContainer;
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            string boundary = DateTime.Now.Ticks.ToString("X"); // 随机分隔线
            request.ContentType = "multipart/form-data;charset=utf-8;boundary=" + boundary;
            byte[] itemBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
            byte[] endBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
            int pos = path.LastIndexOf("\\");
            string fileName = path.Substring(pos + 1);

            //请求头部信息
            StringBuilder sbHeader = new StringBuilder(string.Format("Content-Disposition:form-data;name=\"file\";filename=\"{0}\"\r\nContent-Type:application/octet-stream\r\n\r\n", fileName));
            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(sbHeader.ToString());

            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            byte[] bArr = new byte[fs.Length];
            fs.Read(bArr, 0, bArr.Length);
            fs.Close();

            Stream postStream = request.GetRequestStream();
            postStream.Write(itemBoundaryBytes, 0, itemBoundaryBytes.Length);
            postStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);
            postStream.Write(bArr, 0, bArr.Length);
            postStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
            postStream.Close();

            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream instream = response.GetResponseStream();
            StreamReader sr = new StreamReader(instream, Encoding.UTF8);
            //返回结果网页（html）代码
            string content = sr.ReadToEnd();
            return content;
        }

        private const string URL = "https://sub.domain.com/objects.json?api_key=123";
        private const string DATA = @"{""object"":{""name"":""Name""}}";
        private const int BSP_EXERCISE_FILE_SIZE_THRESHOLD = 700 * 1024;

        private static void CreateObject()
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = DATA.Length;
            StreamWriter requestWriter = new StreamWriter(request.GetRequestStream(), System.Text.Encoding.ASCII);
            requestWriter.Write(DATA);
            requestWriter.Close();

            try
            {
                WebResponse webResponse = request.GetResponse();
                Stream webStream = webResponse.GetResponseStream();
                StreamReader responseReader = new StreamReader(webStream);
                string response = responseReader.ReadToEnd();
                Console.Out.WriteLine(response);
                responseReader.Close();
            }
            catch (Exception e)
            {
                Console.Out.WriteLine("-----------------");
                Console.Out.WriteLine(e.Message);
            }

        }

        private void UpdateNode(string latestFile)
        {
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(latestFile);


            XmlNodeList nodelistEffectiveTime = xmldoc.GetElementsByTagName("effectiveTime");

            foreach (XmlNode xdu in nodelistEffectiveTime)
            {
                XmlElement exerciseTime = xmldoc.CreateElement("exerciseTime", "hl7-org:v3");
                exerciseTime.SetAttribute("value", "180 540");
                XmlElement xeu = xdu as XmlElement;

                XmlNodeList exerciseTimes = xeu.GetElementsByTagName("exerciseTime");
                bool nodeDoesnotExist = exerciseTimes.Count == 0 || exerciseTimes == null;
                if (nodeDoesnotExist)
                {
                    xeu.AppendChild(exerciseTime);
                }
            }

            XmlNodeList nodelistSubjectDemographicPerson = xmldoc.GetElementsByTagName("subjectDemographicPerson");
            foreach (XmlNode xdu in nodelistSubjectDemographicPerson)
            {
                XmlElement xeu = xdu as XmlElement;

                XmlNodeList weights = xeu.GetElementsByTagName("weight");
                bool weightsNodeDoesnotExist = weights.Count == 0 || weights == null;
                if (weightsNodeDoesnotExist)
                {
                    XmlElement weight = xmldoc.CreateElement("weight", "hl7-org:v3");
                    weight.SetAttribute("value", "65");
                    weight.SetAttribute("unit", "kg");
                    xeu.AppendChild(weight);
                }

                XmlNodeList heights = xeu.GetElementsByTagName("height");
                bool heightsNodeDoesnotExist = heights.Count == 0 || heights == null;
                if (heightsNodeDoesnotExist)
                {
                    XmlElement height = xmldoc.CreateElement("height", "hl7-org:v3");
                    height.SetAttribute("value", "175");
                    height.SetAttribute("unit", "cm");
                    xeu.AppendChild(height);
                }
            }

            xmldoc.Save(latestFile);
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void ExportAllStressDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            handleExport(ECG_TYPE.EXERCISE);
        }

        private void ExportAllRestDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            handleExport(ECG_TYPE.REST);
        }
        private void handleExport(ECG_TYPE ecgType)
        {
            String path = this.cfg.AppSettings.Settings["FilePath"].Value;
            bool hasFilePath = path != null && path.Length > 0;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }
            string targetExcelFileName = ecgType == ECG_TYPE.EXERCISE ? "export.xlsx" : "exportRest.xlsx";
            bool hasBackLash = path.EndsWith("\\");
            DialogResult result = MessageBox.Show("数据将导出到路径:" + path + (hasBackLash ? "" : "\\") + targetExcelFileName + ",如有此文件，将被覆盖。", "提示", MessageBoxButtons.OKCancel);

            if (DialogResult.Cancel == result)
            {
                return;
            }

            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> bspFiles = null;
            if (hasFile)
            {
                if (ecgType == ECG_TYPE.EXERCISE)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length >= BSP_EXERCISE_FILE_SIZE_THRESHOLD))
                    .ToList();
                }
                else if (ecgType == ECG_TYPE.REST)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length <= BSP_EXERCISE_FILE_SIZE_THRESHOLD))
                    .ToList();
                }

            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            bool hasBspFile = bspFiles != null && bspFiles.Count > 0;

            if (!hasBspFile)
            {
                return;
            }
            if (ecgType == ECG_TYPE.EXERCISE)
            {
                exportStressBsp(targetExcelFileName, bspFiles);
            }
            else if (ecgType == ECG_TYPE.REST)
            {
                exportRestBsp(targetExcelFileName, bspFiles);
            }
        }

        private void exportRestBsp(string targetExcelFileName, List<FileInfo> bspFiles)
        {
            List<ExportExcelItemRest> excelItems = new List<ExportExcelItemRest>(1024);
            for (int i = 0; i < bspFiles.Count; i++)
            {
                FileInfo fi = null;
                try
                {
                    fi = bspFiles[i];
                    ExportExcelItemRest exportExcelItem = parseRestBspfile(fi.FullName);
                    excelItems.Add(exportExcelItem);
                }
                catch (Exception err)
                {
                    MessageBox.Show("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                        + err.Message + "innerException:" + (err.InnerException == null ? "" : err.InnerException.Message));
                }

            }
            WriteItems2File(excelItems, targetExcelFileName);
            MessageBox.Show(String.Format("导出完毕，共导出{0}条数据。", excelItems.Count));
        }

        private static int LEAD_DATA_BEGIN_PLACE = 17;
        private static int LEAD_DATA_COUNT = 13;
        private void WriteItems2File(List<ExportExcelItemRest> excelItems, string targetExcelFileName)
        {

            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.template_rest.xlsx"))
            {
                IWorkbook workbook = WorkbookFactory.Create(fsRead);
                ISheet sheet = workbook.GetSheetAt(0);
                for (int i = 0; i < excelItems.Count; i++)
                {
                    IRow row = sheet.CreateRow(3 + i);
                    row.CreateCell(0).SetCellValue(excelItems[i].Name);
                    row.CreateCell(1).SetCellValue(excelItems[i].StartTime);
                    row.CreateCell(2).SetCellValue(excelItems[i].Gender);
                    row.CreateCell(3).SetCellValue(excelItems[i].Age);
                    row.CreateCell(4).SetCellValue(excelItems[i].Height);
                    row.CreateCell(5).SetCellValue(excelItems[i].Weight);
                    row.CreateCell(6).SetCellValue("");
                    row.CreateCell(7).SetCellValue(excelItems[i].TestDuration);
                    row.CreateCell(8).SetCellValue(excelItems[i].MaxPower);
                    row.CreateCell(9).SetCellValue(excelItems[i].QrsDuration);
                    row.CreateCell(10).SetCellValue(excelItems[i].NumberOfPositives);
                    row.CreateCell(11).SetCellValue(excelItems[i].PositiveLeads);
                    row.CreateCell(12).SetCellValue(excelItems[i].NumberOfBorderLine);
                    row.CreateCell(13).SetCellValue(excelItems[i].BorderLineLeads);
                    row.CreateCell(14).SetCellValue(excelItems[i].HyperQConclusions);
                    row.CreateCell(15).SetCellValue(excelItems[i].AverageOfAllLeadsMaxVoltage);
                    row.CreateCell(16).SetCellValue(excelItems[i].SumOfAllLeadMax);
                    row.CreateCell(17).SetCellValue(excelItems[i].MaximumVoltageDifference);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 1).SetCellValue(excelItems[i].IHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 2).SetCellValue(excelItems[i].IWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 3).SetCellValue(excelItems[i].IVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 4).SetCellValue(excelItems[i].IFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 5).SetCellValue(excelItems[i].IFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 6).SetCellValue(excelItems[i].IFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 7).SetCellValue(excelItems[i].IFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 8).SetCellValue(excelItems[i].ISecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 9).SetCellValue(excelItems[i].ISecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 11).SetCellValue(excelItems[i].ISecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 12).SetCellValue(excelItems[i].IThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 13).SetCellValue(excelItems[i].IThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 1).SetCellValue(excelItems[i].IiHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 2).SetCellValue(excelItems[i].IiWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 3).SetCellValue(excelItems[i].IiVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 4).SetCellValue(excelItems[i].IiFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 5).SetCellValue(excelItems[i].IiFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 6).SetCellValue(excelItems[i].IiFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 7).SetCellValue(excelItems[i].IiFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 8).SetCellValue(excelItems[i].IiSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 9).SetCellValue(excelItems[i].IiSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 10).SetCellValue(excelItems[i].IiSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 11).SetCellValue(excelItems[i].IiSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 12).SetCellValue(excelItems[i].IiThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 13).SetCellValue(excelItems[i].IiThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 1).SetCellValue(excelItems[i].IiiHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 2).SetCellValue(excelItems[i].IiiWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 3).SetCellValue(excelItems[i].IiiVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 4).SetCellValue(excelItems[i].IiiFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 5).SetCellValue(excelItems[i].IiiFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 6).SetCellValue(excelItems[i].IiiFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 7).SetCellValue(excelItems[i].IiiFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 8).SetCellValue(excelItems[i].IiiSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 9).SetCellValue(excelItems[i].IiiSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 10).SetCellValue(excelItems[i].IiiSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 11).SetCellValue(excelItems[i].IiiSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 12).SetCellValue(excelItems[i].IiiThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 13).SetCellValue(excelItems[i].IiiThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 1).SetCellValue(excelItems[i].AvrHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 2).SetCellValue(excelItems[i].AvrWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 3).SetCellValue(excelItems[i].AvrVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 4).SetCellValue(excelItems[i].AvrFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 5).SetCellValue(excelItems[i].AvrFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 6).SetCellValue(excelItems[i].AvrFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 7).SetCellValue(excelItems[i].AvrFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 8).SetCellValue(excelItems[i].AvrSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 9).SetCellValue(excelItems[i].AvrSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 11).SetCellValue(excelItems[i].AvrSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 12).SetCellValue(excelItems[i].AvrThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 13).SetCellValue(excelItems[i].AvrThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 1).SetCellValue(excelItems[i].AvlHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 2).SetCellValue(excelItems[i].AvlWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 3).SetCellValue(excelItems[i].AvlVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 4).SetCellValue(excelItems[i].AvlFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 5).SetCellValue(excelItems[i].AvlFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 6).SetCellValue(excelItems[i].AvlFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 7).SetCellValue(excelItems[i].AvlFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 8).SetCellValue(excelItems[i].AvlSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 9).SetCellValue(excelItems[i].AvlSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 10).SetCellValue(excelItems[i].AvlSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 11).SetCellValue(excelItems[i].AvlSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 12).SetCellValue(excelItems[i].AvlThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 13).SetCellValue(excelItems[i].AvlThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 1).SetCellValue(excelItems[i].AvfHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 2).SetCellValue(excelItems[i].AvfWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 3).SetCellValue(excelItems[i].AvfVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 4).SetCellValue(excelItems[i].AvfFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 5).SetCellValue(excelItems[i].AvfFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 6).SetCellValue(excelItems[i].AvfFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 7).SetCellValue(excelItems[i].AvfFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 8).SetCellValue(excelItems[i].AvfSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 9).SetCellValue(excelItems[i].AvfSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 10).SetCellValue(excelItems[i].AvfSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 11).SetCellValue(excelItems[i].AvfSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 12).SetCellValue(excelItems[i].AvfThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 13).SetCellValue(excelItems[i].AvfThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 1).SetCellValue(excelItems[i].V1Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 2).SetCellValue(excelItems[i].V1Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 3).SetCellValue(excelItems[i].V1Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 4).SetCellValue(excelItems[i].V1FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 5).SetCellValue(excelItems[i].V1FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 6).SetCellValue(excelItems[i].V1FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 7).SetCellValue(excelItems[i].V1FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 8).SetCellValue(excelItems[i].V1SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 9).SetCellValue(excelItems[i].V1SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 10).SetCellValue(excelItems[i].V1SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 11).SetCellValue(excelItems[i].V1SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 12).SetCellValue(excelItems[i].V1ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 13).SetCellValue(excelItems[i].V1ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 1).SetCellValue(excelItems[i].V2Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 2).SetCellValue(excelItems[i].V2Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 3).SetCellValue(excelItems[i].V2Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 4).SetCellValue(excelItems[i].V2FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 5).SetCellValue(excelItems[i].V2FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 6).SetCellValue(excelItems[i].V2FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 7).SetCellValue(excelItems[i].V2FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 8).SetCellValue(excelItems[i].V2SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 9).SetCellValue(excelItems[i].V2SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 10).SetCellValue(excelItems[i].V2SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 11).SetCellValue(excelItems[i].V2SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 12).SetCellValue(excelItems[i].V2ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 13).SetCellValue(excelItems[i].V2ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 1).SetCellValue(excelItems[i].V3Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 2).SetCellValue(excelItems[i].V3Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 3).SetCellValue(excelItems[i].V3Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 4).SetCellValue(excelItems[i].V3FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 5).SetCellValue(excelItems[i].V3FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 6).SetCellValue(excelItems[i].V3FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 7).SetCellValue(excelItems[i].V3FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 8).SetCellValue(excelItems[i].V3SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 9).SetCellValue(excelItems[i].V3SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 10).SetCellValue(excelItems[i].V3SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 11).SetCellValue(excelItems[i].V3SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 12).SetCellValue(excelItems[i].V3ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 13).SetCellValue(excelItems[i].V3ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 1).SetCellValue(excelItems[i].V4Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 2).SetCellValue(excelItems[i].V4Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 3).SetCellValue(excelItems[i].V4Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 4).SetCellValue(excelItems[i].V4FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 5).SetCellValue(excelItems[i].V4FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 6).SetCellValue(excelItems[i].V4FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 7).SetCellValue(excelItems[i].V4FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 8).SetCellValue(excelItems[i].V4SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 9).SetCellValue(excelItems[i].V4SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 10).SetCellValue(excelItems[i].V4SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 11).SetCellValue(excelItems[i].V4SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 12).SetCellValue(excelItems[i].V4ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 13).SetCellValue(excelItems[i].V4ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 1).SetCellValue(excelItems[i].V5Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 2).SetCellValue(excelItems[i].V5Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 3).SetCellValue(excelItems[i].V5Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 4).SetCellValue(excelItems[i].V5FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 5).SetCellValue(excelItems[i].V5FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 6).SetCellValue(excelItems[i].V5FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 7).SetCellValue(excelItems[i].V5FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 8).SetCellValue(excelItems[i].V5SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 9).SetCellValue(excelItems[i].V5SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 10).SetCellValue(excelItems[i].V5SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 11).SetCellValue(excelItems[i].V5SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 12).SetCellValue(excelItems[i].V5ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 13).SetCellValue(excelItems[i].V5ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 1).SetCellValue(excelItems[i].V6Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 2).SetCellValue(excelItems[i].V6Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 3).SetCellValue(excelItems[i].V6Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 4).SetCellValue(excelItems[i].V6FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 5).SetCellValue(excelItems[i].V6FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 6).SetCellValue(excelItems[i].V6FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 7).SetCellValue(excelItems[i].V6FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 8).SetCellValue(excelItems[i].V6SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 9).SetCellValue(excelItems[i].V6SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 11).SetCellValue(excelItems[i].ISecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 12).SetCellValue(excelItems[i].IThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 13).SetCellValue(excelItems[i].IThirdPeakVoltageTime);
                }
                String path = this.cfg.AppSettings.Settings["FilePath"].Value;
                DirectoryInfo info = new DirectoryInfo(path);

                string fullFilePath = info.ToString() + "\\" + targetExcelFileName;
                try
                {
                    using (FileStream fs = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        workbook.Write(fs);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("我异常了，你是不是打开了目标excel文件?");
                }
            }
        }

        private void exportStressBsp(string targetExcelFileName, List<FileInfo> bspFiles)
        {
            List<ExportExcelItem> excelItems = new List<ExportExcelItem>(1024);
            for (int i = 0; i < bspFiles.Count; i++)
            {
                FileInfo fi = null;
                try
                {
                    fi = bspFiles[i];
                    ExportExcelItem exportExcelItem = parseBspfile(fi.FullName);
                    excelItems.Add(exportExcelItem);
                }
                catch (Exception err)
                {
                    MessageBox.Show("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                        + err.Message + "innerException:" + err.InnerException == null ? "" : err.InnerException.Message);
                }

            }
            WriteItems2File(excelItems, targetExcelFileName);
            MessageBox.Show(String.Format("导出完毕，共导出{0}条数据。", excelItems.Count));
        }

        private void WriteItems2File(List<ExportExcelItem> excelItems, string targetExcelFileName)
        {

            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.template.xlsx"))
            {
                IWorkbook workbook = WorkbookFactory.Create(fsRead);
                ISheet sheet = workbook.GetSheetAt(0);
                for (int i = 0; i < excelItems.Count; i++)
                {
                    // IRow row = (IRow)sheet.GetRow(2+i);
                    IRow row = sheet.CreateRow(2 + i);
                    row.CreateCell(0).SetCellValue(excelItems[i].Name);
                    row.CreateCell(1).SetCellValue(excelItems[i].StartTime);
                    row.CreateCell(2).SetCellValue(excelItems[i].Gender);
                    row.CreateCell(3).SetCellValue(excelItems[i].Age);
                    row.CreateCell(4).SetCellValue(excelItems[i].Height);
                    row.CreateCell(5).SetCellValue(excelItems[i].Weight);
                    row.CreateCell(6).SetCellValue(excelItems[i].ExerciseTime);
                    row.CreateCell(7).SetCellValue(excelItems[i].MaxHeartRate);
                    row.CreateCell(8).SetCellValue(excelItems[i].MaxHeartRatePercentage);
                    row.CreateCell(9).SetCellValue(excelItems[i].QrsDuration);
                    row.CreateCell(10).SetCellValue(excelItems[i].MaxPower);
                    row.CreateCell(4 + 7).SetCellValue(excelItems[i].PostpeakRecoveryHeartRate);
                    row.CreateCell(4 + 8).SetCellValue(excelItems[i].NumberOfPositives);
                    row.CreateCell(4 + 9).SetCellValue(excelItems[i].PositiveLeads);
                    row.CreateCell(4 + 10).SetCellValue(excelItems[i].HyperQConclusions);
                    row.CreateCell(4 + 11).SetCellValue(excelItems[i].IRelativeDeclineValue);
                    row.CreateCell(4 + 12).SetCellValue(excelItems[i].IAbsoluteDeclineValue);
                    row.CreateCell(4 + 13).SetCellValue(excelItems[i].IInitialVoltage);
                    row.CreateCell(4 + 14).SetCellValue(excelItems[i].IMaxVoltage);
                    row.CreateCell(4 + 15).SetCellValue(excelItems[i].IMaxVoltageTime);
                    row.CreateCell(4 + 16).SetCellValue(excelItems[i].IMinimumVoltage);
                    row.CreateCell(4 + 17).SetCellValue(excelItems[i].IMinimumVoltageTime);
                    row.CreateCell(4 + 18).SetCellValue(excelItems[i].IAverageVoltage);
                    row.CreateCell(4 + 19).SetCellValue(excelItems[i].IiRelativeDeclineValue);
                    row.CreateCell(4 + 20).SetCellValue(excelItems[i].IiAbsoluteDeclineValue);
                    row.CreateCell(4 + 21).SetCellValue(excelItems[i].IiInitialVoltage);
                    row.CreateCell(4 + 22).SetCellValue(excelItems[i].IiMaxVoltage);
                    row.CreateCell(4 + 23).SetCellValue(excelItems[i].IiMaxVoltageTime);
                    row.CreateCell(4 + 24).SetCellValue(excelItems[i].IiMinimumVoltage);
                    row.CreateCell(4 + 25).SetCellValue(excelItems[i].IiMinimumVoltageTime);
                    row.CreateCell(4 + 26).SetCellValue(excelItems[i].IiAverageVoltage);
                    row.CreateCell(4 + 27).SetCellValue(excelItems[i].IiiRelativeDeclineValue);
                    row.CreateCell(4 + 28).SetCellValue(excelItems[i].IiiAbsoluteDeclineValue);
                    row.CreateCell(4 + 29).SetCellValue(excelItems[i].IiiInitialVoltage);
                    row.CreateCell(4 + 30).SetCellValue(excelItems[i].IiiMaxVoltage);
                    row.CreateCell(4 + 31).SetCellValue(excelItems[i].IiiMaxVoltageTime);
                    row.CreateCell(4 + 32).SetCellValue(excelItems[i].IiiMinimumVoltage);
                    row.CreateCell(4 + 33).SetCellValue(excelItems[i].IiiMinimumVoltageTime);
                    row.CreateCell(4 + 34).SetCellValue(excelItems[i].IiiAverageVoltage);
                    row.CreateCell(4 + 35).SetCellValue(excelItems[i].AvrRelativeDeclineValue);
                    row.CreateCell(4 + 36).SetCellValue(excelItems[i].AvrAbsoluteDeclineValue);
                    row.CreateCell(4 + 37).SetCellValue(excelItems[i].AvrInitialVoltage);
                    row.CreateCell(4 + 38).SetCellValue(excelItems[i].AvrMaxVoltage);
                    row.CreateCell(4 + 39).SetCellValue(excelItems[i].AvrMaxVoltageTime);
                    row.CreateCell(4 + 40).SetCellValue(excelItems[i].AvrMinimumVoltage);
                    row.CreateCell(4 + 41).SetCellValue(excelItems[i].AvrMinimumVoltageTime);
                    row.CreateCell(4 + 42).SetCellValue(excelItems[i].AvrAverageVoltage);
                    row.CreateCell(4 + 43).SetCellValue(excelItems[i].AvlRelativeDeclineValue);
                    row.CreateCell(4 + 44).SetCellValue(excelItems[i].AvlAbsoluteDeclineValue);
                    row.CreateCell(4 + 45).SetCellValue(excelItems[i].AvlInitialVoltage);
                    row.CreateCell(4 + 46).SetCellValue(excelItems[i].AvlMaxVoltage);
                    row.CreateCell(4 + 47).SetCellValue(excelItems[i].AvlMaxVoltageTime);
                    row.CreateCell(4 + 48).SetCellValue(excelItems[i].AvlMinimumVoltage);
                    row.CreateCell(4 + 49).SetCellValue(excelItems[i].AvlMinimumVoltageTime);
                    row.CreateCell(4 + 50).SetCellValue(excelItems[i].AvlAverageVoltage);
                    row.CreateCell(4 + 51).SetCellValue(excelItems[i].AvfRelativeDeclineValue);
                    row.CreateCell(4 + 52).SetCellValue(excelItems[i].AvfAbsoluteDeclineValue);
                    row.CreateCell(4 + 53).SetCellValue(excelItems[i].AvfInitialVoltage);
                    row.CreateCell(4 + 54).SetCellValue(excelItems[i].AvfMaxVoltage);
                    row.CreateCell(4 + 55).SetCellValue(excelItems[i].AvfMaxVoltageTime);
                    row.CreateCell(4 + 56).SetCellValue(excelItems[i].AvfMinimumVoltage);
                    row.CreateCell(4 + 57).SetCellValue(excelItems[i].AvfMinimumVoltageTime);
                    row.CreateCell(4 + 58).SetCellValue(excelItems[i].AvfAverageVoltage);
                    row.CreateCell(4 + 59).SetCellValue(excelItems[i].V1RelativeDeclineValue);
                    row.CreateCell(4 + 60).SetCellValue(excelItems[i].V1AbsoluteDeclineValue);
                    row.CreateCell(4 + 61).SetCellValue(excelItems[i].V1InitialVoltage);
                    row.CreateCell(4 + 62).SetCellValue(excelItems[i].V1MaxVoltage);
                    row.CreateCell(4 + 63).SetCellValue(excelItems[i].V1MaxVoltageTime);
                    row.CreateCell(4 + 64).SetCellValue(excelItems[i].V1MinimumVoltage);
                    row.CreateCell(4 + 65).SetCellValue(excelItems[i].V1MinimumVoltageTime);
                    row.CreateCell(4 + 66).SetCellValue(excelItems[i].V1AverageVoltage);
                    row.CreateCell(4 + 67).SetCellValue(excelItems[i].V2RelativeDeclineValue);
                    row.CreateCell(4 + 68).SetCellValue(excelItems[i].V2AbsoluteDeclineValue);
                    row.CreateCell(4 + 69).SetCellValue(excelItems[i].V2InitialVoltage);
                    row.CreateCell(4 + 70).SetCellValue(excelItems[i].V2MaxVoltage);
                    row.CreateCell(4 + 71).SetCellValue(excelItems[i].V2MaxVoltageTime);
                    row.CreateCell(4 + 72).SetCellValue(excelItems[i].V2MinimumVoltage);
                    row.CreateCell(4 + 73).SetCellValue(excelItems[i].V2MinimumVoltageTime);
                    row.CreateCell(4 + 74).SetCellValue(excelItems[i].V2AverageVoltage);
                    row.CreateCell(4 + 75).SetCellValue(excelItems[i].V3RelativeDeclineValue);
                    row.CreateCell(4 + 76).SetCellValue(excelItems[i].V3AbsoluteDeclineValue);
                    row.CreateCell(4 + 77).SetCellValue(excelItems[i].V3InitialVoltage);
                    row.CreateCell(4 + 78).SetCellValue(excelItems[i].V3MaxVoltage);
                    row.CreateCell(4 + 79).SetCellValue(excelItems[i].V3MaxVoltageTime);
                    row.CreateCell(4 + 80).SetCellValue(excelItems[i].V3MinimumVoltage);
                    row.CreateCell(4 + 81).SetCellValue(excelItems[i].V3MinimumVoltageTime);
                    row.CreateCell(4 + 82).SetCellValue(excelItems[i].V3AverageVoltage);
                    row.CreateCell(4 + 83).SetCellValue(excelItems[i].V4RelativeDeclineValue);
                    row.CreateCell(4 + 84).SetCellValue(excelItems[i].V4AbsoluteDeclineValue);
                    row.CreateCell(4 + 85).SetCellValue(excelItems[i].V4InitialVoltage);
                    row.CreateCell(4 + 86).SetCellValue(excelItems[i].V4MaxVoltage);
                    row.CreateCell(4 + 87).SetCellValue(excelItems[i].V4MaxVoltageTime);
                    row.CreateCell(4 + 88).SetCellValue(excelItems[i].V4MinimumVoltage);
                    row.CreateCell(4 + 89).SetCellValue(excelItems[i].V4MinimumVoltageTime);
                    row.CreateCell(4 + 90).SetCellValue(excelItems[i].V4AverageVoltage);
                    row.CreateCell(4 + 91).SetCellValue(excelItems[i].V5RelativeDeclineValue);
                    row.CreateCell(4 + 92).SetCellValue(excelItems[i].V5AbsoluteDeclineValue);
                    row.CreateCell(4 + 93).SetCellValue(excelItems[i].V5InitialVoltage);
                    row.CreateCell(4 + 94).SetCellValue(excelItems[i].V5MaxVoltage);
                    row.CreateCell(4 + 95).SetCellValue(excelItems[i].V5MaxVoltageTime);
                    row.CreateCell(4 + 96).SetCellValue(excelItems[i].V5MinimumVoltage);
                    row.CreateCell(4 + 97).SetCellValue(excelItems[i].V5MinimumVoltageTime);
                    row.CreateCell(4 + 98).SetCellValue(excelItems[i].V5AverageVoltage);
                    row.CreateCell(4 + 99).SetCellValue(excelItems[i].V6RelativeDeclineValue);
                    row.CreateCell(4 + 100).SetCellValue(excelItems[i].V6AbsoluteDeclineValue);
                    row.CreateCell(4 + 101).SetCellValue(excelItems[i].V6InitialVoltage);
                    row.CreateCell(4 + 102).SetCellValue(excelItems[i].V6MaxVoltage);
                    row.CreateCell(4 + 103).SetCellValue(excelItems[i].V6MaxVoltageTime);
                    row.CreateCell(4 + 104).SetCellValue(excelItems[i].V6MinimumVoltage);
                    row.CreateCell(4 + 105).SetCellValue(excelItems[i].V6MinimumVoltageTime);
                    row.CreateCell(4 + 106).SetCellValue(excelItems[i].V6AverageVoltage);
                }
                String path = this.cfg.AppSettings.Settings["FilePath"].Value;
                DirectoryInfo info = new DirectoryInfo(path);

                string fullFilePath = info.ToString() + "\\" + targetExcelFileName;
                try
                {
                    using (FileStream fs = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        workbook.Write(fs);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("我异常了，你是不是打开了目标excel文件?");
                }
            }
        }

        private ExportExcelItemRest parseRestBspfile(string fullName)
        {
            ExportExcelItemRest exportExcelItemRest = new ExportExcelItemRest();
            string contents = File.ReadAllText(fullName);
            contents = contents.Replace("NaN", "0");
            BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = DeSerializer<BspUniform1.bspFileFormat.HyperQTest>(contents);
            exportExcelItemRest.Name = hyperQRestTest.PatientInfos.PatientInfo.FirstName.val;
            exportExcelItemRest.StartTime = hyperQRestTest.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
            exportExcelItemRest.Gender = hyperQRestTest.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
            DateTime dt = DateTime.Parse(hyperQRestTest.PatientInfos.PatientInfo.BirthDate.val);
            string age = PublicClass.CalculationDate.calculationDate(dt, DateTime.Now);
            exportExcelItemRest.Age = age;
            exportExcelItemRest.Height = hyperQRestTest.PatientInfos.PatientInfo.Height.val.ToString();
            exportExcelItemRest.Weight = hyperQRestTest.PatientInfos.PatientInfo.Weight.val.ToString();
            exportExcelItemRest.TestDuration = hyperQRestTest.getDuration();
            exportExcelItemRest.QrsDuration = hyperQRestTest.getQrsDuration();
            exportExcelItemRest.MaxPower = hyperQRestTest.getMaxPower();
            exportExcelItemRest.NumberOfPositives = hyperQRestTest.getNumberOfPositives().ToString();
            exportExcelItemRest.PositiveLeads = hyperQRestTest.getPostiveLeadsName();
            exportExcelItemRest.NumberOfBorderLine = hyperQRestTest.getNumberOfBorderLine().ToString();
            exportExcelItemRest.BorderLineLeads = hyperQRestTest.getBorderLineLeads();
            exportExcelItemRest.NoiseLeads = hyperQRestTest.getNoiseLeads();
            exportExcelItemRest.HyperQConclusions = hyperQRestTest.getHyperQConclusions();
            exportExcelItemRest.AverageOfAllLeadsMaxVoltage = hyperQRestTest.getAverageOfAllLeadsMaxVoltage();
            exportExcelItemRest.SumOfAllLeadMax = hyperQRestTest.getAccumulationOfAllLeadMax();
            exportExcelItemRest.MaximumVoltageDifference = hyperQRestTest.getMaximumVoltageDifference();

            exportExcelItemRest.IHfmi = hyperQRestTest.getHfmi(LeadName.I);
            exportExcelItemRest.IWaveform = hyperQRestTest.getWaveform(LeadName.I);
            exportExcelItemRest.IVoltage = hyperQRestTest.getVoltage(LeadName.I);
            exportExcelItemRest.IFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.I);
            exportExcelItemRest.IFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.I);
            exportExcelItemRest.IFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.I);
            exportExcelItemRest.IFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.I);
            exportExcelItemRest.ISecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.I);
            exportExcelItemRest.ISecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.I);
            exportExcelItemRest.ISecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.I);
            exportExcelItemRest.ISecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.I);
            exportExcelItemRest.IThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.I);
            exportExcelItemRest.IThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.I);

            exportExcelItemRest.IiHfmi = hyperQRestTest.getHfmi(LeadName.II);
            exportExcelItemRest.IiWaveform = hyperQRestTest.getWaveform(LeadName.II);
            exportExcelItemRest.IiVoltage = hyperQRestTest.getVoltage(LeadName.II);
            exportExcelItemRest.IiFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.II);
            exportExcelItemRest.IiFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.II);
            exportExcelItemRest.IiFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.II);
            exportExcelItemRest.IiFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.II);
            exportExcelItemRest.IiSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.II);
            exportExcelItemRest.IiSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.II);
            exportExcelItemRest.IiSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.II);
            exportExcelItemRest.IiSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.II);
            exportExcelItemRest.IiThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.II);
            exportExcelItemRest.IiThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.II);

            exportExcelItemRest.IiiHfmi = hyperQRestTest.getHfmi(LeadName.III);
            exportExcelItemRest.IiiWaveform = hyperQRestTest.getWaveform(LeadName.III);
            exportExcelItemRest.IiiVoltage = hyperQRestTest.getVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.III);
            exportExcelItemRest.IiiFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.III);
            exportExcelItemRest.IiiSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.III);
            exportExcelItemRest.IiiSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.III);
            exportExcelItemRest.IiiSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.III);
            exportExcelItemRest.IiiSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.III);
            exportExcelItemRest.IiiThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.III);
            exportExcelItemRest.IiiThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.III);

            exportExcelItemRest.AvrHfmi = hyperQRestTest.getHfmi(LeadName.aVR);
            exportExcelItemRest.AvrWaveform = hyperQRestTest.getWaveform(LeadName.aVR);
            exportExcelItemRest.AvrVoltage = hyperQRestTest.getVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVR);
            exportExcelItemRest.AvrSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVR);
            exportExcelItemRest.AvrSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVR);
            exportExcelItemRest.AvrThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVR);

            exportExcelItemRest.AvlHfmi = hyperQRestTest.getHfmi(LeadName.aVL);
            exportExcelItemRest.AvlWaveform = hyperQRestTest.getWaveform(LeadName.aVL);
            exportExcelItemRest.AvlVoltage = hyperQRestTest.getVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVL);
            exportExcelItemRest.AvlSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVL);
            exportExcelItemRest.AvlSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVL);
            exportExcelItemRest.AvlThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVL);

            exportExcelItemRest.AvfHfmi = hyperQRestTest.getHfmi(LeadName.aVF);
            exportExcelItemRest.AvfWaveform = hyperQRestTest.getWaveform(LeadName.aVF);
            exportExcelItemRest.AvfVoltage = hyperQRestTest.getVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVF);
            exportExcelItemRest.AvfSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVF);
            exportExcelItemRest.AvfSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVF);
            exportExcelItemRest.AvfThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVF);

            exportExcelItemRest.V1Hfmi = hyperQRestTest.getHfmi(LeadName.V1);
            exportExcelItemRest.V1Waveform = hyperQRestTest.getWaveform(LeadName.V1);
            exportExcelItemRest.V1Voltage = hyperQRestTest.getVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V1);
            exportExcelItemRest.V1FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V1);
            exportExcelItemRest.V1SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V1);
            exportExcelItemRest.V1SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V1);
            exportExcelItemRest.V1SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V1);
            exportExcelItemRest.V1SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V1);
            exportExcelItemRest.V1ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V1);
            exportExcelItemRest.V1ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V1);

            exportExcelItemRest.V2Hfmi = hyperQRestTest.getHfmi(LeadName.V2);
            exportExcelItemRest.V2Waveform = hyperQRestTest.getWaveform(LeadName.V2);
            exportExcelItemRest.V2Voltage = hyperQRestTest.getVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V2);
            exportExcelItemRest.V2FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V2);
            exportExcelItemRest.V2SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V2);
            exportExcelItemRest.V2SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V2);
            exportExcelItemRest.V2SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V2);
            exportExcelItemRest.V2SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V2);
            exportExcelItemRest.V2ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V2);
            exportExcelItemRest.V2ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V2);

            exportExcelItemRest.V3Hfmi = hyperQRestTest.getHfmi(LeadName.V3);
            exportExcelItemRest.V3Waveform = hyperQRestTest.getWaveform(LeadName.V3);
            exportExcelItemRest.V3Voltage = hyperQRestTest.getVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V3);
            exportExcelItemRest.V3FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V3);
            exportExcelItemRest.V3SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V3);
            exportExcelItemRest.V3SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V3);
            exportExcelItemRest.V3SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V3);
            exportExcelItemRest.V3SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V3);
            exportExcelItemRest.V3ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V3);
            exportExcelItemRest.V3ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V3);

            exportExcelItemRest.V4Hfmi = hyperQRestTest.getHfmi(LeadName.V4);
            exportExcelItemRest.V4Waveform = hyperQRestTest.getWaveform(LeadName.V4);
            exportExcelItemRest.V4Voltage = hyperQRestTest.getVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V4);
            exportExcelItemRest.V4FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V4);
            exportExcelItemRest.V4SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V4);
            exportExcelItemRest.V4SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V4);
            exportExcelItemRest.V4SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V4);
            exportExcelItemRest.V4SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V4);
            exportExcelItemRest.V4ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V4);
            exportExcelItemRest.V4ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V4);

            exportExcelItemRest.V5Hfmi = hyperQRestTest.getHfmi(LeadName.V5);
            exportExcelItemRest.V5Waveform = hyperQRestTest.getWaveform(LeadName.V5);
            exportExcelItemRest.V5Voltage = hyperQRestTest.getVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V5);
            exportExcelItemRest.V5FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V5);
            exportExcelItemRest.V5SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V5);
            exportExcelItemRest.V5SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V5);
            exportExcelItemRest.V5SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V5);
            exportExcelItemRest.V5SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V5);
            exportExcelItemRest.V5ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V5);
            exportExcelItemRest.V5ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V5);

            exportExcelItemRest.V6Hfmi = hyperQRestTest.getHfmi(LeadName.V6);
            exportExcelItemRest.V6Waveform = hyperQRestTest.getWaveform(LeadName.V6);
            exportExcelItemRest.V6Voltage = hyperQRestTest.getVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V6);
            exportExcelItemRest.V6FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V6);
            exportExcelItemRest.V6SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V6);
            exportExcelItemRest.V6SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V6);
            exportExcelItemRest.V6SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V6);
            exportExcelItemRest.V6SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V6);
            exportExcelItemRest.V6ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V6);
            exportExcelItemRest.V6ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V6);

            return exportExcelItemRest;
        }

        public ExportExcelItem parseBspfile(string fullName)
        {
            ExportExcelItem exportExcelItem = new ExportExcelItem();
            string contents = File.ReadAllText(fullName);
            contents = contents.Replace("NaN", "0");
            HyperQTest hyperQTest = DeSerializer<HyperQTest>(contents);
            exportExcelItem.Name = hyperQTest.PatientInfos.PatientInfo.FirstName.val;
            exportExcelItem.StartTime = hyperQTest.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
            exportExcelItem.Gender = hyperQTest.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
            DateTime dt = DateTime.Parse(hyperQTest.PatientInfos.PatientInfo.BirthDate.val);
            string age = PublicClass.CalculationDate.calculationDate(dt, DateTime.Now);
            exportExcelItem.Age = age;
            exportExcelItem.Height = hyperQTest.PatientInfos.PatientInfo.Height.val.ToString();
            exportExcelItem.Weight = hyperQTest.PatientInfos.PatientInfo.Weight.val.ToString();
            exportExcelItem.ExerciseTime = hyperQTest.getExerciseTime();
            exportExcelItem.MaxHeartRate = hyperQTest.getMaxHeartRate();
            exportExcelItem.MaxHeartRatePercentage = hyperQTest.getMaxHeartRatePercentage(int.Parse(age));
            exportExcelItem.PostpeakRecoveryHeartRate = hyperQTest.getPostpeakRecoveryHeartRate();
            exportExcelItem.QrsDuration = hyperQTest.getQrsDuration();
            exportExcelItem.MaxPower = hyperQTest.getMaxPower();
            exportExcelItem.NumberOfPositives = hyperQTest.getNumberOfPositives();
            exportExcelItem.PositiveLeads = hyperQTest.getPositiveLeads();

            exportExcelItem.BorderLeads = hyperQTest.getBorderLeads();
            exportExcelItem.NoiseLeads = hyperQTest.getNoiseLeads();

            exportExcelItem.HyperQConclusions = hyperQTest.getHyperQConclusions();

            exportExcelItem.IRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.I);
            exportExcelItem.IAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.I);
            exportExcelItem.IInitialVoltage = hyperQTest.getInitialVoltage(LeadName.I);
            exportExcelItem.IMaxVoltage = hyperQTest.getMaxVoltage(LeadName.I);
            exportExcelItem.IMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.I);
            exportExcelItem.IMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.I);
            exportExcelItem.IMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.I);
            exportExcelItem.IAverageVoltage = hyperQTest.getAverageVoltage(LeadName.I);

            exportExcelItem.IiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.II);
            exportExcelItem.IiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.II);
            exportExcelItem.IiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.II);
            exportExcelItem.IiMaxVoltage = hyperQTest.getMaxVoltage(LeadName.II);
            exportExcelItem.IiMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.II);
            exportExcelItem.IiMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.II);
            exportExcelItem.IiMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.II);
            exportExcelItem.IiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.II);

            exportExcelItem.IiiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.III);
            exportExcelItem.IiiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.III);
            exportExcelItem.IiiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.III);
            exportExcelItem.IiiMaxVoltage = hyperQTest.getMaxVoltage(LeadName.III);
            exportExcelItem.IiiMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.III);
            exportExcelItem.IiiMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.III);
            exportExcelItem.IiiMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.III);
            exportExcelItem.IiiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.III);

            exportExcelItem.AvlRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVL);
            exportExcelItem.AvlAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVL);
            exportExcelItem.AvlInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVL);
            exportExcelItem.AvlMaxVoltage = hyperQTest.getMaxVoltage(LeadName.aVL);
            exportExcelItem.AvlMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.aVL);
            exportExcelItem.AvlMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.aVL);
            exportExcelItem.AvlMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.aVL);
            exportExcelItem.AvlAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVL);

            exportExcelItem.AvrRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVR);
            exportExcelItem.AvrAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVR);
            exportExcelItem.AvrInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVR);
            exportExcelItem.AvrMaxVoltage = hyperQTest.getMaxVoltage(LeadName.aVR);
            exportExcelItem.AvrMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.aVR);
            exportExcelItem.AvrMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.aVR);
            exportExcelItem.AvrMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.aVR);
            exportExcelItem.AvrAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVR);

            exportExcelItem.AvfRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVF);
            exportExcelItem.AvfAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVF);
            exportExcelItem.AvfInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVF);
            exportExcelItem.AvfMaxVoltage = hyperQTest.getMaxVoltage(LeadName.aVF);
            exportExcelItem.AvfMaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.aVF);
            exportExcelItem.AvfMinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.aVF);
            exportExcelItem.AvfMinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.aVF);
            exportExcelItem.AvfAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVF);

            exportExcelItem.V1RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V1);
            exportExcelItem.V1AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V1);
            exportExcelItem.V1InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V1);
            exportExcelItem.V1MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V1);
            exportExcelItem.V1MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V1);
            exportExcelItem.V1MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V1);
            exportExcelItem.V1MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V1);
            exportExcelItem.V1AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V1);

            exportExcelItem.V2RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V2);
            exportExcelItem.V2AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V2);
            exportExcelItem.V2InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V2);
            exportExcelItem.V2MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V2);
            exportExcelItem.V2MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V2);
            exportExcelItem.V2MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V2);
            exportExcelItem.V2MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V2);
            exportExcelItem.V2AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V2);

            exportExcelItem.V3RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V3);
            exportExcelItem.V3AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V3);
            exportExcelItem.V3InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V3);
            exportExcelItem.V3MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V3);
            exportExcelItem.V3MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V3);
            exportExcelItem.V3MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V3);
            exportExcelItem.V3MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V3);
            exportExcelItem.V3AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V3);

            exportExcelItem.V4RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V4);
            exportExcelItem.V4AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V4);
            exportExcelItem.V4InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V4);
            exportExcelItem.V4MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V4);
            exportExcelItem.V4MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V4);
            exportExcelItem.V4MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V4);
            exportExcelItem.V4MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V4);
            exportExcelItem.V4AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V4);

            exportExcelItem.V5RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V5);
            exportExcelItem.V5AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V5);
            exportExcelItem.V5InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V5);
            exportExcelItem.V5MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V5);
            exportExcelItem.V5MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V5);
            exportExcelItem.V5MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V5);
            exportExcelItem.V5MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V5);
            exportExcelItem.V5AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V5);

            exportExcelItem.V6RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V6);
            exportExcelItem.V6AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V6);
            exportExcelItem.V6InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V6);
            exportExcelItem.V6MaxVoltage = hyperQTest.getMaxVoltage(LeadName.V6);
            exportExcelItem.V6MaxVoltageTime = hyperQTest.getMaxVoltageTime(LeadName.V6);
            exportExcelItem.V6MinimumVoltage = hyperQTest.getMinimumVoltage(LeadName.V6);
            exportExcelItem.V6MinimumVoltageTime = hyperQTest.getMinimumVoltageTime(LeadName.V6);
            exportExcelItem.V6AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V6);

            return exportExcelItem;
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


        private void CopyResource2File(string target)
        {
            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.template.xlsx"))
            {
                using (FileStream fdWrite = new FileStream(target, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[1024 * 1024 * 1];
                    int bytesRead = 0;
                    do
                    {
                        bytesRead = fsRead.Read(buffer, 0, buffer.Length);
                        fdWrite.Write(buffer, 0, bytesRead);
                    } while (bytesRead > 0);
                }
            }
        }

        private void clearExportedXlxsFile()
        {

        }

        private void listDirectory(string path)
        {
            DirectoryInfo theFolder = new DirectoryInfo(@path);
            foreach (FileInfo NextFile in theFolder.GetFiles())
            {
                try
                {
                    NextFile.CopyTo(@"D:\bsp_backup\cover\" + NextFile.Name);
                }
                catch (Exception e)
                {
                    continue;
                }
            }

            foreach (DirectoryInfo NextFolder in theFolder.GetDirectories())
            {
                listDirectory(NextFolder.FullName);
            }
        }

        private void 批量分析静息ToolStripMenuItem_Click(object sender, EventArgs e)
        {


            DialogResult result = MessageBox.Show("程序将从最近采集的运动心电图中提取静息阶段的心电图，并展示其高频部分，耗时N分钟左右。你确定要开始吗？", "提示", MessageBoxButtons.OKCancel);
            if (DialogResult.Cancel == result)
            {
                return;
            }
            partialAnalyzeBat(FileExtractor.REST_SUFFIX, false);
        }

        private void partialAnalyzeBat(string suffix, Boolean overwrite)
        {
            string path = @"D:\exe2Rest";

            DirectoryInfo dirInfo = new DirectoryInfo(path);
            FileInfo[] files = dirInfo.GetFiles();

            for (int i = 0; i < files.Length; i++)
            {
                string recoverPeriodFileName = getPeroidFile(files[i].FullName, suffix, overwrite);
                string hyperQRestPath = @"C:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\HyperQAnalysisRest.exe";
                startRestAnalyze(hyperQRestPath, recoverPeriodFileName);
            }


        }

        private void batchAnalyseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BatchAnalyzer batchAnalyzer = new BatchAnalyzer();
            batchAnalyzer.ShowDialog();

        }

        private void RestDataReAnalyzeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Hi");
            RestReAnalyzer restReAnalyzer = new RestReAnalyzer();
            restReAnalyzer.ShowDialog();
        }

        public void toggleShowToolBox(bool show)
        {
            this.showToolbox.Checked = show;
        }

        private void showToolbox_CheckedChanged(object sender, EventArgs e)
        {
            if(this.acdResultForm == null)
            {
                return;
            }
            // convert sender to checkbox
            CheckBox cb = sender as CheckBox;
            if (cb.Checked)
            {
                this.acdResultForm.Show();
            }
            else
            {
                this.acdResultForm.Hide();
            }
        }
    }
}
