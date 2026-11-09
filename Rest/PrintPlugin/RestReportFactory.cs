using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using HyperQAnalysisRest.Printouts;
using HyperQAnalysisRest.Settings;

namespace PrintPlugin
{
    /// <summary>
    /// Exam information a report format can print besides the analysis values - the fields the
    /// print form shows in its 检查信息 panel. Which of them a format has, and where, is the
    /// format's business (<see cref="IRestReportFactory.CreateExamInfoFields"/>).
    /// </summary>
    public enum ExamInfoField
    {
        HospitalName,   // 医院名称
        PatientId,      // ID
        Department,     // 申请科室
        OutpatientNo,   // 门诊号
        InpatientNo,    // 住院号
        BedNo,          // 病床号
        ExamTime,       // 检查时间
        Doctor,         // 检查医生 (Rprint_WH: 报告医师); the signature goes in its cell
        Operator        // 操作人员 (Rprint_WH only)
    }

    /// <summary>One exam-information field of a report format: its caption on the form and its cell in the sheet.</summary>
    public sealed class ReportField
    {
        public ReportField(ExamInfoField key, string caption, string cell)
        {
            Key = key;
            Caption = caption;
            Cell = cell;
        }

        public ExamInfoField Key { get; private set; }

        public string Caption { get; private set; }

        /// <summary>Cell address of the value in the report sheet.</summary>
        public string Cell { get; private set; }
    }

    /// <summary>Writes the Excel report of one format and renders it for printing.</summary>
    public interface IRestReportWriter
    {
        void ExportToExcel(string outputPath);

        ExcelReportPrintDocument CreatePrintDocument(string filePath);
    }


    /// <summary>
    /// Abstract factory for one Rest report format: the print form, the Excel template it fills,
    /// the cell layout of that template, the exam-information fields the print form shows for
    /// it, and the writer that goes with them. The products of one factory always belong
    /// together - a writer never gets a field list meant for another sheet, and a customer's
    /// form never prints on another customer's template.
    ///
    /// The format in use is chosen in Config\bsp.properties (<see cref="RestReportFactories"/>).
    /// A new report format is a new implementation registered there; the plugin entry points
    /// and the print flow only ever talk to this interface. (The Stress analyzer's plugin has
    /// the same design; its factory also makes a reader, because its form reloads saved reports.)
    /// </summary>
    public interface IRestReportFactory
    {
        /// <summary>The REPORT_FORMAT value that selects this format.</summary>
        string Format { get; }

        /// <summary>Full path of the Excel template.</summary>
        string TemplatePath { get; }

        /// <summary>The print form (报告打印) of this format, for the analyzer's print window.</summary>
        RestMedicalAnalysisForm CreateForm(PrintForm hostPrintForm);

        /// <summary>The template's cell layout.</summary>
        RestReportTemplate CreateLayout();

        /// <summary>The exam-information fields a sheet in <paramref name="layout"/> prints, in form order.</summary>
        IReadOnlyList<ReportField> CreateExamInfoFields(RestReportTemplate layout);

        IRestReportWriter CreateWriter(RestPatientData patientData, List<DataItem> dataSource);
    }

    /// <summary>
    /// What the Rprint formats share: one template, recognised from the sheet itself
    /// (<see cref="RestReportTemplate.Detect"/>), the Excel writer, and exam-information fields
    /// that follow whatever cells the recognised layout has. A format adds its form and may
    /// rename the fields.
    /// </summary>
    public abstract class RprintReportFactoryBase : IRestReportFactory
    {
        protected RprintReportFactoryBase(string templatePath)
        {
            TemplatePath = templatePath;
        }

        public abstract string Format { get; }

        public string TemplatePath { get; private set; }

        public abstract RestMedicalAnalysisForm CreateForm(PrintForm hostPrintForm);

        /// <summary>The caption of <see cref="ExamInfoField.Doctor"/> on the form.</summary>
        protected virtual string DoctorCaption => "检查医生";

        public RestReportTemplate CreateLayout()
        {
            return RestReportTemplate.ForFile(TemplatePath);
        }

        public IReadOnlyList<ReportField> CreateExamInfoFields(RestReportTemplate layout)
        {
            List<ReportField> fields = new List<ReportField>();
            // Older revisions have no cell of their own for the hospital; the name goes into the title.
            Add(fields, ExamInfoField.HospitalName, "医院名称", layout.HospitalCell ?? layout.TitleCell);
            Add(fields, ExamInfoField.PatientId, "ID", layout.PatientIdCell);
            Add(fields, ExamInfoField.Department, "申请科室", layout.DepartmentCell);
            Add(fields, ExamInfoField.OutpatientNo, "门诊号", layout.OutpatientNoCell);
            Add(fields, ExamInfoField.InpatientNo, "住院号", layout.InpatientNoCell);
            Add(fields, ExamInfoField.BedNo, "病床号", layout.BedNoCell);
            Add(fields, ExamInfoField.ExamTime, "检查时间", layout.ExamTimeCell);
            Add(fields, ExamInfoField.Operator, "操作人员", layout.OperatorCell);
            Add(fields, ExamInfoField.Doctor, DoctorCaption, layout.DoctorCell);
            return fields;
        }

        public IRestReportWriter CreateWriter(RestPatientData patientData, List<DataItem> dataSource)
        {
            return new RestExcelReportExporter(TemplatePath, patientData, dataSource, CreateExamInfoFields);
        }

        private static void Add(List<ReportField> fields, ExamInfoField key, string caption, string cell)
        {
            if (cell != null)
            {
                fields.Add(new ReportField(key, caption, cell));
            }
        }
    }

    /// <summary>
    /// The "Rprint" format, the standard one: Templates\Rprint_template.xlsx (高频QRS检查与分析报告
    /// （Rest）) in any of its revisions, and the standard print form.
    /// </summary>
    public sealed class RprintReportFactory : RprintReportFactoryBase
    {
        public const string FORMAT = "Rprint";
        public const string DEFAULT_TEMPLATE = "Rprint_template.xlsx";

        public RprintReportFactory(string templatePath) : base(templatePath)
        {
        }

        public override string Format => FORMAT;

        public override RestMedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return new RestMedicalAnalysisForm(hostPrintForm, this);
        }
    }

    /// <summary>
    /// The "Rprint_WH" format, a customer's own (武汉; it began on the zhulihua branch):
    /// Templates\Rprint_WH_template.xlsx (高频QRS静息检查报告, layout
    /// <see cref="RestReportTemplate.RprintWH"/>) and its own print form,
    /// <see cref="RestMedicalAnalysisFormWH"/>. The sheet calls the doctor 报告医师 and has a
    /// 操作人员 beside it. The Stress analyzer's counterpart is Sprint_WH.
    /// </summary>
    public sealed class RprintWHReportFactory : RprintReportFactoryBase
    {
        public const string FORMAT = "Rprint_WH";
        public const string DEFAULT_TEMPLATE = "Rprint_WH_template.xlsx";

        public RprintWHReportFactory(string templatePath) : base(templatePath)
        {
        }

        public override string Format => FORMAT;

        protected override string DoctorCaption => "报告医师";

        public override RestMedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return new RestMedicalAnalysisFormWH(hostPrintForm, this);
        }
    }

    /// <summary>
    /// Picks the report format from Config\bsp.properties:
    ///
    ///   REPORT_FORMAT Rprint | Rprint_WH   the format (default Rprint)
    ///
    /// Each format has its own template under Templates\ next to the exe (Rprint_template.xlsx,
    /// Rprint_WH_template.xlsx): the template belongs to the format, because the format's form
    /// and writer are made for that sheet. REPORT_TEMPLATE in the file only mirrors it (设置 shows
    /// it read-only and writes the format's template); a different value there is ignored with a
    /// warning. An unknown format falls back to Rprint with a warning, and a missing template
    /// file is reported when the report is written.
    ///
    /// The analyzer's 设置 dialog lists the same formats and templates (SettingsWin.ReportFormats);
    /// a new format is added in both places.
    /// </summary>
    public static class RestReportFactories
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(RestReportFactories));

        public const string FORMAT_KEY = "REPORT_FORMAT";
        public const string TEMPLATE_KEY = "REPORT_TEMPLATE";

        // Format name -> (its template file, factory for that template's path).
        private static readonly Dictionary<string, KeyValuePair<string, Func<string, IRestReportFactory>>> _formats =
            new Dictionary<string, KeyValuePair<string, Func<string, IRestReportFactory>>>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    RprintReportFactory.FORMAT,
                    new KeyValuePair<string, Func<string, IRestReportFactory>>(RprintReportFactory.DEFAULT_TEMPLATE, path => new RprintReportFactory(path))
                },
                {
                    RprintWHReportFactory.FORMAT,
                    new KeyValuePair<string, Func<string, IRestReportFactory>>(RprintWHReportFactory.DEFAULT_TEMPLATE, path => new RprintWHReportFactory(path))
                }
            };

        public static IRestReportFactory FromSettings()
        {
            string propFile = BSPAppSettings.GetPropFile();
            string format = BspProperties.Read(propFile, FORMAT_KEY) ?? RprintReportFactory.FORMAT;
            if (!_formats.TryGetValue(format, out var entry))
            {
                _log.Warn("Unknown " + FORMAT_KEY + " '" + format + "' in " + propFile + " (known: "
                    + string.Join(", ", _formats.Keys) + "); using " + RprintReportFactory.FORMAT);
                format = RprintReportFactory.FORMAT;
                entry = _formats[format];
            }
            string configured = BspProperties.Read(propFile, TEMPLATE_KEY);
            if (!string.IsNullOrWhiteSpace(configured) && !configured.Trim().Equals(entry.Key, StringComparison.OrdinalIgnoreCase))
            {
                _log.Warn(TEMPLATE_KEY + " '" + configured + "' in " + propFile + " is ignored: report format "
                    + format + " uses its own template " + entry.Key);
            }
            string templatePath = Path.Combine(Application.StartupPath, "Templates", entry.Key);
            IRestReportFactory factory = entry.Value(templatePath);
            _log.Info("Report format " + factory.Format + ", template " + templatePath);
            return factory;
        }
    }
}
