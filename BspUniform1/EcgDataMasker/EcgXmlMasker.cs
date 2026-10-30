using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EcgDataMasker
{
    /// <summary>
    /// Masks an Edan SE-1515 HL7 aECG / FDA-XML export (AnnotatedECG), rest or stress.
    ///
    /// The file is rewritten line by line, so its layout stays byte for byte the same apart
    /// from the replaced values. The waveform lines (one &lt;digits&gt; element of several MB per
    /// lead) are passed through untouched. Each tag is placed by its element path, so
    /// "name" means the patient's name only under subjectDemographicPerson; afterwards any
    /// left-over occurrence of the original name, patient id or exam id in a short line is
    /// replaced too, so a value in an unexpected place does not slip through.
    /// </summary>
    internal static class EcgXmlMasker
    {
        // Longer lines are waveform data (<digits>...</digits> on one line).
        private const int MAX_TEXT_LINE = 20000;
        private static readonly Regex Token = new Regex(@"<(/?)([\w:.-]+)((?:[^>""']|""[^""]*""|'[^']*')*?)(/?)>|<[!?][^>]*>|([^<]+)", RegexOptions.Compiled);
        private static readonly Regex Attribute = new Regex(@"([\w:.-]+)(\s*=\s*)(""[^""]*""|'[^']*')", RegexOptions.Compiled);
        // root="1.<patient id>.<yyyyMMdd>.<HHmmss>", the form the SE-1515 gives every id.
        private static readonly Regex EdanRoot = new Regex(@"^(\d+)\.([^.]+)\.(\d{8})\.(\d{6})$", RegexOptions.Compiled);

        /// <summary>Whether the file looks like an Edan / HL7 aECG export (its root element).</summary>
        public static bool IsAnnotatedEcg(string path)
        {
            try
            {
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
                {
                    char[] buffer = new char[2048];
                    int read = reader.ReadBlock(buffer, 0, buffer.Length);
                    return new string(buffer, 0, read).IndexOf("<AnnotatedECG", StringComparison.Ordinal) >= 0;
                }
            }
            catch (IOException)
            {
                return false;
            }
        }

        public static PatientIdentity ReadIdentity(string path)
        {
            PatientIdentity identity = new PatientIdentity();
            List<string> stack = new List<string>();
            foreach (string line in ReadHeaderLines(path))
            {
                string open = null;
                foreach (Match m in Token.Matches(line))
                {
                    if (m.Groups[2].Success && m.Groups[2].Value.Length > 0)
                    {
                        string name = LocalName(m.Groups[2].Value);
                        if (m.Groups[1].Value == "/")
                        {
                            Pop(stack, name);
                            open = null;
                            continue;
                        }
                        stack.Add(name);
                        string path2 = string.Join("/", stack);
                        Dictionary<string, string> attrs = Attributes(m.Groups[3].Value);
                        string value;
                        if (path2.EndsWith("trialSubject/id") && attrs.TryGetValue("extension", out value)) identity.PatientId = value;
                        if (path2.EndsWith("timepointEvent/code") && attrs.TryGetValue("code", out value) && value.Length > 0) identity.ExamIds.Add(value);
                        if (path2.EndsWith("subjectDemographicPerson/birthTime") && attrs.TryGetValue("value", out value)) identity.BirthDate = value;
                        if (path2.EndsWith("subjectDemographicPerson/age") && attrs.TryGetValue("value", out value)) identity.Age = value;
                        if (path2.EndsWith("administrativeGenderCode") && attrs.TryGetValue("code", out value)) identity.Sex = value;
                        if (path2.EndsWith("subjectDemographicPerson/height") && attrs.TryGetValue("value", out value)) identity.Height = value;
                        if (path2.EndsWith("subjectDemographicPerson/weight") && attrs.TryGetValue("value", out value)) identity.Weight = value;
                        if (path2.EndsWith("manufacturedSeriesDevice/id") && attrs.TryGetValue("extension", out value) && value.Length > 0) identity.Devices.Add(value);
                        open = path2;
                        if (m.Groups[4].Value == "/")
                        {
                            stack.RemoveAt(stack.Count - 1);
                            open = null;
                        }
                    }
                    else if (m.Groups[5].Success && open != null)
                    {
                        string text = DecodeText(m.Groups[5].Value).Trim();
                        if (text.Length == 0) continue;
                        if (open.EndsWith("subjectDemographicPerson/name")) identity.Name = text;
                        else if (open.EndsWith("investigatorPerson/name")) identity.Doctors.Add(text);
                        else if (open.EndsWith("location/location/name") || open.EndsWith("trialSite/location/name") || open.EndsWith("testingSite/location/name")) identity.Hospitals.Add(text);
                    }
                }
            }
            return identity;
        }

        /// <summary>Writes the masked copy; returns how many values were replaced.</summary>
        public static int Mask(string source, string target, PatientIdentity patient, MaskSession session)
        {
            byte[] raw = File.ReadAllBytes(source);
            bool bom = raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF;
            string text = new UTF8Encoding(false).GetString(raw, bom ? 3 : 0, raw.Length - (bom ? 3 : 0));
            raw = null;

            Masker masker = new Masker(patient, session);
            StringBuilder output = new StringBuilder(text.Length + 1024);
            int start = 0;
            while (start < text.Length)
            {
                int end = text.IndexOf('\n', start);
                end = end < 0 ? text.Length : end + 1;
                if (end - start > MAX_TEXT_LINE)
                {
                    output.Append(text, start, end - start);
                }
                else
                {
                    output.Append(masker.Line(text.Substring(start, end - start)));
                }
                start = end;
            }
            text = null;
            using (StreamWriter writer = new StreamWriter(target, false, new UTF8Encoding(bom)))
            {
                writer.Write(output.ToString());
            }
            return masker.Replaced;
        }

        /// <summary>The original values still found in a masked file's text lines (the final check).</summary>
        public static List<string> Leftovers(string path, IEnumerable<string> originals)
        {
            List<string> values = originals.Where((string o) => !string.IsNullOrEmpty(o)).Distinct().ToList();
            HashSet<string> found = new HashSet<string>();
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
            {
                string line;
                while ((line = ReadShortLine(reader)) != null && found.Count < values.Count)
                {
                    if (line.Length >= MAX_TEXT_LINE) continue;
                    string decoded = DecodeText(line);
                    foreach (string value in values)
                    {
                        bool number = value.All(char.IsDigit);
                        if (number ? Regex.IsMatch(decoded, "(?<![0-9])" + Regex.Escape(value) + "(?![0-9])") : decoded.Contains(value))
                        {
                            found.Add(value);
                        }
                    }
                }
            }
            return found.ToList();
        }

        /// <summary>
        /// The masked file name: the Edan name "姓名-yyyyMMdd-HHmmss-63岁-男" with the hidden
        /// values replaced or left out, so the name does not give them away.
        /// </summary>
        public static string MaskedFileName(string fileName, PatientIdentity patient, MaskSession session)
        {
            string extension = Path.GetExtension(fileName);
            string name = Path.GetFileNameWithoutExtension(fileName);
            MaskOptions options = session.Options;
            // This file's patient first, then everyone else of the run: a report may be named
            // after a patient it could not be matched to by its content.
            foreach (PatientIdentity p in new[] { patient }.Concat(session.Patients).Where((PatientIdentity x) => x != null))
            {
                if (options.Has(MaskField.Name) && p.Name.Length >= 2)
                {
                    name = name.Replace(p.Name, session.MaskedName(p.Name));
                }
                if (options.Has(MaskField.PatientId) && p.PatientId.Length >= 4)
                {
                    name = ReplaceNumber(name, p.PatientId, session.MaskedNumber(p.PatientId));
                }
                if (options.Has(MaskField.ExamId))
                {
                    foreach (string examId in p.ExamIds.Where((string e) => e.Length >= 4))
                    {
                        name = ReplaceNumber(name, examId, session.MaskedNumber(examId));
                    }
                }
            }
            if (options.Has(MaskField.Name))
            {
                // An Edan name whose patient is unknown: "<name>-yyyyMMdd-HHmmss...".
                Match edan = EdanFileName.Match(name);
                if (edan.Success && !IsMaskedName(edan.Groups[1].Value, options))
                {
                    name = session.MaskedName(edan.Groups[1].Value) + name.Substring(edan.Groups[1].Length);
                }
            }
            if (options.Has(MaskField.ExamDate))
            {
                name = Regex.Replace(name, @"(?<!\d)(\d{8})(?!\d)", (Match m) => ShiftDate(m.Value, session));
            }
            if (options.Has(MaskField.Age))
            {
                name = Regex.Replace(name, @"[-_ ]?\d{1,3}岁", "");
            }
            if (options.Has(MaskField.Sex))
            {
                name = Regex.Replace(name, @"[-_ ]?[男女](?=$|[-_ .])", "");
            }
            return name + extension;
        }

        private static readonly Regex EdanFileName = new Regex(@"^([^-_]+?)(?=[-_ ]\d{8}[-_ ]\d{6})", RegexOptions.Compiled);

        private static bool IsMaskedName(string text, MaskOptions options)
        {
            return Regex.IsMatch(text, "^" + Regex.Escape(options.NamePrefix) + @"\d{3,}$");
        }

        internal static string ShiftDate(string yyyyMMdd, MaskSession session)
        {
            DateTime date;
            if (!DateTime.TryParseExact(yyyyMMdd, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return yyyyMMdd;
            }
            return session.Shift(date).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        // yyyyMMddHHmmss[.fff...], or a date alone.
        internal static string ShiftTimestamp(string value, MaskSession session)
        {
            if (value.Length >= 8 && value.Take(8).All(char.IsDigit))
            {
                return ShiftDate(value.Substring(0, 8), session) + value.Substring(8);
            }
            return value;
        }

        internal static string ReplaceNumber(string text, string number, string replacement)
        {
            return Regex.Replace(text, "(?<![0-9])" + Regex.Escape(number) + "(?![0-9])", replacement.Replace("$", "$$"));
        }

        private sealed class Masker
        {
            private readonly PatientIdentity _patient;
            private readonly MaskSession _session;
            private readonly MaskOptions _options;
            private readonly List<string> _stack = new List<string>();
            public int Replaced;

            public Masker(PatientIdentity patient, MaskSession session)
            {
                _patient = patient;
                _session = session;
                _options = session.Options;
            }

            public string Line(string line)
            {
                string open = null;
                string masked = Token.Replace(line, (Match m) =>
                {
                    if (m.Groups[2].Success && m.Groups[2].Value.Length > 0)
                    {
                        string name = LocalName(m.Groups[2].Value);
                        if (m.Groups[1].Value == "/")
                        {
                            Pop(_stack, name);
                            open = null;
                            return m.Value;
                        }
                        _stack.Add(name);
                        string path = string.Join("/", _stack);
                        string attrs = Attribute.Replace(m.Groups[3].Value, (Match a) => MaskAttribute(path, a));
                        open = path;
                        if (m.Groups[4].Value == "/")
                        {
                            _stack.RemoveAt(_stack.Count - 1);
                            open = null;
                        }
                        return "<" + m.Groups[2].Value + attrs + m.Groups[4].Value + ">";
                    }
                    if (m.Groups[5].Success && open != null)
                    {
                        return MaskText(open, m.Groups[5].Value);
                    }
                    return m.Value;
                });
                return Leftovers(masked);
            }

            private string MaskAttribute(string path, Match a)
            {
                string attribute = a.Groups[1].Value;
                string quoted = a.Groups[3].Value;
                char quote = quoted[0];
                string value = quoted.Substring(1, quoted.Length - 2);
                string result = value;

                if (attribute == "root")
                {
                    Match root = EdanRoot.Match(value);
                    if (root.Success)
                    {
                        string id = root.Groups[2].Value;
                        string date = root.Groups[3].Value;
                        if (_options.Has(MaskField.PatientId) && id == _patient.PatientId) id = _session.MaskedNumber(id);
                        if (_options.Has(MaskField.ExamDate)) date = ShiftDate(date, _session);
                        result = root.Groups[1].Value + "." + id + "." + date + "." + root.Groups[4].Value;
                    }
                }
                else if (path.EndsWith("trialSubject/id") && attribute == "extension")
                {
                    if (_options.Has(MaskField.PatientId)) result = _session.MaskedNumber(value);
                }
                else if (path.EndsWith("timepointEvent/code") && attribute == "code")
                {
                    if (_options.Has(MaskField.ExamId)) result = _session.MaskedNumber(value);
                }
                else if (path.EndsWith("subjectDemographicPerson/birthTime") && attribute == "value")
                {
                    if (_options.Has(MaskField.BirthDate)) result = "";
                }
                else if (path.EndsWith("subjectDemographicPerson/age") && attribute == "value")
                {
                    if (_options.Has(MaskField.Age)) result = "";
                }
                else if (path.EndsWith("administrativeGenderCode") && (attribute == "code" || attribute == "displayName"))
                {
                    if (_options.Has(MaskField.Sex)) result = attribute == "code" ? "UN" : "Undifferentiated";
                }
                else if ((path.EndsWith("subjectDemographicPerson/height") || path.EndsWith("subjectDemographicPerson/weight")) && attribute == "value")
                {
                    if (_options.Has(MaskField.HeightWeight)) result = "";
                }
                else if (path.EndsWith("manufacturedSeriesDevice/id") && attribute == "extension")
                {
                    if (_options.Has(MaskField.Device)) result = "";
                }
                else if (attribute == "value" && (path.EndsWith("/low") || path.EndsWith("/high") || path.EndsWith("/head") || path.EndsWith("/center")))
                {
                    if (_options.Has(MaskField.ExamDate)) result = ShiftTimestamp(value, _session);
                }

                if (result == value)
                {
                    return a.Value;
                }
                Replaced++;
                return a.Groups[1].Value + a.Groups[2].Value + quote + EncodeAttribute(result) + quote;
            }

            private string MaskText(string path, string raw)
            {
                string text = DecodeText(raw);
                if (text.Trim().Length == 0)
                {
                    return raw;
                }
                string result = null;
                if (path.EndsWith("subjectDemographicPerson/name") && _options.Has(MaskField.Name))
                {
                    result = _session.MaskedName(text.Trim());
                }
                else if (path.EndsWith("investigatorPerson/name") && _options.Has(MaskField.Doctor))
                {
                    result = "";
                }
                else if (path.EndsWith("location/name") && _options.Has(MaskField.Hospital))
                {
                    result = "";
                }
                if (result == null)
                {
                    return raw;
                }
                Replaced++;
                return EncodeText(result);
            }

            // Values in places the rules above do not know (a name in a comment, an id in free
            // text). Only short lines get here, so the waveform data is never touched.
            private string Leftovers(string line)
            {
                string result = line;
                if (_options.Has(MaskField.Name) && _patient.Name.Length > 0 && result.Contains(_patient.Name))
                {
                    result = result.Replace(_patient.Name, _session.MaskedName(_patient.Name));
                }
                if (_options.Has(MaskField.PatientId) && _patient.PatientId.Length >= 4)
                {
                    result = ReplaceNumber(result, _patient.PatientId, _session.MaskedNumber(_patient.PatientId));
                }
                if (_options.Has(MaskField.ExamId))
                {
                    foreach (string examId in _patient.ExamIds.Where((string e) => e.Length >= 4))
                    {
                        result = ReplaceNumber(result, examId, _session.MaskedNumber(examId));
                    }
                }
                if (_options.Has(MaskField.Hospital))
                {
                    foreach (string hospital in _patient.Hospitals)
                    {
                        result = result.Replace(hospital, "");
                    }
                }
                if (_options.Has(MaskField.Sex))
                {
                    // The exercise protocol in the interpretation text is chosen by sex: "男(50-100)".
                    result = PdfReportMasker.ProtocolSex.Replace(result, "");
                }
                if (result != line)
                {
                    Replaced++;
                }
                return result;
            }
        }

        // The header ends where the first waveform starts; only it is read for the identity.
        private static IEnumerable<string> ReadHeaderLines(string path)
        {
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
            {
                int count = 0;
                string line;
                while ((line = ReadShortLine(reader)) != null && count < 2000)
                {
                    count++;
                    if (line.IndexOf("<sequenceSet", StringComparison.Ordinal) >= 0)
                    {
                        yield break;
                    }
                    yield return line;
                }
            }
        }

        // A line, but at most MAX_TEXT_LINE characters of it (the rest is skipped).
        private static string ReadShortLine(StreamReader reader)
        {
            StringBuilder sb = new StringBuilder();
            int c;
            bool any = false;
            while ((c = reader.Read()) >= 0)
            {
                any = true;
                if (c == '\n') break;
                if (sb.Length < MAX_TEXT_LINE) sb.Append((char)c);
            }
            return any ? sb.ToString().TrimEnd('\r') : null;
        }

        private static string LocalName(string qualified)
        {
            int colon = qualified.IndexOf(':');
            return colon < 0 ? qualified : qualified.Substring(colon + 1);
        }

        private static void Pop(List<string> stack, string name)
        {
            int index = stack.LastIndexOf(name);
            if (index >= 0)
            {
                stack.RemoveRange(index, stack.Count - index);
            }
        }

        private static Dictionary<string, string> Attributes(string text)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (Match a in Attribute.Matches(text))
            {
                string quoted = a.Groups[3].Value;
                result[LocalName(a.Groups[1].Value)] = DecodeText(quoted.Substring(1, quoted.Length - 2));
            }
            return result;
        }

        private static string DecodeText(string text)
        {
            return System.Net.WebUtility.HtmlDecode(text);
        }

        private static string EncodeText(string text)
        {
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        private static string EncodeAttribute(string text)
        {
            return EncodeText(text).Replace("\"", "&quot;").Replace("'", "&apos;");
        }
    }
}
