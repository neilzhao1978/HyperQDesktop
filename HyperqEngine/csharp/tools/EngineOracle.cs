// EngineOracle: drives the original HyperQ engine (AlgorithmInterface.dll → BSP_Engine_Algorithm.dll) block by
// block, set up like the analyzers' DataManager, and writes the same per-block lines as HyperqAnalyze with
// HQ_TRACE=<file>, so the first block where the C# port differs can be found with a plain diff.
// Built by Build-EngineOracle.ps1 (once against the Rest engine with -define:REST, once against the Stress engine).
//
//   EngineOracle.exe <edan.xml> <out.txt> [maxQrs]
//
// Lines: "P <id> <value>" engine parameters after setup; per block "B <n> roi <state> <q0> <q1> hr .. nhr .. cnt <12 counts>",
// "A <n> <lead> <500 values>" block average, "L <n> <lead> <375 values>" long average. REST build also: after the block
// loop the analyzer's HQHandler.CalcICMIAlg ("H" HF data, "E" envelope, "I" rel/abs/noise per lead) and "LL" the long
// average read afterwards (what HQHandler.SaveLongAveECGData stores).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using AlgorithmInterface;

static class EngineOracle
{
    static string F(float v) { return v.ToString("R", CultureInfo.InvariantCulture); }

    static unsafe int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("EngineOracle <edan.xml> <out.txt> [maxQrs]"); return 2; }
#if REST
        bool stress = false;
#else
        bool stress = true;
#endif
        string xml = args[0], outp = Path.GetFullPath(args[1]);
        float maxQrs = args.Length > 2 ? float.Parse(args[2], CultureInfo.InvariantCulture) : (stress ? 119f : 200f);
        float[][] raw = new float[8][];
        string[] codes = { "MDC_ECG_LEAD_I", "MDC_ECG_LEAD_II", "MDC_ECG_LEAD_V1", "MDC_ECG_LEAD_V2", "MDC_ECG_LEAD_V3", "MDC_ECG_LEAD_V4", "MDC_ECG_LEAD_V5", "MDC_ECG_LEAD_V6" };
        using (XmlReader r = XmlReader.Create(xml))
        {
            int lead = -1;
            while (r.Read())
            {
                if (r.NodeType != XmlNodeType.Element) continue;
                if (r.LocalName == "derivation") break;
                if (r.LocalName == "code")
                {
                    string c = r.GetAttribute("code");
                    int k = Array.IndexOf(codes, c);
                    if (k >= 0) lead = k; else if (c != null && c.StartsWith("MDC_ECG_LEAD")) lead = -1;
                }
                else if (r.LocalName == "digits" && lead >= 0)
                {
                    string[] d = r.ReadElementContentAsString().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    raw[lead] = new float[d.Length];
                    for (int i = 0; i < d.Length; i++) raw[lead][i] = float.Parse(d[i], CultureInfo.InvariantCulture);
                    lead = -1;
                }
            }
        }
        int n = raw[0].Length;
        var w = new StreamWriter(outp, false, new UTF8Encoding(false));
        Directory.SetCurrentDirectory(Path.GetDirectoryName(outp));    // the engine writes Log\BSPAlgorithm.log here
        HyperQEngineAdaptor eng = HyperQEngineAdaptor.GetInstance();
        var conv = new SettingName2AlgorithmIdConverter();
        if (stress)
        {
            // HyperQStress BSPAppSettings.SetPropertyToEngine + DataManager.RunECGAnalysis
            eng.SetParam(conv.GetIdForName("HQ_MinAbsReduction"), 1f);
            eng.SetParam(conv.GetIdForName("HQ_MinRelReduction"), 50f);
            eng.SetParam(conv.GetIdForName("HQ_MaxQRSROI"), maxQrs);
            eng.SetParam(conv.GetIdForName("HQ_MinValidLeadForNonSignificant"), 9f);
            eng.SetParam(conv.GetIdForName("HQ_MinOfSHRLeadsForSHRPatient"), 3f);
            eng.SetParam(conv.GetIdForName("HQ_TimeFrameStartShift"), -100f);
            eng.SetParam(conv.GetIdForName("HQ_TimeFrameEndShift"), 20f);
            eng.SetParam(conv.GetIdForName("ECG_Powerline5060"), 50f);
            eng.SetParam(conv.GetIdForName("HQ_AdjLowHRAlg"), 1f);
            eng.SetParam(EngineSettings.ES_ENERGY_FACTOR, 0.1575f);
            eng.StartTest(true);
            eng.SetOnlineDisplay(false);
        }
        else
        {
            // Rest BSPAppSettings.SetPropertyToEngine + DataManager.RunECGAnalysis
            eng.SetParam(conv.GetIdForName("HQ_RAZThreshold"), 8f);
            eng.SetParam(conv.GetIdForName("HQ_MaxQRSROI"), maxQrs);
            eng.SetParam(conv.GetIdForName("ECG_Powerline5060"), 50f);
            eng.SetParam(conv.GetIdForName("HQ_AdjLowHRAlg"), 1f);
            eng.SetTestType(3);
            eng.SetParam(EngineSettings.ES_ENERGY_FACTOR, 0.1575f);
            eng.SetParam(EngineSettings.ES_DO_CALC_ICMI, 1f);
            eng.StartTest(false);
            eng.SetOnlineDisplay(false);
        }
        for (int k = 0; k < 260; k++) w.WriteLine("P " + k + " " + F(eng.GetParam(k)));
        const int SEG = 10000;
        var ecg = new ECGData(SEG);
        var aves = new List<float[][]>();
        var cnts = new List<int[]>();
        SegmentData last = null;
        int[] relq = null;
        int seg = 0;
        // EdanECGInterface.ReadData: Rest stops when readPos + 10000 > total, Stress when >= total
        for (int pos = 0; stress ? pos + SEG < n : pos + SEG <= n; pos += SEG)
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
            int[] q = new int[2];
            int ok;
            fixed (int* qq = q) ok = eng.GetRelROI(qq);
            if (relq == null && ok == 1) relq = (int[])q.Clone();
            if (sd != null) last = sd;
            var a1 = new float[12][];
            var c1 = new int[12];
            for (int L = 0; L < 12; L++)
            {
                a1[L] = new float[1000];
                if (sd != null) { Marshal.Copy((IntPtr)sd.GetAveECGData(L), a1[L], 0, 1000); c1[L] = sd.GetNumComplex(L); }
            }
            aves.Add(a1);
            cnts.Add(c1);
            var sb = new StringBuilder("B " + seg + " roi " + ok + " " + q[0] + " " + q[1]);
            if (sd != null)
            {
                sb.Append(" hr " + F(sd.GetHRVal()) + " nhr " + F(sd.GetNoisyHRVal()) + " cnt");
                for (int L = 0; L < 12; L++) sb.Append(" " + sd.GetNumComplex(L));
            }
            w.WriteLine(sb.ToString());
            if (sd != null)
                for (int L = 0; L < 12; L++)
                {
                    var s2 = new StringBuilder("A " + seg + " " + L);
                    for (int i = 0; i < 500; i++) s2.Append(" " + F(a1[L][i]));
                    w.WriteLine(s2.ToString());
                    float* la = sd.GetLongAveECGData(L);
                    var s3 = new StringBuilder("L " + seg + " " + L);
                    for (int i = 0; i < 375; i++) s3.Append(" " + F(la[i]));
                    w.WriteLine(s3.ToString());
                }
            seg++;
        }
#if REST
        if (relq != null)
        {
            int nb = aves.Count, pad = (nb + 29) / 30 * 30;
            for (int L = 0; L < 12; L++)
            {
                var bl = new float[pad][];
                var cc = new int[pad];
                for (int b = 0; b < pad; b++) { bl[b] = b < nb ? aves[b][L] : new float[1000]; cc[b] = b < nb ? cnts[b][L] : 0; }
                RCQAvgECG res;
                fixed (int* qq = relq) res = eng.CalcICMI(bl, cc, nb, qq, true, L);
                float* hf = res.GetHFData();
                float* env = res.GetIcmiEnv();
                var s5 = new StringBuilder("H " + L);
                for (int i = 0; i < 500; i++) s5.Append(" " + F(hf[i]));
                w.WriteLine(s5.ToString());
                var s6 = new StringBuilder("E " + L);
                for (int i = 0; i < 500; i++) s6.Append(" " + F(env[i]));
                w.WriteLine(s6.ToString());
                w.WriteLine("I " + L + " rel " + F(res.GetRelICMI()) + " abs " + F(res.GetAbsICMI()) + " noise " + F(res.GetICMINoise())
                            + " minidx " + res.GetMinNoiseIndx() + " status " + res.GetICMIStatus());
            }
            for (int L = 0; L < 12; L++)
            {
                float* la = last.GetLongAveECGData(L);
                var s3 = new StringBuilder("LL " + L);
                for (int i = 0; i < 375; i++) s3.Append(" " + F(la[i]));
                w.WriteLine(s3.ToString());
            }
        }
#endif
        w.Close();
        Console.WriteLine("blocks " + seg);
        return 0;
    }
}
