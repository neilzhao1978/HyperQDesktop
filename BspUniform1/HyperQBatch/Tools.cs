using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace HyperQBatch
{
    /// <summary>
    /// The analyzers' command-line tools, found in an analyzer's exe folder: Stress has
    /// HyperQAnalysisCli.exe and HyperQReportCli.exe, Rest HyperQAnalysisRestCli.exe and
    /// HyperQReportRestCli.exe. The default folder follows the package layout, with this tool
    /// next to the launcher in System\: System\stresslib (restlib), then Analyzer Stress (Rest)\bin.
    /// An older package had it one level down, in System\HyperQBatch\. In a development checkout,
    /// the analyzers' own Release or Debug output.
    /// </summary>
    internal static class Tools
    {
        public static string AnalysisCli(TestKind kind)
        {
            return kind == TestKind.Stress ? "HyperQAnalysisCli.exe" : "HyperQAnalysisRestCli.exe";
        }

        public static string ReportCli(TestKind kind)
        {
            return kind == TestKind.Stress ? "HyperQReportCli.exe" : "HyperQReportRestCli.exe";
        }

        // The analysis CLIs give the native engine a private working folder taken from this
        // variable (AnalysisRunner.IsolateEngineDirectory): two engines sharing one folder's
        // log can crash each other.
        public static string EngineDirVariable(TestKind kind)
        {
            return kind == TestKind.Stress ? "HYPERQCLI_ENGINE_DIR" : "HYPERQRESTCLI_ENGINE_DIR";
        }

        public static bool IsToolFolder(string folder, TestKind kind)
        {
            try
            {
                return !string.IsNullOrWhiteSpace(folder)
                    && File.Exists(Path.Combine(folder, AnalysisCli(kind)))
                    && File.Exists(Path.Combine(folder, ReportCli(kind)));
            }
            catch (ArgumentException)
            {
                // A typed or saved value that is no valid path.
                return false;
            }
        }

        public static string FindToolFolder(TestKind kind)
        {
            string lib = kind == TestKind.Stress ? "stresslib" : "restlib";
            string analyzer = kind == TestKind.Stress ? "Analyzer Stress" : "Analyzer Rest";
            string repo = kind == TestKind.Stress ? "HyperQStress" : "Rest";
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.Combine(exeDir, lib),
                Path.Combine(exeDir, "..", analyzer, "bin"),
                Path.Combine(exeDir, "..", lib),
                Path.Combine(exeDir, "..", "..", analyzer, "bin"),
                // BspUniform1\HyperQBatch\bin\<Config>\net48 in a development checkout, or the
                // launcher's BspUniform1\BspUniform1\bin\x64\<Config>\net48 it is copied to
                Path.Combine(exeDir, "..", "..", "..", "..", "..", repo, "bin", "x64", "Release", "net48"),
                Path.Combine(exeDir, "..", "..", "..", "..", "..", repo, "bin", "x64", "Debug", "net48"),
                Path.Combine(exeDir, "..", "..", "..", "..", "..", "..", repo, "bin", "x64", "Release", "net48"),
                Path.Combine(exeDir, "..", "..", "..", "..", "..", "..", repo, "bin", "x64", "Debug", "net48")
            };
            return candidates.Select(Path.GetFullPath).FirstOrDefault(c => IsToolFolder(c, kind)) ?? "";
        }

        /// <summary>The launcher's data folder (FilePath in BspUniform1.exe.config beside this exe,
        /// or one level up), or "".</summary>
        public static string LauncherDataFolder()
        {
            try
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string config = new[] { Path.Combine(exeDir, "BspUniform1.exe.config"), Path.Combine(exeDir, "..", "BspUniform1.exe.config") }
                    .Select(Path.GetFullPath).FirstOrDefault(File.Exists);
                if (config == null)
                {
                    return "";
                }
                Configuration cfg = ConfigurationManager.OpenMappedExeConfiguration(
                    new ExeConfigurationFileMap { ExeConfigFilename = config }, ConfigurationUserLevel.None);
                return cfg.AppSettings.Settings["FilePath"]?.Value ?? "";
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read the launcher's data folder: " + ex.Message);
                return "";
            }
        }
    }

    /// <summary>
    /// The choices of the last run, kept per Windows user in
    /// %LOCALAPPDATA%\BSP\HyperQBatch\settings.xml.
    /// </summary>
    internal sealed class BatchSettings
    {
        public string DataFolder = "";
        public bool IncludeSubfolders = true;
        public string OutputFolder = "";
        public bool WithReports = true;
        public int Workers = DefaultWorkers;
        public string StressTools = "";
        public string RestTools = "";

        public static int DefaultWorkers => Math.Max(1, Math.Min(4, Environment.ProcessorCount));

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSP", "HyperQBatch", "settings.xml");

        public static BatchSettings Load()
        {
            BatchSettings settings = new BatchSettings();
            try
            {
                if (File.Exists(FilePath))
                {
                    XElement root = XElement.Load(FilePath);
                    settings.DataFolder = (string)root.Element("DataFolder") ?? "";
                    settings.IncludeSubfolders = (bool?)root.Element("IncludeSubfolders") ?? true;
                    settings.OutputFolder = (string)root.Element("OutputFolder") ?? "";
                    settings.WithReports = (bool?)root.Element("WithReports") ?? true;
                    settings.Workers = (int?)root.Element("Workers") ?? DefaultWorkers;
                    settings.StressTools = (string)root.Element("StressTools") ?? "";
                    settings.RestTools = (string)root.Element("RestTools") ?? "";
                }
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read " + FilePath + ": " + ex.Message);
            }
            if (settings.DataFolder.Length == 0)
            {
                settings.DataFolder = Tools.LauncherDataFolder();
            }
            // The tool folders are checked, and looked for when the saved ones are gone, by
            // ResolveToolFolders, off the UI thread (BatchForm.ResolveToolFoldersAsync): a saved
            // path on a slow, network or removed drive held up the window's start.
            return settings;
        }

        /// <summary>
        /// The tool folders to use: each saved folder if it still holds the analyzer's CLIs, else
        /// the one found by FindToolFolder, else the saved value (so the window shows what is
        /// missing). Touches the disk; call it off the UI thread.
        /// </summary>
        public static void ResolveToolFolders(string savedStress, string savedRest, out string stress, out string rest)
        {
            stress = Resolve(savedStress, TestKind.Stress);
            rest = Resolve(savedRest, TestKind.Rest);
        }

        private static string Resolve(string saved, TestKind kind)
        {
            if (Tools.IsToolFolder(saved, kind))
            {
                return saved;
            }
            string found = Tools.FindToolFolder(kind);
            return found.Length > 0 ? found : saved;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                new XElement("HyperQBatch",
                    new XElement("DataFolder", DataFolder),
                    new XElement("IncludeSubfolders", IncludeSubfolders),
                    new XElement("OutputFolder", OutputFolder),
                    new XElement("WithReports", WithReports),
                    new XElement("Workers", Workers),
                    new XElement("StressTools", StressTools),
                    new XElement("RestTools", RestTools)).Save(FilePath);
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot save " + FilePath + ": " + ex.Message);
            }
        }
    }
}
