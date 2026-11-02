using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// 心电图异常指标枚举（支持位标志组合）
    /// </summary>
    [Flags]
    public enum ECGAbnormalityFlags
    {
        /// <summary>
        /// 无异常
        /// </summary>
        None = 0,

        /// <summary>
        /// ST段下移
        /// </summary>
        STDepression = 1 << 0,

        /// <summary>
        /// ST段抬高
        /// </summary>
        STElevation = 1 << 1,

        /// <summary>
        /// 对称性T波倒置
        /// </summary>
        SymmetricTWaveInversion = 1 << 2,

        /// <summary>
        /// 异常Q波
        /// </summary>
        AbnormalQWave = 1 << 3
    }

    /// <summary>
    /// 心电图诊断解析结果
    /// </summary>
    public class ECGDiagnosisResult
    {
        /// <summary>
        /// 检测到的异常标志
        /// </summary>
        public ECGAbnormalityFlags Flags { get; set; }

        /// <summary>
        /// 匹配到的原始文本片段
        /// </summary>
        public Dictionary<ECGAbnormalityFlags, List<string>> MatchedTexts { get; set; }

        /// <summary>
        /// 是否有ST段下移
        /// </summary>
        public bool HasSTDepression => Flags.HasFlag(ECGAbnormalityFlags.STDepression);

        /// <summary>
        /// 是否有ST段抬高
        /// </summary>
        public bool HasSTElevation => Flags.HasFlag(ECGAbnormalityFlags.STElevation);

        /// <summary>
        /// 是否有对称性T波倒置
        /// </summary>
        public bool HasSymmetricTWaveInversion => Flags.HasFlag(ECGAbnormalityFlags.SymmetricTWaveInversion);

        /// <summary>
        /// 是否有异常Q波
        /// </summary>
        public bool HasAbnormalQWave => Flags.HasFlag(ECGAbnormalityFlags.AbnormalQWave);

        public ECGDiagnosisResult()
        {
            Flags = ECGAbnormalityFlags.None;
            MatchedTexts = new Dictionary<ECGAbnormalityFlags, List<string>>();
        }
    }

    /// <summary>
    /// 心电图诊断文本解析器
    /// </summary>
    public class ECGDiagnosisParser
    {
        private readonly Dictionary<ECGAbnormalityFlags, Regex> _patterns;

        public ECGDiagnosisParser()
        {
            _patterns = InitializePatterns();
        }

        /// <summary>
        /// 初始化正则表达式模式
        /// </summary>
        private Dictionary<ECGAbnormalityFlags, Regex> InitializePatterns()
        {
            var patterns = new Dictionary<ECGAbnormalityFlags, Regex>();

            // ST段下移的各种表达
            string stDepressionPattern = @"(?:ST段?(?:压低|下移|下降|降低|下斜|水平型下移|下垂))|" +
                                        @"(?:ST-T段?(?:压低|下移|改变.*下移))|" +
                                        @"(?:(?:水平|下斜)型?ST段?(?:压低|下移))|" +
                                        @"(?:ST段?≥?\s*0\.\d+\s*m[Vv](?:压低|下移)?)";
            patterns[ECGAbnormalityFlags.STDepression] = new Regex(stDepressionPattern,
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // ST段抬高的各种表达
            string stElevationPattern = @"(?:ST段?(?:抬高|升高|上抬|弓背向上|抬升|上升))|" +
                                       @"(?:ST-T段?(?:抬高|升高))|" +
                                       @"(?:弓背型ST段?抬高)|" +
                                       @"(?:墓碑[样型]?ST段?)|" +
                                       @"(?:ST段?≥?\s*0\.\d+\s*m[Vv](?:抬高|升高)?)";
            patterns[ECGAbnormalityFlags.STElevation] = new Regex(stElevationPattern,
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // 对称性T波倒置的各种表达
            string tWaveInversionPattern = @"(?:T波(?:倒置|负向|反向|低平|深倒置|浅倒置))|" +
                                          @"(?:对称性T波倒置)|" +
                                          @"(?:倒置T波)|" +
                                          @"(?:T波呈?倒置)|" +
                                          @"(?:(?:深|浅|轻度|中度|重度)倒置T波)|" +
                                          @"(?:冠状T波)|" +
                                          @"(?:T波对称性倒置)|" +
                                          @"(?:双向T波)";
            patterns[ECGAbnormalityFlags.SymmetricTWaveInversion] = new Regex(tWaveInversionPattern,
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // 异常Q波的各种表达
            string abnormalQWavePattern = @"(?:异常Q波)|" +
                                         @"(?:病理性Q波)|" +
                                         @"(?:Q波(?:增宽|加深|异常|增大))|" +
                                         @"(?:宽大Q波)|" +
                                         @"(?:深Q波)|" +
                                         @"(?:Q波?\s*[>≥]\s*0\.0[34]\s*[sS秒])|" +
                                         @"(?:Q波?\s*[>≥]\s*R波?\s*1/[34])|" +
                                         @"(?:Q[sS]波?(?:增宽|异常))";
            patterns[ECGAbnormalityFlags.AbnormalQWave] = new Regex(abnormalQWavePattern,
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            return patterns;
        }

        /// <summary>
        /// 解析心电图诊断文本
        /// </summary>
        /// <param name="diagnosisText">诊断文本</param>
        /// <returns>解析结果</returns>
        public ECGDiagnosisResult Parse(string diagnosisText)
        {
            if (string.IsNullOrWhiteSpace(diagnosisText))
            {
                return new ECGDiagnosisResult();
            }

            var result = new ECGDiagnosisResult();

            // 预处理文本：去除多余空格，统一标点
            string processedText = PreprocessText(diagnosisText);

            // 检查每种异常指标
            foreach (var pattern in _patterns)
            {
                var matches = pattern.Value.Matches(processedText);
                if (matches.Count > 0)
                {
                    result.Flags |= pattern.Key;

                    // 记录匹配到的文本
                    var matchedTexts = matches.Cast<Match>()
                        .Select(m => m.Value)
                        .Distinct()
                        .ToList();

                    result.MatchedTexts[pattern.Key] = matchedTexts;
                }
            }

            // 处理否定词（如"无ST段改变"、"未见异常Q波"等）
            HandleNegations(processedText, result);

            return result;
        }

        /// <summary>
        /// 预处理文本
        /// </summary>
        private string PreprocessText(string text)
        {
            // 移除多余空格
            text = Regex.Replace(text, @"\s+", " ");

            // 统一标点符号
            text = text.Replace("，", ",")
                      .Replace("。", ".")
                      .Replace("：", ":")
                      .Replace("；", ";");

            return text.Trim();
        }

        /// <summary>
        /// 处理否定词
        /// </summary>
        private void HandleNegations(string text, ECGDiagnosisResult result)
        {
            // 否定词模式
            string negationPattern = @"(?:未见?|无|不?没有?|未发现|未?显示|阴性|正常)\s*";

            // ST段下移否定
            if (Regex.IsMatch(text, negationPattern + @"ST段?(?:压低|下移|改变)", RegexOptions.IgnoreCase))
            {
                result.Flags &= ~ECGAbnormalityFlags.STDepression;
                result.MatchedTexts.Remove(ECGAbnormalityFlags.STDepression);
            }

            // ST段抬高否定
            if (Regex.IsMatch(text, negationPattern + @"ST段?(?:抬高|升高)", RegexOptions.IgnoreCase))
            {
                result.Flags &= ~ECGAbnormalityFlags.STElevation;
                result.MatchedTexts.Remove(ECGAbnormalityFlags.STElevation);
            }

            // T波倒置否定
            if (Regex.IsMatch(text, negationPattern + @"T波(?:倒置|异常)", RegexOptions.IgnoreCase))
            {
                result.Flags &= ~ECGAbnormalityFlags.SymmetricTWaveInversion;
                result.MatchedTexts.Remove(ECGAbnormalityFlags.SymmetricTWaveInversion);
            }

            // 异常Q波否定
            if (Regex.IsMatch(text, negationPattern + @"(?:异常|病理性)?Q波", RegexOptions.IgnoreCase))
            {
                result.Flags &= ~ECGAbnormalityFlags.AbnormalQWave;
                result.MatchedTexts.Remove(ECGAbnormalityFlags.AbnormalQWave);
            }
        }

        /// <summary>
        /// 简化的解析方法，只返回枚举标志
        /// </summary>
        public ECGAbnormalityFlags ParseSimple(string diagnosisText)
        {
            var result = Parse(diagnosisText);
            return result.Flags;
        }
    }

    /// <summary>
    /// 使用示例
    /// </summary>
    public class Program
    {
        public static void Main()
        {
            var parser = new ECGDiagnosisParser();

            // 测试用例
            string[] testCases =
            {
                "窦性心律，V4-V6导联ST段压低0.1mV，T波倒置",
                "急性前壁心肌梗死，V1-V4导联ST段抬高，病理性Q波形成",
                "II、III、aVF导联可见对称性T波倒置，ST段水平型下移",
                "心电图大致正常，未见ST-T改变，无异常Q波",
                "窦性心动过速，广泛前壁导联ST段弓背向上抬高2-3mm",
                "陈旧性下壁心梗，III、aVF导联异常Q波，T波倒置"
            };

            foreach (var testCase in testCases)
            {
                Console.WriteLine($"\n诊断文本: {testCase}");
                Console.WriteLine(new string('-', 50));

                var result = parser.Parse(testCase);

                Console.WriteLine($"检测到的异常: {result.Flags}");
                Console.WriteLine($"ST段下移: {result.HasSTDepression}");
                Console.WriteLine($"ST段抬高: {result.HasSTElevation}");
                Console.WriteLine($"T波倒置: {result.HasSymmetricTWaveInversion}");
                Console.WriteLine($"异常Q波: {result.HasAbnormalQWave}");

                if (result.MatchedTexts.Count > 0)
                {
                    Console.WriteLine("\n匹配详情:");
                    foreach (var match in result.MatchedTexts)
                    {
                        Console.WriteLine($"  {match.Key}: {string.Join(", ", match.Value)}");
                    }
                }
            }
        }
    }
}