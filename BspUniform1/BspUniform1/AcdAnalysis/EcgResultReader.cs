using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis
{
    using System;
    using System.Collections.Generic;

    public static class EcgResultReader
    {
        // Keywords we care about
        private const string KW_Positive = "阳性";
        private const string KW_SuspiciousPositive = "可疑阳性";
        private const string KW_Negative = "阴性";

        private static readonly string[] RestPositiveMarkers = new[]
        {
            "ST段改变",
            "心律失常"
        };

        public static EcgInterpretationResult Read(RestPatientData rest, StressPatientData stress)
        {
            var result = new EcgInterpretationResult();

            // 1) Parse Rest ECG
            var restText = (rest?.ECGAnalysisResult ?? string.Empty).Trim();
            result.RestResult = Classify(restText);

            if (result.RestResult == EcgResultType.Positive || result.RestResult == EcgResultType.SuspiciousPositive)
            {
                foreach (var marker in RestPositiveMarkers)
                {
                    if (Contains(restText, marker))
                    {
                        result.RestPositiveContents.Add(marker);
                    }
                }
            }

            result.RestDisplayText = BuildRestDisplay(result.RestResult, result.RestPositiveContents);

            // 2) Parse Stress ECG
            var stressText = (stress?.STAnalysisResult ?? string.Empty).Trim();
            result.StressResult = Classify(stressText);
            result.StressDisplayText = BuildStressDisplay(result.StressResult);

            return result;
        }

        private static EcgResultType Classify(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return EcgResultType.Unknown;

            // Important: check "可疑阳性" before "阳性" since it contains "阳性"
            if (Contains(text, KW_SuspiciousPositive))
                return EcgResultType.SuspiciousPositive;

            if (Contains(text, KW_Positive))
                return EcgResultType.Positive;

            if (Contains(text, KW_Negative))
                return EcgResultType.Negative;

            return EcgResultType.Unknown;
        }

        private static bool Contains(string haystack, string needle)
        {
            // Chinese terms: Ordinal comparison is fine; case-insensitivity is irrelevant.
            return haystack?.IndexOf(needle, StringComparison.Ordinal) >= 0;
        }

        private static string StatusLabel(EcgResultType type)
        {
            switch (type)
            {
                case EcgResultType.Negative:
                    return "阴性";
                case EcgResultType.Positive:
                    return "阳性";
                case EcgResultType.SuspiciousPositive:
                    return "可疑阳性";
                default:
                    return "未知";
            }
        }

        private static string BuildRestDisplay(EcgResultType type, List<string> contents)
        {
            var baseText = $"静息心电图{StatusLabel(type)}";
            if ((type == EcgResultType.Positive || type == EcgResultType.SuspiciousPositive) && contents != null && contents.Count > 0)
            {
                return $"{baseText}: {string.Join("、", contents)}";
            }
            return baseText;
        }

        private static string BuildStressDisplay(EcgResultType type)
        {
            // If you prefer to collapse 可疑阳性 into 阳性, replace StatusLabel with:
            // var label = (type == EcgResultType.SuspiciousPositive) ? "阳性(可疑)" : StatusLabel(type);
            var label = StatusLabel(type);
            return $"运动心电图{label}";
        }
    }
}
