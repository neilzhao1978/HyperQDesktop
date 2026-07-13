using GemBox.Spreadsheet;
using PrintPlugin;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

public class RestExcelReportExporter
{
    private RestPatientData patientData;
    private List<DataItem> dataSource;

    public RestExcelReportExporter(RestPatientData patientData, List<DataItem> dataSource)
    {
        this.patientData = patientData;
        this.dataSource = dataSource;
    }

    // Added documentName parameter
    public void Print(string filePath, string documentName = "Spreadsheet", string printerName = null, bool showDialog = false)
    {
        ExcelFile wb = ExcelFile.Load(filePath);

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

    public void ExportToExcel(string templatePath, string outputPath)
    {
        // If you use the free, public version
        SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");

        // Load template
        var workbook = ExcelFile.Load(templatePath);
        var ws = workbook.Worksheets[0]; // Or use named sheet if you like

        // ------- Write single-value fields, adjust cell addresses as per template -------
        ws.Cells["B2"].Value = patientData.Name;
        ws.Cells["D2"].Value = patientData.Gender;
        ws.Cells["F2"].Value = patientData.Age;
        ws.Cells["H2"].Value = patientData.Height;
        ws.Cells["K2"].Value = patientData.Weight;
        ws.Cells["N2"].Value = patientData.BMI.ToString("0.00");
        ws.Cells["C3"].Value = string.IsNullOrEmpty(patientData.MedName) ? "无" : patientData.MedName;

        // Main indicators, row 7 (the "结果" row)
        ws.Cells["B7"].Value = patientData.RestingHeartRate;        // 静息心率（次/分）
        ws.Cells["C7"].Value = patientData.HighFreqQRSDuration;     // 高频QRS时限(ms)
        ws.Cells["E7"].Value = patientData.PeakVoltageMax;          // 最高峰值电压(μV)
        ws.Cells["G7"].Value = patientData.PeakVoltageMin;          // 最低峰值电压(μV)
        ws.Cells["I7"].Value = patientData.PeakVoltageAvg12;        // 12导峰值电压平均值
        ws.Cells["K7"].Value = patientData.PeakVoltageAvgLimb;      // 肢导峰值电压平均值
        ws.Cells["M7"].Value = patientData.PeakVoltageAvgChest;     // 胸导峰值电压平均值
        ws.Cells["O7"].Value = patientData.VoltageRatioLimbChest;   // 电压比值（肢导/胸导）

        // ------- Write 12-lead array fields from DataItem -------
        string[] dataItemNames = { "HFMI", "一级关注", "二级关注", "峰值电压(μV)", "高频QRS波形", "噪声导联", "自研指数" };
        int itemStartCol = 2; // B column (1-indexed for GemBox; 0-based in code)
        int itemStartRow = 10; // Assuming starts at row 25 in Excel (0-based in code)

        for (int n = 0; n < dataItemNames.Length; n++)
        {
            DataItem item = dataSource.Find(d => d.Name == dataItemNames[n]);
            if (item == null) continue;

            string[] arr = new string[]
            {
                item.IValue, item.IiValue, item.IiiValue, item.AvrValue, item.AvlValue, item.AvfValue,
                item.V1Value, item.V2Value, item.V3Value, item.V4Value, item.V5Value, item.V6Value
            };

            for (int m = 0; m < arr.Length; m++)
            {
                ws.Cells[itemStartRow + n, itemStartCol + m].Value = arr[m];
            }
        }

        ws.Cells["A20"].Value = patientData.ECGAnalysisResult;
        ws.Cells["A23"].Value = patientData.FinalAnalysisConclusion;

        // Save
        workbook.Save(outputPath);
    }
}