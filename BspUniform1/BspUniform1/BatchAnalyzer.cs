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

        static int totalFiles = 0;
        static int totalFilesWave = 0;
        static int totalFilesMi = 0;
        static int finished = 0;
        static int finishedWave = 0;
        static int finishedMi = 0;
        static int fileCount = 0;
        static int fileCountWave = 0;
        static int fileCountMi = 0;
        static object locker = new object();
        static object lockerWave = new object();
        static object lockerMi = new object();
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
            this.label1.Text = "正在产生BSP文件。";
            batchBspFileGenerate(filePath);

            String path = this.cfg.AppSettings.Settings["FilePath"].Value;
            DirectoryInfo info = new DirectoryInfo(path);
            var bspFiles = info.GetFiles()
            .Where(x => (x.FullName.ToLower().Contains("bsp")))
            .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
            .ToList();

            if (File.Exists(Util.Instance.AcdExeFile))
            {
                this.label1.Text = "正在产生波形文件。";
                batchWaveAnalysis(bspFiles);
            }
            
            if (File.Exists(Util.Instance.MiAnnExeFile))
            {
                this.label1.Text = "正在使用人工智能分析缺血。";
                batchMiAnalysis(bspFiles);
            }

            this.label1.Text = "搞完哒。";
            this.progressBar1.Value = 100;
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
                }
                catch(Exception err)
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

        private void clearWaveFile(string filePath)
        {
            DirectoryInfo info = new DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> waveFiles = new List<FileInfo>();
            if (hasFile)
            {
                waveFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("_bsp.json")))
                    .ToList();
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            if (waveFiles.Count > 0)
            {
                for (int i = 0; i < waveFiles.Count; i++)
                {
                    waveFiles[i].Delete();
                }
            }
        }

        private void clearMiFile(string filePath)
        {
            DirectoryInfo info = new DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;

            List<FileInfo> miFiles = new List<FileInfo>();
            if (hasFile)
            {
                miFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("_bsp_mi.json")))
                    .ToList();
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            if (miFiles.Count > 0)
            {
                for (int i = 0; i < miFiles.Count; i++)
                {
                    miFiles[i].Delete();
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

        private void MyDelay(int millisecond)
        {
            int i = Environment.TickCount;
            while (Environment.TickCount - i < millisecond)
            {
                Application.DoEvents();
            }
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

            return ECG_TYPE.ALL;
        }

        private void batchWaveAnalysis(List<FileInfo> bspFiles)
        {
            try
            {
                totalFilesWave = bspFiles.Count;
                fileCountWave = bspFiles.Count;
                ThreadPool.SetMaxThreads(5, 5);
                foreach (FileInfo bspFile in bspFiles)
                {
                    ThreadPool.QueueUserWorkItem(new WaitCallback(startWaveAnalysis), bspFile);
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            lock (lockerWave)
            {
                while (totalFilesWave > 0)
                {
                    Monitor.Wait(lockerWave);
                }
            }
        }

        private string createExeArguments(string input, string output)
        {
            return string.Format(" -i \"{0}\" -o \"{1}\"", input, output);
        }

        private void batchBspFileGenerate(string filePath)
        {
            try
            {
                DirectoryInfo info = new DirectoryInfo(filePath);
                bool hasFile = info.GetFiles().Length != 0;

                List<FileInfo> xmlFiles = new List<FileInfo>(1024);
                if (hasFile)
                {
                    xmlFiles = info.GetFiles()
                        .Where(x => (x.FullName.ToLower().Contains("xml")))
                        .Where(x => (getFileType(x) == ECG_TYPE.STRESS || getFileType(x) == ECG_TYPE.REST))
                        .ToList();
                }
                else
                {
                    MessageBox.Show("没有数据文件,请确认路径是否正确。");
                    return;
                }

                totalFiles = xmlFiles.Count;
                fileCount = xmlFiles.Count;
                int minWorkerThreads = 10;
                int maxWorkerThreads = 10;

                ThreadPool.SetMinThreads(minWorkerThreads, minWorkerThreads);
                ThreadPool.SetMaxThreads(maxWorkerThreads, maxWorkerThreads);
                foreach (FileInfo xmlFile in xmlFiles)
                {
                    ThreadPool.QueueUserWorkItem(new WaitCallback(startBspFileGenerate), xmlFile);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            lock (locker)
            {
                while (totalFiles > 0)
                {
                    Monitor.Wait(locker);
                }
            }
        }

        private bool getIsAnalyzed(string rawFileName)
        {
            string filePath = Util.Instance.cfg.AppSettings.Settings["FilePath"].Value;
            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            List<System.IO.FileInfo> bspFiles = null;
            bspFiles = info.GetFiles()
                .Where(x => (x.FullName.ToLower().Contains(rawFileName.ToLower() + "_bsp")))
                .ToList();
            return bspFiles != null && bspFiles.Count > 0;
        }

        private void startBspFileGenerate(object obj)
        {
            FileInfo xmlFile = obj as FileInfo;
            string xmlFilePath = xmlFile.FullName;

            ECG_TYPE type = getFileType(xmlFile);
            if (type == ECG_TYPE.STRESS)
            {
                string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(xmlFilePath);
                bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                if (!isAnalyzed)
                {
                    Util.Instance.openStressByEngine(xmlFile.FullName);
                }
            }
            else if (type == ECG_TYPE.REST)
            {
                Util.Instance.openRest(xmlFile.FullName, false, true);
            }
            else
            {
                // do nothing
            }
            lock (locker)
            {
                finished++;
                this.progressBar1.Value = ((finished) * 100) / fileCount;
                totalFiles--;
                Monitor.Pulse(locker);
            }
        }

        private void batchMiAnalysis(List<FileInfo> bspFiles)
        {
            try
            {
                totalFilesMi = bspFiles.Count;

                fileCountMi = bspFiles.Count;
                ThreadPool.SetMaxThreads(5, 5);
                foreach (FileInfo bspFile in bspFiles)
                {
                    ThreadPool.QueueUserWorkItem(new WaitCallback(startMiAnalysis), bspFile);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            lock (lockerMi)
            {
                while (totalFilesMi > 0)
                {
                    Monitor.Wait(lockerMi);
                }
            }
        }

        private void startMiAnalysis(object inputfileObj)
        {
            string miAnalysisPath = Util.Instance.MiAnnExeFile;
            FileInfo inputfile = (FileInfo)inputfileObj;
            var miJsonFileName = Util.Instance.ChangeInputFilenameSuffix(inputfile.FullName, "_mi.json");
            if(File.Exists(miJsonFileName))
            {
                return;
            }

            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(miAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = miAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile.FullName, miJsonFileName);
            pro.Start();
            pro.WaitForExit();

            lock (lockerMi)
            {
                finishedMi++;
                this.progressBar1.Value = ((finishedMi) * 100) / fileCountMi;
                totalFilesMi--;
                Monitor.Pulse(lockerMi);
            }
        }
        private void startWaveAnalysis(object inputfileObj)
        {
            string acdAnalysisPath = Util.Instance.AcdExeFile;

            FileInfo inputfile = (FileInfo)inputfileObj;
            var wavejsonFileName = Util.Instance.ChangeInputFilenameSuffix(inputfile.FullName, ".json");

            if (File.Exists(wavejsonFileName))
            {
                return;
            }

            Process pro = new Process();
            string workpath = Path.GetDirectoryName(acdAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true;
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = acdAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile.FullName, wavejsonFileName);
            pro.Start();
            pro.WaitForExit();
            lock (lockerWave)
            {
                finishedWave++;
                this.progressBar1.Value = ((finishedWave) * 100) / fileCountWave;
                totalFilesWave--;
                Monitor.Pulse(lockerWave);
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
            pro.WaitForExit(5 * 60 * 1000);
            pro = null;
        }
        private void BatchAnalyzer_Load(object sender, EventArgs e)
        {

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
                    if (type == ECG_TYPE.STRESS)
                    {
                        Util.Instance.openStressByDll(xmlFiles[i].FullName);
                    }
                    else if (type == ECG_TYPE.REST)
                    {
                        Util.Instance.openRest(xmlFiles[i].FullName, false, true);
                    }
                    else
                    {
                        // do nothing
                    }
                    this.progressBar1.Value = ((i + 1) * 100) / xmlFiles.Count;
                    MyDelay(200);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;

            clearBspFile(filePath);
            clearWaveFile(filePath);
            clearMiFile(filePath);
            clearCoventedFile(filePath);
        }
    }
}
