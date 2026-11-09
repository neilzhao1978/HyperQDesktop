using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GemBox.Spreadsheet;
using System.Globalization;

namespace PrintPlugin
{
    public sealed class StressExcelReportImporter : IStressReportReader
    {
        // The exam-information fields of the report format, per layout (see IStressReportFactory).
        private readonly Func<StressReportTemplate, IReadOnlyList<ReportField>> _examInfoFields;

        static StressExcelReportImporter()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public StressExcelReportImporter(Func<StressReportTemplate, IReadOnlyList<ReportField>> examInfoFields)
        {
            _examInfoFields = examInfoFields;
        }

        public StressImportResult ImportFromExcel(string filePath, int worksheetIndex = 0)
        {
            var wb = ExcelFile.Load(filePath);
            var ws = wb.Worksheets[worksheetIndex];

            // A saved report keeps the labels of the template it was exported from, so the
            // layout is recognised from the sheet rather than from the installed template.
            var layout = StressReportTemplate.Detect(ws);

            var patient = ReadPatient(ws, layout);
            var items = ReadDataItems(ws, layout);

            return new StressImportResult
            {
                PatientData = patient,
                DataItems = items,
                Template = layout
            };
        }

        private PatientData ReadPatient(ExcelWorksheet ws, StressReportTemplate layout)
        {
            var p = new PatientData
            {
                Name = GetCellString(ws, layout.PatientNameCell),
                Gender = GetCellString(ws, layout.PatientGenderCell),
                Age = GetCellInt(ws, layout.PatientAgeCell),
                Height = GetCellFloat(ws, layout.PatientHeightCell),
                Weight = GetCellFloat(ws, layout.PatientWeightCell),
                BMI = GetCellFloat(ws, layout.PatientBmiCell),
                MedName = GetCellString(ws, layout.MedicationCell),

                RestingHeartRate = GetCellInt(ws, layout.RestingHrCell),
                MaxHeartRate = GetCellInt(ws, layout.MaxHrCell),
                MaxHeartRateRatio = GetCellPercentAsDouble(ws, layout.MaxHrRatioCell),
                ExerciseDuration = GetCellDurationSeconds(ws, layout.ExerciseDurationCell),
                HighFreqQRSDuration = GetCellInt(ws, layout.HighFreqQrsDurationCell),
                MaxVoltage = GetCellFloat(ws, layout.MaxVoltageCell),

                STAnalysisResult = GetCellString(ws, layout.StConclusionCell),
                FinalAnalysisConclusion = GetCellString(ws, layout.FinalConclusionCell),
                Recommendations = GetCellString(ws, layout.RecommendationsCell),

                // Not exported; leave defaults
                TargetHeartRate = 0,
                MinInitVoltage = GetCellFloat(ws, layout.InitVoltageCell), // Not exported; leave default
                QRSAnalysisResult = null,
                RiskLevel = null,
                STFlag = null
            };

            // The exam information as it was printed, so edits made on the form come back.
            // Not the hospital of an older layout, whose cell is the whole title, and not BMI,
            // which is recalculated.
            if (_examInfoFields != null)
            {
                foreach (ReportField field in _examInfoFields(layout))
                {
                    if (field.IsCalculated) continue;
                    if (field.Key == ExamInfoField.HospitalName && layout.HospitalCell == null) continue;
                    p.SetExamInfo(field.Key, GetCellString(ws, field.Cell));
                }
            }

            return p;
        }

        private List<DataItem> ReadDataItems(ExcelWorksheet ws, StressReportTemplate layout)
        {
            var list = new List<DataItem>();

            // One row per indicator, in template order, starting at LeadTableStartRow.
            // A row whose 12 lead cells are all blank is still kept: an indicator with no
            // hits (no positive lead, no noisy lead, ...) has to stay in the grid.
            //
            // The names come from the layout rather than from the sheet's own label column:
            // the graded template spells its first two rows out in full ("第一等级关注导联
            // （相对下降>50%，绝对下降>1μV）", over two lines), which is not what the
            // on-screen grid should show.
            for (int index = 0; index < layout.IndicatorNames.Length; index++)
            {
                int row = layout.LeadTableStartRow + index;
                string name = layout.IndicatorNames[index];
                string[] cols = layout.LeadTableCols;

                // Read 12-lead values
                string i = GetCellString(ws, cols[0] + row);
                string ii = GetCellString(ws, cols[1] + row);
                string iii = GetCellString(ws, cols[2] + row);
                string avr = GetCellString(ws, cols[3] + row);
                string avl = GetCellString(ws, cols[4] + row);
                string avf = GetCellString(ws, cols[5] + row);
                string v1 = GetCellString(ws, cols[6] + row);
                string v2 = GetCellString(ws, cols[7] + row);
                string v3 = GetCellString(ws, cols[8] + row);
                string v4 = GetCellString(ws, cols[9] + row);
                string v5 = GetCellString(ws, cols[10] + row);
                string v6 = GetCellString(ws, cols[11] + row);

                var di = new DataItem(name, i, ii, iii, avr, avl, avf, v1, v2, v3, v4, v5, v6);
                list.Add(di);
            }

            return list;
        }

        /* ====================== Helpers ====================== */

        private static string GetCellString(ExcelWorksheet ws, string address)
        {
            if (string.IsNullOrEmpty(address))
                return string.Empty;

            var cell = ws.Cells[address];
            if (cell?.Value == null)
                return string.Empty;

            object v = cell.Value;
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

        private static int GetCellInt(ExcelWorksheet ws, string address)
        {
            if (string.IsNullOrEmpty(address)) return 0;

            var cell = ws.Cells[address];
            object v = cell?.Value;
            if (v == null) return 0;

            if (v is int i) return i;
            if (v is double d) return (int)Math.Round(d);
            if (v is float f) return (int)Math.Round(f);

            if (int.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed))
                return parsed;

            return 0;
        }

        private static float GetCellFloat(ExcelWorksheet ws, string address)
        {
            if (string.IsNullOrEmpty(address)) return 0f;

            var cell = ws.Cells[address];
            object v = cell?.Value;
            if (v == null) return 0f;

            if (v is float f) return f;
            if (v is double d) return (float)d;
            if (v is int i) return i;

            if (float.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out float parsed))
                return parsed;

            return 0f;
        }

        private static double GetCellPercentAsDouble(ExcelWorksheet ws, string address)
        {
            if (string.IsNullOrEmpty(address)) return 0.0;

            var cell = ws.Cells[address];
            object v = cell?.Value;
            if (v == null) return 0.0;

            // Numeric: if 0..1 treat as fraction, if 1..100 treat as percent points.
            if (v is double d)
                return d > 1.0 && d <= 100.0 ? d / 100.0 : d;
            if (v is float f)
                return f > 1.0f && f <= 100.0f ? f / 100.0 : f;
            if (v is int i)
                return i > 1 && i <= 100 ? i / 100.0 : i;

            // String: handle "75%", "75.00 %", "0.75"
            string s = Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(s)) return 0.0;

            bool hasPercent = s.Contains("%");
            s = s.Replace("%", "").Trim();

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsed))
            {
                if (hasPercent) return parsed / 100.0;
                // If no percent sign but looks like 0..100, assume percent points when >1
                return parsed > 1.0 && parsed <= 100.0 ? parsed / 100.0 : parsed;
            }

            return 0.0;
        }

        private static int GetCellDurationSeconds(ExcelWorksheet ws, string address)
        {
            if (string.IsNullOrEmpty(address)) return 0;

            var cell = ws.Cells[address];
            object v = cell?.Value;
            if (v == null) return 0;

            // If numeric, treat as seconds.
            if (v is int i) return i;
            if (v is double d) return (int)Math.Round(d);
            if (v is float f) return (int)Math.Round(f);

            string s = Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(s)) return 0;

            // Try to parse common time formats: "m:ss", "mm:ss", "h:mm:ss"
            var parts = s.Split(':');
            if (parts.Length == 2)
            {
                if (int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) &&
                    int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sec))
                {
                    if (m < 0 || sec < 0) return 0;
                    return m * 60 + sec;
                }
            }
            else if (parts.Length == 3)
            {
                if (int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int h) &&
                    int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) &&
                    int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sec))
                {
                    if (h < 0 || m < 0 || sec < 0) return 0;
                    return h * 3600 + m * 60 + sec;
                }
            }

            // Fallback: try as seconds number in string
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds))
                return seconds;

            return 0;
        }

        public sealed class StressImportResult
        {
            public PatientData PatientData { get; set; }
            public List<DataItem> DataItems { get; set; }

            /// <summary>The layout the report turned out to be in.</summary>
            public StressReportTemplate Template { get; set; }
        }
    }
}
