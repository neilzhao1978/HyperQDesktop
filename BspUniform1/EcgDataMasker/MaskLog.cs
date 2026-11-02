using System;
using System.IO;
using System.Text;

namespace EcgDataMasker
{
    /// <summary>
    /// One log file per day, Logs\EcgDataMasker.&lt;yyyyMMdd&gt;.log next to the exe (else under
    /// %LOCALAPPDATA%\BSP\EcgDataMasker\Logs), like the other programs of the suite. It never
    /// holds patient data: files are named by their number in the run, and messages that may
    /// carry a path have it replaced (MaskRunner.Clean).
    /// </summary>
    internal static class MaskLog
    {
        private static readonly object Lock = new object();
        private static string _folder;

        public static string FilePath => Path.Combine(Folder, "EcgDataMasker." + DateTime.Now.ToString("yyyyMMdd") + ".log");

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
                        _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSP", "EcgDataMasker", "Logs");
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

        public static void Error(string message)
        {
            Write("ERROR", message);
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
                // Logging must never stop a run.
            }
        }
    }
}
