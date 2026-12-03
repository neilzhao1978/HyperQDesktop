using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace BspUniform1
{
    /// <summary>
    /// The logo the analyzers print in the top-left corner of their reports, kept in user.db as
    /// the single row of table report_logo(ID, SHOW_LOGO, IMAGE, UPDATED_AT):
    ///   SHOW_LOGO 0      the reports print no logo;
    ///   SHOW_LOGO 1      IMAGE (PNG) when set, else the analyzers' own Templates\report_logo.png.
    /// No table or no row means no logo: a site turns it on here. The print plugins read the
    /// row read-only (PrintPlugin\ReportLogo.cs), so keep the table name and columns stable.
    /// 设置 → 数据管理 → 报告 LOGO (ReportLogoEditor) edits it.
    /// </summary>
    internal static class ReportLogoStore
    {
        internal const string Table = "report_logo";

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportLogoStore));

        // A larger picture is refused before decoding; a wider one is scaled down to this width.
        internal const long MaximumSourceBytes = 20L * 1024 * 1024;
        private const int MaximumWidth = 1200;

        internal sealed class LogoSetting
        {
            internal bool Show;
            // PNG bytes of the site's own logo, or null for the analyzers' logo.
            internal byte[] Image;
        }

        internal static LogoSetting Load(string databaseFile)
        {
            var setting = new LogoSetting();
            using (SQLiteConnection connection = Open(databaseFile))
            {
                if (!HasTable(connection))
                {
                    return setting;
                }
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT SHOW_LOGO, IMAGE FROM " + Table + " WHERE ID = 1";
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            setting.Show = !reader.IsDBNull(0) && Convert.ToInt32(reader.GetValue(0)) != 0;
                            setting.Image = reader.IsDBNull(1) ? null : (byte[])reader.GetValue(1);
                        }
                    }
                }
            }
            return setting;
        }

        internal static void Save(string databaseFile, LogoSetting setting)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            {
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS " + Table +
                        " (ID INTEGER PRIMARY KEY, SHOW_LOGO INTEGER NOT NULL DEFAULT 0, IMAGE BLOB, UPDATED_AT TEXT)";
                    cmd.ExecuteNonQuery();
                }
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "INSERT OR REPLACE INTO " + Table +
                        " (ID, SHOW_LOGO, IMAGE, UPDATED_AT) VALUES (1, @show, @image, @updated)";
                    cmd.Parameters.AddWithValue("@show", setting.Show ? 1 : 0);
                    cmd.Parameters.Add("@image", System.Data.DbType.Binary).Value = (object)setting.Image ?? DBNull.Value;
                    cmd.Parameters.AddWithValue("@updated", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// A picture file (PNG, JPEG, BMP, GIF) as PNG, scaled down to MaximumWidth when wider.
        /// Transparency is kept. Throws InvalidDataException with a message for the user.
        /// </summary>
        internal static byte[] ReadAsPng(string fileName)
        {
            long length = new FileInfo(fileName).Length;
            if (length == 0 || length > MaximumSourceBytes)
            {
                throw new InvalidDataException(UserManagementResources.Get("LogoTooLarge"));
            }
            try
            {
                using (var stream = new MemoryStream(File.ReadAllBytes(fileName), false))
                using (Image source = Image.FromStream(stream, true, true))
                {
                    int width = Math.Min(source.Width, MaximumWidth);
                    int height = Math.Max(1, (int)Math.Round(source.Height * (width / (double)source.Width)));
                    using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.Clear(Color.Transparent);
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.DrawImage(source, 0, 0, width, height);
                        }
                        using (var output = new MemoryStream())
                        {
                            bitmap.Save(output, ImageFormat.Png);
                            return output.ToArray();
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("LogoInvalid"), ex);
            }
            catch (OutOfMemoryException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("LogoInvalid"), ex);
            }
        }

        internal static Image CreatePreview(byte[] png)
        {
            using (var stream = new MemoryStream(png, false))
            using (Image image = Image.FromStream(stream))
            {
                // Detached from the stream, so nothing stays locked or disposed under the preview.
                return new Bitmap(image);
            }
        }

        // The report logo is off by default (2026-12-02). Until 2026-11-05 the editor started
        // with 在报告上显示 LOGO ticked, so any save from then stored SHOW_LOGO 1 with the default
        // logo, and the box still opened ticked. Once per user.db (catalog_seed records it), such
        // a row is switched off. A row with the site's own picture is a deliberate choice and is
        // kept, and a site that turns the default logo on again afterwards keeps it on.
        private const string LogoOffSeed = "REPORT_LOGO_DEFAULT_OFF";

        internal static void HideDefaultLogoOnce(string databaseFile)
        {
            if (!File.Exists(databaseFile) || new FileInfo(databaseFile).Length == 0)
            {
                return;
            }
            try
            {
                using (SQLiteConnection connection = Open(databaseFile))
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS catalog_seed(NAME TEXT PRIMARY KEY)";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "SELECT count(*) FROM catalog_seed WHERE NAME = @name";
                    cmd.Parameters.AddWithValue("@name", LogoOffSeed);
                    bool done = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    cmd.Parameters.Clear();
                    if (done)
                    {
                        return;
                    }
                    int changed = 0;
                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        cmd.Transaction = transaction;
                        if (HasTable(connection))
                        {
                            cmd.CommandText = "UPDATE " + Table + " SET SHOW_LOGO = 0, UPDATED_AT = @updated" +
                                " WHERE ID = 1 AND SHOW_LOGO <> 0 AND IMAGE IS NULL";
                            cmd.Parameters.AddWithValue("@updated", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            changed = cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }
                        cmd.CommandText = "INSERT INTO catalog_seed(NAME) VALUES (@name)";
                        cmd.Parameters.AddWithValue("@name", LogoOffSeed);
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    _log.Info(changed > 0
                        ? "Report logo: the default logo was switched off (now off by default)"
                        : "Report logo: nothing to switch off");
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Report logo: could not apply the off-by-default change to " + databaseFile, ex);
            }
        }

        private static bool HasTable(SQLiteConnection connection)
        {
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = @name";
                cmd.Parameters.AddWithValue("@name", Table);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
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
