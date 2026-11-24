using System;
using System.IO;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// The 同时保存Excel box in the print form's button bar. When it is ticked, 保存PDF also
    /// copies the report's Excel file (the one written to the report folder) next to the PDF,
    /// under the PDF's name with .xlsx. The choice is remembered per Windows user, shared by
    /// the Stress and Rest analyzers. The Stress and Rest plugins carry the same file.
    /// </summary>
    internal static class ExcelCopyChoice
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ExcelCopyChoice));

        private static readonly string ChoiceFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BSP", "HyperQ", "PrintPlugin", "save_excel.txt");

        internal static CheckBox CreateBox()
        {
            var box = new CheckBox
            {
                Name = "chkSaveExcel",
                Text = "同时保存Excel",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 16, 0),   // centred on the 34 px buttons
                Checked = ReadChoice()
            };
            new ToolTip().SetToolTip(box, "保存PDF时，将对应的Excel报告一并保存到PDF所在的文件夹。");
            // Hooked after the first value, so opening the form does not save anything.
            box.CheckedChanged += (sender, e) => SaveChoice(box.Checked);
            return box;
        }

        /// <summary>
        /// Copies the report workbook next to the PDF (same name, .xlsx) and returns the copy's
        /// path; null when the box is not ticked. Throws when the copy fails.
        /// </summary>
        internal static string CopyNextToPdf(CheckBox box, string excelPath, string pdfPath)
        {
            if (box == null || !box.Checked || string.IsNullOrEmpty(excelPath) || string.IsNullOrEmpty(pdfPath))
            {
                return null;
            }
            string target = Path.ChangeExtension(pdfPath, ".xlsx");
            if (string.Equals(Path.GetFullPath(target), Path.GetFullPath(excelPath), StringComparison.OrdinalIgnoreCase))
            {
                return target;   // the PDF was saved into the report folder: the workbook is already there
            }
            File.Copy(excelPath, target, true);
            _log.Info($"Excel report saved with the PDF: {target}");
            return target;
        }

        private static bool ReadChoice()
        {
            try
            {
                return File.Exists(ChoiceFile) && File.ReadAllText(ChoiceFile).Trim() == "1";
            }
            catch (Exception ex)
            {
                _log.Warn("Cannot read the remembered 同时保存Excel choice: " + ex.Message);
                return false;
            }
        }

        private static void SaveChoice(bool saveExcel)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ChoiceFile));
                File.WriteAllText(ChoiceFile, saveExcel ? "1" : "0");
                _log.Info($"Save Excel with PDF: {saveExcel}");
            }
            catch (Exception ex)
            {
                _log.Warn("Cannot remember the 同时保存Excel choice: " + ex.Message);
            }
        }
    }
}
