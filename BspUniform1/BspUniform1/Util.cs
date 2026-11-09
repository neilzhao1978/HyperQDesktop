using BspUniform1.bspFileFormat;
using HyperQAnalysis;
using LibGit2Sharp;
using LinkDotNet.NUniqueHardwareID;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Configuration = System.Configuration.Configuration;

namespace BspUniform1
{
    public class Util
    {
        public const string BoyingExeFileName = "TeleECGU.exe";
        public const string EdanExeFileName = "ECG Workstation.exe";
        public const string StressWaveAnalysisExeFileName = "bsp.exe";
        public const string MiAnalysisExeFileName = "bsp_mi.exe";
        public const string RestDataWaveRecog = "rest_data_wave_recog.exe";
        public const string RestCalcEngine = "./restlib/HyperQAnalysisRest.exe";
        public const string StressCalcEngine = "./stresslib/HyperQAnalysis.exe";
        public const int THRESHOLD_OF_REST_ECG_FILE_SIZE = 3 * 1024 * 1024;
        public const int THRESHOLD_OF_EXE_ECG_FILE_SIZE = 30 * 1024 * 1024;

        public Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private static readonly ILog _log = LogManager.GetLogger(typeof(Util));

        // The path settings (HyperQPath, HyperQRestPath, AcdAnalysisPath, HisConnectorPath) may be
        // relative to the launcher's own folder, e.g. "..\Analyzer Stress\bin\HyperQAnalysis.exe" in
        // the shipped package, so a copied package works wherever it is unpacked. Resolved against
        // the exe folder, never the working directory, which depends on how the launcher was started.
        public static string ResolveAppPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path))
            {
                return path;
            }
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path));
        }

        // The configured FilePath values the user has been told about, so a default folder in use
        // is announced once per value and session rather than by every window that lists it.
        private static readonly HashSet<string> _dataFolderReminded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The data folder to work in, from the FilePath setting. A missing folder (another PC's
        /// D:\testData, a new installation) used to make every list throw
        /// DirectoryNotFoundException. Now it is created; when that fails (no such drive, no
        /// permission, an empty or invalid setting) the default folder is used instead - Data next
        /// to the launcher, else %ProgramData%\BSP\HyperQ\Data. Either way the user is told what
        /// happened and where to change the setting (设置 → 数据与报告); the setting itself is
        /// not changed.
        /// </summary>
        public static string DataFolder(string configured)
        {
            string folder = (configured ?? "").Trim();
            string failure;
            if (folder.Length == 0)
            {
                failure = "尚未设置数据文件路径。";
            }
            else
            {
                string fullPath = folder;
                try
                {
                    fullPath = ResolveAppPath(folder);
                    if (Directory.Exists(fullPath))
                    {
                        return fullPath;
                    }
                    Directory.CreateDirectory(fullPath);
                    _log.Warn("Data folder " + fullPath + " did not exist and was created");
                    RemindDataFolder(folder, "数据文件路径不存在，已自动创建：\n" + fullPath +
                        "\n\n如数据保存在其他位置，请在“设置 → 数据与报告”中修改数据文件路径。");
                    return fullPath;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is ArgumentException || ex is NotSupportedException)
                {
                    _log.Warn("Data folder " + fullPath + " does not exist and cannot be created", ex);
                    failure = "数据文件路径不存在，且无法创建：\n" + fullPath + "\n（" + ex.Message + "）";
                }
            }
            string defaultFolder = DefaultDataFolder();
            _log.Warn("Using the default data folder " + defaultFolder);
            RemindDataFolder(folder, failure + "\n\n本次使用默认数据文件夹：\n" + defaultFolder +
                "\n\n请在“设置 → 数据与报告”中设置正确的数据文件路径。");
            return defaultFolder;
        }

        /// <summary>
        /// Saves another data folder as the FilePath setting (the file list's 变更) and passes it
        /// on to the analyzers; returns the analyzer files that could not be written. Written
        /// through a fresh copy of the config, because Save refuses a copy older than the file.
        /// The copies this process keeps open get the value too, so it applies without a restart.
        /// </summary>
        internal List<string> SaveDataFolder(string folder)
        {
            Configuration fresh = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            SetFilePath(fresh, folder);
            fresh.Save();
            ConfigurationManager.RefreshSection("appSettings");
            SetFilePath(this.cfg, folder);
            Program.mainForm?.setDataFolder(folder);
            _log.Info("Data folder changed to " + folder + " from the file list by '" + Program.currentUser?.TelNum + "'");
            return AnalyzerDataFolders.Sync(fresh);
        }

        /// <summary>
        /// Deletes what an analysis generated beside this recording (the file list's 重分析): the
        /// _bsp, the _vis.xml, the placeholder .json and the side tools' wave and AI .json. Exact
        /// names only; the recording, its .ful and printed reports stay. hadWave / hadMi: whether
        /// the side tools' files were there. A file that cannot be deleted throws, the _bsp first,
        /// so that a test still open elsewhere leaves everything as it was.
        /// </summary>
        internal void DeleteAnalysisResults(string xmlFile, out bool hadWave, out bool hadMi)
        {
            string bspFile = getRestBspFileName(xmlFile);
            string baseName = Path.Combine(Path.GetDirectoryName(xmlFile), Path.GetFileNameWithoutExtension(xmlFile));
            hadWave = File.Exists(bspFile + ".json");
            hadMi = File.Exists(bspFile + "_mi.json");
            foreach (string file in Directory.GetFiles(Path.GetDirectoryName(xmlFile), Path.GetFileName(bspFile) + "*.tmp"))
            {
                File.Delete(file);
                _log.Info("Deleted " + file);
            }
            foreach (string file in new[] { bspFile, baseName + "_vis.xml", baseName + ".json", baseName + "_mi.json", bspFile + ".json", bspFile + "_mi.json" })
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                    _log.Info("Deleted " + file);
                }
            }
        }

        /// <summary>
        /// After a re-analysis, runs the side tools again for the files DeleteAnalysisResults
        /// removed, in the background as they can take a while. Names as in the batch analysis.
        /// </summary>
        internal void RegenerateSideResults(string xmlFile, bool wave, bool mi)
        {
            string bspFile = getRestBspFileName(xmlFile);
            string waveTool = StressWaveExeFile;
            string miTool = MiAnnExeFile;
            wave = wave && File.Exists(waveTool);
            mi = mi && File.Exists(miTool);
            if (!File.Exists(bspFile) || (!wave && !mi))
            {
                return;
            }
            Thread thread = new Thread(() =>
            {
                try
                {
                    if (wave)
                    {
                        startAcdAnalysis(waveTool, bspFile, bspFile + ".json");
                    }
                    if (mi)
                    {
                        startAcdAnalysis(miTool, bspFile, bspFile + "_mi.json");
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Side tools for " + bspFile + " failed", ex);
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private static void SetFilePath(Configuration configuration, string folder)
        {
            if (configuration.AppSettings.Settings["FilePath"] == null)
            {
                configuration.AppSettings.Settings.Add("FilePath", folder);
            }
            else
            {
                configuration.AppSettings.Settings["FilePath"].Value = folder;
            }
        }

        private static void RemindDataFolder(string configured, string message)
        {
            lock (_dataFolderReminded)
            {
                if (!_dataFolderReminded.Add(configured))
                {
                    return;
                }
            }
            MessageBox.Show(message, "数据文件路径", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Data next to the launcher, else %ProgramData%\BSP\HyperQ\Data (created when needed).
        private static string DefaultDataFolder()
        {
            string[] candidates =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BSP", "HyperQ", "Data")
            };
            foreach (string candidate in candidates)
            {
                try
                {
                    Directory.CreateDirectory(candidate);
                    return candidate;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    _log.Warn("Cannot use " + candidate + " as the default data folder", ex);
                }
            }
            return Path.GetTempPath();
        }

        // Every helper program (analyzers, side tools, HIS connector) is started through here, so
        // the log shows what ran with which arguments; with wait, also its exit code and run time.
        // A program that cannot be started - a wrong path in 设置, a missing side tool, a declined
        // administrator prompt - is reported to the user (RemindStartFailure) and logged, and false
        // is returned; it no longer throws, so a wrong setting cannot crash the launcher.
        internal static bool StartProcess(Process pro, bool wait)
        {
            string fileName = pro.StartInfo.FileName;
            _log.Info("Starting " + fileName + " " + pro.StartInfo.Arguments + " (working dir " + pro.StartInfo.WorkingDirectory + ")");
            if (!CheckProgramFile(fileName))
            {
                return false;
            }
            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                pro.Start();
            }
            catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException || ex is IOException)
            {
                _log.Error("Failed to start " + fileName, ex);
                Win32Exception win32 = ex as Win32Exception;
                if (win32 != null && win32.NativeErrorCode == ERROR_CANCELLED)
                {
                    RemindStartFailure(fileName, "程序未启动：管理员权限请求已被取消。\n\n" + fileName);
                }
                else
                {
                    RemindStartFailure(fileName, "无法启动程序：\n" + fileName + "\n\n原因：" + ex.Message + StartFailureAdvice);
                }
                return false;
            }
            if (wait)
            {
                pro.WaitForExit();
                _log.Info(Path.GetFileName(fileName) + " finished in " + stopwatch.Elapsed.TotalSeconds.ToString("0.0") + " s, " + ExitCodeText(pro));
            }
            return true;
        }

        // ERROR_CANCELLED: the user answered No to the administrator ("runas") prompt.
        private const int ERROR_CANCELLED = 1223;

        private const string StartFailureAdvice = "\n\n请在“设置”中检查该程序的路径（程序路径、数据与报告）。";

        /// <summary>
        /// Whether a program path can be started: set, and - for a full path - an existing file.
        /// Otherwise the user is reminded and false is returned. A bare name such as cmd.exe is
        /// left to Windows' search path.
        /// </summary>
        internal static bool CheckProgramFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                _log.Error("Cannot start a program: no path is set");
                RemindStartFailure("", "无法启动程序：尚未设置程序路径。" + StartFailureAdvice);
                return false;
            }
            try
            {
                if (Path.IsPathRooted(fileName) && !File.Exists(fileName))
                {
                    _log.Error("Cannot start " + fileName + ": the file does not exist");
                    RemindStartFailure(fileName, "无法启动程序，找不到文件：\n" + fileName + StartFailureAdvice);
                    return false;
                }
            }
            catch (ArgumentException ex)
            {
                _log.Error("Cannot start '" + fileName + "': not a valid path", ex);
                RemindStartFailure(fileName, "无法启动程序，路径无效：\n" + fileName + StartFailureAdvice);
                return false;
            }
            return true;
        }

        // The folder of a program path for its working directory, or "" for an empty or invalid
        // path (Path.GetDirectoryName throws on those), so the start itself reports the problem.
        internal static string WorkingFolderOf(string programPath)
        {
            try
            {
                return string.IsNullOrWhiteSpace(programPath) ? "" : (Path.GetDirectoryName(programPath) ?? "");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is PathTooLongException)
            {
                return "";
            }
        }

        // When each program path was last reported, so a batch that starts the same missing tool
        // for every file shows the reminder once a minute rather than once per file.
        private static readonly Dictionary<string, DateTime> _startFailureReminded = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        private static void RemindStartFailure(string fileName, string message)
        {
            lock (_startFailureReminded)
            {
                DateTime last;
                if (_startFailureReminded.TryGetValue(fileName ?? "", out last) && DateTime.Now - last < TimeSpan.FromMinutes(1))
                {
                    return;
                }
                _startFailureReminded[fileName ?? ""] = DateTime.Now;
            }
            MessageBox.Show(message, "程序启动失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void WaitAndLog(Process pro)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            pro.WaitForExit();
            _log.Info(Path.GetFileName(pro.StartInfo.FileName) + " finished after " + stopwatch.Elapsed.TotalSeconds.ToString("0.0") + " s of waiting, " + ExitCodeText(pro));
        }

        // An elevated ("runas") child may not let its exit code be read.
        private static string ExitCodeText(Process pro)
        {
            try
            {
                return "exit code " + pro.ExitCode;
            }
            catch (Exception)
            {
                return "exit code unavailable";
            }
        }

        // True for an Edan header with <exerciseTime value="0 ...">. It sits at the top of the file.
        private static bool HasNoExercisePhase(string file)
        {
            try
            {
                var buffer = new byte[16 * 1024];
                int read;
                using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    read = stream.Read(buffer, 0, buffer.Length);
                }
                var match = System.Text.RegularExpressions.Regex.Match(Encoding.UTF8.GetString(buffer, 0, read),
                    @"<exerciseTime\s+value=""\s*(\d+(?:\.\d+)?)\s");
                return match.Success && decimal.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) == 0;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public ECG_TYPE GetFileType(string latestFile)
        {
            FileInfo fileInfo = new FileInfo(latestFile);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("The file doesn't exist. Please check it.");
                return ECG_TYPE.ALL;
            }

            bool hasFulFile = SearchForFulFiles(latestFile);
            if (hasFulFile)
            {
                bool hasExeciseString = CheckForStringInXmlFile(latestFile, "<rectype>EXERCISE_ECG</rectype>");
                if (hasExeciseString)
                {
                    return ECG_TYPE.STRESS;
                }
                else
                {
                    return ECG_TYPE.REST;
                }
            }

            // A recording that says it has no exercise phase is a rest recording at any size, such
            // as a long exercise part cut out by StressExamSplitter.
            if (HasNoExercisePhase(latestFile))
            {
                return ECG_TYPE.REST;
            }

            if (fileInfo.Length > THRESHOLD_OF_EXE_ECG_FILE_SIZE)
            {
                return ECG_TYPE.STRESS;
            }

            if (fileInfo.Length < THRESHOLD_OF_EXE_ECG_FILE_SIZE && fileInfo.Length > THRESHOLD_OF_REST_ECG_FILE_SIZE)
            {
                return ECG_TYPE.REST;
            }

            if(fileInfo.Length < THRESHOLD_OF_REST_ECG_FILE_SIZE && fileInfo.Name.ToLower().EndsWith("_rest.xml"))
            {
                return ECG_TYPE.REST;
            }

            return ECG_TYPE.ALL;
        }

        public bool isSchiller(string inputXmlFilePath)
        {
            bool hasFulFile = SearchForFulFiles(inputXmlFilePath);
            if(hasFulFile)
            {
                bool isSchiller = CheckForStringInXmlFile(inputXmlFilePath, "<com.xiriuz.sema.xml.schillerEDI.SchillerEDI>");
                return isSchiller;
            }
            return false;
        }

        private bool SearchForFulFiles(string inputXmlFilePath)
        {
            string directoryPath = Path.GetDirectoryName(inputXmlFilePath);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputXmlFilePath);

            string[] fulFiles = Directory.GetFiles(directoryPath, $"{fileNameWithoutExtension}.ful");

            if (fulFiles.Length > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private string GetFulFile(string inputXmlFilePath)
        {
            string directoryPath = Path.GetDirectoryName(inputXmlFilePath);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputXmlFilePath);

            string[] fulFiles = Directory.GetFiles(directoryPath, $"{fileNameWithoutExtension}.ful");

            if (fulFiles.Length > 0)
            {
                return fulFiles[0];
            }
            else
            {
                return "";
            }
        }

        private bool CheckForStringInXmlFile(string filePath, string searchString)
        {
            bool containsString = false;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(filePath);

                string xmlContent = xmlDoc.InnerXml;

                if (xmlContent.Contains(searchString))
                {
                    containsString = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while reading the XML file: " + ex.Message);
            }

            return containsString;
        }

        public string getMachineCode()
        {
            var hardwareIdGenerator = new UniqueHardwareId();
            return hardwareIdGenerator.CalculateHardwareId(SHA256.Create());
        }

        public string getLatestEcgFile(ECG_TYPE type)
        {
            string filePath = Util.DataFolder(this.cfg.AppSettings.Settings["FilePath"].Value);
            string latestFile = searchLatestFile(filePath, type).ToLower();
            if (latestFile.Length == 0)
            {
                MessageBox.Show("没有在指定的文件夹下找到心电文件，请联系系统管理员。");
                return "";
            }
            return latestFile;
        }

        public void RepositoryClone()
        {
            Repository.Clone("https://e.coding.net/serverless-100010408279/bsplicense/bspLicense.git", @"./Resources");
        }

        private string searchLatestFile(string path, ECG_TYPE type)
        {
            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length != 0;

            if (!hasFile || !info.Exists)
            {
                return "";
            }

            List<FileInfo> files = null;
            if (type == ECG_TYPE.STRESS)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else if (type == ECG_TYPE.REST)
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE && x.Length <= Util.THRESHOLD_OF_EXE_ECG_FILE_SIZE)
                    .ToList();
            }
            else
            {
                files = info.GetFiles()
                    .Where(x => (x.Extension.ToLower().Contains("xml")) && x.Length > Util.THRESHOLD_OF_REST_ECG_FILE_SIZE)
                    .ToList();
            }
            if (files == null || files.Count == 0)
            {
                return "";
            }
            FileInfo newestFile = files.OrderBy(n => n.LastWriteTime).Last();
            return newestFile.FullName;
        }

        public string getHyperQExePath(ECG_TYPE type)
        {
            bool newUI = this.cfg.AppSettings.Settings["NewUI"].Value == "true";
            if (newUI)
            {
                // get current module path
                string path = Assembly.GetExecutingAssembly().Location;
                string dir = Path.GetDirectoryName(path);
                string exeName = type == ECG_TYPE.REST ? RestCalcEngine : StressCalcEngine;
                string hyperQExePath = Path.Combine(dir, exeName);
                return hyperQExePath;
            }
            else
            {
                string settingName = type == ECG_TYPE.REST ? "HyperQRestPath" : "HyperQPath";
                string path = ResolveAppPath(this.cfg.AppSettings.Settings[settingName]?.Value);
                if (string.IsNullOrWhiteSpace(path))
                {
                    MessageBox.Show("请先设置HyperQ.exe的路径");
                    return "";
                }
                return path;
            }
        }

        public Thread createRestAnalysisThread(string targetFile = null, bool toPrint = false, bool quiet = false)
        {
            string hyperqRestExePath = getHyperQExePath(ECG_TYPE.REST);
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.REST);
            }

            thread = new Thread(() => Util.Instance.openRest(targetFile, toPrint, quiet));
            return thread;
        }

        private bool isNewUI()
        {
            try
            {
                return this.cfg.AppSettings.Settings["NewUI"].Value == "true";
            }
            catch (Exception e )
            {
                return false;
            }
        }
        
        public void openRest(string targetFile, bool forPrint = false, bool quiet = false)
        {
            if (this.isNewUI())
            {
                // 新界面自带进度和结果窗口，引擎不带 -h/-p 启动。
                startRestEngine(targetFile, false, false);
            }
            else
            {
                startRestEngine(targetFile, forPrint, quiet);
            }
        }

        public void OpenRestEcg(string targetFile)
        {
            // get target file type 
            ECG_TYPE type = GetFileType(targetFile);
            if (type == ECG_TYPE.STRESS)
            {
                MessageBox.Show("The file is a stress ECG file. Please select a rest ECG file.");
                return;
            }

            // get current exe file path
            string exePath = Assembly.GetExecutingAssembly().Location;

            // 心电图查看器 ECGViewer.exe (built from ..\ECGViewer) replaces the third-party ecgview1.exe
            // (2026-10-31). It needs no administrator rights, and a hidden start would hide its window.
            string ecgExeFilePath = Path.Combine(Path.GetDirectoryName(exePath), @"ECGViewer.exe");

            Process pro = new Process();
            string workpath = Util.WorkingFolderOf(exePath);

            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.ErrorDialog = false;

            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = ecgExeFilePath;

            string arguments = string.Format("--xmlfile \"{0}\"", targetFile);
            pro.StartInfo.Arguments = arguments;
            StartProcess(pro, false);
        }

        public string ChangeInputFilenameSuffix(string inputfileName, string newSuffix)
        {
            string suffix = getFileNameSuffix(inputfileName).ToLower();
            if (suffix == "")
            {
                return inputfileName + newSuffix;
            }
            string outputFileName = inputfileName.ToLower().Replace(suffix, newSuffix);
            return outputFileName;
        }

        private string getFileNameSuffix(string inputfileName)
        {
            var indexOfDot = inputfileName.LastIndexOf('.');
            if (indexOfDot == -1)
            {
                return "";
            }

            string suffix = inputfileName.Substring(inputfileName.LastIndexOf("."));
            return suffix;
        }

        // 静息分析引擎把结果写在输入文件旁边，文件名为 <名称>_bsp。
        public string getRestBspFileName(string xmlFile)
        {
            return Path.Combine(Path.GetDirectoryName(xmlFile),
                Path.GetFileNameWithoutExtension(xmlFile) + "_bsp");
        }

        private void startRestEngine(string targetFile, bool forPrint, bool quiet)
        {
            string hyperqRestExePath = getHyperQExePath(ECG_TYPE.REST);
            if (hyperqRestExePath.Length == 0)
            {
                return;
            }

            Process pro = new Process();
            string workpath = Util.WorkingFolderOf(hyperqRestExePath);

            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.CreateNoWindow = true;
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = hyperqRestExePath;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = buildRestEngineArguments(targetFile, forPrint, quiet);

            StartProcess(pro, true);
        }

        // 新版 HyperQAnalysisRest 直接读取原始 XML：Edan (FDA-XML) 文件本身同时
        // 包含病人信息和波形数据，席勒文件则需要在命令行上给出同名的 .ful 数据文件。
        // 因此这里直接把原始文件交给引擎，不再先转换文件。
        // 开头的 "cn" 是引擎命令行的占位参数：Program.Main 只在参数多于一个时才解析
        // 文件名，并且只在第二个参数之后查找 -h/-p。
        private string buildRestEngineArguments(string targetFile, bool forPrint, bool quiet)
        {
            StringBuilder arguments = new StringBuilder("cn");
            arguments.Append(" \"").Append(targetFile).Append("\"");

            string fulFile = GetFulFile(targetFile);
            if (fulFile.Length > 0)
            {
                arguments.Append(" \"").Append(fulFile).Append("\"");
            }

            if (forPrint)
            {
                arguments.Append(" -h -p");
            }
            else if (quiet)
            {
                arguments.Append(" -h");
            }

            return arguments.ToString();
        }

        public void KillProcess(string exeName)
        {
            Process[] arr = Process.GetProcessesByName(exeName);
            if (arr.Length > 0)
            {
                _log.Warn("Closing " + arr.Length + " running " + exeName + " process(es)");
            }
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                arr[i].Kill();
            }
        }

        public string getExeFileName()
        {
            string exeFile = this.cfg.AppSettings.Settings["EdanPath"].Value;
            if (exeFile == null || exeFile.Length == 0)
            {
                return "edan";
            }
            if (exeFile.Contains(Util.BoyingExeFileName))
            {
                return "bio";
            }
            if (exeFile.Contains(Util.EdanExeFileName))
            {
                return "edan";
            }
            return "OTHER";
        }

        public Thread createStressAnalysisThread(string targetFile = null, bool toPrint = false )
        {
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.STRESS);
            }
            thread = new Thread(() => Util.Instance.openStress(targetFile, toPrint,hide:true));
            return thread;
        }

        public Thread createStressAnalysisThreadWithStressUI(string targetFile = null, bool toPrint = false)
        {
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.STRESS);
            }
            thread = new Thread(() => Util.Instance.openStress(targetFile, toPrint, hide: false));
            return thread;
        }

        public Thread createRestAnalysisThread(string targetFile)
        {
            Thread thread = null;
            if (targetFile == null)
            {
                targetFile = getLatestEcgFile(ECG_TYPE.REST);
            }
            thread = new Thread(() => Util.Instance.openRest(targetFile));
            return thread;
        }

        public void WaitForFileReadyWithTimeLimitation(string filePath, int timeLimitation)
        {
            int time = 0;
            while (time < timeLimitation * 10)
            {
                if (File.Exists(filePath) && !IsFileLocked(filePath))
                {
                    break;
                }
                Application.DoEvents();
                Thread.Sleep(100);
                time++;
            }
        }

        public bool IsFileExists(string pathName)
        {
            return File.Exists(pathName);
        }
        
        public bool IsFileLocked(string pathName)
        {
            try
            {
                if (!File.Exists(pathName))
                {
                    return false;
                }

                using (var fs = new FileStream(pathName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    fs.Close();
                }
            }
            catch
            {
                return true;
            }
            return false;
        }
        public string SetToString(HashSet<LeadName> leadNames)
        {
            string result = "";
            foreach (LeadName leadName in leadNames)
            {
                result += leadName.ToString() + ",";
            }
            result = result.TrimEnd(',');
            return result;
        }
        public string ConvertImageToBase64(string imagePath)
        {
            Image image = Image.FromFile(imagePath);
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] imageBytes = ms.ToArray();
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }

        private bool isFileLocked(string fileName)
        {
            FileStream stream = null;
            try
            {
                stream = File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return true;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return false;
        }

        private void waitWhenFileisLocked(string fileName, int timeLimitation = 60)
        {
            int time = 0;
            while (time < timeLimitation * 10 )
            {
                if (!isFileLocked(fileName))
                {
                    return ;
                }
                Application.DoEvents();
                Thread.Sleep(100);
                time++;
            }
            throw new Exception("File is locked");
        }


        public string getTargetFileNameIfExists(string sourceFile, string suffix)
        {
            // waitWhenFileisLocked(sourceFile);
            string md5 = FileExtractor.GetMD5HashFromFile(sourceFile);

            FileInfo sourceFileInfo = new FileInfo(sourceFile);
            string path = sourceFileInfo.DirectoryName + "/" + md5 + "/";
            if (!Directory.Exists(path))
            {
                return "";
            }

            string destinationFileName = path + sourceFileInfo.Name.Replace(".", suffix + ".");
            FileInfo destinationFileNameFileInfo = new FileInfo(destinationFileName);
            if (destinationFileNameFileInfo.Exists)
            {
                return destinationFileName;
            }
            else
            {
                return "";
            }
        }
        static object locker = new object();
        public void openStressByDll(string targetFile)
        {
            lock(locker)
            {
                string bspFile;
                bool ok;
                _log.Info("In-process stress analysis of " + targetFile);
                TestManager.GetInstance().PrepareMetaData(targetFile);
                if(isSchiller(targetFile))
                {
                    ok = TestManager.GetInstance().Run(targetFile, GetFulFile(targetFile), null, 100, out bspFile);
                }else
                {
                    ok = TestManager.GetInstance().Run(targetFile, targetFile, null, 100, out bspFile);
                }
                if (ok)
                {
                    _log.Info("In-process stress analysis finished: " + bspFile);
                }
                else
                {
                    _log.Warn("In-process stress analysis of " + targetFile + " produced no result");
                }
            }
        }

        public void openStress(string targetFile, bool forPrint, bool hide)
        {
            string hyperQStressExePath = ResolveAppPath(this.cfg.AppSettings.Settings["HyperQPath"].Value);
            bool isEdan = getExeFileName().Contains("edan");
            Process pro = new Process();//打开程序B
            string workpath = Util.WorkingFolderOf(hyperQStressExePath);

            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressExePath; //启动的程序路径
            //pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            string arguments = " ";
            if (forPrint)
            {
                arguments += " -p ";
            } 
            if (hide)
            {
                arguments += " -h ";
            }

            pro.StartInfo.Arguments = (isEdan ? " -edan " : " -bio ") + arguments + "\"" + targetFile + "\"";
            // KillProcess("HyperQAnalysis");
            
            StartProcess(pro, true);
        }

        public void openStressOfSchiller(string targetFile, bool forPrint = false)
        {
            string hyperQStressExePath = ResolveAppPath(this.cfg.AppSettings.Settings["HyperQPath"].Value);

            Process pro = new Process();//打开程序B
            string workpath = Util.WorkingFolderOf(hyperQStressExePath);

            pro.StartInfo.UseShellExecute = true; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = hyperQStressExePath; //启动的程序路径
            //pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            
            pro.StartInfo.Arguments =  "\"" + targetFile + "\"" + "\"" + GetFulFile(targetFile) + "\"";
            if (!forPrint)
            {
                KillProcess("HyperQAnalysis");
            }
            if (StartProcess(pro, false) && forPrint)
            {
                WaitAndLog(pro);
            }
        }

        public void openStressByEngine(string targetFile)
        {
            string hyperqStressExePath = getHyperQExePath(ECG_TYPE.STRESS);
            // Started through cmd.exe, so a wrong path would only fail silently in the console.
            if (!CheckProgramFile(hyperqStressExePath))
            {
                return;
            }
            Process pro = new Process();
            string workpath = Util.WorkingFolderOf(hyperqStressExePath);

            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.CreateNoWindow = false;
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = "cmd.exe";
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = " /c " + hyperqStressExePath + " -x \"" + targetFile + "\"";
            StartProcess(pro, true);
            // pro.Close();
        }

        //public Thread StartAcdThread( string bspFilname, string jsonFileName)
        //{
        //    if(File.Exists(StressWaveExeFile) == false)
        //    {
        //        // MessageBox.Show("请将acd.exe放到可执行文件目录下");
        //        return null;
        //    }

        //    Thread thread = new Thread(() => startAcdAnalysis(StressWaveExeFile, bspFilname, jsonFileName));
        //    thread.Start();
        //    return thread;
        //}

        //public Thread StartRestWaveRecgThread(string bspFilname, out string jsonFileName)
        //{
        //    // remove path from bspFilename
        //    string bspFilenameTemp = Path.GetFileName(bspFilname);
        //    string waveTypeJsonFileName = Path.GetDirectoryName(bspFilname) + "\\" + "rest_wave_result-" + Path.GetFileNameWithoutExtension(bspFilenameTemp) + ".json";
        //    jsonFileName = waveTypeJsonFileName;
        //    //test if the json file exists
        //    if (File.Exists(waveTypeJsonFileName))
        //    {
        //        return null;
        //    }

        //    if (File.Exists(RestDataWaveRecog) == false)
        //    {
        //        MessageBox.Show("请将rest_data_wave_recog.exe放到可执行文件目录下");
        //        return null;
        //    }

        //    Thread thread = new Thread(() => startRestWaveRecgAnalysis(RestDataWaveRecog, bspFilname));
        //    thread.Start();
        //    return thread;
        //}

        private void startRestWaveRecgAnalysis(string restWaveAnalysisPath, string inputfile)
        {
            Process pro = new Process();//打开程序B
            string workpath = Util.WorkingFolderOf(restWaveAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = restWaveAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = string.Format(" --bspfile \"{0}\"", inputfile);
            StartProcess(pro, true);
        }

        private void startAcdAnalysis(string acdAnalysisPath, string inputfile, string output)
        {
            Process pro = new Process();//打开程序B
            string workpath = Util.WorkingFolderOf(acdAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = acdAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile, output);
            StartProcess(pro, true);
        }
        
        private string createExeArguments(string input, string output)
        {
            return string.Format(" -i \"{0}\" -o \"{1}\"", input, output);
        }

        // The analyzer writes a _bsp more than once after it first appears, swapping in a new file
        // each time, and during a swap Windows refuses to open it. So: FileShare.Delete, which leaves
        // the swap free to go ahead, and a few tries. Not FileShare.Write: Rest writes its _bsp in
        // place, and that would read half a file instead of waiting for it.
        private const int BspReadAttempts = 40;
        private const int BspReadRetryMilliseconds = 250;

        private static string ReadBspText(string fileName)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    using (var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                    using (var reader = new StreamReader(stream))
                    {
                        return reader.ReadToEnd();
                    }
                }
                catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) && attempt < BspReadAttempts)
                {
                    Thread.Sleep(BspReadRetryMilliseconds);
                }
            }
        }

        public ExportExcelItemRest parseRestBspfile(string fullName, out BspUniform1.bspFileFormat.HyperQTest hyperQRestTest)
        {
            ExportExcelItemRest exportExcelItemRest = new ExportExcelItemRest();
            string contents = ReadBspText(fullName);
            contents = contents.Replace("NaN", "0");
            hyperQRestTest = DeSerializer<BspUniform1.bspFileFormat.HyperQTest>(contents);
            exportExcelItemRest.Name = hyperQRestTest.PatientInfos.PatientInfo.FirstName.val;
            exportExcelItemRest.StartTime = hyperQRestTest.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
            exportExcelItemRest.Gender = hyperQRestTest.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
            DateTime dt = DateTime.Parse(hyperQRestTest.PatientInfos.PatientInfo.BirthDate.val);
            string age = PublicClass.CalculationDate.calculationDate(dt, DateTime.Now);
            exportExcelItemRest.Age = age;
            exportExcelItemRest.Height = hyperQRestTest.PatientInfos.PatientInfo.Height.val.ToString();
            exportExcelItemRest.Weight = hyperQRestTest.PatientInfos.PatientInfo.Weight.val.ToString();
            exportExcelItemRest.TestDuration = hyperQRestTest.getDuration();
            exportExcelItemRest.MaxPower = hyperQRestTest.getMaxPower();
            exportExcelItemRest.QrsDuration = hyperQRestTest.getQrsDuration();
            exportExcelItemRest.NumberOfPositives = hyperQRestTest.getNumberOfPositives().ToString();
            exportExcelItemRest.PositiveLeads = hyperQRestTest.getPostiveLeadsName();
            exportExcelItemRest.NumberOfBorderLine = hyperQRestTest.getNumberOfBorderLine().ToString();
            exportExcelItemRest.BorderLineLeads = hyperQRestTest.getBorderLineLeads();
            exportExcelItemRest.NoiseLeads = hyperQRestTest.getNoiseLeads();
            exportExcelItemRest.HyperQConclusions = hyperQRestTest.getHyperQConclusions();
            
            exportExcelItemRest.AverageOfAllLeadsMaxVoltage = hyperQRestTest.getAverageOfAllLeadsMaxVoltage();
            exportExcelItemRest.SumOfAllLeadMax = hyperQRestTest.getAccumulationOfAllLeadMax();
            exportExcelItemRest.MaximumVoltageDifference = hyperQRestTest.getMaximumVoltageDifference();

            exportExcelItemRest.AverageHeartRate = GetHeartRateFromHL7aEcg(fullName);
            exportExcelItemRest.SavedLimbLeadNum = hyperQRestTest.getSavedLimbLeadNum();
            exportExcelItemRest.SavedChestLeadNum = hyperQRestTest.getSavedChestLeadNum();
            exportExcelItemRest.LowestPeakVoltage = hyperQRestTest.getLowestPeakVoltage(); 
            exportExcelItemRest.AverageLimbLeadPeakVoltage = hyperQRestTest.getAverageLimbLeadPeakVoltage();
            exportExcelItemRest.AverageChestPeakVoltage = hyperQRestTest.getAverageChestPeakVoltage();
            exportExcelItemRest.RatioOfLimbPeakVsChestPeak = hyperQRestTest.getRatioOfLimbPeakVsChestPeak();



            exportExcelItemRest.IHfmi = hyperQRestTest.getHfmi(LeadName.I);
            exportExcelItemRest.IWaveform = hyperQRestTest.getWaveform(LeadName.I);
            exportExcelItemRest.IVoltage = hyperQRestTest.getVoltage(LeadName.I);
            exportExcelItemRest.IFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.I);
            exportExcelItemRest.IFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.I);
            exportExcelItemRest.IFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.I);
            exportExcelItemRest.IFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.I);
            exportExcelItemRest.ISecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.I);
            exportExcelItemRest.ISecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.I);
            exportExcelItemRest.ISecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.I);
            exportExcelItemRest.ISecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.I);
            exportExcelItemRest.IThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.I);
            exportExcelItemRest.IThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.I);

            exportExcelItemRest.IiHfmi = hyperQRestTest.getHfmi(LeadName.II);
            exportExcelItemRest.IiWaveform = hyperQRestTest.getWaveform(LeadName.II);
            exportExcelItemRest.IiVoltage = hyperQRestTest.getVoltage(LeadName.II);
            exportExcelItemRest.IiFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.II);
            exportExcelItemRest.IiFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.II);
            exportExcelItemRest.IiFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.II);
            exportExcelItemRest.IiFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.II);
            exportExcelItemRest.IiSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.II);
            exportExcelItemRest.IiSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.II);
            exportExcelItemRest.IiSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.II);
            exportExcelItemRest.IiSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.II);
            exportExcelItemRest.IiThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.II);
            exportExcelItemRest.IiThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.II);

            exportExcelItemRest.IiiHfmi = hyperQRestTest.getHfmi(LeadName.III);
            exportExcelItemRest.IiiWaveform = hyperQRestTest.getWaveform(LeadName.III);
            exportExcelItemRest.IiiVoltage = hyperQRestTest.getVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.III);
            exportExcelItemRest.IiiFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.III);
            exportExcelItemRest.IiiFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.III);
            exportExcelItemRest.IiiSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.III);
            exportExcelItemRest.IiiSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.III);
            exportExcelItemRest.IiiSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.III);
            exportExcelItemRest.IiiSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.III);
            exportExcelItemRest.IiiThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.III);
            exportExcelItemRest.IiiThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.III);

            exportExcelItemRest.AvrHfmi = hyperQRestTest.getHfmi(LeadName.aVR);
            exportExcelItemRest.AvrWaveform = hyperQRestTest.getWaveform(LeadName.aVR);
            exportExcelItemRest.AvrVoltage = hyperQRestTest.getVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVR);
            exportExcelItemRest.AvrFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVR);
            exportExcelItemRest.AvrSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVR);
            exportExcelItemRest.AvrSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVR);
            exportExcelItemRest.AvrThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVR);
            exportExcelItemRest.AvrThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVR);

            exportExcelItemRest.AvlHfmi = hyperQRestTest.getHfmi(LeadName.aVL);
            exportExcelItemRest.AvlWaveform = hyperQRestTest.getWaveform(LeadName.aVL);
            exportExcelItemRest.AvlVoltage = hyperQRestTest.getVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVL);
            exportExcelItemRest.AvlFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVL);
            exportExcelItemRest.AvlSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVL);
            exportExcelItemRest.AvlSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVL);
            exportExcelItemRest.AvlThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVL);
            exportExcelItemRest.AvlThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVL);

            exportExcelItemRest.AvfHfmi = hyperQRestTest.getHfmi(LeadName.aVF);
            exportExcelItemRest.AvfWaveform = hyperQRestTest.getWaveform(LeadName.aVF);
            exportExcelItemRest.AvfVoltage = hyperQRestTest.getVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfFirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.aVF);
            exportExcelItemRest.AvfFirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfSecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.aVF);
            exportExcelItemRest.AvfSecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfSecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.aVF);
            exportExcelItemRest.AvfSecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.aVF);
            exportExcelItemRest.AvfThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.aVF);
            exportExcelItemRest.AvfThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.aVF);

            exportExcelItemRest.V1Hfmi = hyperQRestTest.getHfmi(LeadName.V1);
            exportExcelItemRest.V1Waveform = hyperQRestTest.getWaveform(LeadName.V1);
            exportExcelItemRest.V1Voltage = hyperQRestTest.getVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V1);
            exportExcelItemRest.V1FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V1);
            exportExcelItemRest.V1FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V1);
            exportExcelItemRest.V1SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V1);
            exportExcelItemRest.V1SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V1);
            exportExcelItemRest.V1SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V1);
            exportExcelItemRest.V1SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V1);
            exportExcelItemRest.V1ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V1);
            exportExcelItemRest.V1ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V1);

            exportExcelItemRest.V2Hfmi = hyperQRestTest.getHfmi(LeadName.V2);
            exportExcelItemRest.V2Waveform = hyperQRestTest.getWaveform(LeadName.V2);
            exportExcelItemRest.V2Voltage = hyperQRestTest.getVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V2);
            exportExcelItemRest.V2FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V2);
            exportExcelItemRest.V2FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V2);
            exportExcelItemRest.V2SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V2);
            exportExcelItemRest.V2SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V2);
            exportExcelItemRest.V2SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V2);
            exportExcelItemRest.V2SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V2);
            exportExcelItemRest.V2ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V2);
            exportExcelItemRest.V2ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V2);

            exportExcelItemRest.V3Hfmi = hyperQRestTest.getHfmi(LeadName.V3);
            exportExcelItemRest.V3Waveform = hyperQRestTest.getWaveform(LeadName.V3);
            exportExcelItemRest.V3Voltage = hyperQRestTest.getVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V3);
            exportExcelItemRest.V3FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V3);
            exportExcelItemRest.V3FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V3);
            exportExcelItemRest.V3SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V3);
            exportExcelItemRest.V3SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V3);
            exportExcelItemRest.V3SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V3);
            exportExcelItemRest.V3SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V3);
            exportExcelItemRest.V3ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V3);
            exportExcelItemRest.V3ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V3);

            exportExcelItemRest.V4Hfmi = hyperQRestTest.getHfmi(LeadName.V4);
            exportExcelItemRest.V4Waveform = hyperQRestTest.getWaveform(LeadName.V4);
            exportExcelItemRest.V4Voltage = hyperQRestTest.getVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V4);
            exportExcelItemRest.V4FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V4);
            exportExcelItemRest.V4FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V4);
            exportExcelItemRest.V4SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V4);
            exportExcelItemRest.V4SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V4);
            exportExcelItemRest.V4SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V4);
            exportExcelItemRest.V4SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V4);
            exportExcelItemRest.V4ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V4);
            exportExcelItemRest.V4ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V4);

            exportExcelItemRest.V5Hfmi = hyperQRestTest.getHfmi(LeadName.V5);
            exportExcelItemRest.V5Waveform = hyperQRestTest.getWaveform(LeadName.V5);
            exportExcelItemRest.V5Voltage = hyperQRestTest.getVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V5);
            exportExcelItemRest.V5FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V5);
            exportExcelItemRest.V5FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V5);
            exportExcelItemRest.V5SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V5);
            exportExcelItemRest.V5SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V5);
            exportExcelItemRest.V5SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V5);
            exportExcelItemRest.V5SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V5);
            exportExcelItemRest.V5ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V5);
            exportExcelItemRest.V5ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V5);

            exportExcelItemRest.V6Hfmi = hyperQRestTest.getHfmi(LeadName.V6);
            exportExcelItemRest.V6Waveform = hyperQRestTest.getWaveform(LeadName.V6);
            exportExcelItemRest.V6Voltage = hyperQRestTest.getVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstPeakVoltage = hyperQRestTest.getFirstPeakVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstPeakVoltageTime = hyperQRestTest.getFirstPeakVoltageTime(LeadName.V6);
            exportExcelItemRest.V6FirstValleyVoltage = hyperQRestTest.getFirstValleyVoltage(LeadName.V6);
            exportExcelItemRest.V6FirstValleyVoltageTime = hyperQRestTest.getFirstValleyVoltageTime(LeadName.V6);
            exportExcelItemRest.V6SecondPeakVoltage = hyperQRestTest.getSecondPeakVoltag(LeadName.V6);
            exportExcelItemRest.V6SecondPeakVoltageTime = hyperQRestTest.getSecondPeakVoltageTime(LeadName.V6);
            exportExcelItemRest.V6SecondValleyVoltage = hyperQRestTest.getSecondValleyVoltage(LeadName.V6);
            exportExcelItemRest.V6SecondValleyVoltageTime = hyperQRestTest.getSecondValleyVoltageTime(LeadName.V6);
            exportExcelItemRest.V6ThirdPeakVoltage = hyperQRestTest.getThirdPeakVoltage(LeadName.V6);
            exportExcelItemRest.V6ThirdPeakVoltageTime = hyperQRestTest.getThirdPeakVoltageTime(LeadName.V6);

            exportExcelItemRest.IAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.I);
            exportExcelItemRest.IiAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.II);
            exportExcelItemRest.IiiAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.III);
            exportExcelItemRest.AvrAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.aVR);
            exportExcelItemRest.AvlAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.aVL);
            exportExcelItemRest.AvfAverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.aVF);
            exportExcelItemRest.V1AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V1);
            exportExcelItemRest.V2AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V2);
            exportExcelItemRest.V3AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V3);
            exportExcelItemRest.V4AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V4);
            exportExcelItemRest.V5AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V5);
            exportExcelItemRest.V6AverageVoltage = hyperQRestTest.getEnvolopeAverange(LeadName.V6);

            exportExcelItemRest.IShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.I);
            exportExcelItemRest.IiShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.II);
            exportExcelItemRest.IiiShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.III);
            exportExcelItemRest.AvrShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.aVR);
            exportExcelItemRest.AvlShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.aVL);
            exportExcelItemRest.AvfShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.aVF);
            exportExcelItemRest.V1ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V1);
            exportExcelItemRest.V2ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V2);
            exportExcelItemRest.V3ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V3);
            exportExcelItemRest.V4ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V4);
            exportExcelItemRest.V5ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V5);
            exportExcelItemRest.V6ShadowArea = hyperQRestTest.getShadowAreaOfEnolope(LeadName.V6);

            exportExcelItemRest.IRazArea = hyperQRestTest.calcRaz(LeadName.I);
            exportExcelItemRest.IiRazArea = hyperQRestTest.calcRaz(LeadName.II);
            exportExcelItemRest.IiiRazArea = hyperQRestTest.calcRaz(LeadName.III);
            exportExcelItemRest.AvrRazArea = hyperQRestTest.calcRaz(LeadName.aVR);
            exportExcelItemRest.AvlRazArea = hyperQRestTest.calcRaz(LeadName.aVL);
            exportExcelItemRest.AvfRazArea = hyperQRestTest.calcRaz(LeadName.aVF);
            exportExcelItemRest.V1RazArea = hyperQRestTest.calcRaz(LeadName.V1);
            exportExcelItemRest.V2RazArea = hyperQRestTest.calcRaz(LeadName.V2);
            exportExcelItemRest.V3RazArea = hyperQRestTest.calcRaz(LeadName.V3);
            exportExcelItemRest.V4RazArea = hyperQRestTest.calcRaz(LeadName.V4);
            exportExcelItemRest.V5RazArea = hyperQRestTest.calcRaz(LeadName.V5);
            exportExcelItemRest.V6RazArea = hyperQRestTest.calcRaz(LeadName.V6);

            return exportExcelItemRest;
        }



        /// <summary>
        /// 将XML转换成实体对象
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="strXML">XML</param>
        private T DeSerializer<T>(string strXML) where T : class
        {
            try
            {
                using (StringReader sr = new StringReader(strXML))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(T));
                    return serializer.Deserialize(sr) as T;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("将XML转换成实体对象异常", ex);
            }
        }

        void parseStressWaveType(string fullJsonFileName, out  StressWaveTypeResult stressWaveTypeResult)
        {
            string jsonContent = File.ReadAllText(fullJsonFileName);
            stressWaveTypeResult = JsonConvert.DeserializeObject<StressWaveTypeResult>(jsonContent);
            return;
        }

        private class HyperQAnalysisDllReader
        {
            string _fileName = "";
            public HyperQAnalysisDllReader(string fileName)
            {
                this._fileName = fileName;
                // Read-only (isHistory): saving a history entry here rewrote the _bsp while the
                // analyzer that was just started could be rewriting it too.
                TestManager.GetInstance().Load(fileName, true);
                this.hqHandler = DataManager.GetInstance().HQHandler;
            }
            
            private HQHandler hqHandler = null;

            public string MaxVoltageTime(int lead)
            {
                var index = hqHandler.GetRCQMaxInd(lead);
                return index * 10 + "";
            }
            public string MaxVoltage(int lead)
            {
                var index = hqHandler.GetRCQMaxInd(lead);
                var rmsData = hqHandler.GetRMSData(lead, index);
                return rmsData.ToString();
            }
            public string MinVoltage(int lead)
            {
                var index = hqHandler.GetRCQMinInd(lead);
                if (index < 0) return "0";
                var rmsData = hqHandler.GetRMSData(lead, index);
                
                return rmsData+"";
            }
            public string MinVoltageTime(int lead)
            {
                var index = hqHandler.GetRCQMinInd(lead);
                return index * 10 + "";
            }
        }

        public ExportExcelItem parseBspfile(string fullName,out HyperQTest hyperQTest)
        {
            HyperQAnalysisDllReader hyperQAnalysisDllReader = new HyperQAnalysisDllReader(fullName);

            ExportExcelItem exportExcelItem = new ExportExcelItem();
            string contents = ReadBspText(fullName);
            contents = contents.Replace("NaN", "0");
            hyperQTest = DeSerializer<HyperQTest>(contents);
            // TODO test if the hyperQTest has the lead result node. If not, create and populate it.
            if (hyperQTest.LeadResults == null)
            {
                hyperQTest.FillLeadResultForOldVersion();
            }
            exportExcelItem.Id = hyperQTest.PatientInfos.PatientInfo.Id.val;
            exportExcelItem.Name = hyperQTest.PatientInfos.PatientInfo.FirstName.val;
            exportExcelItem.StartTime = hyperQTest.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
            exportExcelItem.Gender = hyperQTest.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
            DateTime dt = DateTime.Parse(hyperQTest.PatientInfos.PatientInfo.BirthDate.val);
            string age = PublicClass.CalculationDate.calculationDate(dt, DateTime.Now);
            exportExcelItem.Age = age;
            exportExcelItem.Height = hyperQTest.PatientInfos.PatientInfo.Height.val.ToString();
            exportExcelItem.Weight = hyperQTest.PatientInfos.PatientInfo.Weight.val.ToString();
            int startExecise = 0;
            int startRecovery = 0;
            exportExcelItem.ExerciseTime = hyperQTest.getExerciseTime(out startExecise, out startRecovery);
            exportExcelItem.MaxHeartRate = hyperQTest.getMaxHeartRate();
            exportExcelItem.hrCurve = hyperQTest.getHeartRateCurve();

            exportExcelItem.PostpeakRecoveryHeartRate = hyperQTest.getPostpeakRecoveryHeartRate();
            exportExcelItem.AverageRestHeartRate = hyperQTest.getAverageRestHeartRate();
            exportExcelItem.MaxHeartRatePercentage = hyperQTest.getMaxHeartRatePercentage(int.Parse(age));
            exportExcelItem.QrsDuration = hyperQTest.getQrsDuration();
            float maxPower = 0.0f;
            exportExcelItem.MaxPower = hyperQTest.getMaxPower(out maxPower);
            exportExcelItem.NumberOfPositives = hyperQTest.getNumberOfPositives();
            exportExcelItem.PositiveLeads = hyperQTest.getPositiveLeads();
            exportExcelItem.NumberOfBorders = hyperQTest.getNumberOfBorders();
            exportExcelItem.BorderLeads = hyperQTest.getBorderLeads();
            exportExcelItem.NumberOfNoise = hyperQTest.getNumberOfNoise();
            exportExcelItem.NoiseLeads = hyperQTest.getNoiseLeads();
            exportExcelItem.HyperQConclusions = hyperQTest.getHyperQConclusions();

            exportExcelItem.IRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.I);
            exportExcelItem.IAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.I);
            exportExcelItem.IInitialVoltage = hyperQTest.getInitialVoltage(LeadName.I);
            exportExcelItem.IMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.I);
            exportExcelItem.IMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.I);
            exportExcelItem.IMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.I);
            exportExcelItem.IMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.I);
            exportExcelItem.IAverageVoltage = hyperQTest.getAverageVoltage(LeadName.I);

            exportExcelItem.IiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.II);
            exportExcelItem.IiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.II);
            exportExcelItem.IiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.II);
            exportExcelItem.IiMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.II);
            exportExcelItem.IiMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.II);
            exportExcelItem.IiMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.II);
            exportExcelItem.IiMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.II);
            exportExcelItem.IiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.II);
            
            exportExcelItem.IiiRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.III);
            exportExcelItem.IiiAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.III);
            exportExcelItem.IiiInitialVoltage = hyperQTest.getInitialVoltage(LeadName.III);
            exportExcelItem.IiiMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.III);
            exportExcelItem.IiiMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.III);
            exportExcelItem.IiiMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.III);
            exportExcelItem.IiiMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.III);
            exportExcelItem.IiiAverageVoltage = hyperQTest.getAverageVoltage(LeadName.III);

            exportExcelItem.AvlRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVL);
            exportExcelItem.AvlAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVL);
            exportExcelItem.AvlInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVL);
            exportExcelItem.AvlMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVL);
            exportExcelItem.AvlMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVL);
            exportExcelItem.AvlMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVL);
            exportExcelItem.AvlMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVL);
            exportExcelItem.AvlAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVL);

            exportExcelItem.AvrRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVR);
            exportExcelItem.AvrAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVR);
            exportExcelItem.AvrInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVR);
            exportExcelItem.AvrMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVR);
            exportExcelItem.AvrMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVR);
            exportExcelItem.AvrMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVR);
            exportExcelItem.AvrMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVR);
            exportExcelItem.AvrAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVR);

            exportExcelItem.AvfRelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.aVF);
            exportExcelItem.AvfAbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.aVF);
            exportExcelItem.AvfInitialVoltage = hyperQTest.getInitialVoltage(LeadName.aVF);
            exportExcelItem.AvfMaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.aVF);
            exportExcelItem.AvfMaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.aVF);
            exportExcelItem.AvfMinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.aVF);
            exportExcelItem.AvfMinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.aVF);
            exportExcelItem.AvfAverageVoltage = hyperQTest.getAverageVoltage(LeadName.aVF);

            exportExcelItem.V1RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V1);
            exportExcelItem.V1AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V1);
            exportExcelItem.V1InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V1);
            exportExcelItem.V1MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V1);
            exportExcelItem.V1MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V1);
            exportExcelItem.V1MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V1);
            exportExcelItem.V1MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V1);
            exportExcelItem.V1AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V1);

            exportExcelItem.V2RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V2);
            exportExcelItem.V2AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V2);
            exportExcelItem.V2InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V2);
            exportExcelItem.V2MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V2);
            exportExcelItem.V2MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V2);
            exportExcelItem.V2MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V2);
            exportExcelItem.V2MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V2);
            exportExcelItem.V2AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V2);

            exportExcelItem.V3RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V3);
            exportExcelItem.V3AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V3);
            exportExcelItem.V3InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V3);
            exportExcelItem.V3MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V3);
            exportExcelItem.V3MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V3);
            exportExcelItem.V3MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V3);
            exportExcelItem.V3MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V3);
            exportExcelItem.V3AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V3);

            exportExcelItem.V4RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V4);
            exportExcelItem.V4AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V4);
            exportExcelItem.V4InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V4);
            exportExcelItem.V4MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V4);
            exportExcelItem.V4MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V4);
            exportExcelItem.V4MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V4);
            exportExcelItem.V4MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V4);
            exportExcelItem.V4AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V4);

            exportExcelItem.V5RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V5);
            exportExcelItem.V5AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V5);
            exportExcelItem.V5InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V5);
            exportExcelItem.V5MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V5);
            exportExcelItem.V5MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V5);
            exportExcelItem.V5MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V5);
            exportExcelItem.V5MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V5);
            exportExcelItem.V5AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V5);

            exportExcelItem.V6RelativeDeclineValue = hyperQTest.getRelativeDeclineValue(LeadName.V6);
            exportExcelItem.V6AbsoluteDeclineValue = hyperQTest.getAbsoluteDeclineValue(LeadName.V6);
            exportExcelItem.V6InitialVoltage = hyperQTest.getInitialVoltage(LeadName.V6);
            exportExcelItem.V6MaxVoltage = hyperQAnalysisDllReader.MaxVoltage((int)LeadName.V6);
            exportExcelItem.V6MaxVoltageTime = hyperQAnalysisDllReader.MaxVoltageTime((int)LeadName.V6);
            exportExcelItem.V6MinimumVoltage = hyperQAnalysisDllReader.MinVoltage((int)LeadName.V6);
            exportExcelItem.V6MinimumVoltageTime = hyperQAnalysisDllReader.MinVoltageTime((int)LeadName.V6);
            exportExcelItem.V6AverageVoltage = hyperQTest.getAverageVoltage(LeadName.V6);

            exportExcelItem.curveI = hyperQTest.getCurve(LeadName.I);
            exportExcelItem.curveII = hyperQTest.getCurve(LeadName.II);
            exportExcelItem.curveIII = hyperQTest.getCurve(LeadName.III);
            exportExcelItem.curveAVF = hyperQTest.getCurve(LeadName.aVF);
            exportExcelItem.curveAVL = hyperQTest.getCurve(LeadName.aVL);
            exportExcelItem.curveAVR = hyperQTest.getCurve(LeadName.aVR);            
            exportExcelItem.curveV1 = hyperQTest.getCurve(LeadName.V1);
            exportExcelItem.curveV2 = hyperQTest.getCurve(LeadName.V2);
            exportExcelItem.curveV3 = hyperQTest.getCurve(LeadName.V3);
            exportExcelItem.curveV4 = hyperQTest.getCurve(LeadName.V4);
            exportExcelItem.curveV5 = hyperQTest.getCurve(LeadName.V5);
            exportExcelItem.curveV6 = hyperQTest.getCurve(LeadName.V6);

            exportExcelItem.IRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.I);
            exportExcelItem.IiRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.II);
            exportExcelItem.IiiRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.III);
            exportExcelItem.AvfRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrRestVoltage = hyperQTest.getRestAverageVoltage(LeadName.aVR);
            exportExcelItem.V1RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V1);
            exportExcelItem.V2RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V2);
            exportExcelItem.V3RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V3);
            exportExcelItem.V4RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V4);
            exportExcelItem.V5RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V5);
            exportExcelItem.V6RestVoltage = hyperQTest.getRestAverageVoltage(LeadName.V6);

            exportExcelItem.IExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.I);
            exportExcelItem.IiExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.II);
            exportExcelItem.IiiExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.III);
            exportExcelItem.AvfExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.aVR);
            exportExcelItem.V1ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V1);
            exportExcelItem.V2ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V2);
            exportExcelItem.V3ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V3);
            exportExcelItem.V4ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V4);
            exportExcelItem.V5ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V5);
            exportExcelItem.V6ExerciseVoltage = hyperQTest.getExerciseAverageVoltage(LeadName.V6);

            exportExcelItem.IRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.I);
            exportExcelItem.IiRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.II);
            exportExcelItem.IiiRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.III);
            exportExcelItem.AvfRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVF);
            exportExcelItem.AvlRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVL);
            exportExcelItem.AvrRecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.aVR);
            exportExcelItem.V1RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V1);
            exportExcelItem.V2RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V2);
            exportExcelItem.V3RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V3);
            exportExcelItem.V4RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V4);
            exportExcelItem.V5RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V5);
            exportExcelItem.V6RecoveryVoltage = hyperQTest.getRecoveryAverageVoltage(LeadName.V6);
        
            // whole range
            exportExcelItem.IMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.I);
            exportExcelItem.IiMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.II);
            exportExcelItem.IiiMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.III);
            exportExcelItem.AvfMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVF);
            exportExcelItem.AvlMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVL);
            exportExcelItem.AvrMaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.aVR);
            exportExcelItem.V1MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V1);
            exportExcelItem.V2MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V2);
            exportExcelItem.V3MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V3);
            exportExcelItem.V4MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V4);
            exportExcelItem.V5MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V5);
            exportExcelItem.V6MaxVoltageInWholeRange = hyperQTest.getMaxValueInWholeRange(LeadName.V6);

            exportExcelItem.IMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.I) +"";
            exportExcelItem.IiMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V1)+"";
            exportExcelItem.V2MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V2)+"";
            exportExcelItem.V3MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V3)+"";
            exportExcelItem.V4MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V4)+"";
            exportExcelItem.V5MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V5)+"";
            exportExcelItem.V6MaxTimeInWholeRange = hyperQTest.getMaxTimeInWholeRange(LeadName.V6) + "";

            exportExcelItem.IMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.I);
            exportExcelItem.IiMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.II);
            exportExcelItem.IiiMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.III);
            exportExcelItem.AvfMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVF);
            exportExcelItem.AvlMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVL);
            exportExcelItem.AvrMinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.aVR);
            exportExcelItem.V1MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V1);
            exportExcelItem.V2MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V2);
            exportExcelItem.V3MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V3);
            exportExcelItem.V4MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V4);
            exportExcelItem.V5MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V5);
            exportExcelItem.V6MinValueInWholeRange = hyperQTest.getMinValueInWholeRange(LeadName.V6);

            //////////////////
            exportExcelItem.IMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.I) + "";
            exportExcelItem.IiMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInWholeRange = hyperQTest.getMinTimeInWholeRange(LeadName.V6) + "";

            // rest range

            string intString(float f, int deci = 0)
            {
                return string.Format("{0:f2}", f);
            }

            exportExcelItem.IMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInRest = intString(hyperQTest.getRestMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInRest =   hyperQTest.getRestMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInRest = hyperQTest.getRestMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInRest =  hyperQTest.getRestMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.  IMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.I));
            exportExcelItem. IiMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.aVR));
            exportExcelItem. V1MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V1));
            exportExcelItem. V2MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V2));
            exportExcelItem. V3MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V3));
            exportExcelItem. V4MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V4));
            exportExcelItem. V5MinVoltageInRest = intString(hyperQTest.getRestMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInRest =  intString(hyperQTest.getRestMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInRest =   hyperQTest.getRestMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInRest = hyperQTest.getRestMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInRest =  hyperQTest.getRestMinVoltageTime(LeadName.V6) + "";


            //////////////////exe

            exportExcelItem.IMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInExercise = intString(hyperQTest.getExerciseMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInExercise = hyperQTest.getExerciseMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.IMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.I));
            exportExcelItem.IiMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.aVR));
            exportExcelItem.V1MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V1));
            exportExcelItem.V2MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V2));
            exportExcelItem.V3MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V3));
            exportExcelItem.V4MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V4));
            exportExcelItem.V5MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInExercise = intString(hyperQTest.getExerciseMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInExercise = hyperQTest.getExerciseMinVoltageTime(LeadName.V6) + "";

            //////////////////recover

            exportExcelItem.IMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.I));
            exportExcelItem.IiMaxVoltageInRecover = intString(hyperQTest. getRecoveryMaxVoltage(LeadName.II));
            exportExcelItem.IiiMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.III));
            exportExcelItem.AvfMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVF));
            exportExcelItem.AvlMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVL));
            exportExcelItem.AvrMaxVoltageInRecover = intString(hyperQTest.getRecoveryMaxVoltage(LeadName.aVR));
            exportExcelItem.V1MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V1));
            exportExcelItem.V2MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V2));
            exportExcelItem.V3MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V3));
            exportExcelItem.V4MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V4));
            exportExcelItem.V5MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V5));
            exportExcelItem.V6MaxVoltageInRecover =  intString(hyperQTest.getRecoveryMaxVoltage(LeadName.V6));

            exportExcelItem.IMaxTimeInRecover =   hyperQTest.getRecoveryMaxVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMaxTimeInRecover = hyperQTest.getRecoveryMaxVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MaxTimeInRecover =  hyperQTest.getRecoveryMaxVoltageTime(LeadName.V6) + "";

            exportExcelItem.IMinVoltageInRecover =   intString(hyperQTest.getRecoveryMinVoltage(LeadName.I));
            exportExcelItem.IiMinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.II));
            exportExcelItem.IiiMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.III));
            exportExcelItem.AvfMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVF));
            exportExcelItem.AvlMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVL));
            exportExcelItem.AvrMinVoltageInRecover = intString(hyperQTest.getRecoveryMinVoltage(LeadName.aVR));
            exportExcelItem.V1MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V1));
            exportExcelItem.V2MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V2));
            exportExcelItem.V3MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V3));
            exportExcelItem.V4MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V4));
            exportExcelItem.V5MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V5));
            exportExcelItem.V6MinVoltageInRecover =  intString(hyperQTest.getRecoveryMinVoltage(LeadName.V6));

            //////////////////
            exportExcelItem.IMinTimeInRecover =   hyperQTest.getRecoveryMinVoltageTime(LeadName.I) + "";
            exportExcelItem.IiMinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.II) + "";
            exportExcelItem.IiiMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.III) + "";
            exportExcelItem.AvfMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVF) + "";
            exportExcelItem.AvlMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVL) + "";
            exportExcelItem.AvrMinTimeInRecover = hyperQTest.getRecoveryMinVoltageTime(LeadName.aVR) + "";
            exportExcelItem.V1MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V1) + "";
            exportExcelItem.V2MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V2) + "";
            exportExcelItem.V3MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V3) + "";
            exportExcelItem.V4MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V4) + "";
            exportExcelItem.V5MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V5) + "";
            exportExcelItem.V6MinTimeInRecover =  hyperQTest.getRecoveryMinVoltageTime(LeadName.V6) + "";

            // change input file name to json
            var inputJsonFileName = fullName + ".json";

            if(File.Exists(inputJsonFileName))
            {
                StressWaveTypeResult stressWaveTypeResult;
                parseStressWaveType(inputJsonFileName, out stressWaveTypeResult);
                exportExcelItem.IWaveType = stressWaveTypeResult.I[0];
                exportExcelItem.IiWaveType = stressWaveTypeResult.II[0];
                exportExcelItem.IiiWaveType = stressWaveTypeResult.III[0];
                exportExcelItem.AvlWaveType = stressWaveTypeResult.aVL[0];
                exportExcelItem.AvrWaveType = stressWaveTypeResult.aVR[0];
                exportExcelItem.AvfWaveType = stressWaveTypeResult.aVF[0];
                exportExcelItem.V1WaveType = stressWaveTypeResult.V1[0];
                exportExcelItem.V2WaveType = stressWaveTypeResult.V2[0];
                exportExcelItem.V3WaveType = stressWaveTypeResult.V3[0];
                exportExcelItem.V4WaveType = stressWaveTypeResult.V4[0];
                exportExcelItem.V5WaveType = stressWaveTypeResult.V5[0];
                exportExcelItem.V6WaveType = stressWaveTypeResult.V6[0];
            }
            else
            {
                Console.WriteLine("no wave file found.");
            }
            
            var inputMiJsonFileName = fullName + "_mi.json";
            if (File.Exists(inputMiJsonFileName))
            {
                // read inputMiJsonFileName into string
                var inputMiJsonString = File.ReadAllText(inputMiJsonFileName);
                exportExcelItem.MiResultOfAnn = inputMiJsonString;
            }
            else
            {
                exportExcelItem.MiResultOfAnn = "";
                Console.WriteLine("no wave file found.");
            }
            return exportExcelItem;
        }
        public bool AcdPathConfiged()
        {
            if (this.cfg.AppSettings.Settings["AcdAnalysisPath"] == null) return false;
            string acdPath = this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value;
            return acdPath != null && acdPath.Length > 0;
        }

        public void ExecuteReg(string regPath)
        {
            if (File.Exists(regPath))
            {
                regPath = @"""" + regPath + @"""";
                Process.Start("regedit", string.Format(" /s {0}", regPath));
            }
        }

        public string StressWaveExeFile
        {
            get {
                string acdPath = AcdPathConfiged() ?
                    ResolveAppPath(this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value) : getCurrentExeFilePath() + Util.StressWaveAnalysisExeFileName;
                return acdPath;
            }
        }

        public string getAssemblyPath()
        {
            string modulePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            modulePath = modulePath.Substring(0, modulePath.LastIndexOf('\\'));
            return modulePath;
        }

        private string RemoveLeadingNewFromFile(string fullPath)
        {
            // Extract the directory from the path
            string directory = Path.GetDirectoryName(fullPath);

            // Extract the file name from the path
            string fileName = Path.GetFileName(fullPath);

            const string prefix = "new_";

            // Check if the file name starts with "new_"
            if (fileName.StartsWith(prefix))
            {
                // Remove the "new_" prefix
                fileName = fileName.Substring(prefix.Length);
            }

            // Reconstruct the full path with the modified file name
            string modifiedFullPath = Path.Combine(directory, fileName);
            return modifiedFullPath;
        }

        private string ReadValueFromXml(string xmlFilePath, string xpath)
        {
            XmlDocument xmlDoc = new XmlDocument();

            // Load the XML file
            xmlDoc.Load(xmlFilePath);

            // Create a namespace manager
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("a", "urn:hl7-org:v3"); // Replace with your actual namespace URI

            // Select the node using XPath
            XmlNode node = xmlDoc.SelectSingleNode(xpath, nsmgr);

            // Return the value if the node exists
            return node?.Value ?? "Node not found";
        }


        private string ReadValueFromXmlBoi(string xmlFilePath)
        {
            XmlDocument xmlDoc = new XmlDocument();

            // Load the XML file
            xmlDoc.Load(xmlFilePath);

            // If your file uses a specific namespace (e.g., "urn:hl7-org:v3"), you must register it:  
            var nsMgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsMgr.AddNamespace("a", "urn:hl7-org:v3");
            // Adjust the namespace string if yours differs (for example, from the aECG file).  

            // XPath explanation:  
            //   //a:annotation  
            //       Looks for any <a:annotation> node, in any location.  
            //   [a:code/@code='MDC_ECG_HEART_RATE']  
            //       Only match those annotation nodes whose child <a:code> node has the attribute code="MDC_ECG_HEART_RATE".  
            //   /a:value/@value  
            //       From that <annotation> node, go to <a:value> and get the attribute named "value".  

            string xPath = "//a:annotation[a:code/@code='MDC_ECG_HEART_RATE']/a:value/@value";

            // Find the desired attribute node  
            var valueAttributeNode = xmlDoc.SelectSingleNode(xPath, nsMgr);

            if (valueAttributeNode != null)
            {
                // Read the heart rate   
                string heartRate = valueAttributeNode.Value;
                Console.WriteLine("Heart Rate: " + heartRate);
                return heartRate;
            }
            else
            {
                Console.WriteLine("Heart Rate node not found.");
                return "Node not found";
            }
        }

        public string GetHeartRateFromHL7aEcg(string filePath)
        {
            try
            {
                // Load the XML document
                XmlDocument xmlDoc = new XmlDocument();
                var xmlFileName = "";
                // Change the suffix to .xml
                if (filePath.EndsWith("_bsp"))
                {
                    xmlFileName = filePath.Substring(0, filePath.Length - 4) + ".xml";
                }
                xmlFileName = RemoveLeadingNewFromFile(xmlFileName);


                // test if xmlFileName exists
                if (!File.Exists(xmlFileName))
                {
                    Console.WriteLine("File not found: " + xmlFileName);
                    return "noXmlFileFound";
                }

                string result = "";
                if (xmlFileName.ToLower().Contains("hl7"))
                {
                    result = ReadValueFromXmlBoi(xmlFileName);
                }
                else
                {
                    string xpath = "/a:AnnotatedECG/a:component/a:series/a:derivation/a:derivedSeries/a:subjectOf/a:annotationSet/a:component/a:annotation/a:component[5]/a:annotation/a:value/@value";
                    result = ReadValueFromXml(xmlFileName, xpath);
                }

                return result;


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading XML: " + ex.Message);
            }
            return ""; // Return null if heart rate is not found or in case of an error
        }

        public string MiAnnExeFile
        {
            get
            {
                string miPath = Util.Instance.AcdPathConfiged() ?
                    ResolveAppPath(this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value) : getCurrentExeFilePath() + Util.MiAnalysisExeFileName;
                return miPath;
            }
        }
        public string getCurrentExeFilePath()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\";
        }
        /// <summary>
        /// ///////////////////////////////create singleton
        /// </summary>
        private static Util instance = null;
        private static object obj = new object();

        private Util() {}

        public static Util Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new Util();
                        }
                    }
                }
                return instance;
            }
        }
    }

}
