using System;
using System.Data.SQLite;
using System.IO;

namespace PrintPlugin
{
    /// <summary>
    /// The launcher's (BspUniform1) user.db, which holds the lists the launcher's 设置 edits and
    /// this plugin reads: the medicines of 48小时内用药 (MedicineCatalog) and the conclusion
    /// suggestions (SuggestionCatalog). The plugin only ever opens it read-only. The same file
    /// is in both print plugins.
    ///
    /// Where it is: the USER_DB_PATH line of the analyzer's Config\bsp.properties (a path
    /// relative to the exe folder, or absolute), else the package layout - the launcher's
    /// System folder one level up (System\stresslib, System\restlib) or System\ beside the
    /// analyzer folder (Analyzer Stress\bin, Analyzer Rest\bin).
    /// </summary>
    internal static class LauncherDatabase
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(LauncherDatabase));

        public const string DATABASE_KEY = "USER_DB_PATH";
        private const string DATABASE_FILE = "user.db";

        /// <summary>The database file, or null (logged) when there is none.</summary>
        public static string Find()
        {
            string exeFolder = AppDomain.CurrentDomain.BaseDirectory;
            string configured = ReadProperty(Path.Combine(exeFolder, "..", "config", "bsp.properties"), DATABASE_KEY);
            if (configured != null)
            {
                string path = Path.GetFullPath(Path.Combine(exeFolder, configured));
                if (!File.Exists(path))
                {
                    _log.Warn(DATABASE_KEY + " points to " + path + ", which does not exist");
                    return null;
                }
                return path;
            }
            foreach (string candidate in new string[2]
            {
                Path.Combine(exeFolder, "..", DATABASE_FILE),
                Path.Combine(exeFolder, "..", "..", "System", DATABASE_FILE)
            })
            {
                string path = Path.GetFullPath(candidate);
                if (File.Exists(path))
                {
                    return path;
                }
            }
            _log.Info("No launcher user database found next to " + exeFolder);
            return null;
        }

        public static SQLiteConnection OpenReadOnly(string databaseFile)
        {
            SQLiteConnection connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
            {
                DataSource = databaseFile,
                ReadOnly = true,
                FailIfMissing = true
            }.ToString());
            connection.Open();
            return connection;
        }

        public static bool HasTable(SQLiteConnection connection, string table)
        {
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = @name";
                cmd.Parameters.AddWithValue("@name", table);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // The value of key in a bsp.properties file ("KEY value" lines, the value running to the
        // end of the line); null when the key, its value or the file is missing.
        private static string ReadProperty(string propertiesFile, string key)
        {
            try
            {
                if (!File.Exists(propertiesFile))
                {
                    return null;
                }
                foreach (string line in File.ReadAllLines(propertiesFile))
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
                _log.Warn("Could not read " + key + " from " + propertiesFile, ex);
            }
            return null;
        }
    }
}
