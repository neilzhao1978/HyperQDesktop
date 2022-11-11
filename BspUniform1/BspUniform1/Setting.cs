using System;
using System.Configuration;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;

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
            bool hasEdanPath = cfg.AppSettings.Settings["EdanPath"] != null;
            if (!hasEdanPath)
            {
                cfg.AppSettings.Settings.Add("EdanPath", "");
            }
            string edanPath = cfg.AppSettings.Settings["EdanPath"].Value;
            this.textBoxEdanPath.Text = edanPath;

            bool hasHyperQKey = cfg.AppSettings.Settings["HyperQPath"] != null;
            if (!hasHyperQKey)
            {
                cfg.AppSettings.Settings.Add("HyperQPath", "");
            }
            string hyperQPath = cfg.AppSettings.Settings["HyperQPath"].Value;
            this.textBoxStressHyperQPath.Text = hyperQPath;

            bool hasHyperQRestKey = cfg.AppSettings.Settings["HyperQRestPath"] != null;
            if (!hasHyperQRestKey)
            {
                cfg.AppSettings.Settings.Add("HyperQRestPath", "");
            }
            string HyperQRestPath = cfg.AppSettings.Settings["HyperQRestPath"].Value;
            this.textBoxRestHyperQPath.Text = HyperQRestPath;

            bool hasFilePathKey = cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePathKey)
            {
                cfg.AppSettings.Settings.Add("FilePath", "");
            }
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;
            this.textBoxFilePath.Text = filePath;

            bool hasAcdAnalysisPathKey = cfg.AppSettings.Settings["AcdAnalysisPath"] != null;
            if (!hasAcdAnalysisPathKey)
            {
                cfg.AppSettings.Settings.Add("AcdAnalysisPath", "");
            }
            string AcdAnalysisPath = cfg.AppSettings.Settings["AcdAnalysisPath"].Value;
            this.textBoxAcdPath.Text = AcdAnalysisPath;
        }

        private void EdanPath_Click(object sender, EventArgs e)
        {
            string edanPath = SelectFile();
            if(edanPath.Length>0)
            {
                this.textBoxEdanPath.Text = edanPath;
                cfg.AppSettings.Settings["EdanPath"].Value = edanPath;
            }
        }

        private void HyperQPath_Click(object sender, EventArgs e)
        {
            string hyperQPath = SelectFile();
            if(hyperQPath.Length > 0)
            {
                this.textBoxStressHyperQPath.Text = hyperQPath;
                cfg.AppSettings.Settings["HyperQPath"].Value = hyperQPath;
            }
        }

        private void filePathSetting_Click(object sender, EventArgs e)
        {
            string filePath = SelectPath();
            if(filePath.Length > 0)
            {
                this.textBoxFilePath.Text = filePath;
                cfg.AppSettings.Settings["FilePath"].Value = filePath;
            }
        }

        private void userDb_Click(object sender, EventArgs e)
        {
            string filePath = SelectPath();
            if(filePath.Length > 0 )
            {
                // this.userDbPath.Text = filePath;
                // cfg.AppSettings.Settings["UserDb"].Value = filePath;
            }
        }

        private string SelectPath() //弹出一个选择目录的对话框
        {
            FolderBrowserDialog path = new FolderBrowserDialog();
            path.ShowDialog();
            return path.SelectedPath;
        }

        private string SelectFile() //弹出一个选择目录的对话框
        {
            OpenFileDialog file = new OpenFileDialog();
            file.ShowDialog();
            return file.FileName;
        }

        private void save_Click(object sender, EventArgs e)
        {
            cfg.AppSettings.Settings["EdanPath"].Value = this.textBoxEdanPath.Text;
            cfg.AppSettings.Settings["HyperQPath"].Value = this.textBoxStressHyperQPath.Text;
            cfg.AppSettings.Settings["FilePath"].Value = this.textBoxFilePath.Text;
            cfg.AppSettings.Settings["HyperQRestPath"].Value = this.textBoxRestHyperQPath.Text;
            cfg.AppSettings.Settings["AcdAnalysisPath"].Value = this.textBoxAcdPath.Text;
            // cfg.AppSettings.Settings["UserDb"].Value = this.userDbPath.Text;
            cfg.Save();
            Program.mainForm.setLabelDataPath(cfg.AppSettings.Settings["FilePath"].Value);
            this.Close();
        }

        private void cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private static void CreateDbFile(string dbFile)
        {
            SQLiteConnection cn = new SQLiteConnection();

            SQLiteConnectionStringBuilder connectionStringBuilder = new SQLiteConnectionStringBuilder();

            string dbString = "data source=" + dbFile ;

            connectionStringBuilder.DataSource = dbString;
            connectionStringBuilder.Password = "ZYSW@2021";
            cn.ConnectionString = connectionStringBuilder.ToString();

            cn.Open();

            SQLiteCommand cmd = new SQLiteCommand();
            cmd.Connection = cn;
            cmd.CommandText = "CREATE TABLE user(用户名 varchar(16) primary key,密码 varchar(16), 角色 varchar(16) )";
            cmd.ExecuteNonQuery();

            cn.Close();
        }



        private void Edit_Click(object sender, EventArgs e)
        {
            UserEditor userEditor = new UserEditor();
            userEditor.ShowDialog();
        }

        private void defaultValue_Click(object sender, EventArgs e)
        {
            this.textBoxEdanPath.Text = @"C:\SE-1515\ECG Workstation.exe";
            this.textBoxStressHyperQPath.Text = @"C:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\HyperQAnalysis.exe";
            this.textBoxFilePath.Text = @"C:\SE-1515\Export";
            this.textBoxRestHyperQPath.Text = @"C:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\HyperQAnalysisRest.exe";
            this.textBoxAcdPath.Text = @".\bsp.exe";
        }

        private void restPathSetting(object sender, EventArgs e)
        {
            string hyperQPath = SelectFile();
            if (hyperQPath.Length > 0)
            {
                this.textBoxRestHyperQPath.Text = hyperQPath;
                cfg.AppSettings.Settings["HyperQRestPath"].Value = hyperQPath;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string AcdAnalysiserPath = SelectFile();
            if (AcdAnalysiserPath.Length > 0)
            {
                this.textBoxAcdPath.Text = AcdAnalysiserPath;
                cfg.AppSettings.Settings["AcdAnalysisPath"].Value = AcdAnalysiserPath;
            }
        }
    }
}
