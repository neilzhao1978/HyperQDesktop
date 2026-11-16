using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace HyperqEngine
{
    /// <summary>Header values written into AnalysisTestInfo / PatientInfo (Python: edan_meta.TestMeta).</summary>
    internal sealed class TestMeta
    {
        public string TestType;
        public DateTime StartTime;
        public DateTime? EndTime;
        public int StartStress, StartRecovery, StartTimeInFile;
        public DateTime? BirthDate;
        public bool IsMale;
        public double Weight, Height;
        public string PatientId, FirstName, LastName;

        /// <summary><c>CommonUtils.DateUtils.GetAge(BirthDate, StartTime)</c>.</summary>
        public int? Age
        {
            get
            {
                if (BirthDate == null) return null;
                DateTime b = BirthDate.Value, t = StartTime;
                bool later = b.Month > t.Month || (b.Month == t.Month && b.Day > t.Day);
                return t.Year - b.Year - (later ? 1 : 0);
            }
        }
    }

    /// <summary>Edan HL7 aECG input: header parse (EdanMetaData) and waveform read (XmlFile + EdanDataTransform).</summary>
    internal static class EdanInput
    {
        public const double EnergyFactor = 0.1575;           // EdanECGInterface → DAQDevice.EnergyFactor
        public const int ReadChunk = 10000;                   // DAQDevice.RefreshBufferSize
        private const int RestTime = 150;                     // EdanMetaData.REST_TIME
        private const int MeasuredLeads = 8;                  // I, II, V1-V6 in the file
        private const int DerivedLeads = 4;                   // III, aVR, aVL, aVF
        private const int ChestLeads = 6;                     // V1-V6
        private const float SatValue = 32767.0f, SatShare = 0.99f;   // int16 full scale; 99 % of it is saturated
        private const int TimestampLength = 14;
        private const int MaxIntDigits = 15;                  // longer digit runs are parsed as a double
        private const string CodeTag = "<code", CodeAttr = "code=\"";

        private static readonly string[] Codes =
        {
            "MDC_ECG_LEAD_I", "MDC_ECG_LEAD_II", "MDC_ECG_LEAD_V1", "MDC_ECG_LEAD_V2",
            "MDC_ECG_LEAD_V3", "MDC_ECG_LEAD_V4", "MDC_ECG_LEAD_V5", "MDC_ECG_LEAD_V6"
        };

        /// <summary><c>EdanMetaData.IsEdanFile</c>: the first element is AnnotatedECG (case-insensitive).</summary>
        public static bool IsEdanFile(string path)
        {
            try
            {
                using (var reader = new XmlTextReader(path))
                {
                    reader.WhitespaceHandling = WhitespaceHandling.None;
                    while (reader.Read())
                        if (reader.NodeType == XmlNodeType.Element)
                            return string.Equals(reader.Name.ToUpperInvariant(), "ANNOTATEDECG", StringComparison.Ordinal);
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        public sealed class Header
        {
            public string PatientId, FirstName;
            public DateTime? BirthDate;
            public int Age;
            public bool HasAge;
            public int Weight, Height;
            public bool IsMale;
            public DateTime? StartTime, EndTime;
            public int[] Exercise;                            // exerciseTime "a b"
            public bool HasExercise;
        }

        private static bool Eq(string a, string b)
        {
            return string.Equals(a.ToUpper(), b.ToUpper(), StringComparison.Ordinal);
        }

        private static DateTime? Hl7Time(string v)
        {
            if (v == null || v.Length != TimestampLength) return null;   // yyyyMMddHHmmss
            return new DateTime(int.Parse(v.Substring(0, 4), CultureInfo.InvariantCulture), int.Parse(v.Substring(4, 2), CultureInfo.InvariantCulture),
                int.Parse(v.Substring(6, 2), CultureInfo.InvariantCulture), int.Parse(v.Substring(8, 2), CultureInfo.InvariantCulture),
                int.Parse(v.Substring(10, 2), CultureInfo.InvariantCulture), int.Parse(v.Substring(12, 2), CultureInfo.InvariantCulture));
        }

        private static bool IntTryParse(string v, out int r)
        {
            return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r);
        }

        /// <summary>The reading loop of <c>EdanMetaData.Parse</c> (identical in Rest and Stress), on a real XmlTextReader.</summary>
        public static Header ReadHeader(string path)
        {
            var header = new Header();
            using (var reader = new XmlTextReader(path))
            {
                reader.WhitespaceHandling = WhitespaceHandling.None;
                reader.Read();
                bool gotId = false, gotName = false, gotBirth = false, gotGender = false, gotLow = false, gotHigh = false;
                while (reader.Read() && !reader.EOF)
                {
                    if (Eq(reader.Name, "id") && !gotId)
                    {
                        string ext = reader.GetAttribute("extension");
                        if (ext == null) throw new InvalidDataException("The first <id> has no extension attribute (the original Parse fails here too)");
                        header.PatientId = ext.Length > 0 ? ext : reader.GetAttribute("root");
                        gotId = true;
                    }
                    if (Eq(reader.Name, "componentOf"))
                    {
                        XmlNodeType nodeType = reader.NodeType;
                        while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "componentOf"))
                        {
                            if (!reader.Read()) break;
                            nodeType = reader.NodeType;
                            if (Eq(reader.Name, "subjectDemographicPerson") && (!(gotName && gotBirth) || !gotGender))
                            {
                                while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "subjectDemographicPerson"))
                                {
                                    if (!reader.Read()) break;
                                    nodeType = reader.NodeType;
                                    if (Eq(reader.Name, "name") && !gotName)
                                    {
                                        reader.Read();
                                        header.FirstName = reader.Value;
                                        gotName = true;
                                    }
                                    if (Eq(reader.Name, "birthTime") && !gotBirth)
                                    {
                                        DateTime? t = Hl7Time(reader.GetAttribute("value"));
                                        if (t != null) header.BirthDate = t;
                                        gotBirth = true;
                                    }
                                    if (Eq(reader.Name, "age") && !header.HasAge)
                                    {
                                        int a;
                                        if (IntTryParse(reader.GetAttribute("value"), out a)) { header.Age = a; header.HasAge = true; }
                                        else
                                        {
                                            header.Age = a;
                                            double f;
                                            if (double.TryParse(reader.GetAttribute("value"), NumberStyles.Float, CultureInfo.InvariantCulture, out f))
                                            {
                                                header.Age = (int)f;
                                                header.HasAge = true;
                                            }
                                        }
                                    }
                                    if (Eq(reader.Name, "weight")) { int v; IntTryParse(reader.GetAttribute("value"), out v); header.Weight = v; }
                                    if (Eq(reader.Name, "height")) { int v; IntTryParse(reader.GetAttribute("value"), out v); header.Height = v; }
                                    if (Eq(reader.Name, "administrativeGenderCode") && !gotGender)
                                    {
                                        header.IsMale = reader.GetAttribute("code") == "M";
                                        gotGender = true;
                                    }
                                }
                            }
                            if (!Eq(reader.Name, "activityTime") || (gotLow && gotHigh)) continue;
                            while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "activityTime"))
                            {
                                if (!reader.Read()) break;
                                nodeType = reader.NodeType;
                                if (Eq(reader.Name, "low") && !gotLow)
                                {
                                    DateTime? t = Hl7Time(reader.GetAttribute("value"));
                                    if (t != null) header.StartTime = t;
                                    gotLow = true;
                                }
                                if (Eq(reader.Name, "high") && !gotHigh)
                                {
                                    DateTime? t = Hl7Time(reader.GetAttribute("value"));
                                    if (t != null) header.EndTime = t;
                                    gotHigh = true;
                                }
                            }
                        }
                    }
                    if (!Eq(reader.Name, "component")) continue;
                    {
                        XmlNodeType nodeType = reader.NodeType;
                        while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "component"))
                        {
                            if (!reader.Read()) break;
                            nodeType = reader.NodeType;
                            if (!Eq(reader.Name, "series") || header.HasExercise) continue;
                            while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "series"))
                            {
                                if (!reader.Read()) break;
                                nodeType = reader.NodeType;
                                if (!Eq(reader.Name, "effectiveTime") || header.HasExercise) continue;
                                while (nodeType != XmlNodeType.EndElement || !Eq(reader.Name, "effectiveTime"))
                                {
                                    if (!reader.Read()) break;
                                    nodeType = reader.NodeType;
                                    if (!Eq(reader.Name, "exerciseTime") || header.HasExercise) continue;
                                    string v = reader.GetAttribute("value");
                                    if (v != null && v.Trim().IndexOf(' ') > 0)
                                    {
                                        string[] parts = v.Trim().Split(' ');
                                        int onset, recovery = 0;
                                        bool onsetOk = IntTryParse(parts[0], out onset);
                                        bool recoveryOk = parts.Length > 1 && IntTryParse(parts[1], out recovery);
                                        if (parts.Length > 1 && onsetOk && recoveryOk) header.Exercise = new[] { onset, recovery };
                                    }
                                    header.HasExercise = true;
                                }
                            }
                        }
                    }
                }
            }
            return header;
        }

        private static DateTime AddYears(DateTime t, int years)
        {
            return t.AddYears(years);                         // 29 Feb → 28 Feb in a non-leap year, like .NET
        }

        private static int TotalSecondsInt(DateTime? end, DateTime start)
        {
            if (end == null) return int.MinValue;             // EndTime = DateTime.MinValue → (int) overflows on x86
            double s = (end.Value - start).TotalSeconds;
            return (s >= (double)int.MinValue && s < -(double)int.MinValue) ? (int)s : int.MinValue;
        }

        /// <summary>app: the original analyzer that reads the file, "Rest" or "Stress".</summary>
        /// <param name="header">ReadHeader(path), read once by Analyzer.DetectApp.</param>
        public static TestMeta Parse(string path, string app, Header header)
        {
            DateTime start = header.StartTime ?? TrimMs(File.GetCreationTime(path));
            DateTime? birth = (header.HasAge && header.Age > 0) ? AddYears(start, -header.Age) : header.BirthDate;
            var meta = new TestMeta
            {
                EndTime = header.EndTime, BirthDate = birth, IsMale = header.IsMale, Weight = header.Weight, Height = header.Height,
                PatientId = header.PatientId, FirstName = header.FirstName
            };
            if (app == "Rest")
            {
                if (header.HasExercise && header.Exercise != null && header.Exercise[0] > 0)
                {
                    int onset = header.Exercise[0], recovery = header.Exercise[1];
                    int startInFile = Math.Max(0, onset - RestTime);
                    meta.TestType = "Stress";
                    meta.StartTime = start.AddSeconds(startInFile);
                    meta.StartStress = onset - startInFile;
                    meta.StartRecovery = recovery - startInFile;
                    meta.StartTimeInFile = startInFile;
                }
                else
                {
                    meta.TestType = "Rest";
                    meta.StartTime = start;
                    meta.StartStress = 0;
                    meta.StartRecovery = TotalSecondsInt(header.EndTime, start);
                }
            }
            else
            {
                int onset, recovery;
                if (header.HasExercise && header.Exercise != null) { onset = header.Exercise[0]; recovery = header.Exercise[1]; }
                else { onset = 0; recovery = TotalSecondsInt(header.EndTime, start); }
                meta.TestType = onset > 0 ? "Stress" : "Rest";
                meta.StartTime = start;
                meta.StartStress = onset;
                meta.StartRecovery = recovery;
            }
            return meta;
        }

        private static DateTime TrimMs(DateTime t)
        {
            return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second);
        }

        /// <summary><c>XmlFile.ReadFile</c>: (8, n) raw digit values (I, II, V1–V6); stops at the first <c>derivation</c>.</summary>
        public static float[][] ReadXml(string path)
        {
            string text;
            using (Profile.Stage("input: read text")) text = File.ReadAllText(path, new UTF8Encoding(false, false));
            IDisposable scan = Profile.Stage("input: find sequences");
            int stop = text.IndexOf("<derivation", StringComparison.Ordinal);
            if (stop >= 0) text = text.Substring(0, stop);
            var leads = new float[MeasuredLeads][];
            var found = new List<Tuple<int, int, int>>();       // (lead, digits start, digits end) in file order
            int pos = 0;
            while (true)
            {
                int seqStart = IndexOfTag(text, "<sequence", pos);
                if (seqStart < 0) break;
                int seqTagEnd = text.IndexOf('>', seqStart);
                if (seqTagEnd < 0) break;
                int seqEnd = text.IndexOf("</sequence>", seqTagEnd + 1, StringComparison.Ordinal);
                if (seqEnd < 0) break;
                string code = FirstCode(text, seqTagEnd + 1, seqEnd);
                int leadIndex = code == null ? -1 : Array.IndexOf(Codes, code);
                if (leadIndex >= 0)
                {
                    int digitsStart = IndexOfTag(text, "<digits", seqTagEnd + 1);
                    if (digitsStart >= 0 && digitsStart < seqEnd)
                    {
                        int digitsTagEnd = text.IndexOf('>', digitsStart);
                        int digitsEnd = text.IndexOf("</digits>", digitsTagEnd + 1, StringComparison.Ordinal);
                        if (digitsTagEnd >= 0 && digitsEnd >= 0 && digitsEnd <= seqEnd) found.Add(Tuple.Create(leadIndex, digitsTagEnd + 1, digitsEnd));
                    }
                }
                pos = seqEnd + "</sequence>".Length;
            }
            if (scan != null) scan.Dispose();
            // Parse the digit lists in parallel; in file order a later sequence of the same lead replaces an earlier one.
            var parsed = new float[found.Count][];
            using (Profile.Stage("input: parse digits"))
                Workers.ForEach(found.Count, i => parsed[i] = ParseDigits(text, found[i].Item2, found[i].Item3));
            for (int i = 0; i < found.Count; i++) leads[found[i].Item1] = parsed[i];
            var missing = new List<string>();
            for (int i = 0; i < MeasuredLeads; i++) if (leads[i] == null) missing.Add(Codes[i]);
            if (missing.Count > 0) throw new InvalidDataException("XML is missing leads: " + string.Join(", ", missing));
            return leads;
        }

        /// <summary>Finds <c>&lt;tag</c> followed by a word boundary (regex <c>&lt;tag\b</c>).</summary>
        private static int IndexOfTag(string text, string tag, int from)
        {
            int i = from;
            while (true)
            {
                i = text.IndexOf(tag, i, StringComparison.Ordinal);
                if (i < 0) return -1;
                int e = i + tag.Length;
                if (e >= text.Length || !(char.IsLetterOrDigit(text[e]) || text[e] == '_')) return i;
                i = e;
            }
        }

        /// <summary>Regex <c>&lt;code[^&gt;]*\bcode="([^"]+)"</c> inside one sequence.</summary>
        private static string FirstCode(string text, int from, int to)
        {
            int i = from;
            while (true)
            {
                i = text.IndexOf(CodeTag, i, StringComparison.Ordinal);
                if (i < 0 || i >= to) return null;
                int gt = text.IndexOf('>', i);
                if (gt < 0) gt = text.Length;
                // [^>]* is greedy: the last `code="..."` with a word boundary before the next '>' wins
                string inner = text.Substring(i + CodeTag.Length, gt - (i + CodeTag.Length));
                string found = null;
                int j = 0;
                while (true)
                {
                    j = inner.IndexOf(CodeAttr, j, StringComparison.Ordinal);
                    if (j < 0) break;
                    bool boundary = j > 0 && !(char.IsLetterOrDigit(inner[j - 1]) || inner[j - 1] == '_');   // j == 0 follows the 'e' of "<code"
                    int q = inner.IndexOf('"', j + CodeAttr.Length);
                    if (boundary && q > j + CodeAttr.Length) found = inner.Substring(j + CodeAttr.Length, q - (j + CodeAttr.Length));
                    j += CodeAttr.Length;
                }
                if (found != null) return found;
                i += CodeTag.Length;
            }
        }

        private static float[] ParseDigits(string text, int from, int to)
        {
            var vals = new List<float>(1 << 20);
            int i = from;
            while (i < to)
            {
                while (i < to && char.IsWhiteSpace(text[i])) i++;
                if (i >= to) break;
                int s = i;
                while (i < to && !char.IsWhiteSpace(text[i])) i++;
                vals.Add(ParseToken(text, s, i));
            }
            return vals.ToArray();
        }

        private static float ParseToken(string text, int s, int e)
        {
            int i = s;
            bool neg = false;
            if (text[i] == '-' || text[i] == '+') { neg = text[i] == '-'; i++; }
            long v = 0;
            bool isInt = i < e;
            for (int k = i; k < e; k++)
            {
                char c = text[k];
                if (c < '0' || c > '9' || k - i > MaxIntDigits) { isInt = false; break; }
                v = v * 10 + (c - '0');
            }
            if (isInt) return (float)(neg ? -v : v);
            return (float)N.ParseDouble(text.Substring(s, e - s));
        }

        /// <summary><c>EdanDataTransform.Convert</c>: 8 digit leads → 12 engine leads, whole 10000-sample reads only.
        /// Rest stops when readPos + 10000 &gt; total; Stress when readPos + 10000 ≥ total.</summary>
        public static float[][] Transform(float[][] measured, bool stress)
        {
            int total = measured[0].Length;
            for (int l = 1; l < MeasuredLeads; l++) total = Math.Min(total, measured[l].Length);
            int sampleCount = (stress ? (total - 1) / ReadChunk : total / ReadChunk) * ReadChunk;
            if (sampleCount < 0) sampleCount = 0;
            float satValue = SatValue;
            double satLimit = (double)(float)((double)SatShare * satValue);
            // I, II, then III, aVR, aVL, aVF from I and II (weightI x I + weightII x II), then V1-V6.
            var leads = new float[Leads.Count][];
            for (int l = 0; l < Leads.Count; l++) leads[l] = new float[sampleCount];
            float[] I = measured[0], II = measured[1];
            float[] weightI = { -1.0f, -0.5f, 1.0f, -0.5f };
            float[] weightII = { 1.0f, -0.5f, -0.5f, 1.0f };
            for (int t = 0; t < sampleCount; t++)
            {
                leads[0][t] = I[t];
                leads[1][t] = II[t];
                bool saturated = Math.Abs((double)I[t]) >= satLimit || Math.Abs((double)II[t]) >= satLimit;
                for (int k = 0; k < DerivedLeads; k++)
                {
                    float partI = (float)((double)weightI[k] * I[t]);
                    float partII = (float)((double)weightII[k] * II[t]);
                    leads[Leads.III + k][t] = saturated ? satValue : (float)((double)partI + partII);
                }
                for (int l = 0; l < ChestLeads; l++) leads[Leads.LimbCount + l][t] = measured[2 + l][t];
            }
            return leads;
        }
    }
}
