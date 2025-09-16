using BspUniform1.AcdAnalysis.Reader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class LeadOverlapUtils
    {
        // Returns true if any stress-positive lead with wave type "Other"
        // also appears in the rest "一级关注" lead list.
        public static bool HasOverlapStressPositiveOtherAndRestLevel1(
            CurveShapeResult stressCurves,
            IEnumerable<string> stressPositiveLeads,
            IEnumerable<string> restLevel1Leads)
        {
            if (stressCurves == null || stressCurves.Leads == null || stressCurves.Values == null)
                return false;
            if (stressPositiveLeads == null || restLevel1Leads == null)
                return false;

            // Build an index map for quick lookup of curve shape by lead
            var indexByLead = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < stressCurves.Leads.Count; i++)
            {
                var key = CanonLead(stressCurves.Leads[i]);
                if (!string.IsNullOrEmpty(key) && !indexByLead.ContainsKey(key))
                    indexByLead[key] = i;
            }

            // Put rest level-1 leads into a set for O(1) membership tests
            var restSet = new HashSet<string>(
                restLevel1Leads.Select(CanonLead).Where(s => !string.IsNullOrEmpty(s)),
                StringComparer.OrdinalIgnoreCase
            );

            // Check each stress-positive lead:
            foreach (var rawLead in stressPositiveLeads)
            {
                var lead = CanonLead(rawLead);
                if (string.IsNullOrEmpty(lead)) continue;

                if (!indexByLead.TryGetValue(lead, out int idx)) continue;

                // Must be wave type "Other" in stress curves
                if (idx >= 0 && idx < stressCurves.Values.Count &&
                    stressCurves.Values[idx] == CurveShape.Other)
                {
                    // And must be present in rest "一级关注"
                    if (restSet.Contains(lead))
                        return true;
                }
            }

            return false;
        }

        // Normalize lead names to a canonical form (I, II, III, aVR, aVL, aVF, V1..V6)
        private static string CanonLead(string lead)
        {
            if (string.IsNullOrWhiteSpace(lead)) return null;
            var t = lead.Trim();

            if (t.Equals("i", StringComparison.OrdinalIgnoreCase)) return "I";
            if (t.Equals("ii", StringComparison.OrdinalIgnoreCase)) return "II";
            if (t.Equals("iii", StringComparison.OrdinalIgnoreCase)) return "III";

            if (t.Equals("avr", StringComparison.OrdinalIgnoreCase)) return "aVR";
            if (t.Equals("avl", StringComparison.OrdinalIgnoreCase)) return "aVL";
            if (t.Equals("avf", StringComparison.OrdinalIgnoreCase)) return "aVF";

            if (t.Length >= 2 && (t[0] == 'v' || t[0] == 'V'))
                return "V" + t.Substring(1); // V1..V6

            return t; // assume already canonical
        }
    }
}
