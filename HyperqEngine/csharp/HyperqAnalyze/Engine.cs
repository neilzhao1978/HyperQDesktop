using System;
using System.Collections.Generic;
using System.Linq;

namespace HyperqEngine
{
    /// <summary>Per-block output of <see cref="Engine.Run"/> (Python: the dict yielded by pipeline.Engine.run).</summary>
    internal sealed class BlockOut
    {
        public int Block;
        public bool HasSegs;
        public SegOut[] Segs;
        public double Hr, NoisyHr;
        public bool HasHq;
        public double[][] Hq;               // per lead: HQ envelope over the ROI, or null when not computed
    }

    /// <summary><c>BspAlgorithm.AnalyzeData</c>, block by block (Python: pyhq.exact.pipeline.Engine).</summary>
    internal sealed class Engine
    {
        public readonly IDictionary<int, double> F;
        private readonly bool stress;
        private readonly bool computeHq;
        private Preprocess pre;
        private PeakParams pk;
        private ThresholdState[] states;
        private readonly int[] hrState = new int[2];
        private AlignState ast;
        private CorrState cst;
        private BuildLeadData[] bld;
        private RoiParams roiP;
        public int Roi0, Roi1;
        public bool RoiOk;
        private readonly bool[] leadRoiOk = new bool[12];
        private readonly int[] leadRoi0 = new int[12], leadRoi1 = new int[12];
        private bool roiStOk;
        public bool RoiStOk { get { return roiStOk; } }
        private readonly bool[] stRoiOk = new bool[12];
        private readonly int[] stRoi0 = new int[12], stRoi1 = new int[12];
        private HeartRate hrObj;
        private Constants K;
        private double[] emgNum, emgDen;

        private Engine(IDictionary<int, double> f, bool isStress, bool hq)
        {
            F = f;
            stress = isStress;
            computeHq = hq;
        }

        /// <summary>stress: Stress engine (42e42c8f) differences; hq: compute the per-block HQ envelope (Stress map data).</summary>
        public static Engine Build(IDictionary<int, double> F, bool stress, bool computeHq)
        {
            var e = new Engine(F, stress, computeHq);
            int fs = (int)F[1];
            e.pre = new Preprocess(F);
            e.pk = new PeakParams
            {
                F1 = (int)F[1], F91 = (int)F[91], F92 = (int)F[92], F5 = F[5], F106 = (int)F[106], F107 = F[107],
                F144 = (int)F[144], F104 = (int)F[104], F105 = F[105]
            };
            e.states = new ThresholdState[12];
            for (int l = 0; l < 12; l++) e.states[l] = new ThresholdState(e.pk.F104, e.pk.F105, e.pk.F144);
            AlignParams ap = Fixtures.AlignParams(F);
            e.ast = new AlignState { Pas = new PeakAlignment[5] };
            for (int i = 0; i < 5; i++) e.ast.Pas[i] = new PeakAlignment(ap);
            double[] qNum, qDen;
            Fixtures.S5Coefficients("QRSMarkers", out qNum, out qDen);
            Fixtures.S5Coefficients("EMG", out e.emgNum, out e.emgDen);
            e.roiP = RoiParams.FromFields(F, qNum, qDen);
            e.roiP.Stress = stress;
            var xp = new ExParams
            {
                Fs = fs, F13 = F[13], F18 = F[18], F20 = F[20], F80 = (int)F[80], F81 = F[81], F53 = (int)F[53],
                ArrLen = (int)F[14], QrsLen = (int)F[84] + 1, Num = e.emgNum, Den = e.emgDen, Roi = e.roiP
            };
            e.cst = new CorrState { Ex = new ExamineComplexes[12], Fs = fs, F12 = F[12], F85 = (int)F[85] };
            for (int l = 0; l < 12; l++) e.cst.Ex[l] = new ExamineComplexes(xp);
            var avp = new AvgParams
            {
                Fs = fs, F13 = F[13], F80 = (int)F[80], F81 = F[81], F7 = (int)F[7], Beat = (int)F[14], Pre = (int)F[15],
                PreLong = (int)F[17], BaseLen = (int)F[82], BaseOff = (int)F[83], WinA = Math.Min((int)F[21], 59),
                WinB = Math.Min((int)F[41], 59), MinA = (int)F[33], MinB = (int)F[44], F85 = (int)F[85],
                Hist = (int)F[144], Fine = F[190] != 0
            };
            e.bld = new BuildLeadData[12];
            for (int l = 0; l < 12; l++) e.bld[l] = new BuildLeadData(avp);
            e.hrObj = new HeartRate(F);
            // Stress CalcHQ band-pass weights differ, so the Stress runtime dump is used for the engine's own HQ (§M45)
            e.K = Fixtures.Constants(F, stress);
            return e;
        }

        public IEnumerable<BlockOut> Run(float[][] data)
        {
            int B = pre.BlockLength;
            int H = pre.History;
            int blk = 0;
            foreach (Preprocess.Block pb in pre.Run(data))
            {
                double[][] buf = pb.Det;
                byte[][] sat = pb.Sat;
                var allp = new List<int>();
                var cands = new int[12];
                for (int l = 0; l < 12; l++)
                {
                    allp.AddRange(PeakDetection.Detect(buf[l], sat[l], pk, states[l], emgNum, emgDen));
                    cands[l] = states[l].Cand;
                }
                allp.Sort();
                List<int> merged = allp;
                if (allp.Count >= 2)
                {
                    merged = PeakDetection.ChkCoincident(allp, (int)F[131], (int)F[132], hrState);
                    merged = PeakDetection.DeleteShortRR(merged, (int)F[91]);
                }
                int lo = H / 2, hi = B + H / 2;
                int[] rws = merged.Where(r => lo <= r && r < hi).ToArray();
                var o = new BlockOut { Block = blk };
                if (rws.Length < 2)
                {
                    Trace.Block(blk, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[15], Roi1 - (int)F[15], o);
                    yield return o;
                    blk++;
                    continue;
                }
                int[] aligned = ast.AlignComplexes(buf, sat, rws);
                int[] ncorr, cls;
                double[][] corr = cst.Build(buf, sat, rws, aligned, blk, B, ast.First, Roi0, Roi1, cands, out ncorr, out cls);
                var segs = new SegOut[12];
                var correction = new double[rws.Length];
                for (int j = 0; j < rws.Length; j++) correction[j] = ast.CorrRing[(ast.Head + j) % 1000];
                for (int l = 0; l < 12; l++)
                {
                    int cnt = bld[l].Build(pb.Avg[l], sat[l], rws, ncorr, corr[l], correction, blk);
                    cst.SegCount[l] = cnt;
                    segs[l] = bld[l].Segment(blk);
                }
                DetectMarkers(segs, blk);
                if (!ast.First) for (int j = 0; j < cls.Length; j++) cls[j] = 10;
                double hr, noisy;
                hrObj.Calc(rws, cls, out hr, out noisy);
                o.Hr = hr;
                o.NoisyHr = noisy;
                o.HasHq = true;
                o.Hq = new double[12][];
                if (computeHq)
                    for (int l = 0; l < 12; l++)
                        if (RoiOk && segs[l].OkB) o.Hq[l] = IcmiStress.HqEnvelope(segs[l].AvgB, Roi0, Roi1, K);
                ast.Head = (ast.Head + rws.Length) % 1000;
                o.HasSegs = true;
                o.Segs = segs;
                Trace.Block(blk, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[15], Roi1 - (int)F[15], o);
                yield return o;
                blk++;
            }
        }

        private void DetectMarkers(SegOut[] segs, int blk)
        {
            if (RoiOk) return;
            int cnt = 0;
            for (int l = 0; l < 12; l++)
            {
                if (!leadRoiOk[l])
                {
                    int q0, q1;
                    bool ok = Roi.GetLeadRoi(roiP, segs[l].AvgB, out q0, out q1);
                    leadRoiOk[l] = ok;
                    leadRoi0[l] = q0;
                    leadRoi1[l] = q1;
                    if (ok) cnt++;
                }
                else cnt++;
            }
            if (cnt >= 10 || (cnt > 6 && blk > 15))
            {
                int q0, q1;
                bool ok = Roi.GetGlobalRoi(leadRoi0, leadRoi1, leadRoiOk, out q0, out q1);
                Roi0 = q0;
                Roi1 = q1;
                RoiOk = ok;
            }
            if (!RoiOk && !roiStOk) DetectRoiSt(segs);
        }

        /// <summary><c>DetectROIST</c>: counts with the HQ flags (engine defect), global ROI from the ST flags.</summary>
        private void DetectRoiSt(SegOut[] segs)
        {
            int cnt = 0;
            for (int l = 0; l < 12; l++)
            {
                if (!stRoiOk[l])
                {
                    int q0, q1;
                    bool ok = Roi.GetLeadRoi(roiP, segs[l].AvgA, out q0, out q1);
                    stRoiOk[l] = ok;
                    stRoi0[l] = q0;
                    stRoi1[l] = q1;
                    if (leadRoiOk[l]) cnt++;
                }
                else cnt++;
            }
            if (cnt >= 10)
            {
                int q0, q1;
                bool ok = Roi.GetGlobalRoi(stRoi0, stRoi1, stRoiOk, out q0, out q1);
                Roi0 = q0;
                Roi1 = q1;
                roiStOk = ok;
            }
        }
    }
}
