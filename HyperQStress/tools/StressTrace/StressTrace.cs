// Drives the HyperQ engine (AlgorithmInterface.dll) the way the Stress analyzer does for an
// Edan HL7 aECG recording, prints every intermediate result, and re-computes the HF-QRS
// and RCQ stages independently to check doc\STRESS_ALGORITHM_SPEC.md against the engine.
// Section numbers in the output follow the spec's stages. Build with Build-StressTrace.ps1.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using AlgorithmInterface;

static class StressTrace
{
    static readonly string[] LEADS = { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" };
    const int FS = 1000, SEG = 10 * FS, AVE = 1000, BEAT = 500, PEAK = 200;
    static StreamWriter log;
    static void P(string f, params object[] a) { string s = string.Format(CultureInfo.InvariantCulture, f, a); Console.WriteLine(s); log.WriteLine(s); }

    static unsafe int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("usage: StressTrace <edan.xml> <outDir> [HQ_MAX_QRS, default 110]");
            return 1;
        }
        string xml = args[0];
        string outDir = Path.GetFullPath(args[1]);
        float maxQrsSetting = args.Length > 2 ? float.Parse(args[2], CultureInfo.InvariantCulture) : 110f;
        Directory.CreateDirectory(outDir);
        log = new StreamWriter(Path.Combine(outDir, "trace.txt"), false, new UTF8Encoding(false));

        // ---- Input (spec Section 2): read the recording exactly like DAQInterface.Edan.XmlFile + EdanMetaDataParser ----
        float[][] raw = new float[8][];
        int onset = 0, recovery = 0, age = 0; double scale = 0;
        string[] codes = { "MDC_ECG_LEAD_I", "MDC_ECG_LEAD_II", "MDC_ECG_LEAD_V1", "MDC_ECG_LEAD_V2", "MDC_ECG_LEAD_V3", "MDC_ECG_LEAD_V4", "MDC_ECG_LEAD_V5", "MDC_ECG_LEAD_V6" };
        using (XmlReader r = XmlReader.Create(xml))
        {
            int lead = -1;
            while (r.Read())
            {
                if (r.NodeType != XmlNodeType.Element) continue;
                if (r.LocalName == "derivation") break;   // XmlFile.ReadFile stops here; median beats follow
                if (r.LocalName == "exerciseTime" && onset == 0)
                {
                    string[] v = r.GetAttribute("value").Trim().Split(' ');
                    onset = int.Parse(v[0]); recovery = int.Parse(v[1]);
                }
                else if (r.LocalName == "age" && age == 0) age = int.Parse(r.GetAttribute("value"));
                else if (r.LocalName == "code") { string c = r.GetAttribute("code"); int k = Array.IndexOf(codes, c); if (k >= 0) lead = k; else if (c != null && c.StartsWith("MDC_ECG_LEAD")) lead = -1; }
                else if (r.LocalName == "scale" && lead >= 0 && scale == 0) scale = double.Parse(r.GetAttribute("value"), CultureInfo.InvariantCulture);
                else if (r.LocalName == "digits" && lead >= 0)
                {
                    string[] d = r.ReadElementContentAsString().Trim().Split(' ');
                    raw[lead] = new float[d.Length];
                    for (int i = 0; i < d.Length; i++) raw[lead][i] = float.Parse(d[i], CultureInfo.InvariantCulture);
                    lead = -1;
                }
            }
        }
        int nSamp = raw[0].Length;
        int mphr = 220 - age;
        P("== Input (Section 2) ==");
        P("samples per lead {0} at {1} Hz = {2:F1} s; scale {3} uV/count", nSamp, FS, nSamp / (double)FS, scale);
        P("exercise onset {0} s, recovery start {1} s; age {2} -> MPHR = 220 - age = {3}", onset, recovery, age, mphr);
        P("first 8 counts of lead I: {0}", string.Join(" ", Array.ConvertAll(Sub(raw[0], 0, 8), x => x.ToString(CultureInfo.InvariantCulture))));
        P("same in uV (x {0}): {1}", scale, string.Join(" ", Array.ConvertAll(Sub(raw[0], 0, 8), x => (x * scale).ToString("F1", CultureInfo.InvariantCulture))));

        // ---- Engine setup (spec Section 3), as BSPAppSettings.SetPropertyToEngine + DataManager ----
        Directory.SetCurrentDirectory(outDir);   // the engine writes Log\BSPAlgorithm.log under the working directory
        HyperQEngineAdaptor eng = HyperQEngineAdaptor.GetInstance();
        SettingName2AlgorithmIdConverter conv = new SettingName2AlgorithmIdConverter();
        eng.SetParam(conv.GetIdForName("HQ_MinAbsReduction"), 1f);
        eng.SetParam(conv.GetIdForName("HQ_MinRelReduction"), 50f);
        eng.SetParam(conv.GetIdForName("HQ_MaxQRSROI"), maxQrsSetting);
        eng.SetParam(conv.GetIdForName("HQ_MinValidLeadForNonSignificant"), 9f);
        eng.SetParam(conv.GetIdForName("HQ_MinOfSHRLeadsForSHRPatient"), 3f);
        eng.SetParam(conv.GetIdForName("HQ_TimeFrameStartShift"), -100f);
        eng.SetParam(conv.GetIdForName("HQ_TimeFrameEndShift"), 20f);
        eng.SetParam(conv.GetIdForName("ECG_Powerline5060"), 50f);
        eng.SetParam(conv.GetIdForName("HQ_AdjLowHRAlg"), 1f);
        eng.SetParam(EngineSettings.ES_ENERGY_FACTOR, 0.1575f);
        eng.StartTest(true);
        eng.SetOnlineDisplay(false);

        // ---- Stages 1-6: feed 10 s blocks (EdanECGInterface + EdanDataTransform) ----
        ECGData ecg = new ECGData(SEG);
        List<float[][]> aves = new List<float[][]>();
        List<int[]> counts = new List<int[]>();
        List<float> hr = new List<float>(), noisyHr = new List<float>();
        List<float[]> onlineRms = new List<float[]>(), onlineNoise = new List<float[]>();
        int roiSeg = -1; int[] qrs = { 0, 0 };
        P("");
        P("== Stages 1-6: per 10 s segment (engine output) ==");
        P("seg  t[s]     HR  noisyHR  beats(I,II,V1..V6 / used in average)                online HQ RMS (150 s avg) II V5");
        for (int pos = 0; pos + SEG < nSamp; pos += SEG)
        {
            for (int k = 0; k < SEG; k++)
            {
                float i1 = raw[0][pos + k], i2 = raw[1][pos + k];
                float* l;
                l = ecg.GetLead(0); l[k] = i1;
                l = ecg.GetLead(1); l[k] = i2;
                bool sat = Math.Abs(i1) >= 0.99f * 32767f || Math.Abs(i2) >= 0.99f * 32767f;
                l = ecg.GetLead(2); l[k] = sat ? 32767f : -1f * i1 + 1f * i2;
                l = ecg.GetLead(3); l[k] = sat ? 32767f : -0.5f * i1 + -0.5f * i2;
                l = ecg.GetLead(4); l[k] = sat ? 32767f : 1f * i1 + -0.5f * i2;
                l = ecg.GetLead(5); l[k] = sat ? 32767f : -0.5f * i1 + 1f * i2;
                for (int v = 0; v < 6; v++) { l = ecg.GetLead(6 + v); l[k] = raw[2 + v][pos + k]; }
                ecg.GetPacemakerIndicator()[k] = false;
            }
            ecg.SetNumSamples(SEG);
            eng.SetData(ecg);
            SegmentData sd = eng.GetAnalyzedData();
            int seg = aves.Count;
            float[][] a = new float[12][]; int[] c = new int[12]; float[] rm = new float[12], nz = new float[12];
            for (int L = 0; L < 12; L++)
            {
                a[L] = new float[AVE];
                if (sd != null)
                {
                    Marshal.Copy((IntPtr)sd.GetAveECGData(L), a[L], 0, AVE);
                    c[L] = sd.GetNumComplex(L); rm[L] = sd.GetRMSData(L); nz[L] = sd.GetNoiseRMSData(L);
                }
            }
            aves.Add(a); counts.Add(c); onlineRms.Add(rm); onlineNoise.Add(nz);
            float h = sd == null ? 0 : sd.GetHRVal(), nh = sd == null ? 0 : sd.GetNoisyHRVal();
            hr.Add(h == 0 ? float.NaN : h); noisyHr.Add(nh == 0 ? float.NaN : nh);
            if (roiSeg < 0)
            {
                fixed (int* q = qrs) { if (eng.GetRelROI(q) == 1) roiSeg = seg; }
            }
            P("{0,3} {1,4}-{2,-4} {3,5:F1} {4,6:F1}   {5}   {6,6:F2} {7,6:F2}", seg, seg * 10, seg * 10 + 10, h, nh,
                string.Join(",", Array.ConvertAll(new[] { 0, 1, 6, 7, 8, 9, 10, 11 }, L => c[L].ToString())), rm[1], rm[10]);
        }
        int nSeg = aves.Count;
        P("segments analysed: {0} (the last partial block is not analysed)", nSeg);

        // ---- Stage 7: QRS window ----
        P("");
        P("== Stage 7: QRS window (ROI) ==");
        P("found after segment {0}; relative to R: {1} .. {2} ms; absolute in the 500-sample beat: {3} .. {4}; width {5} ms (HQ_MAX_QRS {6})",
            roiSeg, qrs[0], qrs[1], qrs[0] + PEAK, qrs[1] + PEAK, qrs[1] - qrs[0] + 1, maxQrsSetting);

        // ---- Stages 8-9: noise-controlled HF-QRS per segment (HQHandler.RecalcDataNoiseRedAlg) ----
        int nBlocks = ((nSeg + 29) / 30) * 30;   // AveECGHandler keeps 30-block objects; unfilled blocks count as missing
        float[][] rms = new float[12][], noise = new float[12][];
        float[][] myRms = new float[12][], myNoise = new float[12][]; int[][] myWin = new int[12][];
        int roi0 = qrs[0] + PEAK, roi1 = qrs[1] + PEAK;
        double worst = 0;
        for (int L = 0; L < 12; L++)
        {
            float[][] blocks = new float[nBlocks][]; int[] cnt = new int[nBlocks];
            for (int b = 0; b < nBlocks; b++) { blocks[b] = b < nSeg ? aves[b][L] : new float[AVE]; cnt[b] = b < nSeg ? counts[b][L] : 0; }
            RCQAvgECG res;
            fixed (int* q = qrs) res = eng.RecalcRCQWithNoiseRed(blocks, cnt, nBlocks, q);
            rms[L] = new float[nSeg]; noise[L] = new float[nSeg];
            Marshal.Copy((IntPtr)res.GetRMS(), rms[L], 0, nSeg);
            Marshal.Copy((IntPtr)res.GetNoiseRMS(), noise[L], 0, nSeg);
            NoiseControlled(blocks, cnt, nBlocks, roi0, roi1, out myRms[L], out myNoise[L], out myWin[L]);
            for (int s = 0; s < nSeg; s++)
            {
                if (float.IsNaN(rms[L][s]) != float.IsNaN(myRms[L][s])) worst = double.PositiveInfinity;
                else if (!float.IsNaN(rms[L][s])) worst = Math.Max(worst, Math.Abs(rms[L][s] - myRms[L][s]));
            }
        }
        P("");
        P("== Stages 8-9: noise-controlled HF-QRS RMS per segment [uV] (engine) / segments averaged ==");
        StringBuilder hdr = new StringBuilder("seg  noisyHR ");
        foreach (string n in LEADS) hdr.AppendFormat("{0,9}", n);
        P(hdr.ToString());
        for (int s = 0; s < nSeg; s++)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0,3}  {1,6:F1} ", s, noisyHr[s]);
            for (int L = 0; L < 12; L++)
                sb.Append(float.IsNaN(rms[L][s]) ? "      NaN" : string.Format(CultureInfo.InvariantCulture, "{0,6:F2}/{1,-2}", rms[L][s], myWin[L][s]));
            P(sb.ToString());
        }
        P("(value/N = RMS / number of 10 s segments averaged to bring the noise below 0.7 uV)");
        P("independent re-computation (FFT 150-250 Hz, RMS, noise, window growth): max |difference| = {0:G3} uV", worst);
        P("noise RMS of lead V5, segments 10..20: {0}", string.Join(" ", Array.ConvertAll(Sub(noise[10], 10, 11), x => x.ToString("F3", CultureInfo.InvariantCulture))));
        using (StreamWriter w = new StreamWriter(Path.Combine(outDir, "hq_trend.csv")))
        {
            w.WriteLine("segment,time_s,noisyHR," + string.Join(",", Array.ConvertAll(LEADS, n => n + "_rms")) + "," + string.Join(",", Array.ConvertAll(LEADS, n => n + "_noise")));
            for (int s = 0; s < nSeg; s++)
            {
                List<string> f = new List<string> { s.ToString(), (s * 10).ToString(), F(noisyHr[s]) };
                for (int L = 0; L < 12; L++) f.Add(F(rms[L][s]));
                for (int L = 0; L < 12; L++) f.Add(F(noise[L][s]));
                w.WriteLine(string.Join(",", f));
            }
        }

        // ---- Stage 10: RCQ lead status and patient summary (HQHandler.RecalculateData) ----
        eng.SetTestInfo(onset, recovery, mphr);
        float[][] rmsCopy = new float[12][]; for (int L = 0; L < 12; L++) rmsCopy[L] = (float[])rms[L].Clone();
        RCQData rcq = eng.RecalcRCQ(rmsCopy, noise, noisyHr.ToArray(), qrs, onset, recovery, mphr, nSeg);
        P("");
        P("== Stage 10: RCQ (engine; re-computed values in brackets) ==");
        Rcq my = MyRcq(rms, noise, noisyHr.ToArray(), onset, recovery, mphr, nSeg);
        P("analysis window: onsetSeg {0}, startSeg {1}, endSeg {2} (exclusive); rest HR {3:F1}, target HR {4:F1} (first reached in segment {5})",
            my.onsetSeg, my.startSeg, my.endSeg, my.restHr, my.targetHr, my.reachSeg);
        P("peak HR {0:F1} -> {0:F1}/(0.85*{1}) = {2:F3}; relative threshold used: engine {3:F2} %, re-computed {4:F2} %; absolute threshold {5} uV",
            my.peakHr, mphr, my.peakHr / (0.85 * mphr), rcq.GetMinRelReduction(), my.minRel, rcq.GetMinAbsReduction());
        P("lead   baseline seg -> nadir seg   drop[uV]  rel[%]   status     (re-computed drop / rel)");
        int nPos = 0;
        for (int L = 0; L < 12; L++)
        {
            int st = rcq.GetLeadStatus(L);
            if (st == 1) nPos++;
            P("{0,-4}   {1,3} ({2,3} s) -> {3,3} ({4,3} s) {5,8:F2} {6,7:F1}   {7,-9}  ({8:F2} / {9:F1})", LEADS[L], rcq.GetMaxDiffInd(L), rcq.GetMaxDiffInd(L) * 10,
                rcq.GetMinDiffInd(L), rcq.GetMinDiffInd(L) * 10, rcq.GetDiff(L), rcq.GetRel(L) * 100, st == 1 ? "Positive" : st == -1 ? "Noisy" : st == 0 ? "Negative" : st.ToString(),
                my.diff[L], my.rel[L] * 100);
        }
        P("positive leads: {0}; interpretation type {1}, param {2}", nPos, rcq.GetInterpretationType(), rcq.GetInterpretationAdjParam());
        log.Close();
        return 0;
    }

    // AvgEcg_noise.Calculate + CalcHQ.CalcHQValues, re-implemented from the decompiled engine.
    static void NoiseControlled(float[][] ave, int[] cnt, int n, int roi0, int roi1, out float[] rms, out float[] noise, out int[] win)
    {
        rms = new float[n]; noise = new float[n]; win = new int[n];
        double[] h = HfResponse(512, 0.15, 0.25);
        for (int i = 0; i < n; i++)
        {
            rms[i] = float.NaN; noise[i] = float.NaN;
            double[] sum = new double[BEAT];
            for (int k = 0; k < BEAT; k++) sum[k] = ave[i][k];
            int good = cnt[i] > 0 ? 1 : 0, missing = 0;
            for (int m = 1; m < 30; m++)
            {
                if (i + m < n && i - m >= 0)
                {
                    if (cnt[i + m] > 0) { for (int k = 0; k < BEAT; k++) sum[k] += ave[i + m][k]; good++; } else missing++;
                    if (cnt[i - m] > 0) { for (int k = 0; k < BEAT; k++) sum[k] += ave[i - m][k]; good++; } else missing++;
                }
                if (good < 6 || !((double)good / (good + missing) > 0.7)) continue;
                double r, z; Hq(sum, h, roi0, roi1, out r, out z);
                if (!(z / good < 0.7)) continue;
                rms[i] = (float)(r / good); noise[i] = (float)(z / good); win[i] = good;
                break;
            }
        }
    }

    static double[] HfResponse(int N, double f1, double f2)
    {
        double[] h = new double[N];
        for (int i = 1; i <= N / 2; i++)
        {
            h[i] = 1.0 / Math.Sqrt(1.0 + Math.Pow((float)(N * f1 / i), 40.0)) * (1.0 - 1.0 / Math.Sqrt(1.0 + Math.Pow((float)(N * f2 / i), 100.0)));
            h[N - i] = h[i];
        }
        return h;
    }

    static void Hq(double[] beat, double[] h, int roi0, int roi1, out double rms, out double noise)
    {
        int N = h.Length;
        double[] re = new double[N], im = new double[N];
        for (int k = 0; k < beat.Length; k++) re[k] = beat[k];
        Fft(re, im, false);
        for (int k = 0; k < N; k++) { re[k] *= h[k]; im[k] *= h[k]; }
        Fft(re, im, true);
        double s = 0; for (int k = roi0; k < roi1; k++) s += re[k] * re[k] / N / N;
        double z = 0; for (int k = roi1 + 50; k < roi1 + 150; k++) z += re[k] * re[k] / N / N;
        rms = Math.Sqrt(s / (roi1 - roi0)); noise = Math.Sqrt(z / 100.0);
    }

    static void Fft(double[] re, double[] im, bool inverse)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1; for (; (j & bit) != 0; bit >>= 1) j ^= bit; j ^= bit;
            if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = 2 * Math.PI / len * (inverse ? 1 : -1);
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < len / 2; k++)
                {
                    double wr = Math.Cos(ang * k), wi = Math.Sin(ang * k);
                    double ur = re[i + k], ui = im[i + k];
                    double vr = re[i + k + len / 2] * wr - im[i + k + len / 2] * wi, vi = re[i + k + len / 2] * wi + im[i + k + len / 2] * wr;
                    re[i + k] = ur + vr; im[i + k] = ui + vi; re[i + k + len / 2] = ur - vr; im[i + k + len / 2] = ui - vi;
                }
        }
    }

    class Rcq { public int onsetSeg, startSeg, endSeg, reachSeg; public float restHr, targetHr, peakHr, minRel; public float[] diff = new float[12], rel = new float[12]; }

    // RCQ.GetTimeFrame / CalcRelThreshold / BuildDiffArray / CalcRCQPerLead for AppType 101 (stress).
    static Rcq MyRcq(float[][] rmsIn, float[][] noise, float[] hr, int onset, int recovery, int mphr, int n)
    {
        Rcq r = new Rcq();
        r.onsetSeg = (int)Math.Floor(onset / 10.0 + 0.5);
        r.startSeg = Math.Max(0, (int)Math.Floor((onset - 100) / 10.0 + 0.5));
        r.endSeg = Math.Min(n, (int)Math.Floor((recovery + 20) / 10.0 + 0.5));
        int last = Math.Min(n, (int)Math.Floor(recovery / 10.0 + 0.5));
        double sum = 0; int c = 0;
        for (int i = 0; i < (int)Math.Floor(onset / 10.0); i++) if (!float.IsNaN(hr[i]) && hr[i] > 0) { sum += hr[i]; c++; }
        r.restHr = (float)(sum / c);
        r.targetHr = (float)(r.restHr + 0.8 * (mphr - r.restHr));
        int below = Math.Max(r.startSeg, r.onsetSeg); r.reachSeg = -1;
        for (int i = Math.Max(2, below); i < Math.Min(last, n - 2); i++)
        {
            float[] w = Sub(hr, i - 2, 5); Array.Sort(w); float med = w[2];
            float v = Math.Abs(hr[i] - med) > 5 ? med : hr[i];
            if (v < r.targetHr || float.IsNaN(v)) below = i; else { r.reachSeg = i; break; }
        }
        if (below == last - 1) below++;
        r.endSeg = Math.Min(r.endSeg, below + 2);
        r.peakHr = float.MinValue; foreach (float x in hr) if (!float.IsNaN(x)) r.peakHr = Math.Max(r.peakHr, x);
        double q = r.peakHr / (0.85 * mphr);
        r.minRel = (float)Math.Min(50.0, Math.Max(40.0, 50.0 * q * q));
        int age = 220 - mphr;
        r.minRel = (float)(r.minRel - (60.0 - 50.0) * (1.0 / (1.0 + Math.Exp(-2.0 * (age - 40))) - 1.0));
        int from = (int)Math.Floor(onset / 10.0);
        for (int L = 0; L < 12; L++)
        {
            float[] rms = new float[n];
            for (int i = 0; i < n; i++) rms[i] = noise[L][i] > 1.5f ? float.NaN : rmsIn[L][i];
            float best = float.NaN; int bi = -1; float bmin = 0;
            for (int i = r.startSeg; i < r.endSeg; i++)
            {
                int j0 = Math.Max(i, from); float mn = float.NaN;
                for (int j = j0; j <= r.endSeg && j < n; j++) if (!float.IsNaN(rms[j]) && (float.IsNaN(mn) || rms[j] < mn)) mn = rms[j];
                if (float.IsNaN(mn) || float.IsNaN(rms[i])) continue;
                float d = rms[i] - mn;
                if (float.IsNaN(best) || d > best) { best = d; bi = i; bmin = mn; }
            }
            r.diff[L] = bi < 0 ? 0 : best; r.rel[L] = bi < 0 ? 0 : 1 - bmin / rms[bi];
        }
        return r;
    }

    static float[] Sub(float[] a, int from, int len) { float[] r = new float[len]; Array.Copy(a, from, r, 0, len); return r; }
    static string F(float v) { return float.IsNaN(v) ? "NaN" : v.ToString("G6", CultureInfo.InvariantCulture); }
}
