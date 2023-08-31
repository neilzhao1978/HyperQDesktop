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
                BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null; 
                CurrentExportExcelItem = Util.Instance.parseRestBspfile(CurrentBspFileName, out hyperQRestTest);
                createAnEmptyJsonFile(CurrentJsonFileName);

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

            string recoverPeriodFileName = getPeroidFile(latestFile, suffix, overwrite);
            Util.Instance.openRest(recoverPeriodFileName,false, quiet);
            return recoverPeriodFileName;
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

            string targetFileName = Util.Instance.getTargetFileNameIfExists(sourceFile, suffix);
            bool alreadyHasFile = targetFileName.Length != 0;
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

            string recoverPeriodFileName = FileExtractor.GetInstance.duplicateXmlFile(sourceFile, suffix);
            FileExtractor.GetInstance.clearRedundantInfo(recoverPeriodFileName, suffix);
            FileExtractor.GetInstance.addPatientNameWithSuffix(recoverPeriodFileName, suffix);
            return recoverPeriodFileName;
        }



        private const int BSP_EXERCISE_FILE_SIZE_THRESHOLD = 700 * 1024;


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
        private void handleExport(ECG_TYPE ecgType)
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
                    IRow row = sheet.CreateRow(3 + i);
                    row.CreateCell(0).SetCellValue(excelItems[i].Name);
                    row.CreateCell(1).SetCellValue(excelItems[i].StartTime);
                    row.CreateCell(2).SetCellValue(excelItems[i].Gender);
                    row.CreateCell(3).SetCellValue(excelItems[i].Age);
                    row.CreateCell(4).SetCellValue(excelItems[i].Height);
                    row.CreateCell(5).SetCellValue(excelItems[i].Weight);
                    row.CreateCell(6).SetCellValue("");
                    row.CreateCell(7).SetCellValue(excelItems[i].TestDuration);
                    row.CreateCell(8).SetCellValue(excelItems[i].MaxPower);
                    row.CreateCell(9).SetCellValue(excelItems[i].QrsDuration);
                    row.CreateCell(10).SetCellValue(excelItems[i].NumberOfPositives);
                    row.CreateCell(11).SetCellValue(excelItems[i].PositiveLeads);
                    row.CreateCell(12).SetCellValue(excelItems[i].NumberOfBorderLine);
                    row.CreateCell(13).SetCellValue(excelItems[i].BorderLineLeads);
                    row.CreateCell(14).SetCellValue(excelItems[i].HyperQConclusions);
                    row.CreateCell(15).SetCellValue(excelItems[i].AverageOfAllLeadsMaxVoltage);
                    row.CreateCell(16).SetCellValue(excelItems[i].SumOfAllLeadMax);
                    row.CreateCell(17).SetCellValue(excelItems[i].MaximumVoltageDifference);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 1).SetCellValue(excelItems[i].IHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 2).SetCellValue(excelItems[i].IWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 3).SetCellValue(excelItems[i].IVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 4).SetCellValue(excelItems[i].IFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 5).SetCellValue(excelItems[i].IFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 6).SetCellValue(excelItems[i].IFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 7).SetCellValue(excelItems[i].IFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 8).SetCellValue(excelItems[i].ISecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 9).SetCellValue(excelItems[i].ISecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 11).SetCellValue(excelItems[i].ISecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 12).SetCellValue(excelItems[i].IThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.I + 13).SetCellValue(excelItems[i].IThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 1).SetCellValue(excelItems[i].IiHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 2).SetCellValue(excelItems[i].IiWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 3).SetCellValue(excelItems[i].IiVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 4).SetCellValue(excelItems[i].IiFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 5).SetCellValue(excelItems[i].IiFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 6).SetCellValue(excelItems[i].IiFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 7).SetCellValue(excelItems[i].IiFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 8).SetCellValue(excelItems[i].IiSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 9).SetCellValue(excelItems[i].IiSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 10).SetCellValue(excelItems[i].IiSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 11).SetCellValue(excelItems[i].IiSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 12).SetCellValue(excelItems[i].IiThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.II + 13).SetCellValue(excelItems[i].IiThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 1).SetCellValue(excelItems[i].IiiHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 2).SetCellValue(excelItems[i].IiiWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 3).SetCellValue(excelItems[i].IiiVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 4).SetCellValue(excelItems[i].IiiFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 5).SetCellValue(excelItems[i].IiiFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 6).SetCellValue(excelItems[i].IiiFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 7).SetCellValue(excelItems[i].IiiFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 8).SetCellValue(excelItems[i].IiiSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 9).SetCellValue(excelItems[i].IiiSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 10).SetCellValue(excelItems[i].IiiSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 11).SetCellValue(excelItems[i].IiiSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 12).SetCellValue(excelItems[i].IiiThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.III + 13).SetCellValue(excelItems[i].IiiThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 1).SetCellValue(excelItems[i].AvrHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 2).SetCellValue(excelItems[i].AvrWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 3).SetCellValue(excelItems[i].AvrVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 4).SetCellValue(excelItems[i].AvrFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 5).SetCellValue(excelItems[i].AvrFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 6).SetCellValue(excelItems[i].AvrFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 7).SetCellValue(excelItems[i].AvrFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 8).SetCellValue(excelItems[i].AvrSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 9).SetCellValue(excelItems[i].AvrSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 11).SetCellValue(excelItems[i].AvrSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 12).SetCellValue(excelItems[i].AvrThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVR + 13).SetCellValue(excelItems[i].AvrThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 1).SetCellValue(excelItems[i].AvlHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 2).SetCellValue(excelItems[i].AvlWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 3).SetCellValue(excelItems[i].AvlVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 4).SetCellValue(excelItems[i].AvlFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 5).SetCellValue(excelItems[i].AvlFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 6).SetCellValue(excelItems[i].AvlFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 7).SetCellValue(excelItems[i].AvlFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 8).SetCellValue(excelItems[i].AvlSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 9).SetCellValue(excelItems[i].AvlSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 10).SetCellValue(excelItems[i].AvlSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 11).SetCellValue(excelItems[i].AvlSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 12).SetCellValue(excelItems[i].AvlThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVL + 13).SetCellValue(excelItems[i].AvlThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 1).SetCellValue(excelItems[i].AvfHfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 2).SetCellValue(excelItems[i].AvfWaveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 3).SetCellValue(excelItems[i].AvfVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 4).SetCellValue(excelItems[i].AvfFirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 5).SetCellValue(excelItems[i].AvfFirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 6).SetCellValue(excelItems[i].AvfFirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 7).SetCellValue(excelItems[i].AvfFirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 8).SetCellValue(excelItems[i].AvfSecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 9).SetCellValue(excelItems[i].AvfSecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 10).SetCellValue(excelItems[i].AvfSecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 11).SetCellValue(excelItems[i].AvfSecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 12).SetCellValue(excelItems[i].AvfThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.aVF + 13).SetCellValue(excelItems[i].AvfThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 1).SetCellValue(excelItems[i].V1Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 2).SetCellValue(excelItems[i].V1Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 3).SetCellValue(excelItems[i].V1Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 4).SetCellValue(excelItems[i].V1FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 5).SetCellValue(excelItems[i].V1FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 6).SetCellValue(excelItems[i].V1FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 7).SetCellValue(excelItems[i].V1FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 8).SetCellValue(excelItems[i].V1SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 9).SetCellValue(excelItems[i].V1SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 10).SetCellValue(excelItems[i].V1SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 11).SetCellValue(excelItems[i].V1SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 12).SetCellValue(excelItems[i].V1ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V1 + 13).SetCellValue(excelItems[i].V1ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 1).SetCellValue(excelItems[i].V2Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 2).SetCellValue(excelItems[i].V2Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 3).SetCellValue(excelItems[i].V2Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 4).SetCellValue(excelItems[i].V2FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 5).SetCellValue(excelItems[i].V2FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 6).SetCellValue(excelItems[i].V2FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 7).SetCellValue(excelItems[i].V2FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 8).SetCellValue(excelItems[i].V2SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 9).SetCellValue(excelItems[i].V2SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 10).SetCellValue(excelItems[i].V2SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 11).SetCellValue(excelItems[i].V2SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 12).SetCellValue(excelItems[i].V2ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V2 + 13).SetCellValue(excelItems[i].V2ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 1).SetCellValue(excelItems[i].V3Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 2).SetCellValue(excelItems[i].V3Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 3).SetCellValue(excelItems[i].V3Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 4).SetCellValue(excelItems[i].V3FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 5).SetCellValue(excelItems[i].V3FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 6).SetCellValue(excelItems[i].V3FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 7).SetCellValue(excelItems[i].V3FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 8).SetCellValue(excelItems[i].V3SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 9).SetCellValue(excelItems[i].V3SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 10).SetCellValue(excelItems[i].V3SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 11).SetCellValue(excelItems[i].V3SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 12).SetCellValue(excelItems[i].V3ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V3 + 13).SetCellValue(excelItems[i].V3ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 1).SetCellValue(excelItems[i].V4Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 2).SetCellValue(excelItems[i].V4Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 3).SetCellValue(excelItems[i].V4Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 4).SetCellValue(excelItems[i].V4FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 5).SetCellValue(excelItems[i].V4FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 6).SetCellValue(excelItems[i].V4FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 7).SetCellValue(excelItems[i].V4FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 8).SetCellValue(excelItems[i].V4SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 9).SetCellValue(excelItems[i].V4SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 10).SetCellValue(excelItems[i].V4SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 11).SetCellValue(excelItems[i].V4SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 12).SetCellValue(excelItems[i].V4ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V4 + 13).SetCellValue(excelItems[i].V4ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 1).SetCellValue(excelItems[i].V5Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 2).SetCellValue(excelItems[i].V5Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 3).SetCellValue(excelItems[i].V5Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 4).SetCellValue(excelItems[i].V5FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 5).SetCellValue(excelItems[i].V5FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 6).SetCellValue(excelItems[i].V5FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 7).SetCellValue(excelItems[i].V5FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 8).SetCellValue(excelItems[i].V5SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 9).SetCellValue(excelItems[i].V5SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 10).SetCellValue(excelItems[i].V5SecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 11).SetCellValue(excelItems[i].V5SecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 12).SetCellValue(excelItems[i].V5ThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V5 + 13).SetCellValue(excelItems[i].V5ThirdPeakVoltageTime);

                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 1).SetCellValue(excelItems[i].V6Hfmi);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 2).SetCellValue(excelItems[i].V6Waveform);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 3).SetCellValue(excelItems[i].V6Voltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 4).SetCellValue(excelItems[i].V6FirstPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 5).SetCellValue(excelItems[i].V6FirstPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 6).SetCellValue(excelItems[i].V6FirstValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 7).SetCellValue(excelItems[i].V6FirstValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 8).SetCellValue(excelItems[i].V6SecondPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 9).SetCellValue(excelItems[i].V6SecondPeakVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 10).SetCellValue(excelItems[i].ISecondValleyVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 11).SetCellValue(excelItems[i].ISecondValleyVoltageTime);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 12).SetCellValue(excelItems[i].IThirdPeakVoltage);
                    row.CreateCell(LEAD_DATA_BEGIN_PLACE + LEAD_DATA_COUNT * (int)LeadName.V6 + 13).SetCellValue(excelItems[i].IThirdPeakVoltageTime);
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
                    // IRow row = (IRow)sheet.GetRow(2+i);
                    IRow row = sheet.CreateRow(2 + i);
                    row.CreateCell(0).SetCellValue(excelItems[i].Name);
                    row.CreateCell(1).SetCellValue(excelItems[i].StartTime);
                    row.CreateCell(2).SetCellValue(excelItems[i].Gender);
                    row.CreateCell(3).SetCellValue(excelItems[i].Age);
                    row.CreateCell(4).SetCellValue(excelItems[i].Height);
                    row.CreateCell(5).SetCellValue(excelItems[i].Weight);
                    row.CreateCell(6).SetCellValue(excelItems[i].ExerciseTime);
                    row.CreateCell(7).SetCellValue(excelItems[i].MaxHeartRate);
                    row.CreateCell(8).SetCellValue(excelItems[i].MaxHeartRatePercentage);
                    row.CreateCell(9).SetCellValue(excelItems[i].QrsDuration);
                    row.CreateCell(10).SetCellValue(excelItems[i].MaxPower);
                    row.CreateCell(4 + 7).SetCellValue(excelItems[i].PostpeakRecoveryHeartRate);
                    row.CreateCell(4 + 8).SetCellValue(excelItems[i].NumberOfPositives);
                    row.CreateCell(4 + 9).SetCellValue(excelItems[i].PositiveLeads);
                    row.CreateCell(4 + 10).SetCellValue(excelItems[i].HyperQConclusions);
                    row.CreateCell(4 + 11).SetCellValue(excelItems[i].IRelativeDeclineValue);
                    row.CreateCell(4 + 12).SetCellValue(excelItems[i].IAbsoluteDeclineValue);
                    row.CreateCell(4 + 13).SetCellValue(excelItems[i].IInitialVoltage);
                    row.CreateCell(4 + 14).SetCellValue(excelItems[i].IMaxVoltage);
                    row.CreateCell(4 + 15).SetCellValue(excelItems[i].IMaxVoltageTime);
                    row.CreateCell(4 + 16).SetCellValue(excelItems[i].IMinimumVoltage);
                    row.CreateCell(4 + 17).SetCellValue(excelItems[i].IMinimumVoltageTime);
                    row.CreateCell(4 + 18).SetCellValue(excelItems[i].IAverageVoltage);
                    row.CreateCell(4 + 19).SetCellValue(excelItems[i].IiRelativeDeclineValue);
                    row.CreateCell(4 + 20).SetCellValue(excelItems[i].IiAbsoluteDeclineValue);
                    row.CreateCell(4 + 21).SetCellValue(excelItems[i].IiInitialVoltage);
                    row.CreateCell(4 + 22).SetCellValue(excelItems[i].IiMaxVoltage);
                    row.CreateCell(4 + 23).SetCellValue(excelItems[i].IiMaxVoltageTime);
                    row.CreateCell(4 + 24).SetCellValue(excelItems[i].IiMinimumVoltage);
                    row.CreateCell(4 + 25).SetCellValue(excelItems[i].IiMinimumVoltageTime);
                    row.CreateCell(4 + 26).SetCellValue(excelItems[i].IiAverageVoltage);
                    row.CreateCell(4 + 27).SetCellValue(excelItems[i].IiiRelativeDeclineValue);
                    row.CreateCell(4 + 28).SetCellValue(excelItems[i].IiiAbsoluteDeclineValue);
                    row.CreateCell(4 + 29).SetCellValue(excelItems[i].IiiInitialVoltage);
                    row.CreateCell(4 + 30).SetCellValue(excelItems[i].IiiMaxVoltage);
                    row.CreateCell(4 + 31).SetCellValue(excelItems[i].IiiMaxVoltageTime);
                    row.CreateCell(4 + 32).SetCellValue(excelItems[i].IiiMinimumVoltage);
                    row.CreateCell(4 + 33).SetCellValue(excelItems[i].IiiMinimumVoltageTime);
                    row.CreateCell(4 + 34).SetCellValue(excelItems[i].IiiAverageVoltage);
                    row.CreateCell(4 + 35).SetCellValue(excelItems[i].AvrRelativeDeclineValue);
                    row.CreateCell(4 + 36).SetCellValue(excelItems[i].AvrAbsoluteDeclineValue);
                    row.CreateCell(4 + 37).SetCellValue(excelItems[i].AvrInitialVoltage);
                    row.CreateCell(4 + 38).SetCellValue(excelItems[i].AvrMaxVoltage);
                    row.CreateCell(4 + 39).SetCellValue(excelItems[i].AvrMaxVoltageTime);
                    row.CreateCell(4 + 40).SetCellValue(excelItems[i].AvrMinimumVoltage);
                    row.CreateCell(4 + 41).SetCellValue(excelItems[i].AvrMinimumVoltageTime);
                    row.CreateCell(4 + 42).SetCellValue(excelItems[i].AvrAverageVoltage);
                    row.CreateCell(4 + 43).SetCellValue(excelItems[i].AvlRelativeDeclineValue);
                    row.CreateCell(4 + 44).SetCellValue(excelItems[i].AvlAbsoluteDeclineValue);
                    row.CreateCell(4 + 45).SetCellValue(excelItems[i].AvlInitialVoltage);
                    row.CreateCell(4 + 46).SetCellValue(excelItems[i].AvlMaxVoltage);
                    row.CreateCell(4 + 47).SetCellValue(excelItems[i].AvlMaxVoltageTime);
                    row.CreateCell(4 + 48).SetCellValue(excelItems[i].AvlMinimumVoltage);
                    row.CreateCell(4 + 49).SetCellValue(excelItems[i].AvlMinimumVoltageTime);
                    row.CreateCell(4 + 50).SetCellValue(excelItems[i].AvlAverageVoltage);
                    row.CreateCell(4 + 51).SetCellValue(excelItems[i].AvfRelativeDeclineValue);
                    row.CreateCell(4 + 52).SetCellValue(excelItems[i].AvfAbsoluteDeclineValue);
                    row.CreateCell(4 + 53).SetCellValue(excelItems[i].AvfInitialVoltage);
                    row.CreateCell(4 + 54).SetCellValue(excelItems[i].AvfMaxVoltage);
                    row.CreateCell(4 + 55).SetCellValue(excelItems[i].AvfMaxVoltageTime);
                    row.CreateCell(4 + 56).SetCellValue(excelItems[i].AvfMinimumVoltage);
                    row.CreateCell(4 + 57).SetCellValue(excelItems[i].AvfMinimumVoltageTime);
                    row.CreateCell(4 + 58).SetCellValue(excelItems[i].AvfAverageVoltage);
                    row.CreateCell(4 + 59).SetCellValue(excelItems[i].V1RelativeDeclineValue);
                    row.CreateCell(4 + 60).SetCellValue(excelItems[i].V1AbsoluteDeclineValue);
                    row.CreateCell(4 + 61).SetCellValue(excelItems[i].V1InitialVoltage);
                    row.CreateCell(4 + 62).SetCellValue(excelItems[i].V1MaxVoltage);
                    row.CreateCell(4 + 63).SetCellValue(excelItems[i].V1MaxVoltageTime);
                    row.CreateCell(4 + 64).SetCellValue(excelItems[i].V1MinimumVoltage);
                    row.CreateCell(4 + 65).SetCellValue(excelItems[i].V1MinimumVoltageTime);
                    row.CreateCell(4 + 66).SetCellValue(excelItems[i].V1AverageVoltage);
                    row.CreateCell(4 + 67).SetCellValue(excelItems[i].V2RelativeDeclineValue);
                    row.CreateCell(4 + 68).SetCellValue(excelItems[i].V2AbsoluteDeclineValue);
                    row.CreateCell(4 + 69).SetCellValue(excelItems[i].V2InitialVoltage);
                    row.CreateCell(4 + 70).SetCellValue(excelItems[i].V2MaxVoltage);
                    row.CreateCell(4 + 71).SetCellValue(excelItems[i].V2MaxVoltageTime);
                    row.CreateCell(4 + 72).SetCellValue(excelItems[i].V2MinimumVoltage);
                    row.CreateCell(4 + 73).SetCellValue(excelItems[i].V2MinimumVoltageTime);
                    row.CreateCell(4 + 74).SetCellValue(excelItems[i].V2AverageVoltage);
                    row.CreateCell(4 + 75).SetCellValue(excelItems[i].V3RelativeDeclineValue);
                    row.CreateCell(4 + 76).SetCellValue(excelItems[i].V3AbsoluteDeclineValue);
                    row.CreateCell(4 + 77).SetCellValue(excelItems[i].V3InitialVoltage);
                    row.CreateCell(4 + 78).SetCellValue(excelItems[i].V3MaxVoltage);
                    row.CreateCell(4 + 79).SetCellValue(excelItems[i].V3MaxVoltageTime);
                    row.CreateCell(4 + 80).SetCellValue(excelItems[i].V3MinimumVoltage);
                    row.CreateCell(4 + 81).SetCellValue(excelItems[i].V3MinimumVoltageTime);
                    row.CreateCell(4 + 82).SetCellValue(excelItems[i].V3AverageVoltage);
                    row.CreateCell(4 + 83).SetCellValue(excelItems[i].V4RelativeDeclineValue);
                    row.CreateCell(4 + 84).SetCellValue(excelItems[i].V4AbsoluteDeclineValue);
                    row.CreateCell(4 + 85).SetCellValue(excelItems[i].V4InitialVoltage);
                    row.CreateCell(4 + 86).SetCellValue(excelItems[i].V4MaxVoltage);
                    row.CreateCell(4 + 87).SetCellValue(excelItems[i].V4MaxVoltageTime);
                    row.CreateCell(4 + 88).SetCellValue(excelItems[i].V4MinimumVoltage);
                    row.CreateCell(4 + 89).SetCellValue(excelItems[i].V4MinimumVoltageTime);
                    row.CreateCell(4 + 90).SetCellValue(excelItems[i].V4AverageVoltage);
                    row.CreateCell(4 + 91).SetCellValue(excelItems[i].V5RelativeDeclineValue);
                    row.CreateCell(4 + 92).SetCellValue(excelItems[i].V5AbsoluteDeclineValue);
                    row.CreateCell(4 + 93).SetCellValue(excelItems[i].V5InitialVoltage);
                    row.CreateCell(4 + 94).SetCellValue(excelItems[i].V5MaxVoltage);
                    row.CreateCell(4 + 95).SetCellValue(excelItems[i].V5MaxVoltageTime);
                    row.CreateCell(4 + 96).SetCellValue(excelItems[i].V5MinimumVoltage);
                    row.CreateCell(4 + 97).SetCellValue(excelItems[i].V5MinimumVoltageTime);
                    row.CreateCell(4 + 98).SetCellValue(excelItems[i].V5AverageVoltage);
                    row.CreateCell(4 + 99).SetCellValue(excelItems[i].V6RelativeDeclineValue);
                    row.CreateCell(4 + 100).SetCellValue(excelItems[i].V6AbsoluteDeclineValue);
                    row.CreateCell(4 + 101).SetCellValue(excelItems[i].V6InitialVoltage);
                    row.CreateCell(4 + 102).SetCellValue(excelItems[i].V6MaxVoltage);
                    row.CreateCell(4 + 103).SetCellValue(excelItems[i].V6MaxVoltageTime);
                    row.CreateCell(4 + 104).SetCellValue(excelItems[i].V6MinimumVoltage);
                    row.CreateCell(4 + 105).SetCellValue(excelItems[i].V6MinimumVoltageTime);
                    row.CreateCell(4 + 106).SetCellValue(excelItems[i].V6AverageVoltage);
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
    }
}
