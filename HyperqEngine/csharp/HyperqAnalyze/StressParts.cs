using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>HeartRate.CalcHeartRate</c> (state: last beat position − block length).</summary>
    internal sealed class HeartRate
    {
        private readonly int sampleRate, blockLength;
        private readonly double maxRrVariation;   // F134: largest RR SD / mean RR still counted as a clean HR
        private readonly double rrSdDivisor;      // F135: the RR SD limit is 2 / F135 seconds
        private readonly double minHr;            // F136: lowest HR (bpm); longer RR intervals are ignored
        private int lastBeatCarry;                // last beat of the previous block, relative to this block
        private const double MinCleanBeatShare = 0.25;   // fewer normal beats than this share: use all beats

        public HeartRate(IDictionary<int, double> F)
        {
            sampleRate = (int)F[Param.SampleRate];
            maxRrVariation = N.F(F[Param.MaxRrVariation]);
            rrSdDivisor = N.F(F[Param.RrSdDivisor]);
            minHr = N.F(F[Param.MinHr]);
            blockLength = sampleRate * Units.BlockSeconds;
        }

        /// <summary>hr: the clean heart rate (0 when the RR intervals vary too much); noisyHr: the same before that check.</summary>
        public void Calc(int[] rWaves, int[] beatClasses, out double hr, out double noisyHr)
        {
            int beatCount = rWaves.Length;
            double maxRr = N.F(Units.SecondsPerMinute / minHr);
            var beats = new List<int> { lastBeatCarry };
            for (int i = 0; i < beatCount; i++) if (beatClasses[i] != BeatClass.Unclassified) beats.Add(rWaves[i]);
            if (1.0 * beats.Count / beatCount < MinCleanBeatShare) beats = new List<int>(rWaves);
            lastBeatCarry = beats[beats.Count - 1] - blockLength;
            int rrCount = 0;
            double rrSum = 0.0, rrSumSq = 0.0;
            for (int i = 1; i < beats.Count; i++)
            {
                double rr = N.F(1.0 * (beats[i] - beats[i - 1]) / sampleRate);
                if (rr <= maxRr)
                {
                    rrSum = N.F(rrSum + rr);
                    rrSumSq = N.F(rrSumSq + rr * rr);
                    rrCount++;
                }
            }
            double meanRr, meanHr, rrSd;
            if (rrCount > 1)
            {
                meanRr = N.F(1.0 * rrSum / rrCount);
                meanHr = N.F(Units.SecondsPerMinute / meanRr);
                rrSd = N.F(1.0 / (rrCount - 1) * (rrSumSq - 1.0 * rrSum * rrSum / rrCount));
                rrSd = rrSd > 0.0 ? N.F(Math.Sqrt(rrSd)) : 0.0;
            }
            else { meanHr = 0.0; meanRr = 0.0; rrSd = 0.0; }
            if (meanHr <= minHr) { hr = 0.0; noisyHr = 0.0; return; }
            noisyHr = meanHr;
            double rrVariation = meanRr != 0.0 ? rrSd / meanRr : double.NaN;
            if (rrVariation > maxRrVariation || rrSd > 2.0 / rrSdDivisor) { hr = 0.0; return; }
            hr = meanHr;
        }
    }

    /// <summary>Stress engine S7: <c>NoiseControledHQ</c> → <c>AvgEcg_noise.Calculate</c> (Python: icmi_stress).</summary>
    internal static class IcmiStress
    {
        private const double MinUsedShare = 0.7;           // share of blocks with beats an average needs
        // Lenient fallback (F194): accept an average with plausible values.
        private const double FallbackMinUsedShare = 0.25;
        private const double FallbackRmsMin = 1.0, FallbackRmsMax = 10.0;      // µV
        private const double FallbackNoiseMin = 0.1, FallbackNoiseMax = 1.5;   // µV

        public struct Seg
        {
            public double Rms, Noise, Rel, Abs;
        }

        /// <summary><c>CalcHQValues(…, &amp;iCMIData)</c>: HF-QRS RMS in the QRS window, tail (noise) RMS, relative and absolute RAZ.</summary>
        private static void HqIcmi(double[] avgBeat, int roiStart, int roiEnd, IDictionary<int, double> F, Constants K,
                                   out double roiRms, out double tailRms, out double relRaz, out double absRaz)
        {
            if (roiStart == 0 || roiEnd == 0) { roiRms = tailRms = relRaz = absRaz = double.NaN; return; }
            double[] hf = Icmi.HfFilter(avgBeat, K);
            double roiSumSq = 0.0;
            for (int i = roiStart; i < roiEnd; i++) roiSumSq = N.F(roiSumSq + hf[i] * hf[i]);
            int tailLength = (int)F[Param.TailLength], tailGap = (int)F[Param.TailGap];
            double tailSumSq = Icmi.TailSumSq(hf, roiEnd, tailLength, tailGap);
            roiRms = N.F(Math.Sqrt(1.0 * roiSumSq / (roiEnd - roiStart)));
            tailRms = N.F(Math.Sqrt(1.0 * tailSumSq / tailLength));
            int edgeTrim = (int)F[Param.EnvelopeTrimMs];
            if (edgeTrim != 0) edgeTrim *= (int)(F[Param.SampleRate] / Units.MsPerSecond);
            double[] envelope = Icmi.HilbertAbs(hf, K);
            double[] envelopeInRoi = Arr.Slice(envelope, roiStart + edgeTrim, roiStart + edgeTrim + (roiEnd - roiStart + 1 - edgeTrim * 2));
            relRaz = Icmi.EstimateRaz(envelopeInRoi, 0.0, F[Param.RazUseEdges] != 0, true, out absRaz);
        }

        /// <summary>
        /// <c>AvgEcg_noise.Calculate</c>: for every block, average it with more and more neighbouring blocks (one on
        /// each side per step) until enough blocks are in and the tail noise is low enough; then take that average's
        /// HF-QRS RMS and noise.
        /// </summary>
        public static Seg[] Calculate(List<double[]> blockAvgs, List<int> beatCounts, int roiStart, int roiEnd,
                                      IDictionary<int, double> F, Constants K)
        {
            int blockCount = blockAvgs.Count;
            int beatLength = (int)F[Param.BeatLength];
            int maxHalfWidth = (int)(0.5 * (int)F[Param.NoiseMaxBlocks]);
            int minBlocks = (int)F[Param.NoiseMinBlocks];
            double maxTailNoise = N.F(F[Param.MaxTailNoise]);
            double fallbackEnabled = N.F(F[Param.NoiseFallback]);
            double fallbackMinSnr = N.F(F[Param.NoiseFallbackMinSnr]);
            var results = new Seg[blockCount];
            for (int i = 0; i < blockCount; i++)
            {
                var seg = new Seg { Rms = double.NaN, Noise = double.NaN, Rel = double.NaN, Abs = double.NaN };
                var sum = new double[beatLength];
                Array.Copy(blockAvgs[i], sum, beatLength);
                int usedBlocks = beatCounts[i] > 0 ? 1 : 0;
                int emptyBlocks = 0;
                bool cached = false;                           // hq of the unchanged window is reused (pure function)
                double sumRms = 0, sumTail = 0, sumRel = 0, sumAbs = 0;
                for (int halfWidth = 1; halfWidth < maxHalfWidth; halfWidth++)
                {
                    if (i + halfWidth < blockCount && i - halfWidth >= 0)
                    {
                        if (beatCounts[i + halfWidth] > 0)
                        {
                            double[] blockAvg = blockAvgs[i + halfWidth];
                            for (int t = 0; t < beatLength; t++) sum[t] = N.F(sum[t] + blockAvg[t]);
                            usedBlocks++;
                            cached = false;
                        }
                        else emptyBlocks++;
                        if (beatCounts[i - halfWidth] > 0)
                        {
                            double[] blockAvg = blockAvgs[i - halfWidth];
                            for (int t = 0; t < beatLength; t++) sum[t] = N.F(sum[t] + blockAvg[t]);
                            usedBlocks++;
                            cached = false;
                        }
                        else emptyBlocks++;
                    }
                    double usedShare = (usedBlocks + emptyBlocks) != 0 ? 1.0 * usedBlocks / (usedBlocks + emptyBlocks) : double.NaN;
                    if (usedBlocks < minBlocks || !(usedShare > MinUsedShare)) continue;
                    if (!cached)
                    {
                        HqIcmi(sum, roiStart, roiEnd, F, K, out sumRms, out sumTail, out sumRel, out sumAbs);
                        cached = true;
                    }
                    if (!(1.0 * sumTail / usedBlocks < maxTailNoise)) continue;
                    seg.Rms = N.F(1.0 * sumRms / usedBlocks);
                    seg.Noise = N.F(1.0 * sumTail / usedBlocks);
                    seg.Rel = sumRel;
                    seg.Abs = N.F(1.0 * sumAbs / usedBlocks);
                    break;
                }
                // Lenient fallback when no window passed: accept plausible RMS and noise values.
                if (fallbackEnabled != 0.0 && double.IsNaN(seg.Rms))
                {
                    double fbRms, fbTail, fbRel, fbAbs;
                    HqIcmi(sum, roiStart, roiEnd, F, K, out fbRms, out fbTail, out fbRel, out fbAbs);
                    double fallbackRms = usedBlocks != 0 ? N.F(1.0 * fbRms / usedBlocks) : double.NaN;
                    double fallbackNoise = usedBlocks != 0 ? N.F(1.0 * fbTail / usedBlocks) : double.NaN;
                    double fallbackSnr = fallbackNoise != 0.0 ? N.F(fallbackRms / fallbackNoise) : double.NaN;
                    double usedShare = (usedBlocks + emptyBlocks) != 0 ? 1.0 * usedBlocks / (usedBlocks + emptyBlocks) : double.NaN;
                    if (fallbackSnr >= fallbackMinSnr && usedShare > FallbackMinUsedShare && FallbackRmsMin < fallbackRms && fallbackRms < FallbackRmsMax
                        && FallbackNoiseMin < fallbackNoise && fallbackNoise < FallbackNoiseMax)
                    {
                        seg.Rms = fallbackRms;
                        seg.Noise = fallbackNoise;
                    }
                }
                results[i] = seg;
            }
            return results;
        }

        /// <summary><c>CalcHQ.CalcHQValues(…, retICMI = null)</c> envelope over [roiStart, roiEnd) (the per-block HQ map).</summary>
        public static double[] HqEnvelope(double[] avgBeat, int roiStart, int roiEnd, Constants K)
        {
            if (roiStart == 0 || roiEnd == 0) return new double[0];
            double[] hf = Icmi.HfFilter(avgBeat, K);
            var hfSquared = new double[hf.Length];
            for (int i = 0; i < hf.Length; i++) hfSquared[i] = N.F(hf[i] * hf[i]);
            double[] envelope = Filters.FirNoPhase(K.EnvFir, hfSquared);
            var hq = new double[roiEnd - roiStart];
            for (int i = roiStart; i < roiEnd; i++) hq[i - roiStart] = envelope[i] >= 0 ? N.F(Math.Sqrt(envelope[i])) : double.NaN;
            return hq;
        }
    }

    /// <summary>
    /// <c>BspAlgorithm.RecalcRCQ</c>, RCQ application type 101, Stress variant (Python: pyhq.exact.rcq).
    /// Names follow HyperQStress\BSP_Engine_Algorithm.Decompiled\README.md, which explains the algorithm.
    /// One "segment" is one 10 s block.
    /// </summary>
    internal sealed class Rcq
    {
        private readonly IDictionary<int, double> F;
        private double hrFractionOfMphr;           // F115: exercise HR must reach this share of MPHR (code 2)
        private double minAbs;                     // F63: min absolute drop, µV
        private double minRel;                     // F62: min relative drop, %; adjusted per test by CalcRelThreshold
        private double minSnr;                     // F61
        private double maxNoise;                   // F69: a segment with more noise RMS than this is dropped
        private readonly int adjLowHrAlg;          // F67 (HQ_AdjLowHRAlg, always 1)
        private readonly int adjAlgEnable;         // F68 (HQ_AdjAlgEnable)
        private readonly bool subtractNoise;       // F70
        private readonly bool extendWindow;        // F46
        private readonly bool lateralLeniency;     // F47
        private readonly double ageCenter;         // F157: age at the middle of the young-patient adjustment
        private readonly double ageTargetRel;      // F158: min relative drop (%) for young patients
        private readonly double ageSlope;          // F159
        private int startSeg, endSeg, onsetSegShifted, segShift, segCount;
        private double onset, offset, mphr;        // stress onset / recovery onset (s), max predicted HR
        private double[][] rms, noise;
        private int[] qrs;
        public double[] Diff = new double[Leads.Count], Rel = new double[Leads.Count];
        private readonly double[] nanRatio = new double[Leads.Count], snr = new double[Leads.Count];
        private readonly int[] aboveAbs = new int[Leads.Count];
        public int[] Status = new int[Leads.Count];
        public int Code = -1;
        // RCQSummary's other outputs (AlgorithmInterface.RCQData): per lead the baseline and nadir segment of the
        // drop (0 when there is none), the thresholds used (minRel after CalcRelThreshold), and the time frame.
        public int[] MaxDiffInd = new int[Leads.Count], MinDiffInd = new int[Leads.Count];
        public double MinRelUsed { get { return minRel; } }
        public double MinAbsUsed { get { return minAbs; } }
        public int StartSeg { get { return startSeg; } }
        public int EndSeg { get { return endSeg; } }

        // Fixed constants of RCQ.
        private const double LowHrReference = 0.85;      // CalcRelThreshold: peak HR is compared with 85 % of MPHR
        private const double LowHrMinRel = 40.0;          // ... and minRel is lowered no further than 40 %
        private const double LowHrMaxFraction = 0.8;      // ... and hrFractionOfMphr is capped at 0.8
        private const double LowHrMaxFractionF = 0.800000011920929;   // 0.8 as a float, as the engine compares it
        private const double MaxAgeCenter = 120.0;        // the age adjustment applies only below this F157
        private const double MinRmsAfterNoise = 0.01;     // µV: floor of RMS - noise (F70)
        private const double TenthsPerMicrovolt = 10.0;   // the absolute drop is rounded to 0.1 µV
        private const int HrMedianWidth = 5;              // Interpret: HR median filter
        private const double HrSpikeTolerance = 10.0;     // bpm: a raw HR this close to its median is kept
        private const double MaxNanRatioToInterpolate = 0.5;
        private const int MinInterpolationSpan = 4;       // segments between the first and last valid RMS
        private const double MaxRmsRise = 1.0, MaxRmsFall = 2.0;   // µV between segments; a bigger jump stops interpolation

        public Rcq(IDictionary<int, double> f)
        {
            F = f;
            hrFractionOfMphr = N.F(F[Param.HrFractionOfMphr]);
            minAbs = N.F(F[Param.MinAbsReduction]);
            minRel = N.F(F[Param.MinRelReduction]);
            minSnr = N.F(F[Param.MinSnr]);
            maxNoise = N.F(F[Param.MaxNoise]);
            adjLowHrAlg = (int)F[Param.AdjLowHrAlg];
            adjAlgEnable = (int)F[Param.AdjAlgEnable];
            subtractNoise = F[Param.SubtractNoise] != 0;
            extendWindow = F[Param.ExtendTimeFrame] != 0;
            lateralLeniency = F[Param.LateralLeniency] != 0;
            ageCenter = N.F(F[Param.AgeCenter]);
            ageTargetRel = N.F(F[Param.AgeTargetRel]);
            ageSlope = N.F(F[Param.AgeSlope]);
        }

        /// <summary><c>Math&lt;T&gt;.round</c>: x − floor(x) ≥ 0.5 → ceil; NaN/inf → int.MinValue.</summary>
        private static int Rnd(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return int.MinValue;
            return x - Math.Floor(x) >= 0.5 ? (int)Math.Ceiling(x) : (int)Math.Floor(x);
        }

        private static double MedianF(double[] x)
        {
            var sorted = (double[])x.Clone();
            Icmi.EngineSort(sorted, null);
            return sorted[sorted.Length / 2];
        }

        /// <summary>restHR + F54 × (MPHR − restHR), restHR = the mean HR before the stress onset.</summary>
        private double TargetHr(double[] hr)
        {
            int onsetSeg = (int)Math.Floor(N.F(1.0 * onset / Units.BlockSeconds));
            double hrSum = 0.0;
            int hrCount = 0;
            for (int i = 0; i < onsetSeg; i++)
            {
                if (!double.IsNaN(hr[i]) && hr[i] > 0.0) { hrSum = N.F(hrSum + hr[i]); hrCount++; }
            }
            if (hrCount == 0) return 0.0;
            double restHr = N.F(1.0 * hrSum / hrCount);
            double adjFraction = N.F(F[Param.AdjAlgPercent]);
            if (adjFraction > 1.0) adjFraction = N.F(adjFraction / Units.Percent);
            return N.F(restHr + adjFraction * N.F(mphr - restHr));
        }

        /// <summary><c>RCQ.GetTimeFrame</c>: the analysed segments [startSeg, endSeg).</summary>
        private bool GetTimeFrame(double[] hr, int shift)
        {
            int startShiftSec = (int)F[Param.TimeFrameStartShift], endShiftSec = (int)F[Param.TimeFrameEndShift];
            int medianWidth = 5;
            double hrTolerance = N.F(5.0);
            if (onset < 0.0) return false;
            int onsetSeg = Rnd(1.0 * onset / Units.BlockSeconds);
            onsetSegShifted = Math.Max(0, onsetSeg + shift);
            startSeg = Math.Max(0, Rnd(1.0 * (onset + N.F(startShiftSec)) / Units.BlockSeconds) + shift);
            int offsetSeg;
            if (offset < onset)
            {
                endSeg = segCount;
                offsetSeg = segCount;
            }
            else
            {
                int endSegRaw = Rnd(N.F(1.0 * (offset + N.F(endShiftSec)) / Units.BlockSeconds));
                endSeg = endSegRaw + shift >= segCount ? segCount : endSegRaw + shift;
                int offsetSegRaw = Rnd(1.0 * offset / Units.BlockSeconds);
                offsetSeg = offsetSegRaw >= segCount ? segCount : offsetSegRaw;
            }
            // Close the window early once the (5-segment median smoothed) HR reaches the target HR.
            if (mphr > 0.0 && adjAlgEnable != 0)
            {
                double targetHr = TargetHr(hr);
                if (targetHr > 0.0)
                {
                    int searchStart = startSeg <= onsetSeg + shift ? onsetSeg + shift : startSeg;
                    int lastBelowTarget = searchStart;
                    bool reached = false;
                    int searchFrom = medianWidth / 2 <= searchStart ? searchStart : medianWidth / 2;
                    int searchTo = offsetSeg >= segCount - medianWidth / 2 ? segCount - medianWidth / 2 : offsetSeg;
                    for (int i = searchFrom; i < searchTo; i++)
                    {
                        if (reached) break;
                        double median = MedianF(Arr.Slice(hr, i - medianWidth / 2, i - medianWidth / 2 + medianWidth));
                        double hrSmoothed = !(Math.Abs(N.F(hr[i] - median)) > hrTolerance) ? hr[i] : median;
                        if (hrSmoothed < targetHr || double.IsNaN(hrSmoothed)) lastBelowTarget = i;
                        else reached = true;
                    }
                    if (lastBelowTarget == offsetSeg - 1) lastBelowTarget++;
                    int closeAt = lastBelowTarget + shift + N.FloorDiv(endShiftSec, Units.BlockSeconds);
                    endSeg = closeAt >= endSeg ? endSeg : closeAt;
                }
            }
            return endSeg - startSeg >= 2;
        }

        private bool ValidTimeFrame() { return endSeg - startSeg >= 2; }

        /// <summary><c>RCQ.CalcRelThreshold</c>: lowers minRel for a low peak HR, raises it for young patients.</summary>
        private void CalcRelThreshold(double[] hr)
        {
            if (mphr > 0.0 && adjLowHrAlg > 0)
            {
                double peakHr; int peakIndex;
                Arr.MaxArrOk(hr, out peakHr, out peakIndex);
                double hrReached = peakHr / (LowHrReference * mphr);
                double scaledRel = !(LowHrMinRel > minRel * hrReached * hrReached) ? minRel * hrReached * hrReached : LowHrMinRel;
                double lowHrRel = N.F(scaledRel);
                minRel = !(minRel < lowHrRel) ? lowHrRel : minRel;
                hrFractionOfMphr = !(hrFractionOfMphr < LowHrMaxFractionF) ? LowHrMaxFraction : hrFractionOfMphr;
            }
            double defaultMinRel = N.F(F[Param.MinRelReduction]);
            if (mphr > 0.0 && 0.0 < ageCenter && ageCenter < MaxAgeCenter && ageTargetRel >= defaultMinRel)
            {
                double ageMinusCenter = N.F(Units.MphrBase - mphr - ageCenter);
                minRel = N.F(minRel - (ageTargetRel - defaultMinRel) * (1.0 / (1.0 + N.Exp((0.0 - ageSlope) * ageMinusCenter)) - 1.0));
            }
        }

        /// <summary><c>RCQ.BuildSNRArray</c>: rms / noise per segment; also drops noisy segments from <c>rms</c>.</summary>
        private double[] BuildSnrArray(int lead)
        {
            double[] leadRms = rms[lead], leadNoise = noise[lead];
            var snrValues = new double[segCount];
            for (int i = 0; i < segCount; i++)
            {
                if (leadNoise[i] != 0.0) snrValues[i] = N.F(leadRms[i] / leadNoise[i]);
                else snrValues[i] = (leadRms[i] == 0.0 || double.IsNaN(leadRms[i])) ? double.NaN
                           : (leadRms[i] > 0 ? double.PositiveInfinity : double.NegativeInfinity);
                if (leadNoise[i] > maxNoise) leadRms[i] = double.NaN;
                if (subtractNoise)
                {
                    double rmsMinusNoise = leadRms[i] - leadNoise[i];
                    leadRms[i] = N.F(MinRmsAfterNoise > rmsMinusNoise ? MinRmsAfterNoise : rmsMinusNoise);
                }
            }
            return snrValues;
        }

        /// <summary><c>RCQ.BuildDiffArray</c>: for each baseline segment, its drop to the lowest later segment.</summary>
        private double[] BuildDiffArray(int lead, int shift, out int[] nadirIndex)
        {
            var rmsWithEnd = new double[segCount + 1];
            Array.Copy(rms[lead], rmsWithEnd, segCount);
            rmsWithEnd[segCount] = double.NaN;                // rms[n]: no on-line value → NaN
            int nadirSearchStart = shift - segShift + (int)Math.Floor(onset / Units.BlockSeconds);
            var drops = new List<double>();
            var nadirs = new List<int>();
            for (int i = startSeg; i < endSeg; i++)
            {
                int searchFrom = i <= nadirSearchStart ? nadirSearchStart : i;
                double[] later = Arr.Slice(rmsWithEnd, searchFrom, endSeg + 1);
                double nadir; int nadirOffset;
                if (Arr.MinArrOk(later, out nadir, out nadirOffset))
                {
                    drops.Add(N.F(rmsWithEnd[i] - nadir));
                    nadirs.Add(searchFrom + nadirOffset);
                }
                else
                {
                    drops.Add(0.0);
                    nadirs.Add(-1);
                }
            }
            nadirIndex = nadirs.ToArray();
            return drops.ToArray();
        }

        /// <summary><c>RCQ.CalcRCQPerLead</c>: Diff, Rel, NaN ratio and SNR of every lead.</summary>
        private void CalcRcqPerLead(int shift)
        {
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                double[] snrValues = BuildSnrArray(lead);
                int[] nadirIndex;
                double[] drops = BuildDiffArray(lead, shift, out nadirIndex);
                double maxDrop; int baselineOffset;
                if (Arr.MaxArrOk(drops, out maxDrop, out baselineOffset))
                {
                    double baselineRms = rms[lead][startSeg + baselineOffset];
                    double nadirRms = N.F(baselineRms - drops[baselineOffset]);
                    Diff[lead] = N.F(baselineRms - nadirRms);
                    Rel[lead] = N.F(1.0 - nadirRms / baselineRms);
                    MaxDiffInd[lead] = startSeg + baselineOffset;
                    MinDiffInd[lead] = nadirIndex[baselineOffset];
                }
                else
                {
                    Diff[lead] = 0.0;
                    Rel[lead] = 0.0;
                    MaxDiffInd[lead] = 0;
                    MinDiffInd[lead] = 0;
                }
                int nanCount = 0;
                for (int i = startSeg; i < endSeg; i++) if (double.IsNaN(rms[lead][i])) nanCount++;
                nanRatio[lead] = N.F(1.0 * nanCount / (endSeg - startSeg + 1));
                double leadSnr; int snrIndex;
                if (!Arr.MaxArrOk(Arr.Slice(snrValues, 0, endSeg), out leadSnr, out snrIndex)) leadSnr = double.NaN;
                if (double.IsNaN(leadSnr) || startSeg < 2)
                {
                    leadSnr = double.NaN;
                    for (int i = 0; i < endSeg; i++) if (!double.IsNaN(snrValues[i])) { leadSnr = snrValues[i]; break; }
                }
                snr[lead] = leadSnr;
            }
        }

        /// <summary><c>RCQ.CalcRCQ</c>: the lead status (1 positive, 0 negative, −1 noisy).</summary>
        private void CalcRcq()
        {
            double maxNanRatio = N.F(F[Param.MaxNanRatio]);
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                if (ValidTimeFrame())
                {
                    aboveAbs[lead] = N.F(Rnd(Diff[lead] * TenthsPerMicrovolt)) >= TenthsPerMicrovolt * minAbs ? 1 : 0;
                    if (double.IsNaN(snr[lead])) Status[lead] = LeadStatus.Noisy;
                    else if (snr[lead] >= minSnr && N.F(Rnd(Rel[lead] * Units.Percent)) >= minRel && aboveAbs[lead] == 1) Status[lead] = LeadStatus.Positive;
                    else if (snr[lead] < minSnr || nanRatio[lead] > maxNanRatio)
                        Status[lead] = (lateralLeniency && lead >= Leads.III && lead <= Leads.AVF) ? LeadStatus.Negative : LeadStatus.Noisy;
                    else Status[lead] = LeadStatus.Negative;
                }
                else Status[lead] = LeadStatus.Negative;
            }
        }

        /// <summary>The patient-level result code (Summary.Build turns it into the HQSummary text).</summary>
        private void Interpret(double[] hr)
        {
            int minPreOnsetSec = (int)F[Param.MinPreOnsetSec], minPostOffsetSec = (int)F[Param.MinPostOffsetSec], minExerciseSec = (int)F[Param.MinExerciseSec];
            double minHrRise = N.F(F[Param.MinHrRise]);
            int maxQrsWidth = (int)F[Param.MaxQrsWidth], minPositiveLeads = (int)F[Param.MinPositiveLeadsStress], maxPositiveForNegative = (int)F[Param.MaxPositiveForNegativeStress];
            Code = -1;
            int onsetSeg = (int)Math.Floor(N.F(1.0 * onset / Units.BlockSeconds));
            int offsetSeg = (int)Math.Floor(N.F(1.0 * offset / Units.BlockSeconds));
            bool enoughRest = onset >= N.F(minPreOnsetSec);
            bool enoughRecovery = N.F(segCount * Units.BlockSeconds) - offset >= N.F(minPostOffsetSec);
            int positiveLeads = 0, noisyLeads = 0;
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                if (Status[lead] == LeadStatus.Positive) positiveLeads++;
                if (Status[lead] == LeadStatus.Noisy || Status[lead] == LeadStatus.PostureChange) noisyLeads++;
            }
            if (!ValidTimeFrame()) { Code = ResultCode.NoTimeFrame; return; }
            if (offset - onset < N.F(minExerciseSec)) { Code = ResultCode.ExerciseTooShort; return; }
            if (qrs[1] - qrs[0] + 1 > maxQrsWidth) { Code = ResultCode.QrsTooWide; return; }
            if (positiveLeads >= minPositiveLeads) { Code = ResultCode.Positive; return; }
            double[] hrFiltered = HrMedianWidth > segCount ? (double[])hr.Clone() : CMedian.MedianFilter(hr, HrMedianWidth);
            for (int j = 0; j < segCount; j++)
            {
                if (Math.Abs(N.F(hrFiltered[j] - hr[j])) < HrSpikeTolerance)
                {
                    hrFiltered[j] = hr[j];
                    if (hrFiltered[j] == 0.0) hrFiltered[j] = double.NaN;
                }
            }
            double peakExerciseHr, minRestHr; int index;
            bool hasPeak = Arr.MaxArrOk(Arr.Slice(hrFiltered, onsetSeg, offsetSeg + 1), out peakExerciseHr, out index);
            bool hasRest = Arr.MinArrOk(Arr.Slice(hrFiltered, 0, onsetSeg), out minRestHr, out index);
            if (hasPeak && hasRest && (peakExerciseHr <= minRestHr * (1.0 + minHrRise) || peakExerciseHr < hrFractionOfMphr * mphr)) { Code = ResultCode.HrRiseTooLow; return; }
            if (!enoughRest) { Code = ResultCode.RestTooShort; return; }
            if (!enoughRecovery) { Code = ResultCode.RecoveryTooShort; return; }
            if (positiveLeads > maxPositiveForNegative) { Code = ResultCode.Equivocal; return; }
            if (positiveLeads > 0 && positiveLeads + noisyLeads > maxPositiveForNegative) { Code = ResultCode.PoorSignal; return; }
            if (positiveLeads == 0 && positiveLeads + noisyLeads > maxPositiveForNegative + 1) { Code = ResultCode.PoorSignal; return; }
            Code = ResultCode.Negative;
        }

        /// <summary>Fills the NaN gaps of a mostly valid RMS trend by cubic interpolation (before the code-7 retry).</summary>
        private void Interpolate()
        {
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                if (!(nanRatio[lead] < MaxNanRatioToInterpolate)) continue;
                var validX = new List<double>();
                var validY = new List<double>();
                int first = -1, last = -1;
                for (int k = 0; k < segCount; k++)
                {
                    if (!double.IsNaN(rms[lead][k]))
                    {
                        if (first == -1) first = k;
                        last = k;
                        validX.Add(k);
                        validY.Add(rms[lead][k]);
                    }
                }
                if (last - first <= MinInterpolationSpan) continue;
                bool jump = false;
                for (int i = 1; i < validY.Count; i++)
                    if (validY[i] - validY[i - 1] > MaxRmsRise || validY[i] - validY[i - 1] < -MaxRmsFall) { jump = true; break; }
                if (jump) continue;
                var xi = new double[last - first];
                for (int i = 0; i < xi.Length; i++) xi[i] = first + i;
                double[] yi = PcInterp(validX.ToArray(), validY.ToArray(), xi);
                double minValue; int minIndex;
                Arr.MinArrOk(yi, out minValue, out minIndex);
                if (minValue > 0.0)
                    for (int m = first; m < last; m++) rms[lead][m] = yi[m - first];
            }
        }

        /// <summary>Piecewise cubic (4-point Lagrange) interpolation of y(x) at xi.</summary>
        private static double[] PcInterp(double[] x, double[] y, double[] xi)
        {
            int pointCount = x.Length, queryCount = xi.Length;
            double[] yi = Arr.Filled(queryCount, double.NaN);
            int i = 0;
            while (i < queryCount && xi[i] <= x[0]) i++;
            for (int j = 1; j < pointCount; j++)
            {
                while (i < queryCount && xi[i] <= x[j])
                {
                    int k = j - 1;
                    if (k == 0) k = 1;
                    if (k > pointCount - 3) k = pointCount - 3;
                    double x0 = x[k - 1], x1 = x[k], x2 = x[k + 1], x3 = x[k + 2];
                    double xq = xi[i];
                    double den0 = N.F((x0 - x1) * (x0 - x2) * (x0 - x3));
                    double den1 = N.F((x1 - x0) * (x1 - x2) * (x1 - x3));
                    double den2 = N.F((x2 - x0) * (x2 - x1) * (x2 - x3));
                    double den3 = N.F((x3 - x0) * (x3 - x1) * (x3 - x2));
                    double num0 = N.F((xq - x1) * (xq - x2) * (xq - x3));
                    double num1 = N.F((xq - x0) * (xq - x2) * (xq - x3));
                    double num2 = N.F((xq - x0) * (xq - x1) * (xq - x3));
                    double num3 = N.F((xq - x0) * (xq - x1) * (xq - x2));
                    yi[i] = N.F(y[k - 1] * num0 / den0 + y[k] * num1 / den1 + y[k + 1] * num2 / den2 + y[k + 2] * num3 / den3);
                    i++;
                }
            }
            return yi;
        }

        /// <summary>RecalcRCQ(rms, noise, hr, qrs, onset, offset, mphr) for the Stress engine.</summary>
        public void Recalc(double[][] rmsIn, double[][] noiseIn, double[] hrIn, int[] qrsIn, double onsetIn, double offsetIn, double mphrIn)
        {
            segCount = hrIn.Length;
            rms = new double[Leads.Count][];
            noise = new double[Leads.Count][];
            for (int lead = 0; lead < Leads.Count; lead++)
            {
                rms[lead] = new double[segCount];
                noise[lead] = new double[segCount];
                for (int i = 0; i < segCount; i++) { rms[lead][i] = N.F(rmsIn[lead][i]); noise[lead][i] = N.F(noiseIn[lead][i]); }
            }
            var hr = new double[segCount];
            for (int i = 0; i < segCount; i++) hr[i] = N.F(hrIn[i]);
            qrs = new[] { qrsIn[0], qrsIn[1] };
            onset = N.F(onsetIn);
            offset = N.F(offsetIn);
            mphr = N.F(mphrIn);
            segShift = (int)Math.Floor((int)F[Param.AverageBBlocks] / 2.0);
            Code = -1;
            if (!GetTimeFrame(hr, 0)) return;
            CalcRelThreshold(hr);
            CalcRcqPerLead(segShift);
            CalcRcq();
            Interpret(hr);
            if (Code == ResultCode.PoorSignal)
            {
                Interpolate();
                CalcRcqPerLead(segShift);
                CalcRcq();
                Interpret(hr);
            }
            else if (Code == ResultCode.HrRiseTooLow && extendWindow)
                throw new NotSupportedException("ExtendTimeFrame (F46 != 0) is not ported");
        }
    }
}
