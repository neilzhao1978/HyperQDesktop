using System;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// The printer box in the print form's button bar. 打印 goes to the printer chosen here;
    /// the Windows default printer is never changed. The box starts at the printer chosen last
    /// time (remembered per Windows user, shared by the Stress and Rest analyzers), else at
    /// the Windows default. 保存PDF uses no printer: it writes the PDF directly, whatever is chosen.
    /// The Stress and Rest plugins carry the same file.
    /// </summary>
    internal static class PrinterChoice
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(PrinterChoice));

        private static readonly string ChoiceFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BSP", "HyperQ", "PrintPlugin", "printer.txt");

        internal static ComboBox CreateBox()
        {
            var box = new ComboBox
            {
                Name = "cmbPrinters",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left,
                Width = 260,
                Margin = Padding.Empty
            };
            string windowsDefault = null;
            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    box.Items.Add(printer);
                }
                windowsDefault = new PrinterSettings().PrinterName;
            }
            catch (Exception ex)
            {
                // The spooler service is stopped: the box stays empty and printing uses the default.
                _log.Warn("Cannot list the installed printers: " + ex.Message);
            }

            string remembered = ReadChoice();
            if (!string.IsNullOrEmpty(remembered) && box.Items.Contains(remembered))
            {
                box.SelectedItem = remembered;
            }
            else if (!string.IsNullOrEmpty(windowsDefault) && box.Items.Contains(windowsDefault))
            {
                box.SelectedItem = windowsDefault;
            }
            else if (box.Items.Count > 0)
            {
                box.SelectedIndex = 0;
            }
            // Hooked after the first selection, so opening the form does not save anything.
            box.SelectionChangeCommitted += (sender, e) => SaveChoice(box.SelectedItem as string);
            return box;
        }

        /// <summary>The printer chosen in the box, or null for the Windows default.</summary>
        internal static string Selected(ComboBox box)
        {
            return box?.SelectedItem as string;
        }

        private static string ReadChoice()
        {
            try
            {
                return File.Exists(ChoiceFile) ? File.ReadAllText(ChoiceFile).Trim() : null;
            }
            catch (Exception ex)
            {
                _log.Warn("Cannot read the remembered printer: " + ex.Message);
                return null;
            }
        }

        private static void SaveChoice(string printer)
        {
            if (string.IsNullOrEmpty(printer))
            {
                return;
            }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ChoiceFile));
                File.WriteAllText(ChoiceFile, printer);
                _log.Info($"Printer for reports: '{printer}'");
            }
            catch (Exception ex)
            {
                _log.Warn("Cannot remember the printer: " + ex.Message);
            }
        }
    }
}
