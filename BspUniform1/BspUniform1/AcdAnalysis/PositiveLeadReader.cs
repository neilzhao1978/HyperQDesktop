using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BspUniform1.AcdAnalysis
{
    public static class PositiveLeadReader
    {
        // Master lead list in UI order
        private static readonly string[] LeadOrder = new[]
        {
            "I", "II", "III", "aVR", "aVL", "aVF",
            "V1", "V2", "V3", "V4", "V5", "V6"
        };

        // For reflection reading of DataItem properties
        private static readonly Dictionary<string, PropertyInfo> LeadPropCache = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);

        // Regex to expand ranges like "V2-V5", "V2~V5", "V2～V5"
        private static readonly Regex VRange = new Regex(@"V\s*([1-6])\s*[-~～]\s*V?\s*([1-6])", RegexOptions.IgnoreCase);

        /// <summary>
        /// Get positive leads for REST by combining a DataItem (per-lead signals) and/or the "一级关注" text.
        /// Pass whichever you have (both optional). If both provided, results are merged.
        /// </summary>
        public static PositiveLeadResult GetRestPositiveLeads(RestExcelReportImporter.RestImportResult rest)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (rest?.DataItems == null || rest.DataItems.Count == 0)
                return BuildResult(set);

            // Find the row named "一级关注"
            var item = rest.DataItems.FirstOrDefault(
                di => string.Equals(di?.Name?.Trim(), "一级关注", StringComparison.Ordinal));

            if (item == null)
                return BuildResult(set);

            void AddIfNotEmpty(string value, string leadLabel)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    set.Add(leadLabel);
            }

            // Map each field to its lead label and add if value is present
            AddIfNotEmpty(item.IValue, "I");
            AddIfNotEmpty(item.IiValue, "II");
            AddIfNotEmpty(item.IiiValue, "III");
            AddIfNotEmpty(item.AvrValue, "aVR");
            AddIfNotEmpty(item.AvlValue, "aVL");
            AddIfNotEmpty(item.AvfValue, "aVF");
            AddIfNotEmpty(item.V1Value, "V1");
            AddIfNotEmpty(item.V2Value, "V2");
            AddIfNotEmpty(item.V3Value, "V3");
            AddIfNotEmpty(item.V4Value, "V4");
            AddIfNotEmpty(item.V5Value, "V5");
            AddIfNotEmpty(item.V6Value, "V6");

            return BuildResult(set);
        }

        /// <summary>
        /// Get positive leads for STRESS by combining a DataItem (per-lead signals) and/or the "阳性导联" text.
        /// Pass whichever you have (both optional). If both provided, results are merged.
        /// </summary>
        public static PositiveLeadResult GetStressPositiveLeads(
            StressExcelReportImporter.StressImportResult stress)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (stress?.DataItems == null || stress.DataItems.Count == 0)
                return BuildResult(set);

            // Find the row named "阳性导联"
            var item = stress.DataItems.FirstOrDefault(
                di => string.Equals(di?.Name?.Trim(), "阳性导联", StringComparison.Ordinal));

            if (item == null)
                return BuildResult(set);

            void AddIfNotEmpty(string value, string leadLabel)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    set.Add(leadLabel);
            }

            // Map each field to its lead label and add if value is present
            AddIfNotEmpty(item.IValue, "I");
            AddIfNotEmpty(item.IiValue, "II");
            AddIfNotEmpty(item.IiiValue, "III");
            AddIfNotEmpty(item.AvrValue, "aVR");
            AddIfNotEmpty(item.AvlValue, "aVL");
            AddIfNotEmpty(item.AvfValue, "aVF");
            AddIfNotEmpty(item.V1Value, "V1");
            AddIfNotEmpty(item.V2Value, "V2");
            AddIfNotEmpty(item.V3Value, "V3");
            AddIfNotEmpty(item.V4Value, "V4");
            AddIfNotEmpty(item.V5Value, "V5");
            AddIfNotEmpty(item.V6Value, "V6");

            return BuildResult(set);
        }

        /// <summary>
        /// Parse positive leads from a summary text like "一级关注：V2、V3、aVR" or "阳性导联: V2-V5".
        /// Robust to punctuation and ranges.
        /// </summary>
        public static List<string> ParsePositiveLeadsFromText(string text)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text)) return SortByLeadOrder(set);

            // Normalize
            var s = text.Trim();

            // Replace label parts like "一级关注", "阳性导联", colons
            s = s.Replace("：", ":").Replace("、", ",").Replace("，", ",").Replace("；", ",").Replace("；", ",");
            s = s.Replace("；", ","); // ensure semicolons treated as commas
            s = s.Replace("（", "(").Replace("）", ")");

            // Normalize Unicode Roman numerals to ASCII
            s = s.Replace("Ⅰ", "I").Replace("Ⅱ", "II").Replace("Ⅲ", "III");

            // Expand V ranges (e.g., V2-V5)
            s = ExpandVRanges(s, set);

            // After expanding, split by common separators
            var parts = s.Split(new[] { ',', ';', ' ', '\t', '|', '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                var token = parts[i].Trim();
                if (string.IsNullOrEmpty(token)) continue;

                // Remove leading label fragments
                if (token.StartsWith("一级关注", StringComparison.OrdinalIgnoreCase) ||
                    token.StartsWith("阳性导联", StringComparison.OrdinalIgnoreCase))
                {
                    // Strip up to colon if present
                    int idx = token.IndexOf(':');
                    if (idx >= 0 && idx < token.Length - 1)
                        token = token.Substring(idx + 1).Trim();
                    else
                        continue; // label-only token
                }

                AddIfLeadToken(set, token);
            }

            return SortByLeadOrder(set);
        }

        /// <summary>
        /// Parse positive leads from a per-lead DataItem row.
        /// A cell is considered "positive" if it contains any of: 阳性/阳/是/true/√/✔/+/＋ or a number &gt; 0.
        /// Cells containing 阴/false/0 are considered non-positive.
        /// </summary>
        public static List<string> ParsePositiveLeadsFromDataItem(DataItem item)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (item == null) return SortByLeadOrder(set);

            // Build property cache lazily (once per type)
            CacheLeadProps(item.GetType());

            for (int i = 0; i < LeadOrder.Length; i++)
            {
                var lead = LeadOrder[i];
                var val = GetLeadCell(item, lead);
                if (IsCellPositive(val)) set.Add(lead);
            }

            return SortByLeadOrder(set);
        }

        /* ============================ Internals ============================ */

        private static PositiveLeadResult BuildResult(HashSet<string> set)
        {
            var list = SortByLeadOrder(set);
            return new PositiveLeadResult
            {
                Leads = list,
                DisplayText = list.Count == 0 ? string.Empty : string.Join("、", list)
            };
        }

        private static List<string> SortByLeadOrder(IEnumerable<string> leads)
        {
            var list = new List<string>();
            var hs = new HashSet<string>(leads ?? new string[0], StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < LeadOrder.Length; i++)
            {
                var lead = LeadOrder[i];
                if (hs.Contains(lead)) list.Add(lead);
            }
            return list;
        }

        private static string ExpandVRanges(string input, HashSet<string> collector)
        {
            // For each range, add Vn to collector and remove the range token
            string s = input;
            Match m = VRange.Match(s);
            while (m.Success)
            {
                int start = SafeParseInt(m.Groups[1].Value);
                int end = SafeParseInt(m.Groups[2].Value);
                if (start > 0 && end > 0)
                {
                    if (start > end)
                    {
                        int tmp = start; start = end; end = tmp;
                    }
                    for (int v = start; v <= end && v <= 6; v++)
                        collector.Add("V" + v.ToString(CultureInfo.InvariantCulture));
                }
                // Remove this matched range from string to avoid re-processing
                s = s.Remove(m.Index, m.Length);
                m = VRange.Match(s);
            }
            return s;
        }

        private static void AddIfLeadToken(HashSet<string> set, string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return;

            // Normalize case for aVR/aVL/aVF and Vn
            var t = token.Trim();

            // Handle common trailing punctuation
            t = t.TrimEnd('.', '。', ',', '，', ';', '；', ')', '）', '、', ':');

            // Normalize unicode roman again just in case
            t = t.Replace("Ⅰ", "I").Replace("Ⅱ", "II").Replace("Ⅲ", "III");

            // Uppercase V prefix if present
            if (t.Length >= 2 && (t[0] == 'v' || t[0] == 'V'))
            {
                // Ensure next char is a digit 1-6
                if (t.Length == 2 && char.IsDigit(t[1]))
                    t = "V" + t[1];
                else if (t.Length == 3 && char.IsDigit(t[1]))
                    t = "V" + t.Substring(1);
            }

            // Normalize aVR/L/F case
            if (string.Equals(t, "avr", StringComparison.OrdinalIgnoreCase)) t = "aVR";
            if (string.Equals(t, "avl", StringComparison.OrdinalIgnoreCase)) t = "aVL";
            if (string.Equals(t, "avf", StringComparison.OrdinalIgnoreCase)) t = "aVF";

            // Map ascii roman numerals only
            if (string.Equals(t, "I", StringComparison.OrdinalIgnoreCase)) { set.Add("I"); return; }
            if (string.Equals(t, "II", StringComparison.OrdinalIgnoreCase)) { set.Add("II"); return; }
            if (string.Equals(t, "III", StringComparison.OrdinalIgnoreCase)) { set.Add("III"); return; }

            // aVR/aVL/aVF
            if (string.Equals(t, "aVR", StringComparison.OrdinalIgnoreCase)) { set.Add("aVR"); return; }
            if (string.Equals(t, "aVL", StringComparison.OrdinalIgnoreCase)) { set.Add("aVL"); return; }
            if (string.Equals(t, "aVF", StringComparison.OrdinalIgnoreCase)) { set.Add("aVF"); return; }

            // V1..V6 exact
            for (int i = 1; i <= 6; i++)
            {
                if (string.Equals(t, "V" + i, StringComparison.OrdinalIgnoreCase))
                {
                    set.Add("V" + i);
                    return;
                }
            }
        }

        private static bool IsCellPositive(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;

            var s = val.Trim();

            // Quick negatives
            if (s.IndexOf("阴", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            if (string.Equals(s, "0", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(s, "false", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(s, "否", StringComparison.OrdinalIgnoreCase)) return false;

            // Positives
            if (s.IndexOf("阳", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (string.Equals(s, "1", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(s, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(s, "是", StringComparison.OrdinalIgnoreCase)) return true;

            // Symbols
            if (s.Contains("√") || s.Contains("✔") || s.Contains("+") || s.Contains("＋") || s.Contains("☑")) return true;

            // Numeric > 0
            double d;
            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out d)) return d > 0;
            if (double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out d)) return d > 0;

            // Fallback: not recognized -> not positive
            return false;
        }

        private static void CacheLeadProps(Type dataItemType)
        {
            // If already cached for this type, skip
            // Key by "TypeName.PropertyName" to avoid collisions if multiple DataItem types exist
            for (int i = 0; i < LeadOrder.Length; i++)
            {
                var lead = LeadOrder[i];
                var key = dataItemType.FullName + "|" + lead;
                if (LeadPropCache.ContainsKey(key)) continue;

                var prop = dataItemType.GetProperty(lead, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (prop != null)
                {
                    LeadPropCache[key] = prop;
                }
            }
        }

        private static string GetLeadCell(object item, string lead)
        {
            if (item == null) return null;
            var key = item.GetType().FullName + "|" + lead;
            PropertyInfo prop;
            if (LeadPropCache.TryGetValue(key, out prop) && prop != null)
            {
                var raw = prop.GetValue(item, null);
                return raw != null ? Convert.ToString(raw, CultureInfo.InvariantCulture) : null;
            }
            return null;
        }

        private static int SafeParseInt(string s)
        {
            int n;
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out n)) return n;
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out n)) return n;
            return 0;
        }
    }

    public sealed class PositiveLeadResult
    {
        public List<string> Leads { get; set; }
        public string DisplayText { get; set; }
    }
}