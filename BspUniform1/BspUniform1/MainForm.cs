using BspUniform1.AcdAnalysis;
using BspUniform1.bspFileFormat;
using Microsoft.Win32;
using NPOI.HPSF;
using NPOI.OpenXml4Net.OPC;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ScottPlot;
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
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace BspUniform1
{
    public partial class MainForm : Form
    {
        private const string HisConnectorPathKey = "HisConnectorPath";
        private const string HyperQContextMenuKey = "EnableHyperQContextMenu";

        public AcdResultForm acdResultForm = null;

        public static int EXE_RANGE = 180;
        private System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private string currentXmlFileName = "";
        public string CurrentXmlFileName { get => currentXmlFileName; 
            set  { 
                currentXmlFileName = value;
                this.hyperQ趋势图ToolStripMenuItem.Visible = currentXmlFileName != null && currentXmlFileName.Length > 0;
            }
        }

        // Put near the top of the form class
        private readonly string _statusFile =
            Path.Combine(Application.StartupPath, "CurrentXmlFile.txt");

        private string currentJsonFileName = "";
        public string CurrentJsonFileName { get => currentJsonFileName; set => currentJsonFileName = value; }

        private string currentBspFileName = "";
        public string CurrentBspFileName { get => currentBspFileName; set => currentBspFileName = value; }

        private IExportExcelItem currentExportExcelItem = null;
        public IExportExcelItem CurrentExportExcelItem { get => currentExportExcelItem; set => currentExportExcelItem = value; }

        private const int TimeLimitation = 120;
        
        public MainForm()
        {
            InitializeComponent();
            // Shift + right-click anywhere in the window: the helper programs (ToolsMenu).
            ToolsMenu.Attach(this);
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

            string workpath = Util.WorkingFolderOf(exeFile);

            Process pro = new Process();//打开程序B
            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            // pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = exeFile; //启动的程序路径
            Util.StartProcess(pro, false);
        }

        private Button btnStartHyperQ => startHyperQ;  // alias for readability

        // ❷ REPLACEMENT CLICK-HANDLER
        private void startHyperQ_Click(object sender, EventArgs e)
        {
            // Disable immediately to prevent double-clicks
            btnStartHyperQ.Enabled = false;

            // Run everything else on a background Task
            Task.Run(() =>
            {
                try
                {
                    RunHyperQWorkflow();   // <-- your existing logic moved into a method
                }
                catch (Exception ex)
                {
                    // Optional: log or show message (must marshal to UI thread)
                    BeginInvoke(new Action(() =>
                        MessageBox.Show($"HyperQ 分析失败: {ex.Message}")));
                }
                finally
                {
                    // Re-enable button on the UI thread
                    BeginInvoke(new Action(() => btnStartHyperQ.Enabled = true));
                }
            });
        }

        // ❸ ALL FORMER CONTENT OF startHyperQ_Click MOVED HERE UNCHANGED
        private void RunHyperQWorkflow()
        {


            if (!TryGetHyperQPaths(out var exePath, out var restPath))
                return;

            if (!TryGetDataFile(out var xmlFile))
                return;

            File.WriteAllText(_statusFile, CurrentXmlFileName);

            WaitForFileUnlock(xmlFile);

            var bspFile = Util.Instance.ChangeInputFilenameSuffix(xmlFile, "_bsp");
            var jsonFile = Util.Instance.ChangeInputFilenameSuffix(xmlFile, ".json");

            switch (Util.Instance.GetFileType(xmlFile))
            {
                case ECG_TYPE.REST:
                    ProcessRestAnalysis(xmlFile, ref bspFile);
                    break;
                case ECG_TYPE.STRESS:
                    ProcessStressAnalysis(xmlFile, bspFile, jsonFile);
                    break;
                default:
                    MessageBox.Show("Unsupported ECG type.");
                    break;
            }
        }


        private bool TryGetHyperQPaths(out string exePath, out string restPath)
        {
            exePath = null;
            restPath = null;
            try
            {
                var settings = cfg.AppSettings.Settings;
                exePath = Util.ResolveAppPath(settings["HyperQPath"]?.Value);
                restPath = Util.ResolveAppPath(settings["HyperQRestPath"]?.Value);
                if (string.IsNullOrWhiteSpace(exePath) || string.IsNullOrWhiteSpace(restPath))
                    throw new ConfigurationErrorsException("HyperQ paths are not configured.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"HyperQ 配置错误: {ex.Message}");
                return false;
            }
        }

        private bool TryGetDataFile(out string xmlFile)
        {
            xmlFile = Util.Instance.getLatestEcgFile(ECG_TYPE.ALL);
            if (string.IsNullOrEmpty(xmlFile) || xmlFile.Length < 1)
            {
                MessageBox.Show("未找到 ECG 数据文件。");
                return false;
            }
            return true;
        }

        private void ProcessRestAnalysis(string xmlFile, ref string bspFile)
        {
            // 1. Launch REST analysis
            var analysisThread = Util.Instance.createRestAnalysisThread(xmlFile);
            analysisThread.Start();

            // 2. 新版静息引擎直接读取原始 XML，结果写在输入文件旁边，
            //    文件名为 <名称>_bsp，不再有旧版的 new_ 前缀。
            bspFile = Util.Instance.getRestBspFileName(xmlFile);

            Util.Instance.WaitForFileReadyWithTimeLimitation(bspFile, TimeLimitation);

            // 3. Wave recognition
            // _ = Util.Instance.StartRestWaveRecgThread(bspFile, out var waveJson);

            // 4. BSP parsing
            BspUniform1.bspFileFormat.HyperQTest restTest;
            CurrentExportExcelItem = Util.Instance.parseRestBspfile(bspFile, out restTest);
        }

        private void ProcessStressAnalysis(string xmlFile, string bspFile, string jsonFile)
        {
            // 1. Launch STRESS analysis
            Util.Instance.createStressAnalysisThreadWithStressUI(xmlFile, false).Start();
            Util.Instance.WaitForFileReadyWithTimeLimitation(bspFile, TimeLimitation);

            // 2. ACD processing
            //var acdThread = Util.Instance.StartAcdThread(bspFile, jsonFile);

            // 3. BSP parsing
            BspUniform1.HyperQTest stressTest;
            CurrentExportExcelItem = Util.Instance.parseBspfile(bspFile, out stressTest);

            //acdThread.Join();
        }

        private void WaitForFileUnlock(string path)
        {
            waitWhenFileLocked(path);
        }

        private void SetDataPathLabel(string path)
        {
            setLabelDataPath(path);
        }


        private void createAnEmptyJsonFile(string jsonFileName)
        {
            File.WriteAllText(jsonFileName, "{}");
        }

        private void showAcdResultFormOfFile()
        {
            if(CurrentExportExcelItem == null)
            {
                return;
            }
            Util.Instance.WaitForFileReadyWithTimeLimitation(CurrentJsonFileName, TimeLimitation);
            // test if the json file exist
            if (!Util.Instance.IsFileExists(CurrentJsonFileName))
            {
                MessageBox.Show(String.Format("没有找到对应的Json文件:{0}，请删除bsp文件，重新分析。",CurrentJsonFileName));
                return;
            }
            if (this.acdResultForm == null || this.acdResultForm.IsDisposed)
            {
                this.acdResultForm = null;
                this.acdResultForm = new AcdResultForm();
            }
            this.acdResultForm.setExportExcelItem(CurrentExportExcelItem);
            this.acdResultForm.setJsonFileName(CurrentJsonFileName);
            this.acdResultForm.parseJsonFile(CurrentJsonFileName);
            this.acdResultForm.MyParentForm = this;
            this.acdResultForm.Show();
        }

        private void startAcdAnalysis(string acdAnalysisPath, string inputfile, string output)
        {
            Process pro = new Process();//打开程序B
            string workpath = Util.WorkingFolderOf(acdAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = acdAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile, output);
            Util.StartProcess(pro, true);
        }

        private string createExeArguments(string input, string output)
        {
            return string.Format(" -i \"{0}\" -o \"{1}\"", input, output);
        }

        private void waitWhenFileLocked(string latestFile)
        {
            int loopCount = 0;
            while (Util.Instance.IsFileLocked(latestFile))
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

        private void startSetting_Click(object sender, EventArgs e)
        {
            Setting formSetting = new Setting();
            formSetting.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyUiType();

            if (!IsHyperQContextMenuEnabled())
            {
                this.startHyperQ.ContextMenuStrip = null;
            }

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
                setLabelDataPath(Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value));
            }

            var watcher = new FileSystemWatcher
            {
                Path = Path.GetDirectoryName(_statusFile),
                Filter = Path.GetFileName(_statusFile),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
                EnableRaisingEvents = true
            };

            // React to changes
            watcher.Changed += (s, ev) =>
            {
                // Read the file; wrap in retry logic because the writer may still hold it
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        var text = File.ReadAllText(_statusFile);
                        BeginInvoke(new Action(() => labelDataPath.Text = text));
                        break;
                    }
                    catch (IOException) { Thread.Sleep(50); }
                }
            };

        }

        private void ApplyUiType()
        {
            bool changshaUi = Program.IsChangshaUi();
            bool xiangxiUi = Program.IsXiangxiUi();
            this.Text = changshaUi
                ? "运动负荷试验测试系统"
                : "心电工作站";
            this.label1.Text = changshaUi
                ? "Copyright © 2020 毕胜普生物科技有限公司. "
                : "Copyright © 2020 毕胜普生物科技（湖南）有限公司.";
            this.toolStripMenuItem2.Visible = xiangxiUi;
            this.批量分析静息期高频ToolStripMenuItem.Visible = xiangxiUi;
            this.toolStripMenuItem3.Visible = !xiangxiUi;
            this.分析恢复期高频ToolStripMenuItem.Visible = !xiangxiUi;
            this.数据批量分析ToolStripMenuItem.Visible = !xiangxiUi;
        }

        public void setLabelDataPath(string dataPath)
        {
            this.labelDataPath.Text = "数据：" + dataPath ;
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
        // 文件列表: the data folder's recordings (数据浏览分析). The HIS connector it used to start
        // is now the button's right-click item HIS连接工具 (toolStripMenuItem9_Click).
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            ReAnalyzer restReAnalyzer = new ReAnalyzer();
            restReAnalyzer.Show();
        }

        // An unset or wrong path is reported by Util.StartProcess (设置 → 数据与报告).
        private bool TryStartHisConnector()
        {
            string hisConnectorPath = Util.ResolveAppPath(cfg.AppSettings.Settings[HisConnectorPathKey]?.Value);

            try
            {
                Process pro = new Process();
                pro.StartInfo.UseShellExecute = true;
                pro.StartInfo.FileName = hisConnectorPath;

                string workPath = Util.WorkingFolderOf(hisConnectorPath);
                if (!string.IsNullOrWhiteSpace(workPath) && Directory.Exists(workPath))
                {
                    pro.StartInfo.WorkingDirectory = workPath;
                }

                return Util.StartProcess(pro, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("HIS连接程序启动失败：" + ex.Message);
                return false;
            }
        }

        private void startHyperQ_MouseHover(object sender, EventArgs e)
        {
            this.startHyperQ.Image = Properties.Resources.bt02_xuanfu;
            this.label2.Text = "启动心电数据分析软件，分析心电信号。";
        }

        private void buttonPrint_MouseHover(object sender, EventArgs e)
        {
            this.buttonPrint.Image = Properties.Resources.bt05_xuanfu;
            this.label2.Text = "显示数据文件列表，浏览、分析和打印检测数据。右键可启动HIS连接工具。";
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

        private void buttonPrint_MouseLeave(object sender, EventArgs e)
        {
            this.buttonPrint.Image = Properties.Resources.bt05;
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

        public string partialAnalyze(string suffix, Boolean overwrite, Boolean quiet = false)
        {

            string latestFile = CurrentXmlFileName;
            if (latestFile.Length == 0)
            {
                MessageBox.Show("请先打开一个测试。");
                return "";
            }
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("请确认是否删除了打开的文件。");
                return "";
            }
            bool alreadyDone = false;
            string recoverPeriodFileName = getPeroidFile(latestFile, suffix, overwrite, out alreadyDone);
            Util.Instance.openRest(recoverPeriodFileName,false, quiet);
            return recoverPeriodFileName;
        }

        public void batchPartialAnalyze(string suffix, Boolean overwrite, Boolean quiet = false)
        {
            // get current data path
            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return ;
            }
            string dataPath = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);

            // get all xml files
            DirectoryInfo dir = new DirectoryInfo(dataPath);
            FileInfo[] files = dir.GetFiles("*.xml");
            if (files.Length == 0)
            {
                MessageBox.Show("没有找到xml文件。");
                return;
            }
            
            List<FileInfo> largeFiles = new List<FileInfo>();
            int count = 0;
            foreach (FileInfo file in files)
            {
                try
                {
                    if (file.Length > 30 * 1024 * 1024)
                    {
                        bool alreadyDone = false;
                        string recoverPeriodFileName = getPeroidFile(file.FullName, suffix, overwrite, out alreadyDone);
                        if (!alreadyDone)
                        {
                            Util.Instance.openRest(recoverPeriodFileName, false, quiet);
                        }
                    }
                    count++;
                    if (count > 50)
                    {
                        string regPath1 = Application.StartupPath + @"\restReg.reg";
                        string regPath2 = Application.StartupPath + @"\stressReg.reg";
                        Util.Instance.ExecuteReg(regPath1);
                        Util.Instance.ExecuteReg(regPath2);
                        count = 0;
                    }
                }catch
                {
                    continue;
                }

            }
            return;
        }

        private string getPeroidFile(string sourceFile, string suffix, Boolean overwrite,out Boolean alreadyDone)
        {
            FileExtractor.Instance.openFile(sourceFile);
            alreadyDone = false;
            if (!FileExtractor.Instance.isEdanFile())
            {
                MessageBox.Show("不支持的文件格式，请联系系统管理员。");
                return "";
            }

            FileExtractor.Instance.getExerciseRange();

            string targetFileName = Util.Instance.getTargetFileNameIfExists(sourceFile, suffix);
            bool alreadyHasFile = targetFileName.Length != 0;
            alreadyDone = alreadyHasFile;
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

            string recoverPeriodFileName = FileExtractor.Instance.duplicateXmlFile(sourceFile, suffix);
            FileExtractor.Instance.clearRedundantInfo(recoverPeriodFileName, suffix);
            FileExtractor.Instance.addPatientNameWithSuffix(recoverPeriodFileName, suffix);
            return recoverPeriodFileName;
        }

        public const int BSP_EXERCISE_FILE_SIZE_THRESHOLD = 700 * 1024;

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // 默认屏蔽“高频QRS数据处理”按钮上的右键菜单，只有配置为 true 时才弹出。
            e.Cancel = !IsHyperQContextMenuEnabled();
        }

        /// <summary>
        /// 读取 EnableHyperQContextMenu 配置，缺省或非 true 时表示右键菜单被屏蔽。
        /// </summary>
        private bool IsHyperQContextMenuEnabled()
        {
            string enabled = this.cfg.AppSettings.Settings[HyperQContextMenuKey]?.Value;
            return "true".Equals(enabled, StringComparison.OrdinalIgnoreCase);
        }

        private void ExportAllStressDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("不支持此功能，请联系系统管理员。");
            //handleExport(ECG_TYPE.STRESS);
        }

        private void ExportAllRestDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("不支持此功能，请联系系统管理员。");
            // handleExport(ECG_TYPE.REST);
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

        private void batchAnalyseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BatchAnalyzer batchAnalyzer = new BatchAnalyzer();
            batchAnalyzer.ShowDialog();
        }

        private void RestDataReAnalyzeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReAnalyzer restReAnalyzer = new ReAnalyzer();
            restReAnalyzer.ShowDialog();
        }

        public void toggleShowToolBox(bool show)
        {
            // this.showToolbox.Checked = show;
        }

        private void showToolbox_CheckedChanged(object sender, EventArgs e)
        {
            if(this.CurrentXmlFileName.Length == 0)
            {
                return;
            }
            // convert sender to checkbox
            CheckBox cb = sender as CheckBox;
            if (cb.Checked)
            {
                // showAcdResultFormOfFile();
            }
            else
            {
                if(this.acdResultForm!=null)
                {
                    this.acdResultForm.Close();
                    this.acdResultForm = null;
                }
            }
        }

        // HIS连接工具 (the 文件列表 button's right-click item).
        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            TryStartHisConnector();
        }

        private void hyperQ趋势图ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isAnyFileOpened = this.CurrentXmlFileName.Length > 0;
            if (!isAnyFileOpened)
            {
                MessageBox.Show("请先打开一个xml文件");
                return;
            }
            ECG_TYPE ecgType = Util.Instance.GetFileType(this.CurrentXmlFileName);
            if (ecgType == ECG_TYPE.STRESS)
            {
                HyperqTrends hyperqTrends = new HyperqTrends();
                Util.Instance.KillProcess("HyperQAnalysis");
                hyperqTrends.Show();
            }
            else
            {
                HyperqRestWave hyperqRestWave = new HyperqRestWave();
                Util.Instance.KillProcess("HyperQAnalysisRest");
                hyperqRestWave.Show();
            }

        }

        private void 批量分析静息期高频ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("程序将从路径中所有的运动心电数据中提取静息阶段的心电图，并展示其高频部分，将消耗点数。你确定要开始吗？", "提示", MessageBoxButtons.OKCancel);
            if (DialogResult.Cancel == result)
            {
                return;
            }
            batchPartialAnalyze(FileExtractor.REST_SUFFIX, false,true);
        }

        private void 冠脉狭窄诊断ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CombinedMedicalAnalysisForm restReAnalyzer = new AcdAnalysis.CombinedMedicalAnalysisForm();
            restReAnalyzer.Show();
        }
    }
}
