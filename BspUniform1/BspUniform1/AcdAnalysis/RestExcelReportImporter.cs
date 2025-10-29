using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BspUniform1.AcdAnalysis
{
    public sealed class RestExcelReportImporter
    {
        // Mirror the exporter’s ranges.
        private static readonly string[] DataItemNames =
        {
            "HFMI", "一级关注", "二级关注", "峰值电压(μV)", "高频QRS波形", "噪声导联"
        };

        // NOTE: These values mirror your ExportToExcel code.
        // If your template changes, adjust these two constants to match the new grid location.
        private const int ItemStartRow = 10; // 0-based row (Excel row 11).
        private const int ItemStartCol = 2;  // 0-based col (A=0,B=1,C=2).

        public RestExcelReportImporter()
        {
            // If you use the free version; otherwise set your key as appropriate.
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public RestImportResult ImportFromExcel(string filePath, int worksheetIndex = 0)
        {
            var workbook = ExcelFile.Load(filePath);
            var ws = workbook.Worksheets[worksheetIndex];

            var patient = ReadPatient(ws);
            var items = ReadDataItems(ws);

            return new RestImportResult
            {
                Patient = patient,
                DataItems = items
            };
        }

        private RestPatientData ReadPatient(ExcelWorksheet ws)
        {
            var p = new RestPatientData();

            // Single-value fields
            p.Name = GetCellString(ws, "B2");
            p.Gender = GetCellString(ws, "D2");
            p.Age = GetCellInt(ws, "F2");
            p.Height = GetCellFloat(ws, "H2");
            p.Weight = GetCellFloat(ws, "K2");
            p.BMI = GetCellFloat(ws, "N2");

            var med = GetCellString(ws, "C3");
            p.MedName = string.Equals(med, "无", StringComparison.OrdinalIgnoreCase) ? null : med;

            // Main indicators (row 7)
            p.RestingHeartRate = GetCellInt(ws, "B7");
            p.HighFreqQRSDuration = GetCellInt(ws, "C7");
            p.PeakVoltageMax = GetCellString(ws, "E7");
            p.PeakVoltageMin = GetCellString(ws, "G7");
            p.PeakVoltageAvg12 = GetCellString(ws, "I7");
            p.PeakVoltageAvgLimb = GetCellString(ws, "K7");
            p.PeakVoltageAvgChest = GetCellString(ws, "M7");
            p.VoltageRatioLimbChest = GetCellString(ws, "O7");

            // Text areas
            p.ECGAnalysisResult = GetCellString(ws, "A19");
            p.FinalAnalysisConclusion = GetCellString(ws, "A22");

            // Not written by exporter; remains null unless you have them elsewhere.
            p.QRSAnalysisResult = null;
            p.RiskLevel = null;
            p.ECGFlag = null;
            p.EcgReport = GetCellString(ws, "A19"); 

            return p;
        }

        private List<DataItem> ReadDataItems(ExcelWorksheet ws)
        {
            var list = new List<DataItem>();

            // The exporter writes 12 values per row in this order:
            // I, II, III, aVR, aVL, aVF, V1, V2, V3, V4, V5, V6
            for (int n = 0; n < DataItemNames.Length; n++)
            {
                int row = ItemStartRow + n;

                string i = GetCellString(ws, row, ItemStartCol + 0);
                string ii = GetCellString(ws, row, ItemStartCol + 1);
                string iii = GetCellString(ws, row, ItemStartCol + 2);
                string avr = GetCellString(ws, row, ItemStartCol + 3);
                string avl = GetCellString(ws, row, ItemStartCol + 4);
                string avf = GetCellString(ws, row, ItemStartCol + 5);
                string v1 = GetCellString(ws, row, ItemStartCol + 6);
                string v2 = GetCellString(ws, row, ItemStartCol + 7);
                string v3 = GetCellString(ws, row, ItemStartCol + 8);
                string v4 = GetCellString(ws, row, ItemStartCol + 9);
                string v5 = GetCellString(ws, row, ItemStartCol + 10);
                string v6 = GetCellString(ws, row, ItemStartCol + 11);

                var item = new DataItem(
                    DataItemNames[n],
                    i, ii, iii, avr, avl, avf,
                    v1, v2, v3, v4, v5, v6
                );

                list.Add(item);
            }

            return list;
        }

        // ---------------- Helpers ----------------

        private static string GetCellString(ExcelWorksheet ws, string address)
            => ConvertCellToString(ws.Cells[address]);

        private static int GetCellInt(ExcelWorksheet ws, string address)
            => ConvertCellToInt(ws.Cells[address]);

        private static float GetCellFloat(ExcelWorksheet ws, string address)
            => ConvertCellToFloat(ws.Cells[address]);

        private static string GetCellString(ExcelWorksheet ws, int row, int col)
            => ConvertCellToString(ws.Cells[row, col]);

        private static string ConvertCellToString(ExcelCell cell)
        {
            object v = cell?.Value;
            if (v == null)
                return string.Empty;

            switch (v)
            {
                case string s:
                    return s.Trim();
                case DateTime dt:
                    return dt.ToString(CultureInfo.InvariantCulture);
                case bool b:
                    return b ? "TRUE" : "FALSE";
                default:
                    return Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            }
        }

        private static int ConvertCellToInt(ExcelCell cell)
        {
            object v = cell?.Value;
            if (v == null) return 0;

            if (v is double d)
                return (int)Math.Round(d);

            if (v is float f)
                return (int)Math.Round(f);

            if (v is int i)
                return i;

            if (int.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed))
                return parsed;

            // Fallback
            return 0;
        }

        private static float ConvertCellToFloat(ExcelCell cell)
        {
            object v = cell?.Value;
            if (v == null) return 0f;

            if (v is double d)
                return (float)d;

            if (v is float f)
                return f;

            if (v is int i)
                return i;

            if (float.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out float parsed))
                return parsed;

            // Fallback
            return 0f;
        }

        // Result container
        public sealed class RestImportResult
        {
            public RestPatientData Patient { get; set; }
            public List<DataItem> DataItems { get; set; }
        }
    }
}
