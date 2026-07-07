namespace EcgDongshengWinForms.Utils;

public static class LogHelper
{
    private static readonly object LockObj = new();

    public static void Info(string message) => Write("INFO", message);
    public static void Error(string message) => Write("ERROR", message);

    private static void Write(string level, string message)
    {
        lock (LockObj)
        {
            Directory.CreateDirectory("logs");
            var file = Path.Combine("logs", DateTime.Now.ToString("yyyyMMdd") + ".log");
            File.AppendAllText(file, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}");
        }
    }
}
