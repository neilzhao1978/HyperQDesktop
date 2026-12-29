using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using log4net;

namespace BspUniform1
{
    /// <summary>
    /// The data folders of the two analyzers, set in 设置 → 数据与报告 and handed to the
    /// analyzers. The launcher keeps them as the app settings StressDataPath and RestDataPath; an
    /// empty value means the launcher's own FilePath, so both may be the same folder. Each
    /// analyzer reads its data folder from FILES_DIRECTORY in its Config\bsp.properties
    /// (exe folder\..\Config), so Sync writes the value there:
    ///   - the analyzers the launcher starts with NewUI=false (HyperQPath, HyperQRestPath:
    ///     "Analyzer Stress\Config", "Analyzer Rest\Config" in the package);
    ///   - the .\stresslib and .\restlib copies (NewUI=true), whose Config is System\Config,
    ///     one file for both, so it can hold only one folder; when the two differ, Stress wins
    ///     there and a warning is logged.
    /// Only existing files are changed; every other line, comments included, stays as it is.
    /// Sync runs when the settings are saved and when the launcher starts, so a value changed in
    /// an analyzer's own 设置 is set back to the launcher's.
    /// </summary>
    internal static class AnalyzerDataFolders
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(AnalyzerDataFolders));

        internal const string StressDataPathKey = "StressDataPath";
        internal const string RestDataPathKey = "RestDataPath";
        internal const string EnableEnsDbKey = "EnableEnsDb";
        private const string FilesDirectoryKey = "FILES_DIRECTORY";
        private const string EnsDbEnabledKey = "ENS_DB_ENABLED";

        /// <summary>The data folder of one analyzer: its own setting, else FilePath.</summary>
        internal static string Get(Configuration cfg, ECG_TYPE type)
        {
            string value = cfg.AppSettings.Settings[type == ECG_TYPE.REST ? RestDataPathKey : StressDataPathKey]?.Value;
            if (string.IsNullOrWhiteSpace(value))
            {
                value = cfg.AppSettings.Settings["FilePath"]?.Value;
            }
            return Util.ResolveAppPath((value ?? "").Trim());
        }

        /// <summary>
        /// Writes each analyzer's data folder into its bsp.properties. Returns the files that could
        /// not be written (empty when all went well).
        /// </summary>
        internal static List<string> Sync(Configuration cfg)
        {
            List<string> failed = new List<string>();
            // property file -> folder; Stress first, so it keeps a file both would share.
            Dictionary<string, string> targets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, ECG_TYPE> owners = new Dictionary<string, ECG_TYPE>(StringComparer.OrdinalIgnoreCase);
            foreach (ECG_TYPE type in new[] { ECG_TYPE.STRESS, ECG_TYPE.REST })
            {
                string folder = Get(cfg, type);
                if (string.IsNullOrEmpty(folder))
                {
                    _log.Warn("No data folder for the " + type + " analyzer (neither its own setting nor FilePath); not passed on");
                    continue;
                }
                foreach (string exe in AnalyzerExes(cfg, type))
                {
                    string propertyFile = PropertyFile(exe);
                    if (propertyFile == null || !File.Exists(propertyFile))
                    {
                        continue;
                    }
                    string existing;
                    if (targets.TryGetValue(propertyFile, out existing))
                    {
                        if (owners[propertyFile] != type && !string.Equals(existing, folder, StringComparison.OrdinalIgnoreCase))
                        {
                            _log.Warn(propertyFile + " is shared by both analyzers; it keeps the " + owners[propertyFile]
                                + " data folder " + existing + ", not " + type + " " + folder);
                        }
                        continue;
                    }
                    targets[propertyFile] = folder;
                    owners[propertyFile] = type;
                }
            }
            string ensEnabledVal = IsEnsDbEnabled(cfg) ? "1" : "0";
            foreach (KeyValuePair<string, string> target in targets)
            {
                try
                {
                    if (SetProperty(target.Key, FilesDirectoryKey, target.Value))
                    {
                        _log.Info("Data folder of the " + owners[target.Key] + " analyzer set to " + target.Value + " in " + target.Key);
                    }
                    if (SetProperty(target.Key, EnsDbEnabledKey, ensEnabledVal))
                    {
                        _log.Info(EnsDbEnabledKey + " set to " + ensEnabledVal + " in " + target.Key);
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Could not update settings in " + target.Key, ex);
                    failed.Add(target.Key);
                }
            }
            return failed;
        }

        private static bool IsEnsDbEnabled(Configuration cfg)
        {
            string val = cfg.AppSettings.Settings[EnableEnsDbKey]?.Value;
            if (string.IsNullOrWhiteSpace(val))
            {
                return true;
            }
            string trimmed = val.Trim();
            if (trimmed == "0" || string.Equals(trimmed, "false", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return trimmed == "1" || string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase);
        }

        // The analyzer exes the launcher may start for this type: the configured path and the
        // copy beside the launcher.
        private static IEnumerable<string> AnalyzerExes(Configuration cfg, ECG_TYPE type)
        {
            string configured = cfg.AppSettings.Settings[type == ECG_TYPE.REST ? "HyperQRestPath" : "HyperQPath"]?.Value;
            if (!string.IsNullOrWhiteSpace(configured))
            {
                yield return Util.ResolveAppPath(configured.Trim());
            }
            yield return Util.ResolveAppPath(type == ECG_TYPE.REST ? Util.RestCalcEngine : Util.StressCalcEngine);
        }

        // <exe folder>\..\Config\bsp.properties, as the analyzers' BSPAppSettings.GetPropFile.
        private static string PropertyFile(string exe)
        {
            try
            {
                string exeDir = Path.GetDirectoryName(exe);
                return string.IsNullOrEmpty(exeDir) ? null : Path.GetFullPath(Path.Combine(exeDir, "..", "Config", "bsp.properties"));
            }
            catch (ArgumentException)
            {
                return null;
            }
            catch (NotSupportedException)
            {
                return null;
            }
        }

        // Sets every "key value" line of the file (first word = key, any case), or appends one;
        // other lines, comments and blank lines are kept. The analyzers read the value up to the
        // end of the line, so a folder with spaces needs no quoting. False when it already had
        // that value.
        private static bool SetProperty(string file, string key, string value)
        {
            string contents = File.ReadAllText(file);
            StringBuilder builder = new StringBuilder();
            bool written = false;
            bool changed = false;
            string newline = contents.Contains("\r\n") ? "\r\n" : "\n";
            string[] lines = Regex.Split(contents, "\r\n|\r|\n");
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.Equals(LineKey(line), key, StringComparison.OrdinalIgnoreCase))
                {
                    string replacement = key + " " + value;
                    changed |= line != replacement;
                    line = replacement;
                    written = true;
                }
                builder.Append(line);
                if (i < lines.Length - 1)
                {
                    builder.Append(newline);
                }
            }
            string text = builder.ToString();
            if (!written)
            {
                if (text.Length > 0 && !text.EndsWith("\n"))
                {
                    text += newline;
                }
                text += key + " " + value + newline;
                changed = true;
            }
            if (!changed)
            {
                return false;
            }
            // Written aside and moved in, so an analyzer starting now never reads half a file.
            string temp = file + ".tmp";
            File.WriteAllText(temp, text, new UTF8Encoding(false));
            File.Replace(temp, file, null);
            return true;
        }

        // The first word of a line; empty for blank lines and comments.
        private static string LineKey(string line)
        {
            string trimmed = line.TrimStart();
            if (trimmed.Length == 0 || trimmed[0] == '#')
            {
                return string.Empty;
            }
            int end = trimmed.IndexOfAny(new[] { ' ', '\t' });
            return end < 0 ? trimmed : trimmed.Substring(0, end);
        }
    }
}
