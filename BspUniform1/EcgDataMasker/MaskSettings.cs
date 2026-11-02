using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace EcgDataMasker
{
    /// <summary>
    /// The choices of the last run (fields, name prefix, output folder), kept per Windows user in
    /// %LOCALAPPDATA%\BSP\EcgDataMasker\settings.xml. No patient data is stored.
    /// </summary>
    internal sealed class MaskSettings
    {
        public HashSet<MaskField> Fields = new HashSet<MaskField>(((MaskField[])Enum.GetValues(typeof(MaskField))).Where(MaskFields.DefaultOn));
        public string NamePrefix = "受检者";
        public string OutputFolder = "";

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSP", "EcgDataMasker", "settings.xml");

        public static MaskSettings Load()
        {
            MaskSettings settings = new MaskSettings();
            try
            {
                if (File.Exists(FilePath))
                {
                    XElement root = XElement.Load(FilePath);
                    XElement fields = root.Element("Fields");
                    if (fields != null)
                    {
                        HashSet<MaskField> chosen = new HashSet<MaskField>();
                        foreach (XElement field in fields.Elements("Field"))
                        {
                            MaskField value;
                            if (Enum.TryParse((string)field, out value)) chosen.Add(value);
                        }
                        settings.Fields = chosen;
                    }
                    settings.NamePrefix = (string)root.Element("NamePrefix") ?? settings.NamePrefix;
                    settings.OutputFolder = (string)root.Element("OutputFolder") ?? "";
                }
            }
            catch (Exception ex)
            {
                MaskLog.Warn("Cannot read the settings: " + ex.Message);
            }
            return settings;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                new XElement("EcgDataMasker",
                    new XElement("Fields", Fields.OrderBy(f => f).Select(f => new XElement("Field", f.ToString()))),
                    new XElement("NamePrefix", NamePrefix),
                    new XElement("OutputFolder", OutputFolder)).Save(FilePath);
            }
            catch (Exception ex)
            {
                MaskLog.Warn("Cannot save the settings: " + ex.Message);
            }
        }
    }
}
