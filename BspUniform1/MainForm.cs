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
using HyperQAnalysis;
using CommonUtils;

namespace BspUniform1
{
    public partial class MainForm : Form
    {

        private string BoyingExeFileName = "TeleECGU.exe";
        private string EdanExeFileName = "ECG Workstation.exe";
        private static HyperQAnalysis.HyperQWin hyperQMainWinHandle;

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public MainForm()
        {
            try
            {
                InitializeComponent();
                hyperQMainWinHandle = new HyperQAnalysis.HyperQWin(null, null, false, false, false);
            } 
            catch (Exception e)
            {
                MessageBox.Show("we have met some issue." + e.Message);
            }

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
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"] == null ? "" : this.cfg.AppSettings.Settings["EdanPath"].Value;
            bool noExeFilePath = string.IsNullOrEmpty(exeFile);
            if (noExeFilePath)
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
            bool hasExternalHyperQ = this.cfg.AppSettings.Settings["HyperQPath"] != null;

            string hyperqExePath = hasExternalHyperQ ? this.cfg.AppSettings.Settings["HyperQPath"].Value : "";
            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }

            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            string latestFile = searchLatestFile(filePath).ToLower();
            if(latestFile.Length == 0)
            {
                MessageBox.Show("没有在指定的文件夹下找到心电文件，请联系系统管理员。");
                return;
            }

            if (string.IsNullOrEmpty(hyperqExePath.Trim()))
            {
                hyperQMainWinHandle.Connection = DbHelper.GetInstance().Connection;
                hyperQMainWinHandle.DbFilePath = DbHelper.GetInstance().DbFilePath;
                hyperQMainWinHandle.Show();
                hyperQMainWinHandle.OpenFile(latestFile, latestFile);
                return;
            }


            int loopCount = 0;
            while (isFileLocked(latestFile))
            {
                Thread.Sleep(100);
                loopCount++;
                if(loopCount > 100)
                {
                    MessageBox.Show("心电文件被锁定，请检查是否被其他程序打开。");
                    return;
                }
            }

            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(hyperqExePath);
            if (hyperqExePath.Contains("HyperQAnalysisRest") )
            {
                if(!File.Exists(workpath + "\\edan_boying_hq.exe"))
                {
                    MessageBox.Show("请将文件转换器复制到可执行文件目录。");
                    return;
                }
                pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
                pro.StartInfo.FileName = "edan_boying_hq.exe"; //启动的程序路径
                pro.StartInfo.UseShellExecute = true;
                pro.StartInfo.Verb = "runas";
                pro.StartInfo.Arguments = ("-i ") + latestFile + " -t " + @".\template.xml" + " -o " + @".\HyperQAnalysisRest.exe";
                pro.Start();
                pro.WaitForExit();
            }
            else
            {
                bool isEdan = getExeFileName().Contains("edan");
                pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
                pro.StartInfo.FileName = hyperqExePath; //启动的程序路径
                pro.StartInfo.UseShellExecute = true;
                pro.StartInfo.Verb = "runas";
                pro.StartInfo.Arguments = (isEdan ? " -edan -p -h " : " -bio ") + latestFile;
                pro.Start();
                pro.WaitForExit();
            }



            /*
            string latestPdfFile = searchLatestFile(@"C:\Users\12590\Desktop\pdf");
            string defaultWebBrowserFilePath = GetSystemDefaultBrowser();
            Process proBrowser = new Process();//打开程序B
            proBrowser.StartInfo.UseShellExecute = true;
            proBrowser.StartInfo.Verb = "runas";
            string workpathForBrowser = Path.GetDirectoryName(defaultWebBrowserFilePath);
            proBrowser.StartInfo.WorkingDirectory = workpathForBrowser;// 需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            proBrowser.StartInfo.FileName = defaultWebBrowserFilePath; // + " --enable-webgl --ignore-gpu-blacklist --allow-file-access-from-files "; //启动的程序路径
            proBrowser.StartInfo.Arguments = latestPdfFile;
            //proBrowser.StartInfo.FileName += @"file:///C:/SE-1515/Export/dsar-20200921-132100.pdf/";
            proBrowser.Start();
            */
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
                if(nodeDoesnotExist)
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

        private void UploadFile(string latestFile)
        {
            MessageBox.Show("开始上传文件", "文件上传", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            Thread.Sleep(5000);
            // HttpUploadFile("","");
            MessageBox.Show("上传文件成功", "文件上传", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

        }

        private void startSetting_Click(object sender, EventArgs e)
        {
            Setting formSetting = new Setting();
            formSetting.ShowDialog();
        }

        private string searchLatestFile(string path)
        {
            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length != 0;
            
            if (!hasFile || !info.Exists)
            {
                return "";
            }
            List<FileInfo> files = info.GetFiles().Where(x => (x.Extension.ToLower().Contains("xml") || x.Extension.ToLower().Contains("pdf")) && x.Length > 500*1024 ) .ToList();

            if(files == null || files.Count == 0)
            {
                return "";
            }
            FileInfo newestFile = files.OrderBy(n => n.LastWriteTime).Last();
            return newestFile.FullName;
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

    }
}
