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
    ///   Current ("Rprint_template.xlsx")    - hospital name in the title, ID / 门诊号 /
    ///           住院号 / 申请科室 / 检查时间, height/weight/BMI on their own row 3 with the
    ///           units inside the captions (身高(cm)：) rather than in cells of their own,
    ///           everything below shifted down two rows (parameters in row 9, indicators in
    ///           13-18), and a single 高频QRS静息检测结论 (A20) - the ECG report block is gone.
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
        public string MedicationCell { get; private set; }
        public string ExamTimeCell { get; private set; }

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

        public static readonly RestReportTemplate Current = new RestReportTemplate
        {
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

        /// <summary>
        /// Recognises the flavour of a template from its conclusion labels.
        /// </summary>
        public static RestReportTemplate Detect(ExcelWorksheet ws)
        {
            for (int row = LABEL_SCAN_FIRST_ROW; row <= LABEL_SCAN_LAST_ROW; row++)
            {
                string label = GetText(ws, "A" + row);
                if (label.Length == 0) continue;

                if (label.StartsWith(ECG_REPORT_LABEL, StringComparison.Ordinal))
                    return Legacy;
                if (label.StartsWith(HQ_CONCLUSION_LABEL, StringComparison.Ordinal))
                    return Current;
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
