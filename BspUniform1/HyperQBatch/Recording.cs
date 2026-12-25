using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace HyperQBatch
{
    internal enum TestKind
    {
        Stress,
        Rest
    }

    /// <summary>
    /// One recording of the batch: its XML, what kind of test it is, and where its results go.
    /// The analyzers write the result as &lt;name&gt;_bsp next to the XML; the reports are named
    /// &lt;name&gt;-S / &lt;name&gt;-R (.xlsx and .pdf) as the report CLIs and the print window name them.
    /// </summary>
    internal sealed class Recording
    {
        public string XmlPath;
        public string DisplayName;   // relative to the data folder
        public TestKind Kind;

        public string BaseName => Path.GetFileNameWithoutExtension(XmlPath);
        public string BspPath => Path.Combine(Path.GetDirectoryName(XmlPath), BaseName + "_bsp");
        public string ReportSuffix => Kind == TestKind.Stress ? "-S" : "-R";
        public bool IsAnalyzed => File.Exists(BspPath);

        public string ReportPdf(string outputFolder)
        {
            return Path.Combine(outputFolder, BaseName + ReportSuffix + ".pdf");
        }
    }

    /// <summary>
    /// Finds the recordings in a folder and tells stress from rest with the same header probe
    /// as the analyzers (Rest's TestFileType.IsStressFile): an Edan FDA-XML (AnnotatedECG) is a
    /// stress test when &lt;exerciseTime value="onset recovery"&gt; has an onset above 0, a
    /// Schiller XML when &lt;rectype&gt; is EXERCISE_ECG. The probe stops at the waveform data, so
    /// even a 40 MB recording is classified in milliseconds.
    /// </summary>
    internal static class RecordingScanner
    {
        public sealed class Result
        {
            public readonly List<Recording> Recordings = new List<Recording>();
            public readonly List<string> Skipped = new List<string>();
        }

        public static Result Scan(string folder, bool includeSubfolders)
        {
            Result result = new Result();
            List<string> allFiles = EnumerateRecordingFiles(folder, includeSubfolders, result.Skipped).ToList();
            HashSet<string> companionDats = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in allFiles)
            {
                if (file.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    string dat = Path.ChangeExtension(file, ".dat");
                    if (File.Exists(dat) && DAQInterface.Edan.EdanDatFile.FindDatFile(file) != null)
                    {
                        companionDats.Add(dat);
                    }
                }
            }
            foreach (string file in allFiles)
            {
                string name = Path.GetFileName(file);
                if (name.EndsWith("_vis.xml", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (file.EndsWith(".dat", StringComparison.OrdinalIgnoreCase) && companionDats.Contains(file))
                {
                    continue;
                }
                // The launcher's rest conversion writes new_<name>.xml beside the original.
                if (name.StartsWith("new_", StringComparison.OrdinalIgnoreCase)
                    && File.Exists(Path.Combine(Path.GetDirectoryName(file), name.Substring(4))))
                {
                    continue;
                }
                TestKind kind;
                if (TryClassify(file, out kind))
                {
                    result.Recordings.Add(new Recording
                    {
                        XmlPath = file,
                        DisplayName = RelativeName(folder, file),
                        Kind = kind
                    });
                }
            }
            return result;
        }

        // Walks the tree with an explicit stack: one unreadable folder loses only itself.
        private static IEnumerable<string> EnumerateRecordingFiles(string root, bool recurse, List<string> skipped)
        {
            Stack<string> folders = new Stack<string>();
            folders.Push(root);
            while (folders.Count > 0)
            {
                string folder = folders.Pop();
                List<string> files = new List<string>();
                string[] subfolders;
                try
                {
                    files.AddRange(Directory.GetFiles(folder, "*.xml"));
                    files.AddRange(Directory.GetFiles(folder, "*.dat"));
                    subfolders = recurse ? Directory.GetDirectories(folder) : new string[0];
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    skipped.Add(folder + "：" + ex.Message);
                    BatchLog.Warn("Cannot read " + folder + ": " + ex.Message);
                    continue;
                }
                foreach (string file in files.OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    yield return file;
                }
                foreach (string subfolder in subfolders.OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    folders.Push(subfolder);
                }
            }
        }

        private static string RelativeName(string root, string file)
        {
            string prefix = root.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return file.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? file.Substring(prefix.Length) : file;
        }

        /// <summary>False for a file that is no ECG recording (or cannot be read).</summary>
        public static bool TryClassify(string file, out TestKind kind)
        {
            kind = TestKind.Rest;
            if (!string.IsNullOrEmpty(file) && file.EndsWith(".dat", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    if (!DAQInterface.Edan.EdanDatFile.IsValidDatFile(file))
                    {
                        return false;
                    }
                    var meta = DAQInterface.Edan.EdanDatFile.ReadMetadata(file, strictStressPhases: false);
                    kind = meta.IsStress ? TestKind.Stress : TestKind.Rest;
                    return true;
                }
                catch (Exception ex)
                {
                    BatchLog.Warn("Cannot read " + file + ": " + ex.Message);
                    return false;
                }
            }
            bool isRecording = false;
            try
            {
                using (XmlReader reader = XmlReader.Create(file, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Ignore,
                    IgnoreWhitespace = true,
                    IgnoreComments = true
                }))
                {
                    bool first = true;
                    while (reader.Read())
                    {
                        if (reader.NodeType != XmlNodeType.Element)
                        {
                            continue;
                        }
                        string name = reader.LocalName;
                        if (first)
                        {
                            first = false;
                            // Edan FDA-XML; a Schiller recording is recognised by its patient data.
                            isRecording = Is(name, "AnnotatedECG");
                            // Edan's own recording: <root> XML beside an encrypted .dat. Its
                            // Waveform/DataMode is STRESS for an exercise test.
                            if (name == "root" && File.Exists(Path.ChangeExtension(file, ".dat")))
                            {
                                kind = TestKind.Rest;
                                while (reader.Read())
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "DataMode")
                                    {
                                        if (Is(reader.ReadElementContentAsString().Trim(), "STRESS"))
                                        {
                                            kind = TestKind.Stress;
                                        }
                                        break;
                                    }
                                }
                                return true;
                            }
                        }
                        if (Is(name, "PATDATA") || Is(name, "examdescript") || Is(name, "rectype"))
                        {
                            isRecording = true;
                        }
                        if (Is(name, "exerciseTime"))
                        {
                            string[] parts = (reader.GetAttribute("value") ?? "").Trim().Split(' ');
                            int onset;
                            if (parts.Length > 1 && int.TryParse(parts[0], out onset) && onset > 0)
                            {
                                kind = TestKind.Stress;
                                return true;
                            }
                        }
                        else if (Is(name, "rectype"))
                        {
                            string recType = reader.ReadElementContentAsString().Trim();
                            if (Is(recType, "EXERCISE_ECG"))
                            {
                                kind = TestKind.Stress;
                                return true;
                            }
                        }
                        else if (Is(name, "sequenceSet") || Is(name, "eventdata"))
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read " + file + ": " + ex.Message);
                return false;
            }
            return isRecording;
        }

        private static bool Is(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}
