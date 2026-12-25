using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace HyperQBatch.Export
{
    /// <summary>A _bsp found in the data folder, with what the filter needs from its header.</summary>
    internal sealed class BspFile
    {
        public string Path;
        public string DisplayName;       // relative to the data folder
        public string RecordingName;     // the file name without _bsp
        public TestKind Kind;
        public DateTime? TestTime;
        public string PatientName = "";
    }

    /// <summary>What the export window asks for.</summary>
    internal sealed class BspFilter
    {
        public readonly TestKind Kind;
        public readonly DateTime? From;  // inclusive, by test time
        public readonly DateTime? To;    // inclusive
        private Regex[] _patterns;

        public BspFilter(TestKind kind, DateTime? from, DateTime? to, string namePattern)
        {
            Kind = kind;
            From = from;
            To = to;
            _patterns = Patterns(namePattern);   // wildcards * and ?, several separated by ; or ,
        }

        public bool Matches(BspFile file)
        {
            if (file.Kind != Kind)
            {
                return false;
            }
            if ((From.HasValue || To.HasValue) && !file.TestTime.HasValue)
            {
                return false;
            }
            if (From.HasValue && file.TestTime.Value < From.Value)
            {
                return false;
            }
            if (To.HasValue && file.TestTime.Value > To.Value)
            {
                return false;
            }
            return _patterns.Length == 0
                || _patterns.Any(p => p.IsMatch(file.RecordingName) || p.IsMatch(System.IO.Path.GetFileName(file.Path)));
        }

        /// <summary>
        /// "张*;*-2026*" → one pattern per part. A part without a wildcard matches any name that
        /// contains it, so typing part of a name is enough.
        /// </summary>
        public static Regex[] Patterns(string text)
        {
            return (text ?? "").Split(new[] { ';', '；', ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => p.Length > 0)
                .Select(p =>
                {
                    string body = Regex.Escape(p).Replace(@"\*", ".*").Replace(@"\?", ".");
                    bool wild = p.IndexOf('*') >= 0 || p.IndexOf('?') >= 0;
                    return new Regex(wild ? "^" + body + "$" : body, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                })
                .ToArray();
        }
    }

    /// <summary>
    /// Finds the results (&lt;name&gt;_bsp) in a folder and reads just their header: the test time,
    /// the patient's name and whether it is a stress or a rest test. Stress or rest: the
    /// _bsp's own TestType (written by the current analyzers), else the recording beside it
    /// (RecordingScanner's header probe), else the stress-only Protocol entry, else the
    /// launcher's old rule (a stress _bsp is 700 KB or more).
    /// </summary>
    internal static class BspFinder
    {
        private const long StressSizeThreshold = 700 * 1024;

        public static List<BspFile> Find(string folder, bool includeSubfolders, List<string> skipped)
        {
            List<BspFile> files = new List<BspFile>();
            Stack<string> folders = new Stack<string>();
            folders.Push(folder);
            while (folders.Count > 0)
            {
                string current = folders.Pop();
                string[] found;
                string[] subfolders;
                try
                {
                    found = Directory.GetFiles(current, "*_bsp");
                    subfolders = includeSubfolders ? Directory.GetDirectories(current) : new string[0];
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    skipped.Add(current + "：" + ex.Message);
                    continue;
                }
                // GetFiles("*_bsp") also returns names whose extension starts like that; keep exact ones.
                foreach (string file in found.Where(f => f.EndsWith("_bsp", StringComparison.OrdinalIgnoreCase))
                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    BspFile bsp = Probe(folder, file);
                    if (bsp != null)
                    {
                        files.Add(bsp);
                    }
                    else
                    {
                        skipped.Add(file + "：不是有效的 BSP 文件");
                    }
                }
                foreach (string sub in subfolders.OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    folders.Push(sub);
                }
            }
            return files;
        }

        private static BspFile Probe(string root, string file)
        {
            string name = Path.GetFileName(file);
            BspFile bsp = new BspFile
            {
                Path = file,
                DisplayName = Relative(root, file),
                RecordingName = name.Substring(0, name.Length - 4)
            };
            string testType = null;
            bool hasProtocol = false;
            bool isHyperQTest = false;
            try
            {
                using (FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                using (XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings { IgnoreWhitespace = true, IgnoreComments = true, DtdProcessing = DtdProcessing.Ignore }))
                {
                    bool inAnalysis = false;
                    bool inPatient = false;
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.EndElement)
                        {
                            if (reader.LocalName == "AnalysisTestInfos")
                            {
                                inAnalysis = false;
                            }
                            else if (reader.LocalName == "PatientInfos")
                            {
                                break;   // all we need comes before the trends
                            }
                            continue;
                        }
                        if (reader.NodeType != XmlNodeType.Element)
                        {
                            continue;
                        }
                        switch (reader.LocalName)
                        {
                            case "HyperQTest":
                                isHyperQTest = true;
                                break;
                            case "AnalysisTestInfos":
                                inAnalysis = true;
                                break;
                            case "PatientInfos":
                                inPatient = true;
                                break;
                            case "StartTime":
                                DateTime time;
                                if (inAnalysis && BspSource.TryParseTime(reader.GetAttribute("val"), out time))
                                {
                                    bsp.TestTime = time;
                                }
                                break;
                            case "TestType":
                                if (inAnalysis)
                                {
                                    testType = reader.GetAttribute("val");
                                }
                                break;
                            case "Protocol":
                                hasProtocol |= inAnalysis;
                                break;
                            case "FirstName":
                                if (inPatient)
                                {
                                    bsp.PatientName = reader.GetAttribute("val") ?? "";
                                }
                                break;
                            case "ClinicInfos":
                            case "HQTrends":
                                goto done;
                        }
                    }
                done:;
                }
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read " + file + ": " + ex.Message);
                return null;
            }
            if (!isHyperQTest)
            {
                return null;
            }
            bsp.Kind = Classify(file, testType, hasProtocol);
            return bsp;
        }

        private static TestKind Classify(string file, string testType, bool hasProtocol)
        {
            if (string.Equals(testType, "Stress", StringComparison.OrdinalIgnoreCase))
            {
                return TestKind.Stress;
            }
            if (string.Equals(testType, "Rest", StringComparison.OrdinalIgnoreCase))
            {
                return TestKind.Rest;
            }
            string baseName = file.Substring(0, file.Length - 4);
            string xml = baseName + ".xml";
            TestKind kind;
            if (File.Exists(xml) && RecordingScanner.TryClassify(xml, out kind))
            {
                return kind;
            }
            string dat = baseName + ".dat";
            if (File.Exists(dat) && RecordingScanner.TryClassify(dat, out kind))
            {
                return kind;
            }
            if (hasProtocol)
            {
                return TestKind.Stress;
            }
            try
            {
                return new FileInfo(file).Length >= StressSizeThreshold ? TestKind.Stress : TestKind.Rest;
            }
            catch (IOException)
            {
                return TestKind.Rest;
            }
        }

        private static string Relative(string root, string file)
        {
            string prefix = root.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return file.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? file.Substring(prefix.Length) : file;
        }
    }
}
