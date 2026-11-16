using System;
using System.Collections.Generic;

namespace HyperqEngine
{
    /// <summary>
    /// <c>PreProcess</c> data path (Python: pyhq.exact.preprocess + pipeline.run's two buffers).
    /// The detection buffer subtracts an F103-point streaming-median baseline, the averaging buffer does not;
    /// everything else (gain, power-line cancellation, saturation flags) is shared, so both come from one pass.
    /// </summary>
    internal sealed class Preprocess
    {
        public sealed class Block
        {
            public double[][] Det;     // [lead][hist + B]  UpdateHistory(1)
            public double[][] Avg;     // [lead][hist + B]  UpdateHistory(0)
            public byte[][] Sat;       // [lead][hist + B]
        }

        private readonly int _fs, _plFreq, _plHarm, _plWin, _baseLen, _block, _hist;
        private readonly double _gain, _satMax;
        private readonly bool _flag145;

        public Preprocess(IDictionary<int, double> F)
        {
            _fs = (int)F[1];
            _gain = F[4];
            _satMax = F[5];
            _plFreq = (int)F[3];
            _plHarm = (int)F[87];
            _plWin = (int)F[101];
            _baseLen = (int)F[103];
            _flag145 = F[145] != 0;
            _block = _fs * 10;
            _hist = (int)F[144];
        }

        public int BlockLength { get { return _block; } }
        public int History { get { return _hist; } }

        private static double[][] PowerlineTables(int fs, int freq, int harm, int win, out double[][] sin)
        {
            var cos = new double[harm][];
            sin = new double[harm][];
            for (int i = 0; i < harm; i++)
            {
                int k = freq * (i + 1) * win / fs;
                double w = N.F(Math.PI * 2.0 * k / win);
                cos[i] = new double[win];
                sin[i] = new double[win];
                for (int j = 0; j < win; j++)
                {
                    double jd = (double)(float)j;
                    cos[i][j] = N.F(N.Cos(w * jd));
                    sin[i][j] = N.F(N.Sin(w * jd));
                }
            }
            return cos;
        }

        private static void ClearPowerline(double[] a, double[][] cs, double[][] ss, int win)
        {
            int n = a.Length;
            double winf = N.F(win);
            for (int i = 0; i < n; i += win)
            {
                int m = Math.Min(win, n - i);
                for (int h = 0; h < cs.Length; h++)
                {
                    double[] c = cs[h], s = ss[h];
                    double num = 0.0, num2 = 0.0;
                    for (int k = 0; k < m; k++)
                    {
                        num = N.F(num + a[i + k] * c[k]);
                        num2 = N.F(num2 + a[i + k] * s[k]);
                    }
                    for (int k = 0; k < m; k++)
                    {
                        double t = 2.0 * (num * c[k] + num2 * s[k]) / winf;
                        a[i + k] = N.F(a[i + k] - t);
                    }
                }
            }
        }

        /// <summary>Splits the 12-lead input (float32 digits) into processing blocks with history.</summary>
        public IEnumerable<Block> Run(float[][] data)
        {
            int leads = data.Length;
            int n = data[0].Length;
            double gain = N.F(_gain);
            var raw = new float[leads][];
            for (int l = 0; l < leads; l++)
            {
                raw[l] = new float[n];
                for (int t = 0; t < n; t++) raw[l][t] = (float)((double)data[l][t] * gain);
            }
            int h = (_baseLen - 1) / 2;
            var bas = new float[leads][];
            for (int l = 0; l < leads; l++)
            {
                bas[l] = new float[n];
                if (_baseLen != 0)
                {
                    float[] med = CMedian.Stream(raw[l], _baseLen);
                    Array.Copy(med, h, bas[l], 0, n - h);
                }
            }
            double satThr = N.F(0.99 * N.F(_satMax));
            double[][] ss;
            double[][] cs = PowerlineTables(_fs, _plFreq, _plHarm, _plWin, out ss);
            int shift = _fs / 2;
            int B = _block;
            int H = _hist;
            double[][] prevDet = null, prevAvg = null;
            byte[][] prevSat = null;
            for (int k = 0; (k + 1) * B <= n; k++)
            {
                int lo = k * B - shift;
                var blk = new Block { Det = new double[leads][], Avg = new double[leads][], Sat = new byte[leads][] };
                var satB = new byte[leads][];
                var rbs = new double[leads][];
                var bbs = new double[leads][];
                for (int l = 0; l < leads; l++)
                {
                    var rb = new double[B];
                    var bb = new double[B];
                    for (int t = 0; t < B; t++)
                    {
                        int idx = lo + t;
                        if (idx >= 0) { rb[t] = raw[l][idx]; bb[t] = bas[l][idx]; }
                    }
                    var sat = new byte[B];
                    int satSum = 0;
                    for (int t = 0; t < B; t++)
                    {
                        sat[t] = (byte)(Math.Abs(rb[t]) <= satThr ? 1 : 0);
                        satSum += sat[t];
                    }
                    double m0, sd0, m1, sd1;
                    Arr.MeanStd(rb, out m0, out sd0);
                    ClearPowerline(rb, cs, ss, _plWin);
                    Arr.MeanStd(rb, out m1, out sd1);
                    double ratio = sd0 != 0.0 ? sd1 / sd0
                        : ((sd1 == 0.0 || double.IsNaN(sd1)) ? double.NaN : double.PositiveInfinity);
                    if ((_flag145 && ratio < 0.5) || satSum < 0.8 * B)
                        for (int t = 0; t < B; t++) sat[t] = 0;
                    satB[l] = sat;
                    rbs[l] = rb;
                    bbs[l] = bb;
                }
                for (int t = 0; t < B; t++)
                {
                    byte both = (byte)(satB[0][t] & satB[1][t]);
                    for (int l = 2; l <= 5 && l < leads; l++) satB[l][t] &= both;
                }
                for (int l = 0; l < leads; l++)
                {
                    var det = new double[H + B];
                    var avg = new double[H + B];
                    var sat = new byte[H + B];
                    if (prevDet != null)
                    {
                        int pl = prevDet[l].Length;
                        Array.Copy(prevDet[l], pl - H, det, 0, H);
                        Array.Copy(prevAvg[l], pl - H, avg, 0, H);
                        Array.Copy(prevSat[l], pl - H, sat, 0, H);
                    }
                    for (int t = 0; t < B; t++)
                    {
                        det[H + t] = N.F(rbs[l][t] - bbs[l][t]);
                        avg[H + t] = N.F(rbs[l][t] - 0.0);
                        sat[H + t] = satB[l][t];
                    }
                    blk.Det[l] = det;
                    blk.Avg[l] = avg;
                    blk.Sat[l] = sat;
                }
                prevDet = blk.Det;
                prevAvg = blk.Avg;
                prevSat = blk.Sat;
                yield return blk;
            }
        }
    }
}
