namespace HyperqEngine
{
    /// <summary>
    /// <c>CMedian&lt;float,0&gt;</c> (Python: pyhq.exact.cmedian): a running median over a window that is kept
    /// sorted, updated one sample at a time.
    /// </summary>
    internal static class CMedian
    {
        /// <summary><c>CMedian.Sort</c>: Hoare quicksort carrying an order array.</summary>
        private static void Sort(double[] arr, int[] order, int lo, int hi)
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
                    int tmpOrder = order[i]; order[i] = order[j]; order[j] = tmpOrder;
                    i++; j--;
                }
                if (i > j) break;
            }
            if (lo < j) Sort(arr, order, lo, j);
            if (i < hi) Sort(arr, order, i, hi);
        }

        /// <summary>
        /// <c>CMedian.CalcNextMed(M, x, L, sArray, sOrder, IndOrder)</c>: replaces the oldest value of the window
        /// with <paramref name="value"/> and moves it to its sorted place.
        /// sorted = the window's values in order; sortedPos[slot] = where a window slot sits in sorted;
        /// slotAt[i] = which window slot is at sorted position i.
        /// </summary>
        private static void Next(int step, double value, int window, double[] sorted, int[] sortedPos, int[] slotAt)
        {
            int oldestSlot = step % window;
            int i = sortedPos[oldestSlot];
            while (i < window - 1 && value > sorted[i + 1])
            {
                sorted[i] = sorted[i + 1];
                sortedPos[slotAt[i + 1]] = sortedPos[slotAt[i + 1]] - 1;
                int tmp = slotAt[i]; slotAt[i] = slotAt[i + 1]; slotAt[i + 1] = tmp;
                i++;
            }
            while (i > 0 && value < sorted[i - 1])
            {
                sorted[i] = sorted[i - 1];
                sortedPos[slotAt[i - 1]] = sortedPos[slotAt[i - 1]] + 1;
                int tmp = slotAt[i]; slotAt[i] = slotAt[i - 1]; slotAt[i - 1] = tmp;
                i--;
            }
            sorted[i] = value;
            sortedPos[slotAt[i]] = i;
            slotAt[i] = oldestSlot;
        }

        /// <summary>Centred running median (or the signal minus it) with zeros outside the signal.</summary>
        private static double[] Filter(double[] X, int window, bool subtract)
        {
            int length = X.Length;
            int half = (window - 1) / 2;
            var sorted = new double[window];
            var slotAt = new int[window];
            var sortedPos = new int[window];
            for (int j = 0; j < half; j++) { sorted[j] = 0.0; slotAt[j] = j; }
            for (int k = half; k < window; k++) { sorted[k] = X[k - half]; slotAt[k] = k; }
            Sort(sorted, slotAt, 0, window - 1);
            for (int l = 0; l < window; l++) sortedPos[slotAt[l]] = l;
            var result = new double[length];
            result[0] = subtract ? N.F(X[0] - sorted[half]) : sorted[half];
            for (int m = 1; m < length - half; m++)
            {
                Next(m - 1, X[m + half], window, sorted, sortedPos, slotAt);
                result[m] = subtract ? N.F(X[m] - sorted[half]) : sorted[half];
            }
            for (int m = length - half; m < length; m++)
            {
                if (m < 1) continue;
                Next(m - 1, 0.0, window, sorted, sortedPos, slotAt);
                result[m] = subtract ? N.F(X[m] - sorted[half]) : sorted[half];
            }
            return result;
        }

        /// <summary><c>CMedian.MedianFilter</c>; length &gt; len(X) copies the input.</summary>
        public static double[] MedianFilter(double[] x, int length)
        {
            if (length > x.Length) return (double[])x.Clone();
            return Filter(x, length, false);
        }

        /// <summary><c>CMedian.SubtractMedian</c>.</summary>
        public static double[] SubtractMedian(double[] x, int length)
        {
            if (length > x.Length) return (double[])x.Clone();
            return Filter(x, length, true);
        }

        /// <summary><c>SetMedianLength(length)</c> + per-sample <c>CalcNext</c> (median index (length-1)/2), not centred.</summary>
        public static float[] Stream(float[] input, int window)
        {
            var streamer = new Streamer(window);
            var result = new float[input.Length];
            for (int m = 0; m < input.Length; m++) result[m] = streamer.Push(input[m]);
            return result;
        }

        /// <summary>The state of <see cref="Stream"/>, fed one sample at a time.</summary>
        public sealed class Streamer
        {
            private readonly int window, mid;
            private readonly double[] sorted;
            private readonly int[] slotAt, sortedPos;
            private int step;

            public Streamer(int window)
            {
                this.window = window;
                mid = (window - 1) / 2;
                sorted = new double[window];
                slotAt = new int[window];
                sortedPos = new int[window];
                for (int i = 0; i < window; i++) { slotAt[i] = i; sortedPos[i] = i; }
            }

            /// <summary>Adds a sample and returns the median of the last <c>window</c> samples (zeros before the first).</summary>
            public float Push(float value)
            {
                Next(step % window, value, window, sorted, sortedPos, slotAt);
                step++;
                return (float)sorted[mid];
            }
        }
    }
}
