using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace BspUniform1
{
    /// <summary>
    /// The waveform names the analyzers' print windows offer in the lead table's waveform row
    /// (Stress 高频QRS时间-强度曲线(波形), Rest 高频QRS波形): the table
    /// waveform(ID, TEST_TYPE, NAME, SORT_ORDER) in user.db, TEST_TYPE being STRESS or REST.
    /// The launcher creates it with the values the plugins used to cycle through and edits it
    /// (设置 → 数据管理 → 运动波形管理 / 静息波形管理); the plugins only read it
    /// (PrintPlugin\WaveformCatalog.cs), so its name and columns must not change.
    /// </summary>
    internal static class WaveformCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(WaveformCatalog));

        public const string STRESS = "STRESS";
        public const string REST = "REST";
        public const int MAX_NAME_LENGTH = 20;

        // The values the print windows cycled through before the list was editable.
        internal static readonly string[] DefaultStress = { "L", "U", "V", "bV", "其他" };
        internal static readonly string[] DefaultRest = { "单峰", "双峰", "三峰", "多峰", "平直", "拖尾" };

        internal sealed class Waveform
        {
            public long Id;
            public string TestType;
            public string Name;
            public int SortOrder;
        }

        /// <summary>
        /// Creates and fills the table when user.db has none. Runs at startup after
        /// DbConn.EnsureUserTable; a failure is logged and only disables the two editors.
        /// </summary>
        public static void EnsureTable(string databaseFile)
        {
            try
            {
                using (SQLiteConnection connection = Open(databaseFile))
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'waveform'";
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        return;
                    }
                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "CREATE TABLE waveform(ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                            "TEST_TYPE TEXT NOT NULL CHECK (TEST_TYPE IN ('STRESS', 'REST')), " +
                            "NAME TEXT NOT NULL, SORT_ORDER INTEGER NOT NULL DEFAULT 0)";
                        cmd.ExecuteNonQuery();
                        Seed(cmd, STRESS, DefaultStress);
                        Seed(cmd, REST, DefaultRest);
                        transaction.Commit();
                    }
                    _log.Info("Waveform table created in " + databaseFile);
                }
            }
            catch (Exception ex)
            {
                _log.Error("Could not prepare the waveform table in " + databaseFile, ex);
            }
        }

        private static void Seed(SQLiteCommand cmd, string testType, string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                Insert(cmd, new Waveform { TestType = testType, Name = names[i], SortOrder = i + 1 });
            }
        }

        public static List<Waveform> Load(string databaseFile, string testType)
        {
            var waveforms = new List<Waveform>();
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT ID, TEST_TYPE, NAME, SORT_ORDER FROM waveform WHERE TEST_TYPE = @testType ORDER BY SORT_ORDER, ID";
                cmd.Parameters.AddWithValue("@testType", testType);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        waveforms.Add(new Waveform
                        {
                            Id = reader.GetInt64(0),
                            TestType = reader.GetString(1),
                            Name = reader.GetString(2),
                            SortOrder = reader.GetInt32(3)
                        });
                    }
                }
            }
            return waveforms;
        }

        /// <summary>Adds (Id 0, at the end of its list) or renames a waveform.</summary>
        public static void Save(string databaseFile, Waveform waveform)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                if (waveform.Id == 0)
                {
                    cmd.CommandText = "SELECT ifnull(max(SORT_ORDER), 0) + 1 FROM waveform WHERE TEST_TYPE = @testType";
                    cmd.Parameters.AddWithValue("@testType", waveform.TestType);
                    waveform.SortOrder = Convert.ToInt32(cmd.ExecuteScalar());
                    cmd.Parameters.Clear();
                    Insert(cmd, waveform);
                    waveform.Id = connection.LastInsertRowId;
                    return;
                }
                cmd.CommandText = "UPDATE waveform SET NAME = @name WHERE ID = @id";
                cmd.Parameters.AddWithValue("@name", waveform.Name);
                cmd.Parameters.AddWithValue("@id", waveform.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(string databaseFile, long id)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM waveform WHERE ID = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Writes the list's order (1, 2, 3, ... as given) back to SORT_ORDER.</summary>
        public static void SaveOrder(string databaseFile, IList<Waveform> ordered)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = "UPDATE waveform SET SORT_ORDER = @order WHERE ID = @id";
                SQLiteParameter order = cmd.Parameters.Add("@order", System.Data.DbType.Int32);
                SQLiteParameter id = cmd.Parameters.Add("@id", System.Data.DbType.Int64);
                for (int i = 0; i < ordered.Count; i++)
                {
                    ordered[i].SortOrder = i + 1;
                    order.Value = ordered[i].SortOrder;
                    id.Value = ordered[i].Id;
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        internal static bool IsDuplicate(IEnumerable<Waveform> waveforms, Waveform editing, string name)
        {
            return waveforms.Any(w => w.Id != editing.Id && string.Equals(w.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        private static void Insert(SQLiteCommand cmd, Waveform waveform)
        {
            cmd.CommandText = "INSERT INTO waveform(TEST_TYPE, NAME, SORT_ORDER) VALUES (@testType, @name, @order)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@testType", waveform.TestType);
            cmd.Parameters.AddWithValue("@name", waveform.Name);
            cmd.Parameters.AddWithValue("@order", waveform.SortOrder);
            cmd.ExecuteNonQuery();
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
