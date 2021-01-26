using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class Setting : Form
    {
        public Setting()
        {
            InitializeComponent();
        }

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private void Setting_Load(object sender, EventArgs e)
        {
            string edanPath = cfg.AppSettings.Settings["EdanPath"].Value;
            this.textBoxEdanPath.Text = edanPath;

            bool hasHyperQKey = cfg.AppSettings.Settings["HyperQPath"] != null;
            if (!hasHyperQKey)
            {
                cfg.AppSettings.Settings.Add("HyperQPath", "");
            }
            string hyperQPath = cfg.AppSettings.Settings["HyperQPath"].Value;
            this.textBoxHyperQPath.Text = hyperQPath;

            bool hasFilePathKey = cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePathKey)
            {
                cfg.AppSettings.Settings.Add("FilePath", "");
            }
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;
            this.textBoxFilePath.Text = filePath;

        }

        private void EdanPath_Click(object sender, EventArgs e)
        {
            string edanPath = SelectPath();
            this.textBoxEdanPath.Text = edanPath;
            cfg.AppSettings.Settings["EdanPath"].Value = edanPath;
            cfg.Save();
        }

        private void HyperQPath_Click(object sender, EventArgs e)
        {
            string hyperQPath = SelectPath();
            this.textBoxHyperQPath.Text = hyperQPath;
            cfg.AppSettings.Settings["HyperQPath"].Value = hyperQPath;
            cfg.Save();
        }

        private void filePathSetting_Click(object sender, EventArgs e)
        {
            string filePath = SelectPath();
            this.textBoxFilePath.Text = filePath;
            cfg.AppSettings.Settings["FilePath"].Value = filePath;
            cfg.Save();
        }

        private string SelectPath() //弹出一个选择目录的对话框
        {
            FolderBrowserDialog path = new FolderBrowserDialog();
            path.ShowDialog();
            return path.SelectedPath;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cfg.AppSettings.Settings["EdanPath"].Value = this.textBoxEdanPath.Text;
            cfg.AppSettings.Settings["HyperQPath"].Value = this.textBoxHyperQPath.Text;
            cfg.AppSettings.Settings["FilePath"].Value = this.textBoxFilePath.Text;
            cfg.Save();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
