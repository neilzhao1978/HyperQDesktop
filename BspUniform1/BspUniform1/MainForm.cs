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
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace BspUniform1
{
    public partial class MainForm : Form
    {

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
            // pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = exeFile; //启动的程序路径
            pro.Start();
        }

        private void startHyperQ_Click(object sender, EventArgs e)
        {
            string hyperqExePath = "";
            string hyperQRestPath = "";
            try
            {
                hyperqExePath = this.cfg.AppSettings.Settings["HyperQPath"].Value;
                hyperQRestPath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;
            }
            catch (Exception exception)
            {
                MessageBox.Show("大抵是没有配置HyperQ路径。"+ exception.Message);
                return;
            }

            bool hasFilePath = this.cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }

            CurrentXmlFileName = Util.Instance.getLatestEcgFile(ECG_TYPE.ALL);
            if(CurrentXmlFileName.Length <= 0)
            {
                return;
            }

            this.setLabelDataPath(CurrentXmlFileName);

            waitWhenFileLocked(CurrentXmlFileName);
            CurrentBspFileName = Util.Instance.ChangeInputFilenameSuffix(CurrentXmlFileName, "_bsp");
            
            ECG_TYPE ecgType = Util.Instance.GetFileType(CurrentXmlFileName);
            string acdPath = Util.Instance.AcdExeFile;
            CurrentJsonFileName = Util.Instance.ChangeInputFilenameSuffix(CurrentXmlFileName, ".json");

            if (ecgType == ECG_TYPE.REST)
            {
                Thread thread = Util.Instance.createRestAnalysisThread(CurrentXmlFileName);
                thread.Start();
                // get file name of path 
                string pureFileName = Path.GetFileName(CurrentXmlFileName);
                // remove suffix
                string pureFileNameWithoutSuffix = pureFileName.Substring(0, pureFileName.LastIndexOf("."));

                string newFileName = "new_" + pureFileNameWithoutSuffix;

                CurrentBspFileName = CurrentBspFileName.Replace(pureFileNameWithoutSuffix, newFileName);

                Util.Instance.WaitForFileReadyWithTimeLimitation(CurrentBspFileName, TimeLimitation);

                // TODO analysis rest wave type.
                string jsonFile;
                Thread thread2 = Util.Instance.StartRestWaveRecgThread(CurrentBspFileName, out jsonFile);
                BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null; 
                CurrentExportExcelItem = Util.Instance.parseRestBspfile(CurrentBspFileName, out hyperQRestTest);
                if(thread2!=null)
                {
                    thread2.Join();
                }
                //showAcdResultFormOfFile();
            }
            else if (ecgType == ECG_TYPE.STRESS)
            {
                Util.Instance.createStressAnalysisThread(CurrentXmlFileName,false).Start();
                Util.Instance.WaitForFileReadyWithTimeLimitation(CurrentBspFileName, TimeLimitation);
                Thread thread = Util.Instance.StartAcdThread( CurrentBspFileName, CurrentJsonFileName);
                HyperQTest hyperQTest = null;
                CurrentExportExcelItem = Util.Instance.parseBspfile(CurrentBspFileName, out hyperQTest);
                thread.Join();
                //showAcdResultFormOfFile();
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
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            showAcdResultFormOfFile();
        }

        private void startHyperQ_MouseHover(object sender, EventArgs e)
        {
            this.startHyperQ.Image = Properties.Resources.bt02_xuanfu;
            this.label2.Text = "启动心电数据分析软件，分析心电信号。";
        }

        private void buttonPrint_MouseHover(object sender, EventArgs e)
        {
            this.buttonPrint.Image = Properties.Resources.bt05_xuanfu;
            this.label2.Text = "显示报表打印窗口。";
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
            string dataPath = this.cfg.AppSettings.Settings["FilePath"].Value;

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
                    if (file.Length > 20 * 1024 * 1024)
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

        }

        private void ExportAllStressDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            handleExport(ECG_TYPE.STRESS);
        }

        private void ExportAllRestDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            handleExport(ECG_TYPE.REST);
        }
        public void handleExport(ECG_TYPE ecgType)
        {
            String path = this.cfg.AppSettings.Settings["FilePath"].Value;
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
            if (ecgType == ECG_TYPE.STRESS)
            {
                exportStressBsp(targetExcelFileName, bspFiles);
            }
            else if (ecgType == ECG_TYPE.REST)
            {
                // add message bump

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
                    BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
                    ExportExcelItemRest exportExcelItem = Util.Instance.parseRestBspfile(fi.FullName, out hyperQRestTest);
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
                    IRow row = sheet.CreateRow(2 + i);
                    List<string> rowValueList = new List<string>(256);
                    
                    rowValueList.Add(excelItems[i].Name);
                    rowValueList.Add(excelItems[i].StartTime);
                    rowValueList.Add(excelItems[i].Gender);
                    rowValueList.Add(excelItems[i].Age);
                    rowValueList.Add(excelItems[i].Height);
                    rowValueList.Add(excelItems[i].Weight);
                    rowValueList.Add("");// rest hr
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

                    for (int j = 0; j < rowValueList.Count; j++)
                    {
                        row.CreateCell(j).SetCellValue(rowValueList[j].ToString());
                    }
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
                    HyperQTest hyperQTest = null;
                    ExportExcelItem exportExcelItem = Util.Instance.parseBspfile(fi.FullName, out hyperQTest);
                    excelItems.Add(exportExcelItem);
                }
                catch (Exception err)
                {
                    MessageBox.Show("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                        + err.Message + "innerException:" + (err.InnerException == null ? "" : err.InnerException.Message));
                    continue;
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
                    IRow row = sheet.CreateRow(2 + i);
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

                    rowValueList.Add(excelItems[i].  IRecoveryVoltage);
                    rowValueList.Add(excelItems[i]. IiRecoveryVoltage);
                    rowValueList.Add(excelItems[i].IiiRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvrRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvlRecoveryVoltage);
                    rowValueList.Add(excelItems[i].AvfRecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V1RecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V2RecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V3RecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V4RecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V5RecoveryVoltage);
                    rowValueList.Add(excelItems[i]. V6RecoveryVoltage);

                    string diffOfTwoString(string left, string right)
                    {
                        return Math.Abs(int.Parse(left) - int.Parse(right))+"";
                    }
                    rowValueList.Add(diffOfTwoString(excelItems[i].  IMaxTimeInExercise, excelItems[i].  IMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. IiMaxTimeInExercise, excelItems[i]. IiMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiiMaxTimeInExercise, excelItems[i].IiiMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvrMaxTimeInExercise, excelItems[i].AvrMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvlMaxTimeInExercise, excelItems[i].AvlMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvfMaxTimeInExercise, excelItems[i].AvfMinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V1MaxTimeInExercise, excelItems[i]. V1MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V2MaxTimeInExercise, excelItems[i]. V2MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V3MaxTimeInExercise, excelItems[i]. V3MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V4MaxTimeInExercise, excelItems[i]. V4MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V5MaxTimeInExercise, excelItems[i]. V5MinTimeInRest));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V6MaxTimeInExercise,  excelItems[i].V6MinTimeInRest));

                    rowValueList.Add(diffOfTwoString(excelItems[i].  IMaxTimeInRecover, excelItems[i].  IMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. IiMaxTimeInRecover, excelItems[i]. IiMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].IiiMaxTimeInRecover, excelItems[i].IiiMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvrMaxTimeInRecover, excelItems[i].AvrMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvlMaxTimeInRecover, excelItems[i].AvlMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i].AvfMaxTimeInRecover, excelItems[i].AvfMinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V1MaxTimeInRecover, excelItems[i]. V1MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V2MaxTimeInRecover, excelItems[i]. V2MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V3MaxTimeInRecover, excelItems[i]. V3MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V4MaxTimeInRecover, excelItems[i]. V4MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V5MaxTimeInRecover, excelItems[i]. V5MinTimeInExercise));
                    rowValueList.Add(diffOfTwoString(excelItems[i]. V6MaxTimeInRecover, excelItems[i]. V6MinTimeInExercise));

                    rowValueList.Add(excelItems[i].  IWaveType);
                    rowValueList.Add(excelItems[i]. IiWaveType);
                    rowValueList.Add(excelItems[i].IiiWaveType);
                    rowValueList.Add(excelItems[i].AvrWaveType);
                    rowValueList.Add(excelItems[i].AvlWaveType);
                    rowValueList.Add(excelItems[i].AvfWaveType);
                    rowValueList.Add(excelItems[i]. V1WaveType);
                    rowValueList.Add(excelItems[i]. V2WaveType);
                    rowValueList.Add(excelItems[i]. V3WaveType);
                    rowValueList.Add(excelItems[i]. V4WaveType);
                    rowValueList.Add(excelItems[i]. V5WaveType);
                    rowValueList.Add(excelItems[i].V6WaveType);
                    
                    rowValueList.Add(excelItems[i].MiResultOfAnn);

                    for (int j = 0; j < rowValueList.Count; j++)
                    {
                        bool isPureDigital(string str)
                        {
                            try
                            {
                                double.Parse(rowValueList[j].ToString());
                                return true;
                            }catch(Exception e)
                            {
                                return false;
                            }
                        }
                        var temp = rowValueList[j] == null ? "" :rowValueList[j].ToString();
                        if (isPureDigital(temp) && temp.Length > 0)
                        {
                            row.CreateCell(j).SetCellValue(rowValueList[j] == null ? 0.0 : double.Parse(rowValueList[j].ToString()));
                        }
                        else
                        {
                            row.CreateCell(j).SetCellValue(rowValueList[j]==null?"":rowValueList[j].ToString());
                        }
                    }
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

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            ReAnalyzer restReAnalyzer = new ReAnalyzer();
            restReAnalyzer.Show();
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
    }
}
