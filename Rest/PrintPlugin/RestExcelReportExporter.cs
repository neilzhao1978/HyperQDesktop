using GemBox.Spreadsheet;
using PrintPlugin;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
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

    // Builds a PrintDocument for the report. The host PrintForm chains it into
    // its own print job (PrintForm.Execute(ContinuationPrintDocument)), so the
    // report pages are spooled inside the SAME job instead of as a second job
    // (which makes a PDF printer create a second file).
    public ExcelReportPrintDocument CreatePrintDocument(string filePath)
    {
        return new ExcelReportPrintDocument(RenderToImages(filePath));
    }

    // Renders every printable page of the workbook to an image.
    private static List<System.Drawing.Image> RenderToImages(string filePath)
    {
        ExcelFile wb = ExcelFile.Load(filePath);

        var pages = new List<System.Drawing.Image>();
        var options = new ImageSaveOptions(ImageSaveFormat.Tiff)
        {
            PageCount = int.MaxValue,   // all pages into one multi-frame TIFF
            DpiX = 200,
            DpiY = 200
        };

        using (var ms = new MemoryStream())
        {
            wb.Save(ms, options);
            ms.Position = 0;

            using (var tiff = System.Drawing.Image.FromStream(ms))
            {
                var dimension = new FrameDimension(tiff.FrameDimensionsList[0]);
                int frameCount = tiff.GetFrameCount(dimension);
                for (int i = 0; i < frameCount; i++)
                {
                    tiff.SelectActiveFrame(dimension, i);

                    // Re-draw each frame onto a plain 24bpp white bitmap: some
                    // PDF printer drivers mishandle the pixel formats GDI+
                    // reports for TIFF frames, producing broken output.
                    var page = new System.Drawing.Bitmap(tiff.Width, tiff.Height,
                        System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                    using (var g = System.Drawing.Graphics.FromImage(page))
                    {
                        g.Clear(System.Drawing.Color.White);
                        g.DrawImage(tiff, 0, 0, tiff.Width, tiff.Height);
                    }
                    pages.Add(page);
                }
            }
        }

        return pages;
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
        string[] dataItemNames = { "HFMI", "一级关注", "二级关注", "峰值电压(μV)", "高频QRS波形", "噪声导联" };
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

        ws.Cells["A19"].Value = patientData.ECGAnalysisResult;
        ws.Cells["A22"].Value = patientData.FinalAnalysisConclusion;

        // Save
        workbook.Save(outputPath);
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