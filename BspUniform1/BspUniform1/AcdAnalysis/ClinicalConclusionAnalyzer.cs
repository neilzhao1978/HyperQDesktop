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
            var log = new AnalysisLog();

            var result = new ClinicalConclusionResult
            {
                // 1) 心肌缺血
                IschemiaQualitative = DetermineMyocardialIschemiaQualitative(rest, stress, log),
                IschemiaQuantitative = DetermineMyocardialIschemiaQuantitative(rest, stress, log),

                // 2) 冠脉狭窄
                CoronaryStenosisQualitative = DetermineCoronaryStenosisQualitative(rest, stress, log),
                CoronaryStenosisQuantitative = DetermineCoronaryStenosisQuantitative(rest, stress, log),

                // 3) 心肌桥
                MyocardialBridge = DetermineMyocardialBridge(rest, stress, log),

                // 4) 冠脉微循环
                CoronaryMicrocirculation = DetermineCoronaryMicrocirculation(rest, stress, log),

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

            // Attach logs
            result.LogText = log.ToText();
            result.LogLines = log.ToLines();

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

            // Build the one-line summary with '；' separators.
            var segments = new List<string>
            {
                "心肌缺血：" + ischemiaQual + "；程度：" + ischemiaQuant,
                "冠脉狭窄：" + stenosisQual + "；程度：" + stenosisQuant,
                "心肌桥：" + bridge,
                "冠脉微循环：" + micro
            };

            string summaryLine = string.Join("；", segments);
            sb.AppendLine(summaryLine);

            // Handle medication hint on a new line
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

        /* ===================== Judgment Functions with Logging ===================== */

        // 1) 心肌缺血（定性）
        private IschemiaQualitativeLevel DetermineMyocardialIschemiaQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "心肌缺血-定性";
            if (rest == null || stress == null)
            {
                log.Decision(Section, "未知", "输入为 null");
                return IschemiaQualitativeLevel.Unknown;
            }

            // Leads
            var restPos = new RestPositiveLeadReader().Read(rest);
            var stressPos = new StressPositiveLeadReader().Read(stress);
            var restSig = new RestSignificatedLeadReader().Read(rest);
            var stressSig = new StressSignificatedLeadReader().Read(stress);

            // HFMI（读取但本节不用于判定）
            var hfmi = new HfmiReader().Read(rest);

            // ECG interpretation
            EcgInterpretationResult AllEcgSummary = new EcgInterpretationReader().Read(new EcgInterpretationInput
            {
                Rest = rest.Patient,
                Stress = stress.Patient
            });

            log.Info(Section, string.Format(
                "RestPos={0}, RestSig={1}, StressPos={2}, StressSig={3}, RestST+={4}, StressPositiveLike={5}",
                restPos.Leads != null ? restPos.Leads.Count : 0,
                restSig.Leads != null ? restSig.Leads.Count : 0,
                stressPos.Leads != null ? stressPos.Leads.Count : 0,
                stressSig.Leads != null ? stressSig.Leads.Count : 0,
                AllEcgSummary != null && AllEcgSummary.IsRestSTPositive,
                AllEcgSummary != null && AllEcgSummary.IsStressPositiveLike
            ));

            bool IsPositve = (AllEcgSummary != null && (AllEcgSummary.IsRestSTPositive || AllEcgSummary.IsStressPositiveLike))
                || (restPos.Leads != null && restPos.Leads.Count > 0)
                || (stressPos.Leads != null && stressPos.Leads.Count > 0)
                || (restSig.Leads != null && restSig.Leads.Count > 1)
                || (stressSig.Leads != null && stressSig.Leads.Count > 1);

            if (!IsPositve)
            {
                log.Decision(Section, "阴性", "未满足阳性提示（无阳性导联/解释）");
                return IschemiaQualitativeLevel.Negative;
            }

            int positiveCount = 0;
            var reasons = new List<string>();
            if (AllEcgSummary != null && (AllEcgSummary.IsRestSTPositive || AllEcgSummary.IsStressPositiveLike))
            {
                positiveCount++;
                reasons.Add("解释提示（静息ST阳性/运动阳性样）");
            }
            if ((restPos.Leads != null && restPos.Leads.Count > 0) || (restSig.Leads != null && restSig.Leads.Count > 1))
            {
                positiveCount++;
                reasons.Add("静息导联阳性/显著（计 1）");
            }
            if ((stressPos.Leads != null && stressPos.Leads.Count > 0) || (stressSig.Leads != null && stressSig.Leads.Count > 1))
            {
                positiveCount++;
                reasons.Add("运动导联阳性/显著（计 1）");
            }

            log.Info(Section, "阳性来源计数=" + positiveCount + "，来源：" + string.Join("；", reasons.ToArray()));

            if (positiveCount == 1)
            {
                log.Decision(Section, "可能", "满足 1 项阳性来源");
                return IschemiaQualitativeLevel.Possible;
            }
            else if (positiveCount == 2)
            {
                log.Decision(Section, "高度疑似", "满足 2 项阳性来源");
                return IschemiaQualitativeLevel.HighlySuspected;
            }
            else if (positiveCount >= 3)
            {
                log.Decision(Section, "阳性", "满足 3 项阳性来源");
                return IschemiaQualitativeLevel.Positive;
            }

            log.Decision(Section, "未知", "规则未匹配");
            return IschemiaQualitativeLevel.Unknown;
        }

        // 1) 心肌缺血（定量）
        private IschemiaQuantitativeLevel DetermineMyocardialIschemiaQuantitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "心肌缺血-定量";
            if (rest == null || stress == null)
            {
                log.Decision(Section, "未知", "输入为 null");
                return IschemiaQuantitativeLevel.Unknown;
            }

            var restPos = new RestPositiveLeadReader().Read(rest);
            var stressPos = new StressPositiveLeadReader().Read(stress);
            var restSig = new RestSignificatedLeadReader().Read(rest);
            var stressSig = new StressSignificatedLeadReader().Read(stress);

            var hfmi = new HfmiReader().Read(rest);
            float maxHfmi = hfmi.GetMaxValue();

            int stressPosCount = (stressPos.Leads != null ? stressPos.Leads.Count : 0)
                                 + ((stressSig.Leads != null ? stressSig.Leads.Count : 0) / 2);
            int restPosCount = (restPos.Leads != null ? restPos.Leads.Count : 0)
                               + ((restSig.Leads != null ? restSig.Leads.Count : 0) / 2);

            log.Info(Section, string.Format("StressPosCount={0}, RestPosCount={1}, MaxHFMI={2:F2}",
                stressPosCount, restPosCount, maxHfmi));

            var reasons = new List<string>();
            if (stressPosCount >= 7) reasons.Add("运动阳性导联数≥7(" + stressPosCount + ")");
            if (restPosCount >= 10) reasons.Add("静息阳性导联数≥10(" + restPosCount + ")");
            if (maxHfmi >= 45.0f) reasons.Add("HFMI≥45.0(" + maxHfmi.ToString("F2") + ")");

            if (reasons.Count > 0 && (stressPosCount >= 7 || restPosCount >= 10 || maxHfmi >= 45.0f))
            {
                log.Decision(Section, "严重", string.Join("；", reasons.ToArray()));
                return IschemiaQuantitativeLevel.Severe;
            }

            reasons.Clear();
            if (stressPosCount >= 5) reasons.Add("运动阳性导联数≥5(" + stressPosCount + ")");
            if (restPosCount >= 7) reasons.Add("静息阳性导联数≥7(" + restPosCount + ")");
            if (maxHfmi >= 35.0f) reasons.Add("HFMI≥35.0(" + maxHfmi.ToString("F2") + ")");
            if (reasons.Count > 0 && (stressPosCount >= 5 || restPosCount >= 7 || maxHfmi >= 35.0f))
            {
                log.Decision(Section, "偏重", string.Join("；", reasons.ToArray()));
                return IschemiaQuantitativeLevel.ModeratelySevere;
            }

            reasons.Clear();
            if (stressPosCount >= 3) reasons.Add("运动阳性导联数≥3(" + stressPosCount + ")");
            if (restPosCount >= 4) reasons.Add("静息阳性导联数≥4(" + restPosCount + ")");
            if (maxHfmi >= 25.0f) reasons.Add("HFMI≥25.0(" + maxHfmi.ToString("F2") + ")");
            if (reasons.Count > 0 && (stressPosCount >= 3 || restPosCount >= 4 || maxHfmi >= 25.0f))
            {
                log.Decision(Section, "中度", string.Join("；", reasons.ToArray()));
                return IschemiaQuantitativeLevel.Moderate;
            }

            reasons.Clear();
            if (stressPosCount >= 1) reasons.Add("运动阳性导联数≥1(" + stressPosCount + ")");
            if (restPosCount >= 3) reasons.Add("静息阳性导联数≥3(" + restPosCount + ")");
            if (maxHfmi >= 15.0f) reasons.Add("HFMI≥15.0(" + maxHfmi.ToString("F2") + ")");
            if (reasons.Count > 0 && (stressPosCount >= 1 || restPosCount >= 3 || maxHfmi >= 15.0f))
            {
                log.Decision(Section, "轻度", string.Join("；", reasons.ToArray()));
                return IschemiaQuantitativeLevel.Mild;
            }

            log.Decision(Section, "未知", "不满足任何阈值");
            return IschemiaQuantitativeLevel.Unknown;
        }

        // 2) 冠脉狭窄（定性）
        private TwoState DetermineCoronaryStenosisQualitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "冠脉狭窄-定性";
            if (stress == null)
            {
                log.Decision(Section, "未知", "Stress 输入为 null");
                return TwoState.Unknown;
            }

            var stressCurveReader = new StressCurveShapeReader();
            var stressCurves = stressCurveReader.Read(stress);

            bool hasSharpDecline = StressCurveShapeReader.HasAnyNarrowTargetWave(stressCurves);
            log.Info(Section, "HasNarrowTargetWave=" + hasSharpDecline);

            var decision = hasSharpDecline ? TwoState.Positive : TwoState.Negative;
            log.Decision(Section, hasSharpDecline ? "阳性" : "阴性",
                hasSharpDecline ? "存在狭窄型目标波形" : "未见狭窄型目标波形");
            return decision;
        }

        // 2) 冠脉狭窄（定量）
        private StenosisQuantitativeLevel DetermineCoronaryStenosisQuantitative(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "冠脉狭窄-定量";
            if (stress == null)
            {
                log.Decision(Section, "未知", "Stress 输入为 null");
                return StenosisQuantitativeLevel.Unknown;
            }

            var relReader = new BspUniform1.AcdAnalysis.StressRelativeDepressionReader();
            var absReader = new BspUniform1.AcdAnalysis.StressAbsoluteDepressionReader();
            LeadFloatResult relative = relReader.Read(stress);
            LeadFloatResult absolute = absReader.Read(stress);

            float maxRel = StressDepressionUtils.GetMaxRelativeDepression(relative);
            float maxAbs = StressDepressionUtils.GetMaxAbsoluteDepression(absolute);

            log.Info(Section, string.Format("MaxRelative={0:F2}, MaxAbsolute={1:F2}", maxRel, maxAbs));

            if (maxRel >= 65f || maxAbs >= 3.0f)
            {
                var why = new List<string>();
                if (maxRel >= 65f) why.Add("相对下降≥65");
                if (maxAbs >= 3.0f) why.Add("绝对下降≥3.0");
                log.Decision(Section, "70%", string.Join("；", why.ToArray()));
                return StenosisQuantitativeLevel.Percent70;
            }
            else if (maxRel >= 50f || maxAbs >= 2.0f)
            {
                var why = new List<string>();
                if (maxRel >= 50f) why.Add("相对下降≥50");
                if (maxAbs >= 2.0f) why.Add("绝对下降≥2.0");
                log.Decision(Section, "50%", string.Join("；", why.ToArray()));
                return StenosisQuantitativeLevel.Percent50;
            }
            else if (maxRel >= 35f || maxAbs >= 1.0f)
            {
                var why = new List<string>();
                if (maxRel >= 35f) why.Add("相对下降≥35");
                if (maxAbs >= 1.0f) why.Add("绝对下降≥1.0");
                log.Decision(Section, "25%", string.Join("；", why.ToArray()));
                return StenosisQuantitativeLevel.Percent25;
            }

            log.Decision(Section, "未知", "相对/绝对下降未达阈值");
            return StenosisQuantitativeLevel.Unknown;
        }

        // 3) 心肌桥
        private TwoState DetermineMyocardialBridge(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "心肌桥";
            if (stress == null)
            {
                log.Decision(Section, "未知", "Stress 输入为 null");
                return TwoState.Unknown;
            }

            var stressCurveReader = new StressCurveShapeReader();
            var stressCurves = stressCurveReader.Read(stress);

            bool hasSlowDecline = StressCurveShapeReader.HasAnyMyocardialBridgeTargetWave(stressCurves);
            log.Info(Section, "HasBridgeTargetWave=" + hasSlowDecline);

            var decision = hasSlowDecline ? TwoState.Positive : TwoState.Negative;
            log.Decision(Section, hasSlowDecline ? "阳性" : "阴性",
                hasSlowDecline ? "存在心肌桥型缓慢下降波形" : "未见心肌桥型缓慢下降波形");
            return decision;
        }

        // 4) 冠脉微循环
        private TwoState DetermineCoronaryMicrocirculation(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress,
            AnalysisLog log)
        {
            const string Section = "冠脉微循环";
            if (rest == null || stress == null)
            {
                log.Decision(Section, "未知", "Rest 或 Stress 输入为 null");
                return TwoState.Unknown;
            }

            var stressCurves = new StressCurveShapeReader().Read(stress);
            var stressPositive = new StressPositiveLeadReader().Read(stress);
            var restLevel1 = new RestPositiveLeadReader().Read(rest);

            IEnumerable<string> stressPositiveLeads = stressPositive != null ? stressPositive.Leads : new List<string>();
            IEnumerable<string> restLevel1Leads = restLevel1 != null ? restLevel1.Leads : new List<string>();

            bool hasOverlap = LeadOverlapUtils.HasOverlapStressPositiveOtherAndRestLevel1(
                stressCurves,
                stressPositiveLeads,
                restLevel1Leads
            );

            log.Info(Section, "Overlap(Stress+且Other ↔ Rest一级关注)=" + hasOverlap);
            var decision = hasOverlap ? TwoState.Positive : TwoState.Negative;
            log.Decision(Section, hasOverlap ? "阳性" : "阴性",
                hasOverlap ? "存在交集：提示微循环异常可能" : "未见交集：不支持微循环异常");

            return decision;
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

    /* =============================== Logging Helpers =============================== */

    public sealed class AnalysisLog
    {
        private readonly List<string> _lines = new List<string>();

        public void Info(string section, string message)
        {
            _lines.Add("[" + (section ?? "General") + "] " + message);
        }

        public void Decision(string section, string decision, string reason)
        {
            var sec = section ?? "General";
            var dec = decision ?? "未知";
            var rea = string.IsNullOrWhiteSpace(reason) ? "无" : reason.Trim();
            _lines.Add("[" + sec + "] 决策 => " + dec + "（依据：" + rea + "）");
        }

        public string ToText()
        {
            return string.Join(Environment.NewLine, _lines.ToArray());
        }

        public List<string> ToLines()
        {
            return new List<string>(_lines);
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

        // 日志输出
        public string LogText { get; set; } = string.Empty;
        public List<string> LogLines { get; set; } = new List<string>();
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