using BspUniform1.bspFileFormat;
using log4net;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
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

        private static readonly ILog _log = LogManager.GetLogger(typeof(BatchAnalyzer));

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
            disableAllButton(sender, e);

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

            finished = 0;
            finishedWave = 0;
            finishedMi = 0;
            this.progressBar1.Value = 0;
            string filePath = Util.DataFolder(cfg.AppSettings.Settings["FilePath"].Value);
            Stopwatch stopwatch = Stopwatch.StartNew();
            _log.Info("Batch analysis started, data folder " + filePath);
            this.labelInfo.Text = "正在产生BSP文件。";
            batchBspFileGenerate(filePath);
            _log.Info("Batch phase 1 (_bsp results) done after " + stopwatch.Elapsed.TotalSeconds.ToString("0") + " s");

            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            DirectoryInfo info = new DirectoryInfo(path);
            var bspFiles = info.GetFiles()
            .Where(x => (x.FullName.ToLower().Contains("bsp")))
            .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
            .ToList();

            if (File.Exists(Util.Instance.StressWaveExeFile))
            {
                this.labelInfo.Text = "正在产生波形文件。";
                _log.Info("Batch phase 2 (wave .json, " + Util.Instance.StressWaveExeFile + ") for " + bspFiles.Count + " stress result(s)");
                batchWaveAnalysis(bspFiles);
            }
            else
            {
                _log.Info("Batch phase 2 skipped: " + Util.Instance.StressWaveExeFile + " not found");
            }

            if (File.Exists(Util.Instance.MiAnnExeFile))
            {
                this.labelInfo.Text = "正在使用人工智能分析缺血。";
                _log.Info("Batch phase 3 (AI ischemia _mi.json, " + Util.Instance.MiAnnExeFile + ") for " + bspFiles.Count + " stress result(s)");
                batchMiAnalysis(bspFiles);
            }
            else
            {
                _log.Info("Batch phase 3 skipped: " + Util.Instance.MiAnnExeFile + " not found");
            }

            _log.Info("Batch analysis finished in " + stopwatch.Elapsed.TotalSeconds.ToString("0") + " s");
            this.labelInfo.Text = "搞完哒。";
            this.progressBar1.Value = 100;
            enableAllButton(sender, e);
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
                _log.Error("Batch wave analysis failed to queue", ex);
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
                _log.Info("Batch phase 1: " + xmlFiles.Count + " stress/rest recording(s) in " + filePath);
                int minWorkerThreads = 10;
                int maxWorkerThreads = 10;

                ThreadPool.SetMinThreads(minWorkerThreads, minWorkerThreads);
                ThreadPool.SetMaxThreads(maxWorkerThreads, maxWorkerThreads);
                foreach (FileInfo xmlFile in xmlFiles)
                {
                    if (Util.Instance.isSchiller(xmlFile.FullName))
                    {
                        Util.Instance.openStressByDll(xmlFile.FullName);
                        lock (locker)
                        {
                            finished++;
                            this.progressBar1.Value = ((finished) * 100) / fileCount;
                            totalFiles--;
                            Monitor.Pulse(locker);
                        }
                    }
                    else
                    {
                        ThreadPool.QueueUserWorkItem(new WaitCallback(startBspFileGenerate), xmlFile);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("Batch _bsp generation failed in " + filePath, ex);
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
            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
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

            // A worker-thread exception would end the whole program and leave the batch
            // waiting forever, so a failing file is logged and counted as done.
            try
            {
                ECG_TYPE type = getFileType(xmlFile);
                if (type == ECG_TYPE.STRESS)
                {
                    string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(xmlFilePath);
                    bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                    if (!isAnalyzed)
                    {
                        Util.Instance.openStress(xmlFile.FullName, false, true);
                    }
                    else
                    {
                        _log.Info("Skipped (already analyzed): " + xmlFilePath);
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
            }
            catch (Exception ex)
            {
                _log.Error("Batch analysis of " + xmlFilePath + " failed", ex);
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
                _log.Error("Batch AI ischemia analysis failed to queue", ex);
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

            if (!File.Exists(Util.Instance.MiAnnExeFile))
            {
                return;
            }

            string miAnalysisPath = Util.Instance.MiAnnExeFile;
            FileInfo inputfile = (FileInfo)inputfileObj;
            var miJsonFileName = Util.Instance.ChangeInputFilenameSuffix(inputfile.FullName, "_mi.json");
            if(File.Exists(miJsonFileName))
            {
                lock (lockerMi)
                {
                    finishedMi++;
                    this.progressBar1.Value = ((finishedMi) * 100) / fileCountMi;
                    totalFilesMi--;
                    Monitor.Pulse(lockerMi);
                }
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
            try
            {
                Util.StartProcess(pro, true);
            }
            catch (Exception ex)
            {
                _log.Error("AI ischemia analysis of " + inputfile.FullName + " failed", ex);
            }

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
            string acdAnalysisPath = Util.Instance.StressWaveExeFile;

            FileInfo inputfile = (FileInfo)inputfileObj;
            var wavejsonFileName = Util.Instance.ChangeInputFilenameSuffix(inputfile.FullName, ".json");

            if (File.Exists(wavejsonFileName))
            {
                lock (lockerWave)
                {
                    finishedWave++;
                    this.progressBar1.Value = ((finishedWave) * 100) / fileCountWave;
                    totalFilesWave--;
                    Monitor.Pulse(lockerWave);
                }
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
            try
            {
                Util.StartProcess(pro, true);
            }
            catch (Exception ex)
            {
                _log.Error("Wave analysis of " + inputfile.FullName + " failed", ex);
            }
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
            string filePath = Util.DataFolder(cfg.AppSettings.Settings["FilePath"].Value);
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
            string filePath = Util.DataFolder(cfg.AppSettings.Settings["FilePath"].Value);

            int filesBefore = Directory.Exists(filePath) ? Directory.GetFiles(filePath).Length : 0;
            _log.Warn("Deleting all generated files (_bsp results, wave / AI .json, converted new_* files) in " + filePath);
            clearBspFile(filePath);
            clearWaveFile(filePath);
            clearMiFile(filePath);
            clearCoventedFile(filePath);
            int filesAfter = Directory.Exists(filePath) ? Directory.GetFiles(filePath).Length : 0;
            _log.Info("Deleted " + (filesBefore - filesAfter) + " generated file(s) from " + filePath);
        }
        private void buttonExportStress_Click(object sender, EventArgs e)
        {
            disableAllButton(sender,e);
            try
            {
                handleExport(ECG_TYPE.STRESS);
            }
            finally
            {
                enableAllButton(sender, e);
            }
        }
        private void buttonExportRest_Click(object sender, EventArgs e)
        {
            disableAllButton(sender, e);
            try
            {
                handleExport(ECG_TYPE.REST);
            }
            finally
            {
                enableAllButton(sender, e);
            }
        }
        public void handleExport(ECG_TYPE ecgType)
        {
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            bool hasFilePath = path != null && path.Length > 0;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }
            string targetExcelFileName = ecgType == ECG_TYPE.STRESS ? "export.xlsx" : "exportRest.xlsx";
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
                if (ecgType == ECG_TYPE.STRESS)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
                    .ToList();
                }
                else if (ecgType == ECG_TYPE.REST)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length <= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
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
                _log.Info("Excel export (" + ecgType + "): no results in " + path);
                return;
            }
            _log.Info("Excel export (" + ecgType + ") of " + bspFiles.Count + " result(s) to " + Path.Combine(path, targetExcelFileName));
            if (ecgType == ECG_TYPE.STRESS)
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
            List<ExportExcelItemRest> excelItems = new List<ExportExcelItemRest>(2048);
            StreamWriter writer = null;
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            string filePath = path + "./error.txt";
            using (writer = new StreamWriter(filePath, append:false))
            {
                labelInfo.Text = "准备解析BSP文件...";
                this.progressBar1.Value = 0;
                for (int i = 0; i < bspFiles.Count; i++)
                {
                    if (this.IsDisposed)
                    {
                        return;
                    }

                    FileInfo fi = null;
                    try
                    {
                        fi = bspFiles[i];
                        labelInfo.Text = "正在解析BSP文件:" + fi.Name;
                        BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
                        ExportExcelItemRest exportExcelItem = Util.Instance.parseRestBspfile(fi.FullName, out hyperQRestTest);
                        excelItems.Add(exportExcelItem);
                    }
                    catch (Exception err)
                    {
                        _log.Error("Excel export: could not read " + (fi == null ? "?" : fi.FullName), err);
                        writer.WriteLine("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                            + err.Message + "innerException:" + (err.InnerException == null ? "" : err.InnerException.Message));
                    }

                }
            }

            WriteItems2File(excelItems, targetExcelFileName);
            _log.Info("Rest Excel export finished: " + excelItems.Count + " of " + bspFiles.Count + " result(s) exported");
            MessageBox.Show(String.Format("导出完毕，共导出{0}条数据。", excelItems.Count));
        }

        private static int LEAD_DATA_BEGIN_PLACE = 17;
        private static int LEAD_DATA_COUNT = 13;

        void disableAllButton(object sender, EventArgs e)
        {
            this.buttonExportRest.Enabled = false;
            this.buttonExportStress.Enabled = false;
            this.buttonExit.Enabled = true;
            this.buttonReanalyze.Enabled = false;
            this.buttonClear.Enabled = false;
        }

        void enableAllButton(object sender, EventArgs e)
        {
            this.buttonExportRest.Enabled = true;
            this.buttonExportStress.Enabled = true;
            this.buttonExit.Enabled = true;
            this.buttonReanalyze.Enabled = true;
            this.buttonClear.Enabled = true;
        }

        private void WriteItems2File(List<ExportExcelItemRest> excelItems, string targetExcelFileName)
        {

            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string templatePath = Path.Combine(exeDir, "Templates", "template_rest.xlsx");
            string resourceName = "BspUniform1.Resources.template_rest.xlsx";

            labelInfo.Text = "准备写入Excel文件...";
            labelInfo.Update();
            this.progressBar1.Value = 0;

            IWorkbook workbook;

            if (File.Exists(templatePath))
            {
                using (FileStream fs = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    workbook = WorkbookFactory.Create(fs);
                }
            }
            else
            {
                Assembly assm = this.GetType().Assembly;
                using (Stream fsRead = assm.GetManifestResourceStream(resourceName))
                {
                    if (fsRead == null)
                        throw new FileNotFoundException($"模板文件未找到：{templatePath}，且未找到内嵌资源：{resourceName}");
                    workbook = WorkbookFactory.Create(fsRead);
                }
            }

            labelInfo.Text = "准备写入Excel文件...";
            ISheet sheet = workbook.GetSheetAt(0);
            this.progressBar1.Value = 0;
            for (int i = 0; i < excelItems.Count; i++)
            {
                IRow row = sheet.CreateRow(1 + i);
                List<string> rowValueList = new List<string>(256);
                labelInfo.Text = "写入Excel文件行数:" + i;
                this.progressBar1.Value = (i + 1) * 100 / excelItems.Count;
                Application.DoEvents();
                if (this.IsDisposed)
                {
                    return;
                }
                rowValueList.Add(excelItems[i].Name);
                rowValueList.Add(excelItems[i].StartTime);
                rowValueList.Add(excelItems[i].Gender);
                rowValueList.Add(excelItems[i].Age);
                rowValueList.Add(excelItems[i].Height);
                rowValueList.Add(excelItems[i].Weight);
                rowValueList.Add(excelItems[i].AverageHeartRate);// rest hr
                rowValueList.Add(excelItems[i].TestDuration);
                rowValueList.Add(excelItems[i].MaxPower);
                rowValueList.Add(excelItems[i].QrsDuration);
                rowValueList.Add(excelItems[i].NumberOfPositives);
                rowValueList.Add(excelItems[i].PositiveLeads);
                rowValueList.Add(excelItems[i].NumberOfBorderLine);
                rowValueList.Add(excelItems[i].BorderLineLeads);
                rowValueList.Add(excelItems[i].NoiseLeads);
                rowValueList.Add(excelItems[i].HyperQConclusions);
                rowValueList.Add(excelItems[i].AverageOfAllLeadsMaxVoltage);
                rowValueList.Add(excelItems[i].SumOfAllLeadMax);
                rowValueList.Add(excelItems[i].MaximumVoltageDifference);

                rowValueList.Add(excelItems[i].IHfmi);
                rowValueList.Add(excelItems[i].IiHfmi);
                rowValueList.Add(excelItems[i].IiiHfmi);
                rowValueList.Add(excelItems[i].AvrHfmi);
                rowValueList.Add(excelItems[i].AvlHfmi);
                rowValueList.Add(excelItems[i].AvfHfmi);
                rowValueList.Add(excelItems[i].V1Hfmi);
                rowValueList.Add(excelItems[i].V2Hfmi);
                rowValueList.Add(excelItems[i].V3Hfmi);
                rowValueList.Add(excelItems[i].V4Hfmi);
                rowValueList.Add(excelItems[i].V5Hfmi);
                rowValueList.Add(excelItems[i].V6Hfmi);

                rowValueList.Add(excelItems[i].IWaveform);
                rowValueList.Add(excelItems[i].IiWaveform);
                rowValueList.Add(excelItems[i].IiiWaveform);
                rowValueList.Add(excelItems[i].AvrWaveform);
                rowValueList.Add(excelItems[i].AvlWaveform);
                rowValueList.Add(excelItems[i].AvfWaveform);
                rowValueList.Add(excelItems[i].V1Waveform);
                rowValueList.Add(excelItems[i].V2Waveform);
                rowValueList.Add(excelItems[i].V3Waveform);
                rowValueList.Add(excelItems[i].V4Waveform);
                rowValueList.Add(excelItems[i].V5Waveform);
                rowValueList.Add(excelItems[i].V6Waveform);

                rowValueList.Add(excelItems[i].IVoltage);
                rowValueList.Add(excelItems[i].IiVoltage);
                rowValueList.Add(excelItems[i].IiiVoltage);
                rowValueList.Add(excelItems[i].AvrVoltage);
                rowValueList.Add(excelItems[i].AvlVoltage);
                rowValueList.Add(excelItems[i].AvfVoltage);
                rowValueList.Add(excelItems[i].V1Voltage);
                rowValueList.Add(excelItems[i].V2Voltage);
                rowValueList.Add(excelItems[i].V3Voltage);
                rowValueList.Add(excelItems[i].V4Voltage);
                rowValueList.Add(excelItems[i].V5Voltage);
                rowValueList.Add(excelItems[i].V6Voltage);

                rowValueList.Add(excelItems[i].SavedLimbLeadNum);
                rowValueList.Add(excelItems[i].SavedChestLeadNum);
                rowValueList.Add(excelItems[i].LowestPeakVoltage);
                rowValueList.Add(excelItems[i].AverageLimbLeadPeakVoltage);
                rowValueList.Add(excelItems[i].AverageChestPeakVoltage);
                rowValueList.Add(excelItems[i].RatioOfLimbPeakVsChestPeak);

                rowValueList.Add(excelItems[i].IAverageVoltage);
                rowValueList.Add(excelItems[i].IiAverageVoltage);
                rowValueList.Add(excelItems[i].IiiAverageVoltage);
                rowValueList.Add(excelItems[i].AvrAverageVoltage);
                rowValueList.Add(excelItems[i].AvlAverageVoltage);
                rowValueList.Add(excelItems[i].AvfAverageVoltage);
                rowValueList.Add(excelItems[i].V1AverageVoltage);
                rowValueList.Add(excelItems[i].V2AverageVoltage);
                rowValueList.Add(excelItems[i].V3AverageVoltage);
                rowValueList.Add(excelItems[i].V4AverageVoltage);
                rowValueList.Add(excelItems[i].V5AverageVoltage);
                rowValueList.Add(excelItems[i].V6AverageVoltage);

                rowValueList.Add(excelItems[i].IShadowArea);
                rowValueList.Add(excelItems[i].IiShadowArea);
                rowValueList.Add(excelItems[i].IiiShadowArea);
                rowValueList.Add(excelItems[i].AvrShadowArea);
                rowValueList.Add(excelItems[i].AvlShadowArea);
                rowValueList.Add(excelItems[i].AvfShadowArea);
                rowValueList.Add(excelItems[i].V1ShadowArea);
                rowValueList.Add(excelItems[i].V2ShadowArea);
                rowValueList.Add(excelItems[i].V3ShadowArea);
                rowValueList.Add(excelItems[i].V4ShadowArea);
                rowValueList.Add(excelItems[i].V5ShadowArea);
                rowValueList.Add(excelItems[i].V6ShadowArea);

                rowValueList.Add(excelItems[i].IRazArea);
                rowValueList.Add(excelItems[i].IiRazArea);
                rowValueList.Add(excelItems[i].IiiRazArea);
                rowValueList.Add(excelItems[i].AvrRazArea);
                rowValueList.Add(excelItems[i].AvlRazArea);
                rowValueList.Add(excelItems[i].AvfRazArea);
                rowValueList.Add(excelItems[i].V1RazArea);
                rowValueList.Add(excelItems[i].V2RazArea);
                rowValueList.Add(excelItems[i].V3RazArea);
                rowValueList.Add(excelItems[i].V4RazArea);
                rowValueList.Add(excelItems[i].V5RazArea);
                rowValueList.Add(excelItems[i].V6RazArea);

                rowValueList.Add(excelItems[i].IFirstPeakVoltage);
                rowValueList.Add(excelItems[i].IiFirstPeakVoltage);
                rowValueList.Add(excelItems[i].IiiFirstPeakVoltage);
                rowValueList.Add(excelItems[i].AvrFirstPeakVoltage);
                rowValueList.Add(excelItems[i].AvlFirstPeakVoltage);
                rowValueList.Add(excelItems[i].AvfFirstPeakVoltage);
                rowValueList.Add(excelItems[i].V1FirstPeakVoltage);
                rowValueList.Add(excelItems[i].V2FirstPeakVoltage);
                rowValueList.Add(excelItems[i].V3FirstPeakVoltage);
                rowValueList.Add(excelItems[i].V4FirstPeakVoltage);
                rowValueList.Add(excelItems[i].V5FirstPeakVoltage);
                rowValueList.Add(excelItems[i].V6FirstPeakVoltage);

                rowValueList.Add(excelItems[i].IFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiiFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvrFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvlFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvfFirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V1FirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V2FirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V3FirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V4FirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V5FirstPeakVoltageTime);
                rowValueList.Add(excelItems[i].V6FirstPeakVoltageTime);

                rowValueList.Add(excelItems[i].IFirstValleyVoltage);
                rowValueList.Add(excelItems[i].IiFirstValleyVoltage);
                rowValueList.Add(excelItems[i].IiiFirstValleyVoltage);
                rowValueList.Add(excelItems[i].AvrFirstValleyVoltage);
                rowValueList.Add(excelItems[i].AvlFirstValleyVoltage);
                rowValueList.Add(excelItems[i].AvfFirstValleyVoltage);
                rowValueList.Add(excelItems[i].V1FirstValleyVoltage);
                rowValueList.Add(excelItems[i].V2FirstValleyVoltage);
                rowValueList.Add(excelItems[i].V3FirstValleyVoltage);
                rowValueList.Add(excelItems[i].V4FirstValleyVoltage);
                rowValueList.Add(excelItems[i].V5FirstValleyVoltage);
                rowValueList.Add(excelItems[i].V6FirstValleyVoltage);

                rowValueList.Add(excelItems[i].IFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].IiFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].IiiFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvrFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvlFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvfFirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V1FirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V2FirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V3FirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V4FirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V5FirstValleyVoltageTime);
                rowValueList.Add(excelItems[i].V6FirstValleyVoltageTime);

                rowValueList.Add(excelItems[i].ISecondPeakVoltage);
                rowValueList.Add(excelItems[i].IiSecondPeakVoltage);
                rowValueList.Add(excelItems[i].IiiSecondPeakVoltage);
                rowValueList.Add(excelItems[i].AvrSecondPeakVoltage);
                rowValueList.Add(excelItems[i].AvlSecondPeakVoltage);
                rowValueList.Add(excelItems[i].AvfSecondPeakVoltage);
                rowValueList.Add(excelItems[i].V1SecondPeakVoltage);
                rowValueList.Add(excelItems[i].V2SecondPeakVoltage);
                rowValueList.Add(excelItems[i].V3SecondPeakVoltage);
                rowValueList.Add(excelItems[i].V4SecondPeakVoltage);
                rowValueList.Add(excelItems[i].V5SecondPeakVoltage);
                rowValueList.Add(excelItems[i].V6SecondPeakVoltage);

                rowValueList.Add(excelItems[i].ISecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiSecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiiSecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvrSecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvlSecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvfSecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V1SecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V2SecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V3SecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V4SecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V5SecondPeakVoltageTime);
                rowValueList.Add(excelItems[i].V6SecondPeakVoltageTime);

                rowValueList.Add(excelItems[i].ISecondValleyVoltage);
                rowValueList.Add(excelItems[i].IiSecondValleyVoltage);
                rowValueList.Add(excelItems[i].IiiSecondValleyVoltage);
                rowValueList.Add(excelItems[i].AvrSecondValleyVoltage);
                rowValueList.Add(excelItems[i].AvlSecondValleyVoltage);
                rowValueList.Add(excelItems[i].AvfSecondValleyVoltage);
                rowValueList.Add(excelItems[i].V1SecondValleyVoltage);
                rowValueList.Add(excelItems[i].V2SecondValleyVoltage);
                rowValueList.Add(excelItems[i].V3SecondValleyVoltage);
                rowValueList.Add(excelItems[i].V4SecondValleyVoltage);
                rowValueList.Add(excelItems[i].V5SecondValleyVoltage);
                rowValueList.Add(excelItems[i].V6SecondValleyVoltage);

                rowValueList.Add(excelItems[i].ISecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].IiSecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].IiiSecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvrSecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvlSecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].AvfSecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V1SecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V2SecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V3SecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V4SecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V5SecondValleyVoltageTime);
                rowValueList.Add(excelItems[i].V6SecondValleyVoltageTime);

                rowValueList.Add(excelItems[i].IThirdPeakVoltage);
                rowValueList.Add(excelItems[i].IiThirdPeakVoltage);
                rowValueList.Add(excelItems[i].IiiThirdPeakVoltage);
                rowValueList.Add(excelItems[i].AvrThirdPeakVoltage);
                rowValueList.Add(excelItems[i].AvlThirdPeakVoltage);
                rowValueList.Add(excelItems[i].AvfThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V1ThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V2ThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V3ThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V4ThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V5ThirdPeakVoltage);
                rowValueList.Add(excelItems[i].V6ThirdPeakVoltage);

                rowValueList.Add(excelItems[i].IThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].IiiThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvrThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvlThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].AvfThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V1ThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V2ThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V3ThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V4ThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V5ThirdPeakVoltageTime);
                rowValueList.Add(excelItems[i].V6ThirdPeakVoltageTime);

                rowValueList.Add(excelItems[i].IShadowArea);
                rowValueList.Add(excelItems[i].IiShadowArea);
                rowValueList.Add(excelItems[i].IiiShadowArea);
                rowValueList.Add(excelItems[i].AvrShadowArea);
                rowValueList.Add(excelItems[i].AvlShadowArea);
                rowValueList.Add(excelItems[i].AvfShadowArea);
                rowValueList.Add(excelItems[i].V1ShadowArea);
                rowValueList.Add(excelItems[i].V2ShadowArea);
                rowValueList.Add(excelItems[i].V3ShadowArea);
                rowValueList.Add(excelItems[i].V4ShadowArea);
                rowValueList.Add(excelItems[i].V5ShadowArea);
                rowValueList.Add(excelItems[i].V6ShadowArea);

                rowValueList.Add(excelItems[i].IRazArea);
                rowValueList.Add(excelItems[i].IiRazArea);
                rowValueList.Add(excelItems[i].IiiRazArea);
                rowValueList.Add(excelItems[i].AvrRazArea);
                rowValueList.Add(excelItems[i].AvlRazArea);
                rowValueList.Add(excelItems[i].AvfRazArea);
                rowValueList.Add(excelItems[i].V1RazArea);
                rowValueList.Add(excelItems[i].V2RazArea);
                rowValueList.Add(excelItems[i].V3RazArea);
                rowValueList.Add(excelItems[i].V4RazArea);
                rowValueList.Add(excelItems[i].V5RazArea);
                rowValueList.Add(excelItems[i].V6RazArea);

                rowValueList.Add(excelItems[i].IHfmi);
                rowValueList.Add(excelItems[i].IiHfmi);
                rowValueList.Add(excelItems[i].IiiHfmi);
                rowValueList.Add(excelItems[i].AvrHfmi);
                rowValueList.Add(excelItems[i].AvlHfmi);
                rowValueList.Add(excelItems[i].AvfHfmi);
                rowValueList.Add(excelItems[i].V1Hfmi);
                rowValueList.Add(excelItems[i].V2Hfmi);
                rowValueList.Add(excelItems[i].V3Hfmi);
                rowValueList.Add(excelItems[i].V4Hfmi);
                rowValueList.Add(excelItems[i].V5Hfmi);
                rowValueList.Add(excelItems[i].V6Hfmi);

                // 1. Create a local helper function to safely parse and calculate the ratio
                string CalculateRatio(string razStr, string shadowStr)
                {
                    double.TryParse(razStr, out double raz);
                    double.TryParse(shadowStr, out double shadow);

                    // Prevent division by zero and format to 2 decimal places using "F2"
                    return shadow != 0 ? ((raz / (shadow/2))*100.00).ToString("F2")+"%" : "0.00%";
                }

                // 2. Assign the current item to a variable to make the code shorter and easier to read
                var item = excelItems[i];

                // 3. Calculate and add all leads
                // NOTE: If rowValueList is a List<string>, add .ToString() at the end of each CalculateRatio call.
                rowValueList.Add(CalculateRatio(item.IRazArea, item.IShadowArea));
                rowValueList.Add(CalculateRatio(item.IiRazArea, item.IiShadowArea));
                rowValueList.Add(CalculateRatio(item.IiiRazArea, item.IiiShadowArea));
                rowValueList.Add(CalculateRatio(item.AvrRazArea, item.AvrShadowArea));
                rowValueList.Add(CalculateRatio(item.AvlRazArea, item.AvlShadowArea));
                rowValueList.Add(CalculateRatio(item.AvfRazArea, item.AvfShadowArea));
                rowValueList.Add(CalculateRatio(item.V1RazArea, item.V1ShadowArea));
                rowValueList.Add(CalculateRatio(item.V2RazArea, item.V2ShadowArea));
                rowValueList.Add(CalculateRatio(item.V3RazArea, item.V3ShadowArea));
                rowValueList.Add(CalculateRatio(item.V4RazArea, item.V4ShadowArea));
                rowValueList.Add(CalculateRatio(item.V5RazArea, item.V5ShadowArea));
                rowValueList.Add(CalculateRatio(item.V6RazArea, item.V6ShadowArea));

                for (int j = 0; j < rowValueList.Count; j++)
                {
                    row.CreateCell(j).SetCellValue(rowValueList[j].ToString());
                }
            }
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            DirectoryInfo info = new DirectoryInfo(path);

            string fullFilePath = info.ToString() + "\\" + targetExcelFileName;
            try
            {
                using (FileStream fs = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    workbook.Write(fs);
                    labelInfo.Text = "导出成功";
                }
            }
            catch (Exception e)
            {
                _log.Error("Excel export could not write " + targetExcelFileName + " (is it open in Excel?)", e);
                labelInfo.Text = "我异常了，你是不是打开了目标excel文件?";
            }
            
        }
        private const int PointsPerMinute = 6;
        private int SharpSmoothWin = 3;
        private bool hasSharpDecline(HyperQTest hyperQTest, SharpParam sharpParam)
        {
            for (LeadName i = LeadName.I; i <= LeadName.V6; i++)
            {
                var data = hyperQTest.getCurve(i);
                var y = data.Where((item, index) => item > 0).ToArray();
                double[] dy = Array.ConvertAll(y, d => (double)d);

                int maxSpanPts = (int)Math.Round(sharpParam.ParamMaxSpanMinutes * PointsPerMinute);

                var segments = HyperqTrends.DetectSharpDeclineSegmentsToTrough(
                    dy,
                    smoothWin: SharpSmoothWin,
                    minCumDrop: sharpParam.ParamMinCumDrop,
                    maxSpanPoints: maxSpanPts,
                    absDropThreshold: sharpParam.ParamAbsDrop,
                    resetAfterEvent: true,
                    isAnd: sharpParam.IsAnd
                );

                if (segments.Count > 0)
                    return true;
            }

            return false;
        }

        private void exportStressBsp(string targetExcelFileName, List<FileInfo> bspFiles)
        {
            if (bspFiles== null || bspFiles.Count == 0)
            {
                MessageBox.Show("没有找到任何bsp文件");
                return;
            }
            SharpParam sharpParam = SharpParam.Load();
            List<ExportExcelItem> excelItems = new List<ExportExcelItem>(2048);
            StreamWriter writer = null;
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            string filePath = path + "./error.txt";
            using (writer = new StreamWriter(filePath, append: false))
            {
                labelInfo.Text = "准备解析BSP文件...";
                this.progressBar1.Value = 0;
                
                for (int i = 0; i < bspFiles.Count; i++)
                {
                    if (this.IsDisposed)
                    {
                        return;
                    }
                    FileInfo fi = null;
                    try
                    {
                        fi = bspFiles[i];
                        HyperQTest hyperQTest = null;
                        labelInfo.Text = "正在解析BSP文件:" + fi.Name;
                        labelInfo.Update();
                        ExportExcelItem exportExcelItem = Util.Instance.parseBspfile(fi.FullName, out hyperQTest);

                        bool hasDecline = hasSharpDecline(hyperQTest, sharpParam);
                        exportExcelItem.SharpDecline = hasDecline ? "是" : "否";

                        excelItems.Add(exportExcelItem);
                        // add message pump
                        Application.DoEvents();
                    }
                    catch (Exception err)
                    {
                        _log.Error("Excel export: could not read " + (fi == null ? "?" : fi.FullName), err);
                        writer.WriteLine("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                            + err.Message + "innerException:" + (err.InnerException == null ? "" : err.InnerException.Message));
                    }
                    this.progressBar1.Value = i * 100 / bspFiles.Count;
                }
            }
            WriteItems2File(excelItems, targetExcelFileName);
            _log.Info("Stress Excel export finished: " + excelItems.Count + " of " + bspFiles.Count + " result(s) exported");
            MessageBox.Show(String.Format("导出完毕，共导出{0}条数据。错误信息保存在error.txt中", excelItems.Count));
        }

        private void WriteItems2File(List<ExportExcelItem> excelItems, string targetExcelFileName)
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string templatePath = Path.Combine(exeDir, "Templates", "template.xlsx");
            string resourceName = "BspUniform1.Resources.template.xlsx";

            labelInfo.Text = "准备写入Excel文件...";
            labelInfo.Update();
            this.progressBar1.Value = 0;

            IWorkbook workbook;

            if (File.Exists(templatePath))
            {
                using (FileStream fs = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    workbook = WorkbookFactory.Create(fs);
                }
            }
            else
            {
                Assembly assm = this.GetType().Assembly;
                using (Stream fsRead = assm.GetManifestResourceStream(resourceName))
                {
                    if (fsRead == null)
                        throw new FileNotFoundException($"模板文件未找到：{templatePath}，且未找到内嵌资源：{resourceName}");
                    workbook = WorkbookFactory.Create(fsRead);
                }
            }

            ISheet sheet = workbook.GetSheetAt(0);

            for (int i = 0; i < excelItems.Count; i++)
                {
                    if (excelItems[i].Name.Length == 0)
                    {
                        excelItems[i].Name= excelItems[i].Id;
                    }
                    labelInfo.Text = "写入Excel文件:" + excelItems[i].Name;
                    IRow row = sheet.CreateRow(1 + i);
                    labelInfo.Update();
                    this.progressBar1.Value = (i + 1) * 100 / excelItems.Count;
                    Application.DoEvents();
                    if (this.IsDisposed)
                    {
                        return;
                    }
                    List<string> rowValueList = new List<string>(512);
                    rowValueList.Add(excelItems[i].Name);
                    rowValueList.Add(excelItems[i].StartTime);
                    rowValueList.Add(excelItems[i].Gender);
                    rowValueList.Add(excelItems[i].Age);
                    rowValueList.Add(excelItems[i].Height);
                    rowValueList.Add(excelItems[i].Weight);
                    rowValueList.Add(excelItems[i].ExerciseTime);
                    rowValueList.Add(excelItems[i].MaxHeartRate);
                    rowValueList.Add(excelItems[i].MaxHeartRatePercentage);
                    rowValueList.Add(excelItems[i].QrsDuration);
                    rowValueList.Add(excelItems[i].MaxPower);
                    rowValueList.Add(excelItems[i].PostpeakRecoveryHeartRate);
                    rowValueList.Add(excelItems[i].NumberOfPositives);
                    rowValueList.Add(excelItems[i].PositiveLeads);
                    rowValueList.Add(excelItems[i].NumberOfBorders);
                    rowValueList.Add(excelItems[i].BorderLeads);
                    rowValueList.Add(excelItems[i].NoiseLeads);
                    rowValueList.Add(excelItems[i].HyperQConclusions);

                    rowValueList.Add(excelItems[i].IRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].IiRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].IiiRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].AvrRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].AvlRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].AvfRelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V1RelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V2RelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V3RelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V4RelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V5RelativeDeclineValue);
                    rowValueList.Add(excelItems[i].V6RelativeDeclineValue);

                    rowValueList.Add(excelItems[i].IAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].IiAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].IiiAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].AvrAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].AvlAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].AvfAbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V1AbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V2AbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V3AbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V4AbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V5AbsoluteDeclineValue);
                    rowValueList.Add(excelItems[i].V6AbsoluteDeclineValue);

                    rowValueList.Add(excelItems[i].IMaxVoltage);
                    rowValueList.Add(excelItems[i].IiMaxVoltage);
                    rowValueList.Add(excelItems[i].IiiMaxVoltage);
                    rowValueList.Add(excelItems[i].AvrMaxVoltage);
                    rowValueList.Add(excelItems[i].AvlMaxVoltage);
                    rowValueList.Add(excelItems[i].AvfMaxVoltage);
                    rowValueList.Add(excelItems[i].V1MaxVoltage);
                    rowValueList.Add(excelItems[i].V2MaxVoltage);
                    rowValueList.Add(excelItems[i].V3MaxVoltage);
                    rowValueList.Add(excelItems[i].V4MaxVoltage);
                    rowValueList.Add(excelItems[i].V5MaxVoltage);
                    rowValueList.Add(excelItems[i].V6MaxVoltage);

                    // relative decline max (first max)
                    rowValueList.Add(excelItems[i].IMaxVoltageTime);
                    rowValueList.Add(excelItems[i].IiMaxVoltageTime);
                    rowValueList.Add(excelItems[i].IiiMaxVoltageTime);
                    rowValueList.Add(excelItems[i].AvrMaxVoltageTime);
                    rowValueList.Add(excelItems[i].AvlMaxVoltageTime);
                    rowValueList.Add(excelItems[i].AvfMaxVoltageTime);
                    rowValueList.Add(excelItems[i].V1MaxVoltageTime);
                    rowValueList.Add(excelItems[i].V2MaxVoltageTime);
                    rowValueList.Add(excelItems[i].V3MaxVoltageTime);
                    rowValueList.Add(excelItems[i].V4MaxVoltageTime);
                    rowValueList.Add(excelItems[i].V5MaxVoltageTime);
                    rowValueList.Add(excelItems[i].V6MaxVoltageTime);

                    // relative decline mix (first max)
                    rowValueList.Add(excelItems[i].IMinimumVoltage);
                    rowValueList.Add(excelItems[i].IiMinimumVoltage);
                    rowValueList.Add(excelItems[i].IiiMinimumVoltage);
                    rowValueList.Add(excelItems[i].AvrMinimumVoltage);
                    rowValueList.Add(excelItems[i].AvlMinimumVoltage);
                    rowValueList.Add(excelItems[i].AvfMinimumVoltage);
                    rowValueList.Add(excelItems[i].V1MinimumVoltage);
                    rowValueList.Add(excelItems[i].V2MinimumVoltage);
                    rowValueList.Add(excelItems[i].V3MinimumVoltage);
                    rowValueList.Add(excelItems[i].V4MinimumVoltage);
                    rowValueList.Add(excelItems[i].V5MinimumVoltage);
                    rowValueList.Add(excelItems[i].V6MinimumVoltage);

                    rowValueList.Add(excelItems[i].IMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].IiMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].IiiMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].AvrMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].AvlMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].AvfMinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V1MinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V2MinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V3MinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V4MinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V5MinimumVoltageTime);
                    rowValueList.Add(excelItems[i].V6MinimumVoltageTime);

                    rowValueList.Add(excelItems[i].IInitialVoltage);
                    rowValueList.Add(excelItems[i].IiInitialVoltage);
                    rowValueList.Add(excelItems[i].IiiInitialVoltage);
                    rowValueList.Add(excelItems[i].AvrInitialVoltage);
                    rowValueList.Add(excelItems[i].AvlInitialVoltage);
                    rowValueList.Add(excelItems[i].AvfInitialVoltage);
                    rowValueList.Add(excelItems[i].V1InitialVoltage);
                    rowValueList.Add(excelItems[i].V2InitialVoltage);
                    rowValueList.Add(excelItems[i].V3InitialVoltage);
                    rowValueList.Add(excelItems[i].V4InitialVoltage);
                    rowValueList.Add(excelItems[i].V5InitialVoltage);
                    rowValueList.Add(excelItems[i].V6InitialVoltage);

                    ////////
                    rowValueList.Add(excelItems[i].IMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].IiMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].IiiMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].AvrMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].AvlMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].AvfMaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V1MaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V2MaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V3MaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V4MaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V5MaxVoltageInWholeRange);
                    rowValueList.Add(excelItems[i].V6MaxVoltageInWholeRange);

                    rowValueList.Add(excelItems[i].IMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].IiMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].IiiMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvrMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvlMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvfMaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V1MaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V2MaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V3MaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V4MaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V5MaxTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V6MaxTimeInWholeRange);

                    rowValueList.Add(excelItems[i].IMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].IiMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].IiiMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].AvrMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].AvlMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].AvfMinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V1MinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V2MinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V3MinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V4MinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V5MinValueInWholeRange);
                    rowValueList.Add(excelItems[i].V6MinValueInWholeRange);

                    rowValueList.Add(excelItems[i].IMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].IiMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].IiiMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvrMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvlMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].AvfMinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V1MinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V2MinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V3MinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V4MinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V5MinTimeInWholeRange);
                    rowValueList.Add(excelItems[i].V6MinTimeInWholeRange);
                    /////////
                    rowValueList.Add(excelItems[i].IAverageVoltage);
                    rowValueList.Add(excelItems[i].IiAverageVoltage);
                    rowValueList.Add(excelItems[i].IiiAverageVoltage);
                    rowValueList.Add(excelItems[i].AvrAverageVoltage);
                    rowValueList.Add(excelItems[i].AvlAverageVoltage);
                    rowValueList.Add(excelItems[i].AvfAverageVoltage);
                    rowValueList.Add(excelItems[i].V1AverageVoltage);
                    rowValueList.Add(excelItems[i].V2AverageVoltage);
                    rowValueList.Add(excelItems[i].V3AverageVoltage);
                    rowValueList.Add(excelItems[i].V4AverageVoltage);
                    rowValueList.Add(excelItems[i].V5AverageVoltage);
                    rowValueList.Add(excelItems[i].V6AverageVoltage);
                    //////
                    ///
                    rowValueList.Add(excelItems[i].IMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].IiMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].IiiMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].AvrMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].AvlMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].AvfMaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V1MaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V2MaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V3MaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V4MaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V5MaxVoltageInRest);
                    rowValueList.Add(excelItems[i].V6MaxVoltageInRest);

                    /////
                    rowValueList.Add(excelItems[i].IMaxTimeInRest);
                    rowValueList.Add(excelItems[i].IiMaxTimeInRest);
                    rowValueList.Add(excelItems[i].IiiMaxTimeInRest);
                    rowValueList.Add(excelItems[i].AvrMaxTimeInRest);
                    rowValueList.Add(excelItems[i].AvlMaxTimeInRest);
                    rowValueList.Add(excelItems[i].AvfMaxTimeInRest);
                    rowValueList.Add(excelItems[i].V1MaxTimeInRest);
                    rowValueList.Add(excelItems[i].V2MaxTimeInRest);
                    rowValueList.Add(excelItems[i].V3MaxTimeInRest);
                    rowValueList.Add(excelItems[i].V4MaxTimeInRest);
                    rowValueList.Add(excelItems[i].V5MaxTimeInRest);
                    rowValueList.Add(excelItems[i].V6MaxTimeInRest);

                    rowValueList.Add(excelItems[i].IMinVoltageInRest);
                    rowValueList.Add(excelItems[i].IiMinVoltageInRest);
                    rowValueList.Add(excelItems[i].IiiMinVoltageInRest);
                    rowValueList.Add(excelItems[i].AvrMinVoltageInRest);
                    rowValueList.Add(excelItems[i].AvlMinVoltageInRest);
                    rowValueList.Add(excelItems[i].AvfMinVoltageInRest);
                    rowValueList.Add(excelItems[i].V1MinVoltageInRest);
                    rowValueList.Add(excelItems[i].V2MinVoltageInRest);
                    rowValueList.Add(excelItems[i].V3MinVoltageInRest);
                    rowValueList.Add(excelItems[i].V4MinVoltageInRest);
                    rowValueList.Add(excelItems[i].V5MinVoltageInRest);
                    rowValueList.Add(excelItems[i].V6MinVoltageInRest);

                    rowValueList.Add(excelItems[i].IMinTimeInRest);
                    rowValueList.Add(excelItems[i].IiMinTimeInRest);
                    rowValueList.Add(excelItems[i].IiiMinTimeInRest);
                    rowValueList.Add(excelItems[i].AvrMinTimeInRest);
                    rowValueList.Add(excelItems[i].AvlMinTimeInRest);
                    rowValueList.Add(excelItems[i].AvfMinTimeInRest);
                    rowValueList.Add(excelItems[i].V1MinTimeInRest);
                    rowValueList.Add(excelItems[i].V2MinTimeInRest);
                    rowValueList.Add(excelItems[i].V3MinTimeInRest);
                    rowValueList.Add(excelItems[i].V4MinTimeInRest);
                    rowValueList.Add(excelItems[i].V5MinTimeInRest);
                    rowValueList.Add(excelItems[i].V6MinTimeInRest);

                    rowValueList.Add(excelItems[i].IRestVoltage);
                    rowValueList.Add(excelItems[i].IiRestVoltage);
                    rowValueList.Add(excelItems[i].IiiRestVoltage);
                    rowValueList.Add(excelItems[i].AvrRestVoltage);
                    rowValueList.Add(excelItems[i].AvlRestVoltage);
                    rowValueList.Add(excelItems[i].AvfRestVoltage);
                    rowValueList.Add(excelItems[i].V1RestVoltage);
                    rowValueList.Add(excelItems[i].V2RestVoltage);
                    rowValueList.Add(excelItems[i].V3RestVoltage);
                    rowValueList.Add(excelItems[i].V4RestVoltage);
                    rowValueList.Add(excelItems[i].V5RestVoltage);
                    rowValueList.Add(excelItems[i].V6RestVoltage);

                    rowValueList.Add(excelItems[i].IMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].IiMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].IiiMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvrMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvlMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvfMaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V1MaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V2MaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V3MaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V4MaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V5MaxVoltageInExercise);
                    rowValueList.Add(excelItems[i].V6MaxVoltageInExercise);

                    rowValueList.Add(excelItems[i].IMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].IiMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].IiiMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].AvrMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].AvlMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].AvfMaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V1MaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V2MaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V3MaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V4MaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V5MaxTimeInExercise);
                    rowValueList.Add(excelItems[i].V6MaxTimeInExercise);

                    rowValueList.Add(excelItems[i].IMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].IiMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].IiiMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvrMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvlMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].AvfMinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V1MinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V2MinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V3MinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V4MinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V5MinVoltageInExercise);
                    rowValueList.Add(excelItems[i].V6MinVoltageInExercise);

                    rowValueList.Add(excelItems[i].IMinTimeInExercise);
                    rowValueList.Add(excelItems[i].IiMinTimeInExercise);
                    rowValueList.Add(excelItems[i].IiiMinTimeInExercise);
                    rowValueList.Add(excelItems[i].AvrMinTimeInExercise);
                    rowValueList.Add(excelItems[i].AvlMinTimeInExercise);
                    rowValueList.Add(excelItems[i].AvfMinTimeInExercise);
                    rowValueList.Add(excelItems[i].V1MinTimeInExercise);
                    rowValueList.Add(excelItems[i].V2MinTimeInExercise);
                    rowValueList.Add(excelItems[i].V3MinTimeInExercise);
                    rowValueList.Add(excelItems[i].V4MinTimeInExercise);
                    rowValueList.Add(excelItems[i].V5MinTimeInExercise);
                    rowValueList.Add(excelItems[i].V6MinTimeInExercise);

                    rowValueList.Add(excelItems[i].IExerciseVoltage);
                    rowValueList.Add(excelItems[i].IiExerciseVoltage);
                    rowValueList.Add(excelItems[i].IiiExerciseVoltage);
                    rowValueList.Add(excelItems[i].AvrExerciseVoltage);
                    rowValueList.Add(excelItems[i].AvlExerciseVoltage);
                    rowValueList.Add(excelItems[i].AvfExerciseVoltage);
                    rowValueList.Add(excelItems[i].V1ExerciseVoltage);
                    rowValueList.Add(excelItems[i].V2ExerciseVoltage);
                    rowValueList.Add(excelItems[i].V3ExerciseVoltage);
                    rowValueList.Add(excelItems[i].V4ExerciseVoltage);
                    rowValueList.Add(excelItems[i].V5ExerciseVoltage);
                    rowValueList.Add(excelItems[i].V6ExerciseVoltage);

                    rowValueList.Add(excelItems[i].IMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].IiMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].IiiMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvrMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvlMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvfMaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V1MaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V2MaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V3MaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V4MaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V5MaxVoltageInRecover);
                    rowValueList.Add(excelItems[i].V6MaxVoltageInRecover);

                    rowValueList.Add(excelItems[i].IMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].IiMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].IiiMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].AvrMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].AvlMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].AvfMaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V1MaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V2MaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V3MaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V4MaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V5MaxTimeInRecover);
                    rowValueList.Add(excelItems[i].V6MaxTimeInRecover);

                    rowValueList.Add(excelItems[i].IMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].IiMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].IiiMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvrMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvlMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].AvfMinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V1MinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V2MinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V3MinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V4MinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V5MinVoltageInRecover);
                    rowValueList.Add(excelItems[i].V6MinVoltageInRecover);

                    rowValueList.Add(excelItems[i].IMinTimeInRecover);
                    rowValueList.Add(excelItems[i].IiMinTimeInRecover);
                    rowValueList.Add(excelItems[i].IiiMinTimeInRecover);
                    rowValueList.Add(excelItems[i].AvrMinTimeInRecover);
                    rowValueList.Add(excelItems[i].AvlMinTimeInRecover);
                    rowValueList.Add(excelItems[i].AvfMinTimeInRecover);
                    rowValueList.Add(excelItems[i].V1MinTimeInRecover);
                    rowValueList.Add(excelItems[i].V2MinTimeInRecover);
                    rowValueList.Add(excelItems[i].V3MinTimeInRecover);
                    rowValueList.Add(excelItems[i].V4MinTimeInRecover);
                    rowValueList.Add(excelItems[i].V5MinTimeInRecover);
                    rowValueList.Add(excelItems[i].V6MinTimeInRecover);

                    rowValueList.Add(excelItems[i].IRecoveryVoltage);
                    rowValueList.Add(excelItems[i].IiRecoveryVoltage);
                    rowValueList.Add(excelItems[i].IiiRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvrRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvlRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvfRecoveryVoltage);
                    rowValueList.Add(excelItems[i].V1RecoveryVoltage);
                    rowValueList.Add(excelItems[i].V2RecoveryVoltage);
                    rowValueList.Add(excelItems[i].V3RecoveryVoltage);
                    rowValueList.Add(excelItems[i].V4RecoveryVoltage);
                    rowValueList.Add(excelItems[i].V5RecoveryVoltage);
                    rowValueList.Add(excelItems[i].V6RecoveryVoltage);

                    string diffOfTwoString(string left, string right)
                    {
                        return Math.Abs(int.Parse(left) - int.Parse(right)) + "";
                    }
                    rowValueList.Add(diffOfTwoString(excelItems[i].IMaxTimeInExercise, excelItems[i].IMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiMaxTimeInExercise, excelItems[i].IiMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiiMaxTimeInExercise, excelItems[i].IiiMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvrMaxTimeInExercise, excelItems[i].AvrMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvlMaxTimeInExercise, excelItems[i].AvlMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvfMaxTimeInExercise, excelItems[i].AvfMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V1MaxTimeInExercise, excelItems[i].V1MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V2MaxTimeInExercise, excelItems[i].V2MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V3MaxTimeInExercise, excelItems[i].V3MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V4MaxTimeInExercise, excelItems[i].V4MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V5MaxTimeInExercise, excelItems[i].V5MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V6MaxTimeInExercise, excelItems[i].V6MinTimeInRest));

                    rowValueList.Add(diffOfTwoString(excelItems[i].IMaxTimeInRecover, excelItems[i].IMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiMaxTimeInRecover, excelItems[i].IiMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiiMaxTimeInRecover, excelItems[i].IiiMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvrMaxTimeInRecover, excelItems[i].AvrMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvlMaxTimeInRecover, excelItems[i].AvlMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvfMaxTimeInRecover, excelItems[i].AvfMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V1MaxTimeInRecover, excelItems[i].V1MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V2MaxTimeInRecover, excelItems[i].V2MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V3MaxTimeInRecover, excelItems[i].V3MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V4MaxTimeInRecover, excelItems[i].V4MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V5MaxTimeInRecover, excelItems[i].V5MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].V6MaxTimeInRecover, excelItems[i].V6MinTimeInExercise));

                    rowValueList.Add(excelItems[i].IWaveType);
                    rowValueList.Add(excelItems[i].IiWaveType);
                    rowValueList.Add(excelItems[i].IiiWaveType);
                    rowValueList.Add(excelItems[i].AvrWaveType);
                    rowValueList.Add(excelItems[i].AvlWaveType);
                    rowValueList.Add(excelItems[i].AvfWaveType);
                    rowValueList.Add(excelItems[i].V1WaveType);
                    rowValueList.Add(excelItems[i].V2WaveType);
                    rowValueList.Add(excelItems[i].V3WaveType);
                    rowValueList.Add(excelItems[i].V4WaveType);
                    rowValueList.Add(excelItems[i].V5WaveType);
                    rowValueList.Add(excelItems[i].V6WaveType);

                    rowValueList.Add(excelItems[i].MiResultOfAnn);
                    rowValueList.Add(excelItems[i].SharpDecline);

                for (int j = 0; j < rowValueList.Count; j++)
                    {
                        bool isPureDigital(string str)
                        {
                            try
                            {
                                double.Parse(rowValueList[j].ToString());
                                return true;
                            }
                            catch (Exception e)
                            {
                                return false;
                            }
                        }
                        var temp = rowValueList[j] == null ? "" : rowValueList[j].ToString();
                        if (isPureDigital(temp) && temp.Length > 0)
                        {
                            row.CreateCell(j).SetCellValue(rowValueList[j] == null ? 0.0 : double.Parse(rowValueList[j].ToString()));
                        }
                        else
                        {
                            row.CreateCell(j).SetCellValue(rowValueList[j] == null ? "" : rowValueList[j].ToString());
                        }
                    }
                }
                String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
                DirectoryInfo info = new DirectoryInfo(path);

                string fullFilePath = info.ToString() + "\\" + targetExcelFileName;
                try
                {
                    using (FileStream fs = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        workbook.Write(fs);
                        labelInfo.Text = "导出成功";
                    }
                }
                catch (Exception e)
                {
                    _log.Error("Excel export could not write " + targetExcelFileName + " (is it open in Excel?)", e);
                    labelInfo.Text = "我异常了，你是不是打开了目标excel文件?";
                }
        }
    }
}
