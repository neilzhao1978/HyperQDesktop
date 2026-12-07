using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using System.ServiceProcess;
using System.Threading.Tasks;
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

            EnsureSetting(UiTypeKey, Program.UiTypeChangsha);
            this.comboBoxUiType.SelectedItem = NormalizeUiType(cfg.AppSettings.Settings[UiTypeKey].Value);

            EnsureSetting(HisConnectorPathKey, "");
            this.textBoxHisConnectorPath.Text = cfg.AppSettings.Settings[HisConnectorPathKey].Value;

            EnsureSetting(PdfFilesPathKey, "");
            this.textBoxPdfFilesPath.Text = cfg.AppSettings.Settings[PdfFilesPathKey].Value;

            InitializePathTooltips();
            RefreshUploadAgentStatus();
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
                hint.Text = this.settingResources.GetString("PathNotSet");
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
                + ", RestDataPath=" + this.textBoxRestDataPath.Text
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

        private UploadAgentStatus uploadAgentStatus;
        private bool uploadAgentBusy;

        private void RefreshUploadAgentStatus()
        {
            if (this.labelUploadAgentStatus == null)
            {
                return;
            }
            this.uploadAgentStatus = UploadAgentManager.GetStatus();
            ApplyUploadAgentUi();
        }

        private void ApplyUploadAgentUi()
        {
            UploadAgentStatus status = this.uploadAgentStatus ?? new UploadAgentStatus();
            bool busy = this.uploadAgentBusy;

            if (!status.IsInstalled)
            {
                this.labelUploadAgentStatus.Text = "未安装";
                this.labelUploadAgentStatus.ForeColor = UserManagementStyle.Muted;
            }
            else if (status.IsDisabled)
            {
                this.labelUploadAgentStatus.Text = status.IsRunning
                    ? "已安装 — 运行中（启动类型：已禁用）"
                    : "已安装 — 已禁用（已停止）";
                this.labelUploadAgentStatus.ForeColor = Color.FromArgb(180, 100, 0);
            }
            else if (status.IsRunning)
            {
                this.labelUploadAgentStatus.Text = "已安装 — 运行中（开机自动启动）";
                this.labelUploadAgentStatus.ForeColor = Color.FromArgb(46, 125, 50);
            }
            else
            {
                this.labelUploadAgentStatus.Text = "已安装 — 已停止（" + FormatServiceStatus(status.ServiceStatus) + "）";
                this.labelUploadAgentStatus.ForeColor = Color.FromArgb(180, 100, 0);
            }

            if (status.CanInstall)
            {
                this.labelUploadAgentPackageHint.ForeColor = UserManagementStyle.Muted;
                this.labelUploadAgentPackageHint.Text = status.IsInstalled
                    ? "管理页面：" + status.WebUiUrl + "    安装包：" + Path.GetDirectoryName(status.InstallScriptPath)
                    : "安装包已就绪：" + Path.GetDirectoryName(status.InstallScriptPath);
            }
            else
            {
                this.labelUploadAgentPackageHint.ForeColor = status.IsInstalled ? UserManagementStyle.Muted : Color.Firebrick;
                this.labelUploadAgentPackageHint.Text = status.IsInstalled
                    ? "管理页面：" + status.WebUiUrl + "（未在程序目录旁找到 upload-agent 安装包）"
                    : "未找到 upload-agent 安装包（请确认与 System 同级的 upload-agent 文件夹存在）";
            }

            this.buttonUploadAgentInstall.Text = this.settingResources.GetString(
                status.IsInstalled ? "UploadAgentUpgrade" : "UploadAgentInstall");
            this.buttonUploadAgentInstall.Enabled = !busy && status.CanInstall;
            this.buttonUploadAgentUninstall.Enabled = !busy && status.CanUninstall;
            this.buttonUploadAgentEnable.Enabled = !busy && status.IsInstalled && (status.IsDisabled || !status.IsRunning);
            this.buttonUploadAgentDisable.Enabled = !busy && status.IsInstalled && (!status.IsDisabled || status.IsRunning);
            this.buttonUploadAgentOpenUi.Enabled = !busy && status.IsRunning;
            this.buttonUploadAgentRefresh.Enabled = !busy;
        }

        private static string FormatServiceStatus(ServiceControllerStatus? status)
        {
            if (!status.HasValue)
            {
                return "未知";
            }
            switch (status.Value)
            {
                case ServiceControllerStatus.Running: return "运行中";
                case ServiceControllerStatus.Stopped: return "已停止";
                case ServiceControllerStatus.StartPending: return "正在启动";
                case ServiceControllerStatus.StopPending: return "正在停止";
                case ServiceControllerStatus.Paused: return "已暂停";
                default: return status.Value.ToString();
            }
        }

        private async void RunUploadAgentActionAsync(string progressText, Func<UploadAgentActionResult> action)
        {
            if (this.uploadAgentBusy)
            {
                return;
            }
            this.uploadAgentBusy = true;
            this.labelUploadAgentFeedback.ForeColor = UserManagementStyle.Muted;
            this.labelUploadAgentFeedback.Text = progressText;
            ApplyUploadAgentUi();
            try
            {
                UploadAgentActionResult result = await Task.Run(action);
                if (this.IsDisposed)
                {
                    return;
                }
                this.labelUploadAgentFeedback.ForeColor = result.Succeeded
                    ? Color.FromArgb(46, 125, 50)
                    : (result.Cancelled ? UserManagementStyle.Muted : Color.Firebrick);
                this.labelUploadAgentFeedback.Text = result.Message ?? "";
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    this.uploadAgentBusy = false;
                    RefreshUploadAgentStatus();
                }
            }
        }

        private void buttonUploadAgentInstall_Click(object sender, EventArgs e)
        {
            string scriptPath = this.uploadAgentStatus?.InstallScriptPath;
            RunUploadAgentActionAsync("正在安装自动上传工具，请在弹出的窗口中确认管理员权限…",
                () => UploadAgentManager.Install(scriptPath));
        }

        private void buttonUploadAgentUninstall_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(this,
                "确定要卸载自动上传工具吗？\n\n卸载后将移除 HyperQUploadAgent 系统服务和程序文件，已保存的配置和上传记录会保留。",
                this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
            {
                return;
            }
            string scriptPath = this.uploadAgentStatus?.UninstallScriptPath;
            RunUploadAgentActionAsync("正在卸载自动上传工具，请在弹出的窗口中确认管理员权限…",
                () => UploadAgentManager.Uninstall(scriptPath));
        }

        private void buttonUploadAgentEnable_Click(object sender, EventArgs e)
        {
            RunUploadAgentActionAsync("正在启用并启动自动上传服务…",
                () => UploadAgentManager.EnableService());
        }

        private void buttonUploadAgentDisable_Click(object sender, EventArgs e)
        {
            RunUploadAgentActionAsync("正在停止并禁用自动上传服务…",
                () => UploadAgentManager.DisableService());
        }

        private void buttonUploadAgentOpenUi_Click(object sender, EventArgs e)
        {
            try
            {
                UploadAgentManager.OpenWebUi(this.uploadAgentStatus?.WebUiUrl);
            }
            catch (Exception ex)
            {
                _log.Error("Failed to open Upload Agent Web UI.", ex);
                MessageBox.Show(this, "无法打开配置页面：" + ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonUploadAgentRefresh_Click(object sender, EventArgs e)
        {
            this.labelUploadAgentFeedback.Text = "";
            RefreshUploadAgentStatus();
        }
    }
        
}
