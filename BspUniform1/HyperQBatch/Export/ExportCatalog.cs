using System;
using System.Collections.Generic;
using BspUniform1.bspFileFormat;

namespace HyperQBatch.Export
{
    /// <summary>
    /// Where each template header's value comes from: a single header by its full text, a
    /// per-lead header by its measure (the header without "Ⅰ导联" … "V6导联"). The templates
    /// themselves decide which columns are exported and in what order; this only has to know
    /// every header they use. These are the values of the launcher's former export
    /// (Util.parseBspfile / parseRestBspfile and BatchAnalyzer.WriteItems2File).
    /// </summary>
    internal static class ExportCatalog
    {
        private static Func<BspSource, object> S(Func<StressSource, object> f)
        {
            return s => f((StressSource)s);
        }

        private static Func<BspSource, LeadName, object> SL(Func<StressSource, LeadName, object> f)
        {
            return (s, l) => f((StressSource)s, l);
        }

        private static Func<BspSource, object> R(Func<RestSource, object> f)
        {
            return s => f((RestSource)s);
        }

        private static Func<BspSource, LeadName, object> RL(Func<RestSource, LeadName, object> f)
        {
            return (s, l) => f((RestSource)s, l);
        }

        // ------------------------------------------------------------------ stress

        private static readonly Dictionary<string, Func<BspSource, object>> StressSingles = new Dictionary<string, Func<BspSource, object>>
        {
            { "姓名", S(s => s.Name) },
            { "测试时间", S(s => s.StartTime) },
            { "性别", S(s => s.Gender) },
            { "年龄", S(s => s.Age) },
            { "身高", S(s => s.Test.PatientInfos.PatientInfo.Height.val.ToString()) },
            { "体重", S(s => s.Test.PatientInfos.PatientInfo.Weight.val.ToString()) },
            { "测试持续时间", S(s => s.ExerciseTime) },
            { "最大心率", S(s => s.Test.getMaxHeartRate()) },
            { "最大心率百分比", S(s => s.Test.getMaxHeartRatePercentage(int.Parse(s.Age))) },
            { "QRS持续时间", S(s => s.Test.getQrsDuration()) },
            { "最大功率", S(s => s.MaxPower) },
            { "峰值后恢复心率", S(s => s.Test.getPostpeakRecoveryHeartRate()) },
            { "阳性数量", S(s => s.Test.getNumberOfPositives()) },
            { "阳性导联", S(s => s.Test.getPositiveLeads()) },
            { "临界数量", S(s => s.Test.getNumberOfBorders()) },
            { "临界导联", S(s => s.Test.getBorderLeads()) },
            { "丢失导联", S(s => s.Test.getNoiseLeads()) },
            { "HyperQ结论", S(s => s.Test.getHyperQConclusions()) },
            { "结论", S(s => "") },                       // was the AI result of a side tool removed 2026-11-18
            { "急剧下降", S(s => s.SharpDeclineText) }
        };

        private static readonly Dictionary<string, Func<BspSource, LeadName, object>> StressLeads = new Dictionary<string, Func<BspSource, LeadName, object>>
        {
            // The 2026-11-09 template (export_stress.xlsx).
            { "相对下降值", SL((s, l) => s.Test.getRelativeDeclineValue(l)) },
            { "绝对下降值", SL((s, l) => s.Test.getAbsoluteDeclineValue(l)) },
            { "绝对下降值最高点电压", SL((s, l) => s.Engine.PeakVoltage[(int)l]) },
            { "绝对下降值最高点后最低点电压", SL((s, l) => s.Engine.AfterPeakLow[(int)l]) },
            { "绝对下降值最高较最低点差值", SL((s, l) => s.Engine.PeakDrop[(int)l]) },
            { "绝对下降值最低点电压", SL((s, l) => s.Engine.LowVoltage[(int)l]) },
            { "绝对下降值最低点前最高点电压", SL((s, l) => s.Engine.BeforeLowPeak[(int)l]) },
            { "绝对下降值最低较最高点差值", SL((s, l) => s.Engine.LowDrop[(int)l]) },
            // The launcher's former template (template.xlsx); still read from Templates\ if put there.
            { "相对下降", SL((s, l) => s.Test.getRelativeDeclineValue(l)) },
            { "绝对下降", SL((s, l) => s.Test.getAbsoluteDeclineValue(l)) },
            { "绝对下降值高点", SL((s, l) => s.Engine.MaxVoltage[(int)l]) },
            { "绝对下降高点时间", SL((s, l) => s.Engine.MaxTime[(int)l]) },
            { "绝对下降值低点", SL((s, l) => s.Engine.MinVoltage[(int)l]) },
            { "绝对下降低点时间", SL((s, l) => s.Engine.MinTime[(int)l]) },
            { "初始电压", SL((s, l) => s.Test.getInitialVoltage(l)) },
            { "最高电压", SL((s, l) => s.Test.getMaxValueInWholeRange(l)) },
            { "最高电压时间", SL((s, l) => s.Test.getMaxTimeInWholeRange(l)) },
            { "最低电压", SL((s, l) => s.Test.getMinValueInWholeRange(l)) },
            { "最低电压时间", SL((s, l) => s.Test.getMinTimeInWholeRange(l)) },
            { "平均电压", SL((s, l) => s.Test.getAverageVoltage(l)) },
            { "静息最高电压", SL((s, l) => Fixed2(s.Test.getRestMaxVoltage(l))) },
            { "静息最高电压时间", SL((s, l) => s.Test.getRestMaxVoltageTime(l)) },
            { "静息期最低电压", SL((s, l) => Fixed2(s.Test.getRestMinVoltage(l))) },
            { "静息期最低电压时间", SL((s, l) => s.Test.getRestMinVoltageTime(l)) },
            { "静息期平均电压", SL((s, l) => s.Test.getRestAverageVoltage(l)) },
            { "运动期最高电压", SL((s, l) => Fixed2(s.Test.getExerciseMaxVoltage(l))) },
            { "运动期最高电压时间", SL((s, l) => s.Test.getExerciseMaxVoltageTime(l)) },
            { "运动期最低点电压", SL((s, l) => Fixed2(s.Test.getExerciseMinVoltage(l))) },
            { "运动期最低点电压时间", SL((s, l) => s.Test.getExerciseMinVoltageTime(l)) },
            { "运动期平均电压", SL((s, l) => s.Test.getExerciseAverageVoltage(l)) },
            { "恢复期最高电压", SL((s, l) => Fixed2(s.Test.getRecoveryMaxVoltage(l))) },
            { "恢复期最高电压时间", SL((s, l) => s.Test.getRecoveryMaxVoltageTime(l)) },
            { "恢复期最低点电压", SL((s, l) => Fixed2(s.Test.getRecoveryMinVoltage(l))) },
            { "恢复期最低点电压时间", SL((s, l) => s.Test.getRecoveryMinVoltageTime(l)) },
            { "恢复期平均电压", SL((s, l) => s.Test.getRecoveryAverageVoltage(l)) },
            // As the header says: from the rest maximum to the exercise minimum. The launcher
            // wrote |exercise max time - rest min time| here, which is not what the header names.
            { "静息期最高电压至运动期最低电压时间", SL((s, l) => StressSource.TimeDifference(s.Test.getExerciseMinVoltageTime(l), s.Test.getRestMaxVoltageTime(l))) },
            { "运动期最低电压至恢复期最高电压时间", SL((s, l) => StressSource.TimeDifference((int)s.Test.getRecoveryMaxVoltageTime(l), s.Test.getExerciseMinVoltageTime(l))) },
            { "高频QRS趋势图（波形）", SL((s, l) => "") }        // was the wave type of a side tool removed 2026-11-18
        };

        private static readonly HashSet<string> StressEngineMeasures = new HashSet<string>
        {
            "绝对下降值最高点电压", "绝对下降值最高点后最低点电压", "绝对下降值最高较最低点差值",
            "绝对下降值最低点电压", "绝对下降值最低点前最高点电压", "绝对下降值最低较最高点差值",
            "绝对下降值高点", "绝对下降高点时间", "绝对下降值低点", "绝对下降低点时间"
        };

        // ------------------------------------------------------------------ rest

        private static readonly Dictionary<string, Func<BspSource, object>> RestSingles = new Dictionary<string, Func<BspSource, object>>
        {
            { "姓名", R(s => s.Name) },
            { "测试时间", R(s => s.StartTime) },
            { "性别", R(s => s.Gender) },
            { "年龄", R(s => s.Age) },
            { "身高", R(s => s.Test.PatientInfos.PatientInfo.Height.val.ToString()) },
            { "体重", R(s => s.Test.PatientInfos.PatientInfo.Weight.val.ToString()) },
            { "平均心率", R(s => s.HeartRate) },
            { "测试持续时间", R(s => s.Test.getDuration()) },
            { "最大电压", R(s => s.Test.getMaxPower()) },
            { "QRS持续时间", R(s => s.Test.getQrsDuration()) },
            { "阳性数量", R(s => s.Test.getNumberOfPositives()) },
            { "阳性导联", R(s => s.Test.getPostiveLeadsName()) },
            { "临界数量", R(s => s.Test.getNumberOfBorderLine()) },
            { "临界导联", R(s => s.Test.getBorderLineLeads()) },
            { "丢失导联", R(s => s.Test.getNoiseLeads()) },
            { "HyperQ结论", R(s => s.Test.getHyperQConclusions()) },
            { "最高电压峰（振幅）平均值", R(s => s.Test.getAverageOfAllLeadsMaxVoltage()) },
            { "最高电压峰（振幅）和", R(s => s.Test.getAccumulationOfAllLeadMax()) },
            { "最高电压峰（振幅）差", R(s => s.Test.getMaximumVoltageDifference()) },
            { "肢体导联保存导联数量", R(s => s.Test.getSavedLimbLeadNum()) },
            { "胸导联保存导联数量", R(s => s.Test.getSavedChestLeadNum()) },
            { "最低峰点电压", R(s => s.Test.getLowestPeakVoltage()) },
            { "肢体导联平均峰点电压", R(s => s.Test.getAverageLimbLeadPeakVoltage()) },
            { "胸导联平均峰点电压", R(s => s.Test.getAverageChestPeakVoltage()) },
            { "肢体导联平均峰值电压/胸导联平均峰值电压", R(s => s.Test.getRatioOfLimbPeakVsChestPeak()) }
        };

        private static readonly Dictionary<string, Func<BspSource, LeadName, object>> RestLeads = new Dictionary<string, Func<BspSource, LeadName, object>>
        {
            { "高频形态指数（HFMI）", RL((s, l) => s.Test.getHfmi(l)) },
            { "波形", RL((s, l) => s.Test.getWaveform(l)) },
            { "最高峰点电压", RL((s, l) => s.Test.getVoltage(l)) },
            { "平均电压", RL((s, l) => s.Test.getEnvolopeAverange(l)) },
            { "阴影面积", RL((s, l) => s.Test.getShadowAreaOfEnolope(l)) },
            { "单导联最大降幅区域面积", RL((s, l) => s.Test.calcRaz(l)) },
            { "最大降幅区域面积占比", RL((s, l) => s.RazRatio(l)) },
            { "第一电压峰点", RL((s, l) => s.Test.getFirstPeakVoltage(l)) },
            { "第一高电压时间", RL((s, l) => s.Test.getFirstPeakVoltageTime(l)) },
            { "第一电压低点", RL((s, l) => s.Test.getFirstValleyVoltage(l)) },
            { "第一低电压时间", RL((s, l) => s.Test.getFirstValleyVoltageTime(l)) },
            { "第二电压峰点", RL((s, l) => s.Test.getSecondPeakVoltag(l)) },
            { "第二高电压时间", RL((s, l) => s.Test.getSecondPeakVoltageTime(l)) },
            { "第二电压低点", RL((s, l) => s.Test.getSecondValleyVoltage(l)) },
            { "第二低电压时间", RL((s, l) => s.Test.getSecondValleyVoltageTime(l)) },
            { "第三电压峰点", RL((s, l) => s.Test.getThirdPeakVoltage(l)) },
            { "第三高电压时间", RL((s, l) => s.Test.getThirdPeakVoltageTime(l)) }
        };

        // ------------------------------------------------------------------ lookups

        /// <summary>Headers always written as text, even when they look like a number.</summary>
        public static bool IsText(string header)
        {
            return header == "姓名" || header == "测试时间";
        }

        public static bool TryGetValue(TestKind kind, string header, out Func<BspSource, object> value)
        {
            return (kind == TestKind.Stress ? StressSingles : RestSingles).TryGetValue(header, out value);
        }

        public static bool TryGetLeadValue(TestKind kind, string measure, out Func<BspSource, LeadName, object> value)
        {
            return (kind == TestKind.Stress ? StressLeads : RestLeads).TryGetValue(measure, out value);
        }

        public static bool NeedsEngine(TestKind kind, string measure)
        {
            return kind == TestKind.Stress && StressEngineMeasures.Contains(measure);
        }

        /// <summary>
        /// 保持模板格式: a value as the template's sample rows show it. Every value is text, as the
        /// model gives it (7分36秒, 90.00%, nan, …); a stress time in seconds gets its unit (290s).
        /// </summary>
        public static string KeepFormatText(TestKind kind, ExportColumn column, object value)
        {
            string text = value == null ? "" : Convert.ToString(value, System.Globalization.CultureInfo.CurrentCulture);
            int seconds;
            if (kind == TestKind.Stress && column.HasLead && column.Measure.EndsWith("时间")
                && int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out seconds))
            {
                return seconds + "s";
            }
            if (kind == TestKind.Rest && column.Measure == "波形")
            {
                return WaveformName(text);
            }
            return text;
        }

        /// <summary>
        /// The rest 波形 in words: HyperQTestRest.getWaveform gives the number of peaks (or
        /// "Unknown"); named as the product's waveform list (WaveformCatalog.DefaultRest) and
        /// the Rest print form name them: 1 单峰, 2 双峰, 3 三峰, more 多峰, none 未知.
        /// </summary>
        private static string WaveformName(string peaks)
        {
            int count;
            if (!int.TryParse(peaks, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out count))
            {
                return string.IsNullOrEmpty(peaks) ? "" : "未知";
            }
            switch (count)
            {
                case 0: return "未知";
                case 1: return "单峰";
                case 2: return "双峰";
                case 3: return "三峰";
                default: return "多峰";
            }
        }

        private static string Fixed2(float value)
        {
            return string.Format("{0:f2}", value);
        }
    }
}
