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
            if (v == null || v.Length != 14) return null;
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
            var h = new Header();
            using (var r = new XmlTextReader(path))
            {
                r.WhitespaceHandling = WhitespaceHandling.None;
                r.Read();
                bool gotId = false, gotName = false, gotBirth = false, gotGender = false, gotLow = false, gotHigh = false;
                while (r.Read() && !r.EOF)
                {
                    if (Eq(r.Name, "id") && !gotId)
                    {
                        string ext = r.GetAttribute("extension");
                        if (ext == null) throw new InvalidDataException("The first <id> has no extension attribute (the original Parse fails here too)");
                        h.PatientId = ext.Length > 0 ? ext : r.GetAttribute("root");
                        gotId = true;
                    }
                    if (Eq(r.Name, "componentOf"))
                    {
                        XmlNodeType nodeType = r.NodeType;
                        while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "componentOf"))
                        {
                            if (!r.Read()) break;
                            nodeType = r.NodeType;
                            if (Eq(r.Name, "subjectDemographicPerson") && (!(gotName && gotBirth) || !gotGender))
                            {
                                while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "subjectDemographicPerson"))
                                {
                                    if (!r.Read()) break;
                                    nodeType = r.NodeType;
                                    if (Eq(r.Name, "name") && !gotName)
                                    {
                                        r.Read();
                                        h.FirstName = r.Value;
                                        gotName = true;
                                    }
                                    if (Eq(r.Name, "birthTime") && !gotBirth)
                                    {
                                        DateTime? t = Hl7Time(r.GetAttribute("value"));
                                        if (t != null) h.BirthDate = t;
                                        gotBirth = true;
                                    }
                                    if (Eq(r.Name, "age") && !h.HasAge)
                                    {
                                        int a;
                                        if (IntTryParse(r.GetAttribute("value"), out a)) { h.Age = a; h.HasAge = true; }
                                        else
                                        {
                                            h.Age = a;
                                            double f;
                                            if (double.TryParse(r.GetAttribute("value"), NumberStyles.Float, CultureInfo.InvariantCulture, out f))
                                            {
                                                h.Age = (int)f;
                                                h.HasAge = true;
                                            }
                                        }
                                    }
                                    if (Eq(r.Name, "weight")) { int v; IntTryParse(r.GetAttribute("value"), out v); h.Weight = v; }
                                    if (Eq(r.Name, "height")) { int v; IntTryParse(r.GetAttribute("value"), out v); h.Height = v; }
                                    if (Eq(r.Name, "administrativeGenderCode") && !gotGender)
                                    {
                                        h.IsMale = r.GetAttribute("code") == "M";
                                        gotGender = true;
                                    }
                                }
                            }
                            if (!Eq(r.Name, "activityTime") || (gotLow && gotHigh)) continue;
                            while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "activityTime"))
                            {
                                if (!r.Read()) break;
                                nodeType = r.NodeType;
                                if (Eq(r.Name, "low") && !gotLow)
                                {
                                    DateTime? t = Hl7Time(r.GetAttribute("value"));
                                    if (t != null) h.StartTime = t;
                                    gotLow = true;
                                }
                                if (Eq(r.Name, "high") && !gotHigh)
                                {
                                    DateTime? t = Hl7Time(r.GetAttribute("value"));
                                    if (t != null) h.EndTime = t;
                                    gotHigh = true;
                                }
                            }
                        }
                    }
                    if (!Eq(r.Name, "component")) continue;
                    {
                        XmlNodeType nodeType = r.NodeType;
                        while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "component"))
                        {
                            if (!r.Read()) break;
                            nodeType = r.NodeType;
                            if (!Eq(r.Name, "series") || h.HasExercise) continue;
                            while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "series"))
                            {
                                if (!r.Read()) break;
                                nodeType = r.NodeType;
                                if (!Eq(r.Name, "effectiveTime") || h.HasExercise) continue;
                                while (nodeType != XmlNodeType.EndElement || !Eq(r.Name, "effectiveTime"))
                                {
                                    if (!r.Read()) break;
                                    nodeType = r.NodeType;
                                    if (!Eq(r.Name, "exerciseTime") || h.HasExercise) continue;
                                    string v = r.GetAttribute("value");
                                    if (v != null && v.Trim().IndexOf(' ') > 0)
                                    {
                                        string[] parts = v.Trim().Split(' ');
                                        int a0, a1 = 0;
                                        bool ok0 = IntTryParse(parts[0], out a0);
                                        bool ok1 = parts.Length > 1 && IntTryParse(parts[1], out a1);
                                        if (parts.Length > 1 && ok0 && ok1) h.Exercise = new[] { a0, a1 };
                                    }
                                    h.HasExercise = true;
                                }
                            }
                        }
                    }
                }
            }
            return h;
        }

        private static DateTime AddYears(DateTime t, int years)
        {
            return t.AddYears(years);                         // 29 Feb → 28 Feb in a non-leap year, like .NET
        }

        private static int TotalSecondsInt(DateTime? end, DateTime start)
        {
            if (end == null) return int.MinValue;             // EndTime = DateTime.MinValue → (int) overflows on x86
            double s = (end.Value - start).TotalSeconds;
            return (s >= -2147483648.0 && s < 2147483648.0) ? (int)s : int.MinValue;
        }

        /// <summary>app: the original analyzer that reads the file, "Rest" or "Stress".</summary>
        public static TestMeta Parse(string path, string app)
        {
            Header h = ReadHeader(path);
            DateTime start = h.StartTime ?? TrimMs(File.GetCreationTime(path));
            DateTime? birth = (h.HasAge && h.Age > 0) ? AddYears(start, -h.Age) : h.BirthDate;
            var m = new TestMeta
            {
                EndTime = h.EndTime, BirthDate = birth, IsMale = h.IsMale, Weight = h.Weight, Height = h.Height,
                PatientId = h.PatientId, FirstName = h.FirstName
            };
            if (app == "Rest")
            {
                if (h.HasExercise && h.Exercise != null && h.Exercise[0] > 0)
                {
                    int a0 = h.Exercise[0], a1 = h.Exercise[1];
                    int sif = Math.Max(0, a0 - RestTime);
                    m.TestType = "Stress";
                    m.StartTime = start.AddSeconds(sif);
                    m.StartStress = a0 - sif;
                    m.StartRecovery = a1 - sif;
                    m.StartTimeInFile = sif;
                }
                else
                {
                    m.TestType = "Rest";
                    m.StartTime = start;
                    m.StartStress = 0;
                    m.StartRecovery = TotalSecondsInt(h.EndTime, start);
                }
            }
            else
            {
                int a0, a1;
                if (h.HasExercise && h.Exercise != null) { a0 = h.Exercise[0]; a1 = h.Exercise[1]; }
                else { a0 = 0; a1 = TotalSecondsInt(h.EndTime, start); }
                m.TestType = a0 > 0 ? "Stress" : "Rest";
                m.StartTime = start;
                m.StartStress = a0;
                m.StartRecovery = a1;
            }
            return m;
        }

        private static DateTime TrimMs(DateTime t)
        {
            return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second);
        }

        /// <summary><c>XmlFile.ReadFile</c>: (8, n) raw digit values (I, II, V1–V6); stops at the first <c>derivation</c>.</summary>
        public static float[][] ReadXml(string path)
        {
            string text = File.ReadAllText(path, new UTF8Encoding(false, false));
            int stop = text.IndexOf("<derivation", StringComparison.Ordinal);
            if (stop >= 0) text = text.Substring(0, stop);
            var leads = new float[8][];
            int pos = 0;
            while (true)
            {
                int s0 = IndexOfTag(text, "<sequence", pos);
                if (s0 < 0) break;
                int gt = text.IndexOf('>', s0);
                if (gt < 0) break;
                int s1 = text.IndexOf("</sequence>", gt + 1, StringComparison.Ordinal);
                if (s1 < 0) break;
                string code = FirstCode(text, gt + 1, s1);
                int idx = code == null ? -1 : Array.IndexOf(Codes, code);
                if (idx >= 0)
                {
                    int d0 = IndexOfTag(text, "<digits", gt + 1);
                    if (d0 >= 0 && d0 < s1)
                    {
                        int dgt = text.IndexOf('>', d0);
                        int d1 = text.IndexOf("</digits>", dgt + 1, StringComparison.Ordinal);
                        if (dgt >= 0 && d1 >= 0 && d1 <= s1) leads[idx] = ParseDigits(text, dgt + 1, d1);
                    }
                }
                pos = s1 + "</sequence>".Length;
            }
            var missing = new List<string>();
            for (int i = 0; i < 8; i++) if (leads[i] == null) missing.Add(Codes[i]);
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
                i = text.IndexOf("<code", i, StringComparison.Ordinal);
                if (i < 0 || i >= to) return null;
                int gt = text.IndexOf('>', i);
                if (gt < 0) gt = text.Length;
                // [^>]* is greedy: the last `code="..."` with a word boundary before the next '>' wins
                string inner = text.Substring(i + 5, gt - (i + 5));
                string found = null;
                int j = 0;
                while (true)
                {
                    j = inner.IndexOf("code=\"", j, StringComparison.Ordinal);
                    if (j < 0) break;
                    bool boundary = j > 0 && !(char.IsLetterOrDigit(inner[j - 1]) || inner[j - 1] == '_');   // j == 0 follows the 'e' of "<code"
                    int q = inner.IndexOf('"', j + 6);
                    if (boundary && q > j + 6) found = inner.Substring(j + 6, q - (j + 6));
                    j += 6;
                }
                if (found != null) return found;
                i += 5;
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
                if (c < '0' || c > '9' || k - i > 15) { isInt = false; break; }
                v = v * 10 + (c - '0');
            }
            if (isInt) return (float)(neg ? -v : v);
            return (float)N.ParseDouble(text.Substring(s, e - s));
        }

        /// <summary><c>EdanDataTransform.Convert</c>: 8 digit leads → 12 engine leads, whole 10000-sample reads only.
        /// Rest stops when readPos + 10000 &gt; total; Stress when readPos + 10000 ≥ total.</summary>
        public static float[][] Transform(float[][] d8, bool stress)
        {
            int total = d8[0].Length;
            for (int l = 1; l < 8; l++) total = Math.Min(total, d8[l].Length);
            int n = (stress ? (total - 1) / ReadChunk : total / ReadChunk) * ReadChunk;
            if (n < 0) n = 0;
            float sat = 32767.0f;
            double lim = (double)(float)((double)0.99f * sat);
            var o = new float[12][];
            for (int l = 0; l < 12; l++) o[l] = new float[n];
            float[] I = d8[0], II = d8[1];
            float[] ka = { -1.0f, -0.5f, 1.0f, -0.5f };
            float[] kb = { 1.0f, -0.5f, -0.5f, 1.0f };
            for (int t = 0; t < n; t++)
            {
                o[0][t] = I[t];
                o[1][t] = II[t];
                bool s = Math.Abs((double)I[t]) >= lim || Math.Abs((double)II[t]) >= lim;
                for (int k = 0; k < 4; k++)
                {
                    float a = (float)((double)ka[k] * I[t]);
                    float b = (float)((double)kb[k] * II[t]);
                    o[2 + k][t] = s ? sat : (float)((double)a + b);
                }
                for (int l = 0; l < 6; l++) o[6 + l][t] = d8[2 + l][t];
            }
            return o;
        }
    }
}
