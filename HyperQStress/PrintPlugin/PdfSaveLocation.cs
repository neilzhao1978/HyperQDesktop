using System;
using System.IO;
using System.Text;

namespace PrintPlugin
{
    /// <summary>
    /// Remembers the folder the user last picked in the 保存PDF dialog, so the next
    /// save starts there instead of always falling back to ..\reports.
    ///
    /// The folder is kept in the app's own Config\bsp.properties, next to the
    /// existing FILES_DIRECTORY, as a "PDF_DIRECTORY &lt;path&gt;" line. BSPAppSettings
    /// neither reads nor writes that key — its InitSettings if/else chain ignores
    /// unknown keys — so the exe is unaffected and no decompiled source changes.
    /// The file format is one "KEY value" pair per line, the value running to the
    /// end of the line, which is what lets a path with spaces round-trip.
    ///
    /// Nothing here throws: a missing, unreadable or read-only bsp.properties just
    /// means the dialog opens in ..\reports, which is the old behaviour.
    /// </summary>
    internal static class PdfSaveLocation
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(PdfSaveLocation));

        private const string KEY = "PDF_DIRECTORY";

        /// <summary>
        /// The last folder saved to, or null when none is recorded, the recorded one
        /// no longer exists (removable drive, deleted share) or the file can't be read.
        /// </summary>
        public static string Read(string propFile)
        {
            try
            {
                if (string.IsNullOrEmpty(propFile) || !File.Exists(propFile))
                {
                    return null;
                }
                foreach (string line in File.ReadAllLines(propFile))
                {
                    string value = MatchValue(line);
                    if (value != null)
                    {
                        return Directory.Exists(value) ? value : null;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read " + KEY + " from " + propFile, ex);
            }
            return null;
        }

        /// <summary>
        /// Records <paramref name="directory"/> as the folder to offer next time,
        /// replacing any previous value.
        /// </summary>
        public static void Write(string propFile, string directory)
        {
            if (string.IsNullOrEmpty(propFile) || string.IsNullOrWhiteSpace(directory))
            {
                return;
            }
            try
            {
                string[] lines = File.Exists(propFile) ? File.ReadAllLines(propFile) : new string[0];
                StringBuilder rebuilt = new StringBuilder();
                bool replaced = false;
                foreach (string line in lines)
                {
                    if (MatchValue(line) != null)
                    {
                        // Keep the key in place rather than moving it to the end, so a
                        // hand-maintained bsp.properties keeps its ordering.
                        rebuilt.AppendLine(KEY + " " + directory);
                        replaced = true;
                    }
                    else if (!string.IsNullOrEmpty(line))
                    {
                        rebuilt.AppendLine(line);
                    }
                }
                if (!replaced)
                {
                    rebuilt.AppendLine(KEY + " " + directory);
                }
                File.WriteAllText(propFile, rebuilt.ToString().TrimEnd('\r', '\n'));
            }
            catch (Exception ex)
            {
                _log.Warn("Could not save " + KEY + " to " + propFile, ex);
            }
        }

        /// <summary>
        /// The value of <paramref name="line"/> when it is this key's line, else null.
        /// Matched on the whole first token so a key that merely starts with
        /// PDF_DIRECTORY is not mistaken for it.
        /// </summary>
        private static string MatchValue(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }
            string trimmed = line.TrimStart();
            int end = trimmed.IndexOfAny(new char[] { ' ', '\t' });
            if (end < 0)
            {
                return null;
            }
            if (!string.Equals(trimmed.Substring(0, end), KEY, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return trimmed.Substring(end).Trim();
        }
    }
}
