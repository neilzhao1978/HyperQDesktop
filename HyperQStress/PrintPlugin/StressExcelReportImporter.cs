using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GemBox.Spreadsheet;
using System.Globalization;

namespace PrintPlugin
{
    public sealed class StressExcelReportImporter
    {
        /* ====================================================== */
        /*  Worksheet address constants (match exporter)          */
        /* ====================================================== */

        private const string CELL_PATIENT_NAME = "C2";
        private const string CELL_PATIENT_GENDER = "E2";
        private const string CELL_PATIENT_AGE = "G2";
        private const string CELL_PATIENT_HEIGHT = "I2";
        private const string CELL_PATIENT_WEIGHT = "L2";
        private const string CELL_PATIENT_BMI = "O2";
        private const string CELL_PATIENT_MEDICATION = "D3";

        // Test parameters
        private const string CELL_RESTING_HR = "D6";
        private const string CELL_MAX_HR = "D8";
        private const string CELL_MAX_HR_RATIO = "J8";
        private const string CELL_EXERCISE_DURATION = "D9";
        private const string CELL_HIGH_FREQ_QRS_DURATION = "D10";
        private const string CELL_INIT_VOLTAGE = "D11";
        private const string CELL_MAX_VOLTAGE = "D12";
        // If Target HR is present elsewhere, please specify row/column!

        // Lead-data table (first data row):
        private const int LEAD_TABLE_START_ROW = 14; // row index in template (1-based)
        private static readonly string[] LEAD_TABLE_COLS =
            { "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O" };

        // Analysis results / conclusions:
        private const string CELL_CONCLUSION_TITLE = "A21"; // just the word "结论："
        private const string CELL_CONCLUSION_VAL = "A23"; // conclusion result field
        private const string CELL_SPORTS_TEST = "B21"; // first report text
        private const string CELL_ST_ANALYSIS_RESULT = "B25"; // (if you want, adjust as needed)
        private const string CELL_FINAL_CONCLUSION = "A26"; // (if you want, adjust as needed)

        private const string COL_NAME = "C";


        static StressExcelReportImporter()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public StressImportResult ImportFromExcel(string filePath, int worksheetIndex = 0)
        {
            var wb = ExcelFile.Load(filePath);
            var ws = wb.Worksheets[worksheetIndex];

            var patient = ReadPatient(ws);
            var items = ReadDataItems(ws);

            return new StressImportResult
            {
                PatientData = patient,
                DataItems = items
            };
        }

        private PatientData ReadPatient(ExcelWorksheet ws)
        {
            var p = new PatientData
            {
                Name = GetCellString(ws, CELL_PATIENT_NAME),
                Gender = GetCellString(ws, CELL_PATIENT_GENDER),
                Age = GetCellInt(ws, CELL_PATIENT_AGE),
                Height = GetCellFloat(ws, CELL_PATIENT_HEIGHT),
                Weight = GetCellFloat(ws, CELL_PATIENT_WEIGHT),
                BMI = GetCellFloat(ws, CELL_PATIENT_BMI),
                MedName = GetCellString(ws, CELL_PATIENT_MEDICATION),

                RestingHeartRate = GetCellInt(ws, CELL_RESTING_HR),
                MaxHeartRate = GetCellInt(ws, CELL_MAX_HR),
                MaxHeartRateRatio = GetCellPercentAsDouble(ws, CELL_MAX_HR_RATIO),
                ExerciseDuration = GetCellDurationSeconds(ws, CELL_EXERCISE_DURATION),
                HighFreqQRSDuration = GetCellInt(ws, CELL_HIGH_FREQ_QRS_DURATION),
                MaxVoltage = GetCellFloat(ws, CELL_MAX_VOLTAGE),

                STAnalysisResult = GetCellString(ws, CELL_CONCLUSION_VAL),
                FinalAnalysisConclusion = GetCellString(ws, CELL_FINAL_CONCLUSION),

                // Not exported; leave defaults
                TargetHeartRate = 0,
                MinInitVoltage = GetCellFloat(ws, CELL_INIT_VOLTAGE), // Not exported; leave default
                QRSAnalysisResult = null,
                RiskLevel = null,
                STFlag = null
            };

            return p;
        }

        private List<DataItem> ReadDataItems(ExcelWorksheet ws)
        {
            var list = new List<DataItem>();

            // Iterate downward from LEAD_TABLE_START_ROW until a fully empty row is encountered.
            // A row is considered empty if both the name cell and all 12 lead cells are blank.
            int row = LEAD_TABLE_START_ROW;
            int safetyCounter = 0;
            const int SafetyMax = 7; // guard against infinite loops

            while (safetyCounter++ < SafetyMax)
            {
                string name = GetCellString(ws, COL_NAME + row);

                // Read 12-lead values
                string i = GetCellString(ws, LEAD_TABLE_COLS[0] + row);
                string ii = GetCellString(ws, LEAD_TABLE_COLS[1] + row);
                string iii = GetCellString(ws, LEAD_TABLE_COLS[2] + row);
                string avr = GetCellString(ws, LEAD_TABLE_COLS[3] + row);
                string avl = GetCellString(ws, LEAD_TABLE_COLS[4] + row);
                string avf = GetCellString(ws, LEAD_TABLE_COLS[5] + row);
                string v1 = GetCellString(ws, LEAD_TABLE_COLS[6] + row);
                string v2 = GetCellString(ws, LEAD_TABLE_COLS[7] + row);
                string v3 = GetCellString(ws, LEAD_TABLE_COLS[8] + row);
                string v4 = GetCellString(ws, LEAD_TABLE_COLS[9] + row);
                string v5 = GetCellString(ws, LEAD_TABLE_COLS[10] + row);
                string v6 = GetCellString(ws, LEAD_TABLE_COLS[11] + row);

                bool isAllLeadEmpty =
                    string.IsNullOrWhiteSpace(i) &&
                    string.IsNullOrWhiteSpace(ii) &&
                    string.IsNullOrWhiteSpace(iii) &&
                    string.IsNullOrWhiteSpace(avr) &&
                    string.IsNullOrWhiteSpace(avl) &&
                    string.IsNullOrWhiteSpace(avf) &&
                    string.IsNullOrWhiteSpace(v1) &&
                    string.IsNullOrWhiteSpace(v2) &&
                    string.IsNullOrWhiteSpace(v3) &&
                    string.IsNullOrWhiteSpace(v4) &&
                    string.IsNullOrWhiteSpace(v5) &&
                    string.IsNullOrWhiteSpace(v6);

                // Stop at first fully empty row (name + all 12 lead values empty).
                if (string.IsNullOrWhiteSpace(name) && isAllLeadEmpty)
                    break;

                // If name is blank but lead values exist, provide an empty string (DataItem requires a name).
                if (name == null) name = string.Empty;

                var di = new DataItem(name, i, ii, iii, avr, avl, avf, v1, v2, v3, v4, v5, v6);
                list.Add(di);

                row++;
            }

            return list;
        }

        /* ====================== Helpers ====================== */

        private static string GetCellString(ExcelWorksheet ws, string address)
        {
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
        }
    }
}
