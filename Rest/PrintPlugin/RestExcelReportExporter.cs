using GemBox.Spreadsheet;
using PrintPlugin;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

public class RestExcelReportExporter : IRestReportWriter
{
    private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(RestExcelReportExporter));

    private readonly string templatePath;
    private RestPatientData patientData;
    private List<DataItem> dataSource;

    // The exam-information fields the report format prints for a given layout - supplied by
    // the format's factory, so the writer and the form always agree on them.
    private readonly Func<RestReportTemplate, IReadOnlyList<ReportField>> examInfoFields;

    public RestExcelReportExporter(string templatePath, RestPatientData patientData, List<DataItem> dataSource,
                                   Func<RestReportTemplate, IReadOnlyList<ReportField>> examInfoFields)
    {
        this.templatePath = templatePath;
        this.patientData = patientData;
        this.dataSource = dataSource;
        this.examInfoFields = examInfoFields;
    }

    // Added documentName parameter
    public void Print(string filePath, string documentName = "Spreadsheet", string printerName = null, bool showDialog = false)
    {
        ExcelFile wb = ExcelFile.Load(filePath);
        ReportFont.Apply(wb);   // the report is 宋体, also one written before the font was forced

        string targetPrinter = printerName;

        if (showDialog)
        {
            using (PrintDialog dlg = new PrintDialog())
            {
                if (!string.IsNullOrEmpty(printerName))
                    dlg.PrinterSettings.PrinterName = printerName;

                dlg.AllowSomePages = true;
                dlg.UseEXDialog = true;

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;                     // user cancelled

                targetPrinter = dlg.PrinterSettings.PrinterName;
            }
        }

        // Initialize PrintOptions and set the document name for the print spooler
        PrintOptions printOptions = new PrintOptions();
        printOptions.DocumentName = string.IsNullOrEmpty(documentName) ? "Spreadsheet" : documentName;

        // Print with target printer and options. 
        // If targetPrinter is null, GemBox automatically routes this to the default printer.
        wb.Print(targetPrinter, printOptions);
    }

    // Builds a PrintDocument for the report. The host PrintForm chains it into
    // its own print job (PrintForm.Execute(ContinuationPrintDocument)), so the
    // report pages are spooled inside the SAME job instead of as a second job
    // (which makes a PDF printer create a second file).
    public ExcelReportPrintDocument CreatePrintDocument(string filePath)
    {
        return new ExcelReportPrintDocument(RenderToImages(filePath));
    }

    // Renders every printable page of the workbook to an image (Free Spire.XLS, in 宋体).
    private static List<System.Drawing.Image> RenderToImages(string filePath)
    {
        return ReportPages.Render(filePath);
    }

    public void ExportToExcel(string outputPath)
    {
        // If you use the free, public version
        SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");

        // Load template
        var workbook = ExcelFile.Load(templatePath);
        ReportFont.Apply(workbook);   // the report is 宋体, whatever fonts the template carries
        var ws = workbook.Worksheets[0]; // Or use named sheet if you like

        // Which flavour of the template is installed - the cell addresses differ, and
        // only the old one has a 常规心电图报告 conclusion to fill.
        RestReportTemplate layout = RestReportTemplate.Detect(ws);
        _log.Info($"Report template layout: {layout.Name} ({(layout.HasEcgReport ? "常规心电图报告 + 高频QRS静息检测报告" : "高频QRS静息检测结论")})");

        WritePatientInfo(ws, layout);
        // The logged-in user's signature takes the place of the 检查医生 name.
        bool signed = ReportSignature.Place(ws, layout.DoctorCell, patientData.SignatureImage);
        // Rprint_WH: the picked 操作人员's signature in place of that name.
        bool operatorSigned = ReportSignature.Place(ws, layout.OperatorCell, patientData.OperatorSignatureImage);
        WriteExamInfo(ws, layout, signed, operatorSigned);
        ReportLogo.Place(ws, templatePath);
        WriteTestParameters(ws, layout);
        WriteLeadData(ws, layout);
        WriteAnalysisResults(ws, layout);

        // Save atomically so concurrent watchers never observe a partial or locked workbook
        SaveExcelAtomically(workbook, outputPath);
    }

    private static void SaveExcelAtomically(ExcelFile wb, string outputPath)
    {
        string dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }
        string tempPath = outputPath + "." + System.Diagnostics.Process.GetCurrentProcess().Id + ".tmp";
        try
        {
            using (FileStream fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                wb.Save(fs, SaveOptions.XlsxDefault);
            }
            int attempt = 0;
            while (true)
            {
                try
                {
                    if (File.Exists(outputPath))
                    {
                        File.Replace(tempPath, outputPath, null);
                    }
                    else
                    {
                        File.Move(tempPath, outputPath);
                    }
                    return;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    attempt++;
                    if (attempt > 10)
                    {
                        throw;
                    }
                    System.Threading.Thread.Sleep(500);
                }
            }
        }
        catch
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch
            {
            }
            throw;
        }
    }

    private void WritePatientInfo(ExcelWorksheet ws, RestReportTemplate layout)
    {
        Set(ws, layout.PatientNameCell, patientData.Name);
        Set(ws, layout.PatientGenderCell, patientData.Gender);
        Set(ws, layout.PatientAgeCell, patientData.Age);
        Set(ws, layout.PatientHeightCell, patientData.Height);
        Set(ws, layout.PatientWeightCell, patientData.Weight);
        Set(ws, layout.PatientBmiCell, patientData.BMI.ToString("0.00"));
        Set(ws, layout.MedicationCell, string.IsNullOrEmpty(patientData.MedName) ? "无" : patientData.MedName);
    }

    // 医院名称 / ID / 申请科室 / 门诊号 / 住院号 / 病床号 / 检查时间 / 检查医生: the values the
    // form's 检查信息 panel holds (filled from ENS and the test, then editable), written to
    // the cells the report format names for this layout. A field the layout has no cell for
    // is not in the list; an empty value leaves its cell blank.
    private void WriteExamInfo(ExcelWorksheet ws, RestReportTemplate layout, bool signed, bool operatorSigned)
    {
        IReadOnlyList<ReportField> fields = examInfoFields != null
            ? examInfoFields(layout)
            : new List<ReportField>();
        foreach (ReportField field in fields)
        {
            // A signed report shows the signature there, not the name.
            if (signed && field.Key == ExamInfoField.Doctor) continue;
            if (operatorSigned && field.Key == ExamInfoField.Operator) continue;

            string value = patientData.GetExamInfo(field.Key);
            if (field.Key == ExamInfoField.HospitalName)
            {
                WriteHospitalName(ws, layout, value);
                continue;
            }
            Set(ws, field.Cell, value);
        }
    }

    // The current template keeps the hospital name alone in A1 (the title has a row of
    // its own), so it is written as is - empty when the recording, ENS and the HOSPITAL_NAME
    // setting have none, never another site's name left in the template.
    // Older templates ship with one hospital's name in the title, so there the title is
    // always rewritten: prefixed with the name when there is one, the bare title if not.
    private static void WriteHospitalName(ExcelWorksheet ws, RestReportTemplate layout, string hospitalName)
    {
        if (layout.HospitalCell != null)
        {
            Set(ws, layout.HospitalCell, hospitalName);
        }
        else
        {
            Set(ws, layout.TitleCell, hospitalName.Length == 0
                ? layout.ReportTitle
                : hospitalName + "  " + layout.ReportTitle);
        }
        if (hospitalName.Length == 0)
            _log.Warn("No hospital name (the recording, ENS custom_title or HOSPITAL_NAME in bsp.properties); the report header is left without one");
    }

    // Main indicators, the "结果" row
    private void WriteTestParameters(ExcelWorksheet ws, RestReportTemplate layout)
    {
        // Saved Rest records can lack HR data. The form leaves that field blank;
        // do not export the model's default zero as a measured heart rate.
        Set(ws, layout.RestingHrCell, patientData.RestingHeartRate > 0 ? (object)patientData.RestingHeartRate : null);
        Set(ws, layout.HighFreqQrsDurationCell, patientData.HighFreqQRSDuration); // 高频QRS时限(ms)
        Set(ws, layout.PeakVoltageMaxCell, patientData.PeakVoltageMax);           // 最高峰值电压(μV)
        Set(ws, layout.PeakVoltageMinCell, patientData.PeakVoltageMin);           // 最低峰值电压(μV)
        Set(ws, layout.PeakVoltageAvg12Cell, patientData.PeakVoltageAvg12);       // 12导峰值电压平均值
        Set(ws, layout.PeakVoltageAvgLimbCell, patientData.PeakVoltageAvgLimb);   // 肢导峰值电压平均值
        Set(ws, layout.PeakVoltageAvgChestCell, patientData.PeakVoltageAvgChest); // 胸导峰值电压平均值
        Set(ws, layout.VoltageRatioCell, patientData.VoltageRatioLimbChest);      // 电压比值（肢导/胸导）
    }

    // ------- Write 12-lead array fields from DataItem -------
    private void WriteLeadData(ExcelWorksheet ws, RestReportTemplate layout)
    {
        string[] cols = layout.LeadTableCols;

        for (int n = 0; n < layout.IndicatorNames.Length; n++)
        {
            DataItem item = dataSource.Find(d => d.Name == layout.IndicatorNames[n]);
            if (item == null) continue;

            string[] arr = new string[]
            {
                item.IValue, item.IiValue, item.IiiValue, item.AvrValue, item.AvlValue, item.AvfValue,
                item.V1Value, item.V2Value, item.V3Value, item.V4Value, item.V5Value, item.V6Value
            };

            int row = layout.LeadTableStartRow + n;
            for (int m = 0; m < arr.Length; m++)
            {
                Set(ws, cols[m] + row, arr[m]);
            }
            WriteConcernRange(ws, row);
        }
    }

    // The templates caption the 一级关注 / 二级关注 rows with fixed ranges,
    // "（高频形态指数≥8%）" and "(高频形态指数5～8%)". The leads in those rows follow
    // HQ_RAZ_THRESHOLD and HQ_BORDERLINE (LeadConcerns), so the caption is rewritten with
    // the values in use; with the defaults (8, 5) it stays as the template has it. With
    // HQ_AGE_THRESHOLD on, the threshold is this patient's (LeadThreshold.Primary: 15 under
    // 50 years), so a young patient's report says ≥15% / 5～15%.
    private static void WriteConcernRange(ExcelWorksheet ws, int row)
    {
        string threshold = HyperQAnalysisRest.LeadThreshold.Primary.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        string borderline = HyperQAnalysisRest.Settings.BSPAppSettings.HQ_Borderline.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        foreach (ExcelCell cell in ws.Rows[row - 1].AllocatedCells)
        {
            if (!(cell.Value is string caption) || caption.IndexOf("高频形态指数", StringComparison.Ordinal) < 0)
                continue;
            string updated = System.Text.RegularExpressions.Regex.Replace(caption, @"高频形态指数\s*[\d.]+\s*[～~\-－]\s*[\d.]+\s*%", "高频形态指数" + borderline + "～" + threshold + "%");
            updated = System.Text.RegularExpressions.Regex.Replace(updated, @"高频形态指数\s*[≥>＞]=?\s*[\d.]+\s*%", "高频形态指数≥" + threshold + "%");
            if (updated != caption)
                cell.Value = updated;
        }
    }

    private void WriteAnalysisResults(ExcelWorksheet ws, RestReportTemplate layout)
    {
        // 1、常规心电图报告 - only the old template has that section; on the current one
        // EcgConclusionCell is null and the ECG result is left out of the report.
        Set(ws, layout.EcgConclusionCell, patientData.ECGAnalysisResult);
        SetFinalConclusion(ws, layout.FinalConclusionCell, patientData.FinalAnalysisConclusion);
        Set(ws, layout.RecommendationsCell, patientData.Recommendations);   // 建议 (Rprint_WH)
    }

    // First line (e.g. 心肌缺血程度：...) in bold, lead summary and any following lines normal.
    private static void SetFinalConclusion(ExcelWorksheet ws, string cellAddress, string conclusion)
    {
        if (cellAddress == null || string.IsNullOrWhiteSpace(conclusion)) return;
        string text = conclusion.Replace("\r\n", "\n").Replace("\r", "\n");
        ExcelCell cell = ws.Cells[cellAddress];
        cell.Style.Font.Weight = ExcelFont.NormalWeight;
        cell.Value = text;

        int newlineIndex = text.IndexOf('\n');
        int firstLineLength = newlineIndex >= 0 ? newlineIndex : text.Length;
        bool firstLineIsLeadSummary = text.StartsWith("第一等级关注导联", StringComparison.Ordinal)
            || text.StartsWith("阳性导联", StringComparison.Ordinal);
        if (firstLineLength > 0 && !firstLineIsLeadSummary)
        {
            cell.GetCharacters(0, firstLineLength).Font.Weight = ExcelFont.BoldWeight;
            if (newlineIndex >= 0 && newlineIndex + 1 < text.Length)
            {
                cell.GetCharacters(newlineIndex + 1, text.Length - (newlineIndex + 1)).Font.Weight = ExcelFont.NormalWeight;
            }
        }
    }

    private static void Set(ExcelWorksheet ws, string cell, object value)
    {
        if (cell == null || value == null) return;
        if (value is string text && string.IsNullOrWhiteSpace(text)) return;
        ws.Cells[cell].Value = value;
    }
}

// PrintDocument that draws the rendered report pages. Passed to
// HyperQAnalysisRest.Printouts.PrintForm.Execute(...), which raises
// BeginPrint/QueryPageSettings/PrintPage on it after the form pages, so the
// report is appended to the host print job as pages of the same document.
public class ExcelReportPrintDocument : HyperQAnalysisRest.Printouts.ContinuationPrintDocument
{
    private readonly List<System.Drawing.Image> _pages;
    private int _pageIndex;

    public ExcelReportPrintDocument(List<System.Drawing.Image> pages)
    {
        _pages = pages;
    }

    protected override void OnBeginPrint(System.Drawing.Printing.PrintEventArgs e)
    {
        base.OnBeginPrint(e);
        _pageIndex = 0;
    }

    protected override void OnQueryPageSettings(System.Drawing.Printing.QueryPageSettingsEventArgs e)
    {
        base.OnQueryPageSettings(e);
        if (_pageIndex < _pages.Count)
        {
            System.Drawing.Image image = _pages[_pageIndex];
            bool landscape = image.Width > image.Height;
            if (e.PageSettings.Landscape != landscape)
            {
                e.PageSettings.Landscape = landscape;
            }
        }
    }

    protected override void OnPrintPage(System.Drawing.Printing.PrintPageEventArgs e)
    {
        base.OnPrintPage(e);
        if (_pageIndex >= _pages.Count)
        {
            e.HasMorePages = false;
            return;
        }

        System.Drawing.Image image = _pages[_pageIndex];
        System.Drawing.Rectangle pageBounds = e.PageBounds;

        // Scale to fit the page, preserving aspect ratio, centered.
        double scale = Math.Min(
            (double)pageBounds.Width / (double)image.Width,
            (double)pageBounds.Height / (double)image.Height);
        int width = (int)((double)image.Width * scale);
        int height = (int)((double)image.Height * scale);
        var destRect = new System.Drawing.Rectangle(
            pageBounds.X + (pageBounds.Width - width) / 2,
            pageBounds.Y + (pageBounds.Height - height) / 2,
            width,
            height);
        e.Graphics.DrawImage(image, destRect);

        _pageIndex++;
        e.HasMorePages = _pageIndex < _pages.Count;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (System.Drawing.Image page in _pages)
            {
                page.Dispose();
            }
            _pages.Clear();
        }
        base.Dispose(disposing);
    }
}
