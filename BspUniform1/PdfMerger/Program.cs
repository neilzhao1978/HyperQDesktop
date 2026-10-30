using System;
using System.Windows.Forms;

namespace PdfMerger
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var form = new MainForm();
            // The window shows the exe's own icon (ApplicationIcon) instead of the default one.
            form.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Application.Run(form);
        }
    }
}
