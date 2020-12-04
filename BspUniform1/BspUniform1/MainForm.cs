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

    }
}
