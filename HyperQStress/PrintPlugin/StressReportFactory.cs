using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Settings;

namespace PrintPlugin
{
    /// <summary>
    /// Exam information a report format can print besides the analysis values - the fields the
    /// print form shows in its 检查信息 panel. Which of them a format has, and where, is the
    /// format's business (<see cref="IStressReportFactory.CreateExamInfoFields"/>).
    /// </summary>
    public enum ExamInfoField
    {
        HospitalName,   // 医院名称
        PatientId,      // ID
        Department,     // 申请科室
        OutpatientNo,   // 门诊号
        InpatientNo,    // 住院号
        BedNo,          // 病床号
        Protocol,       // 运动方案
        Bmi,            // BMI, calculated from height and weight
        ExamTime,       // 检查时间
        Doctor,         // 检查医生 (Sprint_WH: 报告医师); the signature goes in its cell
        Operator        // 操作人员 (Sprint_WH only)
    }

    /// <summary>One exam-information field of a report format: its caption on the form and its cell in the sheet.</summary>
    public sealed class ReportField
    {
        public ReportField(ExamInfoField key, string caption, string cell, bool calculated = false)
        {
            Key = key;
            Caption = caption;
            Cell = cell;
            IsCalculated = calculated;
        }

        public ExamInfoField Key { get; private set; }

        public string Caption { get; private set; }

        /// <summary>Cell address of the value in the report sheet.</summary>
        public string Cell { get; private set; }

        /// <summary>Calculated from other values (BMI); shown read-only and not stored as typed.</summary>
        public bool IsCalculated { get; private set; }
    }

    /// <summary>Writes the Excel report of one format and renders it for printing.</summary>
    public interface IStressReportWriter
    {
        string OutputPath { get; set; }

        string ExportToExcel();

        ExcelReportPrintDocument CreatePrintDocument(string filePath);
    }

    /// <summary>Reads a report written earlier back into the form's data.</summary>
    public interface IStressReportReader
    {
        StressExcelReportImporter.StressImportResult ImportFromExcel(string filePath, int worksheetIndex = 0);
    }

    /// <summary>
    /// Abstract factory for one Stress report format: the print form, the Excel template it
    /// fills, the cell layout of that template, the exam-information fields the print form
    /// shows for it, and the writer and reader that go with them. The products of one factory
    /// always belong together - a writer never gets a field list meant for another sheet, and
    /// a customer's form never prints on another customer's template.
    ///
    /// The format in use is chosen in Config\bsp.properties (<see cref="StressReportFactories"/>).
    /// A new report format is a new implementation registered there; the plugin entry points
    /// and the print flow only ever talk to this interface.
    /// </summary>
    public interface IStressReportFactory
    {
        /// <summary>The REPORT_FORMAT value that selects this format.</summary>
        string Format { get; }

        /// <summary>Full path of the Excel template.</summary>
        string TemplatePath { get; }

        /// <summary>The print form (报告打印) of this format, for the analyzer's print window.</summary>
        MedicalAnalysisForm CreateForm(PrintForm hostPrintForm);

        /// <summary>The template's cell layout.</summary>
        StressReportTemplate CreateLayout();

        /// <summary>The exam-information fields a sheet in <paramref name="layout"/> prints, in form order.</summary>
        IReadOnlyList<ReportField> CreateExamInfoFields(StressReportTemplate layout);

        IStressReportWriter CreateWriter(PatientData patientData, List<DataItem> dataSource);

        IStressReportReader CreateReader();
    }

    /// <summary>
    /// What the Sprint formats share: one template, recognised from the sheet itself
    /// (<see cref="StressReportTemplate.Detect"/>), the Excel writer and reader, and exam-information
    /// fields that follow whatever cells the recognised layout has. A format adds its form and
    /// may rename the fields.
    /// </summary>
    public abstract class SprintReportFactoryBase : IStressReportFactory
    {
        protected SprintReportFactoryBase(string templatePath)
        {
            TemplatePath = templatePath;
        }

        public abstract string Format { get; }

        public string TemplatePath { get; private set; }

        public abstract MedicalAnalysisForm CreateForm(PrintForm hostPrintForm);

        /// <summary>The caption of <see cref="ExamInfoField.Doctor"/> on the form.</summary>
        protected virtual string DoctorCaption => "检查医生";

        public StressReportTemplate CreateLayout()
        {
            return StressReportTemplate.ForFile(TemplatePath);
        }

        public IReadOnlyList<ReportField> CreateExamInfoFields(StressReportTemplate layout)
        {
            List<ReportField> fields = new List<ReportField>();
            // Older revisions have no cell of their own for the hospital; the name goes into the title.
            Add(fields, ExamInfoField.HospitalName, "医院名称", layout.HospitalCell ?? layout.TitleCell);
            Add(fields, ExamInfoField.PatientId, "ID", layout.PatientIdCell);
            Add(fields, ExamInfoField.Department, "申请科室", layout.DepartmentCell);
            Add(fields, ExamInfoField.OutpatientNo, "门诊号", layout.OutpatientNoCell);
            Add(fields, ExamInfoField.InpatientNo, "住院号", layout.InpatientNoCell);
            Add(fields, ExamInfoField.BedNo, "病床号", layout.BedNoCell);
            Add(fields, ExamInfoField.Protocol, "运动方案", layout.TestProtocolCell);
            Add(fields, ExamInfoField.Bmi, "BMI(kg/m2)", layout.PatientBmiCell, calculated: true);
            Add(fields, ExamInfoField.ExamTime, "检查时间", layout.ExamTimeCell);
            Add(fields, ExamInfoField.Operator, "操作人员", layout.OperatorCell);
            Add(fields, ExamInfoField.Doctor, DoctorCaption, layout.DoctorCell);
            return fields;
        }

        public IStressReportWriter CreateWriter(PatientData patientData, List<DataItem> dataSource)
        {
            return new ExcelReportExporter(TemplatePath, patientData, dataSource, CreateExamInfoFields);
        }

        public IStressReportReader CreateReader()
        {
            return new StressExcelReportImporter(CreateExamInfoFields);
        }

        private static void Add(List<ReportField> fields, ExamInfoField key, string caption, string cell, bool calculated = false)
        {
            if (cell != null)
            {
                fields.Add(new ReportField(key, caption, cell, calculated));
            }
        }
    }

    /// <summary>
    /// The "Sprint" format, the standard one: Templates\Sprint_template.xlsx (高频QRS检查与分析报告
    /// （Stress）) in any of its revisions, and the standard print form. A site with an older
    /// revision of the template keeps working; the fields follow what that revision has.
    /// </summary>
    public sealed class SprintReportFactory : SprintReportFactoryBase
    {
        public const string FORMAT = "Sprint";
        public const string DEFAULT_TEMPLATE = "Sprint_template.xlsx";

        public SprintReportFactory(string templatePath) : base(templatePath)
        {
        }

        public override string Format => FORMAT;

        public override MedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return new MedicalAnalysisForm(hostPrintForm, this);
        }
    }

    /// <summary>
    /// The "Sprint_WH" format, a customer's own (武汉; it began on the zhulihua branch):
    /// Templates\Sprint_WH_template.xlsx (高频QRS运动负荷检查报告, layout
    /// <see cref="StressReportTemplate.SprintWH"/>) and its own print form,
    /// <see cref="MedicalAnalysisFormWH"/>. The sheet calls the doctor 报告医师 and has a
    /// 操作人员 beside it.
    /// </summary>
    public sealed class SprintWHReportFactory : SprintReportFactoryBase
    {
        public const string FORMAT = "Sprint_WH";
        public const string DEFAULT_TEMPLATE = "Sprint_WH_template.xlsx";

        public SprintWHReportFactory(string templatePath) : base(templatePath)
        {
        }

        public override string Format => FORMAT;

        protected override string DoctorCaption => "报告医师";

        public override MedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return new MedicalAnalysisFormWH(hostPrintForm, this);
        }
    }

    /// <summary>
    /// Picks the report format from Config\bsp.properties:
    ///
    ///   REPORT_FORMAT Sprint | Sprint_WH   the format (default Sprint)
    ///
    /// Each format has its own template under Templates\ next to the exe (Sprint_template.xlsx,
    /// Sprint_WH_template.xlsx): the template belongs to the format, because the format's form
    /// and writer are made for that sheet. REPORT_TEMPLATE in the file only mirrors it (设置 shows
    /// it read-only and writes the format's template); a different value there is ignored with a
    /// warning. An unknown format falls back to Sprint with a warning, and a missing template
    /// file is reported when the report is written.
    ///
    /// The analyzer's 设置 dialog lists the same formats and templates (SettingsWin.ReportFormats);
    /// a new format is added in both places.
    /// </summary>
    public static class StressReportFactories
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(StressReportFactories));

        public const string FORMAT_KEY = "REPORT_FORMAT";
        public const string TEMPLATE_KEY = "REPORT_TEMPLATE";

        // Format name -> (its template file, factory for that template's path).
        private static readonly Dictionary<string, KeyValuePair<string, Func<string, IStressReportFactory>>> _formats =
            new Dictionary<string, KeyValuePair<string, Func<string, IStressReportFactory>>>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    SprintReportFactory.FORMAT,
                    new KeyValuePair<string, Func<string, IStressReportFactory>>(SprintReportFactory.DEFAULT_TEMPLATE, path => new SprintReportFactory(path))
                },
                {
                    SprintWHReportFactory.FORMAT,
                    new KeyValuePair<string, Func<string, IStressReportFactory>>(SprintWHReportFactory.DEFAULT_TEMPLATE, path => new SprintWHReportFactory(path))
                }
            };

        public static IStressReportFactory FromSettings()
        {
            string propFile = BSPAppSettings.GetPropFile();
            string format = BspProperties.Read(propFile, FORMAT_KEY) ?? SprintReportFactory.FORMAT;
            if (!_formats.TryGetValue(format, out var entry))
            {
                _log.Warn("Unknown " + FORMAT_KEY + " '" + format + "' in " + propFile + " (known: "
                    + string.Join(", ", _formats.Keys) + "); using " + SprintReportFactory.FORMAT);
                format = SprintReportFactory.FORMAT;
                entry = _formats[format];
            }
            string configured = BspProperties.Read(propFile, TEMPLATE_KEY);
            if (!string.IsNullOrWhiteSpace(configured) && !configured.Trim().Equals(entry.Key, StringComparison.OrdinalIgnoreCase))
            {
                _log.Warn(TEMPLATE_KEY + " '" + configured + "' in " + propFile + " is ignored: report format "
                    + format + " uses its own template " + entry.Key);
            }
            string templatePath = Path.Combine(Application.StartupPath, "Templates", entry.Key);
            IStressReportFactory factory = entry.Value(templatePath);
            _log.Info("Report format " + factory.Format + ", template " + templatePath);
            return factory;
        }
    }
}
