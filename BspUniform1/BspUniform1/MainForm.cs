using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Net.Http;
using System.Web;
using System.Net;
using System.Threading;

namespace BspUniform1
{
    public partial class MainForm : Form
    {

        private string BoyingExeFileName = "TeleECGU.exe";
        private string EdanExeFileName = "ECG Workstation.exe";
        private string hyperqExecFileName = "HyperQAnalysis.exe";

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
            string workpath = Path.GetDirectoryName(exeFile); 

            Process pro = new Process();//打开程序B
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = exeFile; //启动的程序路径
            pro.Start();
        }

        private void startHyperQ_Click(object sender, EventArgs e)
        {
            string hyperqExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
            bool hasHyperqKey = hyperqExePath != null;
            if (!hasHyperqKey)
            {
                MessageBox.Show("没有设置HyperQ执行文件路径。");
                return;
            }

            string workpath = Path.GetDirectoryName(hyperqExePath);
            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置处理文件路径。");
                return;
            }

            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            string latestFile = searchLatestFile(filePath);

            bool isEdan = getExeFileName().Contains(EdanExeFileName);
            if(isEdan)
            {
                UpdateNode(latestFile);
                // UploadFile(latestFile);
            }

            Process pro = new Process();//打开程序B
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperqExePath; //启动的程序路径
            pro.StartInfo.Arguments = (isEdan ? " -edan " :  " -bio ") + latestFile;
            pro.Start();
           // pro.WaitForExit();
           // int Result = pro.ExitCode;//程序B退出回传值
          //  if (Result == 1)//接收到程序B退出代码"1"
          //  {
          //      MessageBox.Show("退出程序");
          //  }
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
            List<FileInfo> files = info.GetFiles().Where(x => x.Extension.ToLower().Contains("xml")).ToList();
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

    }
}
