using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using HyperQAnalysis;
using Persistence.DataObj;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Windows.Forms;

namespace PrintPlugin
{
    public class ExcelReportExporter : IStressReportWriter
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ExcelReportExporter));

        /* ====================================================== */
        /*  Fields / properties                                   */
        /* ====================================================== */

        private readonly string _templatePath;
        private readonly PatientData _patientData;
        private readonly List<DataItem> _dataSource;

        // The exam-information fields the report format prints for a given layout - supplied
        // by the format's factory, so the writer and the form always agree on them.
        private readonly Func<StressReportTemplate, IReadOnlyList<ReportField>> _examInfoFields;

        private string _outputPath;          // Optional output path, can be set externally
        public string OutputPath
        {
            get => _outputPath;
            set => _outputPath = value;
        }

        static ExcelReportExporter()
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public ExcelReportExporter(string templatePath,
                                   PatientData patientData,
                                   List<DataItem> dataSource,
                                   Func<StressReportTemplate, IReadOnlyList<ReportField>> examInfoFields)
        {
            _templatePath = templatePath;
            _patientData = patientData;
            _dataSource = dataSource;
            _examInfoFields = examInfoFields;
        }

        public string ExportToExcel()
        {
            if (string.IsNullOrEmpty(_outputPath))
            {
                string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string file = $"检测报告_{_patientData.Name}_{ts}.xlsx";
                _outputPath = Path.Combine(Path.GetDirectoryName(_templatePath), file);
            }

            ExcelFile wb = ExcelFile.Load(_templatePath);
            ReportFont.Apply(wb);   // the report is 宋体, whatever fonts the template carries
            var ws = wb.Worksheets[0];

            // Which flavour of the template is installed - the cell addresses differ.
            StressReportTemplate layout = StressReportTemplate.Detect(ws);
            _log.Info($"Exporting Excel report from template {_templatePath} (layout {layout.Name})");

            try
            {
                WritePatientInfo(ws, layout);
                // The logged-in user's signature takes the place of the 检查医生 name.
                bool signed = ReportSignature.Place(ws, layout.DoctorCell, _patientData.SignatureImage);
                // Sprint_WH: the picked 操作人员's signature in place of that name.
                bool operatorSigned = ReportSignature.Place(ws, layout.OperatorCell, _patientData.OperatorSignatureImage);
                WriteExamInfo(ws, layout, signed, operatorSigned);
                ReportLogo.Place(ws, _templatePath);
                WriteTestParameters(ws, layout);
                WriteLeadData(ws, layout);
                WriteAnalysisResults(ws, layout);

                SaveExcelAtomically(wb, _outputPath);
                _log.Info($"Excel report exported to {_outputPath}");
                return _outputPath;
            }
            catch (Exception ex)
            {
                _log.Error($"Excel export to {_outputPath} failed", ex);
                throw new Exception("Failed to export to Excel: " + ex.Message, ex);
            }
        }

        public void Print(string filePath, string documentName = "Spreadsheet", string printerName = null, bool showDialog = false)
        {
            string reportPath = ExportToExcel();
            ExcelFile wb = ExcelFile.Load(reportPath);
            ReportFont.Apply(wb);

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
            PrintOptions printOptions = new PrintOptions();
            printOptions.DocumentName = string.IsNullOrEmpty(documentName) ? "Spreadsheet" : documentName;
            _log.Info($"Printing report '{printOptions.DocumentName}' to printer '{targetPrinter ?? "(default)"}'");
            wb.Print(targetPrinter, printOptions);             // specific printer
        }

        // Builds a PrintDocument for the report. The host PrintForm chains it into
        // its own print job (PrintForm.Execute(ContinuationPrintDocument)), so the
        // report pages are spooled inside the SAME job instead of as a second job
        // (which makes a PDF printer create a second file).
        public ExcelReportPrintDocument CreatePrintDocument(string filePath)
        {
            // ExportToExcel still writes the workbook in summary-only mode.
            // A null continuation makes the host print just its first page.
            if (HyperQAnalysis.Settings.BSPAppSettings.PRINT_PAGES == 1)
            {
                return null;
            }
            return new ExcelReportPrintDocument(RenderToImages(filePath));
        }

        // Renders every printable page of the workbook to an image (Free Spire.XLS, in 宋体).
        private static List<System.Drawing.Image> RenderToImages(string filePath)
        {
            List<System.Drawing.Image> pages = ReportPages.Render(filePath);

            _log.Info($"Rendered {pages.Count} report page(s) from {filePath}");
            return pages;
        }

        private void WritePatientInfo(ExcelWorksheet ws, StressReportTemplate layout)
        {
            // Calculate BMI
            double height_cm = _patientData.Height;
            double weight_kg = _patientData.Weight;
            double bmi = 0.0;

            if (height_cm > 0)
            {
                double height_m = height_cm / 100.0;
                bmi = weight_kg / (height_m * height_m);
                // Optional: round to 2 decimal places
                bmi = Math.Round(bmi, 2);
            }

            _patientData.BMI = ((float)bmi);

            // Write to worksheet
            Set(ws, layout.PatientNameCell, _patientData.Name);
            Set(ws, layout.PatientGenderCell, _patientData.Gender);
            Set(ws, layout.PatientAgeCell, _patientData.Age);
            Set(ws, layout.PatientHeightCell, _patientData.Height);
            Set(ws, layout.PatientWeightCell, _patientData.Weight);
            Set(ws, layout.InitVoltageCell, _patientData.MinInitVoltage);
            Set(ws, layout.PatientBmiCell, _patientData.BMI);
            Set(ws, layout.MedicationCell, _patientData.MedName);
        }

        // 医院名称 / ID / 申请科室 / 门诊号 / 住院号 / 病床号 / 运动方案 / 检查时间 / 检查医生: the
        // values the form's 检查信息 panel holds (filled from ENS and the test, then editable),
        // written to the cells the report format names for this layout. A field the layout
        // has no cell for is not in the list; an empty value leaves its cell blank.
        private void WriteExamInfo(ExcelWorksheet ws, StressReportTemplate layout, bool signed, bool operatorSigned)
        {
            IReadOnlyList<ReportField> fields = _examInfoFields != null
                ? _examInfoFields(layout)
                : new List<ReportField>();
            foreach (ReportField field in fields)
            {
                // BMI is calculated from height and weight in WritePatientInfo.
                if (field.IsCalculated) continue;
                // A signed report shows the signature there, not the name.
                if (signed && field.Key == ExamInfoField.Doctor) continue;
                if (operatorSigned && field.Key == ExamInfoField.Operator) continue;

                string value = _patientData.GetExamInfo(field.Key);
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
        private static void WriteHospitalName(ExcelWorksheet ws, StressReportTemplate layout, string hospitalName)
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

        private void WriteTestParameters(ExcelWorksheet ws, StressReportTemplate layout)
        {
            Set(ws, layout.RestingHrCell, _patientData.RestingHeartRate);
            Set(ws, layout.MaxHrCell, _patientData.MaxHeartRate);
            Set(ws, layout.MaxHrRatioCell, _patientData.MaxHeartRateRatio.ToString("0.00%"));
            Set(ws, layout.ExerciseDurationCell, FormatDuration(_patientData.ExerciseDuration));
            Set(ws, layout.HighFreqQrsDurationCell, _patientData.HighFreqQRSDuration);
            Set(ws, layout.MaxVoltageCell, _patientData.MaxVoltage.ToString("0.00"));
        }

        private void WriteLeadData(ExcelWorksheet ws, StressReportTemplate layout)
        {
            string[] cols = layout.LeadTableCols;
            int row = layout.LeadTableStartRow;
            foreach (var di in _dataSource)
            {
                // The indicator name stays as the template spells it out.
                Set(ws, cols[0] + row, di.IValue);
                Set(ws, cols[1] + row, di.IiValue);
                Set(ws, cols[2] + row, di.IiiValue);
                Set(ws, cols[3] + row, di.AvrValue);
                Set(ws, cols[4] + row, di.AvlValue);
                Set(ws, cols[5] + row, di.AvfValue);
                Set(ws, cols[6] + row, di.V1Value);
                Set(ws, cols[7] + row, di.V2Value);
                Set(ws, cols[8] + row, di.V3Value);
                Set(ws, cols[9] + row, di.V4Value);
                Set(ws, cols[10] + row, di.V5Value);
                Set(ws, cols[11] + row, di.V6Value);

                row++;
            }
        }

        private void WriteAnalysisResults(ExcelWorksheet ws, StressReportTemplate layout)
        {
            Set(ws, layout.StConclusionCell, _patientData.STAnalysisResult);                          // 1、ECG运动负荷试验检测结论
            SetFinalConclusion(ws, layout.FinalConclusionCell, _patientData.FinalAnalysisConclusion); // 2、高频QRS运动负荷试验检测结论
            Set(ws, layout.RecommendationsCell, _patientData.Recommendations);                        // 3、建议 (Sprint_WH)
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
            string txt = value.ToString();
            if (!string.IsNullOrWhiteSpace(txt))
                ws.Cells[cell].Value = txt;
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

        private static string FormatDuration(int seconds)
        {
            if (seconds <= 0) return "0:00";
            int m = seconds / 60;
            int s = seconds % 60;
            return $"{m}:{s:00}";
        }
    }

    // PrintDocument that draws the rendered report pages. Passed to
    // HyperQAnalysis.Printouts.PrintForm.Execute(...), which raises
    // BeginPrint/QueryPageSettings/PrintPage on it after the form pages, so the
    // report is appended to the host print job as pages of the same document.
    public class ExcelReportPrintDocument : HyperQAnalysis.Printouts.ContinuationPrintDocument
    {
        private readonly List<System.Drawing.Image> _pages;
        private int _pageIndex;

        public ExcelReportPrintDocument(List<System.Drawing.Image> pages)
        {
            _pages = pages;
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            _pageIndex = 0;
        }

        protected override void OnQueryPageSettings(QueryPageSettingsEventArgs e)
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

        protected override void OnPrintPage(PrintPageEventArgs e)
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
}
