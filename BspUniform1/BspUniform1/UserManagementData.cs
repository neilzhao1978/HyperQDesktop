using System;
using System.Data;
using System.Data.SQLite;

namespace BspUniform1
{
    internal static class UserManagementData
    {
        internal const string ImagePathColumn = "ImagePath";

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
            var adapter = new SQLiteDataAdapter("SELECT 用户名, 密码, 角色, ImagePath FROM [user]", connection);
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

        internal static void SaveUser(DataTable table, SQLiteDataAdapter adapter, DataRow existingRow,
            string name, string password, string role, bool imageChanged, byte[] imageBytes, UserImageStore imageStore)
        {
            DataRow row = existingRow ?? table.NewRow();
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
