using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>FFT_Data</c> (DIF butterflies + bit-reversal), double arithmetic.</summary>
    internal sealed class Fft
    {
        private readonly int size, stages;
        private readonly double[] cosTable, sinTable;
        private readonly int[] bitReverse;

        public Fft(int size, double[] cosT, double[] sinT)
        {
            this.size = size;
            stages = 1;
            int power = 2;
            while (power < size + 1 && power != size) { stages++; power *= 2; }
            int half = size / 2;
            if (cosT != null) { cosTable = cosT; sinTable = sinT; }
            else
            {
                cosTable = new double[half];
                sinTable = new double[half];
                for (int i = 0; i < half; i++)
                {
                    cosTable[i] = N.Cos(Math.PI * 2.0 * i / size);
                    sinTable[i] = N.Sin(Math.PI * 2.0 * i / size);
                }
            }
            bitReverse = new int[size];
            int filled = 1, step = half;
            while (filled < size)
            {
                for (int j = filled; j < 2 * filled; j++) bitReverse[j] = bitReverse[j - filled] + step;
                filled *= 2;
                step /= 2;
            }
        }

        public void Run(double[] inRe, double[] inIm, bool inverse, out double[] outRe, out double[] outIm)
        {
            var re = new double[size];
            var im = new double[size];
            Array.Copy(inRe, re, Math.Min(inRe.Length, size));
            if (inIm != null) Array.Copy(inIm, im, Math.Min(inIm.Length, size));
            int span = size;
            int twiddleStep = 1;
            for (int stage = 0; stage < stages; stage++)
            {
                span /= 2;
                int j = 0;
                while (j < size)
                {
                    for (int k = 0; k < span; k++)
                    {
                        int twiddle = k * twiddleStep;
                        double diffRe = re[j] - re[j + span];
                        double diffIm = im[j] - im[j + span];
                        double rotRe, rotIm;
                        if (!inverse)
                        {
                            rotRe = diffRe * cosTable[twiddle] - diffIm * sinTable[twiddle];
                            rotIm = diffRe * sinTable[twiddle] + diffIm * cosTable[twiddle];
                        }
                        else
                        {
                            rotRe = diffRe * cosTable[twiddle] + diffIm * sinTable[twiddle];
                            rotIm = (0.0 - diffRe) * sinTable[twiddle] + diffIm * cosTable[twiddle];
                        }
                        re[j] = re[j] + re[j + span];
                        im[j] = im[j] + im[j + span];
                        re[j + span] = rotRe;
                        im[j + span] = rotIm;
                        j++;
                    }
                    j += span;
                }
                twiddleStep = twiddleStep + twiddleStep;
            }
            outRe = new double[size];
            outIm = new double[size];
            for (int i = 0; i < size; i++) { outRe[i] = re[bitReverse[i]]; outIm[i] = im[bitReverse[i]]; }
        }
    }

    /// <summary>S7 constant tables (runtime dump for FFT twiddles, FFT weights and envelope FIR; Hilbert IIR computed).</summary>
    internal sealed class Constants
    {
        public double[] FftCos, FftSin, HqWeight, EnvFir, HilNum, HilDen;
        private Fft _fft;

        public Fft Fft512
        {
            get { lock (this) return _fft ?? (_fft = new Fft(HqWeight.Length, FftCos, FftSin)); }
        }
    }

    internal sealed class RestLeadResult
    {
        public double RelPct, Abs, Noise, RoiRms, Tail;
        public bool Valid;
        public double[] Hf, Env;
    }

    /// <summary>ICMI path: HF filter, Hilbert envelope, EstimateRAZ, Rest CalcICMI and GetDiag (Python: pyhq.exact.icmi).</summary>
    internal static class Icmi
    {
        // UB-7: past the HF buffer the original reads this many zero samples, then NaN (its heap layout).
        private const int Ub7ZeroCount = 12;

        /// <summary><c>Math&lt;float&gt;.Sort</c>: Hoare quicksort (pivot in the middle), optionally permuting order.</summary>
        public static void EngineSort(double[] arr, int[] order)
        {
            if (arr.Length > 0) SortRec(arr, order, 0, arr.Length - 1);
        }

        private static void SortRec(double[] arr, int[] order, int lo, int hi)
        {
            int i = lo, j = hi;
            double pivot = arr[(lo + hi) / 2];
            while (true)
            {
                if (arr[i] < pivot && i < hi) { i++; continue; }
                while (pivot < arr[j] && j > lo) j--;
                if (i <= j)
                {
                    double tmp = arr[i]; arr[i] = arr[j]; arr[j] = tmp;
                    if (order != null) { int tmpOrder = order[i]; order[i] = order[j]; order[j] = tmpOrder; }
                    i++; j--;
                }
                if (i > j) break;
            }
            if (lo < j) SortRec(arr, order, lo, j);
            if (i < hi) SortRec(arr, order, i, hi);
        }

        /// <summary>Positions of the local maxima (at most <paramref name="limit"/> kept; <paramref name="count"/> counts all).</summary>
        public static List<int> FindMaxima(double[] signal, bool useEdge, int limit, out int count)
        {
            var maxima = new List<int>();
            count = 0;
            int length = signal.Length;
            if (useEdge && signal[0] > signal[1]) { maxima.Add(0); count++; }
            for (int i = 1; i < length - 1; i++)
            {
                if ((signal[i] > signal[i - 1] && signal[i] >= signal[i + 1]) || (signal[i] >= signal[i - 1] && signal[i] > signal[i + 1]))
                {
                    if (count < limit) maxima.Add(i);
                    count++;
                }
            }
            if (useEdge && signal[length - 1] > signal[length - 2]) { maxima.Add(length - 1); count++; }
            if (count > maxima.Count) throw new InvalidOperationException("FindMaxima: more maxima than sLen/2 (candidate UB-4)");
            return maxima;
        }

        /// <summary>The first position after (forward) or before the peak where the signal crosses the peak's level; −1 if none.</summary>
        public static int Cross(double[] signal, int peak, bool forward)
        {
            int length = signal.Length;
            if (forward)
            {
                if (peak < length - 1)
                {
                    double level = signal[peak];
                    // seg = s[p+1:], i over range(len(seg)-1)
                    int segLen = length - (peak + 1);
                    for (int i = 0; i < segLen - 1; i++)
                    {
                        double cur = signal[peak + 1 + i], next = signal[peak + 2 + i];
                        if ((cur > level && next < level) || (cur < level && next > level)) return i + peak + 1;
                    }
                }
                return -1;
            }
            if (peak > 0)
            {
                double level = signal[peak];
                int k = peak - 1;
                while (k > 0)
                {
                    if ((signal[k] > level && signal[k - 1] < level) || (signal[k] < level && signal[k - 1] > level)) return k;
                    k--;
                }
            }
            return -1;
        }

        /// <summary>
        /// Rest <c>CalcICMI.EstimateRAZ</c>: the dents (reduced-amplitude zones) of the HF envelope. From the highest
        /// peak down, each peak's dent is the area between its level and the envelope up to where the envelope
        /// comes back to that level. Returns relative RAZ = total dent area / envelope area; absRaz = total dent
        /// area. Reading s[−1] gives NaN. Rest only: a dent counts only when the peak is at least
        /// <paramref name="minPeakRatio"/> (F219) times its neighbouring peak.
        /// </summary>
        public static double EstimateRaz(double[] envelope, double minPeakRatio, bool useEdge, bool stress, out double absRaz)
        {
            int length = envelope.Length;
            int peakCount;
            List<int> peakList = FindMaxima(envelope, useEdge, length / 2, out peakCount);
            int[] peakPos = peakList.ToArray();
            var peakValues = new double[peakCount];
            for (int i = 0; i < peakCount; i++) peakValues[i] = envelope[peakPos[i]];
            var order = new int[peakCount];
            for (int i = 0; i < peakCount; i++) order[i] = i;
            EngineSort(peakValues, order);
            double dentAreaSum = 0.0, maxDentArea = 0.0;
            for (int rank = peakCount - 1; rank > -1; rank--)
            {
                int peak = peakPos[order[rank]];
                if (peak == -1) continue;
                int rightCross = Cross(envelope, peak, true);
                int leftCross = Cross(envelope, peak, false);
                if (rightCross != -1)
                {
                    int j = order[rank] + 1;
                    while (j < peakCount && peakPos[j] < rightCross) { peakPos[j] = -1; j++; }
                    bool skip = false;
                    if (!stress)
                    {
                        int peakSlot = 0;
                        for (int k = 0; k < peakCount; k++) if (peak == peakPos[k]) { peakSlot = k; break; }
                        double neighbourRatio = 0.0;
                        if (peakSlot < peakCount - 1)
                        {
                            int neighbourPos = peakPos[peakSlot + 1];
                            neighbourRatio = N.F(envelope[peak] / (neighbourPos < 0 ? double.NaN : envelope[neighbourPos]));
                        }
                        if (neighbourRatio < minPeakRatio) skip = true;      // C# `continue`: the backward branch is skipped too
                    }
                    if (skip) continue;
                    double rim = envelope[peak] > envelope[rightCross] ? envelope[peak] : envelope[rightCross];
                    double dentArea = N.F(N.F(rightCross - peak + 1) * rim);
                    for (int t = peak; t < rightCross + 1; t++) dentArea = N.F(dentArea - envelope[t]);
                    dentAreaSum = N.F(dentAreaSum + dentArea);
                    maxDentArea = !(maxDentArea > dentArea) ? dentArea : maxDentArea;
                }
                if (leftCross == -1) continue;
                {
                    int j = order[rank] - 1;
                    while (j >= 0 && peakPos[j] > leftCross) { peakPos[j] = -1; j--; }
                    bool use = true;
                    if (!stress)
                    {
                        int peakSlot = 0;
                        for (int m = 0; m < peakCount; m++) if (peak == peakPos[m]) { peakSlot = m; break; }
                        double neighbourRatio = 0.0;
                        if (peakSlot > 0)
                        {
                            int neighbourPos = peakPos[peakSlot - 1];
                            neighbourRatio = N.F(envelope[peak] / (neighbourPos < 0 ? double.NaN : envelope[neighbourPos]));
                        }
                        use = !(neighbourRatio < minPeakRatio);
                    }
                    if (use)
                    {
                        double rim = envelope[peak] > envelope[leftCross] ? envelope[peak] : envelope[leftCross];
                        double dentArea = N.F(N.F(peak - leftCross + 1) * rim);
                        for (int t = leftCross; t < peak + 1; t++) dentArea = N.F(dentArea - envelope[t]);
                        dentAreaSum = N.F(dentAreaSum + dentArea);
                        maxDentArea = !(maxDentArea > dentArea) ? dentArea : maxDentArea;
                    }
                }
            }
            double envelopeSum = 0.0;
            foreach (double v in envelope) envelopeSum = N.F(envelopeSum + v);
            absRaz = dentAreaSum;
            return N.F(dentAreaSum / envelopeSum);
        }

        /// <summary><c>CalcHQ.CompFFTFilter</c>: FFT, multiply by the HF band weights, inverse FFT.</summary>
        public static double[] HfFilter(double[] signal, Constants K)
        {
            int size = K.HqWeight.Length;
            Fft fft = K.Fft512;
            double[] re, im;
            fft.Run(signal, null, false, out re, out im);
            var weightedRe = new double[size];
            var weightedIm = new double[size];
            for (int i = 0; i < size; i++)
            {
                weightedRe[i] = N.F(re[i] * K.HqWeight[i]);
                weightedIm[i] = N.F(im[i] * K.HqWeight[i]);
            }
            double[] backRe, backIm;
            fft.Run(weightedRe, weightedIm, true, out backRe, out backIm);
            var hf = new double[signal.Length];
            for (int i = 0; i < signal.Length; i++) hf[i] = N.F(backRe[i]);
            return hf;
        }

        /// <summary><c>Hilbert.CalcHilbert</c> + <c>GetAbs</c> + low-pass filtfilt: the envelope of the signal.</summary>
        public static double[] HilbertAbs(double[] signal, Constants K)
        {
            int length = signal.Length;
            int fftSize = 1;
            while (fftSize < length) fftSize *= 2;
            Fft fft = fftSize == K.FftCos.Length * 2 ? K.Fft512 : new Fft(fftSize, null, null);
            double[] re, im;
            fft.Run(signal, null, false, out re, out im);
            // Analytic-signal weights: 1 at DC (and Nyquist for an even length), 2 for positive frequencies, 0 for negative.
            var weights = new double[fftSize];
            weights[0] = 1.0;
            int nyquist;
            if ((length / 2) * 2 == length) { nyquist = length / 2; weights[nyquist] = 1.0; }
            else { nyquist = (length + 1) / 2 - 1; weights[nyquist] = 2.0; }
            for (int i = 1; i < nyquist; i++) weights[i] = 2.0;
            var weightedRe = new double[fftSize];
            var weightedIm = new double[fftSize];
            for (int i = 0; i < fftSize; i++)
            {
                weightedRe[i] = N.F(N.F(re[i]) * weights[i]);
                weightedIm[i] = N.F(N.F(im[i]) * weights[i]);
            }
            double[] backRe, backIm;
            fft.Run(weightedRe, weightedIm, true, out backRe, out backIm);
            double fftSizeF = N.F(fftSize);
            var envelope = new double[length];
            for (int i = 0; i < length; i++)
            {
                double analyticRe = N.F(N.F(backRe[i]) / fftSizeF);
                double analyticIm = N.F(N.F(backIm[i]) / fftSizeF);
                envelope[i] = N.F(Math.Sqrt(analyticRe * analyticRe + analyticIm * analyticIm));
            }
            if (K.HilNum.Length > 0) envelope = Filters.FiltFilt(K.HilNum, K.HilDen, envelope);
            return envelope;
        }

        /// <summary>
        /// Sum of squares of the noise window after the QRS: <paramref name="tailLength"/> (F86) samples starting
        /// <paramref name="tailGap"/> (F88) after the window end. UB-7: past the buffer it reads 12 zeros, then NaN.
        /// </summary>
        public static double TailSumSq(double[] hf, int roiEnd, int tailLength, int tailGap)
        {
            int tailStart = tailGap + roiEnd, hfLength = hf.Length;
            double sumSq = 0.0;
            for (int i = tailStart; i < tailStart + tailLength; i++)
            {
                double v;
                if (i < hfLength) v = hf[i];
                else if (i - hfLength < Ub7ZeroCount) v = 0.0;
                else v = double.NaN;
                sumSq = N.F(sumSq + v * v);
            }
            return sumSq;
        }

        /// <summary>
        /// HQHandler.CalcICMIAlg input: the beat-weighted average over the last <paramref name="window"/> (F41)
        /// blocks, taken at the middle block of the recording (BuildAvgSignal on a 60-block ring).
        /// </summary>
        public static double[] BuildAvgSignal(List<double[]> blockAvgs, List<int> beatCounts, int beatLength, int window)
        {
            int blockCount = blockAvgs.Count;
            var ring = new double[BuildLeadData.RingBlocks][];
            for (int i = 0; i < BuildLeadData.RingBlocks; i++) ring[i] = new double[beatLength];
            var windowSum = new double[beatLength];
            var hasBeats = new int[BuildLeadData.RingBlocks];
            var ringBeats = new int[BuildLeadData.RingBlocks];
            int storeIndex = blockCount / 2 - 1;
            int halfCount = (int)Math.Floor(blockCount / 2.0);
            int target = N.Mod(storeIndex + halfCount, blockCount);   // the block whose output lands in store[storeIndex]
            if (storeIndex < 0) throw new InvalidOperationException("BuildAvgSignal: too few blocks");
            double[] result = null;
            for (int block = 0; block <= target; block++)
            {
                int slot = block % BuildLeadData.RingBlocks;
                int beats = beatCounts[block];
                hasBeats[slot] = beats > 0 ? 1 : 0;
                ringBeats[slot] = beats;
                double beatsF = N.F(beats);
                var weighted = new double[beatLength];
                for (int i = 0; i < beatLength; i++) weighted[i] = N.F(blockAvgs[block][i] * beatsF);
                ring[slot] = weighted;
                int leavingSlot = (slot - window + BuildLeadData.RingBlocks) % BuildLeadData.RingBlocks;
                for (int j = 0; j < beatLength; j++) windowSum[j] = N.F(windowSum[j] + ring[slot][j] - ring[leavingSlot][j]);
                if (block == target)
                {
                    int windowBeats = 0;
                    for (int i = 0; i < window; i++)
                    {
                        int s = N.Mod(block - i + BuildLeadData.RingBlocks, BuildLeadData.RingBlocks);
                        if (hasBeats[s] > 0) windowBeats += ringBeats[s];
                    }
                    double windowBeatsF = N.F(windowBeats);
                    result = new double[beatLength];
                    for (int i = 0; i < beatLength; i++) result[i] = N.F(windowSum[i] / windowBeatsF);
                }
            }
            return result;
        }

        /// <summary>Rest CalcICMI single-average path for one lead: HF RMS, tail noise, envelope and RAZ.</summary>
        public static RestLeadResult CalcLead(double[] avgBeat, int roiStart, int roiEnd, IDictionary<int, double> F, Constants K)
        {
            var result = new RestLeadResult { RelPct = double.NaN, Abs = double.NaN, Noise = double.NaN, Hf = new double[0], Env = new double[0] };
            if (roiStart == 0 || roiEnd == 0) return result;
            double[] hf = HfFilter(avgBeat, K);
            double roiSumSq = 0.0;
            for (int i = roiStart; i < roiEnd; i++) roiSumSq = N.F(roiSumSq + hf[i] * hf[i]);
            int tailLength = (int)F[Param.TailLength], tailGap = (int)F[Param.TailGap];
            double tailSumSq = TailSumSq(hf, roiEnd, tailLength, tailGap);
            double roiRms = N.F(Math.Sqrt(1.0 * roiSumSq / (roiEnd - roiStart)));
            double tailRms = N.F(Math.Sqrt(1.0 * tailSumSq / tailLength));
            int edgeTrim = (int)F[Param.EnvelopeTrimMs];
            if (edgeTrim != 0) edgeTrim *= (int)(F[Param.SampleRate] / 1000.0);
            int envStart = roiStart + edgeTrim - 1;
            int envLength = roiEnd - roiStart + 1 - edgeTrim * 2;
            double[] envelope = HilbertAbs(hf, K);
            double[] envelopeInRoi = Arr.Slice(envelope, envStart, envStart + envLength);
            double absRaz;
            double relRaz = EstimateRaz(envelopeInRoi, F[Param.MinRazPeakRatio], F[Param.RazUseEdges] != 0, false, out absRaz);
            double snr = tailRms != 0.0 ? N.F(roiRms / tailRms) : double.PositiveInfinity;
            // F193 / F203: max tail noise; F204: min signal-to-noise; F205: min HF RMS.
            bool valid = tailRms < F[Param.MaxTailNoise] && snr > F[Param.MinRoiSnr] && roiRms > F[Param.MinRoiRms];
            result.RoiRms = roiRms;
            result.Tail = tailRms;
            result.Hf = hf;
            result.Env = envelope;
            if (!valid) return result;
            result.Valid = true;
            bool reliable = tailRms < F[Param.MaxReliableTailNoise] && N.F(roiRms / tailRms) > F[Param.MinRoiSnr] && roiRms >= F[Param.MinRoiRms] && !double.IsNaN(relRaz);
            if (!reliable) return result;
            result.RelPct = N.F(Units.Percent * relRaz);
            result.Abs = absRaz;
            result.Noise = tailRms;
            return result;
        }

        /// <summary>
        /// <c>ICMIDiag.GetDiag</c> (Rest): the diagnosis code from the leads' RAZ (%). The positive threshold falls
        /// with age along a logistic curve from F221 (young) to the RAZ threshold F212, centred at age F220.
        /// </summary>
        public static int GetDiag(double[] razPerLead, int roiStart, int roiEnd, int age, IDictionary<int, double> F)
        {
            int ageCenter = (int)F[Param.RazAgeCenter], youngThreshold = (int)F[Param.RazYoungThreshold], ageSlope = (int)F[Param.RazAgeSlope];
            double threshold = N.F(youngThreshold - (N.F(youngThreshold) - N.F(F[Param.RazThreshold])) / (1.0 + N.Exp(-ageSlope * (age - ageCenter))));
            int positiveLeads = 0, validLeads = 0;
            foreach (double raz in razPerLead)
            {
                if (double.IsNaN(raz)) continue;
                validLeads++;
                if (raz >= threshold) positiveLeads++;
            }
            int qrsWidth = roiEnd - roiStart + 1;
            if (qrsWidth > (int)F[Param.MaxQrsWidth]) return ResultCode.QrsTooWide;
            if (positiveLeads >= (int)F[Param.MinPositiveLeads]) return ResultCode.Positive;
            if (validLeads < (int)F[Param.MinValidLeads]) return ResultCode.PoorSignal;
            if (positiveLeads > (int)F[Param.MaxPositiveForNegative]) return ResultCode.Equivocal;
            return ResultCode.Negative;
        }
    }
}
