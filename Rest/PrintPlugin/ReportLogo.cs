using GemBox.Spreadsheet;
using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;

namespace PrintPlugin
{
    // The logo in the top-left corner of the printed report, over the first two rows - the
    // hospital name and the report title, both centred across the whole sheet, so the corner
    // is free. Which logo: the launcher's 设置 → 数据管理 → 报告 LOGO, kept in its user.db as
    // the row of table report_logo (SHOW_LOGO 1 = print it; IMAGE = the site's own PNG).
    // Without that row, or if it cannot be read, the report has no logo. With no picture in
    // the row it is Templates\report_logo.png next to the report template (the 毕胜普 HyperQ
    // logo), and without that file the report has no logo either.
    // The Stress and Rest plugins carry the same file.
    internal static class ReportLogo
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportLogo));

        internal const string FILE_NAME = "report_logo.png";
        private const string LOGO_TABLE = "report_logo";

        // The logo's width as a share of the sheet's width: both templates are fitted to one
        // page but at very different scales (Stress about 43 %, Rest 95 %), so a size in
        // points would print the Rest logo twice as large.
        private const double WIDTH_SHARE = 0.13;
        private const double INSET = 4;             // points, from the sheet's top-left corner

        /// <summary>Places the logo; false when there is none (or it is switched off) or it cannot be placed.</summary>
        internal static bool Place(ExcelWorksheet ws, string templatePath)
        {
            bool show;
            byte[] custom;
            ReadLauncherSetting(out show, out custom);
            if (!show)
            {
                _log.Info("No report logo: it is off in the launcher's settings, or not set");
                return false;
            }
            string file = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(templatePath)) ?? string.Empty, FILE_NAME);
            if (custom == null && !File.Exists(file))
            {
                _log.Info("No report logo (" + file + "); the report is printed without one");
                return false;
            }
            if (custom != null)
            {
                file = "the launcher's custom logo";
            }
            try
            {
                byte[] png = custom ?? File.ReadAllBytes(file);
                double aspect;
                using (MemoryStream stream = new MemoryStream(png, false))
                using (Image image = Image.FromStream(stream))
                {
                    aspect = image.Width / (double)image.Height;
                }

                double sheetWidth = 0;
                int lastColumn = ws.GetUsedCellRange(true).LastColumnIndex;
                for (int column = 0; column <= lastColumn; column++)
                {
                    sheetWidth += ws.Columns[column].GetWidth(LengthUnit.Point);
                }
                // Within the band of the first two rows, centred in it vertically.
                double band = ws.Rows[0].GetHeight(LengthUnit.Point) + ws.Rows[1].GetHeight(LengthUnit.Point);
                double height = Math.Min(sheetWidth * WIDTH_SHARE / aspect, band - 2 * INSET);
                double width = height * aspect;
                AnchorCell anchor = new AnchorCell(ws.Columns[0], ws.Rows[0], INSET, (band - height) / 2, LengthUnit.Point);
                ws.Pictures.Add(new MemoryStream(png, false), ExcelPictureFormat.Png, anchor, width, height, LengthUnit.Point);
                return true;
            }
            catch (Exception ex)
            {
                _log.Warn("Could not place the report logo " + file, ex);
                return false;
            }
        }

        // The launcher's choice (read-only): show stays false, so no logo, when there is no user.db,
        // no report_logo row, or it cannot be read.
        private static void ReadLauncherSetting(out bool show, out byte[] custom)
        {
            show = false;
            custom = null;
            string databaseFile = LauncherDatabase.Find();
            if (databaseFile == null)
            {
                return;
            }
            try
            {
                using (SQLiteConnection connection = LauncherDatabase.OpenReadOnly(databaseFile))
                {
                    if (!LauncherDatabase.HasTable(connection, LOGO_TABLE))
                    {
                        return;
                    }
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT SHOW_LOGO, IMAGE FROM " + LOGO_TABLE + " WHERE ID = 1";
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                show = !reader.IsDBNull(0) && Convert.ToInt32(reader.GetValue(0)) != 0;
                                custom = reader.IsDBNull(1) ? null : (byte[])reader.GetValue(1);
                                if (custom != null && custom.Length == 0)
                                {
                                    custom = null;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the report logo setting from " + databaseFile + "; the report has no logo", ex);
                show = false;
                custom = null;
            }
        }
    }
}
