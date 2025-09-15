using System;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// Produces final clinical conclusions from Rest / Stress results.
    /// Judgment logic is intentionally left unimplemented (TODO).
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

        /* ===================== Placeholder Judgment Functions ===================== */
        // These functions are intentionally left without logic (TODO) and return default/Unknown.

        // 1) 心肌缺血
        private IschemiaQualitativeLevel DetermineMyocardialIschemiaQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {

            EcgInterpretationResult AllEcgSummary = EcgResultReader.Read(rest.Patient, stress.Patient);


            var restResultPositive = PositiveLeadReader.GetRestPositiveLeads(rest);
            var stressResultPostive = PositiveLeadReader.GetStressPositiveLeads(stress);

            var restResultSignificated = SignificatedLeadReader.GetRestSignificatedLeads(rest);
            var stressResultSignificated = SignificatedLeadReader.GetStressSignificatedLeads(stress);

            bool IsPositve = AllEcgSummary.IsRestSTPositive
                || AllEcgSummary.IsStressPositiveLike
                || restResultPositive.Leads.Count > 0 || stressResultPostive.Leads.Count > 0
                || restResultSignificated.Leads.Count > 1 || stressResultSignificated.Leads.Count > 1;

            if (!IsPositve)
            {
                return IschemiaQualitativeLevel.Negative;
            }
            int positiveCount = 0;
            if (AllEcgSummary.IsRestSTPositive || AllEcgSummary.IsStressPositiveLike)
            {
                positiveCount++;
            }

            if (restResultPositive.Leads.Count > 0 || restResultSignificated.Leads.Count > 1)
            {
                positiveCount++;
            }

            if (stressResultPostive.Leads.Count > 0 || stressResultSignificated.Leads.Count > 1)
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
            // TODO: implement judgment logic for 轻度 / 中度 / 偏重 / 严重
            return IschemiaQuantitativeLevel.Unknown;
        }

        // 2) 冠脉狭窄
        private TwoState DetermineCoronaryStenosisQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // TODO: implement judgment logic for 阴性 / 阳性
            return TwoState.Unknown;
        }

        private StenosisQuantitativeLevel DetermineCoronaryStenosisQuantitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // TODO: implement judgment logic for 25% / 50% / 70%
            return StenosisQuantitativeLevel.Unknown;
        }

        // 3) 心肌桥
        private TwoState DetermineMyocardialBridge(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // TODO: implement judgment logic for 阴性 / 阳性
            return TwoState.Unknown;
        }

        // 4) 冠脉微循环
        private TwoState DetermineCoronaryMicrocirculation(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            // TODO: implement judgment logic for 阴性 / 阳性
            return TwoState.Unknown;
        }

        // 用药提示
        private string BuildMedicationHint(RestPatientData restPatient, StressPatientData stressPatient)
        {
            // TODO: build hint text based on medication usage (e.g., β受体阻滞剂可能影响心率与负荷反应)
            return string.Empty;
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