using GemBox.Spreadsheet;
using System;

namespace PrintPlugin
{
    /// <summary>
    /// One flavour of the Stress report template. A site can have any of them installed
    /// as Templates\Sprint_template.xlsx, so nothing here keys off the file name - the
    /// flavour is recognised from the sheet itself, primarily from the column the
    /// "12导联" lead header sits in, which is what the whole table geometry follows:
    ///
    ///   Legacy ("Sprint_template_old.xlsx") - no exam-info header, lead header in B13,
    ///           indicator names in column C, rows 14-20, leads in D..O, conclusions
    ///           stacked in column A (A23 / A26).
    ///   Graded  - exam-info header, lead header merged over A15:B15, indicator names in
    ///           column B, rows 16-22, leads in C..N; its first two indicator rows are
    ///           labelled 第一等级关注导联 / 第二等级关注导联, row 3 carries the units in
    ///           their own cells (身高：| cm), and the two conclusions sit side by side
    ///           at A25 / H25.
    ///   Previous - same geometry as Graded, but the first two indicator rows are back to
    ///           阳性导联 / 临界导联, row 3 carries the units inside the captions
    ///           (身高(cm)：), which shifts the weight/BMI value cells one column left, and
    ///           the second conclusion moved to G25. The hospital name is written into the
    ///           A1 title ("<医院>  高频QRS检查与分析报告（Stress）").
    ///   Current (2026-10-26) - the template installed now: A1 holds the hospital name on
    ///           its own and the report title moved to its own row 2; the exam info is
    ///           regrouped (row 3 姓名/性别/年龄, row 4 申请科室/门诊号/住院号/病床号/运动方案,
    ///           row 5 身高/体重/BMI, row 6 用药) with no ID field and a new 病床号; and
    ///           everything from the parameter table down is one row lower than Previous
    ///           (parameters 9-15, lead header A16, indicators 17-23, conclusions A26 / G26,
    ///           检查时间 J28, 检查医生 N28).
    ///
    ///   SprintWH (2026-11-08) - Templates\Sprint_WH_template.xlsx, the 武汉 customer's report
    ///           (format Sprint_WH; from the zhulihua branch): A1 the hospital, A2 the title
    ///           高频QRS运动负荷检查报告; row 3 姓名/性别/年龄/门诊号/住院号/申请科室, row 4
    ///           身高/体重/BMI/运动方案, row 5 用药 (no ID, no 病床号); parameters 9-15, lead
    ///           header A16, indicators 17-23; the conclusions stacked (A26 ECG, A28 高频QRS),
    ///           3、建议 in A30, and row 31 操作人员 / 报告医师 / 检查时间.
    ///
    /// Graded and Previous only differ in a handful of addresses; they are told apart by
    /// the label of the first indicator row. Current and SprintWH are recognised first, by
    /// the report title in A2 - every older flavour has 姓名： there.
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

        // The header of the lead table. Its column tells the two geometries apart (legacy
        // keeps it in B13, the newer templates merged over A15:B15); the row right below it
        // is the first indicator row, whose label separates Graded from Current.
        private const string LEAD_HEADER_NAME = "12导联";

        // The current template has the report title on its own row 2 (A1 is the hospital).
        private const string REPORT_TITLE_PREFIX = "高频QRS检查与分析报告";
        // SprintWH's title in A2.
        private const string WH_REPORT_TITLE_PREFIX = "高频QRS运动负荷检查报告";
        private const string REPORT_TITLE_ROW2_CELL = "A2";
        private const int LABEL_SCAN_FIRST_ROW = 10;
        private const int LABEL_SCAN_LAST_ROW = 30;

        /// <summary>Layout name, for logging.</summary>
        public string Name { get; private set; }

        // Title. Older flavours prefix the hospital name to the title in TitleCell; the
        // current one has a cell of its own for it (HospitalCell) and a fixed title row.
        public string TitleCell { get; private set; }
        public string ReportTitle { get; private set; }
        public string HospitalCell { get; private set; }

        // Patient information / exam info
        public string PatientNameCell { get; private set; }
        public string PatientGenderCell { get; private set; }
        public string PatientAgeCell { get; private set; }
        public string PatientIdCell { get; private set; }
        public string OutpatientNoCell { get; private set; }
        public string InpatientNoCell { get; private set; }
        public string BedNoCell { get; private set; }
        public string DepartmentCell { get; private set; }
        public string PatientHeightCell { get; private set; }
        public string PatientWeightCell { get; private set; }
        public string PatientBmiCell { get; private set; }
        public string TestProtocolCell { get; private set; }
        public string MedicationCell { get; private set; }
        public string ExamTimeCell { get; private set; }
        public string DoctorCell { get; private set; }
        public string OperatorCell { get; private set; }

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
        public string RecommendationsCell { get; private set; }

        static StressReportTemplate()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        private StressReportTemplate()
        {
        }

        public static readonly StressReportTemplate Legacy = new StressReportTemplate
        {
            Name = "Legacy",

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
            FinalConclusionCell = "A26"
        };

        public static readonly StressReportTemplate Graded = new StressReportTemplate
        {
            Name = "Graded",

            TitleCell = "A1",
            ReportTitle = "高频QRS检查与分析报告（Stress）",

            PatientNameCell = "B2",
            PatientGenderCell = "D2",
            PatientAgeCell = "F2",
            PatientIdCell = "H2",
            OutpatientNoCell = "K2",
            InpatientNoCell = "N2",
            DepartmentCell = "B3",
            PatientHeightCell = "D3",  // caption 身高： C3, unit cell E3
            PatientWeightCell = "G3",  // caption 体重： F3, unit cell H3
            PatientBmiCell = "J3",     // caption BMI:  I3, unit cell K3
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

            StConclusionCell = "A25",    // caption A24 1、ECG运动负荷试验检测结论
            FinalConclusionCell = "H25"  // caption H24 2、高频QRS运动负荷试验检测结论
        };

        public static readonly StressReportTemplate Previous = new StressReportTemplate
        {
            Name = "Previous",

            TitleCell = "A1",
            ReportTitle = "高频QRS检查与分析报告（Stress）",

            PatientNameCell = "B2",
            PatientGenderCell = "D2",
            PatientAgeCell = "F2",
            PatientIdCell = "H2",
            OutpatientNoCell = "K2",
            InpatientNoCell = "N2",
            DepartmentCell = "B3",
            PatientHeightCell = "D3",  // caption 身高(cm)： C3
            PatientWeightCell = "F3",  // caption 体重(kg)： E3
            PatientBmiCell = "I3",     // caption BMI(kg/m2)： G3:H3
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
                POSITIVE_LEAD_NAME,
                CRITICAL_LEAD_NAME,
                WAVE_TYPE_NAME,
                RELATIVE_DECREASE_NAME,
                ABSOLUTE_DECREASE_NAME,
                INIT_VOLTAGE_NAME,
                NOISY_LEAD_NAME
            },

            StConclusionCell = "A25",    // caption A24 1、ECG运动负荷试验检测结论
            FinalConclusionCell = "G25"  // caption G24 2、高频QRS运动负荷试验检测结论
        };

        public static readonly StressReportTemplate Current = new StressReportTemplate
        {
            Name = "Current",

            HospitalCell = "A1",         // A1:O1, the hospital name alone; title fixed in A2

            PatientNameCell = "B3",      // caption 姓名： A3
            PatientGenderCell = "D3",    // caption 性别： C3
            PatientAgeCell = "G3",       // caption 年龄： F3
            DepartmentCell = "B4",       // caption 申请科室： A4
            OutpatientNoCell = "D4",     // caption 门诊号： C4
            InpatientNoCell = "G4",      // caption 住院号: F4
            BedNoCell = "J4",            // caption 病床号: I4
            TestProtocolCell = "M4",     // caption 运动方案： L4
            PatientHeightCell = "B5",    // caption 身高(cm)： A5
            PatientWeightCell = "D5",    // caption 体重(kg)： C5
            PatientBmiCell = "G5",       // caption BMI(kg/m2)： F5
            MedicationCell = "B6",       // B6:O6, caption 用药(48h)： A6
            ExamTimeCell = "J28",        // J28:K28, caption 检查时间： I28
            DoctorCell = "N28",          // N28:O28, caption 检查医生: M28

            RestingHrCell = "C9",
            MaxHrCell = "C11",           // caption 心率（次/分） C10
            MaxHrRatioCell = "I11",      // caption 最大心率百分比（%） I10
            ExerciseDurationCell = "C12",
            HighFreqQrsDurationCell = "C13",
            InitVoltageCell = "C14",
            MaxVoltageCell = "C15",

            LeadTableStartRow = 17,      // lead header A16:B16
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },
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

            StConclusionCell = "A26",    // A26:F26, caption A25 1、ECG运动负荷试验：
            FinalConclusionCell = "G26"  // G26:O26, caption G25 2、高频QRS运动负荷试验：
        };

        public static readonly StressReportTemplate SprintWH = new StressReportTemplate
        {
            Name = "SprintWH",

            HospitalCell = "A1",         // A1:O1, the hospital name alone; title fixed in A2

            PatientNameCell = "B3",      // caption 姓名： A3
            PatientGenderCell = "D3",    // caption 性别： C3
            PatientAgeCell = "F3",       // caption 年龄： E3
            OutpatientNoCell = "H3",     // H3:I3, caption 门诊号： G3
            InpatientNoCell = "K3",      // K3:L3, caption 住院号： J3
            DepartmentCell = "O3",       // caption 申请科室： M3:N3
            PatientHeightCell = "E4",    // caption 身高(cm)： C4:D4
            PatientWeightCell = "H4",    // caption 体重(kg)： F4:G4
            PatientBmiCell = "K4",       // caption BMI(kg/m2)： I4:J4
            TestProtocolCell = "N4",     // N4:O4, caption 运动方案： L4:M4
            MedicationCell = "C5",       // C5:O5, caption 48小时内用药： A5:B5
            OperatorCell = "F31",        // F31:G31, caption 操作人员： D31:E31
            DoctorCell = "J31",          // J31:K31, caption 报告医师： H31:I31
            ExamTimeCell = "N31",        // N31:O31, caption 检查时间： L31:M31

            RestingHrCell = "C9",
            MaxHrCell = "C11",           // caption 心率（次/分） C10
            MaxHrRatioCell = "I11",      // caption 最大心率百分比（%） I10
            ExerciseDurationCell = "C12",
            HighFreqQrsDurationCell = "C13",
            InitVoltageCell = "C14",
            MaxVoltageCell = "C15",

            LeadTableStartRow = 17,      // lead header A16:B16
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },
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

            StConclusionCell = "A26",    // A26:O26, caption A25 1、ECG运动负荷试验检测结论：
            FinalConclusionCell = "A28", // A28:O28, caption A27 2、高频QRS运动负荷试验检测结论：
            RecommendationsCell = "A30"  // A30:O30, caption A29 3、建议：
        };

        /// <summary>
        /// Recognises the flavour of a template - or of a report exported from one, which
        /// keeps the same labels - from its lead-table header and first indicator row.
        /// </summary>
        public static StressReportTemplate Detect(ExcelWorksheet ws)
        {
            string title = GetText(ws, REPORT_TITLE_ROW2_CELL);
            if (title.StartsWith(REPORT_TITLE_PREFIX, StringComparison.Ordinal))
                return Current;
            if (title.StartsWith(WH_REPORT_TITLE_PREFIX, StringComparison.Ordinal))
                return SprintWH;

            for (int row = LABEL_SCAN_FIRST_ROW; row <= LABEL_SCAN_LAST_ROW; row++)
            {
                // "12导联" starting in column A (merged over A15:B15) means the newer
                // geometry, in column B (merged over B13:C13) the legacy one. Column A is
                // checked first because GemBox answers for a merged cell with the value of
                // the region's anchor, so the newer template reads "12导联" in B15 as well.
                if (GetText(ws, "A" + row).StartsWith(LEAD_HEADER_NAME, StringComparison.Ordinal))
                {
                    // The row below the header is the first indicator row, and its label is
                    // what separates the graded template from the current one.
                    string firstIndicator = GetText(ws, "B" + (row + 1));
                    return firstIndicator.StartsWith(LEVEL1_LEAD_NAME, StringComparison.Ordinal)
                        ? Graded
                        : Previous;
                }

                if (GetText(ws, "B" + row).StartsWith(LEAD_HEADER_NAME, StringComparison.Ordinal))
                    return Legacy;
            }

            _log.Warn("Report sheet carries no 12导联 lead header; assuming the current template");
            return Current;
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
                return Current;
            }
        }

        private static string GetText(ExcelWorksheet ws, string address)
        {
            object value = ws.Cells[address].Value;
            return value == null ? string.Empty : value.ToString().Trim();
        }
    }
}
