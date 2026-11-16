using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace HyperqEngine
{
    /// <summary>
    /// Schiller rest input: EDI metadata XML (<c>TestMetaData.Parse</c>) + same-name <c>.ful</c> waveform
    /// (<c>SchillerECGInterface</c>; Python: schiller_meta / schiller).
    /// </summary>
    internal static class SchillerInput
    {
        public const double EnergyFactor = 1.0;
        private const int ChannelsInFile = 12;
        private const float PoundsPerKg = 2.2046225f;
        private const double FeetPerMetre = 3.28084, CmPerMetre = 100.0;
        private const int MsPerSecond = 1000, SamplesPerSecond = 1000;
        private const int RestTime = 150;                     // TestMetaData.REST_TIME
        private const int DeviceLeads = 8;
        private static readonly DateTime MinDate = new DateTime(1, 1, 1);

        private sealed class State
        {
            public DateTime StartTime = MinDate, EndTime = MinDate;
            public string TestType = "Rest";
            public DateTime? BirthDate;
            public bool IsMale;
            public double Weight, Height;
            public string PatientId, FirstName, LastName, EcgDataFile;
            public readonly List<int> Offsets = new List<int>();
        }

        private static string Up(XmlTextReader r) { return r.Name.ToUpper(); }

        private static bool IntTryParse(string v, out int r)
        {
            return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r);
        }

        private static DateTime ParseDateTime(string date, string time)
        {
            DateTime result = MinDate;
            if (date != "")
            {
                DateTime d;
                if (date.Length == 8 && DateTime.TryParseExact(date, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                    result = d;
            }
            if (time != "")
            {
                int hh, mm, ss;
                if (time.Length >= 2 && IntTryParse(Sub(time, 0), out hh) && IntTryParse(Sub(time, 2), out mm) && IntTryParse(Sub(time, 4), out ss))
                    result = result.AddHours(hh).AddMinutes(mm).AddSeconds(ss);
            }
            return result;
        }

        private static string Sub(string s, int i)
        {
            if (i >= s.Length) return "";
            return s.Substring(i, Math.Min(2, s.Length - i));
        }

        private static bool FloatTryParse(string text, out double v)
        {
            try { v = N.F(N.ParseDouble(text ?? "")); return true; }
            catch (FormatException) { v = 0.0; return false; }
        }

        private static double GetWeight(string text, string unit)
        {
            double v;
            if (!FloatTryParse(text, out v)) return 0.0;
            return unit.ToUpper() == "KG" ? v : N.F(v / (double)PoundsPerKg);
        }

        private static double GetHeight(string text, string unit)
        {
            double v;
            if (!FloatTryParse(text, out v)) return 0.0;
            return unit.ToUpper() == "CM" ? v : N.F(N.F(v * CmPerMetre) / FeetPerMetre);
        }

        private static string ReadValueUntil(XmlTextReader r, string stop, string target)
        {
            while (Up(r) != stop && Up(r) != target)
                if (!r.Read()) return null;
            if (Up(r) == target)
            {
                r.Read();
                return r.Value;
            }
            return null;
        }

        private static void ParsePatientInfo(XmlTextReader r, State s)
        {
            XmlNodeType nodeType = r.NodeType;
            while ((nodeType != XmlNodeType.EndElement || Up(r) != "PATDATA") && !r.EOF)
            {
                if (!r.Read()) break;
                nodeType = r.NodeType;
                if (nodeType != XmlNodeType.Element) continue;
                string name = Up(r);
                if (name == "ID" || name == "LASTNAME" || name == "FIRSTNAME")
                {
                    r.Read();
                    if (name == "ID") s.PatientId = r.Value;
                    else if (name == "LASTNAME") s.LastName = r.Value;
                    else s.FirstName = r.Value;
                }
                if (name == "BIRTHDATE")
                {
                    r.Read();
                    DateTime t = ParseDateTime(r.Value, "");
                    if (t != MinDate) s.BirthDate = t;
                }
                if (name == "GENDER")
                {
                    r.Read();
                    s.IsMale = r.Value != "FEMALE";
                }
                if (name == "WEIGHT")
                {
                    r.Read();
                    string value = ReadValueUntil(r, "WEIGHT", "VALUE");
                    if (value != null)
                    {
                        string unit = ReadValueUntil(r, "WEIGHT", "UNIT") ?? "";
                        s.Weight = GetWeight(value, unit);
                    }
                }
                if (Up(r) != "HEIGHT") continue;
                r.Read();
                string hv = ReadValueUntil(r, "HEIGHT", "VALUE");
                if (hv != null)
                {
                    string unit = ReadValueUntil(r, "HEIGHT", "UNIT") ?? "";
                    s.Height = GetHeight(hv, unit);
                }
            }
        }

        private static void ParseTestInfo(XmlTextReader r, State s)
        {
            string date = "", time = "";
            s.TestType = "Rest";
            r.Read();
            XmlNodeType nodeType = r.NodeType;
            while ((Up(r) != "DATE" || nodeType == XmlNodeType.EndElement)
                   && (Up(r) != "STARTDATETIME" || nodeType != XmlNodeType.EndElement || r.EOF))
            {
                if (!r.Read()) return;
            }
            if (Up(r) == "DATE" && nodeType != XmlNodeType.EndElement)
            {
                r.Read();
                date = r.Value;
                r.Read();
                nodeType = r.NodeType;
                while ((Up(r) != "TIME" || nodeType == XmlNodeType.EndElement) && (Up(r) != "STARTDATETIME" || nodeType != XmlNodeType.EndElement)
                       && (Up(r) != "EXAMDESCRIPT" || nodeType != XmlNodeType.EndElement) && !r.EOF)
                {
                    r.Read();
                    nodeType = r.NodeType;
                }
                if (Up(r) == "TIME" && nodeType != XmlNodeType.EndElement)
                {
                    r.Read();
                    nodeType = r.NodeType;
                    time = r.Value;
                }
                DateTime t = ParseDateTime(date, time);
                if (t != MinDate) s.StartTime = t;
            }
            while ((Up(r) != "LOCATION" || nodeType == XmlNodeType.EndElement) && !r.EOF
                   && (Up(r) != "IDU" || nodeType == XmlNodeType.EndElement) && (Up(r) != "EXAMDESCRIPT" || nodeType != XmlNodeType.EndElement))
            {
                r.Read();
                if (r.Value == "EXERCISE_ECG") s.TestType = "Stress";
                nodeType = r.NodeType;
            }
        }

        private static void ParseTestData(XmlTextReader r, State s)
        {
            XmlNodeType nodeType = r.NodeType;
            while (!r.EOF && (Up(r) != "EVENTDATA" || nodeType != XmlNodeType.EndElement))
            {
                int offset = 0;
                bool found = true;
                while (Up(r) != "EVENT" || nodeType == XmlNodeType.EndElement)
                {
                    if (!r.Read()) return;
                    nodeType = r.NodeType;
                    if (Up(r) == "EVENTDATA" && nodeType == XmlNodeType.EndElement) { found = false; break; }
                }
                if (!found) continue;
                while (Up(r) != "EVENT" || nodeType != XmlNodeType.EndElement)
                {
                    if (nodeType != XmlNodeType.EndElement && Up(r) == "OFFSET")
                    {
                        r.Read();
                        int v;
                        offset = IntTryParse(r.Value, out v) ? v / MsPerSecond : 0;
                    }
                    if (nodeType != XmlNodeType.EndElement && Up(r) == "WAVEDATA")
                    {
                        while (nodeType != XmlNodeType.EndElement || Up(r) != "WAVEDATA")
                        {
                            r.Read();
                            nodeType = r.NodeType;
                            if (nodeType != XmlNodeType.EndElement && Up(r) == "EXTERNALREFERENCES")
                            {
                                r.Read();
                                nodeType = r.NodeType;
                                if (!string.IsNullOrEmpty(r.Value)) s.EcgDataFile = r.Value;
                            }
                        }
                    }
                    if (Up(r) == "EVENTDATA" && nodeType == XmlNodeType.EndElement) break;
                    if (!r.Read()) break;
                    nodeType = r.NodeType;
                }
                s.Offsets.Add(offset);
            }
        }

        public static TestMeta Parse(string path)
        {
            var s = new State();
            using (var r = new XmlTextReader(path))
            {
                r.WhitespaceHandling = WhitespaceHandling.None;
                r.Read();
                while (r.Read() && !r.EOF)
                {
                    if (Up(r) == "PATDATA") ParsePatientInfo(r, s);
                    if (Up(r) == "EXAMDESCRIPT" && r.NodeType != XmlNodeType.EndElement) ParseTestInfo(r, s);
                    if (Up(r) == "EVENTDATA" && r.NodeType != XmlNodeType.EndElement)
                    {
                        ParseTestData(r, s);
                        int sif = Math.Max(0, 0 - RestTime);           // always 0: kept as the original computes it
                        s.EndTime = s.StartTime.AddSeconds(s.Offsets[s.Offsets.Count - 1] - sif);
                    }
                }
            }
            return new TestMeta
            {
                TestType = s.TestType, StartTime = s.StartTime, EndTime = s.EndTime, BirthDate = s.BirthDate, IsMale = s.IsMale,
                Weight = s.Weight, Height = s.Height, PatientId = s.PatientId, FirstName = s.FirstName, LastName = s.LastName
            };
        }

        public static string FulPath(string metaXml)
        {
            return Path.ChangeExtension(metaXml, ".ful");
        }

        /// <summary>(8, n) raw values from the .ful (12 int16 per sample, the first 8 are I, II, V1–V6), whole reads only.</summary>
        public static float[][] ReadFul(string path, int startTimeInFile)
        {
            byte[] bytes = File.ReadAllBytes(path);
            int rawCount = bytes.Length / 2;
            int start = Math.Max(0, startTimeInFile * SamplesPerSecond) * ChannelsInFile;
            int samples = (rawCount - start) / ChannelsInFile;
            int blocks = samples / EdanInput.ReadChunk;
            int sampleCount = blocks * EdanInput.ReadChunk;
            var leads = new float[DeviceLeads][];
            for (int l = 0; l < DeviceLeads; l++) leads[l] = new float[sampleCount];
            for (int t = 0; t < sampleCount; t++)
            {
                int byteOffset = (start + t * ChannelsInFile) * 2;
                for (int l = 0; l < DeviceLeads; l++) leads[l][t] = BitConverter.ToInt16(bytes, byteOffset + 2 * l);
            }
            return leads;
        }
    }
}
