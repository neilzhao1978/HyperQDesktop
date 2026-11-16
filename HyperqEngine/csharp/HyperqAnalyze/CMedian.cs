namespace HyperqEngine
{
    /// <summary><c>CMedian&lt;float,0&gt;</c> (Python: pyhq.exact.cmedian).</summary>
    internal static class CMedian
    {
        /// <summary><c>CMedian.Sort</c>: Hoare quicksort carrying an order array.</summary>
        private static void Sort(double[] arr, int[] order, int l, int r)
        {
            int i = l, j = r;
            double piv = arr[(l + r) / 2];
            while (true)
            {
                if (arr[i] < piv && i < r) { i++; continue; }
                while (piv < arr[j] && j > l) j--;
                if (i <= j)
                {
                    double t = arr[i]; arr[i] = arr[j]; arr[j] = t;
                    int o = order[i]; order[i] = order[j]; order[j] = o;
                    i++; j--;
                }
                if (i > j) break;
            }
            if (l < j) Sort(arr, order, l, j);
            if (i < r) Sort(arr, order, i, r);
        }

        /// <summary><c>CMedian.CalcNextMed(M, x, L, sArray, sOrder, IndOrder)</c>.</summary>
        private static void Next(int M, double x, int L, double[] s, int[] so, int[] io)
        {
            int num = M % L;
            int i = so[num];
            while (i < L - 1 && x > s[i + 1])
            {
                s[i] = s[i + 1];
                so[io[i + 1]] = so[io[i + 1]] - 1;
                int t = io[i]; io[i] = io[i + 1]; io[i + 1] = t;
                i++;
            }
            while (i > 0 && x < s[i - 1])
            {
                s[i] = s[i - 1];
                so[io[i - 1]] = so[io[i - 1]] + 1;
                int t = io[i]; io[i] = io[i - 1]; io[i - 1] = t;
                i--;
            }
            s[i] = x;
            so[io[i]] = i;
            io[i] = num;
        }

        private static double[] Filter(double[] X, int L, bool subtract)
        {
            int n = X.Length;
            int h = (L - 1) / 2;
            var s = new double[L];
            var io = new int[L];
            var so = new int[L];
            for (int j = 0; j < h; j++) { s[j] = 0.0; io[j] = j; }
            for (int k = h; k < L; k++) { s[k] = X[k - h]; io[k] = k; }
            Sort(s, io, 0, L - 1);
            for (int l = 0; l < L; l++) so[io[l]] = l;
            var Y = new double[n];
            Y[0] = subtract ? N.F(X[0] - s[h]) : s[h];
            for (int m = 1; m < n - h; m++)
            {
                Next(m - 1, X[m + h], L, s, so, io);
                Y[m] = subtract ? N.F(X[m] - s[h]) : s[h];
            }
            for (int m = n - h; m < n; m++)
            {
                if (m < 1) continue;
                Next(m - 1, 0.0, L, s, so, io);
                Y[m] = subtract ? N.F(X[m] - s[h]) : s[h];
            }
            return Y;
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

        /// <summary><c>SetMedianLength(length)</c> + per-sample <c>CalcNext</c> (median index (length−1)/2).</summary>
        public static float[] Stream(float[] X, int L)
        {
            int mid = (L - 1) / 2;
            var s = new double[L];
            var io = new int[L];
            var so = new int[L];
            for (int i = 0; i < L; i++) { io[i] = i; so[i] = i; }
            var Y = new float[X.Length];
            for (int m = 0; m < X.Length; m++)
            {
                Next(m % L, X[m], L, s, so, io);
                Y[m] = (float)s[mid];
            }
            return Y;
        }
    }
}
