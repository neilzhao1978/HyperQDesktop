using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// Builds a medication hint string from MedName fields in rest/stress data.
    /// </summary>
    public sealed class HintBuilder
    {
        /// <summary>
        /// Reads rest/stress MedName and returns a human-readable hint describing
        /// possible medication effects on exercise ECG/hemodynamics.
        /// Returns empty string if nothing recognized.
        /// </summary>
        public string BuildHint(RestExcelReportImporter.RestImportResult rest,
            StressExcelReportImporter.StressImportResult stress)
        {
            var restPatient = rest != null ? rest.Patient : null;
            var stressPatient = stress != null ? stress.Patient : null;
            var restMed = restPatient?.MedName?.Trim();
            var stressMed = stressPatient?.MedName?.Trim();
            return BuildMedicationHint(restMed, stressMed) + 
                   BuildHeartRateHint(restPatient, stressPatient) +
                   BuildNoiseHint(stress);
        }

        public string BuildHeartRateHint(RestPatientData restPatient, StressPatientData stressPatient)
        {
            if (restPatient == null || stressPatient == null)
                return string.Empty;
            var restHR = restPatient.RestingHeartRate;
            var maxHR = stressPatient.MaxHeartRate;
            var targetHR = stressPatient.TargetHeartRate;

            if (maxHR < targetHR)
            {
                var sb = new StringBuilder();
                sb.Append("心率提示：");
                sb.Append("运动负荷检测未达到目标心率（最大心率80%以上），检测结果可能会加重。\n");
                return sb.ToString().TrimEnd();
            }
            else {
                return string.Empty;
            }
        }

        public string BuildMedicationHint(string restMedName, string stressMedName)
        {
            if (string.IsNullOrWhiteSpace(restMedName) && string.IsNullOrWhiteSpace(stressMedName))
                return string.Empty;
            var merged = string.Join("；", new[] { restMedName, stressMedName }.Where(s => !string.IsNullOrWhiteSpace(s)));

            if (string.IsNullOrEmpty(merged))
            {
                var sb = new StringBuilder();
                sb.Append("用药：\n");
                sb.Append(merged).Append('\n');
                sb.Append("•如服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。\n");
                return sb.ToString().TrimEnd();
            }
            else
            {
                return "";
            }
        }


        public string BuildNoiseHint(StressExcelReportImporter.StressImportResult stress)
        {
            if (HasNonEmptyLeadValues(stress.DataItems))
            {
                var sb = new StringBuilder();
                sb.Append("噪声提示：\n");
                sb.Append("存在噪声导联，检测结果可能会加重。\n");
                return sb.ToString().TrimEnd();
            }
            else
            {
                return string.Empty;
            }
        }

        private bool HasNonEmptyLeadValues(List<DataItem> dataItems)
        {
            if (dataItems == null || dataItems.Count == 0)
                return false;

            // Find item with Name == "噪声导联"
            var item = dataItems.FirstOrDefault(d => d.Name == "噪声导联");

            if (item == null)
                return false;

            // Check if any of the lead values are not empty
            return new[]
            {
                item.IValue, item.IiValue, item.IiiValue,
                item.AvrValue, item.AvlValue, item.AvfValue,
                item.V1Value, item.V2Value, item.V3Value,
                item.V4Value, item.V5Value, item.V6Value
            }.Any(v => !string.IsNullOrEmpty(v));
        }

        /// <summary>
        /// Overload that takes raw MedName strings (useful for unit tests).
        /// </summary>
        public string BuildMedicationHintBack(string restMedName, string stressMedName)
        {
            // Merge both sources
            var merged = string.Join("；", new[] { restMedName, stressMedName }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (string.IsNullOrWhiteSpace(merged))
                return string.Empty;

            // Normalize
            var text = merged.Replace("\r", " ").Replace("\n", " ");
            var textLower = text.ToLowerInvariant();

            // Tokenize
            var tokens = SplitTokens(text);

            // Evaluate rules
            var hits = new List<RuleHit>();
            foreach (var r in MedicationRules)
            {
                var matchedTerms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Direct keyword contains
                foreach (var kw in r.Keywords)
                {
                    if (string.IsNullOrWhiteSpace(kw)) continue;
                    if (textLower.Contains(kw.ToLowerInvariant()))
                        matchedTerms.Add(kw);
                }

                // Heuristic suffix matches on tokens (e.g., “洛尔”, “普利”, “沙坦”, “地平”)
                if (r.SuffixMatchers != null && r.SuffixMatchers.Length > 0)
                {
                    foreach (var suffix in r.SuffixMatchers)
                    {
                        foreach (var tk in tokens)
                        {
                            if (tk.Length >= suffix.Length && tk.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                                matchedTerms.Add(tk);
                        }
                    }
                }

                // Optional custom predicate
                if (r.ExtraMatch != null && r.ExtraMatch(text, textLower, tokens))
                {
                    if (matchedTerms.Count == 0) matchedTerms.Add(r.ClassName);
                }

                if (matchedTerms.Count > 0)
                {
                    hits.Add(new RuleHit
                    {
                        Order = r.Order,
                        ClassName = r.ClassName,
                        Examples = matchedTerms.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToList(),
                        Effect = r.Effect
                    });
                }
            }

            if (hits.Count == 0)
                return string.Empty;

            // Render output
            var sb = new StringBuilder();
            sb.Append("用药提示：以下药物可能影响运动心电图判读或运动反应（根据病历 MedName 自动识别）\n");
            foreach (var h in hits.OrderBy(h => h.Order).ThenBy(h => h.ClassName, StringComparer.Ordinal))
            {
                var examples = h.Examples.Count > 0
                    ? $"（命中：{string.Join("、", h.Examples.Take(5))}{(h.Examples.Count > 5 ? "…" : "")}）"
                    : string.Empty;

                sb.Append("• ").Append(h.ClassName).Append(examples).Append("：").Append(h.Effect).Append('\n');
            }

            return sb.ToString().TrimEnd();
        }

        // ===== Internal helpers and data =====

        private sealed class RuleHit
        {
            public int Order { get; set; } = 100;
            public string ClassName { get; set; }
            public List<string> Examples { get; set; }
            public string Effect { get; set; }
        }

        private sealed class MedicationRule
        {
            public int Order { get; set; } = 50;
            public string ClassName { get; set; }
            public string[] Keywords { get; set; } = Array.Empty<string>();       // Direct substrings (CN/EN)
            public string[] SuffixMatchers { get; set; } = Array.Empty<string>(); // e.g., “洛尔”, “普利”, “沙坦”, “地平”
            public Func<string, string, List<string>, bool> ExtraMatch { get; set; } // (text, textLower, tokens) -> bool
            public string Effect { get; set; }
        }

        // Split by common delimiters; keep distinct tokens for suffix heuristics.
        private static List<string> SplitTokens(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();
            var separators = new[]
            {
                ',', '，', ';', '；', '/', '\\', '|', '、',
                '（', '）', '(', ')', '+', ' ', '　', '\t', '：', ':', '·', '。'
            };
            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                       .Select(t => t.Trim())
                       .Where(t => t.Length > 0)
                       .Distinct(StringComparer.OrdinalIgnoreCase)
                       .ToList();
        }

        // Knowledge base: common cardiovascular meds -> effects on exercise ECG/hemodynamics
        private static readonly MedicationRule[] MedicationRules = new[]
        {
            new MedicationRule
            {
                Order = 10,
                ClassName = "β受体阻滞剂",
                Keywords = new[]
                {
                    "β受体阻滞剂","β阻滞剂",
                    "美托洛尔","比索洛尔","阿替洛尔","普萘洛尔","卡维地洛","奈必洛尔","纳多洛尔","噻吗洛尔","索他洛尔",
                    "metoprolol","bisoprolol","atenolol","propranolol","carvedilol","nebivolol","nadolol","timolol","sotalol",
                    "beta blocker"
                },
                SuffixMatchers = new[] { "洛尔" },
                Effect = "降低静息/运动心率，减弱心率与血压上升，可能导致心率储备不足并降低ST段缺血检出率；可减少运动诱发心律失常。"
            },
            new MedicationRule
            {
                Order = 11,
                ClassName = "钙通道阻滞剂（非二氢吡啶：维拉帕米/地尔硫卓）",
                Keywords = new[] { "维拉帕米","地尔硫卓","verapamil","diltiazem","非二氢吡啶" },
                Effect = "降低心率与房室传导（负性变时/变力），可能降低心率反应并出现PR延长/房室传导阻滞倾向；减少缺血症状与ST改变。"
            },
            new MedicationRule
            {
                Order = 12,
                ClassName = "钙通道阻滞剂（二氢吡啶：氨氯地平/硝苯地平等）",
                Keywords = new[] { "氨氯地平","硝苯地平","非洛地平","拉西地平","乐卡地平","amlodipine","nifedipine","felodipine","lacidipine","lercanidipine","二氢吡啶" },
                SuffixMatchers = new[] { "地平" },
                Effect = "外周血管扩张，降低血压/后负荷，可有轻度反射性心动过速；通常降低ST段压低与缺血症状的出现。"
            },
            new MedicationRule
            {
                Order = 13,
                ClassName = "硝酸酯类/尼可地尔",
                Keywords = new[] { "硝酸酯","硝酸甘油","硝酸异山梨酯","单硝酸异山梨酯","二硝酸异山梨酯","尼可地尔","nitroglycerin","isosorbide mononitrate","isosorbide dinitrate","nicorandil" },
                Effect = "抗缺血、缓解胸痛与ST压低，可能降低运动试验对缺血的敏感性；可致低血压/头痛。"
            },
            new MedicationRule
            {
                Order = 20,
                ClassName = "ACEI（普利类）",
                Keywords = new[] { "acei","赖诺普利","依那普利","培哚普利","贝那普利","卡托普利","雷米普利","福辛普利","lisinopril","enalapril","perindopril","benazepril","captopril","ramipril","fosinopril" },
                SuffixMatchers = new[] { "普利" },
                Effect = "降低血压，对心率影响小；对运动试验判读影响有限，但可能出现运动性低血压。"
            },
            new MedicationRule
            {
                Order = 21,
                ClassName = "ARB（沙坦类）",
                Keywords = new[] { "arb","氯沙坦","缬沙坦","厄贝沙坦","替米沙坦","奥美沙坦","坎地沙坦","losartan","valsartan","irbesartan","telmisartan","olmesartan","candesartan" },
                SuffixMatchers = new[] { "沙坦" },
                Effect = "降低血压，对心率影响小；对缺血判读影响较小，注意运动中低血压。"
            },
            new MedicationRule
            {
                Order = 22,
                ClassName = "利尿剂（袢/噻嗪/保钾）",
                Keywords = new[] { "利尿剂","呋塞米","托拉塞米","氢氯噻嗪","吲达帕胺","螺内酯","依普利酮","阿米洛利","furosemide","torsemide","hydrochlorothiazide","indapamide","spironolactone","eplerenone","amiloride" },
                Effect = "可致低钾/低镁，增加室性心律失常风险；低血容量易引起运动性低血压；低钾可致ST段改变与明显U波。"
            },
            new MedicationRule
            {
                Order = 23,
                ClassName = "地高辛/洋地黄",
                Keywords = new[] { "地高辛","洋地黄","毛花苷","digoxin","digitoxin" },
                Effect = "可致静息/运动时ST段下移（下凹）与T波改变，造成假阳性；PR延长、房室传导阻滞倾向，低钾时更明显。"
            },
            new MedicationRule
            {
                Order = 30,
                ClassName = "伊伐布雷定",
                Keywords = new[] { "伊伐布雷定","ivabradine" },
                Effect = "选择性降心率，不影响血压与收缩力；可能降低心率储备并影响运动耐量。"
            },
            new MedicationRule
            {
                Order = 31,
                ClassName = "胺碘酮",
                Keywords = new[] { "胺碘酮","amiodarone" },
                Effect = "减慢心率，延长QT/QRS，减少室性心律失常；可能影响ST段判读。"
            },
            new MedicationRule
            {
                Order = 32,
                ClassName = "Ic类抗心律失常药（氟卡尼/普罗帕酮）",
                Keywords = new[] { "氟卡尼","普罗帕酮","flecainide","propafenone" },
                Effect = "QRS加宽（运动时更明显），可能造成伪性ST段变化与传导异常；有致心律失常风险。"
            },
            new MedicationRule
            {
                Order = 33,
                ClassName = "茶碱类（氨茶碱等）",
                Keywords = new[] { "茶碱","氨茶碱","可可碱","theophylline","aminophylline","caffeine" },
                Effect = "增加心率、可诱发心律失常并升高血压；若进行腺苷/二磷酸腺苷负荷试验会干扰（运动试验影响为促交感）。"
            },
            new MedicationRule
            {
                Order = 40,
                ClassName = "雷诺嗪",
                Keywords = new[] { "雷诺嗪","ranolazine" },
                Effect = "减少缺血负荷，可能轻度延长QT；通常降低ST改变的出现。"
            },
            new MedicationRule
            {
                Order = 90,
                ClassName = "他汀类/抗血小板药",
                Keywords = new[]
                {
                    "阿托伐他汀","瑞舒伐他汀","辛伐他汀","普伐他汀","匹伐他汀","洛伐他汀","他汀",
                    "rosuvastatin","atorvastatin","simvastatin","pravastatin","pitavastatin","lovastatin",
                    "阿司匹林","氯吡格雷","替格瑞洛","普拉格雷","aspirin","clopidogrel","ticagrelor","prasugrel"
                },
                Effect = "通常不影响急性运动心电判读（血脂/血小板治疗与运动试验的心率/血压/ST段变化无直接关系）。"
            },
        };
    }
}