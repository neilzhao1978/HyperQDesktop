using BspUniform1.AcdAnalysis.Reader;
using Spire.Xls.Core.Converter.Exporting.UOF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static BspUniform1.AcdAnalysis.StressExcelReportImporter;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// Produces final clinical conclusions from Rest / Stress results.
    /// </summary>
    public sealed class ClinicalConclusionAnalyzer
    {
        public ClinicalConclusionResult Analyze(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var result = new ClinicalConclusionResult
            {
                // 1) 心肌缺血
                IschemiaQualitative = DetermineMyocardialIschemiaQualitative(rest, stress),
                IschemiaQuantitative = DetermineMyocardialIschemiaQuantitative(rest, stress),

                // 2) 冠脉狭窄
                CoronaryStenosisQualitative = DetermineCoronaryStenosisQualitative(rest, stress),
                CoronaryStenosisQuantitative = DetermineCoronaryStenosisQuantitative(rest, stress),

                // 3) 心肌桥
                MyocardialBridge = DetermineMyocardialBridge(rest, stress),

                // 4) 冠脉微循环
                CoronaryMicrocirculation = DetermineCoronaryMicrocirculation(rest, stress),

                // 用药提示（基于用药的提示）
                MedicationHint = BuildMedicationHint(rest != null ? rest.Patient : null,
                                                     stress != null ? stress.Patient : null)
            };

            // Fill Chinese text for UI
            result.IschemiaQualitativeText = ToChinese(result.IschemiaQualitative);
            result.IschemiaQuantitativeText = ToChinese(result.IschemiaQuantitative);
            result.CoronaryStenosisQualitativeText = ToChinese(result.CoronaryStenosisQualitative);
            result.CoronaryStenosisQuantitativeText = ToChinese(result.CoronaryStenosisQuantitative);
            result.MyocardialBridgeText = ToChinese(result.MyocardialBridge);
            result.CoronaryMicrocirculationText = ToChinese(result.CoronaryMicrocirculation);

            return result;
        }

        // Add to ClinicalConclusionAnalyzer
        public string BuildTextConclusion(ClinicalConclusionResult result)
        {
            var sb = new StringBuilder();

            string ischemiaQual = result != null ? (result.IschemiaQualitativeText ?? "未知") : "未知";
            string ischemiaQuant = result != null ? (result.IschemiaQuantitativeText ?? "未知") : "未知";
            string stenosisQual = result != null ? (result.CoronaryStenosisQualitativeText ?? "未知") : "未知";
            string stenosisQuant = result != null ? (result.CoronaryStenosisQuantitativeText ?? "未知") : "未知";
            string bridge = result != null ? (result.MyocardialBridgeText ?? "未知") : "未知";
            string micro = result != null ? (result.CoronaryMicrocirculationText ?? "未知") : "未知";

            sb.Append("心肌缺血：").Append(ischemiaQual).Append("；程度：").Append(ischemiaQuant).AppendLine();
            sb.Append("冠脉狭窄：").Append(stenosisQual).Append("；程度：").Append(stenosisQuant).AppendLine();
            sb.Append("心肌桥：").Append(bridge).AppendLine();
            sb.Append("冠脉微循环：").Append(micro).AppendLine();

            string hint = result != null ? (result.MedicationHint ?? string.Empty) : string.Empty;
            hint = hint.Trim();

            if (string.IsNullOrWhiteSpace(hint))
            {
                sb.Append("用药提示：无");
            }
            else
            {
                // Avoid double label if the hint already includes "用药提示："
                if (hint.StartsWith("用药提示", StringComparison.Ordinal))
                {
                    sb.Append(hint);
                }
                else
                {
                    sb.Append("用药提示：").Append(hint);
                }
            }

            return sb.ToString();
        }

        // Convenience: run Analyze(...) and return the text conclusion directly.
        public string AnalyzeAndBuildTextConclusion(
        RestExcelReportImporter.RestImportResult rest,
        StressExcelReportImporter.StressImportResult stress)
        {
            var result = Analyze(rest, stress);
            return BuildTextConclusion(result);
        }

        /* ===================== Placeholder Judgment Functions ===================== */
        // These functions are intentionally left without logic (TODO) and return default/Unknown.

        // 1) 心肌缺血
        private IschemiaQualitativeLevel DetermineMyocardialIschemiaQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // Leads
            var restPos = new RestPositiveLeadReader().Read(rest);
            var stressPos = new StressPositiveLeadReader().Read(stress);
            var restSig = new RestSignificatedLeadReader().Read(rest);
            var stressSig = new StressSignificatedLeadReader().Read(stress);

            // HFMI
            var hfmi = new HfmiReader().Read(rest);
            // ECG interpretation
            EcgInterpretationResult AllEcgSummary = new EcgInterpretationReader().Read(new EcgInterpretationInput
            {
                Rest = rest.Patient,
                Stress = stress.Patient
            });

            bool IsPositve = AllEcgSummary.IsRestSTPositive
                || AllEcgSummary.IsStressPositiveLike
                || restPos.Leads.Count > 0 || stressPos.Leads.Count > 0
                || restSig.Leads.Count > 1 || stressSig.Leads.Count > 1;

            if (!IsPositve)
            {
                return IschemiaQualitativeLevel.Negative;
            }
            int positiveCount = 0;
            if (AllEcgSummary.IsRestSTPositive || AllEcgSummary.IsStressPositiveLike)
            {
                positiveCount++;
            }

            if (restPos.Leads.Count > 0 || restSig.Leads.Count > 1)
            {
                positiveCount++;
            }

            if (stressPos.Leads.Count > 0 || stressSig.Leads.Count > 1)
            {
                positiveCount++;
            }

            if (positiveCount == 1)
            {
                return IschemiaQualitativeLevel.Possible;
            }
            else if (positiveCount == 2)
            {
                return IschemiaQualitativeLevel.HighlySuspected;
            }
            else if (positiveCount == 3)
            {
                return IschemiaQualitativeLevel.Positive;
            }
            return IschemiaQualitativeLevel.Unknown;
        }

        private IschemiaQuantitativeLevel DetermineMyocardialIschemiaQuantitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var restPos = new RestPositiveLeadReader().Read(rest);
            var stressPos = new StressPositiveLeadReader().Read(stress);
            var restSig = new RestSignificatedLeadReader().Read(rest);
            var stressSig = new StressSignificatedLeadReader().Read(stress);

            // HFMI
            var hfmi = new HfmiReader().Read(rest);
            float maxHfmi = hfmi.GetMaxValue();

            int stressPosCount = stressPos.Leads.Count + stressSig.Leads.Count / 2;
            int restPosCount = restPos.Leads.Count + restSig.Leads.Count / 2;


            if (stressPosCount >= 7 || restPosCount >= 10 || maxHfmi >= 0.45)
            {
                return IschemiaQuantitativeLevel.Severe;
            }
            else if (stressPosCount >= 5 || restPosCount >= 7 || maxHfmi >= 0.35)
            {
                return IschemiaQuantitativeLevel.ModeratelySevere;
            }
            else if (stressPosCount >= 3 || restPosCount >= 4 || maxHfmi >= 0.25)
            {
                return IschemiaQuantitativeLevel.Moderate;
            }
            else if (stressPosCount >= 1 || restPosCount >= 3 || maxHfmi >= 0.15)
            {
                return IschemiaQuantitativeLevel.Mild;
            }

            return IschemiaQuantitativeLevel.Unknown;
        }

        // 2) 冠脉狭窄
        private TwoState DetermineCoronaryStenosisQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var stressCurveReader = new StressCurveShapeReader();
            var stressCurves = stressCurveReader.Read(stress);

            bool hasSharpDecline = StressCurveShapeReader.HasAnyNarrowTargetWave(stressCurves);
            return hasSharpDecline ? TwoState.Positive : TwoState.Negative;
        }

        private StenosisQuantitativeLevel DetermineCoronaryStenosisQuantitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var relReader = new BspUniform1.AcdAnalysis.StressRelativeDepressionReader();
            var absReader = new BspUniform1.AcdAnalysis.StressAbsoluteDepressionReader();
            LeadFloatResult relative = relReader.Read(stress);
            LeadFloatResult absolute = absReader.Read(stress);


            float maxRel = StressDepressionUtils.GetMaxRelativeDepression(relative);
            float maxAbs = StressDepressionUtils.GetMaxAbsoluteDepression(absolute);

            if (maxRel >= 65 || maxAbs >= 3.0)
            {
                return StenosisQuantitativeLevel.Percent70;
            }
            else if (maxRel >= 50 || maxAbs >= 2.0)
            {
                return StenosisQuantitativeLevel.Percent50;
            }
            else if (maxRel >= 35 || maxAbs >= 1.0)
            {
                return StenosisQuantitativeLevel.Percent25;
            }
            return StenosisQuantitativeLevel.Unknown;
        }

        // 3) 心肌桥
        private TwoState DetermineMyocardialBridge(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var stressCurveReader = new StressCurveShapeReader();
            var stressCurves = stressCurveReader.Read(stress);

            bool hasSlowDecline = StressCurveShapeReader.HasAnyMyocardialBridgeTargetWave(stressCurves);
            return hasSlowDecline ? TwoState.Positive : TwoState.Negative;
        }

        // 4) 冠脉微循环
        private TwoState DetermineCoronaryMicrocirculation(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // Prepare inputs (replace extraction with your actual API)
            var stressCurves = new StressCurveShapeReader().Read(stress);  // or StressCurveShapeReader if your stress has 波形
            var stressPositive = new StressPositiveLeadReader().Read(stress); // yields positive leads during stress
            var restLevel1 = new RestPositiveLeadReader().Read(rest);         // “一级关注” in rest

            // Convert your positive-lead results into lead-name lists
            // Replace SelectedLeads with how your PositiveLeadResult exposes them.
            IEnumerable<string> stressPositiveLeads = stressPositive.Leads;
            IEnumerable<string> restLevel1Leads = restLevel1.Leads;

            // Check overlap
            bool hasOverlap = LeadOverlapUtils.HasOverlapStressPositiveOtherAndRestLevel1(
                stressCurves,
                stressPositiveLeads,
                restLevel1Leads
            );

            if (hasOverlap)
                return TwoState.Positive;
            else return TwoState.Negative;
        }

        private string BuildMedicationHint(RestPatientData restPatient, StressPatientData stressPatient)
        {
            var builder = new BspUniform1.AcdAnalysis.MedicationHintBuilder();

            string hint = builder.BuildMedicationHint(restPatient, stressPatient);
            return hint;
        }

        /* ============================ Text Mappers (C# 7.3) ============================ */

        private static string ToChinese(IschemiaQualitativeLevel v)
        {
            switch (v)
            {
                case IschemiaQualitativeLevel.Negative: return "阴性";
                case IschemiaQualitativeLevel.Possible: return "可能";
                case IschemiaQualitativeLevel.HighlySuspected: return "高度疑似";
                case IschemiaQualitativeLevel.Positive: return "阳性";
                default: return "未知";
            }
        }

        private static string ToChinese(IschemiaQuantitativeLevel v)
        {
            switch (v)
            {
                case IschemiaQuantitativeLevel.Mild: return "轻度";
                case IschemiaQuantitativeLevel.Moderate: return "中度";
                case IschemiaQuantitativeLevel.ModeratelySevere: return "偏重";
                case IschemiaQuantitativeLevel.Severe: return "严重";
                default: return "未知";
            }
        }

        private static string ToChinese(TwoState v)
        {
            switch (v)
            {
                case TwoState.Negative: return "阴性";
                case TwoState.Positive: return "阳性";
                default: return "未知";
            }
        }

        private static string ToChinese(StenosisQuantitativeLevel v)
        {
            switch (v)
            {
                case StenosisQuantitativeLevel.Percent25: return "25%";
                case StenosisQuantitativeLevel.Percent50: return "50%";
                case StenosisQuantitativeLevel.Percent70: return "70%";
                default: return "未知";
            }
        }
    }

    /* =============================== Models =============================== */

    public sealed class ClinicalConclusionResult
    {
        // 1) 心肌缺血
        public IschemiaQualitativeLevel IschemiaQualitative { get; set; } = IschemiaQualitativeLevel.Unknown;
        public IschemiaQuantitativeLevel IschemiaQuantitative { get; set; } = IschemiaQuantitativeLevel.Unknown;

        public string IschemiaQualitativeText { get; set; } = "未知";
        public string IschemiaQuantitativeText { get; set; } = "未知";

        // 2) 冠脉狭窄
        public TwoState CoronaryStenosisQualitative { get; set; } = TwoState.Unknown;
        public StenosisQuantitativeLevel CoronaryStenosisQuantitative { get; set; } = StenosisQuantitativeLevel.Unknown;

        public string CoronaryStenosisQualitativeText { get; set; } = "未知";
        public string CoronaryStenosisQuantitativeText { get; set; } = "未知";

        // 3) 心肌桥
        public TwoState MyocardialBridge { get; set; } = TwoState.Unknown;
        public string MyocardialBridgeText { get; set; } = "未知";

        // 4) 冠脉微循环
        public TwoState CoronaryMicrocirculation { get; set; } = TwoState.Unknown;
        public string CoronaryMicrocirculationText { get; set; } = "未知";

        // 用药提示
        public string MedicationHint { get; set; } = string.Empty;
    }

    /* =============================== Enums =============================== */

    public enum IschemiaQualitativeLevel
    {
        Unknown = 0,
        Negative,          // 阴性
        Possible,          // 可能
        HighlySuspected,   // 高度疑似
        Positive           // 阳性
    }

    public enum IschemiaQuantitativeLevel
    {
        Unknown = 0,
        Mild,              // 轻度
        Moderate,          // 中度
        ModeratelySevere,  // 偏重
        Severe             // 严重
    }

    public enum TwoState
    {
        Unknown = 0,
        Negative,  // 阴性
        Positive   // 阳性
    }

    public enum StenosisQuantitativeLevel
    {
        Unknown = 0,
        Percent25, // 25%
        Percent50, // 50%
        Percent70  // 70%
    }
}