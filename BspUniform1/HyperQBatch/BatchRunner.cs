using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HyperQBatch
{
    internal enum JobState
    {
        Waiting,     // 待处理
        Analyzing,   // 分析中
        Reporting,   // 生成报告中
        Done,        // 完成
        Failed,      // 失败
        Stopped      // 已停止 (not started before 停止)
    }

    internal sealed class BatchJob
    {
        public Recording Recording;
        public JobState State = JobState.Waiting;
        public string Message = "";
        public int Index;
    }

    internal sealed class BatchOptions
    {
        public string OutputFolder;
        public bool WithReports;
        public int Workers;
        public string StressTools;
        public string RestTools;

        public string ToolFolder(TestKind kind)
        {
            return kind == TestKind.Stress ? StressTools : RestTools;
        }
    }

    /// <summary>
    /// Runs the batch: Workers jobs at a time, each in the analyzers' own command-line tools.
    /// <list type="number">
    /// <item>A recording without a _bsp is analyzed by HyperQAnalysisCli / HyperQAnalysisRestCli,
    /// which writes the _bsp next to the XML (and uses one license test, like the GUI).</item>
    /// <item>The _bsp is copied to the output folder.</item>
    /// <item>With reports, HyperQReportCli / HyperQReportRestCli -out writes &lt;name&gt;-S|R .xlsx
    /// and .pdf there (skipped when that PDF is there already).</item>
    /// </list>
    /// Every worker has its own slot number, and with it its own folder for the native engine,
    /// whose log is not safe to share between processes: the analysis CLIs get it through their
    /// HYPERQ(REST)CLI_ENGINE_DIR variable, the report CLIs (which open the engine too) as their
    /// working folder. 停止 lets running jobs finish and starts no new ones; Kill (closing the
    /// window) ends the running tools.
    /// </summary>
    internal sealed class BatchRunner
    {
        private static readonly TimeSpan AnalysisTimeout = TimeSpan.FromMinutes(20);
        private static readonly TimeSpan ReportTimeout = TimeSpan.FromMinutes(10);

        private readonly List<BatchJob> _jobs;
        private readonly BatchOptions _options;
        private readonly ConcurrentQueue<BatchJob> _queue;
        private readonly HashSet<Process> _running = new HashSet<Process>();
        private volatile bool _stopRequested;
        private int _activeWorkers;

        public event Action<BatchJob> JobChanged;
        public event Action Finished;

        public BatchRunner(List<BatchJob> jobs, BatchOptions options)
        {
            _jobs = jobs;
            _options = options;
            _queue = new ConcurrentQueue<BatchJob>(jobs);
        }

        public bool IsRunning => Volatile.Read(ref _activeWorkers) > 0;

        public void Start()
        {
            Directory.CreateDirectory(_options.OutputFolder);
            int workers = Math.Max(1, Math.Min(_options.Workers, _jobs.Count));
            BatchLog.Info("Batch started: " + _jobs.Count + " recordings, " + workers + " workers, output "
                + _options.OutputFolder + (_options.WithReports ? ", with reports" : ", _bsp only"));
            _activeWorkers = workers;
            for (int slot = 1; slot <= workers; slot++)
            {
                int mySlot = slot;
                Task.Factory.StartNew(() => Work(mySlot), TaskCreationOptions.LongRunning);
            }
        }

        public void Stop()
        {
            _stopRequested = true;
            BatchLog.Info("Stop requested");
        }

        // Closing the window: end the running tools as well.
        public void Kill()
        {
            _stopRequested = true;
            lock (_running)
            {
                foreach (Process process in _running)
                {
                    try
                    {
                        process.Kill();
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        private void Work(int slot)
        {
            try
            {
                BatchJob job;
                while (!_stopRequested && _queue.TryDequeue(out job))
                {
                    try
                    {
                        ProcessJob(job, slot);
                    }
                    catch (Exception ex)
                    {
                        BatchLog.Error("Job " + job.Recording.XmlPath + " failed", ex);
                        Set(job, JobState.Failed, ex.Message);
                    }
                }
            }
            finally
            {
                if (Interlocked.Decrement(ref _activeWorkers) == 0)
                {
                    BatchJob left;
                    while (_queue.TryDequeue(out left))
                    {
                        Set(left, JobState.Stopped, "未处理（已停止）");
                    }
                    BatchLog.Info("Batch finished: " + _jobs.Count(j => j.State == JobState.Done) + " done, "
                        + _jobs.Count(j => j.State == JobState.Failed) + " failed, "
                        + _jobs.Count(j => j.State == JobState.Stopped) + " not started");
                    Finished?.Invoke();
                }
            }
        }

        private void ProcessJob(BatchJob job, int slot)
        {
            Recording recording = job.Recording;
            string tools = _options.ToolFolder(recording.Kind);
            List<string> notes = new List<string>();

            // 1. Analysis, unless the recording has its _bsp already.
            if (!recording.IsAnalyzed)
            {
                Set(job, JobState.Analyzing, "正在分析…");
                string engineDir = Path.Combine(tools, "log", "engine", "batch" + slot);
                ToolResult analysis = RunTool(Path.Combine(tools, Tools.AnalysisCli(recording.Kind)),
                    Quote(recording.XmlPath), tools,
                    new Dictionary<string, string> { { Tools.EngineDirVariable(recording.Kind), engineDir } },
                    AnalysisTimeout);
                if (!recording.IsAnalyzed)
                {
                    Set(job, JobState.Failed, "分析失败：" + analysis.Summary);
                    return;
                }
                notes.Add("已分析");
            }
            else
            {
                notes.Add("已有分析结果");
            }

            // 2. The _bsp into the output folder (it stays next to the XML as well).
            string bspCopy = Path.Combine(_options.OutputFolder, Path.GetFileName(recording.BspPath));
            if (!string.Equals(Path.GetFullPath(bspCopy), Path.GetFullPath(recording.BspPath), StringComparison.OrdinalIgnoreCase))
            {
                if (!File.Exists(bspCopy) || File.GetLastWriteTimeUtc(bspCopy) < File.GetLastWriteTimeUtc(recording.BspPath))
                {
                    File.Copy(recording.BspPath, bspCopy, true);
                }
            }

            // 3. Excel and PDF.
            if (_options.WithReports)
            {
                string pdf = recording.ReportPdf(_options.OutputFolder);
                if (File.Exists(pdf))
                {
                    notes.Add("报告已存在");
                }
                else
                {
                    Set(job, JobState.Reporting, string.Join("，", notes) + "，正在生成报告…");
                    string reportDir = Path.Combine(tools, "log", "engine", "report" + slot);
                    Directory.CreateDirectory(reportDir);
                    ToolResult report = RunTool(Path.Combine(tools, Tools.ReportCli(recording.Kind)),
                        "-out " + Quote(_options.OutputFolder) + " " + Quote(recording.BspPath), reportDir, null, ReportTimeout);
                    if (!File.Exists(pdf))
                    {
                        Set(job, JobState.Failed, string.Join("，", notes) + "；报告失败：" + report.Summary);
                        return;
                    }
                    notes.Add("已生成报告");
                }
            }
            Set(job, JobState.Done, string.Join("，", notes));
        }

        private void Set(BatchJob job, JobState state, string message)
        {
            job.State = state;
            job.Message = message;
            JobChanged?.Invoke(job);
        }

        private static string Quote(string path)
        {
            return "\"" + path + "\"";
        }

        private sealed class ToolResult
        {
            public int ExitCode;
            public bool TimedOut;
            public readonly List<string> Lines = new List<string>();

            // The tool's last words, for the 说明 column.
            public string Summary
            {
                get
                {
                    if (TimedOut)
                    {
                        return "超时，已终止";
                    }
                    string last;
                    lock (Lines)
                    {
                        last = Lines.LastOrDefault(l => l.Trim().Length > 0);
                    }
                    return (last ?? "无输出").Trim() + "（退出码 " + ExitCode + "）";
                }
            }
        }

        private ToolResult RunTool(string exe, string arguments, string workingDirectory,
            Dictionary<string, string> environment, TimeSpan timeout)
        {
            ToolResult result = new ToolResult();
            ProcessStartInfo info = new ProcessStartInfo(exe, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = workingDirectory
            };
            if (environment != null)
            {
                foreach (KeyValuePair<string, string> pair in environment)
                {
                    info.EnvironmentVariables[pair.Key] = pair.Value;
                }
            }
            BatchLog.Info("Starting " + exe + " " + arguments);
            Stopwatch stopwatch = Stopwatch.StartNew();
            using (Process process = new Process { StartInfo = info })
            {
                DataReceivedEventHandler collect = (s, e) =>
                {
                    if (e.Data != null)
                    {
                        lock (result.Lines)
                        {
                            result.Lines.Add(e.Data);
                        }
                    }
                };
                process.OutputDataReceived += collect;
                process.ErrorDataReceived += collect;
                process.Start();
                lock (_running)
                {
                    _running.Add(process);
                }
                try
                {
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    if (!process.WaitForExit((int)timeout.TotalMilliseconds))
                    {
                        result.TimedOut = true;
                        try
                        {
                            process.Kill();
                        }
                        catch (Exception)
                        {
                        }
                    }
                    process.WaitForExit();
                    result.ExitCode = result.TimedOut ? -1 : process.ExitCode;
                }
                finally
                {
                    lock (_running)
                    {
                        _running.Remove(process);
                    }
                }
            }
            BatchLog.Info(Path.GetFileName(exe) + " finished in " + stopwatch.Elapsed.TotalSeconds.ToString("0.0")
                + " s, exit code " + result.ExitCode + (result.TimedOut ? " (timed out)" : ""));
            if (result.ExitCode != 0)
            {
                lock (result.Lines)
                {
                    BatchLog.Warn(string.Join(Environment.NewLine, result.Lines.Skip(Math.Max(0, result.Lines.Count - 20))));
                }
            }
            return result;
        }
    }
}
