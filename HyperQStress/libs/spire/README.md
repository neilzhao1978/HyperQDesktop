# Free Spire.XLS for the print plugin

`Spire.XLS.dll` and `Spire.Pdf.dll`, the net40 build of the NuGet package `FreeSpire.XLS` 12.7.0 (e-iceblue). The launcher (BspUniform1) uses the same package version, so `System\` and the analyzer folders carry the same files.

The print plugin draws the report table pages of 打印 / 保存PDF with it (`Workbook.SaveAsImage`, 200 DPI; `ExcelReportExporter` / `RestExcelReportExporter`). GemBox.Spreadsheet still writes the report xlsx. GemBox drew the pages through WPF until 2026-11-03, and its text did not come out in 宋体 on every PC; Spire draws with GDI+. It references both DLLs with `Private=false`; the exe project copies them next to the exe.

Free edition limits: 5 sheets per workbook and 200 rows per sheet when reading or writing XLS / PDF, and 3 pages of PDF output. The report is one sheet of about 40 rows drawn to one page image, and no limit applies to images. The same files are in the other analyzer's `libs\spire\`.
