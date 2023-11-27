using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public MDIParent1()
        {
            InitializeComponent();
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
            this.dataBrowser.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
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
    }
}
