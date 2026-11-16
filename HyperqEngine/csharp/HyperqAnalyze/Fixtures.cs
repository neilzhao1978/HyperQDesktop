using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace HyperqEngine
{
    /// <summary>
    /// Engine parameter snapshots from <c>HyperqEngine\fixtures\</c>, embedded in the exe (no patient data).
    /// Values are parsed with a correctly rounded parser so they equal Python's <c>float(str)</c> bit for bit.
    /// </summary>
    internal static class Fixtures
    {
        public const string RestParams = "params_full_rest_case01.csv";
        public const string StressParams = "params_full_stress.csv";
        private const string AlignCsv = "align_params_rest_case01.csv";
        private const string S5Csv = "s5_coef.csv";
        private const string RestConst = "s7_const_case01.csv";
        private const string StressConst = "s7_const_stress_case01.csv";

        private static List<string[]> Rows(string name)
        {
            Assembly asm = typeof(Fixtures).Assembly;
            using (Stream s = asm.GetManifestResourceStream("fixtures." + name))
            {
                if (s == null) throw new FileNotFoundException("Embedded fixture missing: " + name);
                using (var r = new StreamReader(s, Encoding.UTF8))
                {
                    var rows = new List<string[]>();
                    string line;
                    while ((line = r.ReadLine()) != null)
                    {
                        if (line.Length == 0) continue;
                        rows.Add(line.Split(','));
                    }
                    return rows;
                }
            }
        }

        /// <summary><c>pipeline.load_fields</c>: header skipped, rows whose key is not an int are ignored.</summary>
        public static Dictionary<int, double> LoadFields(string name)
        {
            var o = new Dictionary<int, double>();
            List<string[]> rows = Rows(name);
            for (int i = 1; i < rows.Count; i++)
            {
                int k;
                if (rows[i].Length < 2) continue;
                if (!int.TryParse(rows[i][0], System.Globalization.NumberStyles.AllowLeadingSign,
                        System.Globalization.CultureInfo.InvariantCulture, out k)) continue;
                try { o[k] = N.ParseDouble(rows[i][1]); }
                catch (FormatException) { }
            }
            return o;
        }

        public static AlignParams AlignParams(IDictionary<int, double> F)
        {
            var kv = new Dictionary<string, double>();
            List<string[]> rows = Rows(AlignCsv);
            for (int i = 1; i < rows.Count; i++) kv[rows[i][0] + "|" + rows[i][1]] = N.ParseDouble(rows[i][2]);
            int n = (int)kv["mem|PeakAlignment[0].+80"];
            var num = new double[n];
            var den = new double[n];
            for (int i = 0; i < n; i++) { num[i] = kv["num|" + i]; den[i] = kv["den|" + i]; }
            var leads = new int[5];
            for (int i = 0; i < 5; i++) leads[i] = (int)kv["mem|alignLead" + i];
            int fs = (int)F[1];
            return new AlignParams
            {
                Fs = fs, PlFreq = (int)F[3], Hist = (int)F[144], QrsLen = (int)F[84] + 1, ThrFirst = F[12],
                ThrUpdate = F[20], Fine = F[190] != 0, AlignedThr = F[12], Leads = leads, Num = num, Den = den
            };
        }

        public static void S5Coefficients(string group, out double[] num, out double[] den)
        {
            var nl = new List<double>();
            var dl = new List<double>();
            List<string[]> rows = Rows(S5Csv);
            for (int i = 1; i < rows.Count; i++)
            {
                string[] r = rows[i];
                if (r[0] != group) continue;
                if (r[1] == "num") nl.Add(N.ParseDouble(r[3]));
                else if (r[1] == "den") dl.Add(N.ParseDouble(r[3]));
            }
            num = nl.ToArray();
            den = dl.ToArray();
        }

        /// <summary><c>icmi.constants_from_dump</c>: runtime FFT twiddles/weights and envelope FIR; Hilbert IIR from BuildIIRFilter.</summary>
        public static Constants Constants(IDictionary<int, double> F, bool stress)
        {
            var d = new Dictionary<string, SortedDictionary<int, string>>();
            foreach (string[] r in Rows(stress ? StressConst : RestConst))
            {
                int idx;
                if (r.Length < 3 || !int.TryParse(r[1], out idx)) continue;
                SortedDictionary<int, string> m;
                if (!d.TryGetValue(r[0], out m)) d[r[0]] = m = new SortedDictionary<int, string>();
                m[idx] = r[2];
            }
            Func<string, double[]> vec = key =>
            {
                SortedDictionary<int, string> m = d[key];
                var v = new double[m.Count];
                for (int i = 0; i < m.Count; i++) v[i] = N.ParseDouble(m[i]);
                return v;
            };
            double[] hn, hd;
            if (d.ContainsKey("hil_num")) { hn = vec("hil_num"); hd = vec("hil_den"); }
            else Filters.BuildIir((int)F[200], F[201] / (int)F[1], 0.0, 1, out hn, out hd);
            double[] w = vec("A558");
            for (int i = 0; i < w.Length; i++) w[i] = N.F(w[i]);
            return new Constants { FftCos = vec("I2"), FftSin = vec("I3"), HqWeight = w, EnvFir = vec("env"), HilNum = hn, HilDen = hd };
        }

        /// <summary>For the self-check: the rest dump's own Hilbert coefficients ("hnum"/"hden"), unused by the engine.</summary>
        public static bool DumpedHilbert(out double[] num, out double[] den)
        {
            num = den = null;
            var n = new SortedDictionary<int, double>();
            var dd = new SortedDictionary<int, double>();
            foreach (string[] r in Rows(RestConst))
            {
                int idx;
                if (r.Length < 3 || !int.TryParse(r[1], out idx)) continue;
                if (r[0] == "hnum") n[idx] = N.ParseDouble(r[2]);
                if (r[0] == "hden") dd[idx] = N.ParseDouble(r[2]);
            }
            if (n.Count == 0) return false;
            num = new double[n.Count];
            den = new double[dd.Count];
            n.Values.CopyTo(num, 0);
            dd.Values.CopyTo(den, 0);
            return true;
        }
    }
}
