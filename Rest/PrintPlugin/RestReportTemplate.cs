using GemBox.Spreadsheet;
using System;

namespace PrintPlugin
{
    /// <summary>
    /// One flavour of the Rest report template. A site can have either of them installed
    /// as Templates\Rprint_template.xlsx, so nothing here keys off the file name - the
    /// flavour is recognised from the labels the sheet itself carries:
    ///
    ///   Legacy ("Rprint_template_old.xlsx") - no exam-info header, parameter row 7,
    ///           indicator rows 11-16, and two conclusions: 1、常规心电图报告 (A19) plus
    ///           2、高频QRS静息检测报告 (A22).
    ///   Previous - hospital name in the title, ID / 门诊号 /
    ///           住院号 / 申请科室 / 检查时间, height/weight/BMI on their own row 3 with the
    ///           units inside the captions (身高(cm)：) rather than in cells of their own,
    ///           everything below shifted down two rows (parameters in row 9, indicators in
    ///           13-18), and a single 高频QRS静息检测结论 (A20) - the ECG report block is gone.
    ///   Current (2026-10-26, "Rprint_template.xlsx") - A1 holds the hospital name on its
    ///           own and the report title moved to its own row 2; the exam info is regrouped
    ///           (row 3 姓名/性别/年龄, row 4 申请科室/门诊号/住院号/病床号, row 5 身高/体重/BMI,
    ///           row 6 用药) with no ID field and a new 病床号; everything below is one row
    ///           lower than Previous (parameters in row 10, indicators 14-19) and the
    ///           conclusion caption is now 检测结论： (A20) with its text in A21.
    ///
    ///   RprintWH (2026-11-09) - Templates\Rprint_WH_template.xlsx, the 武汉 customer's report
    ///           (format Rprint_WH; from the zhulihua branch): A1 the hospital, A2 the title
    ///           高频QRS静息检查报告; row 3 姓名/性别/年龄/门诊号/住院号/申请科室, row 4
    ///           身高/体重/BMI, row 5 用药 (no ID, no 病床号); parameters in row 10, indicators
    ///           14-19; 检查结论 in A21, 建议 in A23, and row 24 操作人员 F24:G24 / 报告医师
    ///           J24:K24 / 检查时间 N24.
    ///
    /// Current and RprintWH are recognised first, by the report title in A2 (every older
    /// flavour has 姓名： there); the other two by their conclusion labels.
    ///
    /// A null cell address means "this flavour has no such field" - the writers skip it,
    /// which is how the 常规心电图报告 conclusion is filled on the old template only.
    /// </summary>
    public sealed class RestReportTemplate
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(RestReportTemplate));

        // Names of the indicator rows, in template order. They are the DataItem names the
        // form's grid uses, not the sheet's own labels, and are the same in both flavours.
        private static readonly string[] INDICATOR_NAMES =
        {
            "HFMI",
            "一级关注",
            "二级关注",
            "峰值电压(μV)",
            "高频QRS波形",
            "噪声导联"
        };

        // Labels that tell the two flavours apart. Both sit in column A below the lead
        // table (A18 / A19), scanned with slack so a shifted row still matches.
        public const string ECG_REPORT_LABEL = "1、常规心电图报告";
        private const string HQ_CONCLUSION_LABEL = "高频QRS静息检测结论";
        private const int LABEL_SCAN_FIRST_ROW = 15;
        private const int LABEL_SCAN_LAST_ROW = 30;

        // The current template has the report title on its own row 2 (A1 is the hospital).
        private const string REPORT_TITLE_PREFIX = "高频QRS检查与分析报告";
        // RprintWH's title in A2.
        private const string WH_REPORT_TITLE_PREFIX = "高频QRS静息检查报告";
        private const string REPORT_TITLE_ROW2_CELL = "A2";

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
        public string MedicationCell { get; private set; }
        public string ExamTimeCell { get; private set; }
        public string DoctorCell { get; private set; }
        public string OperatorCell { get; private set; }

        // Test parameters (the "结果" row)
        public string RestingHrCell { get; private set; }
        public string HighFreqQrsDurationCell { get; private set; }
        public string PeakVoltageMaxCell { get; private set; }
        public string PeakVoltageMinCell { get; private set; }
        public string PeakVoltageAvg12Cell { get; private set; }
        public string PeakVoltageAvgLimbCell { get; private set; }
        public string PeakVoltageAvgChestCell { get; private set; }
        public string VoltageRatioCell { get; private set; }

        // Lead-data table
        public int LeadTableStartRow { get; private set; }
        public string[] LeadTableCols { get; private set; }
        public string[] IndicatorNames => INDICATOR_NAMES;

        // Conclusions
        public string EcgConclusionCell { get; private set; }
        public string FinalConclusionCell { get; private set; }
        public string RecommendationsCell { get; private set; }

        /// <summary>
        /// true - the sheet has a 1、常规心电图报告 section to fill; false - it only carries
        /// the HF-QRS conclusion and the ECG result is left out of the report.
        /// </summary>
        public bool HasEcgReport => EcgConclusionCell != null;

        static RestReportTemplate()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        private RestReportTemplate()
        {
        }

        public static readonly RestReportTemplate Legacy = new RestReportTemplate
        {
            Name = "Legacy",

            PatientNameCell = "B2",
            PatientGenderCell = "D2",
            PatientAgeCell = "F2",
            PatientHeightCell = "H2",
            PatientWeightCell = "K2",
            PatientBmiCell = "N2",
            MedicationCell = "C3",

            RestingHrCell = "B7",
            HighFreqQrsDurationCell = "C7",
            PeakVoltageMaxCell = "E7",
            PeakVoltageMinCell = "G7",
            PeakVoltageAvg12Cell = "I7",
            PeakVoltageAvgLimbCell = "K7",
            PeakVoltageAvgChestCell = "M7",
            VoltageRatioCell = "O7",

            LeadTableStartRow = 11,
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },

            EcgConclusionCell = "A19",   // 1、常规心电图报告
            FinalConclusionCell = "A22"  // 2、高频QRS静息检测报告
        };

        public static readonly RestReportTemplate Previous = new RestReportTemplate
        {
            Name = "Previous",

            TitleCell = "A1",
            ReportTitle = "高频QRS检查与分析报告（Rest）",

            PatientNameCell = "B2",
            PatientGenderCell = "D2",
            PatientAgeCell = "F2",
            PatientIdCell = "H2",
            OutpatientNoCell = "K2",
            InpatientNoCell = "N2",
            PatientHeightCell = "B3",   // caption 身高(cm)： A3
            PatientWeightCell = "D3",   // caption 体重(kg)： C3
            PatientBmiCell = "G3",      // caption BMI(kg/m2)： E3:F3
            DepartmentCell = "N3",      // caption 申请科室： M3
            MedicationCell = "C4",
            ExamTimeCell = "I21",

            RestingHrCell = "B9",
            HighFreqQrsDurationCell = "C9",
            PeakVoltageMaxCell = "E9",
            PeakVoltageMinCell = "G9",
            PeakVoltageAvg12Cell = "I9",
            PeakVoltageAvgLimbCell = "K9",
            PeakVoltageAvgChestCell = "M9",
            VoltageRatioCell = "O9",

            LeadTableStartRow = 13,
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },

            EcgConclusionCell = null,    // no 常规心电图报告 section on this template
            FinalConclusionCell = "A20"  // 高频QRS静息检测结论
        };

        public static readonly RestReportTemplate Current = new RestReportTemplate
        {
            Name = "Current",

            HospitalCell = "A1",        // A1:O1, the hospital name alone; title fixed in A2

            PatientNameCell = "B3",     // caption 姓名： A3
            PatientGenderCell = "D3",   // caption 性别： C3
            PatientAgeCell = "G3",      // caption 年龄： F3
            DepartmentCell = "B4",      // caption 申请科室： A4
            OutpatientNoCell = "D4",    // caption 门诊号： C4
            InpatientNoCell = "G4",     // caption 住院号： F4
            BedNoCell = "J4",           // caption 病床号： I4
            PatientHeightCell = "B5",   // caption 身高(cm)： A5
            PatientWeightCell = "D5",   // caption 体重(kg)： C5
            PatientBmiCell = "G5",      // caption BMI(kg/m2)： F5
            MedicationCell = "B6",      // B6:O6, caption 用药(48h)： A6
            ExamTimeCell = "I22",       // I22:K22, caption 检查时间： H22
            DoctorCell = "N22",         // N22:O22, caption 检查医生: M22

            RestingHrCell = "B10",      // the "结果" row; captions in row 9
            HighFreqQrsDurationCell = "C10",
            PeakVoltageMaxCell = "E10",
            PeakVoltageMinCell = "G10",
            PeakVoltageAvg12Cell = "I10",
            PeakVoltageAvgLimbCell = "K10",
            PeakVoltageAvgChestCell = "M10",
            VoltageRatioCell = "O10",

            LeadTableStartRow = 14,     // lead header row 13
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },

            EcgConclusionCell = null,    // no 常规心电图报告 section on this template
            FinalConclusionCell = "A21"  // A21:O21, caption A20 检测结论：
        };

        public static readonly RestReportTemplate RprintWH = new RestReportTemplate
        {
            Name = "RprintWH",

            HospitalCell = "A1",        // A1:O1, the hospital name alone; title fixed in A2

            PatientNameCell = "B3",     // caption 姓名： A3
            PatientGenderCell = "D3",   // caption 性别： C3
            PatientAgeCell = "F3",      // caption 年龄： E3
            OutpatientNoCell = "H3",    // H3:I3, caption 门诊号： G3
            InpatientNoCell = "K3",     // K3:L3, caption 住院号： J3
            DepartmentCell = "N3",      // N3:O3, caption 申请科室： M3
            PatientHeightCell = "B4",   // caption 身高(cm)： A4
            PatientWeightCell = "D4",   // caption 体重(kg)： C4
            PatientBmiCell = "G4",      // caption BMI(kg/m2)： E4:F4
            MedicationCell = "C5",      // C5:O5, caption 48小时内用药： A5:B5
            OperatorCell = "F24",       // F24:G24, caption 操作人员： D24:E24
            DoctorCell = "J24",         // J24:K24, caption 报告医师： H24:I24
            ExamTimeCell = "N24",       // N24:O24, caption 检查时间： L24:M24

            RestingHrCell = "B10",      // the "结果" row; captions in row 9
            HighFreqQrsDurationCell = "C10",
            PeakVoltageMaxCell = "E10",
            PeakVoltageMinCell = "G10",
            PeakVoltageAvg12Cell = "I10",
            PeakVoltageAvgLimbCell = "K10",
            PeakVoltageAvgChestCell = "M10",
            VoltageRatioCell = "O10",

            LeadTableStartRow = 14,     // lead header row 13
            LeadTableCols = new[] { "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" },

            EcgConclusionCell = null,    // no 常规心电图报告 section
            FinalConclusionCell = "A21", // A21:O21, caption A20 检查结论：
            RecommendationsCell = "A23"  // A23:O23, caption A22 建议：
        };

        /// <summary>
        /// Recognises the flavour of a template from its conclusion labels.
        /// </summary>
        public static RestReportTemplate Detect(ExcelWorksheet ws)
        {
            string title = GetText(ws, REPORT_TITLE_ROW2_CELL);
            if (title.StartsWith(REPORT_TITLE_PREFIX, StringComparison.Ordinal))
                return Current;
            if (title.StartsWith(WH_REPORT_TITLE_PREFIX, StringComparison.Ordinal))
                return RprintWH;

            for (int row = LABEL_SCAN_FIRST_ROW; row <= LABEL_SCAN_LAST_ROW; row++)
            {
                string label = GetText(ws, "A" + row);
                if (label.Length == 0) continue;

                if (label.StartsWith(ECG_REPORT_LABEL, StringComparison.Ordinal))
                    return Legacy;
                if (label.StartsWith(HQ_CONCLUSION_LABEL, StringComparison.Ordinal))
                    return Previous;
            }

            _log.Warn("Report sheet carries neither a 1、常规心电图报告 nor a 高频QRS静息检测结论 label; assuming the current template");
            return Current;
        }

        public static RestReportTemplate ForFile(string filePath)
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
