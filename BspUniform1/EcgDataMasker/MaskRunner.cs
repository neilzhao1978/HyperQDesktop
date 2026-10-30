using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace EcgDataMasker
{
    internal enum InputKind { EcgXml, PdfReport, Unsupported }

    internal enum JobState { Waiting, Running, Done, Warning, Failed }

    internal sealed class MaskJob
    {
        public int Index;
        public string Source;
        public InputKind Kind;
        public JobState State;
        public string Output = "";
        public string Message = "";
        public PatientIdentity Patient;

        public string KindText => Kind == InputKind.EcgXml ? "心电XML" : Kind == InputKind.PdfReport ? "PDF报告" : "不支持";

        public static InputKind Classify(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension == ".xml" && EcgXmlMasker.IsAnnotatedEcg(path)) return InputKind.EcgXml;
            if (extension == ".pdf" && PdfReportMasker.IsPdf(path)) return InputKind.PdfReport;
            return InputKind.Unsupported;
        }
    }

    /// <summary>
    /// Masks the files of one run in order on a worker thread: first the identity of every XML
    /// is read (so a patient's reports know the values to hide even when they come first), then
    /// each file is written to the output folder and checked once more for the original values.
    /// The originals are not changed, unless outputFolder is null: then each file is replaced
    /// by its masked copy (under the masked name, in the same folder).
    /// </summary>
    internal sealed class MaskRunner
    {
        private readonly List<MaskJob> _jobs;
        private readonly string _outputFolder;
        private readonly MaskSession _session;
        private volatile bool _stop;

        public event Action<MaskJob> JobChanged;
        public event Action Finished;

        /// <param name="outputFolder">Where the masked copies go; null to replace the originals.</param>
        public MaskRunner(List<MaskJob> jobs, string outputFolder, MaskOptions options)
        {
            _jobs = jobs;
            _outputFolder = outputFolder;
            _session = new MaskSession(options);
        }

        public bool IsRunning { get; private set; }

        public void Start()
        {
            IsRunning = true;
            Task.Factory.StartNew(Run, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        public void Stop()
        {
            _stop = true;
        }

        private void Run()
        {
            try
            {
                MaskLog.Info("Masking " + _jobs.Count + " files; fields: " + string.Join(",", _session.Options.Fields.OrderBy(f => f))
                    + (_session.Options.Has(MaskField.ExamDate) ? "; dates shifted" : ""));
                if (_outputFolder != null)
                {
                    Directory.CreateDirectory(_outputFolder);
                }
                else
                {
                    MaskLog.Info("Replacing the original files");
                }
                foreach (MaskJob job in _jobs.Where((MaskJob j) => j.Kind == InputKind.EcgXml))
                {
                    try
                    {
                        job.Patient = EcgXmlMasker.ReadIdentity(job.Source);
                        _session.AddPatient(job.Patient);
                    }
                    catch (Exception ex)
                    {
                        MaskLog.Warn("File " + (job.Index + 1) + ": cannot read the patient data: " + Clean(ex, job));
                    }
                }
                HashSet<string> written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (MaskJob job in _jobs)
                {
                    if (_stop) break;
                    if (job.Kind == InputKind.Unsupported)
                    {
                        Set(job, JobState.Failed, "不是心电XML或PDF文件，已跳过");
                        continue;
                    }
                    Set(job, JobState.Running, "处理中…");
                    try
                    {
                        Process(job, written);
                    }
                    catch (Exception ex)
                    {
                        MaskLog.Error("File " + (job.Index + 1) + " failed: " + Clean(ex, job));
                        Set(job, JobState.Failed, "失败：" + ex.Message.Replace(job.Source, Path.GetFileName(job.Source)));
                    }
                }
            }
            finally
            {
                IsRunning = false;
                Finished?.Invoke();
            }
        }

        private void Process(MaskJob job, HashSet<string> written)
        {
            // In place, the masked copy is written beside the original and only then replaces it,
            // so a failure leaves the original as it was.
            string folder = _outputFolder ?? Path.GetDirectoryName(job.Source);
            string temp = Path.Combine(folder, "~masking-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                int replaced;
                int removed = 0;
                bool fontMissing = false;
                PatientIdentity patient;
                if (job.Kind == InputKind.EcgXml)
                {
                    patient = _session.Patients.FirstOrDefault((PatientIdentity p) => job.Patient != null && p.SamePerson(job.Patient)) ?? job.Patient ?? new PatientIdentity();
                    replaced = EcgXmlMasker.Mask(job.Source, temp, patient, _session);
                }
                else
                {
                    PdfReportMasker.Result result = PdfReportMasker.Mask(job.Source, temp, _session);
                    patient = result.Patient ?? new PatientIdentity();
                    replaced = result.Replaced;
                    removed = result.Removed;
                    fontMissing = result.FontMissing;
                }

                string name = EcgXmlMasker.MaskedFileName(Path.GetFileName(job.Source), patient, _session);
                string target;
                string sourceLeft = null;
                if (_outputFolder == null && string.Equals(name, Path.GetFileName(job.Source), StringComparison.OrdinalIgnoreCase))
                {
                    // In place, same name: the masked copy takes the original's place.
                    target = job.Source;
                    File.Replace(temp, target, null);
                }
                else
                {
                    target = UniquePath(Path.Combine(folder, name), job.Source, written);
                    File.Move(temp, target);
                    if (_outputFolder == null)
                    {
                        // In place under the masked name: the original goes.
                        try
                        {
                            File.Delete(job.Source);
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                        {
                            sourceLeft = ex.Message;
                        }
                    }
                }
                written.Add(target);
                job.Output = target;

                List<string> originals = Originals(_session.Options, job.Kind == InputKind.EcgXml ? new[] { patient } : _session.Patients.ToArray());
                List<string> left = job.Kind == InputKind.EcgXml ? EcgXmlMasker.Leftovers(target, originals) : PdfReportMasker.Leftovers(target, originals);
                // The output's file name must not give anyone away either.
                string outputName = Path.GetFileNameWithoutExtension(target);
                List<string> leftInName = Originals(_session.Options, _session.Patients.ToArray()).Distinct()
                    .Where((string o) => o.All(char.IsDigit) ? Regex.IsMatch(outputName, "(?<![0-9])" + Regex.Escape(o) + "(?![0-9])") : outputName.Contains(o))
                    .ToList();
                if (leftInName.Count > 0)
                {
                    left.Add("文件名");
                }
                string summary = "替换 " + replaced + " 处" + (removed > 0 ? "，删除 " + removed + " 处" : "");
                if (fontMissing)
                {
                    summary += "（本机没有含替换姓名所需字符的字体，姓名只删除未写入）";
                }
                if (patient.IsEmpty && job.Kind == InputKind.PdfReport)
                {
                    summary += "；未找到对应的患者信息，只隐藏了日期等通用内容";
                }
                if (sourceLeft != null)
                {
                    MaskLog.Warn("File " + (job.Index + 1) + ": the original could not be deleted");
                    Set(job, JobState.Warning, summary + "；注意：原文件无法删除，请手动删除");
                }
                else if (left.Count > 0)
                {
                    MaskLog.Warn("File " + (job.Index + 1) + ": " + left.Count + " original values are still in the output");
                    Set(job, JobState.Warning, summary + "；注意：输出中仍有 " + left.Count + " 处原始信息，请检查");
                }
                else
                {
                    MaskLog.Info("File " + (job.Index + 1) + " (" + job.Kind + "): " + replaced + " replaced, " + removed + " removed, check passed");
                    Set(job, patient.IsEmpty && job.Kind == InputKind.PdfReport ? JobState.Warning : JobState.Done, summary + "；检查通过");
                }
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        // The values of the chosen fields that must not survive.
        private static List<string> Originals(MaskOptions options, IEnumerable<PatientIdentity> patients)
        {
            List<string> values = new List<string>();
            foreach (PatientIdentity p in patients.Where((PatientIdentity p) => p != null))
            {
                if (options.Has(MaskField.Name) && p.Name.Length >= 2) values.Add(p.Name);
                if (options.Has(MaskField.PatientId) && p.PatientId.Length >= 4) values.Add(p.PatientId);
                if (options.Has(MaskField.ExamId)) values.AddRange(p.ExamIds.Where((string e) => e.Length >= 4));
                if (options.Has(MaskField.Hospital)) values.AddRange(p.Hospitals.Where((string h) => h.Length >= 2));
                if (options.Has(MaskField.Doctor)) values.AddRange(p.Doctors.Where((string d) => d.Length >= 2));
                if (options.Has(MaskField.Device)) values.AddRange(p.Devices.Where((string d) => d.Length >= 4));
                if (options.Has(MaskField.BirthDate) && p.BirthDate.Length >= 8) values.Add(p.BirthDate);
            }
            return values;
        }

        // Never the source itself, never a file written earlier in this run.
        private static string UniquePath(string path, string source, HashSet<string> written)
        {
            string folder = Path.GetDirectoryName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);
            string candidate = path;
            for (int i = 2; File.Exists(candidate) || written.Contains(candidate) ||
                string.Equals(Path.GetFullPath(candidate), Path.GetFullPath(source), StringComparison.OrdinalIgnoreCase); i++)
            {
                candidate = Path.Combine(folder, name + " (" + i + ")" + extension);
            }
            return candidate;
        }

        private void Set(MaskJob job, JobState state, string message)
        {
            job.State = state;
            job.Message = message;
            JobChanged?.Invoke(job);
        }

        // An exception for the log without the file's path (its name may be the patient's).
        private static string Clean(Exception ex, MaskJob job)
        {
            string text = ex.GetType().Name + ": " + ex.Message + Environment.NewLine + ex.StackTrace;
            return text.Replace(job.Source, "<file " + (job.Index + 1) + ">")
                .Replace(Path.GetFileName(job.Source), "<file " + (job.Index + 1) + ">");
        }
    }
}
