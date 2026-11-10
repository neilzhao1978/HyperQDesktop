using System;
using System.Data;
using System.Data.SQLite;

namespace BspUniform1
{
    internal static class UserManagementData
    {
        internal const string ImagePathColumn = "ImagePath";

        // 登录名: what the user types at login (unique, case-insensitive). 用户名 stays the
        // table's key and is the name shown: on reports, signatures, the login record, the
        // analyzers' 操作人员 list.
        internal const string LoginNameColumn = "登录名";
        internal const int MaxLoginNameLength = 32;
        private const string LoginNameIndex = "user_login_name";

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(UserManagementData));

        /// <summary>
        /// Adds 登录名 to an older user table and gives every user without one their 用户名, so
        /// existing accounts log in as before; then makes 登录名 unique, ignoring case. Safe to run
        /// again. Returns how many users were given a login name.
        /// </summary>
        internal static int EnsureLoginNameColumn(SQLiteConnection connection)
        {
            if (!HasColumn(connection, LoginNameColumn))
            {
                using (var command = new SQLiteCommand(
                    "ALTER TABLE [user] ADD COLUMN [" + LoginNameColumn + "] TEXT NOT NULL DEFAULT ''", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            int filled;
            using (var command = new SQLiteCommand(
                "UPDATE [user] SET [" + LoginNameColumn + "] = TRIM(用户名) WHERE [" + LoginNameColumn + "] IS NULL OR TRIM([" + LoginNameColumn + "]) = ''",
                connection))
            {
                filled = command.ExecuteNonQuery();
            }
            if (filled > 0)
            {
                _log.Info(filled + " user(s) given their user name as login name");
            }
            try
            {
                using (var command = new SQLiteCommand(
                    "CREATE UNIQUE INDEX IF NOT EXISTS [" + LoginNameIndex + "] ON [user]([" + LoginNameColumn + "] COLLATE NOCASE)", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            catch (SQLiteException ex)
            {
                // Two older user names that differ only in case: logins still work for the first;
                // the user editor shows the clash, and the index is made once it is resolved.
                _log.Warn("Login names are not unique (ignoring case); fix them in 用户管理", ex);
            }
            return filled;
        }

        private static bool HasColumn(SQLiteConnection connection, string column)
        {
            using (var command = new SQLiteCommand("PRAGMA table_info([user])", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), column, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        internal static void EnsureImagePathColumn(SQLiteConnection connection)
        {
            bool exists = false;
            using (var command = new SQLiteCommand("PRAGMA table_info([user])", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    exists |= string.Equals(reader["name"].ToString(), ImagePathColumn,
                        StringComparison.OrdinalIgnoreCase);
                }
            }

            if (!exists)
            {
                using (var command = new SQLiteCommand(
                    "ALTER TABLE [user] ADD COLUMN [ImagePath] TEXT NOT NULL DEFAULT ''", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static SQLiteDataAdapter CreateAdapter(SQLiteConnection connection)
        {
            var adapter = new SQLiteDataAdapter("SELECT 用户名, " + LoginNameColumn + ", 密码, 角色, ImagePath FROM [user]", connection);
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            adapter.AcceptChangesDuringUpdate = false;
            SQLiteCommand insert;
            SQLiteCommand update;
            SQLiteCommand delete;
            using (var builder = new SQLiteCommandBuilder(adapter))
            {
                // The builder owns its generated commands and clears them when disposed.
                insert = (SQLiteCommand)builder.GetInsertCommand().Clone();
                update = (SQLiteCommand)builder.GetUpdateCommand().Clone();
                delete = (SQLiteCommand)builder.GetDeleteCommand().Clone();
            }
            adapter.InsertCommand = insert;
            adapter.UpdateCommand = update;
            adapter.DeleteCommand = delete;
            return adapter;
        }

        // Without a login name: a new user logs in with their user name, an existing one keeps theirs.
        internal static void SaveUser(DataTable table, SQLiteDataAdapter adapter, DataRow existingRow,
            string name, string password, string role, bool imageChanged, byte[] imageBytes, UserImageStore imageStore)
        {
            SaveUser(table, adapter, existingRow, name, null, password, role, imageChanged, imageBytes, imageStore);
        }

        internal static void SaveUser(DataTable table, SQLiteDataAdapter adapter, DataRow existingRow,
            string name, string loginName, string password, string role, bool imageChanged, byte[] imageBytes, UserImageStore imageStore)
        {
            DataRow row = existingRow ?? table.NewRow();
            if (string.IsNullOrWhiteSpace(loginName))
            {
                string kept = existingRow == null ? "" : Convert.ToString(existingRow[LoginNameColumn]).Trim();
                loginName = kept.Length > 0 ? kept : name;
            }
            string oldPath = existingRow == null ? "" : row[ImagePathColumn].ToString();
            string newPath = null;
            try
            {
                if (imageChanged && imageBytes != null)
                {
                    newPath = imageStore.Save(imageBytes);
                }

                row.BeginEdit();
                row["用户名"] = name.Trim();
                row[LoginNameColumn] = loginName.Trim();
                // Empty password boxes preserve an existing password.
                if (existingRow == null || password.Length > 0)
                {
                    row["密码"] = password;
                }
                row["角色"] = role;
                row[ImagePathColumn] = imageChanged ? newPath ?? "" : oldPath;
                row.EndEdit();
                if (existingRow == null)
                {
                    table.Rows.Add(row);
                }

                adapter.Update(new[] { row });
                row.AcceptChanges();
            }
            catch
            {
                row.CancelEdit();
                if (row.RowState != DataRowState.Detached)
                {
                    row.RejectChanges();
                }
                imageStore.TryDelete(newPath);
                throw;
            }

            if (imageChanged)
            {
                DeleteUnusedImage(table, imageStore, oldPath);
            }
        }

        internal static void DeleteUnusedImage(DataTable table, UserImageStore store, string path)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted &&
                    string.Equals(row[ImagePathColumn].ToString(), path, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
            store.TryDelete(path);
        }
    }
}
