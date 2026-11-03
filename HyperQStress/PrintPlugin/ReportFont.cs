using System;
using System.Drawing.Text;
using System.Linq;
using GemBox.Spreadsheet;

namespace PrintPlugin
{
    /// <summary>
    /// The report prints in 宋体 (SimSun), whatever fonts the template carries. GemBox draws the
    /// report pages of the PDF, and it does not read fonts the way Excel shows them: a template
    /// font marked as a theme font printed in Calibri, with the Chinese falling back to the
    /// system font. So every used cell of every sheet, and every character of rich text, is
    /// set to 宋体 before the report is written and again before it is drawn.
    /// The text still needs SimSun on the PC: when it is missing (Windows outside the zh-CN
    /// locale without the Chinese supplemental fonts) a warning is logged once, because the
    /// pages then print in a substitute font or as boxes.
    /// The Stress and Rest plugins carry the same file.
    /// </summary>
    internal static class ReportFont
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportFont));

        internal const string NAME = "宋体";
        private static bool _checked;

        internal static void Apply(ExcelFile workbook)
        {
            WarnIfMissing();
            foreach (ExcelWorksheet sheet in workbook.Worksheets)
            {
                CellRange used = sheet.GetUsedCellRange(true);
                if (used == null) continue;
                for (int row = used.FirstRowIndex; row <= used.LastRowIndex; row++)
                {
                    for (int column = used.FirstColumnIndex; column <= used.LastColumnIndex; column++)
                    {
                        ExcelCell cell = sheet.Cells[row, column];
                        cell.Style.Font.Name = NAME;
                        // Rich text keeps a font per character run, over the cell's own font.
                        if (cell.Value is string text && text.Length > 0 && string.IsNullOrEmpty(cell.Formula))
                        {
                            cell.GetCharacters(0, text.Length).Font.Name = NAME;
                        }
                    }
                }
            }
        }

        // Once per process: is SimSun installed (by its English or its Chinese name)?
        private static void WarnIfMissing()
        {
            if (_checked) return;
            _checked = true;
            try
            {
                using (var fonts = new InstalledFontCollection())
                {
                    bool installed = fonts.Families.Any(f => f.Name == "SimSun" || f.Name == NAME);
                    if (!installed)
                    {
                        _log.Warn("Font SimSun (宋体) is not installed on this PC; the report pages print in a substitute font. " +
                                  "Install the Chinese (Simplified) supplemental fonts (Settings > Apps > Optional features).");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not check for the SimSun font", ex);
            }
        }
    }
}
