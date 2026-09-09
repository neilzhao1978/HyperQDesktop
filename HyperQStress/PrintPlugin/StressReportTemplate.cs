using GemBox.Spreadsheet;
using System;

namespace PrintPlugin
{
    /// <summary>
    /// One flavour of the Stress report template. A site can have either of them installed
    /// as Templates\Sprint_template.xlsx, so nothing here keys off the file name - the
    /// flavour is recognised from the indicator labels the sheet itself carries:
    ///
    ///   Legacy ("Sprint_template_old.xlsx") - indicator rows 14-20, leads in D..O, names
    ///           in column C, no exam-info header, and the first two rows are
    ///           阳性导联 / 临界导联 (taken from the engine's per-lead status).
    ///   Graded ("Sprint_template.xlsx")      - exam-info header, indicator rows 16-22,
    ///           leads in C..N, names in column B, and the first two rows are labelled
    ///           第一等级关注导联 / 第二等级关注导联 - filled with the same two lead sets,
    ///           only under different names.
    ///
    /// A null cell address means "this flavour has no such field" - the writers skip it.
    /// </summary>
    public sealed class StressReportTemplate
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(StressReportTemplate));

        // Indicator row names. The first two differ per flavour; the rest are shared.
        public const string POSITIVE_LEAD_NAME = "阳性导联";
        public const string CRITICAL_LEAD_NAME = "临界导联";
        public const string LEVEL1_LEAD_NAME = "第一等级关注导联";
        public const string LEVEL2_LEAD_NAME = "第二等级关注导联";
        private const string WAVE_TYPE_NAME = "高频QRS时间-强度曲线(波形)";
        private const string RELATIVE_DECREASE_NAME = "相对下降值(%)";
        private const string ABSOLUTE_DECREASE_NAME = "绝对下降值(μV)";
        private const string INIT_VOLTAGE_NAME = "初始电压(μV)";
        private const string NOISY_LEAD_NAME = "噪音导联";

        // Where to look for the label that tells the two flavours apart (legacy keeps it in
        // C14, the graded template in B16); scanned with slack so a shifted row still matches.
        private static readonly string[] LABEL_COLUMNS = { "A", "B", "C" };
        private const int LABEL_SCAN_FIRST_ROW = 10;
        private const int LABEL_SCAN_LAST_ROW = 30;

        // Title
        public string TitleCell { get; private set; }
        public string ReportTitle { get; private set; }

        // Patient information / exam info
        public string PatientNameCell { get; private set; }
        public string PatientGenderCell { get; private set; }
        public string PatientAgeCell { get; private set; }
        public string PatientIdCell { get; private set; }
        public string OutpatientNoCell { get; private set; }
        public string InpatientNoCell { get; private set; }
        public string DepartmentCell { get; private set; }
        public string PatientHeightCell { get; private set; }
        public string PatientWeightCell { get; private set; }
        public string PatientBmiCell { get; private set; }
        public string TestProtocolCell { get; private set; }
        public string MedicationCell { get; private set; }
        public string ExamTimeCell { get; private set; }

        // Test parameters
        public string RestingHrCell { get; private set; }
        public string MaxHrCell { get; private set; }
        public string MaxHrRatioCell { get; private set; }
        public string ExerciseDurationCell { get; private set; }
        public string HighFreqQrsDurationCell { get; private set; }
        public string InitVoltageCell { get; private set; }
        public string MaxVoltageCell { get; private set; }

        // Lead-data table
        public int LeadTableStartRow { get; private set; }
        public string[] LeadTableCols { get; private set; }
        public string[] IndicatorNames { get; private set; }

        // Conclusions
        public string StConclusionCell { get; private set; }
        public string FinalConclusionCell { get; private set; }

        /// <summary>
        /// true  - the first two indicator rows are labelled 第一等级/第二等级关注导联;
        /// false - they are labelled 阳性导联/临界导联.
        /// Only the labels differ: both flavours list the same two sets of leads
        /// (RMS status Positive and BSPGraph.SignificantReductionLeads).
        /// </summary>
        public bool GradedLeadLevels { get; private set; }

        static StressReportTemplate()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        private StressReportTemplate()
        {
        }

        public static readonly StressReportTemplate Legacy = new StressReportTemplate
        {
            PatientNameCell = "C2",
            PatientGenderCell = "E2",
            PatientAgeCell = "G2",
            PatientHeightCell = "I2",
            PatientWeightCell = "L2",
            PatientBmiCell = "O2",
            MedicationCell = "D3",

            RestingHrCell = "D6",
            MaxHrCell = "D8",
            MaxHrRatioCell = "J8",
            ExerciseDurationCell = "D9",
            HighFreqQrsDurationCell = "D10",
            InitVoltageCell = "D11",
            MaxVoltageCell = "D12",

            LeadTableStartRow = 14,
            LeadTableCols = new[] { "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O" },
            IndicatorNames = new[]
            {
                POSITIVE_LEAD_NAME,
                CRITICAL_LEAD_NAME,
                WAVE_TYPE_NAME,
                RELATIVE_DECREASE_NAME,
                ABSOLUTE_DECREASE_NAME,
                INIT_VOLTAGE_NAME,
                NOISY_LEAD_NAME
            },

            StConclusionCell = "A23",
            FinalConclusionCell = "A26",

            GradedLeadLevels = false
        };

        public static readonly StressReportTemplate Graded = new StressReportTemplate
        {
            TitleCell = "A1",
            ReportTitle = "高频QRS检查与分析报告（Stress）",

            PatientNameCell = "B2",
            PatientGenderCell = "D2",
            PatientAgeCell = "F2",
            PatientIdCell = "H2",
            OutpatientNoCell = "K2",
            InpatientNoCell = "N2",
            DepartmentCell = "B3",
            PatientHeightCell = "D3",
            PatientWeightCell = "G3",
            PatientBmiCell = "J3",
            TestProtocolCell = "N3",
            MedicationCell = "C4",
            ExamTimeCell = "J27",

            RestingHrCell = "C8",
            MaxHrCell = "C10",
            MaxHrRatioCell = "I10",
            ExerciseDurationCell = "C11",
            HighFreqQrsDurationCell = "C12",
            InitVoltageCell = "C13",
            MaxVoltageCell = "C14",

            LeadTableStartRow = 16,
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },
            IndicatorNames = new[]
            {
                LEVEL1_LEAD_NAME,
                LEVEL2_LEAD_NAME,
                WAVE_TYPE_NAME,
                RELATIVE_DECREASE_NAME,
                ABSOLUTE_DECREASE_NAME,
                INIT_VOLTAGE_NAME,
                NOISY_LEAD_NAME
            },

            StConclusionCell = "A25",    // 1、ECG运动负荷试验检测结论
            FinalConclusionCell = "H25", // 2、高频QRS运动负荷试验检测结论

            GradedLeadLevels = true
        };

        /// <summary>
        /// Recognises the flavour of a template - or of a report exported from one, which
        /// keeps the same labels - from its indicator rows.
        /// </summary>
        public static StressReportTemplate Detect(ExcelWorksheet ws)
        {
            for (int row = LABEL_SCAN_FIRST_ROW; row <= LABEL_SCAN_LAST_ROW; row++)
            {
                foreach (string column in LABEL_COLUMNS)
                {
                    string label = GetText(ws, column + row);
                    if (label.Length == 0) continue;

                    if (label.StartsWith(LEVEL1_LEAD_NAME, StringComparison.Ordinal))
                        return Graded;
                    if (label.StartsWith(POSITIVE_LEAD_NAME, StringComparison.Ordinal))
                        return Legacy;
                }
            }

            _log.Warn("Report sheet carries neither a 第一等级关注导联 nor a 阳性导联 row; assuming the current template");
            return Graded;
        }

        public static StressReportTemplate ForFile(string filePath)
        {
            try
            {
                ExcelFile wb = ExcelFile.Load(filePath);
                return Detect(wb.Worksheets[0]);
            }
            catch (Exception ex)
            {
                _log.Error($"Could not read report template {filePath}; assuming the current template", ex);
                return Graded;
            }
        }

        private static string GetText(ExcelWorksheet ws, string address)
        {
            object value = ws.Cells[address].Value;
            return value == null ? string.Empty : value.ToString().Trim();
        }
    }
}
