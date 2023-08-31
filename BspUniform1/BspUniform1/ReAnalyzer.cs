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

        public ReAnalyzer()
        {
            InitializeComponent();
        }

        private void RestReAnalyzer_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            loadFileInfoIntoDataView();
        }

        private IList<XmlFileInfo> olderFileInfo = new List<XmlFileInfo>();

        private void loadFileInfoIntoDataView()
        {
            string filePath = Util.Instance.cfg.AppSettings.Settings["FilePath"].Value;

            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;
            if (!hasFile || !info.Exists)
            {
                return;
            }

            List<System.IO.FileInfo> rawXmlFiles = null;

            rawXmlFiles = info.GetFiles()
                .Where(x => (x.Extension.ToLower().Contains("xml")) 
                && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE )
                .ToList();

            IList<XmlFileInfo> currentList = fileList2RestFileInfo(rawXmlFiles);
            if(!isSameList(olderFileInfo,currentList))
            {
                olderFileInfo = deepCopyList(currentList);
                this.dataGridView1.DataSource = olderFileInfo;
                this.dataGridView1.Update();
            }
        }

        private IList<XmlFileInfo> deepCopyList(IList<XmlFileInfo> list)
        {
            IList<XmlFileInfo> newList = new List<XmlFileInfo>();
            foreach (XmlFileInfo info in list)
            {
                newList.Add(new XmlFileInfo(info.文件名, info.产生时间, info.是否已分析, info.类型));
            }
            // sort the newList by 产生时间 desc
            newList = newList.OrderByDescending(x => x.产生时间).ToList();
            return newList;
        }

        private Boolean isSameList(IList<XmlFileInfo> list1, IList<XmlFileInfo> list2)
        {
            list1.OrderBy(x => x.文件名);
            list2.OrderBy(x => x.文件名);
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
            }
            return true;
        }


        private IList<XmlFileInfo> fileList2RestFileInfo(List<System.IO.FileInfo> fileInfos)
        {
            IList<XmlFileInfo> list = new List<XmlFileInfo>();
            for(int i = 0;  i<fileInfos.Count; i ++ )
            {
                string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fileInfos[i].FullName);
                bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                ECG_TYPE type = Util.Instance.GetFileType(fileInfos[i].FullName);
                XmlFileInfo restFileInfo = new XmlFileInfo(fileInfos[i].Name, 
                    fileInfos[i].CreationTime.ToString(), isAnalyzed, type);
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
            Program.mainForm.setLabelDataPath(abosulteFilePath);
            if (!isAnalyzed) 
            {
                DialogResult result = MessageBox.Show("分析可能导致点数消耗，确定要继续吗？", "提示", MessageBoxButtons.OKCancel);
                if (DialogResult.Cancel == result)
                {
                    return;
                }
            }
            ECG_TYPE type = Util.Instance.GetFileType(abosulteFilePath);
            int timeLimitation = 120;
            if (type == ECG_TYPE.REST)
            {
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                string bspFileNameAfterConversion = filePath + "\\" + "new_" + Path.GetFileNameWithoutExtension(abosulteFilePath) + "_bsp";
                
                Thread thread = Util.Instance.createRestAnalysisThread(abosulteFilePath);
                thread.Start();
                
                Util.Instance.WaitForFileReadyWithTimeLimitation(bspFileNameAfterConversion, timeLimitation);
                
                Program.mainForm.CurrentBspFileName = bspFileNameAfterConversion;

                File.WriteAllText(wantedJsonFileName, "{}");

                Program.mainForm.CurrentJsonFileName = wantedJsonFileName;
                BspUniform1.bspFileFormat.HyperQTest hyperQRestTest = null;
                Program.mainForm.CurrentExportExcelItem = Util.Instance.parseRestBspfile(bspFileNameAfterConversion, out hyperQRestTest);
            } 
            else
            {
                startExcersiceThread(abosulteFilePath);

                string wantedBspFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, "_bsp");
                string wantedJsonFileName = Util.Instance.ChangeInputFilenameSuffix(abosulteFilePath, ".json");
                Util.Instance.WaitForFileReadyWithTimeLimitation(wantedBspFileName, timeLimitation);
                Thread thread = Util.Instance.StartAcdThread(wantedBspFileName, wantedJsonFileName);
                Program.mainForm.CurrentBspFileName = wantedBspFileName;
                Program.mainForm.CurrentJsonFileName = wantedJsonFileName;
                HyperQTest hyperQTest = null;
                Program.mainForm.CurrentExportExcelItem = Util.Instance.parseBspfile(wantedBspFileName, out hyperQTest);
                //thread.Join();
            }
            Program.mainForm.CurrentXmlFileName = abosulteFilePath;
        }

        public void startExcersiceThread(string targetFile)
        {
            new Thread(() =>
            {
                Util.Instance.openStress(targetFile);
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
            loadFileInfoIntoDataView();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadFileInfoIntoDataView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    class XmlFileInfo
    {
        public XmlFileInfo(string name, string time, bool analyzed, ECG_TYPE type)
        {
            this.文件名 = name;
            this.产生时间 = time;
            this.是否已分析 = analyzed;
            this.类型 = type;
        }
        private string name;
        private string time;
        private bool analyzed;
        private ECG_TYPE type;

        public string 文件名 { get => name; set => name = value; }
        public string 产生时间 { get => time; set => time = value; }
        public bool 是否已分析 { get => analyzed; set => analyzed = value; }
        public ECG_TYPE 类型 { get => type; set => type = value; }
    }
}
