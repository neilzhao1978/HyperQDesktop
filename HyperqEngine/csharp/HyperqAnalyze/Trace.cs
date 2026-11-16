using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace HyperqEngine
{
    /// <summary>
    /// Development aid: with the environment variable HQ_TRACE set to a file path, every analysed block writes
    /// its ROI state, heart rates, beat counts and block averages (the format of the engine-oracle harness
    /// described in the README), so a difference can be located block by block.
    /// </summary>
    internal static class Trace
    {
        private static readonly string Path = Environment.GetEnvironmentVariable("HQ_TRACE");
        private static StreamWriter _w;

        private static string R(double v)
        {
            return ((float)v).ToString("R", CultureInfo.InvariantCulture);
        }

        public static void Block(int blk, int roiState, int q0, int q1, BlockOut o)
        {
            if (string.IsNullOrEmpty(Path)) return;
            if (_w == null) _w = new StreamWriter(Path, false, new UTF8Encoding(false)) { AutoFlush = true };
            var sb = new StringBuilder();
            sb.Append("B " + blk + " roi " + roiState + " " + (roiState != 0 ? q0 : 0) + " " + (roiState != 0 ? q1 : 0));
            if (o.HasSegs)
            {
                sb.Append(" hr " + R(o.Hr) + " nhr " + R(o.NoisyHr) + " cnt");
                for (int l = 0; l < 12; l++) sb.Append(" " + o.Segs[l].CurCount);
            }
            _w.WriteLine(sb.ToString());
            if (!o.HasSegs) return;
            for (int l = 0; l < 12; l++)
            {
                var a = new StringBuilder("A " + blk + " " + l);
                foreach (double v in o.Segs[l].Cur) a.Append(" " + R(v));
                _w.WriteLine(a.ToString());
                var la = new StringBuilder("L " + blk + " " + l);
                foreach (double v in o.Segs[l].LongA) la.Append(" " + R(v));
                _w.WriteLine(la.ToString());
            }
        }
    }
}
