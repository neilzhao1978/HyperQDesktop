using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Windows.Forms;

namespace PrintPlugin
{
    public class ExcelReportExporter
    {
        /* ====================================================== */
        /*  Worksheet address constants (adjusted to new template)*/
        /* ====================================================== */

        // Patient information
        private const string CELL_PATIENT_NAME = "C2";
        private const string CELL_PATIENT_GENDER = "E2";
        private const string CELL_PATIENT_AGE = "G2";
        private const string CELL_PATIENT_HEIGHT = "I2";
        private const string CELL_PATIENT_WEIGHT = "L2";
        private const string CELL_PATIENT_BMI = "O2";
        private const string CELL_PATIENT_MEDICATION = "D3";

        // Test parameters
        private const string CELL_RESTING_HR = "D6";
        private const string CELL_MAX_HR = "D8";
        private const string CELL_MAX_HR_RATIO = "J8";
        private const string CELL_EXERCISE_DURATION = "D9";
        private const string CELL_HIGH_FREQ_QRS_DURATION = "D10";
        private const string CELL_INIT_VOLTAGE = "D11";
        private const string CELL_MAX_VOLTAGE = "D12";
        // If Target HR is present elsewhere, please specify row/column!

        // Lead-data table (first data row):
        private const int LEAD_TABLE_START_ROW = 14; // row index in template (1-based)
        private static readonly string[] LEAD_TABLE_COLS =
            { "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O" };

        // Analysis results / conclusions:
        private const string CELL_CONCLUSION_TITLE = "A21"; // just the word "结论："
        private const string CELL_CONCLUSION_VAL = "A23"; // conclusion result field
        private const string CELL_SPORTS_TEST = "B21"; // first report text
        private const string CELL_ST_ANALYSIS_RESULT = "B25"; // (if you want, adjust as needed)
        private const string CELL_FINAL_CONCLUSION = "A26"; // (if you want, adjust as needed)

        /* ====================================================== */
        /*  Fields / properties                                   */
        /* ====================================================== */

        private readonly string _templatePath;
        private readonly PatientData _patientData;
        private readonly List<DataItem> _dataSource;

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
                                   List<DataItem> dataSource)
        {
            _templatePath = templatePath;
            _patientData = patientData;
            _dataSource = dataSource;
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
            var ws = wb.Worksheets[0];
            
            try
            {
                WritePatientInfo(ws);
                WriteTestParameters(ws);
                WriteLeadData(ws);
                WriteAnalysisResults(ws);

                wb.Save(_outputPath);
                return _outputPath;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to export to Excel: " + ex.Message, ex);
            }
        }

        public void Print(string filePath, string documentName = "Spreadsheet", string printerName = null, bool showDialog = false)
        {
            string reportPath = ExportToExcel();
            ExcelFile wb = ExcelFile.Load(reportPath);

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
            wb.Print(targetPrinter, printOptions);             // specific printer
        }

        private void WritePatientInfo(ExcelWorksheet ws)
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
            Set(ws, CELL_PATIENT_NAME, _patientData.Name);
            Set(ws, CELL_PATIENT_GENDER, _patientData.Gender);
            Set(ws, CELL_PATIENT_AGE, _patientData.Age);
            Set(ws, CELL_PATIENT_HEIGHT, _patientData.Height);
            Set(ws, CELL_PATIENT_WEIGHT, _patientData.Weight);
            Set(ws, CELL_INIT_VOLTAGE, _patientData.MinInitVoltage);
            Set(ws, CELL_PATIENT_BMI, _patientData.BMI);
            Set(ws, CELL_PATIENT_MEDICATION, _patientData.MedName);
        }

        private void WriteTestParameters(ExcelWorksheet ws)
        {
            Set(ws, CELL_RESTING_HR, _patientData.RestingHeartRate);
            Set(ws, CELL_MAX_HR, _patientData.MaxHeartRate);
            Set(ws, CELL_MAX_HR_RATIO, _patientData.MaxHeartRateRatio.ToString("0.00%"));
            Set(ws, CELL_EXERCISE_DURATION, FormatDuration(_patientData.ExerciseDuration));
            Set(ws, CELL_HIGH_FREQ_QRS_DURATION, _patientData.HighFreqQRSDuration);
            Set(ws, CELL_MAX_VOLTAGE, _patientData.MaxVoltage.ToString("0.00"));
        }

        private void WriteLeadData(ExcelWorksheet ws)
        {
            int row = LEAD_TABLE_START_ROW;
            foreach (var di in _dataSource)
            {
                // ws.Cells["C" + row].Value = di.Name; // column C – indicator name (optional)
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
            Set(ws, CELL_CONCLUSION_VAL, _patientData.STAnalysisResult);           // Or whichever result(s) you want here
            Set(ws, CELL_FINAL_CONCLUSION, _patientData.FinalAnalysisConclusion);    // Or whichever result(s) you want here
        }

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