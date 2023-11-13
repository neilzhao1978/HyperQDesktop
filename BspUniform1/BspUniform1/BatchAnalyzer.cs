using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class BatchAnalyzer : Form
    {
        public BatchAnalyzer()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
        }

        private Thread analyzerThread;
        private Process pro = null;
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("此功能仅对内部测试人员和真土豪开放，确定不是点错了吗？", "提示", MessageBoxButtons.OKCancel);

            if (DialogResult.Cancel == result)
            {
                return;
            }

            bool hasHyperQKey = cfg.AppSettings.Settings["HyperQPath"] != null;
            if (!hasHyperQKey)
            {
                MessageBox.Show("运动分析软件路径没有设置好,请先设置。");
            }
            string hyperQPath = cfg.AppSettings.Settings["HyperQPath"].Value;

            bool hasFilePathKey = cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePathKey)
            {
                MessageBox.Show("数据路径没有设置好,请先设置。");
            }
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;
            
            clearBspFile(filePath);
            clearCoventedFile(filePath);

            analyzerThread = new Thread(new ThreadStart(analyzeXmlFile));

            analyzerThread.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(analyzerThread != null)
            {
                analyzerThread.Abort();
            }
            if(pro !=null)
            {
                try
                {
                    pro.Kill();
                }catch(Exception err)
                {
                    //do nothing
                }
            }
            Close();
        }

        private void clearBspFile(string filePath)
        {
            DirectoryInfo info = new DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> bspFiles = new List<FileInfo>();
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

            if(bspFiles.Count > 0)
            {
                for(int i =0; i< bspFiles.Count; i++)
                {
                    bspFiles[i].Delete();
                }
            }
        }

        private void clearCoventedFile(string filePath)
        {
            DirectoryInfo info = new DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> bspFiles = new List<FileInfo>();
            if (hasFile)
            {
                bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("new_")))
                    .ToList();
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            if (bspFiles.Count > 0)
            {
                for (int i = 0; i < bspFiles.Count; i++)
                {
                    bspFiles[i].Delete();
                }
            }
        }

        private void analyzeXmlFile()
        {
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;
            DirectoryInfo info = new DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> xmlFiles = new List<FileInfo>();
            if (hasFile)
            {
                xmlFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("xml")))
                    .ToList();
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }
            string hyperQPath = cfg.AppSettings.Settings["HyperQPath"].Value;

            if (xmlFiles.Count > 0)
            {
                for (int i = 0; i < xmlFiles.Count; i++)
                {
                    ECG_TYPE type = getFileType(xmlFiles[i]);
                    if(type == ECG_TYPE.STRESS)
                    {
                        startStressAnalyze(hyperQPath, xmlFiles[i].FullName);
                    } else if (type == ECG_TYPE.REST)
                    {
                        Thread t = Util.Instance.createRestAnalysisThread(xmlFiles[i].FullName, false, true);
                        t.Start();
                        t.Join(); // i know it is stupid.
                        string regPath1 = Application.StartupPath + @"\restReg.reg";
                        Util.Instance.ExecuteReg(regPath1);
                    } else
                    {
                        // do nothing
                    }
                    this.progressBar1.Value = ((i + 1) * 100) / xmlFiles.Count;
                    MyDelay(200);
                }
            }
        }

        private void MyDelay(int millisecond)
        {
            int i = Environment.TickCount;
            while (Environment.TickCount - i < millisecond)
            {
                Application.DoEvents();
            }
        }

        private void startStressAnalyze(string hyperQStressPath, string targetFile)
        {
            bool isEdan = this.radioButton1.Checked;
            bool printPdf = this.checkBox1.Checked;
            string cmdEdanParam = printPdf ? " -edan -p -h " : " -edan -h ";
            string cmdBioParam = printPdf ? " -bio -p -h " : " -bio -h ";
            pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(hyperQStressPath);
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressPath; //启动的程序路径
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (isEdan ? cmdEdanParam : cmdBioParam) + "\"" + targetFile + "\"";
            killProcess("HyperQAnalysis.exe");
            pro.Start();
            pro.WaitForExit(5*60*1000);
            pro = null;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            this.radioButton2.Checked = !this.radioButton1.Checked;
        }

        private void killProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }
        private const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        private const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;
        private ECG_TYPE getFileType(FileInfo fileInfo)
        {
            if (!fileInfo.Exists)
            {
                MessageBox.Show("The file doesn't exist. Please check it.");
                return ECG_TYPE.ALL;
            }

            if (fileInfo.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
            {
                return ECG_TYPE.STRESS;
            }

            if (fileInfo.Length < THRESHOLD_OF_EXE_ECG_FILE_SIZE && fileInfo.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
            {
                return ECG_TYPE.REST;
            }

            throw new ArgumentException();
        }
    }
}
