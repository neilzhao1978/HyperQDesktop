using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using GemBox.Spreadsheet;

namespace PrintPlugin
{
    /// <summary>
    /// Draws the report workbook's printed pages as images for the print job (打印, 保存PDF,
    /// AutoPrint, the report CLIs), with Free Spire.XLS (..\libs\spire). GemBox.Spreadsheet
    /// still writes the report; until 2026-11-03 it also drew the pages, through WPF, and its
    /// text did not come out in 宋体 on every PC. Spire draws with GDI+.
    /// The report is first loaded with GemBox and set to 宋体 throughout (ReportFont), so an
    /// older report or template prints in 宋体 too; Spire then draws that copy.
    /// The Stress and Rest plugins carry the same file.
    /// </summary>
    internal static class ReportPages
    {
        private const float DPI = 200f;

        internal static List<Image> Render(string filePath)
        {
            ExcelFile report;
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                report = ExcelFile.Load(stream, LoadOptions.XlsxDefault);
            }
            ReportFont.Apply(report);

            var pages = new List<Image>();
            using (var xlsx = new MemoryStream())
            {
                report.Save(xlsx, SaveOptions.XlsxDefault);
                xlsx.Position = 0;
                var workbook = new Spire.Xls.Workbook();
                workbook.LoadFromStream(xlsx);
                foreach (Image rendered in workbook.SaveAsImage(DPI, DPI))
                {
                    using (rendered)
                    {
                        // Re-drawn onto a plain 24bpp white bitmap: some PDF printer drivers
                        // mishandle other pixel formats, producing broken output.
                        var page = new Bitmap(rendered.Width, rendered.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(page))
                        {
                            g.Clear(Color.White);
                            g.DrawImage(rendered, 0, 0, rendered.Width, rendered.Height);
                        }
                        pages.Add(page);
                    }
                }
                workbook.Dispose();
            }
            return pages;
        }
    }
}
