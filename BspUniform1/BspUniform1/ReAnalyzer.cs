using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace BspUniform1
{

    public partial class ReAnalyzer : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReAnalyzer));
        private const string REANALYZE_COLUMN = "重分析";
        private bool reanalyzing;

        public ReAnalyzer()
        {
            InitializeComponent();
        }

        private void RestReAnalyzer_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            ShowDataFolder(Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value));
            getDiskFiles();
            loadFileInfoIntoDataView();
        }

        // 变更: another data folder, kept as the FilePath setting (设置 → 数据与报告).
        private void buttonChangeFolder_Click(object sender, EventArgs e)
        {
            string folder;
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择数据文件夹";
                dialog.SelectedPath = this.labelDataFolder.Text;
                if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrEmpty(dialog.SelectedPath))
                {
                    return;
                }
                folder = dialog.SelectedPath;
            }
            if (string.Equals(folder, this.labelDataFolder.Text, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            List<string> notWritten;
            try
            {
                notWritten = Util.Instance.SaveDataFolder(folder);
            }
            catch (Exception ex)
            {
                _log.Error("Could not save the data folder " + folder, ex);
                MessageBox.Show(this, "无法保存数据文件路径：" + ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowDataFolder(folder);
            getDiskFiles();
            loadFileInfoIntoDataView();
            if (notWritten.Count > 0)
            {
                MessageBox.Show(this, "数据文件路径已保存，但无法写入以下分析程序的配置文件：\n" + string.Join("\n", notWritten),
                    this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowDataFolder(string folder)
        {
            this.labelDataFolder.Text = folder;
            FitDataFolderLabel();
        }

        // The folder takes the width of its text, so that 变更 sits right after it, but never so
        // much that the bar's buttons are pushed out; a longer one ends in an ellipsis.
        private void FitDataFolderLabel()
        {
            TableLayoutPanel bar = this.labelDataFolder.Parent as TableLayoutPanel;
            if (bar == null)
            {
                return;
            }
            int others = bar.Padding.Horizontal;
            foreach (Control control in bar.Controls)
            {
                if (control != this.labelDataFolder)
                {
                    others += control.Width + control.Margin.Horizontal;
                }
            }
            int margin = this.labelDataFolder.Margin.Horizontal;
            int wanted = TextRenderer.MeasureText(this.labelDataFolder.Text, this.labelDataFolder.Font).Width + margin + 4;
            bar.ColumnStyles[1].Width = Math.Max(60, Math.Min(wanted, bar.ClientSize.Width - others));
        }

        private const int EM_SETCUEBANNER = 0x1501;

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // The search hint, shown while the box is empty (it replaces the placeHolderFileName label).
        private void textBoxFileName_HandleCreated(object sender, EventArgs e)
        {
            SendMessage(this.textBoxFileName.Handle, EM_SETCUEBANNER, (IntPtr)1, "输入文件名查找");
        }

        // Column captions and widths of the bound XmlFileInfo list, and the file count.
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SetColumn("文件名", "文件名", 50, DataGridViewContentAlignment.MiddleLeft);
            SetColumn("产生时间", "产生时间", 24, DataGridViewContentAlignment.MiddleLeft);
            SetColumn("已分析", "已分析", 11, DataGridViewContentAlignment.MiddleCenter);
            SetColumn("类型", "类型", 11, DataGridViewContentAlignment.MiddleLeft);
            SetColumn("重分析次数", "重分析次数", 14, DataGridViewContentAlignment.MiddleCenter);
            SetColumn(REANALYZE_COLUMN, "", 11, DataGridViewContentAlignment.MiddleCenter);
            // Bound columns are created after this one, so it is moved back to the end. Only a
            // recording that has a result can be analyzed again.
            DataGridViewColumn reanalyzeColumn = this.dataGridView1.Columns[REANALYZE_COLUMN];
            reanalyzeColumn.DisplayIndex = this.dataGridView1.Columns.Count - 1;
            foreach (DataGridViewRow row in this.dataGridView1.Rows)
            {
                if (!(bool)row.Cells["已分析"].Value)
                {
                    row.Cells[reanalyzeColumn.Index] = new DataGridViewTextBoxCell();
                }
            }
            this.labelFileCount.Text = "共 " + this.dataGridView1.Rows.Count + " 个文件";
            this.buttonOpen.Enabled = this.dataGridView1.CurrentRow != null;
        }

        private void SetColumn(string name, string header, float weight, DataGridViewContentAlignment alignment)
        {
            DataGridViewColumn column = this.dataGridView1.Columns[name];
            if (column == null)
            {
                return;
            }
            column.HeaderText = header;
            column.FillWeight = weight;
            column.MinimumWidth = 60;
            column.DefaultCellStyle.Alignment = alignment;
            column.HeaderCell.Style.Alignment = alignment;
        }

        // 类型 reads 运动 / 静息 rather than the enum names STRESS / REST.
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (this.dataGridView1.Columns[e.ColumnIndex].Name == "类型" && e.Value is ECG_TYPE)
            {
                e.Value = ((ECG_TYPE)e.Value == ECG_TYPE.REST) ? "静息" : "运动";
                e.FormattingApplied = true;
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            this.buttonOpen.Enabled = this.dataGridView1.CurrentRow != null;
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                OpenSelected();
            }
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            OpenSelected();
        }

        private IList<XmlFileInfo> olderFileInfo = new List<XmlFileInfo>();

        private List<System.IO.FileInfo> rawXmlFiles = null;
        private void getDiskFiles()
        {
            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);

            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;
            if (!hasFile || !info.Exists)
            {
                rawXmlFiles = null;
                return;
            }

            rawXmlFiles = info.GetFiles()
                .Where(x => (x.Extension.ToLower().Contains("xml"))
                && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE)
                .ToList();
        }
        private void loadFileInfoIntoDataView()
        {
            IList<XmlFileInfo> currentList = fileList2RestFileInfo(rawXmlFiles);
            currentList = filterByUserChoice(currentList);
            this.dataGridView1.DataSource = currentList;
            this.dataGridView1.Update();
        }
        private IList<XmlFileInfo> filterByUserChoice( IList<XmlFileInfo> currentList)
        {
            if (this.textBoxFileName.Text != null && this.textBoxFileName.Text.Length > 0)
            {
                currentList = currentList.Where(x => x.文件名.Contains(this.textBoxFileName.Text)).ToList();
            }

            List<XmlFileInfo> newList = new List<XmlFileInfo>();
            if (this.checkBoxAnalyzed.Checked)
            {
                newList.AddRange(currentList.Where(x => (x.已分析 == true)).ToList());
            }

            if (this.checkBoxUnanalyzed.Checked)
            {
                newList.AddRange(currentList.Where(x => (x.已分析 == false)).ToList());
            }
            
            List<XmlFileInfo> resultList = new List<XmlFileInfo>();
            if(this.checkBoxRest.Checked)
            {
                resultList.AddRange(newList.Where(x => (x.类型 == ECG_TYPE.REST)).ToList());
            }
            if(this.checkBoxStress.Checked)
            {
                resultList.AddRange(newList.Where(x => (x.类型 == ECG_TYPE.STRESS)).ToList());
            }

            if (this.radioButtonTimeDesc.Checked)
            {
                return resultList
                    .OrderByDescending(x => x.CreationTime)
                    .ThenBy(x => x.文件名)
                    .ToList();
            }

            return resultList
                .OrderBy(x => x.CreationTime)
                .ThenBy(x => x.文件名)
                .ToList();
        }


        private Boolean isSameList(IList<XmlFileInfo> list1, IList<XmlFileInfo> list2)
        {
            //list1.OrderBy(x => x.文件名);
            //list2.OrderBy(x => x.文件名);
            if (list1.Count != list2.Count)
            {
                return false;
            }
            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i].Equals(list2[i]))
                {
                    continue;
                }
                return false;
            }
            return true;
        }

        private IList<XmlFileInfo> fileList2RestFileInfo(List<System.IO.FileInfo> fileInfos)
        {
            if (fileInfos == null || fileInfos.Count == 0)
            {
                return new List<XmlFileInfo>();
            }

            Dictionary<string, int> reanalysisCounts = ReanalysisCounts.Load();
            IList<XmlFileInfo> list = new List<XmlFileInfo>();
            for(int i = 0;  i<fileInfos.Count; i ++ )
            {
                string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fileInfos[i].FullName);
                bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                ECG_TYPE type = Util.Instance.GetFileType(fileInfos[i].FullName);
                XmlFileInfo restFileInfo = new XmlFileInfo(fileInfos[i].Name,
                    fileInfos[i].CreationTime, isAnalyzed, type);
                restFileInfo.重分析次数 = ReanalysisCounts.CountOf(reanalysisCounts, fileInfos[i].FullName);
                list.Add(restFileInfo);
            }

            return list;
        }

        private bool getIsAnalyzed(string rawFileName)
        {
            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            List<System.IO.FileInfo> bspFiles = null;
            bspFiles = info.GetFiles()
                .Where(x => (x.FullName.ToLower().Contains(rawFileName.ToLower()+"_bsp")) )
                .ToList();
            return bspFiles != null && bspFiles.Count > 0;
        }

        
        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // A double click on a column header sorts or resizes; only a row opens its file.
            if (e.RowIndex >= 0 && this.dataGridView1.Columns[e.ColumnIndex].Name != REANALYZE_COLUMN)
            {
                OpenSelected();
            }
        }

        // Opens (and, if needed, analyzes) the selected recording: 打开, Enter or a double click.
        private void OpenSelected()
        {
            if (this.dataGridView1.CurrentRow == null)
            {
                return;
            }
            string fileName = this.dataGridView1.CurrentRow.Cells["文件名"].Value.ToString();
            bool isAnalyzed = (bool)this.dataGridView1.CurrentRow.Cells["已分析"].Value;
            if (!isAnalyzed)
            {
                DialogResult result = MessageBox.Show("分析可能导致点数消耗，确定要继续吗？", "提示", MessageBoxButtons.OKCancel);
                if (DialogResult.Cancel == result)
                {
                    return;
                }
            }
            try
            {
                OpenRecording(fileName, isAnalyzed);
            }
            catch (Exception ex)
            {
                // The analyzer has its window open and goes on; only the launcher's copy of the
                // recording's details is missing, and opening it again reads them.
                _log.Error("Could not read the result of " + fileName, ex);
                MessageBox.Show(this, "无法读取“" + fileName + "”的分析结果：" + ex.Message + "\n\n请稍后重新打开。",
                    this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 重分析: the recording's results go, and it is analyzed again with the current settings.
        // Deferred, because the list is rebound and a grid must not be rebound from its own click.
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dataGridView1.Columns[e.ColumnIndex].Name != REANALYZE_COLUMN ||
                !(this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewButtonCell))
            {
                return;
            }
            string fileName = this.dataGridView1.Rows[e.RowIndex].Cells["文件名"].Value.ToString();
            BeginInvoke((Action)(() => Reanalyze(fileName)));
        }

        private void Reanalyze(string fileName)
        {
            if (reanalyzing)
            {
                return;
            }
            DialogResult answer = MessageBox.Show(this,
                "将删除“" + fileName + "”已生成的结果文件（BSP、VIS、JSON），其中包括已保存的检查信息，" +
                "并按当前配置重新分析。\n\n重新分析会消耗分析点数，确定要继续吗？",
                "重分析", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.OK)
            {
                return;
            }

            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
            string xmlFile = Path.Combine(filePath, fileName);
            reanalyzing = true;
            this.dataGridView1.Enabled = false;
            try
            {
                bool hadWave;
                bool hadMi;
                Util.Instance.DeleteAnalysisResults(xmlFile, out hadWave, out hadMi);
                _log.Info("Re-analysis of " + xmlFile + " requested by '" + Program.currentUser?.TelNum + "'");
                OpenRecording(fileName, false);
                // Counted once there is a new result: one that failed consumed no analysis.
                if (File.Exists(Util.Instance.getRestBspFileName(xmlFile)))
                {
                    ReanalysisCounts.Add(xmlFile, Program.currentUser?.TelNum);
                }
                Util.Instance.RegenerateSideResults(xmlFile, hadWave, hadMi);
            }
            catch (Exception ex)
            {
                _log.Error("Re-analysis of " + xmlFile + " failed", ex);
                MessageBox.Show(this, "重分析未完成：" + ex.Message + "\n\n如文件正被其他程序打开，请关闭后再试。",
                    "重分析", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                reanalyzing = false;
                this.dataGridView1.Enabled = true;
                getDiskFiles();
                loadFileInfoIntoDataView();
            }
        }

        // Opens the recording in its analyzer, which analyzes it when it has no result yet.
        private void OpenRecording(string fileName, bool isAnalyzed)
        {
            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
            string abosulteFilePath = filePath + "\\" + fileName;
            Program.mainForm.setLabelDataPath(abosulteFilePath);
            // if (!isAnalyzed && !License.Instance.Avaliable())
            // {
            //     MessageBox.Show("没有足够的点数，请联系管理员");
            // }
            ECG_TYPE type = Util.Instance.GetFileType(abosulteFilePath);
            _log.Info((isAnalyzed ? "Opening analyzed " : "Analyzing ") + type + " recording " + abosulteFilePath + " (user '" + Program.currentUser.TelNum + "')");
            int timeLimitation = 120;
            if (type == ECG_TYPE.REST)
            {
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                string bspFileNameAfterConversion = Util.Instance.getRestBspFileName(abosulteFilePath);

                Thread thread = Util.Instance.createRestAnalysisThread(abosulteFilePath);
                thread.Start();
                
                Util.Instance.WaitForFileReadyWithTimeLimitation(bspFileNameAfterConversion, timeLimitation);
                
                Program.mainForm.CurrentBspFileName = bspFileNameAfterConversion;

                // TODO analysis rest wave type.
                string waveTypeJsonFile;
                //Thread thread2 = Util.Instance.StartRestWaveRecgThread(bspFileNameAfterConversion, out waveTypeJsonFile);

                File.WriteAllText(wantedJsonFileName, "{}");

                Program.mainForm.CurrentJsonFileName = wantedJsonFileName;
                BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
                Program.mainForm.CurrentExportExcelItem = Util.Instance.parseRestBspfile(bspFileNameAfterConversion, out hyperQRestTest);
                //if (thread2 != null)
                //{
                //    thread2.Join();
                //}
            }
            else
            {
                startExcersiceThread(abosulteFilePath);

                string wantedBspFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, "_bsp");
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                Util.Instance.WaitForFileReadyWithTimeLimitation(wantedBspFileName, timeLimitation);
                //Thread thread = Util.Instance.StartAcdThread(wantedBspFileName, wantedJsonFileName);
                Program.mainForm.CurrentBspFileName = wantedBspFileName;
                Program.mainForm.CurrentJsonFileName = wantedJsonFileName;
                HyperQTest hyperQTest = null;
                Program.mainForm.CurrentExportExcelItem = Util.Instance.parseBspfile(wantedBspFileName, out hyperQTest);
                //thread.Join();
            }
            if (!isAnalyzed)
            {
                License.Instance.UseLicense();
                _log.Info("License point used for " + abosulteFilePath);
            }
            Program.mainForm.CurrentXmlFileName = abosulteFilePath;
        }

        public void startExcersiceThread(string targetFile)
        {
            new Thread(() =>
            {
                Util.Instance.openStress(targetFile,forPrint:false,hide:false);
            }
            ).Start();
        }

        public void startRestThread(string targetFile, bool isAnalyzed)
        {
            new Thread(() =>
                {
                    Util.Instance.openRest(targetFile);
                }
            ).Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            getDiskFiles();
            loadFileInfoIntoDataView();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            this.placeHolderFileName.Visible = this.textBoxFileName.Text == "";
            loadFileInfoIntoDataView();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            this.placeHolderFileName.Visible = false;
        }

        private void CheckedChanged(object sender, EventArgs e)
        {
            loadFileInfoIntoDataView();
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            getDiskFiles();
            loadFileInfoIntoDataView();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    class XmlFileInfo
    {
        public XmlFileInfo(string name, string time, bool analyzed, ECG_TYPE type)
        {
            this.文件名 = name;
            this.产生时间 = time;
            this.已分析 = analyzed;
            this.类型 = type;

            DateTime parsedTime;
            this.creationTime = DateTime.TryParse(time, out parsedTime)
                ? parsedTime
                : DateTime.MinValue;
        }

        public XmlFileInfo(string name, DateTime time, bool analyzed, ECG_TYPE type)
        {
            this.文件名 = name;
            this.产生时间 = time.ToString("yyyy-MM-dd HH:mm:ss");
            this.已分析 = analyzed;
            this.类型 = type;
            this.creationTime = time;
        }
        private string name;
        private string time;
        private DateTime creationTime;
        private bool analyzed;
        private ECG_TYPE type;

        public string 文件名 { get => name; set => name = value; }
        public string 产生时间 { get => time; set => time = value; }
        public bool 已分析 { get => analyzed; set => analyzed = value; }
        public ECG_TYPE 类型 { get => type; set => type = value; }
        public int 重分析次数 { get; set; }
        internal DateTime CreationTime { get => creationTime; }

    }
}
