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

namespace BspUniform1
{
    public partial class MainForm : Form
    {

        private string edanExecFileName = "ECG Workstation.exe";
        private string hyperqExecFileName = "HyperQAnalysis.exe";

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public MainForm()
        {
            InitializeComponent();
        }

        private void startEdan_Click(object sender, EventArgs e)
        {
            bool hasEdanKey = this.cfg.AppSettings.Settings["EdanPath"] != null;
            if (!hasEdanKey)
            {
                MessageBox.Show("没有设置理邦工作站路径。");
                return;
            }
            
            string path = this.cfg.AppSettings.Settings["EdanPath"].Value + "\\" + edanExecFileName; //调用的程序路径 如C:\bl\app.exe
            string workpath = this.cfg.AppSettings.Settings["EdanPath"].Value;
            Process pro = new Process();//打开程序B
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = path; //启动的程序路径
            pro.Start();
            // pro.WaitForExit();
           // int Result = pro.ExitCode;//程序B退出回传值
           // if (Result == 1)//接收到程序B退出代码"1"
         //   {
         //       MessageBox.Show("退出程序");
          //  }
        }

        private void startHyperQ_Click(object sender, EventArgs e)
        {
            bool hasEdanKey = this.cfg.AppSettings.Settings["HyperQPath"] != null;
            if (!hasEdanKey)
            {
                MessageBox.Show("没有设置HyperQ执行文件路径。");
                return;
            }
            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置处理文件路径。");
                return;
            }

            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            string latestFile = searchLatestFile(filePath);

            string path = this.cfg.AppSettings.Settings["HyperQPath"].Value + "\\"+ hyperqExecFileName  ; //TODO 增加理邦文件路径配置+ "edan" +""
            string workpath = this.cfg.AppSettings.Settings["HyperQPath"].Value;

            UpdateNode(latestFile);
            UploadFile(latestFile);

            Process pro = new Process();//打开程序B
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = path; //启动的程序路径
            pro.StartInfo.Arguments = " -edan " + latestFile;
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
            throw new NotImplementedException();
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
