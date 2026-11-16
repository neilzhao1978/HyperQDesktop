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
        private static StreamWriter _writer;

        private static string R(double v)
        {
            return ((float)v).ToString("R", CultureInfo.InvariantCulture);
        }

        public static void Block(int blockIndex, int roiState, int qrsPos1, int qrsPos2, BlockOut block)
        {
            if (string.IsNullOrEmpty(Path)) return;
            if (_writer == null) _writer = new StreamWriter(Path, false, new UTF8Encoding(false)) { AutoFlush = true };
            var sb = new StringBuilder();
            sb.Append("B " + blockIndex + " roi " + roiState + " " + (roiState != 0 ? qrsPos1 : 0) + " " + (roiState != 0 ? qrsPos2 : 0));
            if (block.HasSegs)
            {
                sb.Append(" hr " + R(block.Hr) + " nhr " + R(block.NoisyHr) + " cnt");
                for (int l = 0; l < Leads.Count; l++) sb.Append(" " + block.Segs[l].CurCount);
            }
            _writer.WriteLine(sb.ToString());
            if (!block.HasSegs) return;
            for (int l = 0; l < Leads.Count; l++)
            {
                var avgLine = new StringBuilder("A " + blockIndex + " " + l);
                foreach (double v in block.Segs[l].Cur) avgLine.Append(" " + R(v));
                _writer.WriteLine(avgLine.ToString());
                var longLine = new StringBuilder("L " + blockIndex + " " + l);
                foreach (double v in block.Segs[l].LongA) longLine.Append(" " + R(v));
                _writer.WriteLine(longLine.ToString());
            }
        }
    }
}
