using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis
{
    public enum EcgResultType
    {
        Unknown = 0,
        Negative,           // 阴性
        Positive,           // 阳性
        SuspiciousPositive  // 可疑阳性
    }

    public sealed class EcgInterpretationResult
    {
        // Rest (静息) summary
        public EcgResultType RestResult { get; set; }
        public List<string> RestPositiveContents { get; set; } = new List<string> ();
        public string RestDisplayText { get; set; }

        // Stress (运动/负荷) summary
        public EcgResultType StressResult { get; set; }
        public string StressDisplayText { get; set; }

        // Convenience flags
        public bool IsRestNegative => RestResult == EcgResultType.Negative;
        public bool IsRestPositiveLike => RestResult == EcgResultType.Positive || RestResult == EcgResultType.SuspiciousPositive;
        public bool IsStressPositiveLike => StressResult == EcgResultType.Positive || StressResult == EcgResultType.SuspiciousPositive;
        public bool IsRestSTPositive => RestPositiveContents.Contains("ST段改变");
        public bool IsRestArrhythmiaPositive => RestPositiveContents.Contains("心律失常");
    }
}
