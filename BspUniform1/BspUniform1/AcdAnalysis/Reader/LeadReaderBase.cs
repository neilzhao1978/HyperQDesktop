using BspUniform1.AcdAnalysis.Reader;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BspUniform1.AcdAnalysis
{
    public abstract class LeadReaderBase<TImport> : IReader<TImport, PositiveLeadResult>
    {
        protected static readonly string[] LeadOrder = new[]
        {
            "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6"
        };

        public abstract string Name { get; }

        // Implement in derived classes to provide the source DataItems and the row name to search.
        protected abstract IList<DataItem> GetDataItems(TImport input);
        protected abstract string RowName { get; }

        public PositiveLeadResult Read(TImport input)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var dataItems = GetDataItems(input);
            if (dataItems == null || dataItems.Count == 0)
                return BuildResult(set);

            var item = dataItems.FirstOrDefault(
                di => string.Equals(di?.Name?.Trim(), RowName, StringComparison.Ordinal));

            if (item == null)
                return BuildResult(set);

            AddIfNotEmpty(set, item.IValue, "I");
            AddIfNotEmpty(set, item.IiValue, "II");
            AddIfNotEmpty(set, item.IiiValue, "III");
            AddIfNotEmpty(set, item.AvrValue, "aVR");
            AddIfNotEmpty(set, item.AvlValue, "aVL");
            AddIfNotEmpty(set, item.AvfValue, "aVF");
            AddIfNotEmpty(set, item.V1Value, "V1");
            AddIfNotEmpty(set, item.V2Value, "V2");
            AddIfNotEmpty(set, item.V3Value, "V3");
            AddIfNotEmpty(set, item.V4Value, "V4");
            AddIfNotEmpty(set, item.V5Value, "V5");
            AddIfNotEmpty(set, item.V6Value, "V6");

            return BuildResult(set);
        }

        private static void AddIfNotEmpty(HashSet<string> set, string value, string leadLabel)
        {
            if (!string.IsNullOrWhiteSpace(value))
                set.Add(leadLabel);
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
}