using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace PrintPlugin
{
    /// <summary>
    /// The candidate medicines for the 48小时内用药 field: the table medicine(id, 药品名称,
    /// 拼音首字母) that the launcher (BspUniform1) keeps in its user.db and edits in 设置 →
    /// 药品管理. This side only reads it, read-only and once per print window. Without the
    /// database or the table the list is empty and the field is a plain text box as before.
    /// The same file is in both print plugins.
    ///
    /// Where user.db is: the USER_DB_PATH line of the analyzer's Config\bsp.properties (a
    /// path relative to the exe folder, or absolute), else the package layout - the launcher's
    /// System folder one level up (System\stresslib, System\restlib) or System\ beside the
    /// analyzer folder (Analyzer Stress\bin, Analyzer Rest\bin).
    /// </summary>
    internal static class MedicineCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(MedicineCatalog));

        public const string DATABASE_KEY = "USER_DB_PATH";
        private const string DATABASE_FILE = "user.db";

        internal sealed class Medicine
        {
            public string Name;
            public string Initials;
        }

        public static List<Medicine> Load()
        {
            List<Medicine> medicines = new List<Medicine>();
            string databaseFile = FindDatabase();
            if (databaseFile == null)
            {
                _log.Info("No launcher user database found; 48小时内用药 has no medicine list");
                return medicines;
            }
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
                {
                    DataSource = databaseFile,
                    ReadOnly = true,
                    FailIfMissing = true
                }.ToString()))
                {
                    connection.Open();
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'medicine'";
                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        {
                            _log.Info("No medicine table in " + databaseFile);
                            return medicines;
                        }
                        cmd.CommandText = "SELECT 药品名称, 拼音首字母 FROM medicine ORDER BY 拼音首字母, 药品名称";
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim();
                                string initials = reader.IsDBNull(1) ? "" : reader.GetString(1).Trim();
                                if (name.Length > 0)
                                {
                                    medicines.Add(new Medicine
                                    {
                                        Name = name,
                                        Initials = (initials.Length > 0) ? initials : PinyinInitials.Of(name)
                                    });
                                }
                            }
                        }
                    }
                }
                _log.Info(medicines.Count + " medicines read from " + databaseFile);
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the medicine list from " + databaseFile, ex);
            }
            return medicines;
        }

        private static string FindDatabase()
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
            return null;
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
