using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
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
        Doctor          // 检查医生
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
    /// Abstract factory for one Stress report format: the Excel template it fills, the cell
    /// layout of that template, the exam-information fields the print form shows for it, and
    /// the writer and reader that go with them. The products of one factory always belong
    /// together - a writer never gets a field list meant for another sheet.
    ///
    /// The format in use is chosen in Config\bsp.properties (<see cref="StressReportFactories"/>).
    /// A new report format is a new implementation registered there; the form and the print
    /// flow only ever talk to this interface.
    /// </summary>
    public interface IStressReportFactory
    {
        /// <summary>The REPORT_FORMAT value that selects this format.</summary>
        string Format { get; }

        /// <summary>Full path of the Excel template.</summary>
        string TemplatePath { get; }

        /// <summary>The template's cell layout.</summary>
        StressReportTemplate CreateLayout();

        /// <summary>The exam-information fields a sheet in <paramref name="layout"/> prints, in form order.</summary>
        IReadOnlyList<ReportField> CreateExamInfoFields(StressReportTemplate layout);

        IStressReportWriter CreateWriter(PatientData patientData, List<DataItem> dataSource);

        IStressReportReader CreateReader();
    }

    /// <summary>
    /// The "Sprint" format: Templates\Sprint_template.xlsx (高频QRS检查与分析报告（Stress）) in
    /// any of its revisions. Which revision is installed is recognised from the sheet itself
    /// (<see cref="StressReportTemplate.Detect"/>), so a site with an older template keeps
    /// working; the exam-information fields follow whatever that revision has cells for.
    /// </summary>
    public sealed class SprintReportFactory : IStressReportFactory
    {
        public const string FORMAT = "Sprint";
        public const string DEFAULT_TEMPLATE = "Sprint_template.xlsx";

        public SprintReportFactory(string templatePath)
        {
            TemplatePath = templatePath;
        }

        public string Format => FORMAT;

        public string TemplatePath { get; private set; }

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
            Add(fields, ExamInfoField.Doctor, "检查医生", layout.DoctorCell);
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
    /// Picks the report format from Config\bsp.properties:
    ///
    ///   REPORT_FORMAT Sprint                  the format (default Sprint, the only one so far)
    ///   REPORT_TEMPLATE Sprint_template.xlsx  its template: a file name under Templates\ next to
    ///                                         the exe, or a full path (default per format)
    ///
    /// Both keys are optional; an unknown format falls back to the default with a warning, and
    /// a missing template file is reported when the report is written.
    /// </summary>
    public static class StressReportFactories
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(StressReportFactories));

        public const string FORMAT_KEY = "REPORT_FORMAT";
        public const string TEMPLATE_KEY = "REPORT_TEMPLATE";

        // Format name -> (default template file, factory for a template path).
        private static readonly Dictionary<string, KeyValuePair<string, Func<string, IStressReportFactory>>> _formats =
            new Dictionary<string, KeyValuePair<string, Func<string, IStressReportFactory>>>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    SprintReportFactory.FORMAT,
                    new KeyValuePair<string, Func<string, IStressReportFactory>>(SprintReportFactory.DEFAULT_TEMPLATE, path => new SprintReportFactory(path))
                }
            };

        public static IStressReportFactory FromSettings()
        {
            string propFile = BSPAppSettings.GetPropFile();
            string format = BspProperties.Read(propFile, FORMAT_KEY) ?? SprintReportFactory.FORMAT;
            if (!_formats.TryGetValue(format, out var entry))
            {
                _log.Warn("Unknown " + FORMAT_KEY + " '" + format + "' in " + propFile + "; using " + SprintReportFactory.FORMAT);
                format = SprintReportFactory.FORMAT;
                entry = _formats[format];
            }
            string template = BspProperties.Read(propFile, TEMPLATE_KEY) ?? entry.Key;
            string templatePath = Path.IsPathRooted(template)
                ? template
                : Path.Combine(Application.StartupPath, "Templates", template);
            IStressReportFactory factory = entry.Value(templatePath);
            _log.Info("Report format " + factory.Format + ", template " + templatePath);
            return factory;
        }
    }
}
