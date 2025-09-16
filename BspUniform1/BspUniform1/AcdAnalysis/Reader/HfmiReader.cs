using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BspUniform1.AcdAnalysis.Reader
{

    // Rewritten HFMI reader
    public sealed class HfmiReader : IReader<RestExcelReportImporter.RestImportResult, HfmiResult>
    {
        public string Name => "HfmiReader";

        private static readonly string[] LeadOrder = new[]
        {
            "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6"
        };

        // Backward-compatible static entry point
        public static HfmiResult GetRestHfmi(RestExcelReportImporter.RestImportResult rest)
        {
            return new HfmiReader().Read(rest);
        }

        // IReader implementation
        public HfmiResult Read(RestExcelReportImporter.RestImportResult rest)
        {
            var result = new HfmiResult
            {
                Leads = LeadOrder.ToList(),
                Values = new List<float>(LeadOrder.Length)
            };

            // Default fill with NaN
            for (int i = 0; i < LeadOrder.Length; i++)
                result.Values.Add(float.NaN);

            if (rest == null || rest.DataItems == null || rest.DataItems.Count == 0)
                return result;

            // Find row by name "HFMI"
            var item = rest.DataItems.FirstOrDefault(
                di => string.Equals(di?.Name?.Trim(), "HFMI", StringComparison.Ordinal));

            if (item == null)
                return result;

            // Extract raw strings in the fixed order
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

            // Parse and overwrite NaNs in-order
            for (int i = 0; i < rawValues.Length; i++)
            {
                result.Values[i] = ParseFloatOrNaN(rawValues[i]);
            }

            return result;
        }

        private static float ParseFloatOrNaN(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return float.NaN;

            // 1) Try invariant culture (e.g., "12.34")
            float v;
            if (float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.InvariantCulture, out v))
                return v;

            // 2) Try current culture
            if (float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.CurrentCulture, out v))
                return v;

            // 3) Gentle normalization for localized separators (e.g., "12,34")
            var normalized = text.Replace(',', '.'); // common case
            if (float.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands,
                               CultureInfo.InvariantCulture, out v))
                return v;

            return float.NaN;
        }
    }
}