using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;

namespace BspUniform1
{
    /// <summary>
    /// How many times each recording was analyzed again (the file list's 重分析), in user.db:
    ///   reanalysis_count(FILE_HASH TEXT PRIMARY KEY, FILE_NAME, COUNT, LAST_TIME, LAST_USER)
    /// A recording is known by a fingerprint of its content, so that the count follows it when it
    /// is renamed or moved to another folder. The list needs one for every row and a recording can
    /// be tens of MB, so it is not a hash of the whole file: SHA-256 over the length, the start
    /// (where an XML recording holds its patient and exam ids) and the end.
    /// </summary>
    internal static class ReanalysisCounts
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReanalysisCounts));

        private const string Table = "reanalysis_count";
        private const int FingerprintPartBytes = 256 * 1024;

        // A file is read once while it stays unchanged: the list rebuilds at every search keystroke.
        private static readonly Dictionary<string, string> fingerprints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        internal static string Fingerprint(string file)
        {
            FileInfo info = new FileInfo(file);
            string key = info.FullName + "|" + info.Length + "|" + info.LastWriteTimeUtc.Ticks;
            string fingerprint;
            if (fingerprints.TryGetValue(key, out fingerprint))
            {
                return fingerprint;
            }

            using (FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (SHA256 sha = SHA256.Create())
            {
                byte[] length = BitConverter.GetBytes(stream.Length);
                sha.TransformBlock(length, 0, length.Length, null, 0);
                byte[] buffer = new byte[FingerprintPartBytes];
                int read = ReadPart(stream, buffer);
                sha.TransformBlock(buffer, 0, read, null, 0);
                if (stream.Length > FingerprintPartBytes)
                {
                    stream.Seek(Math.Max(FingerprintPartBytes, stream.Length - FingerprintPartBytes), SeekOrigin.Begin);
                    read = ReadPart(stream, buffer);
                    sha.TransformBlock(buffer, 0, read, null, 0);
                }
                sha.TransformFinalBlock(new byte[0], 0, 0);
                fingerprint = BitConverter.ToString(sha.Hash).Replace("-", "");
            }
            fingerprints[key] = fingerprint;
            return fingerprint;
        }

        private static int ReadPart(Stream stream, byte[] buffer)
        {
            int total = 0;
            int read;
            while (total < buffer.Length && (read = stream.Read(buffer, total, buffer.Length - total)) > 0)
            {
                total += read;
            }
            return total;
        }

        /// <summary>Every count by fingerprint; empty when there are none or user.db cannot be read.</summary>
        internal static Dictionary<string, int> Load()
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (SQLiteConnection connection = Open())
                {
                    EnsureTable(connection);
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT FILE_HASH, COUNT FROM " + Table;
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                counts[reader.GetString(0)] = Convert.ToInt32(reader.GetValue(1));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the re-analysis counts from " + DbConn.DBFile, ex);
            }
            return counts;
        }

        /// <summary>This recording's count in what Load returned; 0 without a count or when it cannot be read.</summary>
        internal static int CountOf(Dictionary<string, int> counts, string file)
        {
            if (counts.Count == 0)
            {
                return 0;
            }
            try
            {
                int count;
                return counts.TryGetValue(Fingerprint(file), out count) ? count : 0;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _log.Warn("Could not read " + file + " for its re-analysis count", ex);
                return 0;
            }
        }

        /// <summary>One more re-analysis of this recording. A failure is logged: the analysis itself is done.</summary>
        internal static void Add(string file, string user)
        {
            try
            {
                string fingerprint = Fingerprint(file);
                using (SQLiteConnection connection = Open())
                {
                    EnsureTable(connection);
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO " + Table + " (FILE_HASH, FILE_NAME, COUNT, LAST_TIME, LAST_USER) " +
                            "VALUES (@hash, @name, 1, @time, @user) " +
                            "ON CONFLICT(FILE_HASH) DO UPDATE SET COUNT = COUNT + 1, FILE_NAME = @name, LAST_TIME = @time, LAST_USER = @user";
                        cmd.Parameters.AddWithValue("@hash", fingerprint);
                        cmd.Parameters.AddWithValue("@name", Path.GetFileName(file));
                        cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@user", user ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("Could not count the re-analysis of " + file + " in " + DbConn.DBFile, ex);
            }
        }

        private static SQLiteConnection Open()
        {
            SQLiteConnection connection = new SQLiteConnection("Data Source=" + DbConn.DBFile);
            connection.Open();
            return connection;
        }

        private static void EnsureTable(SQLiteConnection connection)
        {
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS " + Table +
                    " (FILE_HASH TEXT PRIMARY KEY, FILE_NAME TEXT, COUNT INTEGER NOT NULL DEFAULT 0, LAST_TIME TEXT, LAST_USER TEXT)";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
