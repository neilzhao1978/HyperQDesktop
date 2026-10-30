using System;
using System.Windows.Forms;

namespace EcgDataMasker
{
    internal static class Program
    {
        /// <summary>Files or folders given on the command line (or dropped on the exe) are added to the list.</summary>
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => ShowCrash(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowCrash(e.ExceptionObject as Exception);
            MaskLog.Info("EcgDataMasker started");
            Application.Run(new MaskForm(args));
            MaskLog.Info("EcgDataMasker closed");
        }

        private static void ShowCrash(Exception ex)
        {
            // Type and stack only: the message may name a patient's file.
            MaskLog.Error("Unexpected error: " + ex?.GetType().Name + Environment.NewLine + ex?.StackTrace);
            MessageBox.Show("程序出现意外错误：\n" + ex?.Message + "\n\n详情见日志：" + MaskLog.FilePath,
                "心电数据脱敏", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
