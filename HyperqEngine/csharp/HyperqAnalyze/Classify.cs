using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    internal sealed class ExParams
    {
        public int SampleRate;
        public int ArrLen;              // F14: length of the window compared for arrhythmia
        public int QrsLen;              // F84 + 1: length of the QRS compared with the template
        public double TemplateCorr;     // F18: min correlation to count as the same beat shape
        public double UpdateCorr;       // F20: min correlation for a beat to update the template
        public int F80, F53;            // set but not used by the classification
        public double F13, F81;         // set but not used by the classification
        public double[] Num, Den;       // EMG filter applied before the comparison
        public RoiParams Roi;
    }

    /// <summary>
    /// <c>ExamineComplexes</c> per-lead beat classification (Python: classify.ExamineComplexes). It keeps a
    /// template of the lead's normal QRS (the sum of the last <see cref="TemplateCount"/> matching beats) and
    /// gives every beat its correlation with that template; −100 marks a beat judged arrhythmic.
    /// </summary>
    internal sealed class ExamineComplexes
    {
        private readonly ExParams prm;
        private readonly int qrsLength, halfQrs;
        private const int TemplateCount = 10;
        private const int TemplatesNeeded = TemplateCount - 2;
        public int Roi0, Roi1;
        private readonly List<double[]> arrhythmiaTemplates = new List<double[]>();
        private readonly List<bool> arrhythmiaAligned = new List<bool>();
        public int LastRw;
        private double[] autoCorr;

        private double[][] templates;
        private double[] templateSum;
        private int templateIndex;        // number of templates collected, then the next slot to replace
        private bool firstFound, ready;
        private int calls, foundAtCall;

        private byte[] sat;
        private double[] corr;
        private double[] filtered;
        private int dataLength;
        private double[] currentQrs;

        public ExamineComplexes(ExParams parameters)
        {
            prm = parameters;
            qrsLength = parameters.QrsLen;
            halfQrs = (qrsLength - 1) / 2;
            autoCorr = new double[2 * qrsLength - 1];
            Reset();
        }

        private void Reset()
        {
            templates = new double[TemplateCount][];
            for (int i = 0; i < TemplateCount; i++) templates[i] = new double[qrsLength];
            templateSum = new double[qrsLength];
            templateIndex = 0;
            firstFound = false;
            ready = false;
            calls = 0;
            foundAtCall = -1;
        }

        /// <summary>The <paramref name="length"/> filtered samples around the R wave, or null near the edges or when saturated.</summary>
        private double[] GetQrs(int rWave, int length, int before = -1)
        {
            int start = before < 0 ? halfQrs : before;
            if (rWave + length - start >= dataLength || rWave - halfQrs < 0) return null;
            if (rWave - start < 0) return null;              // Python slice would be empty → sat sum 0 < length
            int unsaturated = 0;
            for (int i = rWave - start; i < rWave - start + length; i++) unsaturated += sat[i];
            if (unsaturated < length) return null;
            var segment = new double[length];
            Array.Copy(filtered, rWave - start, segment, 0, length);
            return segment;
        }

        private bool IsReady()
        {
            if (templateIndex >= TemplateCount) ready = true;
            return ready;
        }

        /// <summary><c>XCorr.comp_zero_correlation</c>: Pearson correlation of the first n samples.</summary>
        public static double ZeroCorr(double[] X, double[] Y, int n)
        {
            double sumX = 0, sumXX = 0, sumY = 0, sumYY = 0, sumXY = 0;
            for (int i = 0; i < n; i++)
            {
                double x = X[i], y = Y[i];
                sumX = N.F(sumX + x);
                sumXX = N.F(sumXX + x * x);
                sumY = N.F(sumY + y);
                sumYY = N.F(sumYY + y * y);
                sumXY = N.F(sumXY + x * y);
            }
            double count = N.F(n);
            double prod = (count * sumXX - sumX * sumX) * (count * sumYY - sumY * sumY);
            double denominator = prod >= 0.0 ? N.F(Math.Sqrt(prod)) : double.NaN;
            if (denominator < 1e-08) return 0.0;
            return N.F((count * sumXY - sumX * sumY) / denominator);
        }

        private static double FRange(double[] x)
        {
            double min, max; int index;
            Arr.MinArr(x, out min, out index);
            Arr.MaxArr(x, out max, out index);
            return N.F(max - min);
        }

        /// <summary>Waits for <see cref="TemplateCount"/> aligned beats of which most correlate with the newest; that beat starts the template.</summary>
        private bool FindFirst(int[] rWaves, int[] aligned)
        {
            for (int i = 0; i < rWaves.Length; i++)
            {
                if (aligned[i] != 1) continue;
                double[] beat = GetQrs(rWaves[i], qrsLength);
                if (beat == null) continue;
                templates[templateIndex % TemplateCount] = beat;
                templateIndex++;
                if (templateIndex < TemplateCount) continue;
                int matches = 0;
                for (int j = 0; j < TemplateCount; j++) if (ZeroCorr(templates[j], beat, qrsLength) > prm.TemplateCorr) matches++;
                if (matches >= TemplatesNeeded)
                {
                    templates[0] = (double[])beat.Clone();
                    templateSum = (double[])beat.Clone();
                    templateIndex = 1;
                    foundAtCall = calls;
                    return true;
                }
            }
            return false;
        }

        private void BuildTemplate(int rWave)
        {
            double[] beat = GetQrs(rWave, qrsLength);
            if (beat == null) return;
            if (ZeroCorr(templateSum, beat, qrsLength) > prm.TemplateCorr)
            {
                templates[templateIndex] = beat;
                var newSum = new double[qrsLength];
                for (int i = 0; i < qrsLength; i++) newSum[i] = N.F(templateSum[i] + beat[i]);
                templateSum = newSum;
                templateIndex++;
            }
        }

        private double[] AutoCorr(double[] x)
        {
            double[] corrValues = XCorr.CompCorrelation(x, qrsLength, x, qrsLength, 2 * qrsLength - 1, -qrsLength);
            if (corrValues != null)
            {
                var merged = new double[Math.Max(corrValues.Length, autoCorr.Length)];
                Array.Copy(corrValues, merged, corrValues.Length);
                for (int i = corrValues.Length; i < autoCorr.Length; i++) merged[i] = autoCorr[i];
                autoCorr = merged;
            }
            return autoCorr;
        }

        /// <summary>Width of the autocorrelation peak above 0.5 around <paramref name="center"/> (a measure of QRS width).</summary>
        private static int AutoCorrWidth(double[] corrValues, int center, int length)
        {
            int pos = center;
            while (pos > 0 && corrValues[pos] > 0.5) pos--;
            int left = pos;
            pos = center;
            while (pos < length - 1 && corrValues[pos] > 0.5) pos++;
            return pos - left;
        }

        private bool CheckArrhythmia(int rWave, int offset, bool isAligned)
        {
            int before = (int)(0.4 * prm.ArrLen);
            double[] window = GetQrs(rWave, prm.ArrLen, before);
            if (window == null) return false;
            // Same shape as a known arrhythmic beat?
            for (int i = 0; i < arrhythmiaTemplates.Count; i++)
            {
                double arrCorr = (!isAligned || !arrhythmiaAligned[i]) ? XCorr.MaxCorrelation(window, arrhythmiaTemplates[i], prm.ArrLen, 0)
                                                                       : ZeroCorr(window, arrhythmiaTemplates[i], prm.ArrLen);
                if (arrCorr > prm.TemplateCorr) return true;
            }
            double templateRange = N.F(FRange(templateSum) / N.F(TemplateCount));
            double beatRange = FRange(currentQrs);
            int qrsStart = 0, qrsEnd = 0;
            if (prm.Roi != null) Roi.GetLeadRoi(prm.Roi, window, out qrsStart, out qrsEnd);
            if (qrsStart == 0 || qrsEnd == 0) { qrsEnd = 0; qrsStart = qrsEnd; }
            if (offset >= 0 && rWave + offset - LastRw < prm.SampleRate * 2)
            {
                double rangeRatio = beatRange / templateRange;
                double templateCorr = isAligned ? ZeroCorr(templateSum, currentQrs, qrsLength) : XCorr.MaxCorrelation(templateSum, currentQrs, qrsLength, 0);
                if (!isAligned && templateCorr > prm.TemplateCorr && rangeRatio < 1.2 && rangeRatio > 0.83) return false;
                double mean, templateSd, beatSd;
                Arr.MeanStd(templateSum, out mean, out templateSd);
                templateSd = N.F(templateSd / N.F(TemplateCount));
                Arr.MeanStd(currentQrs, out mean, out beatSd);
                double rangeToSd = N.F(1.0 * beatRange / beatSd);
                double[] beatAutoCorr = AutoCorr(currentQrs);
                int beatWidth = AutoCorrWidth(beatAutoCorr, qrsLength, 2 * qrsLength - 1);
                double[] templateAutoCorr = AutoCorr(templateSum);
                int templateWidth = AutoCorrWidth(templateAutoCorr, qrsLength, 2 * qrsLength - 1);
                int roiWidth = Roi1 - Roi0;
                int beatQrsWidth = qrsEnd - qrsStart;
                double sdRatio = 1.0 * beatSd / templateSd;
                if (!isAligned && 0.9 < sdRatio && sdRatio < 1.1) return false;
                if (isAligned && templateCorr > 0.5 && ((0.8 < sdRatio && sdRatio < 1.2) || (beatQrsWidth > 0 && roiWidth > 0 && 0.8 * roiWidth > beatQrsWidth)
                                             || (rangeRatio < 1.2 && rangeRatio > 0.8)))
                    return false;
                if ((sdRatio > 0.2 || rangeToSd > 2.0) && (rangeRatio > 1.25 || rangeRatio < 0.8 || templateCorr < prm.TemplateCorr)
                    && (sdRatio > 1.2 || sdRatio < 0.8 || templateCorr < 0.2)
                    && ((beatWidth > 0.75 * templateWidth && beatWidth > 30) || beatWidth >= 40) && templateCorr < 0.8)
                {
                    LastRw = rWave + offset;
                    return true;
                }
            }
            return false;
        }

        private void CheckComplexes(int[] rWaves, int[] aligned, int offset)
        {
            templateIndex %= TemplateCount;
            for (int i = 0; i < rWaves.Length; i++)
            {
                int rWave = rWaves[i];
                double[] beat = GetQrs(rWave, qrsLength);
                if (beat == null) continue;
                currentQrs = beat;
                if (aligned[i] == 1)
                {
                    double corrValue = ZeroCorr(templateSum, beat, qrsLength);
                    corr[i] = corrValue;
                    if (corrValue > prm.UpdateCorr)
                    {
                        // Replace the oldest template beat with this one (a running sum of the last 10).
                        double[] oldest = templates[templateIndex];
                        var newSum = new double[qrsLength];
                        for (int k = 0; k < qrsLength; k++) newSum[k] = N.F(templateSum[k] + (beat[k] - oldest[k]));
                        templateSum = newSum;
                        templates[templateIndex] = beat;
                        templateIndex = (templateIndex + 1) % TemplateCount;
                        LastRw = rWave + offset;
                    }
                    else if (CheckArrhythmia(rWave, offset, true)) corr[i] = -100.0;
                }
                else if (CheckArrhythmia(rWave, offset, false)) corr[i] = -100.0;
                else corr[i] = ZeroCorr(templateSum, beat, qrsLength);
            }
        }

        /// <summary>Correlation of every beat of the block with the lead's template (−100 = arrhythmic).</summary>
        public double[] Analyze(double[] ecg, byte[] satIn, int[] rWaves, int[] aligned, int offset)
        {
            calls++;
            sat = satIn;
            corr = new double[rWaves.Length];
            filtered = Filters.FiltFilt(prm.Num, prm.Den, ecg);
            dataLength = ecg.Length;
            currentQrs = new double[qrsLength];
            if (!firstFound) firstFound = FindFirst(rWaves, aligned);
            if (!firstFound) return corr;
            for (int i = 0; i < rWaves.Length; i++)
            {
                if (IsReady()) break;
                if (aligned[i] == 1) BuildTemplate(rWaves[i]);
            }
            if (!IsReady())
            {
                if (calls - foundAtCall > 2) Reset();
            }
            else CheckComplexes(rWaves, aligned, offset);
            return corr;
        }

        /// <summary>Remembers the shape of an arrhythmic beat (at most 5).</summary>
        public void SetArrhythmia(int rWave, bool isAligned)
        {
            if (arrhythmiaTemplates.Count >= 5) return;
            double[] window = GetQrs(rWave, prm.ArrLen, (int)(0.4 * prm.ArrLen));
            if (window == null) return;
            for (int i = 0; i < arrhythmiaTemplates.Count; i++)
            {
                double corrValue = (!isAligned || !arrhythmiaAligned[i]) ? XCorr.MaxCorrelation(window, arrhythmiaTemplates[i], prm.ArrLen, prm.ArrLen - 30)
                                                                         : ZeroCorr(window, arrhythmiaTemplates[i], prm.ArrLen);
                if (corrValue > 0.8) return;
            }
            arrhythmiaTemplates.Add(window);
            arrhythmiaAligned.Add(isAligned);
        }
    }

    /// <summary>
    /// <c>BspAlgorithm.BuildCorrelationMatrix</c> and its cross-block state: combines the 12 leads' correlations
    /// into a class per beat (10 normal, 0 arrhythmia, 5 life-threatening run, −1 unclassified).
    /// </summary>
    internal sealed class CorrState
    {
        public ExamineComplexes[] Examiners;
        public int SampleRate;
        public double MinBeatCorr;      // F12: a lead counts a beat as matching above this correlation
        public int F85;                 // set but not used here
        public int NAligned;
        public double RAligned;
        public int NArr;
        public readonly int[] SegCount = new int[12];
        public readonly int[] ArrCount = new int[12];
        private List<int> arrPos = new List<int>();
        private List<int> arrType = new List<int>();

        private static void IntMeanStd(List<int> x, int start, int count, out double mean, out double std)
        {
            int n = count;
            if (n <= 0) { mean = double.NaN; std = double.NaN; return; }
            double sum = 0.0, sumSq = 0.0;
            for (int i = start; i < start + count; i++)
            {
                int v = x[i];
                sum += v;
                sumSq += (double)(v * v);
            }
            mean = N.F(1.0 * sum / n);
            double scale = n > 1 ? 1.0 / (n - 1) : double.PositiveInfinity;
            double deviation = sumSq - sum * sum / n;
            double rawVariance = (double.IsInfinity(scale) && deviation == 0.0) ? double.NaN : scale * deviation;
            double variance = N.F(rawVariance);
            std = variance > 0.0 ? N.F(Math.Sqrt(variance)) : 0.0;
        }

        /// <summary>The median RR interval (samples), or the mean RR when the intervals are too irregular.</summary>
        private static int MedRR(int[] rWaves, int[] aligned, int sampleRate)
        {
            int beatCount = rWaves.Length;
            int lastBeat = -1;
            var rrs = new List<int>();
            for (int i = 1; i < beatCount; i++)
            {
                if (aligned[i] > 0 || (lastBeat > 0 && rWaves[i] - lastBeat > sampleRate / 2))
                {
                    if (lastBeat > 0) rrs.Add(rWaves[i] - lastBeat);
                    lastBeat = rWaves[i];
                }
            }
            int meanRr = (int)(1.0 * (rWaves[beatCount - 1] - rWaves[0]) / (beatCount - 1));
            int rrCount = rrs.Count;
            if (rrCount > 5 && rrCount > 0.6 * beatCount)
            {
                rrs.Sort();
                int medianRr = rrs[(int)(0.5 * rrCount)];
                int nearMedian = 0;
                foreach (int rr in rrs) if (Math.Abs(rr - medianRr) < 50) nearMedian++;
                double mean, sd;
                IntMeanStd(rrs, 1, Math.Max(0, rrCount - 2), out mean, out sd);
                if (rrCount - nearMedian > 3 && (sd / mean > 0.2 || (rrCount < 0.7 * (beatCount - 1) && rrCount < 10))) return meanRr;
                return medianRr;
            }
            return meanRr;
        }

        private bool ValidLead(int lead, double[] corr, int beatCount, int candidates)
        {
            if (beatCount > 0)
            {
                int poorBeats = 0;
                for (int i = 0; i < beatCount; i++) if (corr[i] < 0.7 && corr[i] != -100.0) poorBeats++;
                if (poorBeats > 8 || 1.0 * poorBeats / beatCount > 0.5) return false;
                int tooManyCandidates = 1.0 * candidates / beatCount > 2.5 ? -1 : 0;
                if (tooManyCandidates < 0) return false;
            }
            return (NAligned > 5 && RAligned > 0.4 && (SegCount[lead] + ArrCount[lead]) > 0.5 * NAligned)
                   || (NAligned == 0 && SegCount[lead] > 5)
                   || (NArr > 5 && ArrCount[lead] > 4);
        }

        /// <summary>Is beat <paramref name="beat"/> arrhythmic: enough leads (limb and chest) flag it and its RR timing fits.</summary>
        private static bool IsArrhythmia(bool[] arrLead, int beat, int[] rWaves, int[] aligned, int beatCount, int medianRr,
                                         int validLeads, int correlatedLeads)
        {
            int arrLeads = 0, limbLeads = 0, chestLeads = 0;
            for (int lead = 0; lead < 12; lead++) if (arrLead[lead]) { arrLeads++; if (lead < 6) limbLeads++; else chestLeads++; }
            if (limbLeads == 0 || chestLeads == 0) return false;
            if (arrLeads < 6 && validLeads < 2) return false;
            if (arrLeads >= 4 && correlatedLeads < arrLeads)
            {
                if (beat == 0)
                {
                    int rrAfter = rWaves[beat + 1] - rWaves[beat];
                    if (rrAfter < 0.5 * medianRr || (aligned[beat] == 1 && correlatedLeads > 2 && Math.Abs(rrAfter - medianRr) < 0.1 * medianRr)) return false;
                }
                if (beat == beatCount - 1)
                {
                    int rrBefore = rWaves[beat] - rWaves[beat - 1];
                    if (rrBefore < 0.5 * medianRr || (aligned[beat] == 1 && correlatedLeads > 2 && Math.Abs(rrBefore - medianRr) < 0.1 * medianRr)) return false;
                }
                if (0 < beat && beat < beatCount - 1)
                {
                    int rrBefore = rWaves[beat] - rWaves[beat - 1];
                    int rrSpan = rWaves[beat + 1] - rWaves[beat - 1];
                    if (Math.Abs(rrSpan - medianRr) < 0.2 * medianRr || (rrBefore < 0.4 * medianRr && Math.Abs(rrSpan - medianRr * 2) > 0.2 * medianRr)
                        || ((rWaves[beat + 1] - rWaves[beat]) < 0.4 * medianRr && Math.Abs(rrSpan - medianRr * 2) > 0.2 * medianRr)
                        || (aligned[beat] == 1 && correlatedLeads > 2 && Math.Abs(rrBefore - medianRr) < 0.1 * medianRr))
                        return false;
                }
                return true;
            }
            int required = correlatedLeads <= 2 ? 2 : correlatedLeads;
            if (arrLeads >= required)
            {
                if (beat == 0 && (rWaves[beat + 1] - rWaves[beat]) > 1.1 * medianRr) return true;
                if (beat == beatCount - 1 && (rWaves[beat] - rWaves[beat - 1]) < 0.9 * medianRr) return true;
                if (0 < beat && beat < beatCount - 1)
                {
                    int rrSpan = Math.Abs(rWaves[beat + 1] - rWaves[beat - 1]);
                    int rrBefore = rWaves[beat] - rWaves[beat - 1];
                    if (1.8 * medianRr < rrSpan && rrSpan < 2.2 * medianRr && Math.Abs(rrBefore - medianRr) > 100) return true;
                }
            }
            return false;
        }

        /// <summary>More than 3 arrhythmic beats within the last 5 seconds.</summary>
        private bool LifeThreatening()
        {
            if (arrPos.Count == 0) return false;
            int last = arrPos[arrPos.Count - 1];
            int recentCount = 0;
            for (int k = arrPos.Count - 1; k > 0; k--) if (last - arrPos[k] < SampleRate * 5) recentCount++;
            return recentCount > 3;
        }

        /// <summary>Returns corr[12][beats]; fills correlatedLeads[beat] (ncorr) and beatClass[beat] (cls).</summary>
        public double[][] Build(double[][] bufs, byte[][] sats, int[] rWaves, int[] aligned, int block, int blockLen,
                                bool first, int roi0, int roi1, int[] candidates, out int[] correlatedLeads, out int[] beatClass)
        {
            int beatCount = rWaves.Length;
            int offset = first ? block * blockLen : -1;
            var corr = new double[12][];
            var validLead = new bool[12];
            for (int lead = 0; lead < 12; lead++)
            {
                ExamineComplexes examiner = Examiners[lead];
                examiner.Roi0 = roi0;
                examiner.Roi1 = roi1;
                double[] leadCorr = examiner.Analyze(bufs[lead], sats[lead], rWaves, aligned, offset);
                corr[lead] = (double[])leadCorr.Clone();
                validLead[lead] = ValidLead(lead, leadCorr, beatCount, candidates[lead]);
                ArrCount[lead] = 0;
            }
            int validLeads = 0;
            foreach (bool v in validLead) if (v) validLeads++;
            int alignedSum = 0;
            foreach (int a in aligned) alignedSum += a;
            NAligned = alignedSum;
            RAligned = N.F(1.0 * NAligned / beatCount);
            arrPos = new List<int>();
            arrType = new List<int>();
            int medianRr = MedRR(rWaves, aligned, SampleRate);
            NArr = 0;
            correlatedLeads = new int[beatCount];
            beatClass = new int[beatCount];
            for (int j = 0; j < beatCount; j++) beatClass[j] = -1;
            for (int j = 0; j < beatCount; j++)
            {
                var arrLead = new bool[12];
                for (int lead = 0; lead < 12; lead++)
                {
                    if (corr[lead][j] > MinBeatCorr) correlatedLeads[j]++;
                    if (corr[lead][j] == -100.0 && (validLead[lead] || validLeads < 2)) arrLead[lead] = true;
                }
                bool isArrhythmia = IsArrhythmia(arrLead, j, rWaves, aligned, beatCount, medianRr, validLeads, correlatedLeads[j]);
                if (isArrhythmia)
                {
                    correlatedLeads[j] = 0;
                    arrPos.Add(rWaves[j] + offset);
                    arrType.Add(0);
                    NArr++;
                    if (LifeThreatening()) arrType[arrType.Count - 1] = 5;
                }
                // isPaceArrhythmia never fires: the engine's beat counter (I72912) seen here stays 0 (first_idx < 0)
                if (aligned[j] > 0 || correlatedLeads[j] > 1) beatClass[j] = 10;
                if (isArrhythmia) beatClass[j] = arrType[arrType.Count - 1];
                for (int lead = 0; lead < 12; lead++)
                {
                    if (beatClass[j] == 0 || beatClass[j] == 5)
                    {
                        Examiners[lead].SetArrhythmia(rWaves[j], aligned[j] != 0);
                        if (corr[lead][j] == -100.0) ArrCount[lead]++;
                    }
                    if (beatClass[j] != -1) Examiners[lead].LastRw = rWaves[j] + offset;
                }
                if (aligned[j] == 0) correlatedLeads[j] = 0;
            }
            return corr;
        }
    }
}
