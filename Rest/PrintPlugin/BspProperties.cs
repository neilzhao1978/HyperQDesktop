using System;
using System.IO;

namespace PrintPlugin
{
    /// <summary>
    /// Reads the plugin's own keys from Config\bsp.properties - one "KEY value" pair per line,
    /// the value running to the end of the line (see <see cref="PdfSaveLocation"/>).
    /// BSPAppSettings ignores keys it does not know, so these never disturb the exe.
    /// </summary>
    internal static class BspProperties
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(BspProperties));

        /// <summary>The value of <paramref name="key"/>, or null when it is missing, empty or unreadable.</summary>
        public static string Read(string propFile, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(propFile) || !File.Exists(propFile))
                {
                    return null;
                }
                foreach (string line in File.ReadAllLines(propFile))
                {
                    string trimmed = line.Trim();
                    int end = trimmed.IndexOfAny(new char[] { ' ', '\t' });
                    if (end > 0 && string.Equals(trimmed.Substring(0, end), key, StringComparison.OrdinalIgnoreCase))
                    {
                        string value = trimmed.Substring(end).Trim();
                        return value.Length == 0 ? null : value;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read " + key + " from " + propFile, ex);
            }
            return null;
        }
    }
}
