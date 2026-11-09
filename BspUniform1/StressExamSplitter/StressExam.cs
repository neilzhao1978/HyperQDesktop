using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

namespace StressExamSplitter
{
    /// <summary>A loaded, synchronized AnnotatedECG recording. Does not depend on the analyzer.</summary>
    public sealed class StressExam
    {
        private sealed class Channel
        {
            internal XmlElement Digits;
            internal string Samples;
        }

        private const string NoExerciseRange = "0 0";
        private readonly XmlDocument document;
        private readonly List<Channel> channels = new List<Channel>();
        private readonly List<XmlElement> effectiveTimes = new List<XmlElement>();
        private readonly List<XmlElement> absoluteHeads = new List<XmlElement>();
        private readonly object exportLock = new object();
        private XmlAttribute exerciseRangeAttribute;
        private decimal exerciseRangeUnit = 1;

        private StressExam(XmlDocument document, string path)
        {
            this.document = document;
            SourcePath = path;
        }

        public string SourcePath { get; }
        public int SampleCount { get; private set; }
        public int ChannelCount => channels.Count;
        public decimal SampleIntervalSeconds { get; private set; }
        public decimal DurationSeconds => SampleCount * SampleIntervalSeconds;
        public decimal SamplesPerSecond => 1 / SampleIntervalSeconds;
        public int ExerciseStartSample { get; private set; }
        public int ExerciseEndSample { get; private set; }
        public bool HasExerciseRange { get; private set; }
        public bool AssumedSampleRate { get; private set; }

        public static StressExam Load(string path, CancellationToken cancellationToken = default(CancellationToken))
        {
            var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            using (var reader = XmlReader.Create(path, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null
            }))
            {
                document.Load(reader);
            }
            cancellationToken.ThrowIfCancellationRequested();
            var root = document.DocumentElement;
            if (root == null || root.LocalName != "AnnotatedECG" ||
                (root.NamespaceURI.Length != 0 && root.NamespaceURI != "urn:hl7-org:v3"))
            {
                throw new InvalidDataException(UiText.Get("InvalidXml"));
            }

            var exam = new StressExam(document, Path.GetFullPath(path));
            var namespaces = new XmlNamespaceManager(document.NameTable);
            string p = root.NamespaceURI.Length == 0 ? "" : "e:";
            if (p.Length != 0) namespaces.AddNamespace("e", root.NamespaceURI);
            string seriesPath = "/" + p + "AnnotatedECG/" + p + "component/" + p + "series";
            decimal? interval = null;
            string timeOrigin = null;
            string seriesOrigin = null;
            var rootTime = root.SelectSingleNode(p + "effectiveTime", namespaces) as XmlElement;
            if (rootTime != null) exam.effectiveTimes.Add(rootTime);

            foreach (XmlElement series in document.SelectNodes(seriesPath, namespaces))
            {
                var seriesTime = series.SelectSingleNode(p + "effectiveTime", namespaces) as XmlElement;
                if (seriesTime != null) exam.effectiveTimes.Add(seriesTime);
                string currentOrigin = (seriesTime == null ? null : Child(seriesTime, "low")?.GetAttribute("value"));
                if (!string.IsNullOrEmpty(currentOrigin))
                {
                    string normalized;
                    if (TryShiftTimestamp(currentOrigin, 0, out normalized)) currentOrigin = normalized;
                    if (seriesOrigin != null && seriesOrigin != currentOrigin)
                        throw new InvalidDataException(UiText.Get("DifferentTiming"));
                    seriesOrigin = currentOrigin;
                }
                foreach (XmlElement set in series.SelectNodes(p + "component/" + p + "sequenceSet", namespaces))
                {
                    foreach (XmlElement sequence in set.SelectNodes(p + "component/" + p + "sequence", namespaces))
                    {
                        string code = (sequence.SelectSingleNode(p + "code/@code", namespaces)?.Value ?? "");
                        var value = sequence.SelectSingleNode(p + "value", namespaces) as XmlElement;
                        if (value == null) continue;
                        if (code == "TIME_RELATIVE" || code == "TIME_ABSOLUTE")
                        {
                            var increment = value.SelectSingleNode(p + "increment", namespaces) as XmlElement;
                            if (increment != null)
                            {
                                decimal current = ReadDecimal(increment.GetAttribute("value")) * UnitSeconds(increment.GetAttribute("unit"));
                                if (current <= 0) throw new InvalidDataException(UiText.Get("InvalidInterval"));
                                if (interval.HasValue && interval.Value != current)
                                    throw new InvalidDataException(UiText.Get("DifferentTiming"));
                                interval = current;
                            }
                            var head = value.SelectSingleNode(p + "head", namespaces) as XmlElement;
                            if (head != null)
                            {
                                string origin = head.GetAttribute("value");
                                if (code == "TIME_RELATIVE")
                                    origin = (ReadDecimal(origin) * UnitSeconds(head.GetAttribute("unit"))).ToString(CultureInfo.InvariantCulture);
                                origin = code + ":" + origin;
                                if (timeOrigin != null && timeOrigin != origin)
                                    throw new InvalidDataException(UiText.Get("DifferentTiming"));
                                timeOrigin = origin;
                                if (code == "TIME_ABSOLUTE") exam.absoluteHeads.Add(head);
                            }
                            continue;
                        }
                        var digits = value.SelectSingleNode(p + "digits", namespaces) as XmlElement;
                        if (digits == null) continue;
                        string samples = digits.InnerText;
                        int count = CountSamples(samples, cancellationToken);
                        if (exam.channels.Count != 0 && exam.SampleCount != count)
                            throw new InvalidDataException(UiText.Get("DifferentLengths"));
                        exam.SampleCount = count;
                        exam.channels.Add(new Channel { Digits = digits, Samples = samples });
                    }
                }
            }
            if (exam.channels.Count == 0 || exam.SampleCount < 3)
                throw new InvalidDataException(UiText.Get("NoSamples"));
            exam.AssumedSampleRate = !interval.HasValue;
            exam.SampleIntervalSeconds = interval ?? 0.001m;
            exam.ReadExerciseRange(rootTime);
            return exam;
        }

        public string[] GetOutputPaths()
        {
            string stem = Path.Combine(Path.GetDirectoryName(SourcePath), Path.GetFileNameWithoutExtension(SourcePath));
            return new[] { stem + "_rest.xml", stem + "_exe.xml", stem + "_rec.xml" };
        }

        public string[] Split(int exerciseStart, int exerciseEnd, bool overwrite = false,
            IProgress<int> progress = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (exerciseStart <= 0 || exerciseStart >= exerciseEnd || exerciseEnd >= SampleCount)
                throw new ArgumentOutOfRangeException(nameof(exerciseStart), UiText.Get("InvalidBoundaries"));
            lock (exportLock)
            {
                string[] paths = GetOutputPaths();
                if (!overwrite && paths.Any(File.Exists)) throw new IOException(UiText.Get("OutputExists"));
                string[] temporary = paths.Select(path => path + "." + Guid.NewGuid().ToString("N") + ".tmp").ToArray();
                try
                {
                    // Locate boundaries without allocating a string object for every ECG sample.
                    int[][] offsets = channels.Select(channel => FindOffsets(channel.Samples, exerciseStart, exerciseEnd, cancellationToken)).ToArray();
                    int[] boundaries = { 0, exerciseStart, exerciseEnd, SampleCount };
                    for (int phase = 0; phase < 3; phase++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        WritePhase(temporary[phase], phase, boundaries, offsets, cancellationToken);
                        progress?.Report((phase + 1) * 30);
                    }
                    cancellationToken.ThrowIfCancellationRequested();
                    CommitOutputs(temporary, paths, overwrite);
                    progress?.Report(100);
                    return paths;
                }
                finally
                {
                    foreach (string path in temporary) TryDelete(path);
                }
            }
        }

        private void ReadExerciseRange(XmlElement time)
        {
            if (time != null)
            {
                // EDAN stores the two exercise offsets in a root effectiveTime child's value.
                // Inspect attributes instead of LastChild, which can be a whitespace/comment node.
                foreach (XmlElement element in time.ChildNodes.OfType<XmlElement>().Reverse())
                {
                    string[] parts = element.GetAttribute("value").Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                    decimal start, end;
                    if (parts.Length != 2 || !decimal.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out start) ||
                        !decimal.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out end)) continue;
                    exerciseRangeAttribute = element.Attributes["value"];
                    exerciseRangeUnit = UnitSeconds(element.GetAttribute("unit"));
                    decimal first = decimal.Round(start * exerciseRangeUnit / SampleIntervalSeconds, 0, MidpointRounding.AwayFromZero);
                    decimal second = decimal.Round(end * exerciseRangeUnit / SampleIntervalSeconds, 0, MidpointRounding.AwayFromZero);
                    if (first > 0 && second > first && second < SampleCount)
                    {
                        ExerciseStartSample = (int)first;
                        ExerciseEndSample = (int)second;
                        HasExerciseRange = true;
                        return;
                    }
                    break;
                }
            }
            ExerciseStartSample = Math.Max(1, SampleCount / 3);
            ExerciseEndSample = Math.Min(SampleCount - 1, Math.Max(ExerciseStartSample + 1, (int)((long)SampleCount * 2 / 3)));
        }

        private void WritePhase(string path, int phase, int[] boundaries, int[][] offsets, CancellationToken token)
        {
            var originals = new Dictionary<XmlAttribute, string>();
            Action<XmlAttribute, string> change = (attribute, value) =>
            {
                if (!originals.ContainsKey(attribute)) originals.Add(attribute, attribute.Value);
                attribute.Value = value;
            };
            decimal start = boundaries[phase] * SampleIntervalSeconds;
            decimal end = boundaries[phase + 1] * SampleIntervalSeconds;
            try
            {
                for (int i = 0; i < channels.Count; i++)
                {
                    token.ThrowIfCancellationRequested();
                    channels[i].Digits.InnerText = channels[i].Samples.Substring(offsets[i][phase], offsets[i][phase + 1] - offsets[i][phase]).Trim();
                }
                foreach (var time in effectiveTimes)
                {
                    XmlElement low = Child(time, "low") ?? Child(time, "center");
                    XmlElement high = Child(time, "high");
                    string shiftedLow, shiftedHigh;
                    if (low?.HasAttribute("value") == true && TryShiftTimestamp(low.GetAttribute("value"), start, out shiftedLow))
                    {
                        TryShiftTimestamp(low.GetAttribute("value"), end, out shiftedHigh);
                        change(low.Attributes["value"], shiftedLow);
                        if (high?.HasAttribute("value") == true && high.Attributes["value"] != exerciseRangeAttribute &&
                            TryShiftTimestamp(high.GetAttribute("value"), 0, out _))
                            change(high.Attributes["value"], shiftedHigh);
                    }
                    var width = Child(time, "width");
                    decimal widthValue;
                    if (width?.HasAttribute("value") == true && width.Attributes["value"] != exerciseRangeAttribute &&
                        decimal.TryParse(width.GetAttribute("value"), NumberStyles.Float, CultureInfo.InvariantCulture, out widthValue))
                        change(width.Attributes["value"], ((end - start) / UnitSeconds(width.GetAttribute("unit"))).ToString(CultureInfo.InvariantCulture));
                }
                foreach (var head in absoluteHeads)
                {
                    string shifted;
                    if (!TryShiftTimestamp(head.GetAttribute("value"), start, out shifted))
                        throw new InvalidDataException(UiText.Get("DifferentTiming"));
                    change(head.Attributes["value"], shifted);
                }
                // Every part is a resting recording: "0 0" is how Edan marks one, and an exercise onset
                // above 0 anywhere would make the analyzers treat the file as a stress test. The
                // series and derived series carry their own copies of the root's range.
                if (exerciseRangeAttribute != null) change(exerciseRangeAttribute, NoExerciseRange);
                foreach (XmlElement exerciseTime in document.SelectNodes("//*[local-name()='exerciseTime'][@value]"))
                {
                    change(exerciseTime.Attributes["value"], NoExerciseRange);
                }
                using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = XmlWriter.Create(stream, new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false), Indent = false, CheckCharacters = true
                }))
                {
                    document.Save(writer);
                }
            }
            finally
            {
                foreach (var original in originals) original.Key.Value = original.Value;
                foreach (var channel in channels) channel.Digits.InnerText = channel.Samples;
            }
        }

        private static XmlElement Child(XmlElement parent, string name)
        {
            return parent.ChildNodes.OfType<XmlElement>().FirstOrDefault(node => node.LocalName == name && node.NamespaceURI == parent.NamespaceURI);
        }

        private static decimal ReadDecimal(string text)
        {
            decimal value;
            if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                throw new InvalidDataException(UiText.Get("InvalidInterval"));
            return value;
        }

        private static decimal UnitSeconds(string unit)
        {
            switch (unit)
            {
                case "": case "s": return 1;
                case "ms": return 0.001m;
                case "us": case "µs": return 0.000001m;
                default: throw new InvalidDataException(UiText.Get("InvalidInterval"));
            }
        }

        private static int CountSamples(string text, CancellationToken token)
        {
            int count = 0;
            for (int i = 0; i < text.Length;)
            {
                if ((i & 65535) == 0) token.ThrowIfCancellationRequested();
                if (char.IsWhiteSpace(text[i])) { i++; continue; }
                if (text[i] == '-' || text[i] == '+') i++;
                int begin = i;
                while (i < text.Length && text[i] >= '0' && text[i] <= '9') i++;
                if (i == begin || (i < text.Length && !char.IsWhiteSpace(text[i])))
                    throw new InvalidDataException(UiText.Get("InvalidSamples"));
                checked { count++; }
            }
            return count;
        }

        private static int[] FindOffsets(string text, int first, int second, CancellationToken token)
        {
            var offsets = new[] { 0, 0, 0, text.Length };
            int sample = 0;
            for (int i = 0; i < text.Length;)
            {
                if ((i & 65535) == 0) token.ThrowIfCancellationRequested();
                if (char.IsWhiteSpace(text[i])) { i++; continue; }
                if (sample == first) offsets[1] = i;
                if (sample == second) { offsets[2] = i; break; }
                sample++;
                while (i < text.Length && !char.IsWhiteSpace(text[i])) i++;
            }
            return offsets;
        }

        private static bool TryShiftTimestamp(string text, decimal seconds, out string shifted)
        {
            shifted = null;
            var match = Regex.Match(text, @"^(?<date>\d{14})(?:\.(?<fraction>\d{1,7}))?(?<zone>[+-]\d{4})?$");
            DateTime date;
            if (!match.Success || !DateTime.TryParseExact(match.Groups["date"].Value, "yyyyMMddHHmmss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return false;
            string fraction = match.Groups["fraction"].Value;
            if (fraction.Length > 0) date = date.AddTicks(long.Parse(fraction.PadRight(7, '0'), CultureInfo.InvariantCulture));
            date = date.AddTicks((long)decimal.Round(seconds * TimeSpan.TicksPerSecond));
            shifted = date.ToString("yyyyMMddHHmmss.fffffff", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.') + match.Groups["zone"].Value;
            return true;
        }

        private static void CommitOutputs(string[] temporary, string[] paths, bool overwrite)
        {
            string[] backups = new string[3];
            bool[] installed = new bool[3];
            try
            {
                for (int i = 0; i < paths.Length; i++)
                {
                    if (File.Exists(paths[i]))
                    {
                        if (!overwrite) throw new IOException(UiText.Get("OutputExists"));
                        backups[i] = paths[i] + "." + Guid.NewGuid().ToString("N") + ".bak";
                        File.Replace(temporary[i], paths[i], backups[i]);
                    }
                    else File.Move(temporary[i], paths[i]);
                    installed[i] = true;
                }
            }
            catch (Exception failure)
            {
                var rollbackFailures = new List<Exception>();
                for (int i = paths.Length - 1; i >= 0; i--)
                {
                    if (!installed[i]) continue;
                    try
                    {
                        if (backups[i] != null) File.Replace(backups[i], paths[i], null);
                        else File.Delete(paths[i]);
                    }
                    catch (Exception rollbackFailure) { rollbackFailures.Add(rollbackFailure); }
                }
                if (rollbackFailures.Count > 0)
                    throw new IOException(UiText.Format("RollbackFailed", string.Join(", ", backups.Where(path => path != null && File.Exists(path)))),
                        new AggregateException(new[] { failure }.Concat(rollbackFailures)));
                throw;
            }
            foreach (string backup in backups) TryDelete(backup);
        }

        private static void TryDelete(string path)
        {
            if (path == null) return;
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
