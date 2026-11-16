using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    internal sealed class RoiParams
    {
        public int BeatLength;          // F14
        public int SampleRate;          // F1
        public int OnsetLevelPct;       // F150: onset = where the slope falls to this % between its minimum and the peak
        public int OffsetLevelPct;      // F151: the same for the offset
        public int OnsetMargin;         // F152 ms: moved back from the onset found
        public int OffsetMargin;        // F153 ms: moved on from the offset found
        public int SmoothWidth;         // F154 ms: moving-average width of the slope
        public int HeadSkip;            // F155 ms: samples at the beat start not searched
        public int TailSkip;            // F156 ms: samples at the beat end not searched
        public int PreR;                // F15: the R wave's index in the beat
        public double[] Num, Den;       // QRSMarkers filter
        public bool Stress;

        public static RoiParams FromFields(IDictionary<int, double> F, double[] num, double[] den)
        {
            int sampleRate = (int)F[Param.SampleRate];
            Func<int, int> ms = k => (int)((double)((int)F[k] * sampleRate) * 1.0 / Units.MsPerSecond);
            return new RoiParams
            {
                BeatLength = (int)F[Param.BeatLength], SampleRate = sampleRate, OnsetLevelPct = (int)F[Param.OnsetLevelPct], OffsetLevelPct = (int)F[Param.OffsetLevelPct],
                OnsetMargin = ms(Param.OnsetMarginMs), OffsetMargin = ms(Param.OffsetMarginMs), SmoothWidth = ms(Param.SlopeSmoothMs), HeadSkip = ms(Param.HeadSkipMs), TailSkip = ms(Param.TailSkipMs),
                PreR = (int)F[Param.PreR], Num = num, Den = den
            };
        }
    }

    /// <summary><c>QRSMarkers.GetLeadROI / GetGlobalROI</c> (Python: pyhq.exact.roi).</summary>
    internal static class Roi
    {
        private const double DitherShare = 0.025;     // dither = 2.5 % of the slope's SD
        private const double QuietFactor = 1.25;      // quiet = slope below 1.25 x its mean between the minima
        private const int BelowLevelRun = 3;          // samples in a row at or below the onset/offset level
        private const int AgreeSamples = 15;          // GetGlobalROI: two lead onsets (offsets) this close agree

        /// <summary>
        /// The QRS window [qrsStart, qrsEnd] of one average beat: the steepest point of the smoothed absolute slope,
        /// then where the slope falls back to a set level on each side.
        /// </summary>
        public static bool GetLeadRoi(RoiParams p, double[] avgBeat, out int qrsStart, out int qrsEnd)
        {
            int length = p.BeatLength;
            qrsStart = 0; qrsEnd = 0;
            if (double.IsNaN(avgBeat[0]) || avgBeat[p.PreR] == 0.0) return false;
            double[] slope = Filters.FiltFilt(p.Num, p.Den, Arr.Slice(avgBeat, 0, length));
            double mean0, sd;
            Arr.MeanStd(slope, out mean0, out sd);
            // A small alternating dither on the skipped head and tail, then the absolute first difference.
            double dither = N.F(DitherShare * sd);
            for (int i = 0; i < p.HeadSkip; i++) slope[i] = N.F(slope[i] + dither * -1.0 * (double)(i % 2 * 2 - 1));
            for (int j = length - p.TailSkip; j < length; j++) slope[j] = N.F(slope[j] + dither * -1.0 * (double)(j % 2 * 2 - 1));
            for (int k = 0; k < length - 1; k++) slope[k] = Math.Abs(N.F(slope[k + 1] - slope[k]));
            slope[length - 1] = slope[length - 2];
            double[] smoothed = Filters.MeanFilter(slope, p.SmoothWidth);
            int halfSmooth = p.SmoothWidth / 2;
            double[] range = Arr.Slice(smoothed, p.HeadSkip + halfSmooth, p.HeadSkip + halfSmooth + (length - p.HeadSkip - p.TailSkip - p.SmoothWidth));
            if (range.Length == 0) return false;
            double peakValue; int peakPos;
            Arr.MaxArr(range, out peakValue, out peakPos);
            peakPos += p.HeadSkip + halfSmooth;
            range = Arr.Slice(smoothed, p.HeadSkip - halfSmooth, p.HeadSkip - halfSmooth + (peakPos - p.HeadSkip + halfSmooth));
            if (range.Length == 0) return false;
            double leftMinValue; int leftMinPos;
            Arr.MinArr(range, out leftMinValue, out leftMinPos);
            leftMinPos += p.HeadSkip - halfSmooth;
            range = Arr.Slice(smoothed, peakPos, peakPos + (length - peakPos - p.TailSkip + halfSmooth));
            if (range.Length == 0) return false;
            double rightMinValue; int rightMinPos;
            Arr.MinArr(range, out rightMinValue, out rightMinPos);
            rightMinPos += peakPos;
            double quietMean, quietSd;
            if (p.Stress)
            {
                // Stress engine defect: length I64 − (kr − kl); UB-6 "safe" mode cuts it at the buffer end
                int meanLength = length - (rightMinPos - leftMinPos);
                if (leftMinPos + meanLength > length) meanLength = Math.Max(0, length - leftMinPos);
                Arr.MeanStd(Arr.Slice(smoothed, leftMinPos, leftMinPos + meanLength), out quietMean, out quietSd);
            }
            else
            {
                Arr.MeanStd(Arr.Slice(smoothed, leftMinPos, rightMinPos), out quietMean, out quietSd);
            }
            int leftQuiet = leftMinPos;
            int l = leftMinPos;
            while (l < peakPos && !(smoothed[l] >= quietMean * QuietFactor)) { leftQuiet = l; l++; }
            int rightQuiet = rightMinPos;
            int r = rightMinPos;
            while (r > peakPos && !(smoothed[r] >= quietMean * QuietFactor)) { rightQuiet = r; r--; }
            double onsetLevel = N.F(leftMinValue + (peakValue - leftMinValue) * (double)p.OnsetLevelPct / Units.Percent);
            double offsetLevel = N.F(rightMinValue + (peakValue - rightMinValue) * (double)p.OffsetLevelPct / Units.Percent);
            int onset = 0;
            for (int i = p.HeadSkip - halfSmooth + (BelowLevelRun - 1); i < leftQuiet; i++)
                if (smoothed[i] <= onsetLevel && smoothed[i - 1] <= onsetLevel && smoothed[i - 2] <= onsetLevel) onset = i;
            if (onset != 0) onset = onset - p.OnsetMargin + halfSmooth;
            int offset = 0;
            for (int i = length - p.TailSkip + halfSmooth - BelowLevelRun; i > rightQuiet; i--)
                if (smoothed[i] <= offsetLevel && smoothed[i + 1] <= offsetLevel && smoothed[i + 2] <= offsetLevel) offset = i;
            if (offset != 0) offset += p.OffsetMargin - halfSmooth;
            if (onset <= 0 || onset >= peakPos) onset = 0;
            if (offset <= peakPos || offset >= length) offset = 0;
            qrsStart = onset;
            qrsEnd = offset;
            return onset != 0 && offset != 0;
        }

        /// <summary>
        /// <c>QRSMarkers.GetGlobalROI</c>: the earliest lead onset that has another within 15 samples, and the latest
        /// such offset. Throws on UB-1 like the Python port.
        /// </summary>
        public static bool GetGlobalRoi(int[] left, int[] right, bool[] valid, out int qrsStart, out int qrsEnd)
        {
            var onsets = new List<int>();
            var offsets = new List<int>();
            for (int i = 0; i < left.Length; i++) if (valid[i]) { onsets.Add(left[i]); offsets.Add(right[i]); }
            onsets.Sort();
            offsets.Sort();
            int count = onsets.Count;
            qrsStart = 0; qrsEnd = 0;
            if (count == 0) return false;
            int j = 0;
            while (j < count - 1 && onsets[j + 1] - onsets[j] > AgreeSamples) j++;
            if (j >= count - 1)
                throw new InvalidOperationException(string.Format(
                    "UB-1 QRSMarkers.GetGlobalROI: no pair of {0} valid lead onsets within 15 samples; the engine reads uninitialised memory", count));
            qrsStart = onsets[j];
            j = count - 1;
            while (j > 0 && offsets[j] - offsets[j - 1] > AgreeSamples) j--;
            qrsEnd = offsets[j];
            return true;
        }
    }
}
