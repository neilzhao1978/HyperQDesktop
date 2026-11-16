using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary><c>XCorr</c> helpers (Python: align.sum_xy / max_correlation / comp_correlation).</summary>
    internal static class XCorr
    {
        public const double MinNorm = 1e-08;   // below this the signals are flat: no correlation

        public static double SumXY(double[] x, double[] y, int n)
        {
            double sum = 0.0;
            for (int i = 0; i < n; i++) sum = N.F(sum + x[i] * y[i]);
            return sum;
        }

        /// <summary><c>XCorr.MaxCorrelation</c> → (maxCor, maxInd): the best normalised cross-correlation over all lags.</summary>
        public static double MaxCorrelation(double[] X, double[] Y, int n, int shift, out int bestIndex)
        {
            double energyX = SumXY(X, X, n);
            double energyY = SumXY(Y, Y, n);
            int corrLength = 2 * n - 1;
            double norm = N.F(Math.Sqrt(energyX * energyY) / (corrLength + 1) * corrLength);
            bestIndex = 0;
            if (norm < MinNorm) return 0.0;
            double best = 0.0;
            int i = shift;
            while (i < n)
            {
                double sum = 0.0;
                int start = n - 1 - i;
                for (int j = 0; j < i + 1; j++) sum = N.F(sum + X[j] * Y[start + j]);
                if (sum > best) { best = sum; bestIndex = i; }
                i++;
            }
            while (i < corrLength - shift * 2)
            {
                double sum = 0.0;
                int start = i - n + 1;
                for (int j = 0; j < corrLength - i; j++) sum = N.F(sum + X[start + j] * Y[j]);
                if (sum > best) { best = sum; bestIndex = i; }
                i++;
            }
            return N.F(best / norm);
        }

        public static double MaxCorrelation(double[] X, double[] Y, int n, int shift = 0)
        {
            int bestIndex;
            return MaxCorrelation(X, Y, n, shift, out bestIndex);
        }

        /// <summary><c>XCorr.comp_correlation</c>: the normalised cross-correlation at every lag; null when norm &lt; 1e-8 (the engine leaves CorrArr untouched).</summary>
        public static double[] CompCorrelation(double[] X, int lx, double[] Y, int ly, int lcorr, int minDist)
        {
            double energyX = SumXY(X, X, lx);
            double energyY = SumXY(Y, Y, ly);
            double norm = N.F(Math.Sqrt(energyX * energyY) / (lcorr + 1) * lcorr);
            if (norm < MinNorm) return null;
            var values = new List<double>(lcorr);
            int count = 0;
            int i = ly + minDist;
            while (i < ly)
            {
                double sum = 0.0;
                for (int j = 0; j < i + 1; j++) sum = N.F(sum + X[j] * Y[ly - 1 - i + j]);
                values.Add(N.F(1.0 * sum / norm));
                count++;
                i++;
            }
            while (i < lx && count < lcorr)
            {
                double sum = 0.0;
                int yIndex = 0;
                for (int j = i - ly; j < i; j++) { sum = N.F(sum + X[j] * Y[yIndex]); yIndex++; }
                values.Add(N.F(1.0 * sum / norm));
                count++;
                i++;
            }
            while (count < lcorr)
            {
                double sum = 0.0;
                for (int j = 0; j < ly + lx - i - 1; j++) sum = N.F(sum + X[i - ly + j + 1] * Y[j]);
                values.Add(N.F(1.0 * sum / norm));
                count++;
                i++;
            }
            return values.ToArray();
        }
    }

    internal sealed class AlignParams
    {
        public int SampleRate;          // F1
        public int PlFreq;              // F3: power-line frequency (a "first beat" that looks like it is rejected)
        public int History;             // F144
        public int QrsLen;              // F84 + 1
        public double ThrFirst;         // F12: correlation needed to accept the first beat / refresh template 0
        public double ThrUpdate;        // F20: correlation needed to update the template
        public double AlignedThr;       // F12: a beat counts as aligned above this correlation
        public bool Fine;               // F190: fractional-sample alignment
        public int[] Leads;             // the 5 leads used for alignment
        public double[] Num, Den;       // filter applied before aligning
    }

    /// <summary>
    /// <c>PeakAlignment</c> (state kept across blocks): for one alignment lead, a template of the QRS (the sum of the
    /// last 100 aligned beats) and the lag that best matches each new beat to it.
    /// </summary>
    internal sealed class PeakAlignment
    {
        private const int TemplateCount = 100;      // aligned beats summed in the template
        private const int FirstBeatCount = 10;      // the first beat: the last 10 candidates are compared ...
        private const int FirstBeatMatches = 8;     // ... and at least 8 must match
        private const int FitPoints = 5;            // points of the parabola fit around the correlation peak
        private const double PowerLineToleranceHz = 10.0;   // a "first beat" whose peaks repeat this close to the power line is rejected

        public readonly AlignParams P;
        private readonly int qrsLength, halfQrs, corrLength;
        private readonly double[][] templates;
        private double[] templateSum;
        private double[] qrs;                // the current beat
        private double[] corr;
        private int count;
        private bool found;
        private double[] filtered;
        private int dataLength;
        // 5-point parabola fit around the correlation peak (FineAlignment): offsets and weights.
        private readonly int[] fitOffsets = new int[FitPoints];
        private readonly double[] fitNumWeights = new double[FitPoints], fitDenWeights = new double[FitPoints];

        public PeakAlignment(AlignParams p)
        {
            P = p;
            qrsLength = p.QrsLen;
            halfQrs = (qrsLength - 1) / 2;
            corrLength = 2 * qrsLength - 1;
            templates = new double[TemplateCount][];
            for (int i = 0; i < TemplateCount; i++) templates[i] = new double[qrsLength];
            templateSum = new double[qrsLength];
            qrs = new double[qrsLength];
            corr = new double[corrLength];
            double sumV2 = 0.0, sumV4 = 0.0;
            for (int i = 0; i < FitPoints; i++)
            {
                double offset = N.F(1.0 * (i - FitPoints / 2));
                sumV2 = N.F(sumV2 + offset * offset);
                sumV4 = N.F(sumV4 + offset * offset * offset * offset);
            }
            double fitScale = N.F((FitPoints * sumV4 - sumV2 * sumV2) / sumV2);
            for (int i = 0; i < FitPoints; i++)
            {
                double offset = N.F(1.0 * (i - FitPoints / 2));
                fitOffsets[i] = (int)offset;
                fitNumWeights[i] = N.F(fitScale * offset);
                fitDenWeights[i] = N.F(2.0 * (FitPoints * (offset * offset) - sumV2));
            }
        }

        public void SetData(double[] ecg)
        {
            dataLength = ecg.Length;
            filtered = Filters.FiltFilt(P.Num, P.Den, ecg);
        }

        private bool GetQrs(byte[] sat, int rWave)
        {
            rWave = N.Mod(rWave, dataLength);
            if (rWave - halfQrs + qrsLength >= dataLength || rWave - halfQrs < 0) return false;
            int unsaturated = 0;
            for (int i = rWave - halfQrs; i < rWave - halfQrs + qrsLength; i++) unsaturated += sat[i];
            if (unsaturated < qrsLength) return false;
            qrs = new double[qrsLength];
            Array.Copy(filtered, rWave - halfQrs, qrs, 0, qrsLength);
            return true;
        }

        /// <summary>Rejects a first beat whose peaks repeat at the power-line frequency.</summary>
        private bool CheckFirst()
        {
            double mean, sd;
            Arr.MeanStd(qrs, out mean, out sd);
            var peaks = new List<int>();
            for (int i = 1; i < qrsLength - 1; i++)
                if (qrs[i] > qrs[i - 1] && qrs[i] > qrs[i + 1] && qrs[i] > mean + sd) peaks.Add(i);
            double meanSpacing = 0.0;
            for (int j = 1; j < peaks.Count; j++)
                meanSpacing = N.F(meanSpacing + N.F(1.0 * (peaks[j] - peaks[j - 1]) / (peaks.Count - 1)));
            double peakFrequency = meanSpacing != 0.0 ? N.F(1.0 * P.SampleRate / meanSpacing) : double.PositiveInfinity;
            if (peaks.Count + 2 > (int)(1.0 * qrsLength * P.PlFreq / P.SampleRate) && Math.Abs(peakFrequency - P.PlFreq) < PowerLineToleranceHz) return false;
            return true;
        }

        private bool FindFirst(byte[] sat, ref int rWave)
        {
            if (!GetQrs(sat, rWave)) return false;
            double extremeValue;
            int extremePos;
            double minValue, maxValue;
            int minPos, maxPos;
            Arr.MinArr(qrs, out minValue, out minPos);
            Arr.MaxArr(qrs, out maxValue, out maxPos);
            if (Math.Abs(minValue) > Math.Abs(maxValue)) { extremeValue = minValue; extremePos = minPos; } else { extremeValue = maxValue; extremePos = maxPos; }
            // Re-centre the beat on its largest deflection.
            if (!GetQrs(sat, rWave + extremePos - halfQrs)) return false;
            rWave = rWave + extremePos - halfQrs;
            templates[count % FirstBeatCount] = (double[])qrs.Clone();
            count++;
            if (count >= FirstBeatCount)
            {
                int matches = 0;
                for (int i = 0; i < FirstBeatCount; i++)
                    if (XCorr.MaxCorrelation(templates[i], qrs, qrsLength) > P.ThrFirst) matches++;
                if (matches >= FirstBeatMatches && CheckFirst())
                {
                    templates[0] = (double[])qrs.Clone();
                    return true;
                }
            }
            return false;
        }

        public bool DetectFirst(byte[] sat, ref int rWave)
        {
            if (!found) found = FindFirst(sat, ref rWave);
            else if (GetQrs(sat, rWave))
            {
                int lag;
                double corrValue = XCorr.MaxCorrelation(templates[0], qrs, qrsLength, 0, out lag);
                lag -= qrsLength;
                if (Math.Abs(lag) < qrsLength / 2.0) rWave -= lag;
                if (corrValue > P.ThrFirst) templates[0] = (double[])qrs.Clone();
            }
            return found;
        }

        public void SetFirst(byte[] sat, int rWave)
        {
            GetQrs(sat, rWave);
            for (int i = 0; i < TemplateCount; i++) templates[i] = (double[])qrs.Clone();
            double templateCountF = N.F(TemplateCount);
            templateSum = new double[qrsLength];
            for (int i = 0; i < qrsLength; i++) templateSum[i] = N.F(templateCountF * qrs[i]);
            count = 1;
        }

        private static double PyIndex(double[] a, int j)
        {
            if (j < 0) j += a.Length;
            return a[j];
        }

        /// <summary>Sub-sample position of the correlation peak from a parabola through 5 points (0 when Fine is off).</summary>
        private double FineAlignment(double[] corrValues, int peak)
        {
            if (!P.Fine) return 0.0;
            double num = 0.0, den = 0.0;
            for (int i = 0; i < FitPoints; i++)
            {
                int j = peak + fitOffsets[i];
                num = N.F(num + fitNumWeights[i] * PyIndex(corrValues, j));
                den = N.F(den + fitDenWeights[i] * PyIndex(corrValues, j));
            }
            return den == 0.0 ? 0.0 : N.F(num / den);
        }

        /// <summary>Returns (Correction, CorrVal) and moves rWave to the best match with the template.</summary>
        public void Align(byte[] sat, ref int rWave, out double correction, out double value)
        {
            correction = 0.0;
            value = 0.0;
            if (!GetQrs(sat, rWave)) return;
            double[] corrValues = XCorr.CompCorrelation(templateSum, qrsLength, qrs, qrsLength, corrLength, -qrsLength);
            if (corrValues != null) corr = corrValues;
            double bestCorr;
            int lag;
            Arr.MaxArr(corr, out bestCorr, out lag);
            double fineShift = FineAlignment(corr, lag);
            lag -= qrsLength;
            if (Math.Abs(lag) < qrsLength / 2.0) rWave -= lag;
            else bestCorr = 0.0;
            correction = fineShift;
            value = bestCorr;
        }

        public void UpdateTemplate(byte[] sat, int rWave, double correction)
        {
            count %= TemplateCount;
            if (!GetQrs(sat, rWave)) return;
            if (P.Fine) qrs = Filters.FineAlign(qrs, correction);
            double corrValue = XCorr.MaxCorrelation(templateSum, qrs, qrsLength);
            if (corrValue > P.ThrUpdate)
            {
                // Replace the oldest of the 100 template beats with this one.
                double[] oldest = templates[count];
                templates[count] = (double[])qrs.Clone();
                var newSum = new double[qrsLength];
                for (int i = 0; i < qrsLength; i++) newSum[i] = N.F(templateSum[i] + qrs[i] - oldest[i]);
                templateSum = newSum;
                count = (count + 1) % TemplateCount;
            }
        }
    }

    /// <summary><c>BspAlgorithm.AlignComplexes</c> state.</summary>
    internal sealed class AlignState
    {
        private const int MinFirstBeatLeads = 3;  // alignment leads that must agree on the first beat
        public const int AlignLeadCount = 5;      // leads used for alignment (AlignParams.Leads)
        public const int CorrRingSize = 1000;     // beats remembered in CorrRing
        public PeakAlignment[] Aligners;          // one per alignment lead
        public bool First;                        // the first beat has been found
        public int Total;
        public int Head;
        public readonly double[] CorrRing = new double[CorrRingSize];

        /// <summary>Rewrites rWaves in place and returns the Aligned flags.</summary>
        public int[] AlignComplexes(double[][] bufs, byte[][] sats, int[] rWaves)
        {
            AlignParams p = Aligners[0].P;
            Workers.ForEach(Aligners.Length, i => Aligners[i].SetData(bufs[p.Leads[i]]));
            var aligned = new int[rWaves.Length];
            for (int j = 0; j < rWaves.Length; j++)
            {
                if (!First)
                {
                    // The first beat: found when at least 3 alignment leads agree; it seeds all templates.
                    long posSum = 0;
                    int foundLeads = 0;
                    for (int i = 0; i < Aligners.Length; i++)
                    {
                        int rWave = rWaves[j];
                        if (Aligners[i].DetectFirst(sats[p.Leads[i]], ref rWave)) { posSum += rWave; foundLeads++; }
                    }
                    if (foundLeads >= MinFirstBeatLeads)
                    {
                        int meanPos = (int)((double)posSum / foundLeads);
                        First = true;
                        for (int i = 0; i < Aligners.Length; i++) Aligners[i].SetFirst(sats[p.Leads[i]], meanPos);
                    }
                }
                if (!First) continue;
                var positions = new int[Aligners.Length];
                var corrections = new double[Aligners.Length];
                var values = new double[Aligners.Length];
                // The beats go in order (each one updates the templates), but the alignment leads of one beat are independent.
                int beat = j;
                Workers.ForEach(Aligners.Length, i =>
                {
                    int rWave = rWaves[beat];
                    double correction, value;
                    Aligners[i].Align(sats[p.Leads[i]], ref rWave, out correction, out value);
                    positions[i] = rWave;
                    corrections[i] = correction;
                    values[i] = value;
                });
                // The lead with the best match decides the beat's position.
                double bestValue;
                int bestLead;
                Arr.MaxArr(values, out bestValue, out bestLead);
                rWaves[j] = positions[bestLead];
                int slot = (Head + j) % CorrRingSize;
                if (bestValue > p.AlignedThr)
                {
                    aligned[j] = 1;
                    int beatPos = rWaves[j];
                    double bestCorrection = corrections[bestLead];
                    Workers.ForEach(Aligners.Length, i => Aligners[i].UpdateTemplate(sats[p.Leads[i]], beatPos, bestCorrection));
                    CorrRing[slot] = corrections[bestLead];
                }
                else
                {
                    CorrRing[slot] = 0.0;
                }
                Total++;
            }
            return aligned;
        }
    }
}
