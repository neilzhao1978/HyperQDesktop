using System;
using System.Collections.Generic;
using System.Linq;

namespace BspUniform1.AcdAnalysis
{
    public static class PositiveLeadReader
    {

        private static readonly string[] LeadOrder = new[]
        {
            "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6"
        };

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
    }

    public sealed class PositiveLeadResult
    {
        public List<string> Leads { get; set; }
        public string DisplayText { get; set; }
    }
}