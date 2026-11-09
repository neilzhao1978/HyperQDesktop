using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace PrintPlugin
{
    /// <summary>
    /// The launcher's users (table user(用户名, 密码, 角色, ImagePath) in its user.db, see
    /// LauncherDatabase), for picking the 操作人员 of a Sprint_WH or Rprint_WH report, each with the
    /// signature image the launcher's 用户管理 stores for them: ImagePath is relative to the
    /// folder of user.db (UserImages\...), a transparent PNG or, from older launchers, a JPEG.
    /// Read-only; passwords are never read. The same file is in both print plugins.
    /// </summary>
    internal static class LauncherUsers
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(LauncherUsers));

        // The launcher keeps them under 100 KB; anything much larger is not one of its images.
        private const long MAXIMUM_IMAGE_BYTES = 2 * 1024 * 1024;

        internal sealed class User
        {
            public string Name;
            // PNG or JPEG bytes, or null when the user has no usable signature.
            public byte[] Signature;
        }

        /// <summary>The users in name order; empty (logged) when there is no database or table.</summary>
        public static List<User> Load()
        {
            List<User> users = new List<User>();
            string databaseFile = LauncherDatabase.Find();
            if (databaseFile == null)
            {
                return users;
            }
            try
            {
                using (SQLiteConnection connection = LauncherDatabase.OpenReadOnly(databaseFile))
                {
                    if (!LauncherDatabase.HasTable(connection, "user"))
                    {
                        _log.Info("No user table in " + databaseFile);
                        return users;
                    }
                    bool hasImages = HasColumn(connection, "user", "ImagePath");
                    string directory = Path.GetDirectoryName(Path.GetFullPath(databaseFile));
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = hasImages
                            ? "SELECT 用户名, ImagePath FROM [user] ORDER BY 用户名"
                            : "SELECT 用户名, '' FROM [user] ORDER BY 用户名";
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader.IsDBNull(0) ? "" : Convert.ToString(reader.GetValue(0)).Trim();
                                if (name.Length == 0) continue;
                                string imagePath = reader.IsDBNull(1) ? "" : Convert.ToString(reader.GetValue(1)).Trim();
                                users.Add(new User { Name = name, Signature = ReadSignature(directory, imagePath, name) });
                            }
                        }
                    }
                }
                _log.Info(users.Count + " users read from " + databaseFile);
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the users from " + databaseFile, ex);
            }
            return users;
        }

        private static bool HasColumn(SQLiteConnection connection, string table, string column)
        {
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info([" + table + "])";
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (string.Equals(Convert.ToString(reader["name"]), column, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // The stored image, if it is a PNG or JPEG of reasonable size; null otherwise (logged).
        private static byte[] ReadSignature(string directory, string imagePath, string user)
        {
            if (imagePath.Length == 0) return null;
            string path = Path.GetFullPath(Path.Combine(directory, imagePath));
            try
            {
                FileInfo file = new FileInfo(path);
                if (!file.Exists || file.Length == 0 || file.Length > MAXIMUM_IMAGE_BYTES)
                {
                    _log.Warn("Signature image " + path + " of '" + user + "' is missing or too large");
                    return null;
                }
                byte[] bytes = File.ReadAllBytes(path);
                bool png = bytes.Length > 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;
                bool jpeg = bytes.Length > 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;
                if (!png && !jpeg)
                {
                    _log.Warn("Signature image " + path + " of '" + user + "' is neither PNG nor JPEG");
                    return null;
                }
                return bytes;
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the signature image " + path + " of '" + user + "'", ex);
                return null;
            }
        }
    }
}
