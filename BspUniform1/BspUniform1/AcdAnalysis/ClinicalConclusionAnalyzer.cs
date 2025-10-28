using BspUniform1.AcdAnalysis.Reader;
using Spire.Xls.Core.Converter.Exporting.UOF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static BspUniform1.AcdAnalysis.StressExcelReportImporter;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// Produces final clinical conclusions from Rest / Stress results.
    /// </summary>
    public sealed class ClinicalConclusionAnalyzer
    {
        public bool HasSharpCline { get; set; } = false;

        public ClinicalConclusionResult Result
        {
            get { return result; }
            set { result = value; }
        }

        private ClinicalConclusionResult result = null;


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

            // NEW: compute and attach metrics snapshot
            result.Metrics = ComputeExamMetrics(rest, stress);

            // Attach logs
            result.LogText = log.ToText();
            result.LogLines = log.ToLines();

            this.Result = result;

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
                "纵深型心肌桥：" + bridge,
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
        public string BuildFullTextConclusion(ClinicalConclusionResult result)
        {
            var sb = new StringBuilder();

            // Part 1: Basic examining data
            sb.AppendLine("基本检查数据：");
            sb.AppendLine(BuildBasicExamText(result?.Metrics));
            sb.AppendLine();

            // Part 2: Result
            sb.AppendLine("综合检查结论：");

            // Replace this line:
            // sb.AppendLine(BuildResultsSectionText(result));
            foreach (var line in BuildResultsSectionText(result))
                sb.AppendLine(line);
            sb.AppendLine();

            // Part 3: 后续检查/管理建议
            sb.AppendLine("后续检查建议：");
            foreach (var line in BuildRecommendations(result))
                sb.AppendLine(line);

            return sb.ToString().TrimEnd();
        }

        // Convenience wrapper
        public string AnalyzeAndBuildFullTextConclusion(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            this.Result = Analyze(rest, stress);
            return BuildFullTextConclusion(result);
        }

        /* ===================== Judgment Functions with Logging ===================== */
        private PatientSex ParseSexFromGenderString(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender)) return PatientSex.Unknown;
            gender = gender.Trim();
            if (gender == "男") return PatientSex.Male;
            if (gender == "女") return PatientSex.Female;
            return PatientSex.Unknown;
        }

        // 根据性别与电压值决定是否显示“运动最大电压”
        private bool ShouldShowStressMaxVoltage(PatientSex sex, float value)
        {
            if (value <= 0f) return false;

            switch (sex)
            {
                case PatientSex.Male:
                    // 男性 [8,10] 不显示
                    return !(value >= 8f && value <= 10f);
                case PatientSex.Female:
                    // 女性 [6,8] 不显示
                    return !(value >= 6f && value <= 8f);
                default:
                    // 性别未知：显示
                    return true;
            }
        }

        private (float lower, float upper)? GetStressMaxVoltageNormalRange(PatientSex sex)
        {
            switch (sex)
            {
                case PatientSex.Male: return (8f, 10f);
                case PatientSex.Female: return (6f, 8f);
                default: return null; // 性别未知无法判定
            }
        }

        private string BuildStressMaxVoltageExplanation(PatientSex sex, float value)
        {
            var range = GetStressMaxVoltageNormalRange(sex);
            if (range == null) return null; // 无法给出区间参考则不解释

            var (lower, upper) = range.Value;

            if (value > upper)
            {
                return "运动最大电压与心肺功能正相关，本次数值高于常态范围，提示偏高。";
            }
            else if (value < lower)
            {
                float diff = lower - value;
                if (diff < 2f)
                    return "运动最大电压与心肺功能正相关，本次数值低于常态范围，程度为中等。";
                else
                    return "运动最大电压与心肺功能正相关，本次数值低于常态范围，提示偏低。";
                // 如需区分 ≥4 可改为：
                // else if (diff < 4f) return "……提示偏低。";
                // else return "……提示明显偏低。";
            }

            // 落在常态范围内通常不会显示该指标，因此不返回解释
            return null;
        }

        private string BuildBasicExamText(ExamMetrics m)
        {
            var sb = new StringBuilder();

            if (m == null)
            {
                sb.AppendLine("• 数据：缺失");
                return sb.ToString().TrimEnd();
            }
            // 0) EcgReport

            sb.AppendLine("• 常规静息心电报告： " + m.EcgResultSummary);

            // 1) 基本计数（始终显示）
            sb.AppendLine("• 运动阳性导联（折算）： " + m.StressPositiveLeadCount);
            sb.AppendLine("• 静息阳性导联（折算）： " + m.RestPositiveLeadCount);

            // 2) 运动最大电压（>0 且不落入性别屏蔽区间时显示）
            bool showStressMaxVoltage = ShouldShowStressMaxVoltage(m.Sex, m.StressMaxVoltage);
            if (showStressMaxVoltage)
                sb.AppendLine("• 运动最大电压： " + m.StressMaxVoltage.ToString("F2"));

            // 3) HFMI（<3 不显示）
            bool showHfmi = m.MaxHFMI >= 3.0f;
            if (showHfmi)
                sb.AppendLine("• 最大 HFMI： " + m.MaxHFMI.ToString("F2"));

            // 4) Depression（保持一直显示，若需阈值隐藏可自行添加）
            sb.AppendLine("• 最大相对下降（%）： " + m.MaxRelativeDepression.ToString("F2"));
            sb.AppendLine("• 最大绝对下降（uV）： " + m.MaxAbsoluteDepression.ToString("F2"));

            // 5) 波形与微循环：当两类阳性导联均为 0 时不显示；即使>0也仅在为“是”时显示
            bool showWaveGroup = (m.StressPositiveLeadCount > 0 || m.RestPositiveLeadCount > 0);

            bool showSharpDecline = showWaveGroup && m.HasSharpDecline;
            if (showSharpDecline)
                sb.AppendLine("• 狭窄型目标波形（陡降）： 是");

            bool showBridge = showWaveGroup && m.HasMyocardialBridgeWave;
            if (showBridge)
                sb.AppendLine("• 心肌桥型波形（缓降）： 是");

            bool showMicroOverlap = showWaveGroup && m.HasMicrocirculationOverlap;
            if (showMicroOverlap)
                sb.AppendLine("• 微循环重叠提示： 是");

            // ===== 数据解释（仅对已显示的数据进行解释）=====
            var explains = new List<string>();

            // a) 运动最大电压：基于性别的区间分类，不显示区间本身
            if (showStressMaxVoltage)
            {
                var vExplain = BuildStressMaxVoltageExplanation(m.Sex, m.StressMaxVoltage);
                if (!string.IsNullOrWhiteSpace(vExplain))
                    explains.Add(vExplain);
            }

            // b) 静息阳性导联 / HFMI 与活力的关系（根据显示情况拼接）
            bool showRestLeads = true; // 静息阳性导联行始终显示
            if (showRestLeads && showHfmi)
            {
                explains.Add("静息阳性导联数与 HFMI 与心肌细胞活力相关：HFMI 越低活力越强；静息阳性导联数越少活力越强。");
            }
            else if (showRestLeads && !showHfmi)
            {
                explains.Add("静息阳性导联数与心肌细胞活力相关：阳性数越少活力越强。");
            }
            else if (!showRestLeads && showHfmi)
            {
                explains.Add("HFMI 与心肌细胞活力相关：HFMI 越低活力越强。");
            }

            // c) 狭窄型目标波形（陡降）与血管响应能力
            if (showSharpDecline)
            {
                explains.Add("存在狭窄型陡降波形提示血管响应能力可能较弱。");
            }

            if (explains.Count > 0)
            {
                sb.AppendLine(); // 与上文数据留空行
                sb.AppendLine("• 数据解释：");
                foreach (var line in explains)
                    sb.AppendLine("  - " + line);
            }

            return sb.ToString().TrimEnd();
        }
        private List<string> BuildResultsSectionText(ClinicalConclusionResult result)
        {
            var lines = new List<string>();
            if (result == null)
            {
                lines.Add("• 结果：数据不足，结论暂不明确。");
                return lines;
            }

            // 心肌缺血（定性 + 定量）// 对于定量，若未知也给出审慎表述，避免生硬缺失
            lines.Add("• 心肌缺血：" + DescribeIschemiaQualitative(result.IschemiaQualitative) + "  - " + DescribeIschemiaQuantitative(result.IschemiaQuantitative));

            // 冠脉狭窄（定性 + 定量）
            lines.Add("• 冠脉狭窄：" + DescribeStenosisQualitative(result.CoronaryStenosisQualitative) + "  - " + DescribeStenosisQuantitative(result.CoronaryStenosisQuantitative));

            // 心肌桥
            lines.Add("• 纵深型心肌桥：" + DescribeMyocardialBridge(result.MyocardialBridge));

            // 冠脉微循环
            lines.Add("• 冠脉微循环：" + DescribeMicrocirculation(result.CoronaryMicrocirculation));

            return lines;
        }

        private string DescribeIschemiaQualitative(IschemiaQualitativeLevel v)
        {
            switch (v)
            {
                case IschemiaQualitativeLevel.Negative:
                    return "目前未见明确心肌缺血证据。";
                case IschemiaQualitativeLevel.Possible:
                    return "存在心肌缺血的可能性。";
                case IschemiaQualitativeLevel.HighlySuspected:
                    return "心肌缺血的可能性较高（高度疑似）。";
                case IschemiaQualitativeLevel.Positive:
                    return "心肌缺血的证据较为充分，提示存在的可能性较大。";
                default:
                    return "心肌缺血情况暂不明确。";
            }
        }

        private string DescribeIschemiaQuantitative(IschemiaQuantitativeLevel v)
        {
            switch (v)
            {
                case IschemiaQuantitativeLevel.Mild:
                    return "缺血程度评估倾向于轻度。";
                case IschemiaQuantitativeLevel.Moderate:
                    return "缺血程度评估倾向于中度。";
                case IschemiaQuantitativeLevel.ModeratelySevere:
                    return "缺血程度评估提示偏重倾向。";
                case IschemiaQuantitativeLevel.Severe:
                    return "缺血程度评估提示严重倾向。";
                default:
                    return "缺血程度尚难以判断。";
            }
        }

        private string DescribeStenosisQualitative(TwoState v)
        {
            switch (v)
            {
                case TwoState.Positive:
                    return "存在冠状动脉狭窄的可能性。";
                case TwoState.Negative:
                    return "目前未见明确冠状动脉狭窄证据。";
                default:
                    return "冠状动脉狭窄情况暂不明确。";
            }
        }

        private string DescribeStenosisQuantitative(StenosisQuantitativeLevel v)
        {
            switch (v)
            {
                case StenosisQuantitativeLevel.Percent75:
                    return "狭窄程度的定量估计倾向于≥70%的可能性。";
                case StenosisQuantitativeLevel.Percent50:
                    return "狭窄程度的定量估计倾向于≥50%的可能性。";
                case StenosisQuantitativeLevel.Percent25:
                    return "狭窄程度的定量估计倾向于≥25%的可能性。";
                default:
                    return "狭窄程度的定量估计暂不明确。";
            }
        }

        private string DescribeMyocardialBridge(TwoState v)
        {
            switch (v)
            {
                case TwoState.Positive:
                    return "存在纵深型心肌桥的可能性。";
                case TwoState.Negative:
                    return "目前未见明确纵深型心肌桥证据。";
                default:
                    return "纵深型心肌桥情况暂不明确。";
            }
        }

        private string DescribeMicrocirculation(TwoState v)
        {
            switch (v)
            {
                case TwoState.Positive:
                    return "存在冠脉微循环异常的可能性。";
                case TwoState.Negative:
                    return "目前未见明确冠脉微循环异常证据。";
                default:
                    return "冠脉微循环情况暂不明确。";
            }
        }

        private List<string> BuildRecommendations(ClinicalConclusionResult result)
        {
            var recs = new List<string>();
            if (result == null)
            {
                recs.Add("数据不足，建议结合临床完善检查。");
                return recs;
            }

            // 1) 心肌缺血（定性 + 定量）
            if (result.IschemiaQualitative == IschemiaQualitativeLevel.Positive
                || result.IschemiaQualitative == IschemiaQualitativeLevel.HighlySuspected)
            {
                if (result.IschemiaQuantitative == IschemiaQuantitativeLevel.Severe
                    || result.IschemiaQuantitative == IschemiaQuantitativeLevel.ModeratelySevere)
                {
                    recs.Add("• 建议尽快行冠状动脉影像学评估：优先 CCTA，必要时冠脉造影。");
                }
                else
                {
                    recs.Add("• 建议进一步功能学评估（运动负荷影像学、心肌灌注、CFR/FFR-CT）。");
                }
            }
            else if (result.IschemiaQualitative == IschemiaQualitativeLevel.Possible)
            {
                recs.Add("• 提示可能缺血，建议复查或行负荷影像学以明确。");
            }
            else if (result.IschemiaQualitative == IschemiaQualitativeLevel.Negative)
            {
                recs.Add("• 缺血证据不足，建议常规随访及心血管危险因素管理。");
            }

            // 2) 冠脉狭窄（定量）
            if (result.CoronaryStenosisQuantitative == StenosisQuantitativeLevel.Percent75)
            {
                recs.Add("• 狭窄程度约≥70%，建议行 CCTA 或 FFR-CT/功能学检查评估血流动力学意义。");
            }
            else if (result.CoronaryStenosisQuantitative == StenosisQuantitativeLevel.Percent50)
            {
                recs.Add("• 狭窄程度约≥50%，建议行 CCTA 或 FFR-CT/功能学检查评估血流动力学意义。");
            }
            else if (result.CoronaryStenosisQuantitative == StenosisQuantitativeLevel.Percent25)
            {
                recs.Add("• 轻中度狭窄，建议强化生活方式与危险因素控制，必要时随访复评。");
            }

            // 3) 心肌桥
            if (result.MyocardialBridge == TwoState.Positive)
            {
                recs.Add("• 提示纵深型心肌桥：症状明显者考虑影像学进一步评估。");
            }

            // 4) 微循环
            if (result.CoronaryMicrocirculation == TwoState.Positive)
            {
                recs.Add("• 提示微循环异常可能：可考虑 PET/CMR 评估冠脉流量与 CFR，或侵入性 CFR/IMR 测定。");
            }

            // 用药提示（已有）
            if (!string.IsNullOrWhiteSpace(result.MedicationHint))
            {
                var hint = result.MedicationHint.Trim();
                if (!hint.StartsWith("用药提示", StringComparison.Ordinal))
                    hint = "用药提示：" + hint;
                recs.Add(hint);
            }

            // 总提示（通用）
            recs.Add("注意：以上建议仅供临床参考，请结合症状、体征和既往史由心内科医师综合判断。");

            // Return as a list of strings, not a single string
            return recs;
        }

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
                "静息阳性数={0}, 静息临界数={1}, 运动阳性数={2}, 运动临界数={3}, 静息ST段改变={4}, 运动ST阳性={5}",
                restPos.Leads != null ? restPos.Leads.Count : 0,
                restSig.Leads != null ? restSig.Leads.Count : 0,
                stressPos.Leads != null ? stressPos.Leads.Count : 0,
                stressSig.Leads != null ? stressSig.Leads.Count : 0,
                AllEcgSummary != null && AllEcgSummary.IsRestSTPositive ? "真": "假",
                AllEcgSummary != null && AllEcgSummary.IsStressPositiveLike ? "真" : "假"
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

        private ExamMetrics ComputeExamMetrics(
            RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var m = new ExamMetrics();

            try
            {

                // 1) HFMI（来自 REST）
                if (rest != null)
                {
                    m.EcgResultSummary = rest.Patient != null ? rest.Patient.ECGAnalysisResult : null;
                    var hfmi = new HfmiReader().Read(rest);
                    m.MaxHFMI = hfmi?.GetMaxValue() ?? 0f;
                }

                // 2) 运动侧数据（来自 STRESS）
                if (stress != null)
                {
                    // 最大相对/绝对下降
                    var relReader = new BspUniform1.AcdAnalysis.StressRelativeDepressionReader();
                    var absReader = new BspUniform1.AcdAnalysis.StressAbsoluteDepressionReader();
                    var relative = relReader.Read(stress);
                    var absolute = absReader.Read(stress);

                    m.MaxRelativeDepression = StressDepressionUtils.GetMaxRelativeDepression(relative);
                    m.MaxAbsoluteDepression = StressDepressionUtils.GetMaxAbsoluteDepression(absolute);

                    // 运动最大电压
                    try
                    {
                        if (stress.Patient != null)
                        {
                            m.StressMaxVoltage = Convert.ToSingle(stress.Patient.MaxVoltage);
                        }
                    }
                    catch { /* 忽略单项异常 */ }

                    // 波形与微循环
                    var stressCurveReader = new StressCurveShapeReader();
                    var stressCurves = stressCurveReader.Read(stress);
                    m.HasMyocardialBridgeWave = StressCurveShapeReader.HasAnyMyocardialBridgeTargetWave(stressCurves);

                    var stressPositive = new StressPositiveLeadReader().Read(stress);
                    var restLevel1 = rest != null ? new RestPositiveLeadReader().Read(rest) : null;

                    IEnumerable<string> stressPositiveLeads = stressPositive?.Leads ?? new List<string>();
                    IEnumerable<string> restLevel1Leads = restLevel1?.Leads ?? new List<string>();

                    m.HasMicrocirculationOverlap = LeadOverlapUtils.HasOverlapStressPositiveOtherAndRestLevel1(
                        stressCurves,
                        stressPositiveLeads,
                        restLevel1Leads
                    );
                }

                // 3) 阳性导联计数（折算）
                if (rest != null || stress != null)
                {
                    var restPos = rest != null ? new RestPositiveLeadReader().Read(rest) : null;
                    var stressPos = stress != null ? new StressPositiveLeadReader().Read(stress) : null;
                    var restSig = rest != null ? new RestSignificatedLeadReader().Read(rest) : null;
                    var stressSig = stress != null ? new StressSignificatedLeadReader().Read(stress) : null;

                    int stressPosCount = (stressPos?.Leads?.Count ?? 0) + ((stressSig?.Leads?.Count ?? 0) / 2);
                    int restPosCount = (restPos?.Leads?.Count ?? 0) + ((restSig?.Leads?.Count ?? 0) / 2);

                    m.StressPositiveLeadCount = stressPosCount;
                    m.RestPositiveLeadCount = restPosCount;
                }

                // 4) 性别：优先用 STRESS 的 Gender，否则回退 REST 的 Gender
                string genderStr = null;
                if (stress?.Patient != null)
                    genderStr = stress.Patient.Gender as string ?? stress.Patient.Gender?.ToString();
                if (string.IsNullOrWhiteSpace(genderStr) && rest?.Patient != null)
                    genderStr = rest.Patient.Gender as string ?? rest.Patient.Gender?.ToString();

                m.Sex = ParseSexFromGenderString(genderStr);

                // 5) 将 Analyzer 的开关同步到指标
                m.HasSharpDecline = this.HasSharpCline;
            }
            catch
            {
                // fail-safe：保持默认值
            }

            return m;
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

            log.Info(Section, string.Format("运动阳性数（折算临界）={0}, 静息阳性数（折算临界）={1}, 最大HFMI={2:F2}",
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

            bool hasSharpDecline = this.HasSharpCline;
            log.Info(Section, "存在狭窄型目标波形=" + (hasSharpDecline ? "真" : "假"));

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

            log.Info(Section, string.Format("最大相对下降={0:F2}, 最大绝对下降={1:F2}", maxRel, maxAbs));

            if (maxRel >= 65f || maxAbs >= 3.0f)
            {
                var why = new List<string>();
                if (maxRel >= 65f) why.Add("相对下降≥65");
                if (maxAbs >= 3.0f) why.Add("绝对下降≥3.0");
                log.Decision(Section, "70%", string.Join("；", why.ToArray()));
                return StenosisQuantitativeLevel.Percent75;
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
            const string Section = "纵深型心肌桥";
            if (stress == null)
            {
                log.Decision(Section, "未知", "Stress 输入为 null");
                return TwoState.Unknown;
            }

            var stressCurveReader = new StressCurveShapeReader();
            var stressCurves = stressCurveReader.Read(stress);

            bool hasSlowDecline = StressCurveShapeReader.HasAnyMyocardialBridgeTargetWave(stressCurves);
            log.Info(Section, "存在纵深型心肌桥型缓慢下降波形=" + hasSlowDecline);

            var decision = hasSlowDecline ? TwoState.Positive : TwoState.Negative;
            log.Decision(Section, hasSlowDecline ? "阳性" : "阴性",
                hasSlowDecline ? "存在纵深型心肌桥型缓慢下降波形" : "未见纵深型心肌桥型缓慢下降波形");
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

            log.Info(Section, "重叠导联(Stress+且Other ↔ Rest一级关注)=" + (hasOverlap ? "存在交集" : "未见交集"));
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
                case StenosisQuantitativeLevel.Percent75: return "70%";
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
            return Environment.NewLine + Environment.NewLine + "机器诊断依据：" + Environment.NewLine  + string.Join(Environment.NewLine, _lines.ToArray());
        }

        public List<string> ToLines()
        {
            return new List<string>(_lines);
        }
    }

    public enum PatientSex
    {
        Unknown = 0,
        Male,
        Female
    }


    /* =============================== Models =============================== */
    public sealed class ExamMetrics
    {
        public string EcgResultSummary { get; set; } = string.Empty; 
        public int StressPositiveLeadCount { get; set; }     // 运动阳性导联(折算)
        public int RestPositiveLeadCount { get; set; }       // 静息阳性导联(折算)
        public float MaxHFMI { get; set; }                   // 最大 HFMI
        public float MaxRelativeDepression { get; set; }     // 最大相对下降(%)
        public float MaxAbsoluteDepression { get; set; }     // 最大绝对下降(mm)
        public bool HasSharpDecline { get; set; }            // 狭窄型目标波形（与你的 HasSharpCline 一致）
        public bool HasMyocardialBridgeWave { get; set; }    // 心肌桥型缓慢下降波形
        public bool HasMicrocirculationOverlap { get; set; } // 微循环重叠提示
        public float RestMaxVoltage { get; set; }            // 静息最大电压（rest.Patient.PeakVoltageMax）
        public float StressMaxVoltage { get; set; }          // 运动最大电压（stress.Patient.MaxVoltage）
        public PatientSex Sex { get; set; } = PatientSex.Unknown;
    }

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

        // 基本检查数据（指标快照）
        public ExamMetrics Metrics { get; set; } = new ExamMetrics();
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
        Percent75  // 70%
    }
}