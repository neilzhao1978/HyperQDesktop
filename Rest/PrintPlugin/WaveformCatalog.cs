using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PrintPlugin
{
    /// <summary>
    /// The waveform names offered in the lead table's waveform row: the table
    /// waveform(ID, TEST_TYPE, NAME, SORT_ORDER) in the launcher's user.db (LauncherDatabase),
    /// TEST_TYPE being STRESS or REST, edited in the launcher's 设置 → 数据管理 →
    /// 运动波形管理 / 静息波形管理. Without a database, a table or any row for the test type,
    /// the form's built-in list is used, so an analyzer installed without the launcher keeps
    /// its choices. Read each time the dropdown opens. The same file is in both print plugins.
    /// </summary>
    internal static class WaveformCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(WaveformCatalog));

        public const string STRESS = "STRESS";
        public const string REST = "REST";

        /// <summary>The names of that test type in their SORT_ORDER, else <paramref name="builtIn"/>.</summary>
        public static IList<string> Load(string testType, IList<string> builtIn)
        {
            string databaseFile = LauncherDatabase.Find();
            if (databaseFile == null)
            {
                return builtIn;
            }
            try
            {
                using (SQLiteConnection connection = LauncherDatabase.OpenReadOnly(databaseFile))
                {
                    if (!LauncherDatabase.HasTable(connection, "waveform"))
                    {
                        return builtIn;
                    }
                    var names = new List<string>();
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT NAME FROM waveform WHERE TEST_TYPE = @testType ORDER BY SORT_ORDER, ID";
                        cmd.Parameters.AddWithValue("@testType", testType);
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim();
                                if (name.Length > 0 && !names.Contains(name))
                                {
                                    names.Add(name);
                                }
                            }
                        }
                    }
                    return names.Count > 0 ? (IList<string>)names : builtIn;
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the waveform list from " + databaseFile + "; using the built-in list", ex);
                return builtIn;
            }
        }
    }
}
