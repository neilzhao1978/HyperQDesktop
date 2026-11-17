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
        // The global QRS window is set once 10 leads have one, or more than 6 after block 15.
        private const int RoiLeads = 10, RoiLeadsLate = 6, RoiLateBlock = 15;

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
        private readonly bool[] leadRoiOk = new bool[Leads.Count];
        private readonly int[] leadRoi0 = new int[Leads.Count], leadRoi1 = new int[Leads.Count];
        // Fallback window from the ST averages (AvgA), used only while the HQ window is not confirmed.
        private bool roiStOk;
        public bool RoiStOk { get { return roiStOk; } }
        private readonly bool[] stRoiOk = new bool[Leads.Count];
        private readonly int[] stRoi0 = new int[Leads.Count], stRoi1 = new int[Leads.Count];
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
            int sampleRate = (int)F[Param.SampleRate];
            e.preprocess = new Preprocess(F);
            e.peakParams = new PeakParams
            {
                SampleRate = (int)F[Param.SampleRate],
                MinRr = (int)F[Param.MinRr],
                ShortRr = (int)F[Param.ShortRr],
                SatMax = F[Param.SatMax],
                BaselineLen = (int)F[Param.DetectionMedianLength],
                AmplitudeFloor = F[Param.PeakAmplitudeFloor],
                History = (int)F[Param.History],
                RingLength = (int)F[Param.ThresholdRingLength],
                SdFactor = F[Param.ThresholdSdFactor]
            };
            e.thresholds = new ThresholdState[Leads.Count];
            for (int lead = 0; lead < Leads.Count; lead++)
                e.thresholds[lead] = new ThresholdState(e.peakParams.RingLength, e.peakParams.SdFactor, e.peakParams.History);
            AlignParams alignParams = Fixtures.AlignParams(F);
            e.align = new AlignState { Aligners = new PeakAlignment[AlignState.AlignLeadCount] };
            for (int i = 0; i < AlignState.AlignLeadCount; i++) e.align.Aligners[i] = new PeakAlignment(alignParams);
            double[] qrsNum, qrsDen;
            Fixtures.S5Coefficients("QRSMarkers", out qrsNum, out qrsDen);
            Fixtures.S5Coefficients("EMG", out e.emgNum, out e.emgDen);
            e.roiParams = RoiParams.FromFields(F, qrsNum, qrsDen);
            e.roiParams.Stress = stress;
            var exParams = new ExParams
            {
                SampleRate = sampleRate,
                TemplateCorr = F[Param.TemplateCorr],
                UpdateCorr = F[Param.TemplateUpdateCorr],
                ArrLen = (int)F[Param.BeatLength],
                QrsLen = (int)F[Param.QrsCompareLength] + 1,
                Num = e.emgNum,
                Den = e.emgDen,
                Roi = e.roiParams
            };
            e.classify = new CorrState
            {
                Examiners = new ExamineComplexes[Leads.Count],
                SampleRate = sampleRate,
                MinBeatCorr = F[Param.MinBeatCorr]
            };
            for (int lead = 0; lead < Leads.Count; lead++) e.classify.Examiners[lead] = new ExamineComplexes(exParams);
            var avgParams = new AvgParams
            {
                SampleRate = sampleRate,
                MinBeatCorr = F[Param.MinAverageCorr],
                MinBeatsPerBlock = (int)F[Param.MinBeatsPerBlock],
                MinBeatShare = F[Param.MinBeatShare],
                LongStep = (int)F[Param.LongBeatStep],
                BeatLength = (int)F[Param.BeatLength],
                PreR = (int)F[Param.PreR],
                PreRLong = (int)F[Param.PreRLong],
                BaseLen = (int)F[Param.BaselineLength],
                BaseOff = (int)F[Param.BaselineOffset],
                WinA = Math.Min((int)F[Param.AverageABlocks], BuildLeadData.MaxWindowBlocks),
                WinB = Math.Min((int)F[Param.AverageBBlocks], BuildLeadData.MaxWindowBlocks),
                MinA = (int)F[Param.MinAverageABlocks],
                MinB = (int)F[Param.MinAverageBBlocks],
                MinCorrelatedLeads = (int)F[Param.MinCorrelatedLeads],
                History = (int)F[Param.History],
                Fine = F[Param.FineAlign] != 0
            };
            e.leadAverages = new BuildLeadData[Leads.Count];
            for (int lead = 0; lead < Leads.Count; lead++) e.leadAverages[lead] = new BuildLeadData(avgParams);
            e.heartRate = new HeartRate(F);
            // Stress CalcHQ band-pass weights differ, so the Stress runtime dump is used for the engine's own HQ (§M45)
            e.K = Fixtures.Constants(F, stress);
            return e;
        }

        /// <summary>The whole recording at once (HyperqAnalyze): one output per 10 s block.</summary>
        public IEnumerable<BlockOut> Run(float[][] data)
        {
            IEnumerator<Preprocess.Block> blocks = preprocess.Run(data).GetEnumerator();
            while (true)
            {
                bool more;
                using (Profile.Stage("preprocess")) more = blocks.MoveNext();
                if (!more) break;
                yield return Analyze(blocks.Current);
            }
        }

        /// <summary>Samples received so far (per lead).</summary>
        public int SamplesReceived { get { return preprocess.SamplesReceived; } }

        /// <summary><c>BspAlgorithm.SetData</c>: adds <paramref name="count"/> samples of the 12 leads.</summary>
        public void Append(float[][] samples, int count)
        {
            using (Profile.Stage("preprocess")) preprocess.Append(samples, count);
        }

        /// <summary><c>BspAlgorithm.AnalyzeData</c>: analyses the next 10 s block once all of its samples are in.</summary>
        public bool TryAnalyzeNext(out BlockOut result)
        {
            Preprocess.Block block;
            bool ready;
            using (Profile.Stage("preprocess")) ready = preprocess.TryNext(out block);
            result = ready ? Analyze(block) : null;
            return ready;
        }

        private int blockIndex;                              // the next block's number

        private BlockOut Analyze(Preprocess.Block block)
        {
            int blockLength = preprocess.BlockLength;
            int history = preprocess.History;
            double[][] detect = block.Det;
            byte[][] sat = block.Sat;
            // 1. R waves: detect per lead, then merge the leads.
            var allPeaks = new List<int>();
            var candidates = new int[Leads.Count];
            using (Profile.Stage("peak detection"))
            {
                var leadPeaks = new List<int>[Leads.Count];
                Workers.ForEach(Leads.Count, lead =>
                {
                    leadPeaks[lead] = PeakDetection.Detect(detect[lead], sat[lead], peakParams, thresholds[lead], emgNum, emgDen);
                    candidates[lead] = thresholds[lead].Candidates;
                });
                for (int lead = 0; lead < Leads.Count; lead++) allPeaks.AddRange(leadPeaks[lead]);
            }
            allPeaks.Sort();
            List<int> merged = allPeaks;
            if (allPeaks.Count >= 2)
            {
                merged = PeakDetection.ChkCoincident(allPeaks, (int)F[Param.CoincidenceDistance], (int)F[Param.MinCoincidentLeads], coincidentState);
                merged = PeakDetection.DeleteShortRR(merged, (int)F[Param.MinRr]);
            }
            int lo = history / 2, hi = blockLength + history / 2;
            int[] rWaves = merged.Where(r => lo <= r && r < hi).ToArray();
            var result = new BlockOut { Block = blockIndex };
            if (rWaves.Length < 2)
            {
                Trace.Block(blockIndex, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[Param.PreR], Roi1 - (int)F[Param.PreR], result);
                blockIndex++;
                return result;
            }
            // 2. Align, 3. classify, 4. average.
            int[] aligned;
            using (Profile.Stage("align")) aligned = align.AlignComplexes(detect, sat, rWaves);
            int[] correlatedLeads, beatClass;
            double[][] corr;
            using (Profile.Stage("classify")) corr = classify.Build(detect, sat, rWaves, aligned, blockIndex, blockLength, align.First, Roi0, Roi1, candidates,
                                             out correlatedLeads, out beatClass);
            var segs = new SegOut[Leads.Count];
            var correction = new double[rWaves.Length];
            for (int j = 0; j < rWaves.Length; j++) correction[j] = align.CorrRing[(align.Head + j) % AlignState.CorrRingSize];
            using (Profile.Stage("average"))
                Workers.ForEach(Leads.Count, lead =>
                {
                    int beats = leadAverages[lead].Build(block.Avg[lead], sat[lead], rWaves, correlatedLeads, corr[lead], correction, blockIndex);
                    classify.SegCount[lead] = beats;
                    segs[lead] = leadAverages[lead].Segment(blockIndex);
                });
            // 5. QRS window, 6. heart rate, 7. stress HQ envelope.
            using (Profile.Stage("QRS window")) DetectMarkers(segs, blockIndex);
            if (!align.First) for (int j = 0; j < beatClass.Length; j++) beatClass[j] = BeatClass.Normal;
            double hr, noisyHr;
            heartRate.Calc(rWaves, beatClass, out hr, out noisyHr);
            result.Hr = hr;
            result.NoisyHr = noisyHr;
            result.HasHq = true;
            result.Hq = new double[Leads.Count][];
            if (computeHq)
                using (Profile.Stage("HQ envelope"))
                for (int lead = 0; lead < Leads.Count; lead++)
                    if (RoiOk && segs[lead].OkB) result.Hq[lead] = IcmiStress.HqEnvelope(segs[lead].AvgB, Roi0, Roi1, K);
            align.Head = (align.Head + rWaves.Length) % AlignState.CorrRingSize;
            result.HasSegs = true;
            result.Segs = segs;
            Trace.Block(blockIndex, RoiOk ? 1 : (roiStOk ? -1 : 0), Roi0 - (int)F[Param.PreR], Roi1 - (int)F[Param.PreR], result);
            blockIndex++;
            return result;
        }

        /// <summary><c>DetectQRSMarkers</c>: per-lead windows from AvgB until 10 leads have one (or 7 after block 15), then the global window.</summary>
        private void DetectMarkers(SegOut[] segs, int blockIndex)
        {
            if (RoiOk) return;
            int leadsWithRoi = 0;
            for (int lead = 0; lead < Leads.Count; lead++)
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
            if (leadsWithRoi >= RoiLeads || (leadsWithRoi > RoiLeadsLate && blockIndex > RoiLateBlock))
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
            for (int lead = 0; lead < Leads.Count; lead++)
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
            if (leadsWithRoi >= RoiLeads)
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
