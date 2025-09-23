using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PrintPlugin.Util;

namespace PrintPlugin
{
    public enum CurveShape { L, U, V, bV, sV, Other }
    public static class CurveShapeExtensions
    {
        public static string ToLocalizedString(this CurveShape shape) =>
            shape == CurveShape.Other ? "其他" : shape.ToString();
    }

    internal class Util
    {
        /// <summary>
        /// Converts a numeric lead index (0‒11) to its lead name in upper-case:
        ///     0 → I, 1 → II, …, 3 → AVR, 4 → AVL, 5 → AVF, 6 → V1, …, 11 → V6.
        /// Returns an empty string for an invalid index.
        /// </summary>
        public static string GetLeadName(int index)
        {
            if (!Enum.IsDefined(typeof(LeadName), index))
                return string.Empty;

            return ((LeadName)index).ToString().ToUpperInvariant();
        }

        public static CurveShape ClassifyShape(float[] raw)
        {
            if (raw == null || raw.Length < 5) return CurveShape.Other;

            // 1. remove NaNs
            float[] samples = StripNaNs(raw);
            if (samples.Length < 5) return CurveShape.Other;

            // 2. (optional) smoothing
            samples = Smooth(samples, 5);
            int n = samples.Length;

            // 3. global extrema
            float minVal = samples.Min();
            float maxVal = samples.Max();
            int minIdx = Array.IndexOf(samples, minVal);
            float swing = maxVal - minVal;
            if (swing < 1e-4f) return CurveShape.Other;      // almost flat

            // 4. amplitude ratios
            float preDrop = samples[0] - minVal;           // ≥ 0
            float postRise = samples[n - 1] - minVal;        // ≥ 0
            float preRatio = preDrop / swing;              // 0‒1
            float postRatio = postRise / swing;              // 0‒1

            // 5. plateau length (for U vs V)
            float tol = swing * 0.05f;                 // ±5 % around the trough
            int firstLow = Array.FindIndex(samples, x => x <= minVal + tol);
            int lastLow = Array.FindLastIndex(samples, x => x <= minVal + tol);
            int plateauLen = (lastLow >= firstLow && firstLow >= 0) ? lastLow - firstLow : 0;
            float plateauFr = plateauLen / (float)n;         // 0‒1

            // 6. position of the minimum
            float minPos = minIdx / (float)n;

            /* -------------------------------------------------------------------- */
            /*  DECISION RULES (relaxed)                                            */
            /* -------------------------------------------------------------------- */

            // L: big initial fall, little recovery, minimum in the later part
            bool looksLikeL =
                preRatio >= 0.25f &&                      // ≥25 % of full swing
                postRatio <= 0.20f &&                      // recovery ≤20 % of the fall
                minPos >= 0.60f;                        // minimum in last 40 %

            // U: falls & rises, flat bottom is wide
            bool looksLikeU =
                preRatio >= 0.15f &&
                postRatio >= 0.15f &&
                minPos >= 0.10f && minPos <= 0.90f &&
                plateauFr >= 0.20f;                        // flat ≥20 % of trace

            // V: falls & rises, bottom is narrow
            bool looksLikeV =
                preRatio >= 0.15f &&
                postRatio >= 0.15f &&
                minPos >= 0.10f && minPos <= 0.90f &&
                plateauFr < 0.20f &&
                RatioClose(preRatio, postRatio, 0.50f);    // two sides not wildly different

            // priority: L → U → V → Other
            if (looksLikeL) return CurveShape.L;
            if (looksLikeU) return CurveShape.U;
            if (looksLikeV) return CurveShape.V;
            return CurveShape.Other;
        }

        /* -------------------------------------------------------------------------- */
        /* Helpers                                                                    */
        /* -------------------------------------------------------------------------- */

        /// <summary>Returns a copy of <paramref name="src"/> with all NaNs removed.</summary>
        private static bool RatioClose(float a, float b, float tolerance)
        {
            // true if a and b are within ±tolerance*max(a,b)
            float max = Math.Max(Math.Abs(a), Math.Abs(b));
            return max == 0f || Math.Abs(a - b) <= tolerance * max;
        }

        private static float[] StripNaNs(float[] src)
        {
            int valid = 0;
            foreach (float v in src) if (!float.IsNaN(v)) valid++;

            float[] dst = new float[valid];
            int k = 0;
            foreach (float v in src)
                if (!float.IsNaN(v))
                    dst[k++] = v;

            return dst;
        }

        private static float[] Smooth(float[] data, int window)
        {
            int n = data.Length, half = window / 2;
            float[] outArr = new float[n];

            for (int i = 0; i < n; i++)
            {
                int start = Math.Max(0, i - half);
                int end = Math.Min(n - 1, i + half);

                float sum = 0f; int cnt = 0;
                for (int j = start; j <= end; j++)
                {
                    float v = data[j];
                    if (float.IsNaN(v)) continue;
                    sum += v; cnt++;
                }
                outArr[i] = cnt == 0 ? data[i] : sum / cnt;
            }
            return outArr;
        }
    }
}
