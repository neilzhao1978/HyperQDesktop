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

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length < 2)
            {
                Console.Error.WriteLine("HyperqCompare <generated_bsp> <reference_bsp> [--ignore Name[,Name...]]");
                return 2;
            }
            var ignored = new HashSet<string>(AlwaysIgnored);
            for (int i = 2; i < args.Length; i++)
                if (args[i] == "--ignore" && i + 1 < args.Length)
                    foreach (string n in args[++i].Split(',')) ignored.Add(n.Trim());
            try
            {
                return Compare(args[0], args[1], ignored);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("error: " + ex.Message);
                return 2;
            }
        }

        private static string Blank(string text, IEnumerable<string> names)
        {
            foreach (string n in names)
            {
                // <Name type=".." val=".." /> on one line, or attributes on separate lines
                text = Regex.Replace(text, "(<" + Regex.Escape(n) + @"\b[^>]*?\bval="")[^""]*("")", "$1*$2");
                text = Regex.Replace(text, "(<" + Regex.Escape(n) + @"\b[^>]*?\btitle="")[^""]*("")", "$1*$2");
                text = Regex.Replace(text, "(<" + Regex.Escape(n) + @"\b[^>]*?\bdescription="")[^""]*("")", "$1*$2");
            }
            return text;
        }

        private sealed class Field
        {
            public string Path;
            public string Value;
        }

        private static List<Field> Fields(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            var doc = new XmlDocument();
            doc.LoadXml("<R>" + text.TrimStart('\uFEFF') + "</R>");
            var o = new List<Field>();
            var counters = new Dictionary<string, int>();
            foreach (XmlNode top in doc.DocumentElement.ChildNodes)
            {
                if (!(top is XmlElement)) continue;
                foreach (XmlNode grp in top.ChildNodes)
                {
                    if (!(grp is XmlElement)) continue;
                    foreach (XmlNode obj in grp.ChildNodes)
                    {
                        if (!(obj is XmlElement)) continue;
                        string key = top.Name + "/" + obj.Name;
                        int idx;
                        counters.TryGetValue(key, out idx);
                        counters[key] = idx + 1;
                        foreach (XmlNode el in obj.ChildNodes)
                        {
                            var e = el as XmlElement;
                            if (e == null) continue;
                            foreach (XmlAttribute a in e.Attributes)
                            {
                                if (a.Name == "type" || a.Name == "arrType") continue;
                                o.Add(new Field { Path = obj.Name + "[" + idx + "]." + e.Name + (a.Name == "val" ? "" : "@" + a.Name), Value = a.Value });
                            }
                        }
                    }
                }
            }
            return o;
        }

        private static bool IsIgnored(string path, HashSet<string> ignored)
        {
            string name = path.Substring(path.IndexOf("].", StringComparison.Ordinal) + 2);
            int at = name.IndexOf('@');
            if (at >= 0) name = name.Substring(0, at);
            return ignored.Contains(name);
        }

        private static int Compare(string genPath, string refPath, HashSet<string> ignored)
        {
            byte[] gb = File.ReadAllBytes(genPath), rb = File.ReadAllBytes(refPath);
            bool gBom = gb.Length >= 3 && gb[0] == 0xEF && gb[1] == 0xBB && gb[2] == 0xBF;
            bool rBom = rb.Length >= 3 && rb[0] == 0xEF && rb[1] == 0xBB && rb[2] == 0xBF;
            string gt = Blank(Encoding.UTF8.GetString(gb), ignored), rt = Blank(Encoding.UTF8.GetString(rb), ignored);
            bool textSame = gt == rt && gBom == rBom;

            List<Field> gf = Fields(genPath), rf = Fields(refPath);
            var gd = gf.Where(f => !IsIgnored(f.Path, ignored)).ToDictionary(f => f.Path, f => f.Value);
            var rd = rf.Where(f => !IsIgnored(f.Path, ignored)).ToDictionary(f => f.Path, f => f.Value);
            var lines = new List<string>();
            int fieldDiffs = 0;
            foreach (string p in rd.Keys.Union(gd.Keys))
            {
                string g, r;
                bool hg = gd.TryGetValue(p, out g), hr = rd.TryGetValue(p, out r);
                if (!hg) { lines.Add("  only in reference: " + p); fieldDiffs++; continue; }
                if (!hr) { lines.Add("  only in generated: " + p); fieldDiffs++; continue; }
                if (g == r) continue;
                fieldDiffs++;
                string[] gtok = g.Split(' '), rtok = r.Split(' ');
                if (gtok.Length == 1 && rtok.Length == 1)
                {
                    lines.Add(string.Format("  {0}: generated \"{1}\", reference \"{2}\"", p, Short(g), Short(r)));
                    continue;
                }
                int n = Math.Max(gtok.Length, rtok.Length), bad = 0, first = -1;
                double maxAbs = 0;
                for (int i = 0; i < n; i++)
                {
                    string a = i < gtok.Length ? gtok[i] : "<none>", b = i < rtok.Length ? rtok[i] : "<none>";
                    if (a == b) continue;
                    bad++;
                    if (first < 0) first = i;
                    double x, y;
                    if (double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out x)
                        && double.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out y) && !double.IsNaN(x) && !double.IsNaN(y))
                        maxAbs = Math.Max(maxAbs, Math.Abs(x - y));
                }
                lines.Add(string.Format(CultureInfo.InvariantCulture,
                    "  {0}: {1} of {2} tokens differ (lengths {3}/{4}); first at [{5}]: generated {6}, reference {7}; max |diff| {8:G6}",
                    p, bad, n, gtok.Length, rtok.Length, first, first < gtok.Length ? gtok[first] : "<none>",
                    first < rtok.Length ? rtok[first] : "<none>", maxAbs));
            }
            if (textSame && fieldDiffs == 0)
            {
                Console.WriteLine("IDENTICAL  " + Path.GetFileName(genPath));
                return 0;
            }
            Console.WriteLine(string.Format("DIFFERENT  {0}  (text {1}, BOM {2}/{3}, {4} field(s) differ)", Path.GetFileName(genPath),
                textSame ? "same" : "differs", gBom ? "yes" : "no", rBom ? "yes" : "no", fieldDiffs));
            if (!textSame && fieldDiffs == 0) Console.WriteLine("  " + FirstTextDiff(gt, rt));
            foreach (string l in lines) Console.WriteLine(l);
            return 1;
        }

        private static string FirstTextDiff(string a, string b)
        {
            int i = 0;
            while (i < a.Length && i < b.Length && a[i] == b[i]) i++;
            Func<string, string> ctx = s => s.Substring(Math.Max(0, i - 40), Math.Min(80, s.Length - Math.Max(0, i - 40)))
                .Replace("\r", "\\r").Replace("\n", "\\n");
            return string.Format("first text difference at char {0}: generated \"{1}\" / reference \"{2}\"", i, ctx(a), ctx(b));
        }

        private static string Short(string s)
        {
            return s.Length > 60 ? s.Substring(0, 60) + "…" : s;
        }
    }
}
