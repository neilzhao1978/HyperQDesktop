using System;
using System.IO;
using System.Text;

namespace HyperQBatch
{
    /// <summary>
    /// One log file per day, Logs\HyperQBatch.&lt;yyyyMMdd&gt;.log next to the exe (else under
    /// %LOCALAPPDATA%\BSP\HyperQBatch\Logs), like the other programs of the suite. Every child
    /// program started, its exit code and run time, and every failure go here.
    /// </summary>
    internal static class BatchLog
    {
        private static readonly object Lock = new object();
        private static string _folder;

        public static string FilePath => Path.Combine(Folder, "HyperQBatch." + DateTime.Now.ToString("yyyyMMdd") + ".log");

        private static string Folder
        {
            get
            {
                if (_folder == null)
                {
                    _folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                    try
                    {
                        Directory.CreateDirectory(_folder);
                        File.AppendAllText(Path.Combine(_folder, ".write-test"), "");
                        File.Delete(Path.Combine(_folder, ".write-test"));
                    }
                    catch (Exception)
                    {
                        _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSP", "HyperQBatch", "Logs");
                        Directory.CreateDirectory(_folder);
                    }
                }
                return _folder;
            }
        }

        public static void Info(string message)
        {
            Write("INFO ", message);
        }

        public static void Warn(string message)
        {
            Write("WARN ", message);
        }

        public static void Error(string message, Exception ex = null)
        {
            Write("ERROR", message + (ex != null ? Environment.NewLine + ex : ""));
        }

        private static void Write(string level, string message)
        {
            try
            {
                lock (Lock)
                {
                    File.AppendAllText(FilePath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss,fff") + " " + level + " " + message + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (Exception)
            {
                // Logging must never stop a batch.
            }
        }
    }
}
