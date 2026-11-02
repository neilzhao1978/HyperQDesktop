using System;
using System.Threading;
using System.Windows.Forms;

namespace HyperQBatch
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => ShowCrash(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowCrash(e.ExceptionObject as Exception);
            BatchLog.Info("HyperQBatch started");
            Application.Run(new BatchForm());
            BatchLog.Info("HyperQBatch closed");
        }

        private static void ShowCrash(Exception ex)
        {
            BatchLog.Error("Unexpected error", ex);
            MessageBox.Show("程序出现意外错误：\n" + ex?.Message + "\n\n详情见日志：" + BatchLog.FilePath,
                "HyperQ 批量分析", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
