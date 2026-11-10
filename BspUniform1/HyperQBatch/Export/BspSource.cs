using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;
using BspUniform1.bspFileFormat;
using StressTest = BspUniform1.HyperQTest;
using RestTest = BspUniform1.bspFileFormat.HyperQTest;

namespace HyperQBatch.Export
{
    /// <summary>
    /// One _bsp being exported, read with the launcher's XmlSerializer models. Everything a
    /// column may need beyond the model (the engine's values, the side tools' JSON files, the
    /// heart rate from the recording) is read lazily, only when a chosen column asks for it.
    /// A failure of one of those is cached, so it is reported once per file and column.
    /// </summary>
    internal abstract class BspSource
    {
        public readonly string BspPath;

        protected BspSource(string bspPath)
        {
            BspPath = bspPath;
        }

        public static BspSource Open(string bspPath, TestKind kind)
        {
            string text = ReadBspText(bspPath).Replace("NaN", "0");
            return kind == TestKind.Stress ? (BspSource)new StressSource(bspPath, text) : new RestSource(bspPath, text);
        }

        protected static T Deserialize<T>(string text) where T : class
        {
            using (StringReader reader = new StringReader(text))
            {
                return (T)new XmlSerializer(typeof(T)).Deserialize(reader);
            }
        }

        /// <summary>The recording beside the _bsp: &lt;name&gt;_bsp → &lt;name&gt;.xml (without a launcher "new_" prefix).</summary>
        public string RecordingXml
        {
            get
            {
                string name = Path.GetFileName(BspPath);
                if (!name.EndsWith("_bsp", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
                name = name.Substring(0, name.Length - 4);
                if (name.StartsWith("new_", StringComparison.OrdinalIgnoreCase))
                {
                    name = name.Substring(4);
                }
                string xml = Path.Combine(Path.GetDirectoryName(BspPath), name + ".xml");
                return File.Exists(xml) ? xml : null;
            }
        }

        // The analyzer that just wrote a _bsp may still be swapping it in (File.Replace); wait a
        // moment instead of failing. FileShare.Write stays out: Rest still writes in place.
        private static string ReadBspText(string path)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                    using (StreamReader reader = new StreamReader(stream, true))
                    {
                        return reader.ReadToEnd();
                    }
                }
                catch (IOException) when (attempt < 5)
                {
                    Thread.Sleep(200);
                }
            }
        }

        /// <summary>Age in whole years at the time of the test (at today if the test time is unreadable).</summary>
        protected static string AgeAt(string birthDate, string testTime)
        {
            DateTime birth;
            if (!TryParseTime(birthDate, out birth))
            {
                return "";
            }
            DateTime at;
            if (!TryParseTime(testTime, out at) || at < birth)
            {
                at = DateTime.Now;
            }
            return PublicClass.CalculationDate.calculationDate(birth, at);
        }

        public static bool TryParseTime(string text, out DateTime time)
        {
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out time)
                || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out time);
        }

        protected static string Fixed2(float value)
        {
            return string.Format("{0:f2}", value);
        }

        protected static Dictionary<string, object> ReadJson(string file)
        {
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(File.ReadAllText(file));
        }
    }

    internal sealed class StressSource : BspSource
    {
        public readonly StressTest Test;
        private readonly Lazy<StressEngineValues> _engine;
        private readonly Lazy<Dictionary<string, object>> _waveTypes;
        private readonly Lazy<string> _miResult;
        private readonly Lazy<string> _sharpDecline;

        public StressSource(string bspPath, string text) : base(bspPath)
        {
            Test = Deserialize<StressTest>(text);
            if (Test.LeadResults == null)
            {
                Test.FillLeadResultForOldVersion();
            }
            _engine = new Lazy<StressEngineValues>(() => StressEngineValues.Read(BspPath));
            _waveTypes = new Lazy<Dictionary<string, object>>(() =>
            {
                string json = BspPath + ".json";
                return File.Exists(json) ? ReadJson(json) : null;
            });
            _miResult = new Lazy<string>(() =>
            {
                string json = BspPath + "_mi.json";
                return File.Exists(json) ? File.ReadAllText(json) : "";
            });
            _sharpDecline = new Lazy<string>(() => SharpDecline.Detect(Test) ? "是" : "否");
        }

        public string Name
        {
            get
            {
                string name = Test.PatientInfos.PatientInfo.FirstName.val;
                return string.IsNullOrEmpty(name) ? Test.PatientInfos.PatientInfo.Id.val : name;
            }
        }

        public string StartTime => Test.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
        public string Gender => Test.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
        public string Age => AgeAt(Test.PatientInfos.PatientInfo.BirthDate.val, StartTime);

        public string ExerciseTime
        {
            get
            {
                int startStress, startRecovery;
                return Test.getExerciseTime(out startStress, out startRecovery);
            }
        }

        public string MaxPower
        {
            get
            {
                float max;
                return Test.getMaxPower(out max);
            }
        }

        public StressEngineValues Engine => _engine.Value;
        public string MiResult => _miResult.Value;
        public string SharpDeclineText => _sharpDecline.Value;

        /// <summary>The first wave type of the lead in &lt;name&gt;_bsp.json (bsp.exe), or "" without the file.</summary>
        public string WaveType(LeadName lead)
        {
            Dictionary<string, object> types = _waveTypes.Value;
            object value;
            if (types == null || !types.TryGetValue(lead.ToString(), out value))
            {
                return "";
            }
            IList list = value as IList;
            return list != null ? (list.Count > 0 ? Convert.ToString(list[0]) : "") : Convert.ToString(value);
        }

        public static string TimeDifference(int a, int b)
        {
            return Math.Abs(a - b).ToString();
        }
    }

    internal sealed class RestSource : BspSource
    {
        public readonly RestTest Test;
        private readonly Lazy<string> _heartRate;

        public RestSource(string bspPath, string text) : base(bspPath)
        {
            Test = Deserialize<RestTest>(text);
            _heartRate = new Lazy<string>(ReadHeartRate);
        }

        public string Name => Test.PatientInfos.PatientInfo.FirstName.val;
        public string StartTime => Test.AnalysisTestInfos.AnalysisTestInfo.StartTime.val.ToString();
        public string Gender => Test.PatientInfos.PatientInfo.IsMale.val.Contains("True") ? "男" : "女";
        public string Age => AgeAt(Test.PatientInfos.PatientInfo.BirthDate.val, StartTime);
        public string HeartRate => _heartRate.Value;

        /// <summary>
        /// 平均心率 from the recording beside the _bsp, as the launcher read it: the
        /// MDC_ECG_HEART_RATE annotation (Boying "hl7" files), else the fifth annotation of the
        /// Edan derived series; "" without the recording.
        /// </summary>
        private string ReadHeartRate()
        {
            string xml = RecordingXml;
            if (xml == null)
            {
                return "";
            }
            XmlDocument document = new XmlDocument { XmlResolver = null };
            document.Load(xml);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("a", "urn:hl7-org:v3");
            const string byCode = "//a:annotation[a:code/@code='MDC_ECG_HEART_RATE']/a:value/@value";
            const string edan = "/a:AnnotatedECG/a:component/a:series/a:derivation/a:derivedSeries/a:subjectOf/a:annotationSet/a:component/a:annotation/a:component[5]/a:annotation/a:value/@value";
            bool hl7 = Path.GetFileName(xml).IndexOf("hl7", StringComparison.OrdinalIgnoreCase) >= 0;
            XmlNode node = document.SelectSingleNode(hl7 ? byCode : edan, ns) ?? document.SelectSingleNode(hl7 ? edan : byCode, ns);
            return node?.Value ?? "";
        }

        /// <summary>最大降幅区域面积占比: RAZ area against half the shadow area, as a percentage.</summary>
        public string RazRatio(LeadName lead)
        {
            double raz, shadow;
            double.TryParse(Test.calcRaz(lead), NumberStyles.Float, CultureInfo.CurrentCulture, out raz);
            double.TryParse(Test.getShadowAreaOfEnolope(lead), NumberStyles.Float, CultureInfo.CurrentCulture, out shadow);
            return shadow != 0 ? (raz / (shadow / 2) * 100.0).ToString("F2") + "%" : "0.00%";
        }
    }

    /// <summary>
    /// 绝对下降值高点 / 低点 and their times: the decline segment the Stress analyzer's engine
    /// finds (HQHandler.GetRCQMaxInd / GetRCQMinInd), which the _bsp does not store. The
    /// analyzer (HyperQAnalysis.exe and its engine) is loaded in-process from beside this exe, as
    /// the launcher does; it is one instance, so files are read one at a time. Kept apart, and
    /// not inlined, so that an export without these columns never loads the analyzer.
    /// </summary>
    internal sealed class StressEngineValues
    {
        private static readonly object Lock = new object();
        public readonly string[] MaxVoltage = new string[12];
        public readonly string[] MaxTime = new string[12];
        public readonly string[] MinVoltage = new string[12];
        public readonly string[] MinTime = new string[12];

        public static bool IsAvailable => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HyperQAnalysis.exe"));

        public static StressEngineValues Read(string bspPath)
        {
            if (!IsAvailable)
            {
                throw new FileNotFoundException("本程序旁没有运动分析程序 HyperQAnalysis.exe，无法计算绝对下降值高点/低点");
            }
            lock (Lock)
            {
                return ReadLocked(bspPath);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static StressEngineValues ReadLocked(string bspPath)
        {
            // Read-only (isHistory = true): never writes the _bsp.
            HyperQAnalysis.TestManager.GetInstance().Load(bspPath, true);
            HyperQAnalysis.HQHandler handler = HyperQAnalysis.DataManager.GetInstance().HQHandler;
            StressEngineValues values = new StressEngineValues();
            for (int lead = 0; lead < 12; lead++)
            {
                int max = handler.GetRCQMaxInd(lead);
                int min = handler.GetRCQMinInd(lead);
                values.MaxVoltage[lead] = handler.GetRMSData(lead, max).ToString();
                values.MaxTime[lead] = (max * 10).ToString();
                values.MinVoltage[lead] = min < 0 ? "0" : handler.GetRMSData(lead, min).ToString();
                values.MinTime[lead] = (min * 10).ToString();
            }
            return values;
        }
    }

    /// <summary>
    /// 急剧下降: whether any lead's HF-QRS curve has a sharp decline, with the launcher's trend
    /// window rule (HyperqTrends.DetectSharpDeclineSegmentsToTrough) and its parameters from
    /// sharpParam.json beside the exe (saved by that window); without the file, the window's
    /// own defaults (3 min, 8 %, 2 µV, either).
    /// </summary>
    internal static class SharpDecline
    {
        private const int PointsPerMinute = 6;   // one point every 10 s
        private const int SmoothWindow = 3;

        private sealed class Parameters
        {
            public double MaxSpanMinutes = 3.0;
            public double MinCumDrop = 0.08;
            public double AbsDrop = 2.0;
            public bool IsAnd;
        }

        private static readonly Lazy<Parameters> Current = new Lazy<Parameters>(Load);

        private static Parameters Load()
        {
            Parameters p = new Parameters();
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sharpParam.json");
            try
            {
                if (File.Exists(file))
                {
                    Dictionary<string, object> json = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(file));
                    object v;
                    if (json.TryGetValue("ParamMaxSpanMinutes", out v)) p.MaxSpanMinutes = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                    if (json.TryGetValue("ParamMinCumDrop", out v)) p.MinCumDrop = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                    if (json.TryGetValue("ParamAbsDrop", out v)) p.AbsDrop = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                    if (json.TryGetValue("IsAnd", out v)) p.IsAnd = Convert.ToBoolean(v, CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                BatchLog.Warn("Cannot read " + file + ", using the default sharp-decline parameters: " + ex.Message);
            }
            BatchLog.Info(string.Format(CultureInfo.InvariantCulture, "Sharp decline: span {0} min, relative {1}, absolute {2} µV, {3}",
                p.MaxSpanMinutes, p.MinCumDrop, p.AbsDrop, p.IsAnd ? "both" : "either"));
            return p;
        }

        public static bool Detect(StressTest test)
        {
            Parameters p = Current.Value;
            int maxSpan = (int)Math.Round(p.MaxSpanMinutes * PointsPerMinute);
            foreach (LeadName lead in ExportLeads.All)
            {
                double[] curve = test.getCurve(lead).Where(v => v > 0).Select(v => (double)v).ToArray();
                if (HasDecline(curve, maxSpan, p))
                {
                    return true;
                }
            }
            return false;
        }

        // The launcher's DetectSharpDeclineSegmentsToTrough, reduced to "is there any segment".
        private static bool HasDecline(double[] y, int maxSpanPoints, Parameters p)
        {
            const double Eps = 1e-12;
            if (y == null || y.Length < 2)
            {
                return false;
            }
            double[] ys = MovingAverageCentered(y, SmoothWindow);
            int n = ys.Length;
            int peakIdx = 0;
            double peakVal = ys[0];
            for (int t = 1; t < n; t++)
            {
                if (ys[t] > peakVal)
                {
                    peakVal = ys[t];
                    peakIdx = t;
                    continue;
                }
                int windowEnd = Math.Min(n - 1, peakIdx + maxSpanPoints);
                if (t < windowEnd)
                {
                    continue;
                }
                int troughIdx = Math.Min(peakIdx + 1, windowEnd);
                double troughVal = ys[troughIdx];
                for (int j = peakIdx + 1; j <= windowEnd; j++)
                {
                    if (ys[j] < troughVal)
                    {
                        troughVal = ys[j];
                        troughIdx = j;
                    }
                }
                double denom = Math.Abs(peakVal) > 0 ? peakVal : (peakVal >= 0 ? Eps : -Eps);
                double absDrop = peakVal - troughVal;
                double relDrop = absDrop / denom;
                bool sharp = p.IsAnd
                    ? relDrop >= p.MinCumDrop && absDrop >= p.AbsDrop
                    : relDrop >= p.MinCumDrop || absDrop >= p.AbsDrop;
                if (sharp)
                {
                    return true;
                }
                int newPeakIdx = peakIdx;
                double newPeakVal = peakVal;
                for (int j = peakIdx + 1; j <= windowEnd; j++)
                {
                    if (ys[j] > newPeakVal)
                    {
                        newPeakVal = ys[j];
                        newPeakIdx = j;
                    }
                }
                peakIdx = newPeakIdx;
                peakVal = newPeakVal;
            }
            return false;
        }

        private static double[] MovingAverageCentered(double[] x, int window)
        {
            int n = x.Length;
            double[] y = new double[n];
            int left = (window - 1) / 2;
            int right = window - 1 - left;
            double[] ps = new double[n + 1];
            for (int i = 0; i < n; i++)
            {
                ps[i + 1] = ps[i] + x[i];
            }
            for (int i = 0; i < n; i++)
            {
                int start = Math.Max(0, i - left);
                int end = Math.Min(n - 1, i + right);
                y[i] = (ps[end + 1] - ps[start]) / Math.Max(1, end - start + 1);
            }
            return y;
        }
    }
}
