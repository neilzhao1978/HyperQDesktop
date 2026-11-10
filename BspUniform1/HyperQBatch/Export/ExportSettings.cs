using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace HyperQBatch.Export
{
    /// <summary>
    /// The export window's last choices, per Windows user in
    /// %LOCALAPPDATA%\BSP\HyperQBatch\export.xml: the kind, the folder, the name filter, the
    /// output file and, per kind, the columns that were switched off (by header text, so a
    /// column added to a template later starts switched on).
    /// </summary>
    internal sealed class ExportSettings
    {
        public TestKind Kind = TestKind.Stress;
        public string DataFolder = "";
        public bool IncludeSubfolders = true;
        public string NamePattern = "";
        public bool KeepFormat;          // 保持模板格式: every column, in the template's layout, as text
        public string OutputStress = "";
        public string OutputRest = "";
        public HashSet<string> OffStress = new HashSet<string>();
        public HashSet<string> OffRest = new HashSet<string>();

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSP", "HyperQBatch", "export.xml");

        public HashSet<string> Off(TestKind kind)
        {
            return kind == TestKind.Stress ? OffStress : OffRest;
        }

        public static ExportSettings Load()
        {
            ExportSettings s = new ExportSettings();
            try
            {
                if (File.Exists(FilePath))
                {
                    XElement root = XElement.Load(FilePath);
                    s.Kind = (string)root.Element("Kind") == "Rest" ? TestKind.Rest : TestKind.Stress;
                    s.DataFolder = (string)root.Element("DataFolder") ?? "";
                    s.IncludeSubfolders = (bool?)root.Element("IncludeSubfolders") ?? true;
                    s.NamePattern = (string)root.Element("NamePattern") ?? "";
                    s.KeepFormat = (bool?)root.Element("KeepFormat") ?? false;
                    s.OutputStress = (string)root.Element("OutputStress") ?? "";
                    s.OutputRest = (string)root.Element("OutputRest") ?? "";
                    s.OffStress = new HashSet<string>(root.Elements("OffStress").Select(e => (string)e));
                    s.OffRest = new HashSet<string>(root.Elements("OffRest").Select(e => (string)e));
                }
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read " + FilePath + ": " + ex.Message);
            }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                new XElement("HyperQBatchExport",
                    new XElement("Kind", Kind.ToString()),
                    new XElement("DataFolder", DataFolder),
                    new XElement("IncludeSubfolders", IncludeSubfolders),
                    new XElement("NamePattern", NamePattern),
                    new XElement("KeepFormat", KeepFormat),
                    new XElement("OutputStress", OutputStress),
                    new XElement("OutputRest", OutputRest),
                    OffStress.Select(h => new XElement("OffStress", h)),
                    OffRest.Select(h => new XElement("OffRest", h))).Save(FilePath);
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot save " + FilePath + ": " + ex.Message);
            }
        }
    }
}
