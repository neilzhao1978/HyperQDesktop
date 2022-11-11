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

namespace BspUniform1
{

    public partial class RestReAnalyzer : Form
    {
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public RestReAnalyzer()
        {
            InitializeComponent();
        }

        private void RestReAnalyzer_Load(object sender, EventArgs e)
        {
            loadFileInfoIntoDataView();
        }

        private void loadFileInfoIntoDataView()
        {
            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;

            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            bool hasFile = info.GetFiles().Length != 0;
            if (!hasFile || !info.Exists)
            {
                return;
            }

            List<System.IO.FileInfo> bspFiles = null;

            bspFiles = info.GetFiles()
                .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > MainForm.THRESHOLD_OF_REST_ECG_FILE_SIZE)
                .ToList();

            IList<RestFileInfo> list = fileList2RestFileInfo(bspFiles);


            this.dataGridView1.DataSource = list;
            this.dataGridView1.Update();
        }

        private IList<RestFileInfo> fileList2RestFileInfo(List<System.IO.FileInfo> fileInfos)
        {
            IList<RestFileInfo> list = new List<RestFileInfo>();
            for(int i = 0;  i<fileInfos.Count; i ++ )
            {
                string fileWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fileInfos[i].FullName);
                bool isAnalyzed = getIsAnalyzed(fileWithoutExtension);
                RestFileInfo restFileInfo = new RestFileInfo(fileInfos[i].Name, 
                    fileInfos[i].CreationTime.ToString(), isAnalyzed);
                list.Add(restFileInfo);
            }

            return list;
        }

        private bool getIsAnalyzed(string rawFileName)
        {
            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(filePath);
            List<System.IO.FileInfo> bspFiles = null;
            bspFiles = info.GetFiles()
                .Where(x => (x.FullName.ToLower().Contains("new_"+rawFileName.ToLower()+"_bsp")) )
                .ToList();
            return bspFiles != null && bspFiles.Count > 0;
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string fileName = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string hyperQRestPath = this.cfg.AppSettings.Settings["HyperQRestPath"].Value;
            string filePath = this.cfg.AppSettings.Settings["FilePath"].Value;
            DialogResult result = MessageBox.Show("分析可能导致点数消耗，确定要继续吗？", "提示", MessageBoxButtons.OKCancel);
            if (DialogResult.Cancel == result)
            {
                return;
            }
            startRestAnalyze(hyperQRestPath, filePath + "\\" + fileName);
            loadFileInfoIntoDataView();
        }

        private void startRestAnalyze(string hyperQRestPath, string targetFile)
        {
            Process pro = new Process();
            string workpath = Path.GetDirectoryName(hyperQRestPath);
            if (!File.Exists(workpath + "\\edan_boying_hq.exe"))
            {
                MessageBox.Show("请将文件转换器复制到可执行文件目录。");
                return;
            }
            if (targetFile.Contains(" "))
            {
                MessageBox.Show("文件名中存在空格。");
                return;
            }
            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = "edan_boying_hq.exe"; //启动的程序路径
            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = (" -i ") + targetFile + " -t " + @".\template.xml" + " -o " + @".\HyperQAnalysisRest.exe ";
            killProcess("HyperQAnalysisRest.exe");
            pro.Start();
            pro.WaitForExit();
        }

        private void killProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }
    }

    class RestFileInfo
    {
        public RestFileInfo(string name, string time, bool analyzed)
        {
            this.文件名 = name;
            this.产生时间 = time;
            this.是否已分析 = analyzed;
        }
        private string name;
        private string time;
        private bool analyzed;

        public string 文件名 { get => name; set => name = value; }
        public string 产生时间 { get => time; set => time = value; }
        public bool 是否已分析 { get => analyzed; set => analyzed = value; }
    }
}
