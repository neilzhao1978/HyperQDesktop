using System;
using System.IO;
using System.Text;

namespace PdfMerger
{
    internal static class FolderSettings
    {
        private const string SettingsFileName = "PdfMerger.settings";

        public static string Load()
        {
            string defaultFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string settingsFile = GetSettingsFilePath();

            try
            {
                if (!File.Exists(settingsFile))
                {
                    return defaultFolder;
                }

                string savedFolder = File.ReadAllText(settingsFile, Encoding.UTF8).Trim();
                return Directory.Exists(savedFolder) ? savedFolder : defaultFolder;
            }
            catch (IOException)
            {
                return defaultFolder;
            }
            catch (UnauthorizedAccessException)
            {
                return defaultFolder;
            }
        }

        public static void Save(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                throw new ArgumentException("A folder path is required.", nameof(folder));
            }

            string settingsFile = GetSettingsFilePath();
            string temporaryFile = settingsFile + ".tmp";

            try
            {
                File.WriteAllText(temporaryFile, folder, new UTF8Encoding(false));
                if (File.Exists(settingsFile))
                {
                    File.Replace(temporaryFile, settingsFile, null, true);
                }
                else
                {
                    File.Move(temporaryFile, settingsFile);
                }
            }
            finally
            {
                if (File.Exists(temporaryFile))
                {
                    File.Delete(temporaryFile);
                }
            }
        }

        private static string GetSettingsFilePath()
        {
            string executableDirectory = Path.GetDirectoryName(typeof(FolderSettings).Assembly.Location);
            if (string.IsNullOrWhiteSpace(executableDirectory))
            {
                throw new InvalidOperationException("The executable directory could not be determined.");
            }

            return Path.Combine(executableDirectory, SettingsFileName);
        }
    }
}
