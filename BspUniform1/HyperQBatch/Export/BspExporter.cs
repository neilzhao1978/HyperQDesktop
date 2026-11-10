using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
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
    /// Writes one row per _bsp into a copy of the template, in one of two ways:
    /// - by the chosen columns: the header is written again with only those columns, in the
    ///   template's order and in its layout (two rows: a group's name merged over its chosen
    ///   leads, the leads under it), with the template's styles and widths; a value that looks
    ///   like a number is written as a number (except 姓名 and 测试时间);
    /// - 保持模板格式 (keepFormat): the template's sheet stays as it is (header, merges, notes,
    ///   widths) and every column is written under it as text, as the model gives it
    ///   (ExportCatalog.KeepFormatText: 7分36秒, 90.00%, 290s, nan, …).
    /// Files that could not be read, and cells that could not be computed, are listed on a
    /// second sheet 导出问题 and returned to the caller.
    /// </summary>
    internal static class BspExporter
    {
        public const string ProblemSheet = "导出问题";

        public static ExportResult Run(ExportLayout layout, IList<ExportColumn> columns, bool keepFormat, IList<BspFile> files,
            string outputFile, Action<int, string> progress, Func<bool> cancelled)
        {
            ExportResult result = new ExportResult { Files = files.Count };
            IWorkbook workbook;
            using (MemoryStream template = new MemoryStream(layout.TemplateBytes))
            {
                workbook = new XSSFWorkbook(template);
            }
            ISheet sheet = workbook.GetSheetAt(0);
            if (keepFormat)
            {
                columns = layout.Columns.ToList();
                ClearBelowHeader(sheet, layout.HeaderRows);
            }
            // Where each value goes, and the column's own style for its data cells.
            int[] target = new int[columns.Count];
            ICellStyle[] dataStyles = new ICellStyle[columns.Count];
            for (int c = 0; c < columns.Count; c++)
            {
                target[c] = keepFormat ? columns[c].TemplateIndex : c;
                dataStyles[c] = sheet.GetColumnStyle(columns[c].TemplateIndex);
            }
            if (!keepFormat)
            {
                WriteHeader(sheet, layout, columns);
            }

            int nextRow = layout.HeaderRows;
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

                IRow row = sheet.CreateRow(nextRow++);
                result.Rows++;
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
                    ICell cell = row.CreateCell(target[c]);
                    if (dataStyles[c] != null)
                    {
                        cell.CellStyle = dataStyles[c];
                    }
                    if (keepFormat)
                    {
                        SetText(cell, ExportCatalog.KeepFormatText(layout.Kind, column, value));
                    }
                    else
                    {
                        SetCell(cell, value, ExportCatalog.IsText(column.Header));
                    }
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
            BatchLog.Info(string.Format("Export ({0}{1}) to {2}: {3} row(s) of {4} file(s), {5} skipped, {6} with empty cells{7}",
                layout.Kind, keepFormat ? ", template format" : ", " + columns.Count + " column(s)", outputFile, result.Rows, files.Count,
                result.SkippedFiles, result.PartialFiles, result.Cancelled ? ", stopped" : ""));
            return result;
        }

        /// <summary>The template's own rows under the header (sample or pre-formatted rows) go.</summary>
        private static void ClearBelowHeader(ISheet sheet, int headerRows)
        {
            for (int r = sheet.LastRowNum; r >= headerRows; r--)
            {
                IRow old = sheet.GetRow(r);
                if (old != null)
                {
                    sheet.RemoveRow(old);
                }
            }
        }

        /// <summary>The header again, with the chosen columns only, in the template's layout.</summary>
        private static void WriteHeader(ISheet sheet, ExportLayout layout, IList<ExportColumn> columns)
        {
            int rows = layout.HeaderRows;
            IRow[] templateRows = Enumerable.Range(0, rows).Select(sheet.GetRow).ToArray();
            int templateColumns = templateRows.Where(r => r != null).Select(r => (int)r.LastCellNum).DefaultIfEmpty(0).Max();
            ICellStyle[,] styles = new ICellStyle[rows, columns.Count];
            int[] widths = new int[columns.Count];
            for (int c = 0; c < columns.Count; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    styles[r, c] = templateRows[r]?.GetCell(columns[c].TemplateIndex)?.CellStyle;
                }
                widths[c] = sheet.GetColumnWidth(columns[c].TemplateIndex);
            }
            float[] heights = templateRows.Select(r => r?.HeightInPoints ?? sheet.DefaultRowHeightInPoints).ToArray();

            // The template's notes, merges and rows go; the header is then written again.
            foreach (IRow row in templateRows.Where(r => r != null))
            {
                foreach (ICell cell in row.Cells.Where(c => c.CellComment != null).ToList())
                {
                    cell.RemoveCellComment();
                }
            }
            for (int m = sheet.NumMergedRegions - 1; m >= 0; m--)
            {
                sheet.RemoveMergedRegion(m);
            }
            ClearBelowHeader(sheet, 0);

            IRow[] header = new IRow[rows];
            for (int r = 0; r < rows; r++)
            {
                header[r] = sheet.CreateRow(r);
                header[r].HeightInPoints = heights[r];
            }
            for (int c = 0; c < columns.Count; c++)
            {
                ExportColumn column = columns[c];
                for (int r = 0; r < rows; r++)
                {
                    ICell cell = header[r].CreateCell(c);
                    if (styles[r, c] != null)
                    {
                        cell.CellStyle = styles[r, c];
                    }
                }
                if (rows == 1)
                {
                    header[0].GetCell(c).SetCellValue(column.Header);
                }
                else if (column.HasLead)
                {
                    bool firstOfRun = c == 0 || columns[c - 1].Group != column.Group;
                    if (firstOfRun)
                    {
                        header[0].GetCell(c).SetCellValue(column.Measure);
                    }
                    header[1].GetCell(c).SetCellValue(ExportLeads.Label(column.Lead));
                }
                else
                {
                    header[0].GetCell(c).SetCellValue(column.Header);
                }
                sheet.SetColumnWidth(c, widths[c]);
            }
            // A group's name over its chosen leads.
            if (rows == 2)
            {
                int start = 0;
                for (int c = 1; c <= columns.Count; c++)
                {
                    bool runEnds = c == columns.Count || columns[c].Group != columns[start].Group || !columns[c].HasLead;
                    if (runEnds)
                    {
                        if (columns[start].HasLead && c - 1 > start)
                        {
                            sheet.AddMergedRegion(new CellRangeAddress(0, 0, start, c - 1));
                        }
                        start = c;
                    }
                }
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
                SetText(cell, text);
            }
        }

        private static void SetText(ICell cell, string text)
        {
            text = text ?? "";
            // Excel holds at most 32767 characters in a cell.
            cell.SetCellValue(text.Length > 32767 ? text.Substring(0, 32767) : text);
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
