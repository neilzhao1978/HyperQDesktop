using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace HyperQBatch.Export
{
    /// <summary>A file that could not be exported, or was exported with some cells empty.</summary>
    internal sealed class ExportProblem
    {
        public string File;
        public bool Skipped;             // true: no row for this file
        public string Message;
    }

    internal sealed class ExportResult
    {
        public int Rows;
        public int Files;
        public bool Cancelled;
        public readonly List<ExportProblem> Problems = new List<ExportProblem>();
        public int SkippedFiles => Problems.Count(p => p.Skipped);
        public int PartialFiles => Problems.Count(p => !p.Skipped);
    }

    /// <summary>
    /// Writes one row per _bsp into a copy of the template: the header row keeps the template's
    /// text, style and width of every chosen column, in the template's order, and the rest of the
    /// template's columns are left out. A value that looks like a number is written as a number
    /// (except 姓名 and 测试时间). Files that could not be read, and cells that could not be
    /// computed, are listed on a second sheet 导出问题 and returned to the caller.
    /// </summary>
    internal static class BspExporter
    {
        public const string ProblemSheet = "导出问题";

        public static ExportResult Run(ExportLayout layout, IList<ExportColumn> columns, IList<BspFile> files, string outputFile,
            Action<int, string> progress, Func<bool> cancelled)
        {
            ExportResult result = new ExportResult { Files = files.Count };
            IWorkbook workbook;
            using (MemoryStream template = new MemoryStream(layout.TemplateBytes))
            {
                workbook = new XSSFWorkbook(template);
            }
            ISheet sheet = workbook.GetSheetAt(0);
            WriteHeader(sheet, columns);

            for (int i = 0; i < files.Count; i++)
            {
                if (cancelled())
                {
                    result.Cancelled = true;
                    break;
                }
                BspFile file = files[i];
                progress(i, file.DisplayName);
                BspSource source;
                try
                {
                    source = BspSource.Open(file.Path, layout.Kind);
                }
                catch (Exception ex)
                {
                    string message = Innermost(ex);
                    BatchLog.Error("Export: cannot read " + file.Path, ex);
                    result.Problems.Add(new ExportProblem { File = file.DisplayName, Skipped = true, Message = "无法读取，未导出：" + message });
                    continue;
                }

                IRow row = sheet.CreateRow(++result.Rows);
                Dictionary<string, List<string>> failures = new Dictionary<string, List<string>>();
                for (int c = 0; c < columns.Count; c++)
                {
                    ExportColumn column = columns[c];
                    object value;
                    try
                    {
                        value = column.Value(source);
                    }
                    catch (Exception ex)
                    {
                        string message = Innermost(ex);
                        List<string> headers;
                        if (!failures.TryGetValue(message, out headers))
                        {
                            headers = new List<string>();
                            failures.Add(message, headers);
                            BatchLog.Warn("Export: " + file.Path + ": " + column.Header + ": " + ex);
                        }
                        headers.Add(column.Header);
                        continue;
                    }
                    SetCell(row.CreateCell(c), value, ExportCatalog.IsText(column.Header));
                }
                foreach (KeyValuePair<string, List<string>> failure in failures)
                {
                    List<string> headers = failure.Value;
                    string names = string.Join("、", headers.Take(4)) + (headers.Count > 4 ? " 等 " + headers.Count + " 列" : "");
                    result.Problems.Add(new ExportProblem { File = file.DisplayName, Message = names + " 无法计算，单元格留空：" + failure.Key });
                }
            }
            progress(files.Count, "");

            if (result.Problems.Count > 0)
            {
                WriteProblems(workbook, result.Problems);
            }
            using (MemoryStream output = new MemoryStream())
            {
                workbook.Write(output);
                File.WriteAllBytes(outputFile, output.ToArray());
            }
            BatchLog.Info(string.Format("Export ({0}) to {1}: {2} row(s) of {3} file(s), {4} skipped, {5} with empty cells{6}",
                layout.Kind, outputFile, result.Rows, files.Count, result.SkippedFiles, result.PartialFiles, result.Cancelled ? ", stopped" : ""));
            return result;
        }

        private static void WriteHeader(ISheet sheet, IList<ExportColumn> columns)
        {
            IRow templateRow = sheet.GetRow(0);
            int templateColumns = templateRow == null ? 0 : templateRow.LastCellNum;
            ICellStyle[] styles = new ICellStyle[columns.Count];
            int[] widths = new int[columns.Count];
            for (int c = 0; c < columns.Count; c++)
            {
                styles[c] = templateRow?.GetCell(columns[c].TemplateIndex)?.CellStyle;
                widths[c] = sheet.GetColumnWidth(columns[c].TemplateIndex);
            }
            float height = templateRow?.HeightInPoints ?? sheet.DefaultRowHeightInPoints;

            // The template's rows go (the header and its pre-formatted empty rows), then the
            // header is written again with the chosen columns only.
            for (int r = sheet.LastRowNum; r >= 0; r--)
            {
                IRow old = sheet.GetRow(r);
                if (old != null)
                {
                    sheet.RemoveRow(old);
                }
            }
            IRow header = sheet.CreateRow(0);
            header.HeightInPoints = height;
            for (int c = 0; c < columns.Count; c++)
            {
                ICell cell = header.CreateCell(c);
                cell.SetCellValue(columns[c].Header);
                if (styles[c] != null)
                {
                    cell.CellStyle = styles[c];
                }
                sheet.SetColumnWidth(c, widths[c]);
            }
            int defaultWidth = sheet.DefaultColumnWidth * 256;
            for (int c = columns.Count; c < templateColumns; c++)
            {
                sheet.SetColumnWidth(c, defaultWidth);
            }
        }

        private static void SetCell(ICell cell, object value, bool asText)
        {
            string text = value == null ? "" : Convert.ToString(value, CultureInfo.CurrentCulture);
            double number;
            if (!asText && text.Length > 0
                && (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out number)
                    || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                && !double.IsNaN(number) && !double.IsInfinity(number))
            {
                cell.SetCellValue(number);
            }
            else
            {
                // Excel holds at most 32767 characters in a cell.
                cell.SetCellValue(text.Length > 32767 ? text.Substring(0, 32767) : text);
            }
        }

        private static void WriteProblems(IWorkbook workbook, List<ExportProblem> problems)
        {
            ISheet sheet = workbook.CreateSheet(ProblemSheet);
            IRow header = sheet.CreateRow(0);
            header.CreateCell(0).SetCellValue("文件");
            header.CreateCell(1).SetCellValue("结果");
            header.CreateCell(2).SetCellValue("问题");
            for (int i = 0; i < problems.Count; i++)
            {
                IRow row = sheet.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(problems[i].File);
                row.CreateCell(1).SetCellValue(problems[i].Skipped ? "未导出" : "部分列为空");
                row.CreateCell(2).SetCellValue(problems[i].Message);
            }
            sheet.SetColumnWidth(0, 50 * 256);
            sheet.SetColumnWidth(1, 12 * 256);
            sheet.SetColumnWidth(2, 100 * 256);
        }

        public static string Innermost(Exception ex)
        {
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
            }
            return ex.Message;
        }
    }
}
