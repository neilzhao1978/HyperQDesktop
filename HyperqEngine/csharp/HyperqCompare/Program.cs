using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace HyperqCompare
{
    /// <summary>
    /// Compares a generated `_bsp` with a reference `_bsp` (the original analyzer's or the Python tool's).
    ///
    ///     HyperqCompare.exe generated_bsp reference_bsp [--ignore Name[,Name...]]
    ///
    /// UniqueId, Created and Modified are always ignored. The check has two levels:
    ///   1. text: the whole file, byte for byte, after the ignored values are blanked (encoding, BOM, layout, numbers);
    ///   2. fields: every element value, token by token, so a difference is reported by field and position.
    /// Exit code 0 = identical (apart from the ignored fields), 1 = different, 2 = usage / read error.
    /// </summary>
    internal static class Program
    {
        private static readonly string[] AlwaysIgnored = { "UniqueId", "Created", "Modified" };
        private static readonly byte[] Utf8Bom = { 0xEF, 0xBB, 0xBF };
        private const int ExitIdentical = 0, ExitDifferent = 1, ExitError = 2;
        private const int ContextChars = 40;       // text shown on each side of the first text difference
        private const int MaxShownChars = 60;      // longer single values are cut in the report
        private const string Missing = "<none>";

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length < 2)
            {
                Console.Error.WriteLine("HyperqCompare <generated_bsp> <reference_bsp> [--ignore Name[,Name...]]");
                return ExitError;
            }
            var ignored = new HashSet<string>(AlwaysIgnored);
            for (int i = 2; i < args.Length; i++)
                if (args[i] == "--ignore" && i + 1 < args.Length)
                    foreach (string name in args[++i].Split(',')) ignored.Add(name.Trim());
            try
            {
                return Compare(args[0], args[1], ignored);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("error: " + ex.Message);
                return ExitError;
            }
        }

        /// <summary>Replaces the values of the ignored elements with *, in both layouts (attributes on one or several lines).</summary>
        private static string Blank(string text, IEnumerable<string> names)
        {
            foreach (string name in names)
            {
                text = Regex.Replace(text, "(<" + Regex.Escape(name) + @"\b[^>]*?\bval="")[^""]*("")", "$1*$2");
                text = Regex.Replace(text, "(<" + Regex.Escape(name) + @"\b[^>]*?\btitle="")[^""]*("")", "$1*$2");
                text = Regex.Replace(text, "(<" + Regex.Escape(name) + @"\b[^>]*?\bdescription="")[^""]*("")", "$1*$2");
            }
            return text;
        }

        private sealed class Field
        {
            public string Path;      // Object[index].Element or Object[index].Element@attribute
            public string Value;
        }

        /// <summary>Every attribute value of every object's elements, except the type attributes.</summary>
        private static List<Field> Fields(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            var doc = new XmlDocument();
            doc.LoadXml("<R>" + text.TrimStart('\uFEFF') + "</R>");
            var fields = new List<Field>();
            var objectCounts = new Dictionary<string, int>();
            foreach (XmlNode test in doc.DocumentElement.ChildNodes)
            {
                if (!(test is XmlElement)) continue;
                foreach (XmlNode group in test.ChildNodes)
                {
                    if (!(group is XmlElement)) continue;
                    foreach (XmlNode obj in group.ChildNodes)
                    {
                        if (!(obj is XmlElement)) continue;
                        string key = test.Name + "/" + obj.Name;
                        int objIndex;
                        objectCounts.TryGetValue(key, out objIndex);
                        objectCounts[key] = objIndex + 1;
                        foreach (XmlNode node in obj.ChildNodes)
                        {
                            var element = node as XmlElement;
                            if (element == null) continue;
                            foreach (XmlAttribute attr in element.Attributes)
                            {
                                if (attr.Name == "type" || attr.Name == "arrType") continue;
                                fields.Add(new Field
                                {
                                    Path = obj.Name + "[" + objIndex + "]." + element.Name + (attr.Name == "val" ? "" : "@" + attr.Name),
                                    Value = attr.Value
                                });
                            }
                        }
                    }
                }
            }
            return fields;
        }

        private static bool IsIgnored(string path, HashSet<string> ignored)
        {
            string name = path.Substring(path.IndexOf("].", StringComparison.Ordinal) + 2);
            int at = name.IndexOf('@');
            if (at >= 0) name = name.Substring(0, at);
            return ignored.Contains(name);
        }

        private static bool HasBom(byte[] bytes)
        {
            return bytes.Length >= Utf8Bom.Length && bytes.Take(Utf8Bom.Length).SequenceEqual(Utf8Bom);
        }

        private static int Compare(string genPath, string refPath, HashSet<string> ignored)
        {
            byte[] genBytes = File.ReadAllBytes(genPath), refBytes = File.ReadAllBytes(refPath);
            bool genBom = HasBom(genBytes), refBom = HasBom(refBytes);
            string genText = Blank(Encoding.UTF8.GetString(genBytes), ignored), refText = Blank(Encoding.UTF8.GetString(refBytes), ignored);
            bool textSame = genText == refText && genBom == refBom;

            List<Field> genFields = Fields(genPath), refFields = Fields(refPath);
            var genValues = genFields.Where(f => !IsIgnored(f.Path, ignored)).ToDictionary(f => f.Path, f => f.Value);
            var refValues = refFields.Where(f => !IsIgnored(f.Path, ignored)).ToDictionary(f => f.Path, f => f.Value);
            var report = new List<string>();
            int fieldDiffs = 0;
            foreach (string path in refValues.Keys.Union(genValues.Keys))
            {
                string genValue, refValue;
                bool inGen = genValues.TryGetValue(path, out genValue), inRef = refValues.TryGetValue(path, out refValue);
                if (!inGen) { report.Add("  only in reference: " + path); fieldDiffs++; continue; }
                if (!inRef) { report.Add("  only in generated: " + path); fieldDiffs++; continue; }
                if (genValue == refValue) continue;
                fieldDiffs++;
                string[] genTokens = genValue.Split(' '), refTokens = refValue.Split(' ');
                if (genTokens.Length == 1 && refTokens.Length == 1)
                {
                    report.Add(string.Format("  {0}: generated \"{1}\", reference \"{2}\"", path, Short(genValue), Short(refValue)));
                    continue;
                }
                int tokenCount = Math.Max(genTokens.Length, refTokens.Length), diffTokens = 0, firstDiff = -1;
                double maxAbs = 0;
                for (int i = 0; i < tokenCount; i++)
                {
                    string genToken = i < genTokens.Length ? genTokens[i] : Missing, refToken = i < refTokens.Length ? refTokens[i] : Missing;
                    if (genToken == refToken) continue;
                    diffTokens++;
                    if (firstDiff < 0) firstDiff = i;
                    double genNumber, refNumber;
                    if (double.TryParse(genToken, NumberStyles.Float, CultureInfo.InvariantCulture, out genNumber)
                        && double.TryParse(refToken, NumberStyles.Float, CultureInfo.InvariantCulture, out refNumber)
                        && !double.IsNaN(genNumber) && !double.IsNaN(refNumber))
                        maxAbs = Math.Max(maxAbs, Math.Abs(genNumber - refNumber));
                }
                report.Add(string.Format(CultureInfo.InvariantCulture,
                    "  {0}: {1} of {2} tokens differ (lengths {3}/{4}); first at [{5}]: generated {6}, reference {7}; max |diff| {8:G6}",
                    path, diffTokens, tokenCount, genTokens.Length, refTokens.Length, firstDiff,
                    firstDiff < genTokens.Length ? genTokens[firstDiff] : Missing,
                    firstDiff < refTokens.Length ? refTokens[firstDiff] : Missing, maxAbs));
            }
            if (textSame && fieldDiffs == 0)
            {
                Console.WriteLine("IDENTICAL  " + Path.GetFileName(genPath));
                return ExitIdentical;
            }
            Console.WriteLine(string.Format("DIFFERENT  {0}  (text {1}, BOM {2}/{3}, {4} field(s) differ)", Path.GetFileName(genPath),
                textSame ? "same" : "differs", genBom ? "yes" : "no", refBom ? "yes" : "no", fieldDiffs));
            if (!textSame && fieldDiffs == 0) Console.WriteLine("  " + FirstTextDiff(genText, refText));
            foreach (string line in report) Console.WriteLine(line);
            return ExitDifferent;
        }

        private static string FirstTextDiff(string genText, string refText)
        {
            int pos = 0;
            while (pos < genText.Length && pos < refText.Length && genText[pos] == refText[pos]) pos++;
            Func<string, string> context = s =>
                s.Substring(Math.Max(0, pos - ContextChars), Math.Min(2 * ContextChars, s.Length - Math.Max(0, pos - ContextChars)))
                 .Replace("\r", "\\r").Replace("\n", "\\n");
            return string.Format("first text difference at char {0}: generated \"{1}\" / reference \"{2}\"", pos, context(genText), context(refText));
        }

        private static string Short(string s)
        {
            return s.Length > MaxShownChars ? s.Substring(0, MaxShownChars) + "…" : s;
        }
    }
}
