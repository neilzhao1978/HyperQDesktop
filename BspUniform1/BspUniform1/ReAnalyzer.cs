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

        public ReAnalyzer()
        {
            InitializeComponent();
        }

        private void RestReAnalyzer_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            this.labelDataFolder.Text = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
            getDiskFiles();
            loadFileInfoIntoDataView();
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

            IList<XmlFileInfo> list = new List<XmlFileInfo>();
            for(int i = 0;  i<fileInfos.Count; i ++ )
            {
                string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fileInfos[i].FullName);
                bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                ECG_TYPE type = Util.Instance.GetFileType(fileInfos[i].FullName);
                XmlFileInfo restFileInfo = new XmlFileInfo(fileInfos[i].Name,
                    fileInfos[i].CreationTime, isAnalyzed, type);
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
            if (e.RowIndex >= 0)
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
            string filePath = Util.DataFolder(Util.Instance.cfg.AppSettings.Settings["FilePath"].Value);
            string abosulteFilePath = filePath + "\\" + fileName;
            Program.mainForm.setLabelDataPath(abosulteFilePath);
            if (!isAnalyzed)
            {
                DialogResult result = MessageBox.Show("分析可能导致点数消耗，确定要继续吗？", "提示", MessageBoxButtons.OKCancel);
                if (DialogResult.Cancel == result)
                {
                    return;
                }
            }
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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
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
        internal DateTime CreationTime { get => creationTime; }

    }
}
