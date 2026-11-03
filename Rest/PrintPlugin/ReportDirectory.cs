using System;
using System.IO;
using System.Windows.Forms;
using HyperQAnalysisRest.Settings;

namespace PrintPlugin
{
    /// <summary>
    /// The folder the print form writes its Excel report (*.xlsx) to, from Config\bsp.properties:
    ///
    ///   REPORT_DIRECTORY D:\HyperQ\Reports     a full path, or a path relative to the exe folder
    ///
    /// The key is optional; without it (or with an empty value) the report goes to ..\reports
    /// next to the exe folder, as before. A folder that cannot be created falls back to that
    /// default with a warning. It is also where 保存PDF starts until a PDF has been saved.
    /// The report CLIs are not affected: they write next to the _bsp or into -out.
    /// The Stress and Rest plugins carry the same file, apart from the settings namespace.
    /// </summary>
    internal static class ReportDirectory
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportDirectory));

        public const string KEY = "REPORT_DIRECTORY";

        /// <summary>The report folder (created on demand).</summary>
        public static string Get()
        {
            string propFile = BSPAppSettings.GetPropFile();
            string value = BspProperties.Read(propFile, KEY);
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    string folder = Path.GetFullPath(Path.Combine(Application.StartupPath, value.Trim()));
                    Directory.CreateDirectory(folder);
                    return folder;
                }
                catch (Exception ex)
                {
                    _log.Warn("Cannot use " + KEY + " '" + value + "' in " + propFile + ": " + ex.Message + "; using ..\\reports");
                }
            }
            string reportsDir = Path.Combine(Directory.GetParent(Application.StartupPath).FullName, "reports");
            Directory.CreateDirectory(reportsDir);
            return reportsDir;
        }
    }
}
