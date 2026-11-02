using GemBox.Spreadsheet;
using System;
using System.Drawing;
using System.IO;

namespace PrintPlugin
{
    // The product logo (毕胜普 HyperQ) in the top-left corner of the printed report, over the
    // first two rows - the hospital name and the report title, both centred across the whole
    // sheet, so the corner is free. The picture is Templates\report_logo.png next to the
    // report template, so a site can swap it without a new build; without the file the
    // report has no logo, as before. The Stress and Rest plugins carry the same file.
    internal static class ReportLogo
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportLogo));

        internal const string FILE_NAME = "report_logo.png";

        // The logo's width as a share of the sheet's width: both templates are fitted to one
        // page but at very different scales (Stress about 43 %, Rest 95 %), so a size in
        // points would print the Rest logo twice as large.
        private const double WIDTH_SHARE = 0.13;
        private const double INSET = 4;             // points, from the sheet's top-left corner

        /// <summary>Places the logo; false when there is no logo file or it cannot be placed.</summary>
        internal static bool Place(ExcelWorksheet ws, string templatePath)
        {
            string file = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(templatePath)) ?? string.Empty, FILE_NAME);
            if (!File.Exists(file))
            {
                _log.Info("No report logo (" + file + "); the report is printed without one");
                return false;
            }
            try
            {
                byte[] png = File.ReadAllBytes(file);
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
    }
}
