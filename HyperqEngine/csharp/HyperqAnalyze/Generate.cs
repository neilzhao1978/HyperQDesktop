using System;
using System.Collections.Generic;
using System.Linq;

namespace HyperqEngine
{
    /// <summary>Computed `_bsp` field: tokens are joined with a space (arrays) or a single value.</summary>
    internal sealed class Generated : Dictionary<string, List<string>>
    {
        public void Set(string key, IEnumerable<string> tokens) { this[key] = tokens.ToList(); }
        public void Set(string key, string token) { this[key] = new List<string> { token }; }
        public string Join(string key) { return string.Join(" ", this[key]); }

        public static IEnumerable<string> Tokens(IEnumerable<double> values)
        {
            return values.Select(N.G7);
        }
    }

    internal static class Leads
    {
        public const int Count = 12;
        public const int III = 2, AVF = 5;    // indices into Tags; III, aVR, aVL and aVF are derived from I and II
        public const int LimbCount = 6;        // I to aVF; V1 to V6 follow
        public static readonly string[] Tags = { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" };
    }

    /// <summary>Rest generator (Python: pyhq.bsp.rest.generate_rest).</summary>
    internal static class RestGenerator
    {
        private const int HfDataLen = 500;
        private const int LongAveLen = 375;
        private const int RestAnalysisCount = 6;
        private const int MaxDataLen = 360;                     // HRHandler's initial HR trend capacity (BaseDataHandler.MAX_DATA_LEN)
        public const double HqBorderline = 5.0;
        private const double FixedAgeCentre = 1.0;              // NewThreshold's centre with HQ_AGE_THRESHOLD off

        /// <summary>
        /// The age-corrected RAZ threshold for ICMIClassType (Rest analyzer LeadThreshold.LeadStatus).
        /// ageThreshold (HQ_AGE_THRESHOLD, off by default since 2026-12-03): the 共识标准 step, F221 (15) below F220 (50) years and the
        /// RAZ threshold from 50 on, never below the RAZ threshold (until 2026-12-03 the original analyzer's curve,
        /// 11.5 at exactly 50); off: the curve centred at 1 year (the analyzer from 2026-08-16 to 2026-11-25), the
        /// RAZ threshold from age 2.
        /// </summary>
        private static double NewThreshold(double razThr, int age, bool ageThreshold, IDictionary<int, double> F)
        {
            double ageSlope = N.F(F[Param.RazAgeSlope]), youngThreshold = N.F(F[Param.RazYoungThreshold]);
            double razThreshold = N.F(razThr);
            if (ageThreshold)
            {
                return N.F(age) < N.F(F[Param.RazAgeCenter]) ? Math.Max(youngThreshold, razThreshold) : razThreshold;
            }
            double ageOffset = FixedAgeCentre;
            double expTerm = N.F(N.Exp(N.F(ageSlope * N.F(ageOffset - N.F(age)))));
            double threshold = N.F(youngThreshold - N.F(N.F(youngThreshold - razThreshold) / N.F(1.0 + expTerm)));
            return Math.Max(threshold, razThreshold);
        }

        /// <summary>ICMIClassType: 1 at or above the threshold, 2 at or above the borderline, else 0.</summary>
        private static int ClassType(double rel, double threshold, double borderline)
        {
            double value = double.IsNaN(rel) ? double.NaN : N.F(rel);
            return value >= threshold ? 1 : value >= borderline ? 2 : 0;
        }

        /// <summary>
        /// history: the RestTestHistory values. BSPAppSettings.SetPropertyToEngine sends HQ_RAZ_THRESHOLD, HQ_MAX_QRS and
        /// FILTER_POWERLINE to engine parameters 212, 53 and 3; the defaults (8, 200, 50) equal the parameter snapshot.
        /// </summary>
        public static Generated Generate(float[][] data, double energyFactor, int age, IDictionary<string, double> history, bool ageThreshold)
        {
            double razThr = history["RazThreshlod"];
            Dictionary<int, double> F0 = Fixtures.LoadFields(Fixtures.RestParams);
            Constants K = Fixtures.Constants(F0, false);
            var F = new Dictionary<int, double>(F0);
            F[Param.Gain] = energyFactor;
            F[Param.RazThreshold] = N.F(razThr);
            F[Param.MaxQrsWidth] = N.F(history["maxQRS"]);
            F[Param.PowerLineFreq] = N.F(history["PowerLine"]);
            Engine engine = Engine.Build(F, false, false);
            int beatLength = (int)F[Param.BeatLength];
            var blockAvgs = new List<double[]>[Leads.Count];       // per lead: each block's average beat
            var beatCounts = new List<int>[Leads.Count];           // per lead: beats in that average
            for (int lead = 0; lead < Leads.Count; lead++) { blockAvgs[lead] = new List<double[]>(); beatCounts[lead] = new List<int>(); }
            var longAve = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++) longAve[lead] = new double[LongAveLen];
            int roiConfirmed = 0, blocksSinceSample = 0, sampleCount = 0, blockCount = 0;
            var hrList = new List<double>();                       // HRHandler.AddData: one heart rate per block, 0 = none
            var noisyList = new List<double>();
            foreach (BlockOut block in engine.Run(data))
            {
                blockCount++;
                hrList.Add(block.HasSegs ? block.Hr : 0.0);
                noisyList.Add(block.HasSegs ? block.NoisyHr : 0.0);
                for (int lead = 0; lead < Leads.Count; lead++)
                {
                    if (block.HasSegs)
                    {
                        blockAvgs[lead].Add(block.Segs[lead].Cur);
                        beatCounts[lead].Add(block.Segs[lead].CurCount);
                        longAve[lead] = (double[])block.Segs[lead].LongA.Clone();
                    }
                    else
                    {
                        blockAvgs[lead].Add(new double[beatLength]);
                        beatCounts[lead].Add(0);
                    }
                }
                // HQHandler.AddData sample counter
                if (roiConfirmed != 1) roiConfirmed = engine.RoiOk ? 1 : 0;
                if (roiConfirmed == 1 && blocksSinceSample >= RestAnalysisCount) { blocksSinceSample = 0; sampleCount++; }
                blocksSinceSample++;
            }
            int preR = (int)F[Param.PreR];                        // samples before the R wave in an average beat
            int qrsPos1 = 0, qrsPos2 = 0;
            if (engine.Roi0 != 0 || engine.Roi1 != 0) { qrsPos1 = engine.Roi0 - preR; qrsPos2 = engine.Roi1 - preR; }
            var leadResults = new List<RestLeadResult>();
            if (blockCount > 0)
                using (Profile.Stage("rest ICMI per lead"))
                for (int lead = 0; lead < Leads.Count; lead++)
                {
                    double[] avgBeat = Icmi.BuildAvgSignal(blockAvgs[lead], beatCounts[lead], beatLength, Math.Min((int)F[Param.AverageBBlocks], BuildLeadData.MaxWindowBlocks));
                    leadResults.Add(Icmi.CalcLead(avgBeat, engine.Roi0, engine.Roi1, F, K));
                }
            int edgeTrim = (int)F[Param.EnvelopeTrimMs];
            int envStart = engine.Roi0 + edgeTrim - 1, envLen = engine.Roi1 - engine.Roi0 + 1 - edgeTrim * 2;
            var hfAll = new List<double>();
            var envAll = new List<double>();
            var minNoise = new List<string>();
            foreach (RestLeadResult result in leadResults)
            {
                if (!result.Valid)
                {
                    hfAll.AddRange(Arr.Filled(HfDataLen, double.NaN));
                    envAll.AddRange(Arr.Filled(HfDataLen, double.NaN));
                }
                else
                {
                    var hf = new double[HfDataLen];
                    Array.Copy(result.Hf, hf, Math.Min(HfDataLen, result.Hf.Length));
                    var env = new double[HfDataLen];
                    double[] envelopeInRoi = Arr.Slice(result.Env, envStart, envStart + envLen);
                    Array.Copy(envelopeInRoi, env, Math.Min(envelopeInRoi.Length, HfDataLen));
                    hfAll.AddRange(hf);
                    envAll.AddRange(env);
                }
                minNoise.Add(double.IsNaN(result.RelPct) ? "-1" : "0");
            }
            double[] razPerLead = leadResults.Select(r => r.RelPct).ToArray();
            double classThreshold = NewThreshold(razThr, age, ageThreshold, F);
            var g = new Generated();
            g.Set("AnalysisTestInfo.QRSPos1", N.Int(qrsPos1));
            g.Set("AnalysisTestInfo.QRSPos2", N.Int(qrsPos2));
            g.Set("RestHQData.ECGHFData", Generated.Tokens(hfAll));
            g.Set("RestHQData.EnvelopeData", Generated.Tokens(envAll));
            g.Set("RestHQData.RAZData", Enumerable.Repeat("0", Leads.Count * HfDataLen));
            g.Set("RestHQData.NumOfSamples", N.Int(sampleCount));
            g.Set("RestHQData.ICMIRelData", Generated.Tokens(razPerLead));
            g.Set("RestHQData.ICMIAbsData", Generated.Tokens(leadResults.Select(r => r.Abs)));
            g.Set("RestHQData.ICMINoiseData", Generated.Tokens(leadResults.Select(r => r.Noise)));
            g.Set("RestHQData.ICMIMinNoiseIndx", minNoise);
            g.Set("RestHQData.ICMIClassType", razPerLead.Select(v => N.Int(ClassType(v, classThreshold, HqBorderline))));
            g.Set("RestHQData.ICMIDiagCode", N.Int(Icmi.GetDiag(razPerLead, engine.Roi0, engine.Roi1, age, F)));
            // HRTrend (the Rest analyzer writes it since 2026-11-29): as the Stress generator, one sample per block plus
            // the HRHandler's initial count of 1. Capacity MaxDataLen, doubled as HRHandler.AddData does should a
            // recording have more blocks (over an hour).
            int hrCapacity = MaxDataLen;
            while (hrCapacity < blockCount) hrCapacity *= 2;
            g.Set("HRTrend.NumOfSamples", N.Int(blockCount + 1));
            g.Set("HRTrend.ValData", Generated.Tokens(StressGenerator.PadNaN(hrList.Select(v => v == 0 ? double.NaN : v), hrCapacity)));
            g.Set("HRTrend.NoisyData", Generated.Tokens(StressGenerator.PadNaN(noisyList.Select(v => v == 0 ? double.NaN : v), hrCapacity)));
            g.Set("LongAveECGData.Segment", "0");
            g.Set("LongAveECGData.Data", Generated.Tokens(longAve.SelectMany(a => a)));
            g.Set("LeadResult.Name", Leads.Tags);
            g.Set("LeadResult.RAZ", razPerLead.Select(v => N.G7(double.IsNaN(v) ? double.NaN : N.F(N.RoundHalfEven2(N.F(v))))));
            return g;
        }
    }

    /// <summary>Stress generator (Python: pyhq.bsp.stress.generate_stress + leadresult + exercise).</summary>
    internal static class StressGenerator
    {
        private const int HqBufLen = 500;
        private const int LongAveLen = 375;
        private const int MaxDataLen = 360;
        private const int MapDataSize = 22500;
        private const int BlocksPerObject = 30;
        private const int MaxPlausibleAge = 150;      // an older age is taken as unknown (MPHR = 220)

        // StressTestHistory value → the engine parameter it feeds (BSPAppSettings.SetPropertyToEngine).
        private static readonly KeyValuePair<string, int>[] HistoryToParam =
        {
            new KeyValuePair<string, int>("OnSet", Param.TimeFrameStartShift),
            new KeyValuePair<string, int>("OffSet", Param.TimeFrameEndShift),
            new KeyValuePair<string, int>("MaxQRS", Param.MaxQrsWidth),
            new KeyValuePair<string, int>("RelReduction", Param.MinRelReduction),
            new KeyValuePair<string, int>("AbsReduction", Param.MinAbsReduction),
            new KeyValuePair<string, int>("MinPosLeads", Param.MinPositiveLeadsStress),
            new KeyValuePair<string, int>("MinValidLeads", Param.MinValidLeadsStress),
            new KeyValuePair<string, int>("PowerLineFilter", Param.PowerLineFreq)
        };

        public static Dictionary<int, double> StressParams(IDictionary<string, double> history, double energyFactor)
        {
            Dictionary<int, double> F = Fixtures.LoadFields(Fixtures.StressParams);
            F[Param.Gain] = energyFactor;
            foreach (var kv in HistoryToParam)
            {
                double v;
                if (history.TryGetValue(kv.Key, out v)) F[kv.Value] = v;
            }
            F[Param.AdjLowHrAlg] = 1.0;
            return F;
        }

        public static Generated Generate(float[][] data, double energyFactor, int age, int startStress, int startRecovery,
                                         IDictionary<string, double> history, out int code, out int[] status)
        {
            Dictionary<int, double> F = StressParams(history, energyFactor);
            Constants K = Fixtures.Constants(F, true);
            Engine engine = Engine.Build(F, true, true);
            int beatLength = (int)F[Param.BeatLength];
            int preR = (int)F[Param.PreR];                        // samples before the R wave in an average beat
            var blockAvgs = new List<double[]>[Leads.Count];       // per lead: each block's average beat
            var beatCounts = new List<int>[Leads.Count];           // per lead: beats in that average
            for (int lead = 0; lead < Leads.Count; lead++) { blockAvgs[lead] = new List<double[]>(); beatCounts[lead] = new List<int>(); }
            var hrList = new List<double>();
            var noisyList = new List<double>();
            var longAve = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++) longAve[lead] = new double[LongAveLen];
            int mapRowShift = (int)Math.Floor(F[Param.AverageBBlocks] / 2.0);   // a block's HQ envelope is drawn this many rows back
            int mapRowWidth = 1;                              // samples per map row = the QRS window width, once known
            var hqMaps = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++) hqMaps[lead] = Arr.Filled(MapDataSize, double.NaN);
            var hqBuf = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++) hqBuf[lead] = new double[HqBufLen];
            bool qrsReady = false;
            int[] qrs = { 0, 0 };
            int blockCount = 0;
            foreach (BlockOut block in engine.Run(data))
            {
                int blockIndex = block.Block;
                for (int lead = 0; lead < Leads.Count; lead++)
                {
                    if (block.HasSegs)
                    {
                        blockAvgs[lead].Add(block.Segs[lead].Cur);
                        beatCounts[lead].Add(block.Segs[lead].CurCount);
                        longAve[lead] = (double[])block.Segs[lead].LongA.Clone();
                    }
                    else
                    {
                        blockAvgs[lead].Add(new double[beatLength]);
                        beatCounts[lead].Add(0);
                    }
                }
                hrList.Add(block.HasSegs ? block.Hr : 0.0);
                noisyList.Add(block.HasSegs ? block.NoisyHr : 0.0);
                if (block.HasHq)
                {
                    for (int lead = 0; lead < Leads.Count; lead++)
                    {
                        double[] hq = block.Hq[lead];
                        if (hq != null && hq.Length > 0) Array.Copy(hq, hqBuf[lead], Math.Min(hq.Length, HqBufLen));
                        else hqBuf[lead] = Arr.Filled(HqBufLen, double.NaN);
                    }
                }
                // HQHandler.AddData map data
                if (mapRowWidth == 1 && qrsReady) mapRowWidth = Math.Max(1, qrs[1] - qrs[0]);
                if (mapRowWidth > 1)
                {
                    int mapRow = blockIndex - mapRowShift;
                    for (int lead = 0; lead < Leads.Count; lead++)
                    {
                        double[] map = hqMaps[lead];
                        for (int i = 0; i < mapRowWidth; i++)
                        {
                            if (mapRow > 0) map[mapRow * mapRowWidth + i] = hqBuf[lead][i];
                            map[blockIndex * mapRowWidth + i] = double.NaN;
                        }
                    }
                }
                // HQHandler.GetEngineQRSPosition: until GetRelROI returns 1, every block copies its output into
                // AnalysisTestInfo.QRSPos1/2, also the ST fallback window (return value -1); 0 leaves them unchanged.
                if (!qrsReady && (engine.RoiOk || engine.RoiStOk))
                {
                    qrsReady = engine.RoiOk;
                    qrs = new[] { engine.Roi0 - preR, engine.Roi1 - preR };
                }
                blockCount = blockIndex + 1;
            }

            // RecalcDataNoiseRedAlg
            int sampleCount = blockCount + 1;
            int paddedBlockCount = (blockCount + BlocksPerObject - 1) / BlocksPerObject * BlocksPerObject;
            int roiStart = qrs[0] < 0 ? qrs[0] + preR : qrs[0];
            int roiEnd = qrs[0] < 0 ? qrs[1] + preR : qrs[1];
            var rms = new double[Leads.Count][];
            var noise = new double[Leads.Count][];
            using (Profile.Stage("stress HQ trend per lead"))
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                var leadAvgs = new List<double[]>(blockAvgs[lead]);
                var leadCounts = new List<int>(beatCounts[lead]);
                for (int i = blockCount; i < paddedBlockCount; i++) { leadAvgs.Add(new double[beatLength]); leadCounts.Add(0); }
                IcmiStress.Seg[] segs = IcmiStress.Calculate(leadAvgs, leadCounts, roiStart, roiEnd, F, K);
                rms[lead] = Arr.Filled(sampleCount, double.NaN);
                noise[lead] = Arr.Filled(sampleCount, double.NaN);
                for (int i = 0; i < Math.Min(sampleCount, segs.Length); i++) { rms[lead][i] = segs[i].Rms; noise[lead][i] = segs[i].Noise; }
            }
            double[] noisy = noisyList.Select(v => v == 0 ? double.NaN : v).ToArray();
            double[] hrIn = noisy.Concat(new[] { double.NaN }).ToArray();

            // LeadResultHandler (from_trends)
            int ageUsed = Math.Max(0, age);
            if (ageUsed > MaxPlausibleAge) ageUsed = 0;
            var rcq = new Rcq(F);
            using (Profile.Stage("RCQ")) rcq.Recalc(rms, noise, hrIn, qrs, startStress, startRecovery, Units.MphrBase - ageUsed);
            code = rcq.Code;
            status = (int[])rcq.Status.Clone();
            var signalQuality = new double[Leads.Count];
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                int nanCount = rms[lead].Count(double.IsNaN);
                double quality = (double)(float)((double)1.0f - (double)(float)((double)(float)nanCount / (double)(float)sampleCount));
                signalQuality[lead] = N.RoundHalfEven2(quality);
            }
            double[] relPercent = rcq.Rel.Select(v => double.IsNaN(v) ? 0.0 : N.F(N.F(v) * Units.Percent)).ToArray();

                        ExerciseEcg exercise = ExerciseEcg.Calculate(blockAvgs[Leads.AVF], beatCounts[Leads.AVF], hrList, startStress, startRecovery);

            var g = new Generated();
            g.Set("AnalysisTestInfo.QRSPos1", N.Int(qrs[0]));
            g.Set("AnalysisTestInfo.QRSPos2", N.Int(qrs[1]));
            g.Set("HQTrend.ValData", Generated.Tokens(Interleave(rms, MaxDataLen)));
            g.Set("HQTrend.NoiseLevelData", Generated.Tokens(Interleave(noise, MaxDataLen)));
            g.Set("HQTrend.NumOfSamples", N.Int(sampleCount));
            for (int lead = 0; lead < Leads.Count; lead++) g.Set("HQTrend.MapData" + Leads.Tags[lead], Generated.Tokens(hqMaps[lead]));
            g.Set("HQTrend.MapDataNumSamples", N.Int(blockCount));
            g.Set("HRTrend.NumOfSamples", N.Int(sampleCount));
            g.Set("HRTrend.ValData", Generated.Tokens(PadNaN(hrList.Select(v => v == 0 ? double.NaN : v), MaxDataLen)));
            g.Set("HRTrend.NoisyData", Generated.Tokens(PadNaN(noisy, MaxDataLen)));
            g.Set("LongAveECGData.Segment", "0");
            g.Set("LongAveECGData.Data", Generated.Tokens(longAve.SelectMany(x => x)));
            g.Set("LeadResult.Name", Leads.Tags);
            g.Set("LeadResult.SignalQuality", Generated.Tokens(signalQuality));
            g.Set("LeadResult.AbsDecrease", Generated.Tokens(rcq.Diff));
            g.Set("LeadResult.RelDecrease", Generated.Tokens(relPercent));
            g.Set("ExerciseEcg.preExerciseEcg", Generated.Tokens(exercise.Pre));
            g.Set("ExerciseEcg.intraExerciseEcg", Generated.Tokens(exercise.Intra));
            g.Set("ExerciseEcg.postExerciseEcg", Generated.Tokens(exercise.Post));
            return g;
        }

        /// <summary>[lead][time] → one array ordered time by time, 12 leads per time point, <paramref name="capacityRows"/> rows.</summary>
        private static double[] Interleave(double[][] perLead, int capacityRows)
        {
            var interleaved = new double[Leads.Count * capacityRows];
            for (int lead = 0; lead < perLead.Length; lead++)
                for (int i = 0; i < perLead[lead].Length; i++) interleaved[i * Leads.Count + lead] = perLead[lead][i];
            return interleaved;
        }

        internal static double[] PadNaN(IEnumerable<double> values, int length)
        {
            double[] padded = Arr.Filled(length, double.NaN);
            int i = 0;
            foreach (double v in values)
            {
                if (i >= length) break;
                padded[i++] = v;
            }
            return padded;
        }
    }

    /// <summary>
    /// <c>ExerciseEcgHandler.calculate_excercise_ecg_parameters</c> (Python: pyhq.exact.exercise): three average beats
    /// of one lead for the report: before exercise, around the peak HR, and in recovery (see Post below).
    /// </summary>
    internal sealed class ExerciseEcg
    {
        private const int BlocksPerObject = 30;       // the trend buffers grow in steps of 30 blocks
        private const int PeakBlocks = 5;             // Intra: the blocks around the peak HR averaged
        private const int MinRecoveryBlocks = 3;      // Post: recovery blocks needed
        private const float MinPlausibleHr = 40.0f, MaxPlausibleHr = 220.0f;   // bpm
        private const int TemplateLength = 500;
        private const int MaxDataLen = 360;
        public double[] Pre = new double[TemplateLength], Intra = new double[TemplateLength], Post = new double[TemplateLength];

        public static ExerciseEcg Calculate(List<double[]> leadAvgs, List<int> leadCounts, List<double> hr, int startStress, int startRecovery)
        {
            int blockCount = leadCounts.Count;
            int paddedBlockCount = (blockCount + BlocksPerObject - 1) / BlocksPerObject * BlocksPerObject;
            var templates = new List<float[]>();
            foreach (double[] blockAvg in leadAvgs)
            {
                var template = new float[TemplateLength];
                for (int i = 0; i < Math.Min(TemplateLength, blockAvg.Length); i++) template[i] = (float)blockAvg[i];
                templates.Add(template);
            }
            for (int i = blockCount; i < paddedBlockCount; i++) templates.Add(new float[TemplateLength]);
            var counts = new List<int>(leadCounts);
            for (int i = blockCount; i < paddedBlockCount; i++) counts.Add(0);
            var hrValues = new float[Math.Max(MaxDataLen, blockCount)];
            for (int i = 0; i < hrValues.Length; i++) hrValues[i] = float.NaN;
            for (int i = 0; i < blockCount; i++) hrValues[i] = hr[i] == 0 ? float.NaN : (float)hr[i];
            var result = new ExerciseEcg();
            Func<IEnumerable<int>, double[]> average = blocks =>
            {
                var sum = new float[TemplateLength];
                int divisor = 0;
                foreach (int i in blocks)
                {
                    if (i < 0 || i >= counts.Count) throw new IndexOutOfRangeException();
                    if (counts[i] > 0)
                    {
                        float[] template = templates[i];
                        for (int t = 0; t < TemplateLength; t++) sum[t] = (float)((double)sum[t] + template[t]);
                        divisor += TemplateLength;
                    }
                }
                if (divisor == 0) return null;
                double divisorF = (float)divisor;
                return sum.Select(v => (double)(float)(v / divisorF)).ToArray();
            };
            try
            {
                double[] avg = average(Enumerable.Range(0, Math.Max(0, N.PyRound(1.0 * startStress / Units.BlockSeconds))));
                if (avg != null) result.Pre = avg;
                int hrCount = hrValues.Length;
                float peakHr = hrValues[0];
                int peakBlock = 0;
                for (int i = 0; i < hrCount; i++)
                    if (!float.IsNaN(hrValues[i]) && hrValues[i] > peakHr) { peakHr = hrValues[i]; peakBlock = i; }
                avg = average(Enumerable.Range(peakBlock - PeakBlocks / 2, PeakBlocks));
                if (avg != null) result.Intra = avg;
                int recoveryBlock = Math.Max(0, N.PyRound(1.0 * startRecovery / Units.BlockSeconds));
                if (hrCount - recoveryBlock < MinRecoveryBlocks) return result;
                if (recoveryBlock >= hrCount) throw new IndexOutOfRangeException();
                // The original picks the last block in recovery with a plausible HR (40-220), not the lowest: once
                // postHr holds a number the comparison is always true (and if the recovery-start HR is NaN, no
                // block is picked and block 0 is used). Kept as is for identical output.
                float postHr = hrValues[recoveryBlock];
                int postBlock = 0;
                for (int i = recoveryBlock + 1; i < hrCount; i++)
                {
                    float h = hrValues[i];
                    if (!float.IsNaN(h) && MinPlausibleHr <= h && h <= MaxPlausibleHr && recoveryBlock != 0 && (!float.IsNaN(postHr) || h < postHr))
                    {
                        postHr = h;
                        postBlock = i;
                    }
                }
                if (postBlock >= templates.Count) throw new IndexOutOfRangeException();
                result.Post = templates[postBlock].Select(v => (double)v).ToArray();
            }
            catch (IndexOutOfRangeException)
            {
                // the product swallows the exception: sections already written stay, the rest stay zero
            }
            return result;
        }
    }
}
