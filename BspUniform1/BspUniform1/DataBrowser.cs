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
using System.Reflection;
using HyperQAnalysis;

namespace BspUniform1
{

    public partial class DataBrowser : Form
    {
        public DataBrowser()
        {
            InitializeComponent();
        }
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        public Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private void RestReAnalyzer_Load(object sender, EventArgs e)
        {
            ApplyUiType();

            // start a timer and fire once after 2 seconds

             timer.Interval = 10;
             timer.Tick += new EventHandler(timer1_Tick);
             timer.Start();  

            Control.CheckForIllegalCrossThreadCalls = false;

        }

        private void ApplyUiType()
        {
            bool xiangxiUi = Program.IsXiangxiUi();
            this.checkBoxRest.Checked = xiangxiUi;
            this.checkBoxRest.Enabled = xiangxiUi;
            this.checkBoxStress.Checked = !xiangxiUi;
            this.checkBoxStress.Enabled = !xiangxiUi;
        }

        private IList<XmlFileInfo> olderFileInfo = new List<XmlFileInfo>();

        private List<System.IO.FileInfo> rawXmlFiles = null;
        private void getDiskFiles()
        {
            string filePath = Util.Instance.cfg.AppSettings.Settings["FilePath"].Value;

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
            this.dataGridView1.Columns[0].Width = 180;
            this.dataGridView1.Columns[1].Width = 30;
            this.dataGridView1.Columns[2].Width = 30;
            this.dataGridView1.Columns[3].Width = 30;
            this.dataGridView1.Update();
            this.dataGridView1.Refresh();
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
            
            if (this.radioButtonTimeAsc.Checked)
            {
                resultList = resultList.OrderBy(x => x.产生时间).ToList();
            }

            if (this.radioButtonTimeDesc.Checked)
            {
                resultList = resultList.OrderBy(x => x.产生时间).Reverse().ToList();
            }
            return resultList;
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
                    fileInfos[i].CreationTime.ToString("yy-MM-dd"), isAnalyzed, type);
                list.Add(restFileInfo);
            }

            return list;
        }

        private bool getIsAnalyzed(string rawFileName)
        {
            string filePath = Util.Instance.cfg.AppSettings.Settings["FilePath"].Value;
            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            List<System.IO.FileInfo> bspFiles = null;
            bspFiles = info.GetFiles()
                .Where(x => (x.FullName.ToLower().Contains(rawFileName.ToLower()+"_bsp")) )
                .ToList();
            return bspFiles != null && bspFiles.Count > 0;
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string fileName = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            bool isAnalyzed = (bool)this.dataGridView1.CurrentRow.Cells[2].Value;
            string filePath = Util.Instance.cfg.AppSettings.Settings["FilePath"].Value;
            string abosulteFilePath = filePath + "\\" + fileName;
            // Program.mainForm.setLabelDataPath(abosulteFilePath);
            if (!isAnalyzed)
            {
                DialogResult result = MessageBox.Show("分析可能导致点数消耗，确定要继续吗？", "提示", MessageBoxButtons.OKCancel);
                if (DialogResult.Cancel == result)
                {
                    return;
                }
                bool newUI = this.cfg.AppSettings.Settings["NewUI"].Value == "true";
                if (!License.Instance.Avaliable() && newUI )
                {
                    MessageBox.Show("没有足够的点数，请联系管理员");
                    return;
                }
            }

            ECG_TYPE type = Util.Instance.GetFileType(abosulteFilePath);
            int timeLimitation = 120;
            if (type == ECG_TYPE.REST)
            {
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                string bspFileNameAfterConversion = filePath + "\\" + "new_" + Path.GetFileNameWithoutExtension(abosulteFilePath) + "_bsp";

                if (!File.Exists(bspFileNameAfterConversion))
                {
                    Thread thread = Util.Instance.createRestAnalysisThread(abosulteFilePath, false, true);
                    thread.Start();
                    // OriginalSignaleGenerator.Instance.BatchOriginalWaveGenerate(abosulteFilePath);
                    thread.Join();
                }

                Util.Instance.WaitForFileReadyWithTimeLimitation(bspFileNameAfterConversion, timeLimitation);
                Program.mdiHyperQ.CurrentBspFileName = bspFileNameAfterConversion;
                
                // TODO analysis rest wave type.
                // string waveTypeJsonFile;
                // Thread thread2 = Util.Instance.StartRestWaveRecgThread(bspFileNameAfterConversion, out waveTypeJsonFile);

                File.WriteAllText(wantedJsonFileName, "{}");

                Program.mdiHyperQ.CurrentJsonFileName = wantedJsonFileName;
                BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
                Program.mdiHyperQ.CurrentExportExcelItem = Util.Instance.parseRestBspfile(bspFileNameAfterConversion, out hyperQRestTest);

                HyperqRestWave hyperqRestWave = new HyperqRestWave();
                hyperqRestWave.StartPosition = FormStartPosition.Manual;
                hyperqRestWave.BspfileName = bspFileNameAfterConversion;
                hyperqRestWave.SourceFileName = abosulteFilePath;
                hyperqRestWave.MdiParent = this.MdiParent;
                hyperqRestWave.Show();
                /*
                if (thread2 != null)
                {
                    thread2.Join();
                }*/
            }
            else if (type == ECG_TYPE.STRESS)
            {
                string wantedBspFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, "_bsp");
                if (!File.Exists(wantedBspFileName))
                {
                    Util.Instance.openStressByDll(abosulteFilePath);
                    // startExcersiceThread(abosulteFilePath);
                }
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                // Util.Instance.WaitForFileReadyWithTimeLimitation(wantedBspFileName, timeLimitation);
                //Thread thread = Util.Instance.StartAcdThread(wantedBspFileName, wantedJsonFileName);
                Program.mdiHyperQ.CurrentBspFileName = wantedBspFileName;
                Program.mdiHyperQ.CurrentJsonFileName = wantedJsonFileName;
                HyperQTest hyperQTest = null;
                Program.mdiHyperQ.CurrentExportExcelItem = Util.Instance.parseBspfile(wantedBspFileName, out hyperQTest);

                HyperqTrends hyperqTrends = new HyperqTrends();
                hyperqTrends.StartPosition = FormStartPosition.Manual;
                hyperqTrends.MdiParent = this.MdiParent;
                hyperqTrends.BspFileName = wantedBspFileName;
                hyperqTrends.MdiParent = this.MdiParent;
                hyperqTrends.Show();
                //thread.Join();
            }
            if (!isAnalyzed)
            {
                License.Instance.UseLicense();
            }
            Program.mdiHyperQ.CurrentXmlFileName = abosulteFilePath;
        }

        public void startExcersiceThread(string targetFile)
        {
            new Thread(() =>
            {
                Util.Instance.openStress(targetFile,forPrint:false, hide: false);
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
            timer.Stop();
            timer.Dispose();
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

        private void DataBrowser_Shown(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
