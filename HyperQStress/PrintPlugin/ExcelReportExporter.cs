using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace PrintPlugin
{
    public class ExcelReportExporter
    {
        private readonly string _templatePath;
        private readonly PatientData _patientData;
        private readonly List<DataItem> _dataSource;

        private string outputPath = null; // Optional output path, can be set externally

        public string OutputPath
        {
            get => outputPath;
            set => outputPath = value;
        }

        static ExcelReportExporter()
        {
            // Free-edition key (no cost, just limited size)
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public ExcelReportExporter(string templatePath,
                                   PatientData patientData,
                                   List<DataItem> dataSource)
        {
            _templatePath = templatePath;
            _patientData = patientData;
            _dataSource = dataSource;
        }

        /* ------------------------------------------------------------------ */
        /*  Export to Excel                                                   */
        /* ------------------------------------------------------------------ */
        public string ExportToExcel()
        {
            if (string.IsNullOrEmpty(outputPath))
            {
                string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string file = $"检测报告_{_patientData.Name}_{ts}.xlsx";
                outputPath = Path.Combine(Path.GetDirectoryName(_templatePath), file);
            }

            ExcelFile wb = ExcelFile.Load(_templatePath);
            var ws = wb.Worksheets[0];

            try
            {
                WritePatientInfo(ws);
                WriteTestParameters(ws);
                WriteLeadData(ws);
                WriteAnalysisResults(ws);

                wb.Save(outputPath);
                return outputPath;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to export to Excel: " + ex.Message, ex);
            }
        }

        /* ------------------------------------------------------------------ */
        /*  Print (no Excel required)                                         */
        /* ------------------------------------------------------------------ */
        /* ------------------------------------------------------------------ */
        /*  Print : generates a report file first, then prints it             */
        /* ------------------------------------------------------------------ */
        public void Print(string printerName = null,
                          bool showDialog = false)
        {
            // 1) Always build / refresh the Excel file on disk
            string reportPath = ExportToExcel();   // <- creates / overwrites

            // 2) Load that file back (ensures we print exactly what was saved)
            ExcelFile wb = ExcelFile.Load(reportPath);

            // 3) Select the printer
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

            // 4) Send to printer via GemBox core API
            if (string.IsNullOrEmpty(targetPrinter))
                wb.Print();                          // default printer
            else
                wb.Print(targetPrinter);             // specific printer
        }

        /* ------------------------------------------------------------------ */
        /*  Write sections                                                    */
        /* ------------------------------------------------------------------ */
        private void WritePatientInfo(ExcelWorksheet ws)
        {
            Set(ws, "A2", "姓名：" + _patientData.Name);
            Set(ws, "D2", "性别：" + _patientData.Gender);
            Set(ws, "J2", "年龄：" + _patientData.Age);
            Set(ws, "A3", "48小时内用药：" + _patientData.MedName);
        }

        private void WriteTestParameters(ExcelWorksheet ws)
        {
            Set(ws, "D5", _patientData.RestingHeartRate);
            Set(ws, "D7", _patientData.TargetHeartRate);
            Set(ws, "D8", _patientData.MaxHeartRate);
            Set(ws, "J8", _patientData.MaxHeartRateRatio.ToString("0.00%"));
            Set(ws, "D9", FormatDuration(_patientData.ExerciseDuration));
            Set(ws, "D10", _patientData.HighFreqQRSDuration);
            Set(ws, "D11", _patientData.MaxVoltage.ToString("0.00"));
        }

        private void WriteLeadData(ExcelWorksheet ws)
        {
            int row = 13;        // first table row in template

            foreach (var di in _dataSource)
            {
                // ws.Cells["C" + row].Value = di.Name; // column C – indicator name (uncomment if needed)

                Set(ws, "D" + row, di.IValue);
                Set(ws, "E" + row, di.IiValue);
                Set(ws, "F" + row, di.IiiValue);
                Set(ws, "G" + row, di.AvrValue);
                Set(ws, "H" + row, di.AvlValue);
                Set(ws, "I" + row, di.AvfValue);
                Set(ws, "J" + row, di.V1Value);
                Set(ws, "K" + row, di.V2Value);
                Set(ws, "L" + row, di.V3Value);
                Set(ws, "M" + row, di.V4Value);
                Set(ws, "N" + row, di.V5Value);
                Set(ws, "O" + row, di.V6Value);

                row++;
            }
        }

        private void WriteAnalysisResults(ExcelWorksheet ws)
        {
            Set(ws, "A23", _patientData.STAnalysisResult);
            Set(ws, "A26", _patientData.FinalAnalysisConclusion);
        }

        /* ------------------------------------------------------------------ */
        /*  Helpers                                                           */
        /* ------------------------------------------------------------------ */
        private static void Set(ExcelWorksheet ws, string cell, object value)
        {
            if (value == null) return;
            string txt = value.ToString();
            if (!string.IsNullOrWhiteSpace(txt))
                ws.Cells[cell].Value = txt;
        }

        private static string FormatDuration(int seconds)
        {
            if (seconds <= 0) return "0:00";
            int m = seconds / 60;
            int s = seconds % 60;
            return $"{m}:{s:00}";
        }
    }
}