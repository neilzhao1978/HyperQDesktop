using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HyperqEngine
{
    /// <summary>Default configuration (Python: analyze/config.py), and the per-run overrides.</summary>
    internal sealed class Config
    {
        // name, type, value — RestTestHistory (BSPAppSettings.GetCurrHistorySetting)
        public readonly List<Tuple<string, string, double>> RestHistory = new List<Tuple<string, string, double>>
        {
            Tuple.Create("Index", "INTEGER", 0.0),
            Tuple.Create("RazThreshlod", "FLOAT", 8.0),
            Tuple.Create("minPositiveLeads", "INTEGER", 4.0),
            Tuple.Create("maxQRS", "INTEGER", 200.0),
            Tuple.Create("PowerLine", "INTEGER", 50.0),
        };

        // StressTestHistory; the names are the keys of the engine parameter mapping
        public readonly List<Tuple<string, string, double>> StressHistory = new List<Tuple<string, string, double>>
        {
            Tuple.Create("Index", "INTEGER", 0.0),
            Tuple.Create("AbsReduction", "FLOAT", 1.0),
            Tuple.Create("RelReduction", "INTEGER", 50.0),
            Tuple.Create("MaxQRS", "INTEGER", 119.0),
            Tuple.Create("MinPosLeads", "INTEGER", 3.0),
            Tuple.Create("MinValidLeads", "INTEGER", 9.0),
            Tuple.Create("OnSet", "INTEGER", -100.0),
            Tuple.Create("OffSet", "INTEGER", 20.0),
            Tuple.Create("PowerLineFilter", "INTEGER", 50.0),
            Tuple.Create("RelReductionThr", "FLOAT", 50.0),
            Tuple.Create("AbsReductionThr", "FLOAT", 1.0),
        };

        // HQ_AGE_THRESHOLD (Rest bsp.properties, default 0 since 2026-12-03): the rest 一级关注 threshold follows the patient's age
        // (RestGenerator.NewThreshold). Not a RestTestHistory value, so it is not written into the _bsp.
        public bool RestAgeThreshold = false;

        public string StressProtocol = "";                   // BSPAppSettings.PROTOCOL_NAME (empty on site)
        public string SummaryLanguage = "en";

        /// <summary>Overrides a history value by name in whichever history has it.</summary>
        public void Set(string name, double value)
        {
            if (string.Equals(name, "HQ_AGE_THRESHOLD", StringComparison.OrdinalIgnoreCase))
            {
                RestAgeThreshold = value != 0;
                return;
            }
            bool found = false;
            foreach (var list in new[] { RestHistory, StressHistory })
                for (int i = 0; i < list.Count; i++)
                    if (string.Equals(list[i].Item1, name, StringComparison.OrdinalIgnoreCase))
                    {
                        list[i] = Tuple.Create(list[i].Item1, list[i].Item2, value);
                        found = true;
                    }
            if (!found) throw new ArgumentException("Unknown history setting: " + name);
        }

        public static string Text(string type, double v)
        {
            return type == "FLOAT" ? N.G7(v) : ((long)v).ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Stress report conclusion &lt;HQSummary&gt; (HyperQAnalysisCli.HQSummaryBuilder.Build; Python: analyze/summary.py).</summary>
    internal static class Summary
    {
        private const int MinPostureLeads = 4;            // leads with a posture change before the summary says so

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "LabelHyperQPositive", "Significant HyperQ Changes" },
            { "LabelHyperQNegative", "HyperQ Changes within Normal Range" },
            { "LabelHyperQNegative2", "HyperQ Negative (view data)" },
            { "HyperQSummaryNotAvailable", "HyperQ Summary Not Available" },
            { "HyperQInconclusive", "HyperQ Inconclusive" },
            { "SummaryEquivocal", "HyperQ Index equivocal" },
            { "SummaryRestECG", "Rest period is too short" },
            { "SummaryRecoveryECG", "Recovery period is too short" },
            { "HyperQNotAvailable", "HyperQ Summary Not Available" },
            { "SummaryInvalidTime", "Invalid test onset/offset points" },
            { "SummaryQRS", "Wide QRS duration" },
            { "SummaryHR", "Insufficient heart rate increase" },
            { "SummaryECGInsufficient", "Insufficient signal quality" },
            { "SummaryPostureChange", "Suspected posture change during the test" },
            { "NoisyLeads", " Noisy " },
        };

        public static void Build(int code, int[] status, out string title, out string description)
        {
            Dictionary<string, string> T = En;
            int noisy = status.Count(s => s == LeadStatus.Noisy);
            int posture = status.Count(s => s == LeadStatus.PostureChange);
            string lines = "";
            if (code == ResultCode.NotAvailable8 || code == ResultCode.NotAvailable9 || code == ResultCode.Negative
                || code == ResultCode.Positive || code == ResultCode.NotAvailable14 || code == ResultCode.NegativeViewData)
                title = code == ResultCode.Positive ? T["LabelHyperQPositive"] : code == ResultCode.Negative ? T["LabelHyperQNegative"]
                      : code == ResultCode.NegativeViewData ? T["LabelHyperQNegative2"] : T["HyperQSummaryNotAvailable"];
            else if (code == ResultCode.Equivocal)
            {
                title = T["HyperQInconclusive"];
                lines += T["SummaryEquivocal"] + "   \n";
            }
            else if (code == ResultCode.RestTooShort || code == ResultCode.RecoveryTooShort)
            {
                title = T["HyperQSummaryNotAvailable"];
                lines += (code == ResultCode.RestTooShort ? T["SummaryRestECG"] : T["SummaryRecoveryECG"]) + "   \n";
            }
            else if (code == ResultCode.QrsTooWide || code == ResultCode.HrRiseTooLow || code == ResultCode.InvalidTimes
                     || code == ResultCode.ExerciseTooShort || code == ResultCode.PoorSignal || code == ResultCode.NoTimeFrame)
            {
                title = T["HyperQNotAvailable"];
                string key = code == ResultCode.QrsTooWide ? "SummaryQRS" : code == ResultCode.HrRiseTooLow ? "SummaryHR"
                           : code == ResultCode.PoorSignal ? "SummaryECGInsufficient" : "SummaryInvalidTime";
                lines += T[key] + "   \n";
            }
            else title = "";
            if (posture >= MinPostureLeads) lines += T["SummaryPostureChange"] + "\n";
            bool hasText = lines.Trim() != "";
            if (noisy > 0 || posture > 0) lines += (noisy + posture).ToString(CultureInfo.InvariantCulture) + T["NoisyLeads"];
            description = hasText ? lines.Split('\n')[0].Trim() : null;
        }
    }

    /// <summary>File → full `_bsp` document (Python: analyze/analyze.py).</summary>
    internal static class Analyzer
    {
        private static readonly DateTime MinDate = new DateTime(1, 1, 1);

        public sealed class Input
        {
            public string Device;
            public float[][] Data;
            public double EnergyFactor;
            public TestMeta Meta;
        }

        /// <summary>Which original analyzer reads the file: Edan by exerciseTime (first number &gt; 0 = Stress); Schiller is Rest only.</summary>
        /// <param name="header">The Edan header, read once here and used again by LoadInput; null for a Schiller file.</param>
        public static string DetectApp(string path, out EdanInput.Header header)
        {
            header = null;
            if (EdanInput.IsEdanFile(path))
            {
                using (Profile.Stage("input: header")) header = EdanInput.ReadHeader(path);
                return header.Exercise != null && header.Exercise[0] > 0 ? "Stress" : "Rest";
            }
            return "Rest";
        }

        /// <param name="header">From DetectApp: the Edan header (the file is not read a second time), or null for Schiller.</param>
        public static Input LoadInput(string path, string app, EdanInput.Header header)
        {
            if (header != null)
            {
                TestMeta meta = EdanInput.Parse(path, app, header);
                float[][] measured = EdanInput.ReadXml(path);
                float[][] data;
                using (Profile.Stage("input: 8 -> 12 leads")) data = EdanInput.Transform(measured, app == "Stress");
                return new Input { Device = "Edan", Data = data, EnergyFactor = EdanInput.EnergyFactor, Meta = meta };
            }
            if (app != "Rest") throw new NotSupportedException("Schiller stress recordings are not supported");
            TestMeta m = SchillerInput.Parse(path);
            float[][] d = EdanInput.Transform(SchillerInput.ReadFul(SchillerInput.FulPath(path), m.StartTimeInFile), false);
            return new Input { Device = "Schiller", Data = d, EnergyFactor = SchillerInput.EnergyFactor, Meta = m };
        }

        private static Elem Array(Generated g, string key)
        {
            string name = key.Substring(key.IndexOf('.') + 1);
            bool isInt = name == "ICMIMinNoiseIndx" || name == "ICMIClassType";
            return new Elem(name, "array", g.Join(key), isInt ? "Int" : "Float");
        }

        private static Elem Scalar(Generated g, string key, string type)
        {
            return new Elem(key.Substring(key.IndexOf('.') + 1), type, g.Join(key));
        }

        private static void HeaderFields(Generated g, TestMeta m)
        {
            g.Set("AnalysisTestInfo.StartStress", N.Int(m.StartStress));
            g.Set("AnalysisTestInfo.StartRecovery", N.Int(m.StartRecovery));
            g.Set("AnalysisTestInfo.TestType", m.TestType);
        }

        private static DataObject AnalysisTestInfo(TestMeta m, Generated g, DateTime created, DateTime now, string protocol)
        {
            List<Elem> e = BspDocument.Common(created, now);
            if (protocol != null) e.Add(new Elem("Protocol", "String", protocol));
            e.Add(new Elem("StartTime", "DATETIME", BspDocument.DateTimeText(m.StartTime)));
            e.Add(new Elem("EndTime", "DATETIME", BspDocument.DateTimeText(m.EndTime ?? MinDate)));
            e.Add(Scalar(g, "AnalysisTestInfo.StartStress", "INTEGER"));
            e.Add(Scalar(g, "AnalysisTestInfo.StartRecovery", "INTEGER"));
            e.Add(Scalar(g, "AnalysisTestInfo.QRSPos1", "INTEGER"));
            e.Add(Scalar(g, "AnalysisTestInfo.QRSPos2", "INTEGER"));
            e.Add(Scalar(g, "AnalysisTestInfo.TestType", "String"));
            return new DataObject("AnalysisTestInfo", e);
        }

        private static DataObject PatientInfo(TestMeta m, DateTime now)
        {
            List<Elem> e = BspDocument.Common(now, now);
            if (m.PatientId != null) e.Add(new Elem("Id", "String", m.PatientId));
            if (m.FirstName != null) e.Add(new Elem("FirstName", "String", m.FirstName));
            if (m.LastName != null) e.Add(new Elem("LastName", "String", m.LastName));
            e.Add(new Elem("BirthDate", "DATETIME", BspDocument.DateTimeText(m.BirthDate ?? MinDate)));
            e.Add(new Elem("IsMale", "BOOLEAN", m.IsMale ? "True" : "False"));
            e.Add(new Elem("Weight", "FLOAT", N.G7(m.Weight)));
            e.Add(new Elem("Height", "FLOAT", N.G7(m.Height)));
            return new DataObject("PatientInfo", e);
        }

        private static DataObject History(string cls, List<Tuple<string, string, double>> values, DateTime now)
        {
            List<Elem> e = BspDocument.Common(now, now);
            foreach (var v in values) e.Add(new Elem(v.Item1, v.Item2, Config.Text(v.Item2, v.Item3)));
            return new DataObject(cls, e);
        }

        private static DataObject[] LeadResults(Generated g, string[] props, DateTime now)
        {
            var leadObjects = new DataObject[Leads.Count];
            for (int i = 0; i < Leads.Count; i++)
            {
                List<Elem> e = BspDocument.Common(now, now);
                e.Add(new Elem("Name", "String", Leads.Tags[i]));
                foreach (string p in props) e.Add(new Elem(p, "FLOAT", g["LeadResult." + p][i]));
                leadObjects[i] = new DataObject("LeadResult", e);
            }
            return leadObjects;
        }

        private static DataObject LongAve(Generated g, DateTime now)
        {
            List<Elem> e = BspDocument.Common(now, now);
            e.Add(Scalar(g, "LongAveECGData.Segment", "INTEGER"));
            e.Add(Array(g, "LongAveECGData.Data"));
            return new DataObject("LongAveECGData", e);
        }

        public static BspDocument Analyze(string path, Config cfg, DateTime? nowIn = null)
        {
            DateTime clock = nowIn ?? DateTime.Now;
            DateTime now = new DateTime(clock.Year, clock.Month, clock.Day, clock.Hour, clock.Minute, clock.Second);
            EdanInput.Header header;
            string app = DetectApp(path, out header);
            Input src;
            using (Profile.Stage("read input")) src = LoadInput(path, app, header);
            TestMeta meta = src.Meta;
            if (meta.Age == null) throw new InvalidOperationException("The file header has no age or birth date");
            return app == "Rest" ? Rest(src, meta, now, cfg) : Stress(src, meta, now, cfg);
        }

        private static BspDocument Rest(Input src, TestMeta meta, DateTime now, Config cfg)
        {
            Generated g = RestGenerator.Generate(src.Data, src.EnergyFactor, meta.Age.Value,
                                                 cfg.RestHistory.ToDictionary(t => t.Item1, t => t.Item3), cfg.RestAgeThreshold);
            HeaderFields(g, meta);
            List<Elem> e = BspDocument.Common(now, now);
            e.Add(Array(g, "RestHQData.ECGHFData"));
            e.Add(Array(g, "RestHQData.EnvelopeData"));
            e.Add(Array(g, "RestHQData.RAZData"));
            e.Add(Scalar(g, "RestHQData.NumOfSamples", "INTEGER"));
            e.Add(Array(g, "RestHQData.ICMIRelData"));
            e.Add(Array(g, "RestHQData.ICMIAbsData"));
            e.Add(Array(g, "RestHQData.ICMINoiseData"));
            e.Add(Array(g, "RestHQData.ICMIMinNoiseIndx"));
            e.Add(Array(g, "RestHQData.ICMIClassType"));
            e.Add(Scalar(g, "RestHQData.ICMIDiagCode", "INTEGER"));
            List<Elem> he = BspDocument.Common(now, now);
            he.Add(Scalar(g, "HRTrend.NumOfSamples", "INTEGER"));
            he.Add(Array(g, "HRTrend.ValData"));
            he.Add(Array(g, "HRTrend.NoisyData"));
            var doc = new BspDocument { TestType = "Rest" };
            doc.Add("AnalysisTestInfo", AnalysisTestInfo(meta, g, meta.StartTime, now, null));   // Rest: Created = StartTime
            doc.Add("PatientInfo", PatientInfo(meta, now));
            doc.Add("RestHQData", new DataObject("RestHQData", e));
            doc.Add("HRTrend", new DataObject("HRTrend", he));            // since 2026-11-29, after RestHQData as in StoreTests
            doc.Add("LongAveECGData", LongAve(g, now));
            doc.Add("RestTestHistory", History("RestTestHistory", cfg.RestHistory, now));
            doc.Add("LeadResult", LeadResults(g, new[] { "RAZ" }, now));
            return doc;
        }

        private static BspDocument Stress(Input src, TestMeta meta, DateTime now, Config cfg)
        {
            var hist = cfg.StressHistory.ToDictionary(t => t.Item1, t => t.Item3);
            int code;
            int[] status;
            Generated g = StressGenerator.Generate(src.Data, src.EnergyFactor, meta.Age.Value, meta.StartStress, meta.StartRecovery,
                                                   hist, out code, out status);
            HeaderFields(g, meta);
            List<Elem> te = BspDocument.Common(now, now);
            te.Add(Array(g, "HQTrend.ValData"));
            te.Add(Array(g, "HQTrend.NoiseLevelData"));
            te.Add(Scalar(g, "HQTrend.NumOfSamples", "INTEGER"));
            foreach (string t in Leads.Tags) te.Add(Array(g, "HQTrend.MapData" + t));
            te.Add(Scalar(g, "HQTrend.MapDataNumSamples", "INTEGER"));
            List<Elem> he = BspDocument.Common(now, now);
            he.Add(Scalar(g, "HRTrend.NumOfSamples", "INTEGER"));
            he.Add(Array(g, "HRTrend.ValData"));
            he.Add(Array(g, "HRTrend.NoisyData"));
            DataObject h = History("StressTestHistory", cfg.StressHistory, now);
            string title, description;
            Summary.Build(code, status, out title, out description);
            var attrs = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("title", title) };
            if (description != null) attrs.Add(new KeyValuePair<string, string>("description", description));
            h.Children.Add(new KeyValuePair<string, List<KeyValuePair<string, string>>>("HQSummary", attrs));
            List<Elem> ee = BspDocument.Common(now, now);
            ee.Add(Array(g, "ExerciseEcg.preExerciseEcg"));
            ee.Add(Array(g, "ExerciseEcg.intraExerciseEcg"));
            ee.Add(Array(g, "ExerciseEcg.postExerciseEcg"));
            var doc = new BspDocument { TestType = "Stress" };
            doc.Add("AnalysisTestInfo", AnalysisTestInfo(meta, g, now, now, cfg.StressProtocol));
            doc.Add("PatientInfo", PatientInfo(meta, now));
            doc.Add("ClinicInfo", new DataObject("ClinicInfo", BspDocument.Common(now, now)));
            doc.Add("HQTrend", new DataObject("HQTrend", te));
            doc.Add("HRTrend", new DataObject("HRTrend", he));
            doc.Add("LongAveECGData", LongAve(g, now));
            doc.Add("StressTestHistory", h);
            doc.Add("LeadResult", LeadResults(g, new[] { "SignalQuality", "AbsDecrease", "RelDecrease" }, now));
            doc.Add("ExerciseEcg", new DataObject("ExerciseEcg", ee));
            return doc;
        }
    }
}
