using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PrintPlugin
{
    /// <summary>
    /// The candidate medicines for the 48小时内用药 field: the table medicine(id, 药品名称,
    /// 拼音首字母) that the launcher (BspUniform1) keeps in its user.db (LauncherDatabase) and
    /// edits in 设置 → 药品管理. Read once per print window, the first time the list is needed.
    /// Without the database or the table the list is empty and the field is a plain text box
    /// as before. The same file is in both print plugins.
    /// </summary>
    internal static class MedicineCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(MedicineCatalog));

        internal sealed class Medicine
        {
            public string Name;
            public string Initials;
        }

        public static List<Medicine> Load()
        {
            List<Medicine> medicines = new List<Medicine>();
            string databaseFile = LauncherDatabase.Find();
            if (databaseFile == null)
            {
                return medicines;
            }
            try
            {
                using (SQLiteConnection connection = LauncherDatabase.OpenReadOnly(databaseFile))
                {
                    if (!LauncherDatabase.HasTable(connection, "medicine"))
                    {
                        _log.Info("No medicine table in " + databaseFile);
                        return medicines;
                    }
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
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
    }
}
