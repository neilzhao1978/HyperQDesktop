using System;
using System.Configuration;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using Microsoft.Win32;
using CommonUtils;

namespace BspUniform1
{
    public partial class Setting : Form
    {

        static public string DB_FILE_NAME = @"\user.db";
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
            this.textBoxHyperQPath.Text = hyperQPath;

            bool hasFilePathKey = cfg.AppSettings.Settings["FilePath"] != null;
            if (!hasFilePathKey)
            {
                cfg.AppSettings.Settings.Add("FilePath", "");
            }
            string filePath = cfg.AppSettings.Settings["FilePath"].Value;
            this.textBoxFilePath.Text = filePath;

            SoftRegCode softRegCode = new SoftRegCode();
            String regCode = softRegCode.getRNum();
            this.RegCode.Text = regCode;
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
                this.textBoxHyperQPath.Text = hyperQPath;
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
            cfg.AppSettings.Settings["HyperQPath"].Value = this.textBoxHyperQPath.Text;
            cfg.AppSettings.Settings["FilePath"].Value = this.textBoxFilePath.Text;
            //cfg.AppSettings.Settings["UserDb"].Value = this.userDbPath.Text;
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
            /*+ ";"
                + "Version = 3;"
                + "MaxPoolSize=" + 10 + ";"
                + "MinPoolSize=" + 5 + ";"
                + "ConnectTimeout=" + 15 + ";"
                + "ConnectionLifetime=" + 15 + ";"
                + "AsynchronousProcessing=" + false + ";";
            */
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
            userEditor.Show();
        }

        private void defaultValue_Click(object sender, EventArgs e)
        {
            this.textBoxEdanPath.Text = @"C:\SE-1515\ECG Workstation.exe";
            this.textBoxHyperQPath.Text = @"C:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\HyperQAnalysis.exe";
            this.textBoxFilePath.Text = @"C:\SE-1515\Export";
            // this.userDbPath.Text = System.Environment.CurrentDirectory; ;
        }

        private void license_Click(object sender, EventArgs e)
        {
            try
            {
                string parsedString = AESHelper.Decrypt(this.license.Text, "ZYSW@2021ZYSW@2021ZYSW@2021ZYSW@");
                string[] spliteParsedString = parsedString.Split('|');
                SoftRegCode softRegCode = new SoftRegCode();
                if (!spliteParsedString[0].Equals(softRegCode.getRNum()))
                {
                    throw new Exception();
                }
                Int16 addCount = Int16.Parse(spliteParsedString[1]);
                DbHelper.GetInstance().UpdateLicenseInfo(addCount);

                RegistryKey registryKey = RegeditUtilsV2.Read(RegeditUtilsV2.LisenceKey);
                bool hasRegistryKey = registryKey != null;
                if (!hasRegistryKey)
                {
                    RegeditUtilsV2.CreateRegedit(RegeditUtilsV2.LisenceKey, RegeditUtilsV2.LisenceName,"");
                    registryKey = RegeditUtilsV2.Read(RegeditUtilsV2.LisenceKey);
                }
                string fileMd5 = RegeditUtilsV2.GetMD5HashFromFile(DbHelper.GetInstance().DbFilePath);
                RegeditUtilsV2.Update(registryKey, RegeditUtilsV2.LisenceName, fileMd5);
            }
            catch (Exception ex)
            {
                MessageBox.Show("请检查授权码是否完整！" + ex.Message);
            }

        }

        private void button5_KeyDown(object sender, KeyEventArgs e)
        {
            String keyString = e.KeyCode.ToString();
            if(e.Control && keyString.Equals("L"))
            {
                
                string x = AESHelper.Encrypt(this.license.Text, "ZYSW@2021ZYSW@2021ZYSW@2021ZYSW@");
                this.license.Text = x;
            }
            
        }
    }
}
