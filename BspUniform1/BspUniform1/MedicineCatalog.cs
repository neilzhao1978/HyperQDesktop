using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace BspUniform1
{
    /// <summary>
    /// The candidate medicines for the analyzers' 48小时内用药 field: the table
    /// medicine(id, 药品名称, 拼音首字母) in user.db. The launcher creates and edits it
    /// (设置 → 药品管理); the two analyzers' print plugins only read it (PrintPlugin\
    /// MedicineCatalog.cs), so its name and columns must not change. 拼音首字母 is filled from
    /// the name when a medicine is saved and can be corrected by hand.
    /// </summary>
    internal static class MedicineCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(MedicineCatalog));

        public const int MAX_NAME_LENGTH = 50;

        // A new table starts with medicines commonly taken by patients sent for an exercise
        // ECG; each site edits the list in 药品管理.
        private static readonly string[] DefaultMedicines =
        {
            "阿司匹林", "氯吡格雷", "替格瑞洛", "硝酸甘油", "单硝酸异山梨酯", "硝酸异山梨酯",
            "美托洛尔", "比索洛尔", "普萘洛尔", "地尔硫卓", "维拉帕米", "氨氯地平", "硝苯地平",
            "地高辛", "曲美他嗪", "伊伐布雷定", "尼可地尔", "阿托伐他汀", "瑞舒伐他汀"
        };

        internal sealed class Medicine
        {
            public long Id;
            public string Name;
            public string Initials;
        }

        /// <summary>
        /// Creates the table, with the default list, when user.db has none. Runs at startup
        /// after DbConn.EnsureUserTable; a failure is logged and only disables 药品管理.
        /// </summary>
        public static void EnsureTable(string databaseFile)
        {
            try
            {
                using (SQLiteConnection connection = Open(databaseFile))
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'medicine'";
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        return;
                    }
                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "CREATE TABLE medicine(id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                            "药品名称 TEXT NOT NULL UNIQUE, 拼音首字母 TEXT NOT NULL DEFAULT '')";
                        cmd.ExecuteNonQuery();
                        cmd.CommandText = "INSERT INTO medicine(药品名称, 拼音首字母) VALUES (@name, @initials)";
                        foreach (string name in DefaultMedicines)
                        {
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@initials", PinyinInitials.Of(name));
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
                _log.Info("Created the medicine table in " + databaseFile + " with " + DefaultMedicines.Length + " default medicines");
            }
            catch (Exception ex)
            {
                _log.Error("Could not prepare the medicine table in " + databaseFile, ex);
            }
        }

        public static List<Medicine> Load(string databaseFile)
        {
            List<Medicine> medicines = new List<Medicine>();
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT id, 药品名称, 拼音首字母 FROM medicine ORDER BY 拼音首字母, 药品名称";
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        medicines.Add(new Medicine
                        {
                            Id = reader.GetInt64(0),
                            Name = reader.GetString(1),
                            Initials = reader.IsDBNull(2) ? "" : reader.GetString(2)
                        });
                    }
                }
            }
            return medicines;
        }

        /// <summary>Adds (id 0) or updates a medicine; the name must be unique.</summary>
        public static void Save(string databaseFile, Medicine medicine)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = (medicine.Id == 0)
                    ? "INSERT INTO medicine(药品名称, 拼音首字母) VALUES (@name, @initials)"
                    : "UPDATE medicine SET 药品名称 = @name, 拼音首字母 = @initials WHERE id = @id";
                cmd.Parameters.AddWithValue("@name", medicine.Name);
                cmd.Parameters.AddWithValue("@initials", medicine.Initials ?? "");
                cmd.Parameters.AddWithValue("@id", medicine.Id);
                cmd.ExecuteNonQuery();
                if (medicine.Id == 0)
                {
                    medicine.Id = connection.LastInsertRowId;
                }
            }
        }

        public static void Delete(string databaseFile, long id)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM medicine WHERE id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static SQLiteConnection Open(string databaseFile)
        {
            SQLiteConnection connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
            {
                DataSource = databaseFile,
                FailIfMissing = true
            }.ToString());
            connection.Open();
            return connection;
        }
    }
}
