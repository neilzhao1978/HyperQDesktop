using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using BspUniform1.bspFileFormat;
using System.Drawing;

namespace BspUniform1
{
    public partial class Setting : Form
    {
        private const string UiTypeKey = "UiType";
        private const string HisConnectorPathKey = "HisConnectorPath";
        private const string PdfFilesPathKey = "PdfFilesPath";

        public Setting()
        {
            InitializeComponent();
        }

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(Setting));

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

            EnsureSetting(AnalyzerDataFolders.StressDataPathKey, "");
            this.textBoxStressDataPath.Text = cfg.AppSettings.Settings[AnalyzerDataFolders.StressDataPathKey].Value;
            EnsureSetting(AnalyzerDataFolders.RestDataPathKey, "");
            this.textBoxRestDataPath.Text = cfg.AppSettings.Settings[AnalyzerDataFolders.RestDataPathKey].Value;

            bool hasAcdAnalysisPathKey = cfg.AppSettings.Settings["AcdAnalysisPath"] != null;
            if (!hasAcdAnalysisPathKey)
            {
                cfg.AppSettings.Settings.Add("AcdAnalysisPath", "");
            }
            string AcdAnalysisPath = cfg.AppSettings.Settings["AcdAnalysisPath"].Value;
            this.textBoxAcdPath.Text = AcdAnalysisPath;

            EnsureSetting(UiTypeKey, Program.UiTypeChangsha);
            this.comboBoxUiType.SelectedItem = NormalizeUiType(cfg.AppSettings.Settings[UiTypeKey].Value);

            EnsureSetting(HisConnectorPathKey, "");
            this.textBoxHisConnectorPath.Text = cfg.AppSettings.Settings[HisConnectorPathKey].Value;

            EnsureSetting(PdfFilesPathKey, "");
            this.textBoxPdfFilesPath.Text = cfg.AppSettings.Settings[PdfFilesPathKey].Value;

            InitializePathTooltips();
        }

        // 路径文本框比较窄，长路径显示不全，鼠标悬停时用提示框显示完整路径。
        private void InitializePathTooltips()
        {
            TextBox[] pathTextBoxes = new TextBox[]
            {
                this.textBoxEdanPath,
                this.textBoxStressHyperQPath,
                this.textBoxRestHyperQPath,
                this.textBoxFilePath,
                this.textBoxStressDataPath,
                this.textBoxRestDataPath,
                this.textBoxAcdPath,
                this.textBoxHisConnectorPath,
                this.textBoxPdfFilesPath
            };

            foreach (TextBox pathTextBox in pathTextBoxes)
            {
                UpdatePathTooltip(pathTextBox);
                UpdatePathHint(pathTextBox);
                pathTextBox.TextChanged += new EventHandler(pathTextBox_TextChanged);
            }
        }

        private void pathTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdatePathTooltip(sender as TextBox);
            UpdatePathHint(sender as TextBox);
            if (sender == this.textBoxFilePath)
            {
                // An empty analyzer data folder follows this one; its hint names it.
                UpdatePathHint(this.textBoxStressDataPath);
                UpdatePathHint(this.textBoxRestDataPath);
            }
        }

        private readonly ComponentResourceManager settingResources = new ComponentResourceManager(typeof(Setting));

        // The status line under a path box: the resolved path, green when the file or folder is
        // there and red when it is not, or what an empty value means.
        private void UpdatePathHint(TextBox pathTextBox)
        {
            Label hint;
            if (pathTextBox == null || !this.pathHints.TryGetValue(pathTextBox, out hint))
            {
                return;
            }
            PathKind kind = this.pathKinds[pathTextBox];
            string text = pathTextBox.Text.Trim();
            if (text.Length == 0)
            {
                hint.ForeColor = UserManagementStyle.Muted;
                if (kind == PathKind.AnalyzerDataFolder)
                {
                    hint.Text = string.Format(this.settingResources.GetString("AnalyzerDataPathDefault"), this.textBoxFilePath.Text.Trim());
                    return;
                }
                hint.Text = this.settingResources.GetString(kind == PathKind.AcdFile ? "AcdPathDefault" : "PathNotSet");
                return;
            }
            string fullPath = text;
            bool exists = false;
            try
            {
                fullPath = Util.ResolveAppPath(text);
                exists = (kind == PathKind.Folder || kind == PathKind.AnalyzerDataFolder) ? Directory.Exists(fullPath) : File.Exists(fullPath);
            }
            catch (ArgumentException)
            {
            }
            catch (NotSupportedException)
            {
            }
            hint.ForeColor = exists ? Color.FromArgb(46, 125, 50) : Color.Firebrick;
            hint.Text = string.Format(this.settingResources.GetString(exists ? "PathFound" : "PathMissing"), fullPath);
        }

        private void UpdatePathTooltip(TextBox pathTextBox)
        {
            if (pathTextBox == null)
            {
                return;
            }
            this.toolTipPath.SetToolTip(pathTextBox, pathTextBox.Text);
        }

        private void EdanPath_Click(object sender, EventArgs e)
        {
            string edanPath = SelectFile();
            if (edanPath.Length > 0)
            {
                this.textBoxEdanPath.Text = edanPath;
                cfg.AppSettings.Settings["EdanPath"].Value = edanPath;
            }
        }

        private void HyperQPath_Click(object sender, EventArgs e)
        {
            string hyperQPath = SelectFile();
            if (hyperQPath.Length > 0)
            {
                this.textBoxStressHyperQPath.Text = hyperQPath;
                cfg.AppSettings.Settings["HyperQPath"].Value = hyperQPath;
            }
        }

        private void filePathSetting_Click(object sender, EventArgs e)
        {
            string filePath = SelectPath();
            if (filePath.Length > 0)
            {
                this.textBoxFilePath.Text = filePath;
                cfg.AppSettings.Settings["FilePath"].Value = filePath;
            }
        }

        private void userDb_Click(object sender, EventArgs e)
        {
            string filePath = SelectPath();
            if (filePath.Length > 0)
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
            EnsureSetting(UiTypeKey, Program.UiTypeChangsha);
            cfg.AppSettings.Settings[UiTypeKey].Value = NormalizeUiType(this.comboBoxUiType.SelectedItem as string);
            EnsureSetting(HisConnectorPathKey, "");
            cfg.AppSettings.Settings[HisConnectorPathKey].Value = this.textBoxHisConnectorPath.Text;
            EnsureSetting(PdfFilesPathKey, "");
            cfg.AppSettings.Settings[PdfFilesPathKey].Value = this.textBoxPdfFilesPath.Text;
            EnsureSetting(AnalyzerDataFolders.StressDataPathKey, "");
            cfg.AppSettings.Settings[AnalyzerDataFolders.StressDataPathKey].Value = this.textBoxStressDataPath.Text.Trim();
            EnsureSetting(AnalyzerDataFolders.RestDataPathKey, "");
            cfg.AppSettings.Settings[AnalyzerDataFolders.RestDataPathKey].Value = this.textBoxRestDataPath.Text.Trim();
            // cfg.AppSettings.Settings["UserDb"].Value = this.userDbPath.Text;
            cfg.Save();
            ConfigurationManager.RefreshSection("appSettings");
            _log.Info("Settings saved by '" + Program.currentUser.TelNum + "': EdanPath=" + this.textBoxEdanPath.Text
                + ", HyperQPath=" + this.textBoxStressHyperQPath.Text + ", HyperQRestPath=" + this.textBoxRestHyperQPath.Text
                + ", FilePath=" + this.textBoxFilePath.Text + ", StressDataPath=" + this.textBoxStressDataPath.Text
                + ", RestDataPath=" + this.textBoxRestDataPath.Text + ", AcdAnalysisPath=" + this.textBoxAcdPath.Text
                + ", UiType=" + this.comboBoxUiType.SelectedItem + ", HisConnectorPath=" + this.textBoxHisConnectorPath.Text
                + ", PdfFilesPath=" + this.textBoxPdfFilesPath.Text);
            // The analyzers read their data folder from their own bsp.properties.
            List<string> failed = AnalyzerDataFolders.Sync(cfg);
            if (failed.Count > 0)
            {
                MessageBox.Show(this, string.Format(this.settingResources.GetString("AnalyzerDataPathNotWritten"), string.Join("\n", failed)),
                    this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Program.mainForm.setLabelDataPath(cfg.AppSettings.Settings["FilePath"].Value);
            this.Close();
        }

        private void EnsureSetting(string key, string defaultValue)
        {
            if (cfg.AppSettings.Settings[key] == null)
            {
                cfg.AppSettings.Settings.Add(key, defaultValue);
            }
        }

        private string NormalizeUiType(string uiType)
        {
            return Program.UiTypeXiangxi.Equals(uiType, StringComparison.OrdinalIgnoreCase)
                ? Program.UiTypeXiangxi
                : Program.UiTypeChangsha;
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

            string dbString = "data source=" + dbFile;

            connectionStringBuilder.DataSource = dbString;
            connectionStringBuilder.Password = "ZYSW@2021";
            cn.ConnectionString = connectionStringBuilder.ToString();
            cn.Open();
            SQLiteCommand cmd = new SQLiteCommand();
            cmd.Connection = cn;
            cmd.CommandText = "CREATE TABLE user(用户名 varchar(64) primary key,密码 varchar(16), 角色 varchar(16) )";
            cmd.ExecuteNonQuery();

            cn.Close();
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            UserEditor userEditor = new UserEditor();
            userEditor.ShowDialog();
        }

        private void EditMedicines_Click(object sender, EventArgs e)
        {
            using (MedicineEditor medicineEditor = new MedicineEditor())
            {
                medicineEditor.ShowDialog(this);
            }
        }

        private void EditSuggestions_Click(object sender, EventArgs e)
        {
            using (SuggestionEditor suggestionEditor = new SuggestionEditor())
            {
                suggestionEditor.ShowDialog(this);
            }
        }

        private void EditStressWaveforms_Click(object sender, EventArgs e)
        {
            using (WaveformEditor waveformEditor = new WaveformEditor(WaveformCatalog.STRESS))
            {
                waveformEditor.ShowDialog(this);
            }
        }

        private void EditRestWaveforms_Click(object sender, EventArgs e)
        {
            using (WaveformEditor waveformEditor = new WaveformEditor(WaveformCatalog.REST))
            {
                waveformEditor.ShowDialog(this);
            }
        }

        private void EditReportLogo_Click(object sender, EventArgs e)
        {
            using (ReportLogoEditor reportLogoEditor = new ReportLogoEditor())
            {
                reportLogoEditor.ShowDialog(this);
            }
        }

        private void defaultValue_Click(object sender, EventArgs e)
        {
            this.textBoxEdanPath.Text = @"C:\SE-1515\ECG Workstation.exe";
            // Same package layout as App.config: analyzers beside this System folder.
            this.textBoxStressHyperQPath.Text = @"..\Analyzer Stress\bin\HyperQAnalysis.exe";
            this.textBoxFilePath.Text = @"C:\SE-1515\Export";
            this.textBoxRestHyperQPath.Text = @"..\Analyzer Rest\bin\HyperQAnalysisRest.exe";
            this.textBoxAcdPath.Text = @".\bsp.exe";
            this.comboBoxUiType.SelectedItem = Program.UiTypeChangsha;
            this.textBoxHisConnectorPath.Text = @".\DongShengHisConnector\DongshengHisConnector.exe";
            this.textBoxPdfFilesPath.Text = @"C:\SE-1515\Export";
            // Empty: both analyzers use the data folder above.
            this.textBoxStressDataPath.Text = "";
            this.textBoxRestDataPath.Text = "";
        }

        private void buttonStressDataPath_Click(object sender, EventArgs e)
        {
            string folder = SelectPath();
            if (!string.IsNullOrWhiteSpace(folder))
            {
                this.textBoxStressDataPath.Text = folder;
            }
        }

        private void buttonRestDataPath_Click(object sender, EventArgs e)
        {
            string folder = SelectPath();
            if (!string.IsNullOrWhiteSpace(folder))
            {
                this.textBoxRestDataPath.Text = folder;
            }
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

        private void label4_DoubleClick(object sender, EventArgs e)
        {
            string input = getEncryptyedResourceText();
            string pass = "bspresources";
            string output = StringCipher.Decrypt(input, pass);
            string replacedText = output.Replace("2.2.0", "2.2.1");

            string encryptedText = StringCipher.Encrypt(replacedText, pass);
            writeEncryptyedResourceText(encryptedText);
        }
        private string writeEncryptyedResourceText(string encryptedText)
        {
            string resourceFileName = getResourceFileName();
            File.WriteAllText(resourceFileName, encryptedText);
            return resourceFileName;
        }
        private string getEncryptyedResourceText()
        {
            string resourceFileName = getResourceFileName();
            string encryptedText = readfile(resourceFileName);
            return encryptedText;
        }

        private string getResourceFileName()
        {
            string getFileDirectory(string file)
            {
                return Path.GetDirectoryName(file);
            }
            string fullFileName = Util.ResolveAppPath(cfg.AppSettings.Settings["HyperQPath"].Value);
            if (String.IsNullOrEmpty(fullFileName))
            {
                MessageBox.Show("Please select a valid HyperQ directory", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            string dir = getFileDirectory(fullFileName);
            string resourceFileName = dir + "\\Resources\\Resources.cn.lang";
            return resourceFileName;
        }

        private string readfile(string fileName)
        {
            string text = "";
            try
            {
                using (StreamReader streamReader = new StreamReader(fileName))
                {
                    text = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return text;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void buttonHisConnectorPath_Click(object sender, EventArgs e)
        {
            string hisConnectorPath = SelectFile();
            if (string.IsNullOrWhiteSpace(hisConnectorPath))
                return;

            this.textBoxHisConnectorPath.Text = hisConnectorPath;
            EnsureSetting(HisConnectorPathKey, "");
            cfg.AppSettings.Settings[HisConnectorPathKey].Value = hisConnectorPath;
        }

        private void buttonPdfFilesPath_Click(object sender, EventArgs e)
        {
            string pdfFilesPath = SelectPath();
            if (string.IsNullOrWhiteSpace(pdfFilesPath))
                return;

            this.textBoxPdfFilesPath.Text = pdfFilesPath;
            EnsureSetting(PdfFilesPathKey, "");
            cfg.AppSettings.Settings[PdfFilesPathKey].Value = pdfFilesPath;
        }
    }
        
}
