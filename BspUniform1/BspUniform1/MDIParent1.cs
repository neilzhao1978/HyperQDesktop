using LicenseServer;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class MDIParent1 : Form
    {
        private int childFormNumber = 0;

        private string currentXmlFileName = "";
        public string CurrentXmlFileName
        {
            get => currentXmlFileName;
            set
            {
                currentXmlFileName = value;
            }
        }

        private string currentJsonFileName = "";
        public string CurrentJsonFileName { get => currentJsonFileName; set => currentJsonFileName = value; }

        private string currentBspFileName = "";
        public string CurrentBspFileName { get => currentBspFileName; set => currentBspFileName = value; }

        private IExportExcelItem currentExportExcelItem = null;
        public IExportExcelItem CurrentExportExcelItem { get => currentExportExcelItem; set => currentExportExcelItem = value; }

        private MainForm mainForm = null;
        
        public MainForm MainFormForExport { get => mainForm; set => mainForm = value; }
        
        public MDIParent1()
        {
            InitializeComponent();
            // Shift + right-click anywhere in the window: the helper programs (ToolsMenu).
            ToolsMenu.Attach(this);
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "窗口 " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "文本文件(*.txt)|*.txt|所有文件(*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "文本文件(*.txt)|*.txt|所有文件(*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void browserMenuItem1_Click(object sender, EventArgs e)
        {
            toolStrip.Visible = browserMenuItem1.Checked;
        }

        private void MDIParent1_Shown(object sender, EventArgs e)
        {
            this.dataBrowser = new BspUniform1.DataBrowser();
            this.dataBrowser.MdiParent = this;
            this.dataBrowser.ClientSize = new System.Drawing.Size(318, 828);
            ///this.dataBrowser.Dock = System.Windows.Forms.DockStyle.Left;
            this.dataBrowser.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.dataBrowser.Location = new System.Drawing.Point(0, 0);
            this.dataBrowser.Name = "dataBrowser";
            this.dataBrowser.Text = "数据浏览分析";
            this.dataBrowser.Visible = false;
            this.dataBrowser.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.dataBrowser.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Enabled = true;
            about.ShowDialog();
        }

        private void contentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LicenseToolWindow licenseTool = new LicenseToolWindow();
            licenseTool.MdiParent = this;
            licenseTool.Location = new System.Drawing.Point(400, 255);
            licenseTool.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            licenseTool.Show();
        }
        private System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private void 运动数据批量导出EToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //移走
            if (this.mainForm == null)
            {
                this.mainForm = new MainForm();
            }
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            DirectoryInfo info = new DirectoryInfo(path);
            var bspFiles = info.GetFiles()
            .Where(x => (x.FullName.ToLower().Contains("bsp")))
            .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
            .ToList();
             
            //mainForm.handleExport(ECG_TYPE.STRESS);
        }
        private void MDIParent1_Load(object sender, EventArgs e)
        {
            ApplyUiType();
        }

        private void ApplyUiType()
        {
            bool xiangxiUi = Program.IsXiangxiUi();
            this.运动数据批量分析AToolStripMenuItem.Visible = !xiangxiUi;
            this.运动数据批量分割SToolStripMenuItem.Visible = !xiangxiUi;
            this.运动数据批量导出EToolStripMenuItem.Visible = !xiangxiUi;
            this.静息数据批量导出RToolStripMenuItem.Visible = xiangxiUi;
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Setting formSetting = new Setting();
            formSetting.MdiParent = this;
            formSetting.Show();
        }
        private void 运动数据批量分析AToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //移走
            BatchAnalyzer batchAnalyzer = new BatchAnalyzer();
            batchAnalyzer.MdiParent = this;
            batchAnalyzer.Show();
        }
        private void 静息数据批量导出RToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.mainForm == null)
            {
                this.mainForm = new MainForm();
            }
            String path = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            DirectoryInfo info = new DirectoryInfo(path);
            var bspFiles = info.GetFiles()
            .Where(x => (x.FullName.ToLower().Contains("bsp")))
            .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
            .ToList();

            //mainForm.handleExport(ECG_TYPE.REST);
        }
        private void 运动数据批量分割SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileExtractor.Instance.batchPartialAnalyze(FileExtractor.REST_SUFFIX, false, true);
            FileExtractor.Instance.batchPartialAnalyze(FileExtractor.EXERCISE_SUFFIX, false, true);
            FileExtractor.Instance.batchPartialAnalyze(FileExtractor.RECOVER_SUFFIX, false, true);
        }
    }
}
