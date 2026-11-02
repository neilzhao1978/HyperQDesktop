using BspUniform1.AcdAnalysis.Reader;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BspUniform1.AcdAnalysis
{
    // Neutral result model for per-lead float series
    public sealed class LeadFloatResult
    {
        public List<string> Leads { get; set; }   // I, II, III, aVR, aVL, aVF, V1..V6
        public List<float> Values { get; set; }   // Same length/order as Leads
    }

    // Generic base (assumed present)
    // public abstract class RowReaderBase<TImport, TResult> : IReader<TImport, TResult> { ... }

    // Shared base for stress float rows
    public abstract class StressFloatRowReaderBase
        : RowReaderBase<StressExcelReportImporter.StressImportResult, LeadFloatResult>
    {
        protected override IList<DataItem> GetDataItems(StressExcelReportImporter.StressImportResult input)
            => input?.DataItems;

        protected override LeadFloatResult BuildDefaultResult()
        {
            var res = new LeadFloatResult
            {
                Leads = LeadOrder.ToList(),
                Values = new List<float>(LeadOrder.Length)
            };
            for (int i = 0; i < LeadOrder.Length; i++)
                res.Values.Add(float.NaN);
            return res;
        }

        protected override LeadFloatResult BuildFromItem(DataItem item)
        {
            var res = new LeadFloatResult
            {
                Leads = LeadOrder.ToList(),
                Values = new List<float>(LeadOrder.Length)
            };

            var rawValues = new[]
            {
                item.IValue,
                item.IiValue,
                item.IiiValue,
                item.AvrValue,
                item.AvlValue,
                item.AvfValue,
                item.V1Value,
                item.V2Value,
                item.V3Value,
                item.V4Value,
                item.V5Value,
                item.V6Value
            };

            for (int i = 0; i < rawValues.Length; i++)
            {
                res.Values.Add(ParseFloatOrNaN(rawValues[i]));
            }

            return res;
        }

        // Simplified numeric parser: no % handling, just numeric strings.
        protected static float ParseFloatOrNaN(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return float.NaN;

            var t = text.Trim();

            // 1) Try invariant culture (e.g., 12.34)
            if (float.TryParse(t, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.InvariantCulture, out var v))
                return v;

            // 2) Try current culture (handles locales where comma is decimal)
            if (float.TryParse(t, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.CurrentCulture, out v))
                return v;

            // 3) Simple normalization: treat comma as decimal separator
            var normalized = t.Replace(',', '.');
            if (float.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.InvariantCulture, out v))
                return v;

            return float.NaN;
        }
    }

    // Reader for "相对下降"
    public sealed class StressRelativeDepressionReader : StressFloatRowReaderBase
    {
        public override string Name => "StressRelativeDepressionReader";
        protected override string RowName => "相对下降值(%)";
    }

    // Reader for "绝对下降"
    public sealed class StressAbsoluteDepressionReader : StressFloatRowReaderBase
    {
        public override string Name => "StressAbsoluteDepressionReader";
        protected override string RowName => "绝对下降值(μV)";
    }
}