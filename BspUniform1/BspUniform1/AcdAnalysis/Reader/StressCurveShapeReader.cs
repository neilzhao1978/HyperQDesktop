using System;
using System.Collections.Generic;
using System.Linq;

namespace BspUniform1.AcdAnalysis.Reader
{

    // Generic base: same flow as LeadReaderBase, but allows custom TResult
    public abstract class RowReaderBase<TImport, TResult> : IReader<TImport, TResult>
    {
        protected static readonly string[] LeadOrder = new[]
        {
            "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6"
        };

        public abstract string Name { get; }
        protected abstract IList<DataItem> GetDataItems(TImport input);
        protected abstract string RowName { get; }

        // Let derived classes build their specific results
        protected abstract TResult BuildDefaultResult();
        protected abstract TResult BuildFromItem(DataItem item);

        public TResult Read(TImport input)
        {
            var dataItems = GetDataItems(input);
            if (dataItems == null || dataItems.Count == 0)
                return BuildDefaultResult();

            var item = dataItems.FirstOrDefault(
                di => string.Equals(di?.Name?.Trim(), RowName, StringComparison.Ordinal));

            return item == null ? BuildDefaultResult() : BuildFromItem(item);
        }
    }

    // The enum you provided (shown here for completeness)
    public enum CurveShape { L, U, V, bV, sV, Other }

    public sealed class CurveShapeResult
    {
        public List<string> Leads { get; set; }          // I, II, ... V6
        public List<CurveShape> Values { get; set; }     // Same length/order as Leads

        // Optional convenience display
        public string ToDisplayText()
        {
            if (Leads == null || Values == null || Leads.Count == 0 || Leads.Count != Values.Count)
                return string.Empty;

            var parts = new List<string>(Leads.Count);
            for (int i = 0; i < Leads.Count; i++)
            {
                parts.Add($"{Leads[i]}:{ToDisplayToken(Values[i])}");
            }
            return string.Join("、", parts);
        }

        private static string ToDisplayToken(CurveShape shape)
        {
            switch (shape)
            {
                case CurveShape.L: return "L";
                case CurveShape.U: return "U";
                case CurveShape.V: return "V";
                case CurveShape.bV: return "bV";
                case CurveShape.sV: return "sV";
                default: return "其他";
            }
        }
    }

    // STRESS: reads row "波形" (if stress has it; keep if needed)
    public sealed class StressCurveShapeReader
        : RowReaderBase<StressExcelReportImporter.StressImportResult, CurveShapeResult>
    {
        public override string Name => "StressCurveShapeReader";
        protected override string RowName => "高频QRS时间-强度曲线(波形)";
        protected override IList<DataItem> GetDataItems(StressExcelReportImporter.StressImportResult input)
            => input?.DataItems;

        protected override CurveShapeResult BuildDefaultResult()
        {
            var res = new CurveShapeResult
            {
                Leads = LeadOrder.ToList(),
                Values = new List<CurveShape>(LeadOrder.Length)
            };
            for (int i = 0; i < LeadOrder.Length; i++)
                res.Values.Add(CurveShape.Other);
            return res;
        }

        protected override CurveShapeResult BuildFromItem(DataItem item)
        {
            var res = new CurveShapeResult
            {
                Leads = LeadOrder.ToList(),
                Values = new List<CurveShape>(LeadOrder.Length)
            };

            var rawValues = new[]
            {
                item.IValue,  item.IiValue, item.IiiValue,
                item.AvrValue,item.AvlValue,item.AvfValue,
                item.V1Value, item.V2Value, item.V3Value,
                item.V4Value, item.V5Value, item.V6Value
            };

            for (int i = 0; i < rawValues.Length; i++)
            {
                res.Values.Add(ParseCurveShape(rawValues[i]));
            }

            return res;
        }

        public static bool HasAnyNarrowTargetWave(CurveShapeResult curves)
        {
            if (curves == null || curves.Values == null || curves.Values.Count == 0)
                return false;

            foreach (var v in curves.Values)
            {
                switch (v)
                {
                    case CurveShape.L:
                    case CurveShape.U:
                    case CurveShape.V:
                    case CurveShape.sV:
                        return true;
                }
            }
            return false;
        }

        public static bool HasAnyMyocardialBridgeTargetWave(CurveShapeResult curves)
        {
            if (curves == null || curves.Values == null || curves.Values.Count == 0)
                return false;
            foreach (var v in curves.Values)
            {
                switch (v)
                {
                    case CurveShape.bV:
                        return true;
                }
            }
            return false;
        }

        static CurveShape ParseCurveShape(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return CurveShape.Other;

            var t = text.Trim();

            // Exact tokens
            if (string.Equals(t, "L", StringComparison.Ordinal)) return CurveShape.L;
            if (string.Equals(t, "U", StringComparison.Ordinal)) return CurveShape.U;
            if (string.Equals(t, "V", StringComparison.Ordinal)) return CurveShape.V;
            if (string.Equals(t, "bV", StringComparison.Ordinal)) return CurveShape.bV;
            if (string.Equals(t, "sV", StringComparison.Ordinal)) return CurveShape.sV;
            if (string.Equals(t, "其他", StringComparison.Ordinal)) return CurveShape.Other;

            // Be tolerant to simple case variants (e.g., "bv", "SV")
            var lower = t.ToLowerInvariant();
            if (lower == "l") return CurveShape.L;
            if (lower == "u") return CurveShape.U;
            if (lower == "v") return CurveShape.V;
            if (lower == "bv") return CurveShape.bV;
            if (lower == "sv") return CurveShape.sV;

            return CurveShape.Other;
        }
    }
}