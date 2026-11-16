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
        private Preprocess preprocess;
        private PeakParams peakParams;
        private ThresholdState[] thresholds;                 // per lead
        private readonly int[] coincidentState = new int[2]; // ChkCoincident: {last beat, last RR}
        private AlignState align;
        private CorrState classify;
        private BuildLeadData[] leadAverages;                // per lead
        private RoiParams roiParams;
        // The global QRS window (absolute indices in the average beat) and whether it is confirmed.
        public int Roi0, Roi1;
        public bool RoiOk;
        private readonly bool[] leadRoiOk = new bool[12];
        private readonly int[] leadRoi0 = new int[12], leadRoi1 = new int[12];
        // Fallback window from the ST averages (AvgA), used only while the HQ window is not confirmed.
        private bool roiStOk;
        public bool RoiStOk { get { return roiStOk; } }
        private readonly bool[] stRoiOk = new bool[12];
        private readonly int[] stRoi0 = new int[12], stRoi1 = new int[12];
        private HeartRate heartRate;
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
            int sampleRate = (int)F[1];
            e.preprocess = new Preprocess(F);
            e.peakParams = new PeakParams
            {
                SampleRate = (int)F[1], MinRr = (int)F[91], ShortRr = (int)F[92], SatMax = F[5], BaselineLen = (int)F[106],
                AmplitudeFloor = F[107], History = (int)F[144], RingLength = (int)F[104], SdFactor = F[105]
            };
            e.thresholds = new ThresholdState[12];
            for (int lead = 0; lead < 12; lead++)
                e.thresholds[lead] = new ThresholdState(e.peakParams.RingLength, e.peakParams.SdFactor, e.peakParams.History);
            AlignParams alignParams = Fixtures.AlignParams(F);
            e.align = new AlignState { Aligners = new PeakAlignment[5] };
            for (int i = 0; i < 5; i++) e.align.Aligners[i] = new PeakAlignment(alignParams);
            double[] qrsNum, qrsDen;
            Fixtures.S5Coefficients("QRSMarkers", out qrsNum, out qrsDen);
            Fixtures.S5Coefficients("EMG", out e.emgNum, out e.emgDen);
            e.roiParams = RoiParams.FromFields(F, qrsNum, qrsDen);
            e.roiParams.Stress = stress;
            var exParams = new ExParams
            {
                SampleRate = sampleRate, F13 = F[13], TemplateCorr = F[18], UpdateCorr = F[20], F80 = (int)F[80], F81 = F[81],
                F53 = (int)F[53], ArrLen = (int)F[14], QrsLen = (int)F[84] + 1, Num = e.emgNum, Den = e.emgDen, Roi = e.roiParams
            };
            e.classify = new CorrState { Examiners = new ExamineComplexes[12], SampleRate = sampleRate, MinBeatCorr = F[12], F85 = (int)F[85] };
            for (int lead = 0; lead < 12; lead++) e.classify.Examiners[lead] = new ExamineComplexes(exParams);
            var avgParams = new AvgParams
            {
                SampleRate = sampleRate, MinBeatCorr = F[13], MinBeatsPerBlock = (int)F[80], MinBeatShare = F[81], LongStep = (int)F[7],
                BeatLength = (int)F[14], PreR = (int)F[15], PreRLong = (int)F[17], BaseLen = (int)F[82], BaseOff = (int)F[83],
                WinA = Math.Min((int)F[21], 59), WinB = Math.Min((int)F[41], 59), MinA = (int)F[33], MinB = (int)F[44],
                MinCorrelatedLeads = (int)F[85], History = (int)F[144], Fine = F[190] != 0
            };
            e.leadAverages = new BuildLeadData[12];
            for (int lead = 0; lead < 12; lead++) e.leadAverages[lead] = new BuildLeadData(avgParams);
            e.heartRate = new HeartRate(F);
            // Stress CalcHQ band-pass weights differ, so the Stress runtime dump is used for the engine's own HQ (§M45)
            e.K = Fixtures.Constants(F, stress);
            return e;
        }

        public IEnumerable<BlockOut> Run(float[][] data)
        {
            int blockLength = preprocess.BlockLength;
            int history = preprocess.History;
            int blockIndex = 0;
            foreach (Preprocess.Block block in preprocess.Run(data))
            {
                double[][] detect = block.Det;
                byte[][] sat = block.Sat;
                // 1. R waves: detect per lead, then merge the leads.
                var allPeaks = new List<int>();
                var candidates = new int[12];
                for (int lead = 0; lead < 12; lead++)
                {
                    allPeaks.AddRange(PeakDetection.Detect(detect[lead], sat[lead], peakParams, thresholds[lead], emgNum, emgDen));
                    candidates[lead] = thresholds[lead].Candidates;
                }
                allPeaks.Sort();
                List<int> merged = allPeaks;
                if (allPeaks.Count >= 2)
                {
                    merged = PeakDetection.ChkCoincident(allPeaks, (int)F[131], (int)F[132], coincidentState);
                    merged = PeakDetection.DeleteShortRR(merged, (int)F[91]);
                }
                int lo = history / 2, hi = blockLength + history / 2;
                int[] rWaves = merged.Where(r => lo <= r && r < hi).ToArray();
                var result = new BlockOut { Block = blockIndex };
                if (rWaves.Length < 2)
                {
                    Trace.Block(blockIndex, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[15], Roi1 - (int)F[15], result);
                    yield return result;
                    blockIndex++;
                    continue;
                }
                // 2. Align, 3. classify, 4. average.
                int[] aligned = align.AlignComplexes(detect, sat, rWaves);
                int[] correlatedLeads, beatClass;
                double[][] corr = classify.Build(detect, sat, rWaves, aligned, blockIndex, blockLength, align.First, Roi0, Roi1, candidates,
                                                 out correlatedLeads, out beatClass);
                var segs = new SegOut[12];
                var correction = new double[rWaves.Length];
                for (int j = 0; j < rWaves.Length; j++) correction[j] = align.CorrRing[(align.Head + j) % 1000];
                for (int lead = 0; lead < 12; lead++)
                {
                    int beats = leadAverages[lead].Build(block.Avg[lead], sat[lead], rWaves, correlatedLeads, corr[lead], correction, blockIndex);
                    classify.SegCount[lead] = beats;
                    segs[lead] = leadAverages[lead].Segment(blockIndex);
                }
                // 5. QRS window, 6. heart rate, 7. stress HQ envelope.
                DetectMarkers(segs, blockIndex);
                if (!align.First) for (int j = 0; j < beatClass.Length; j++) beatClass[j] = 10;
                double hr, noisyHr;
                heartRate.Calc(rWaves, beatClass, out hr, out noisyHr);
                result.Hr = hr;
                result.NoisyHr = noisyHr;
                result.HasHq = true;
                result.Hq = new double[12][];
                if (computeHq)
                    for (int lead = 0; lead < 12; lead++)
                        if (RoiOk && segs[lead].OkB) result.Hq[lead] = IcmiStress.HqEnvelope(segs[lead].AvgB, Roi0, Roi1, K);
                align.Head = (align.Head + rWaves.Length) % 1000;
                result.HasSegs = true;
                result.Segs = segs;
                Trace.Block(blockIndex, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[15], Roi1 - (int)F[15], result);
                yield return result;
                blockIndex++;
            }
        }

        /// <summary><c>DetectQRSMarkers</c>: per-lead windows from AvgB until 10 leads have one (or 7 after block 15), then the global window.</summary>
        private void DetectMarkers(SegOut[] segs, int blockIndex)
        {
            if (RoiOk) return;
            int leadsWithRoi = 0;
            for (int lead = 0; lead < 12; lead++)
            {
                if (!leadRoiOk[lead])
                {
                    int qrsStart, qrsEnd;
                    bool ok = Roi.GetLeadRoi(roiParams, segs[lead].AvgB, out qrsStart, out qrsEnd);
                    leadRoiOk[lead] = ok;
                    leadRoi0[lead] = qrsStart;
                    leadRoi1[lead] = qrsEnd;
                    if (ok) leadsWithRoi++;
                }
                else leadsWithRoi++;
            }
            if (leadsWithRoi >= 10 || (leadsWithRoi > 6 && blockIndex > 15))
            {
                int qrsStart, qrsEnd;
                bool ok = Roi.GetGlobalRoi(leadRoi0, leadRoi1, leadRoiOk, out qrsStart, out qrsEnd);
                Roi0 = qrsStart;
                Roi1 = qrsEnd;
                RoiOk = ok;
            }
            if (!RoiOk && !roiStOk) DetectRoiSt(segs);
        }

        /// <summary><c>DetectROIST</c>: counts with the HQ flags (engine defect), global ROI from the ST flags.</summary>
        private void DetectRoiSt(SegOut[] segs)
        {
            int leadsWithRoi = 0;
            for (int lead = 0; lead < 12; lead++)
            {
                if (!stRoiOk[lead])
                {
                    int qrsStart, qrsEnd;
                    bool ok = Roi.GetLeadRoi(roiParams, segs[lead].AvgA, out qrsStart, out qrsEnd);
                    stRoiOk[lead] = ok;
                    stRoi0[lead] = qrsStart;
                    stRoi1[lead] = qrsEnd;
                    if (leadRoiOk[lead]) leadsWithRoi++;
                }
                else leadsWithRoi++;
            }
            if (leadsWithRoi >= 10)
            {
                int qrsStart, qrsEnd;
                bool ok = Roi.GetGlobalRoi(stRoi0, stRoi1, stRoiOk, out qrsStart, out qrsEnd);
                Roi0 = qrsStart;
                Roi1 = qrsEnd;
                roiStOk = ok;
            }
        }
    }
}
