using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace HyperqEngine
{
    /// <summary>
    /// HyperqAnalyze: the C# port of the Python <c>hyperq-analyze</c> tool.
    ///
    ///     HyperqAnalyze.exe A.XML a_bsp
    ///
    /// Input: an Edan XML (rest or stress, told apart by exerciseTime) or a Schiller metadata XML (rest, with the
    /// same-name .ful beside it). Output: the original HyperQ Analyzer's `_bsp`.
    /// </summary>
    internal static class Program
    {
        private const string Usage =
@"HyperqAnalyze <input.xml> <output_bsp> [options]

  Writes the original HyperQ Analyzer's _bsp for an Edan XML (rest or stress, by exerciseTime)
  or a Schiller rest recording (metadata .xml with the same-name .ful beside it).
  Default settings are those of analyze/config.py in the Python tool.

Options (for validation against _bsp files written with other site settings):
  --set Name=Value     override a RestTestHistory / StressTestHistory value, e.g. --set MaxQRS=110
  --protocol Text      Stress AnalysisTestInfo.Protocol (default empty)
  --selfcheck          compare the computed Hilbert low-pass with the dumped runtime coefficients and exit";

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var cfg = new Config();
            string src = null, outp = null;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--selfcheck") return SelfCheck();
                if (a == "--set" && i + 1 < args.Length)
                {
                    string[] kv = args[++i].Split(new[] { '=' }, 2);
                    if (kv.Length != 2) { Console.Error.WriteLine(Usage); return 2; }
                    cfg.Set(kv[0], N.ParseDouble(kv[1]));
                }
                else if (a == "--protocol" && i + 1 < args.Length) cfg.StressProtocol = args[++i];
                else if (a.StartsWith("--", StringComparison.Ordinal)) { Console.Error.WriteLine(Usage); return 2; }
                else if (src == null) src = a;
                else if (outp == null) outp = a;
                else { Console.Error.WriteLine(Usage); return 2; }
            }
            if (src == null || outp == null)
            {
                Console.WriteLine(Usage);
                return 2;
            }
            var sw = Stopwatch.StartNew();
            try
            {
                BspDocument doc = Analyzer.Analyze(src, cfg);
                doc.Write(outp);
                Console.WriteLine("{0} → {1}（{2}，{3} 秒）", src, outp, doc.TestType,
                    (sw.Elapsed.TotalSeconds).ToString("0.0", CultureInfo.InvariantCulture));
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("{0}: {1}: {2}", src, ex.GetType().Name, ex.Message);
                return 1;
            }
        }

        private static int SelfCheck()
        {
            var F = Fixtures.LoadFields(Fixtures.RestParams);
            double[] hn, hd, dn, dd;
            Filters.BuildIir((int)F[200], F[201] / (int)F[1], 0.0, 1, out hn, out hd);
            if (!Fixtures.DumpedHilbert(out dn, out dd)) { Console.WriteLine("no dumped Hilbert coefficients"); return 1; }
            int bad = 0;
            for (int i = 0; i < Math.Min(hn.Length, dn.Length); i++)
            {
                Console.WriteLine("num[{0}] computed {1:R} dumped {2:R}", i, hn[i], dn[i]);
                if (hn[i] != dn[i]) bad++;
            }
            for (int i = 0; i < Math.Min(hd.Length, dd.Length); i++)
            {
                Console.WriteLine("den[{0}] computed {1:R} dumped {2:R}", i, hd[i], dd[i]);
                if (hd[i] != dd[i]) bad++;
            }
            Console.WriteLine(bad == 0 ? "Hilbert low-pass: identical" : bad + " coefficient(s) differ");
            return bad == 0 ? 0 : 1;
        }
    }
}
