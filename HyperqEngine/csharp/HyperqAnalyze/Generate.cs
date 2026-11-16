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
        public static readonly string[] Tags = { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" };
    }

    /// <summary>Rest generator (Python: pyhq.bsp.rest.generate_rest).</summary>
    internal static class RestGenerator
    {
        private const int HfDataLen = 500;
        private const int LongAveLen = 375;
        private const int RestAnalysisCount = 6;
        public const double HqBorderline = 5.0;

        private static double NewThreshold(double razThr, int age, IDictionary<int, double> F)
        {
            double num = N.F(F[222]), num2 = N.F(F[221]), num3 = 1.0;
            double rt = N.F(razThr);
            double e = N.F(N.Exp(N.F(num * N.F(num3 - N.F(age)))));
            double v = N.F(num2 - N.F(N.F(num2 - rt) / N.F(1.0 + e)));
            return Math.Max(v, rt);
        }

        private static int ClassType(double rel, double thr, double borderline)
        {
            double v = double.IsNaN(rel) ? double.NaN : N.F(rel);
            return v >= thr ? 1 : v >= borderline ? 2 : 0;
        }

        /// <summary>
        /// history: the RestTestHistory values. BSPAppSettings.SetPropertyToEngine sends HQ_RAZ_THRESHOLD, HQ_MAX_QRS and
        /// FILTER_POWERLINE to engine parameters 212, 53 and 3; the defaults (8, 200, 50) equal the parameter snapshot.
        /// </summary>
        public static Generated Generate(float[][] data, double energyFactor, int age, IDictionary<string, double> history)
        {
            double razThr = history["RazThreshlod"];
            Dictionary<int, double> F0 = Fixtures.LoadFields(Fixtures.RestParams);
            Constants K = Fixtures.Constants(F0, false);
            var F = new Dictionary<int, double>(F0);
            F[4] = energyFactor;
            F[212] = N.F(razThr);
            F[53] = N.F(history["maxQRS"]);
            F[3] = N.F(history["PowerLine"]);
            Engine eng = Engine.Build(F, false, false);
            int beat = (int)F[14];
            var curs = new List<double[]>[12];
            var cnts = new List<int>[12];
            for (int l = 0; l < 12; l++) { curs[l] = new List<double[]>(); cnts[l] = new List<int>(); }
            var longAve = new double[12][];
            for (int l = 0; l < 12; l++) longAve[l] = new double[LongAveLen];
            int lastQrs = 0, count = 0, numVals = 0, nBlocks = 0;
            foreach (BlockOut o in eng.Run(data))
            {
                nBlocks++;
                for (int l = 0; l < 12; l++)
                {
                    if (o.HasSegs)
                    {
                        curs[l].Add(o.Segs[l].Cur);
                        cnts[l].Add(o.Segs[l].CurCount);
                        longAve[l] = (double[])o.Segs[l].LongA.Clone();
                    }
                    else
                    {
                        curs[l].Add(new double[beat]);
                        cnts[l].Add(0);
                    }
                }
                // HQHandler.AddData sample counter
                if (lastQrs != 1) lastQrs = eng.RoiOk ? 1 : 0;
                if (lastQrs == 1 && count >= RestAnalysisCount) { count = 0; numVals++; }
                count++;
            }
            int f15 = (int)F[15];
            int q0 = 0, q1 = 0;
            if (eng.Roi0 != 0 || eng.Roi1 != 0) { q0 = eng.Roi0 - f15; q1 = eng.Roi1 - f15; }
            var res = new List<RestLeadResult>();
            if (nBlocks > 0)
                for (int l = 0; l < 12; l++)
                {
                    double[] avg = Icmi.BuildAvgSignal(curs[l], cnts[l], beat, Math.Min((int)F[41], 59));
                    res.Add(Icmi.CalcLead(avg, eng.Roi0, eng.Roi1, F, K));
                }
            int off = (int)F[208];
            int envStart = eng.Roi0 + off - 1, envLen = eng.Roi1 - eng.Roi0 + 1 - off * 2;
            var hfAll = new List<double>();
            var envAll = new List<double>();
            var minNoise = new List<string>();
            foreach (RestLeadResult r in res)
            {
                if (!r.Valid)
                {
                    hfAll.AddRange(Arr.Filled(HfDataLen, double.NaN));
                    envAll.AddRange(Arr.Filled(HfDataLen, double.NaN));
                }
                else
                {
                    var hf = new double[HfDataLen];
                    Array.Copy(r.Hf, hf, Math.Min(HfDataLen, r.Hf.Length));
                    var env = new double[HfDataLen];
                    double[] seg = Arr.Slice(r.Env, envStart, envStart + envLen);
                    Array.Copy(seg, env, Math.Min(seg.Length, HfDataLen));
                    hfAll.AddRange(hf);
                    envAll.AddRange(env);
                }
                minNoise.Add(double.IsNaN(r.RelPct) ? "-1" : "0");
            }
            double[] rels = res.Select(r => r.RelPct).ToArray();
            double thr = NewThreshold(razThr, age, F);
            var g = new Generated();
            g.Set("AnalysisTestInfo.QRSPos1", N.Int(q0));
            g.Set("AnalysisTestInfo.QRSPos2", N.Int(q1));
            g.Set("RestHQData.ECGHFData", Generated.Tokens(hfAll));
            g.Set("RestHQData.EnvelopeData", Generated.Tokens(envAll));
            g.Set("RestHQData.RAZData", Enumerable.Repeat("0", 12 * HfDataLen));
            g.Set("RestHQData.NumOfSamples", N.Int(numVals));
            g.Set("RestHQData.ICMIRelData", Generated.Tokens(rels));
            g.Set("RestHQData.ICMIAbsData", Generated.Tokens(res.Select(r => r.Abs)));
            g.Set("RestHQData.ICMINoiseData", Generated.Tokens(res.Select(r => r.Noise)));
            g.Set("RestHQData.ICMIMinNoiseIndx", minNoise);
            g.Set("RestHQData.ICMIClassType", rels.Select(v => N.Int(ClassType(v, thr, HqBorderline))));
            g.Set("RestHQData.ICMIDiagCode", N.Int(Icmi.GetDiag(rels, eng.Roi0, eng.Roi1, age, F)));
            g.Set("LongAveECGData.Segment", "0");
            g.Set("LongAveECGData.Data", Generated.Tokens(longAve.SelectMany(a => a)));
            g.Set("LeadResult.Name", Leads.Tags);
            g.Set("LeadResult.RAZ", rels.Select(v => N.G7(double.IsNaN(v) ? double.NaN : N.F(N.RoundHalfEven2(N.F(v))))));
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

        private static readonly KeyValuePair<string, int>[] HistoryToParam =
        {
            new KeyValuePair<string, int>("OnSet", 51), new KeyValuePair<string, int>("OffSet", 52),
            new KeyValuePair<string, int>("MaxQRS", 53), new KeyValuePair<string, int>("RelReduction", 62),
            new KeyValuePair<string, int>("AbsReduction", 63), new KeyValuePair<string, int>("MinPosLeads", 64),
            new KeyValuePair<string, int>("MinValidLeads", 66), new KeyValuePair<string, int>("PowerLineFilter", 3)
        };

        public static Dictionary<int, double> StressParams(IDictionary<string, double> history, double energyFactor)
        {
            Dictionary<int, double> F = Fixtures.LoadFields(Fixtures.StressParams);
            F[4] = energyFactor;
            foreach (var kv in HistoryToParam)
            {
                double v;
                if (history.TryGetValue(kv.Key, out v)) F[kv.Value] = v;
            }
            F[67] = 1.0;
            return F;
        }

        public static Generated Generate(float[][] data, double energyFactor, int age, int startStress, int startRecovery,
                                         IDictionary<string, double> history, out int code, out int[] status)
        {
            Dictionary<int, double> F = StressParams(history, energyFactor);
            Constants K = Fixtures.Constants(F, true);
            Engine eng = Engine.Build(F, true, true);
            int beat = (int)F[14];
            int f15 = (int)F[15];
            var curs = new List<double[]>[12];
            var cnts = new List<int>[12];
            for (int l = 0; l < 12; l++) { curs[l] = new List<double[]>(); cnts[l] = new List<int>(); }
            var hrList = new List<double>();
            var noisyList = new List<double>();
            var longAve = new double[12][];
            for (int l = 0; l < 12; l++) longAve[l] = new double[LongAveLen];
            int shift = (int)Math.Floor(F[41] / 2.0);
            int dur = 1;
            var maps = new double[12][];
            for (int l = 0; l < 12; l++) maps[l] = Arr.Filled(MapDataSize, double.NaN);
            var hqBuf = new double[12][];
            for (int l = 0; l < 12; l++) hqBuf[l] = new double[HqBufLen];
            bool qrsReady = false;
            int[] qrs = { 0, 0 };
            int nBlocks = 0;
            foreach (BlockOut o in eng.Run(data))
            {
                int k = o.Block;
                for (int l = 0; l < 12; l++)
                {
                    if (o.HasSegs)
                    {
                        curs[l].Add(o.Segs[l].Cur);
                        cnts[l].Add(o.Segs[l].CurCount);
                        longAve[l] = (double[])o.Segs[l].LongA.Clone();
                    }
                    else
                    {
                        curs[l].Add(new double[beat]);
                        cnts[l].Add(0);
                    }
                }
                hrList.Add(o.HasSegs ? o.Hr : 0.0);
                noisyList.Add(o.HasSegs ? o.NoisyHr : 0.0);
                if (o.HasHq)
                {
                    for (int l = 0; l < 12; l++)
                    {
                        double[] h = o.Hq[l];
                        if (h != null && h.Length > 0) Array.Copy(h, hqBuf[l], Math.Min(h.Length, HqBufLen));
                        else hqBuf[l] = Arr.Filled(HqBufLen, double.NaN);
                    }
                }
                // HQHandler.AddData map data
                if (dur == 1 && qrsReady) dur = Math.Max(1, qrs[1] - qrs[0]);
                if (dur > 1)
                {
                    int row = k - shift;
                    for (int l = 0; l < 12; l++)
                    {
                        double[] m = maps[l];
                        for (int i = 0; i < dur; i++)
                        {
                            if (row > 0) m[row * dur + i] = hqBuf[l][i];
                            m[k * dur + i] = double.NaN;
                        }
                    }
                }
                // HQHandler.GetEngineQRSPosition: until GetRelROI returns 1, every block copies its output into
                // AnalysisTestInfo.QRSPos1/2, also the ST fallback window (return value -1); 0 leaves them unchanged.
                if (!qrsReady && (eng.RoiOk || eng.RoiStOk))
                {
                    qrsReady = eng.RoiOk;
                    qrs = new[] { eng.Roi0 - f15, eng.Roi1 - f15 };
                }
                nBlocks = k + 1;
            }

            // RecalcDataNoiseRedAlg
            int nVals = nBlocks + 1;
            int padded = (nBlocks + BlocksPerObject - 1) / BlocksPerObject * BlocksPerObject;
            int r0 = qrs[0] < 0 ? qrs[0] + f15 : qrs[0];
            int r1 = qrs[0] < 0 ? qrs[1] + f15 : qrs[1];
            var rms = new double[12][];
            var noise = new double[12][];
            for (int l = 0; l < 12; l++)
            {
                var c = new List<double[]>(curs[l]);
                var n = new List<int>(cnts[l]);
                for (int i = nBlocks; i < padded; i++) { c.Add(new double[beat]); n.Add(0); }
                IcmiStress.Seg[] segs = IcmiStress.Calculate(c, n, r0, r1, F, K);
                rms[l] = Arr.Filled(nVals, double.NaN);
                noise[l] = Arr.Filled(nVals, double.NaN);
                for (int i = 0; i < Math.Min(nVals, segs.Length); i++) { rms[l][i] = segs[i].Rms; noise[l][i] = segs[i].Noise; }
            }
            double[] noisy = noisyList.Select(v => v == 0 ? double.NaN : v).ToArray();
            double[] hrIn = noisy.Concat(new[] { double.NaN }).ToArray();

            // LeadResultHandler (from_trends)
            int a = Math.Max(0, age);
            if (a > 150) a = 0;
            var rcq = new Rcq(F);
            rcq.Recalc(rms, noise, hrIn, qrs, startStress, startRecovery, 220 - a);
            code = rcq.Code;
            status = (int[])rcq.Status.Clone();
            var sq = new double[12];
            for (int l = 0; l < 12; l++)
            {
                int cnt = rms[l].Count(double.IsNaN);
                double v = (double)(float)((double)1.0f - (double)(float)((double)(float)cnt / (double)(float)nVals));
                sq[l] = N.RoundHalfEven2(v);
            }
            double[] rel = rcq.Rel.Select(v => double.IsNaN(v) ? 0.0 : N.F(N.F(v) * 100.0)).ToArray();

            ExerciseEcg ex = ExerciseEcg.Calculate(curs[5], cnts[5], hrList, startStress, startRecovery);

            var g = new Generated();
            g.Set("AnalysisTestInfo.QRSPos1", N.Int(qrs[0]));
            g.Set("AnalysisTestInfo.QRSPos2", N.Int(qrs[1]));
            g.Set("HQTrend.ValData", Generated.Tokens(Interleave(rms, MaxDataLen)));
            g.Set("HQTrend.NoiseLevelData", Generated.Tokens(Interleave(noise, MaxDataLen)));
            g.Set("HQTrend.NumOfSamples", N.Int(nVals));
            for (int l = 0; l < 12; l++) g.Set("HQTrend.MapData" + Leads.Tags[l], Generated.Tokens(maps[l]));
            g.Set("HQTrend.MapDataNumSamples", N.Int(nBlocks));
            g.Set("HRTrend.NumOfSamples", N.Int(nVals));
            g.Set("HRTrend.ValData", Generated.Tokens(PadNaN(hrList.Select(v => v == 0 ? double.NaN : v), MaxDataLen)));
            g.Set("HRTrend.NoisyData", Generated.Tokens(PadNaN(noisy, MaxDataLen)));
            g.Set("LongAveECGData.Segment", "0");
            g.Set("LongAveECGData.Data", Generated.Tokens(longAve.SelectMany(x => x)));
            g.Set("LeadResult.Name", Leads.Tags);
            g.Set("LeadResult.SignalQuality", Generated.Tokens(sq));
            g.Set("LeadResult.AbsDecrease", Generated.Tokens(rcq.Diff));
            g.Set("LeadResult.RelDecrease", Generated.Tokens(rel));
            g.Set("ExerciseEcg.preExerciseEcg", Generated.Tokens(ex.Pre));
            g.Set("ExerciseEcg.intraExerciseEcg", Generated.Tokens(ex.Intra));
            g.Set("ExerciseEcg.postExerciseEcg", Generated.Tokens(ex.Post));
            return g;
        }

        private static double[] Interleave(double[][] perLead, int capacityRows)
        {
            var o = new double[12 * capacityRows];
            for (int l = 0; l < perLead.Length; l++)
                for (int i = 0; i < perLead[l].Length; i++) o[i * 12 + l] = perLead[l][i];
            return o;
        }

        private static double[] PadNaN(IEnumerable<double> values, int length)
        {
            double[] o = Arr.Filled(length, double.NaN);
            int i = 0;
            foreach (double v in values)
            {
                if (i >= length) break;
                o[i++] = v;
            }
            return o;
        }
    }

    /// <summary><c>ExerciseEcgHandler.calculate_excercise_ecg_parameters</c> (Python: pyhq.exact.exercise).</summary>
    internal sealed class ExerciseEcg
    {
        private const int TemplateLength = 500;
        private const int MaxDataLen = 360;
        public double[] Pre = new double[TemplateLength], Intra = new double[TemplateLength], Post = new double[TemplateLength];

        public static ExerciseEcg Calculate(List<double[]> cur5, List<int> cnt5, List<double> hr, int startStress, int startRecovery)
        {
            int N0 = cnt5.Count;
            int num = (N0 + 29) / 30 * 30;
            var arr = new List<float[]>();
            foreach (double[] c in cur5)
            {
                var f = new float[TemplateLength];
                for (int i = 0; i < Math.Min(TemplateLength, c.Length); i++) f[i] = (float)c[i];
                arr.Add(f);
            }
            for (int i = N0; i < num; i++) arr.Add(new float[TemplateLength]);
            var cnt = new List<int>(cnt5);
            for (int i = N0; i < num; i++) cnt.Add(0);
            var val = new float[Math.Max(MaxDataLen, N0)];
            for (int i = 0; i < val.Length; i++) val[i] = float.NaN;
            for (int i = 0; i < N0; i++) val[i] = hr[i] == 0 ? float.NaN : (float)hr[i];
            var o = new ExerciseEcg();
            Func<IEnumerable<int>, double[]> avg = idx =>
            {
                var s = new float[TemplateLength];
                int k = 0;
                foreach (int i in idx)
                {
                    if (i < 0 || i >= cnt.Count) throw new IndexOutOfRangeException();
                    if (cnt[i] > 0)
                    {
                        float[] a = arr[i];
                        for (int t = 0; t < TemplateLength; t++) s[t] = (float)((double)s[t] + a[t]);
                        k += TemplateLength;
                    }
                }
                if (k == 0) return null;
                double kf = (float)k;
                return s.Select(v => (double)(float)(v / kf)).ToArray();
            };
            try
            {
                double[] r = avg(Enumerable.Range(0, Math.Max(0, N.PyRound(startStress / 10.0))));
                if (r != null) o.Pre = r;
                int n9 = val.Length;
                float mx = val[0];
                int i11 = 0;
                for (int i = 0; i < n9; i++)
                    if (!float.IsNaN(val[i]) && val[i] > mx) { mx = val[i]; i11 = i; }
                r = avg(Enumerable.Range(i11 - 2, 5));
                if (r != null) o.Intra = r;
                int i18 = Math.Max(0, N.PyRound(startRecovery / 10.0));
                if (n9 - i18 < 3) return o;
                if (i18 >= n9) throw new IndexOutOfRangeException();
                float v19 = val[i18];
                int i20 = 0;
                for (int i = i18 + 1; i < n9; i++)
                {
                    float h = val[i];
                    if (!float.IsNaN(h) && 40.0 <= h && h <= 220.0 && i18 != 0 && (!float.IsNaN(v19) || h < v19))
                    {
                        v19 = h;
                        i20 = i;
                    }
                }
                if (i20 >= arr.Count) throw new IndexOutOfRangeException();
                o.Post = arr[i20].Select(v => (double)v).ToArray();
            }
            catch (IndexOutOfRangeException)
            {
                // the product swallows the exception: sections already written stay, the rest stay zero
            }
            return o;
        }
    }
}
