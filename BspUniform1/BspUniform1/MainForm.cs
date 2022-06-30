using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Net;
using System.Threading;
using Microsoft.Win32;
using System.Reflection;
using System.Xml.Serialization;
using BspUniform1.bspFileFormat;
using NPOI.SS.UserModel;

namespace BspUniform1
{
    public partial class MainForm : Form
    {

        private string BoyingExeFileName = "TeleECGU.exe";
        private string EdanExeFileName = "ECG Workstation.exe";


        private const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        private const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;

        public static int EXE_RANGE = 180;

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public MainForm()
        {
            InitializeComponent();
        }

        private string getExeFileName()
        {
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"].Value;
            if (exeFile == null || exeFile.Length == 0)
            {
                return "NONE";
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
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = exeFile; //启动的程序路径
            pro.Start();
        }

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

            waitWhenFileLocked(latestFile);

            ECG_TYPE ecgType = getFileType(latestFile);
            if (ecgType == ECG_TYPE.REST)
            {
                startRestAnalyze(hyperQRestPath, latestFile);
            }
            else if(ecgType == ECG_TYPE.EXERCISE)
            {
                startStressAnalyze(hyperqExePath, latestFile);
            }
            else
            {
                MessageBox.Show("Something is wrong if you see me.");
            }

        }
        private void startStressAnalyze(string hyperQStressPath, string targetFile)
        {
            bool isEdan = getExeFileName().Contains("edan");
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(hyperQStressPath);
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressPath; //启动的程序路径
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (isEdan ? " -edan -p -h " : " -bio ") + "\"" + targetFile + "\"";
            killProcess("HyperQAnalysis.exe");
            pro.Start();
            pro.WaitForExit();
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
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = "edan_boying_hq.exe"; //启动的程序路径
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (" -i ")  + targetFile + " -t " + @".\template.xml" + " -o " + @".\HyperQAnalysisRest.exe ";
            killProcess("HyperQAnalysisRest.exe");
            pro.Start();
            pro.WaitForExit();
        }

        private void killProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }

        private ECG_TYPE getFileType(string latestFile)
        {
            FileInfo fileInfo = new FileInfo(latestFile);
            if(!fileInfo.Exists)
            {
                MessageBox.Show("The file doesn't exist. Please check it.");
                return ECG_TYPE.ALL;
            }

            if(fileInfo.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
            {
                return ECG_TYPE.EXERCISE;
            }

            if(fileInfo.Length < THRESHOLD_OF_EXE_ECG_FILE_SIZE && fileInfo.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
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

        private string getLatestEcgFile(ECG_TYPE type)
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
            if(type == ECG_TYPE.EXERCISE)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            } 
            else if(type == ECG_TYPE.REST)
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


            if(files == null || files.Count == 0)
            {
                return "";
            }
            FileInfo newestFile = files.OrderBy(n => n.LastWriteTime).Last();
            return newestFile.FullName;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if(isAdmin(Program.currentUser))
            {
                this.startSetting.Enabled = true;
            }
            else
            {
                this.startSetting.Enabled = false;
            }
            if(this.cfg.AppSettings.Settings["FilePath"] == null )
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
            partialAnalyze(FileExtractor.REST_SUFFIX,false);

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
                if(overwrite)
                {
                    FileInfo f = new FileInfo(targetFileName);
                    f.Delete();
                }else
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

        private void ExportAllDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String path = this.cfg.AppSettings.Settings["FilePath"].Value;
            bool hasFilePath = path != null && path.Length > 0;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }
            string targetExcelFileName = "export.xlsx";
            bool hasBackLash = path.EndsWith("\\");
            DialogResult result = MessageBox.Show("数据将导出到路径:"+path+ ( hasBackLash ? "":"\\") + targetExcelFileName + ",如有此文件，将被覆盖。", "提示", MessageBoxButtons.OKCancel);

            if (DialogResult.Cancel == result)
            {
                return;
            }

            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> bspFiles = null;
            if (hasFile)
            {
                bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .ToList();
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            bool hasBspFile = bspFiles != null && bspFiles.Count > 0;
            if (hasBspFile)
            {
                List<ExportExcelItem> excelItems = new List<ExportExcelItem>(128);
                for(int i = 0; i < bspFiles.Count; i ++)
                {
                    FileInfo fi = null;
                    try
                    {
                        fi = bspFiles[i];
                        ExportExcelItem exportExcelItem = parseBspfile(fi.FullName);
                        excelItems.Add(exportExcelItem);
                    }catch (Exception err)
                    {
                        MessageBox.Show("文件："+ fi.FullName+"存在问题。未能导出，确定后继续。错误消息：" 
                            + err.Message + "innerException:" + err.InnerException == null ? "": err.InnerException.Message);
                    }

                }
                WriteItems2File(excelItems, targetExcelFileName);
                MessageBox.Show(String.Format("导出完毕，共导出{0}条数据。", excelItems.Count));
            }
        }

        private void WriteItems2File(List<ExportExcelItem> excelItems, string targetExcelFileName)
        {

            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.template.xlsx"))
            {
                IWorkbook workbook = WorkbookFactory.Create(fsRead);
                ISheet sheet = workbook.GetSheetAt(0);
                for(int i = 0; i< excelItems.Count; i++ )
                {
                    // IRow row = (IRow)sheet.GetRow(2+i);
                    IRow row = sheet.CreateRow(2 + i);
                    row.CreateCell(0).SetCellValue(excelItems[i].Name);
                    row.CreateCell(1).SetCellValue(excelItems[i].Gender);
                    row.CreateCell(2).SetCellValue(excelItems[i].Age);
                    row.CreateCell(3).SetCellValue(excelItems[i].Height);
                    row.CreateCell(4).SetCellValue(excelItems[i].Weight);
                    row.CreateCell(5).SetCellValue(excelItems[i].ExerciseTime);
                    row.CreateCell(6).SetCellValue(excelItems[i].MaxHeartRate);
                    row.CreateCell(7).SetCellValue(excelItems[i].MaxHeartRatePercentage);
                    row.CreateCell(8).SetCellValue(excelItems[i].QrsDuration);
                    row.CreateCell(9).SetCellValue(excelItems[i].MaxPower); 
                    row.CreateCell(3 + 7).SetCellValue(excelItems[i].PostpeakRecoveryHeartRate);
                    row.CreateCell(3 + 8).SetCellValue(excelItems[i].NumberOfPositives);
                    row.CreateCell(3 + 9).SetCellValue(excelItems[i].PositiveLeads);
                    row.CreateCell(3 + 10).SetCellValue(excelItems[i].HyperQConclusions);
                    row.CreateCell(3 + 11).SetCellValue(excelItems[i].IRelativeDeclineValue);
                    row.CreateCell(3 + 12).SetCellValue(excelItems[i].IAbsoluteDeclineValue);
                    row.CreateCell(3 + 13).SetCellValue(excelItems[i].IInitialVoltage);
                    row.CreateCell(3 + 14).SetCellValue(excelItems[i].IMaxVoltage);
                    row.CreateCell(3 + 15).SetCellValue(excelItems[i].IMaxVoltageTime);
                    row.CreateCell(3 + 16).SetCellValue(excelItems[i].IMinimumVoltage);
                    row.CreateCell(3 + 17).SetCellValue(excelItems[i].IMinimumVoltageTime);
                    row.CreateCell(3 + 18).SetCellValue(excelItems[i].IAverageVoltage);
                    row.CreateCell(3 + 19).SetCellValue(excelItems[i].IiRelativeDeclineValue);
                    row.CreateCell(3 + 20).SetCellValue(excelItems[i].IiAbsoluteDeclineValue);
                    row.CreateCell(3 + 21).SetCellValue(excelItems[i].IiInitialVoltage);
                    row.CreateCell(3 + 22).SetCellValue(excelItems[i].IiMaxVoltage);
                    row.CreateCell(3 + 23).SetCellValue(excelItems[i].IiMaxVoltageTime);
                    row.CreateCell(3 + 24).SetCellValue(excelItems[i].IiMinimumVoltage);
                    row.CreateCell(3 + 25).SetCellValue(excelItems[i].IiMinimumVoltageTime);
                    row.CreateCell(3 + 26).SetCellValue(excelItems[i].IiAverageVoltage);
                    row.CreateCell(3 + 27).SetCellValue(excelItems[i].IiiRelativeDeclineValue);
                    row.CreateCell(3 + 28).SetCellValue(excelItems[i].IiiAbsoluteDeclineValue);
                    row.CreateCell(3 + 29).SetCellValue(excelItems[i].IiiInitialVoltage);
                    row.CreateCell(3 + 30).SetCellValue(excelItems[i].IiiMaxVoltage);
                    row.CreateCell(3 + 31).SetCellValue(excelItems[i].IiiMaxVoltageTime);
                    row.CreateCell(3 + 32).SetCellValue(excelItems[i].IiiMinimumVoltage);
                    row.CreateCell(3 + 33).SetCellValue(excelItems[i].IiiMinimumVoltageTime);
                    row.CreateCell(3 + 34).SetCellValue(excelItems[i].IiiAverageVoltage);
                    row.CreateCell(3 + 35).SetCellValue(excelItems[i].AvrRelativeDeclineValue);
                    row.CreateCell(3 + 36).SetCellValue(excelItems[i].AvrAbsoluteDeclineValue);
                    row.CreateCell(3 + 37).SetCellValue(excelItems[i].AvrInitialVoltage);
                    row.CreateCell(3 + 38).SetCellValue(excelItems[i].AvrMaxVoltage);
                    row.CreateCell(3 + 39).SetCellValue(excelItems[i].AvrMaxVoltageTime);
                    row.CreateCell(3 + 40).SetCellValue(excelItems[i].AvrMinimumVoltage);
                    row.CreateCell(3 + 41).SetCellValue(excelItems[i].AvrMinimumVoltageTime);
                    row.CreateCell(3 + 42).SetCellValue(excelItems[i].AvrAverageVoltage);
                    row.CreateCell(3 + 43).SetCellValue(excelItems[i].AvlRelativeDeclineValue);
                    row.CreateCell(3 + 44).SetCellValue(excelItems[i].AvlAbsoluteDeclineValue);
                    row.CreateCell(3 + 45).SetCellValue(excelItems[i].AvlInitialVoltage);
                    row.CreateCell(3 + 46).SetCellValue(excelItems[i].AvlMaxVoltage);
                    row.CreateCell(3 + 47).SetCellValue(excelItems[i].AvlMaxVoltageTime);
                    row.CreateCell(3 + 48).SetCellValue(excelItems[i].AvlMinimumVoltage);
                    row.CreateCell(3 + 49).SetCellValue(excelItems[i].AvlMinimumVoltageTime);
                    row.CreateCell(3 + 50).SetCellValue(excelItems[i].AvlAverageVoltage);
                    row.CreateCell(3 + 51).SetCellValue(excelItems[i].AvfRelativeDeclineValue);
                    row.CreateCell(3 + 52).SetCellValue(excelItems[i].AvfAbsoluteDeclineValue);
                    row.CreateCell(3 + 53).SetCellValue(excelItems[i].AvfInitialVoltage);
                    row.CreateCell(3 + 54).SetCellValue(excelItems[i].AvfMaxVoltage);
                    row.CreateCell(3 + 55).SetCellValue(excelItems[i].AvfMaxVoltageTime);
                    row.CreateCell(3 + 56).SetCellValue(excelItems[i].AvfMinimumVoltage);
                    row.CreateCell(3 + 57).SetCellValue(excelItems[i].AvfMinimumVoltageTime);
                    row.CreateCell(3 + 58).SetCellValue(excelItems[i].AvfAverageVoltage);
                    row.CreateCell(3 + 59).SetCellValue(excelItems[i].V1RelativeDeclineValue);
                    row.CreateCell(3 + 60).SetCellValue(excelItems[i].V1AbsoluteDeclineValue);
                    row.CreateCell(3 + 61).SetCellValue(excelItems[i].V1InitialVoltage);
                    row.CreateCell(3 + 62).SetCellValue(excelItems[i].V1MaxVoltage);
                    row.CreateCell(3 + 63).SetCellValue(excelItems[i].V1MaxVoltageTime);
                    row.CreateCell(3 + 64).SetCellValue(excelItems[i].V1MinimumVoltage);
                    row.CreateCell(3 + 65).SetCellValue(excelItems[i].V1MinimumVoltageTime);
                    row.CreateCell(3 + 66).SetCellValue(excelItems[i].V1AverageVoltage);
                    row.CreateCell(3 + 67).SetCellValue(excelItems[i].V2RelativeDeclineValue);
                    row.CreateCell(3 + 68).SetCellValue(excelItems[i].V2AbsoluteDeclineValue);
                    row.CreateCell(3 + 69).SetCellValue(excelItems[i].V2InitialVoltage);
                    row.CreateCell(3 + 70).SetCellValue(excelItems[i].V2MaxVoltage);
                    row.CreateCell(3 + 71).SetCellValue(excelItems[i].V2MaxVoltageTime);
                    row.CreateCell(3 + 72).SetCellValue(excelItems[i].V2MinimumVoltage);
                    row.CreateCell(3 + 73).SetCellValue(excelItems[i].V2MinimumVoltageTime);
                    row.CreateCell(3 + 74).SetCellValue(excelItems[i].V2AverageVoltage);
                    row.CreateCell(3 + 75).SetCellValue(excelItems[i].V3RelativeDeclineValue);
                    row.CreateCell(3 + 76).SetCellValue(excelItems[i].V3AbsoluteDeclineValue);
                    row.CreateCell(3 + 77).SetCellValue(excelItems[i].V3InitialVoltage);
                    row.CreateCell(3 + 78).SetCellValue(excelItems[i].V3MaxVoltage);
                    row.CreateCell(3 + 79).SetCellValue(excelItems[i].V3MaxVoltageTime);
                    row.CreateCell(3 + 80).SetCellValue(excelItems[i].V3MinimumVoltage);
                    row.CreateCell(3 + 81).SetCellValue(excelItems[i].V3MinimumVoltageTime);
                    row.CreateCell(3 + 82).SetCellValue(excelItems[i].V3AverageVoltage);
                    row.CreateCell(3 + 83).SetCellValue(excelItems[i].V4RelativeDeclineValue);
                    row.CreateCell(3 + 84).SetCellValue(excelItems[i].V4AbsoluteDeclineValue);
                    row.CreateCell(3 + 85).SetCellValue(excelItems[i].V4InitialVoltage);
                    row.CreateCell(3 + 86).SetCellValue(excelItems[i].V4MaxVoltage);
                    row.CreateCell(3 + 87).SetCellValue(excelItems[i].V4MaxVoltageTime);
                    row.CreateCell(3 + 88).SetCellValue(excelItems[i].V4MinimumVoltage);
                    row.CreateCell(3 + 89).SetCellValue(excelItems[i].V4MinimumVoltageTime);
                    row.CreateCell(3 + 90).SetCellValue(excelItems[i].V4AverageVoltage);
                    row.CreateCell(3 + 91).SetCellValue(excelItems[i].V5RelativeDeclineValue);
                    row.CreateCell(3 + 92).SetCellValue(excelItems[i].V5AbsoluteDeclineValue);
                    row.CreateCell(3 + 93).SetCellValue(excelItems[i].V5InitialVoltage);
                    row.CreateCell(3 + 94).SetCellValue(excelItems[i].V5MaxVoltage);
                    row.CreateCell(3 + 95).SetCellValue(excelItems[i].V5MaxVoltageTime);
                    row.CreateCell(3 + 96).SetCellValue(excelItems[i].V5MinimumVoltage);
                    row.CreateCell(3 + 97).SetCellValue(excelItems[i].V5MinimumVoltageTime);
                    row.CreateCell(3 + 98).SetCellValue(excelItems[i].V5AverageVoltage);
                    row.CreateCell(3 + 99).SetCellValue(excelItems[i].V6RelativeDeclineValue);
                    row.CreateCell(3 + 100).SetCellValue(excelItems[i].V6AbsoluteDeclineValue);
                    row.CreateCell(3 + 101).SetCellValue(excelItems[i].V6InitialVoltage);
                    row.CreateCell(3 + 102).SetCellValue(excelItems[i].V6MaxVoltage);
                    row.CreateCell(3 + 103).SetCellValue(excelItems[i].V6MaxVoltageTime);
                    row.CreateCell(3 + 104).SetCellValue(excelItems[i].V6MinimumVoltage);
                    row.CreateCell(3 + 105).SetCellValue(excelItems[i].V6MinimumVoltageTime);
                    row.CreateCell(3 + 106).SetCellValue(excelItems[i].V6AverageVoltage);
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
                }catch(Exception e)
                {
                    MessageBox.Show("我异常了，你是不是打开了目标excel文件?");
                }

            }
        }

        private ExportExcelItem parseBspfile(string fullName)
        {
            ExportExcelItem exportExcelItem = new ExportExcelItem();
            string contents = File.ReadAllText(fullName);
            contents = contents.Replace("NaN", "0");
            HyperQTest hyperQTest = DeSerializer<HyperQTest>(contents);
            exportExcelItem.Name = hyperQTest.PatientInfos.PatientInfo.FirstName.val;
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
        private  T DeSerializer<T>(string strXML) where T : class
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
                    NextFile.CopyTo(@"D:\bsp_backup\cover\"+ NextFile.Name);
                }catch (Exception e)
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

            for(int i=0 ;i<files.Length; i++)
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
    }
}
