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
            var fields = new Dictionary<int, double>();
            List<string[]> rows = Rows(name);
            for (int i = 1; i < rows.Count; i++)
            {
                int key;
                if (rows[i].Length < 2) continue;
                if (!int.TryParse(rows[i][0], System.Globalization.NumberStyles.AllowLeadingSign,
                        System.Globalization.CultureInfo.InvariantCulture, out key)) continue;
                try { fields[key] = N.ParseDouble(rows[i][1]); }
                catch (FormatException) { }
            }
            return fields;
        }

        public static AlignParams AlignParams(IDictionary<int, double> F)
        {
            var values = new Dictionary<string, double>();
            List<string[]> rows = Rows(AlignCsv);
            for (int i = 1; i < rows.Count; i++) values[rows[i][0] + "|" + rows[i][1]] = N.ParseDouble(rows[i][2]);
            int coefCount = (int)values["mem|PeakAlignment[0].+80"];
            var num = new double[coefCount];
            var den = new double[coefCount];
            for (int i = 0; i < coefCount; i++) { num[i] = values["num|" + i]; den[i] = values["den|" + i]; }
            var leads = new int[AlignState.AlignLeadCount];
            for (int i = 0; i < AlignState.AlignLeadCount; i++) leads[i] = (int)values["mem|alignLead" + i];
            int sampleRate = (int)F[Param.SampleRate];
            return new AlignParams
            {
                SampleRate = sampleRate, PlFreq = (int)F[Param.PowerLineFreq], History = (int)F[Param.History], QrsLen = (int)F[Param.QrsCompareLength] + 1, ThrFirst = F[Param.MinBeatCorr],
                ThrUpdate = F[Param.TemplateUpdateCorr], Fine = F[Param.FineAlign] != 0, AlignedThr = F[Param.MinBeatCorr], Leads = leads, Num = num, Den = den
            };
        }

        public static void S5Coefficients(string group, out double[] num, out double[] den)
        {
            var numList = new List<double>();
            var denList = new List<double>();
            List<string[]> rows = Rows(S5Csv);
            for (int i = 1; i < rows.Count; i++)
            {
                string[] row = rows[i];
                if (row[0] != group) continue;
                if (row[1] == "num") numList.Add(N.ParseDouble(row[3]));
                else if (row[1] == "den") denList.Add(N.ParseDouble(row[3]));
            }
            num = numList.ToArray();
            den = denList.ToArray();
        }

        /// <summary><c>icmi.constants_from_dump</c>: runtime FFT twiddles/weights and envelope FIR; Hilbert IIR from BuildIIRFilter.</summary>
        public static Constants Constants(IDictionary<int, double> F, bool stress)
        {
            var tables = new Dictionary<string, SortedDictionary<int, string>>();
            foreach (string[] row in Rows(stress ? StressConst : RestConst))
            {
                int index;
                if (row.Length < 3 || !int.TryParse(row[1], out index)) continue;
                SortedDictionary<int, string> table;
                if (!tables.TryGetValue(row[0], out table)) tables[row[0]] = table = new SortedDictionary<int, string>();
                table[index] = row[2];
            }
            Func<string, double[]> vector = key =>
            {
                SortedDictionary<int, string> table = tables[key];
                var values = new double[table.Count];
                for (int i = 0; i < table.Count; i++) values[i] = N.ParseDouble(table[i]);
                return values;
            };
            double[] hilNum, hilDen;
            if (tables.ContainsKey("hil_num")) { hilNum = vector("hil_num"); hilDen = vector("hil_den"); }
            else Filters.BuildIir((int)F[Param.HilbertLowPassOrder], F[Param.HilbertLowPassHz] / (int)F[Param.SampleRate], 0.0, Filters.IirLowPass, out hilNum, out hilDen);
            double[] hqWeight = vector("A558");
            for (int i = 0; i < hqWeight.Length; i++) hqWeight[i] = N.F(hqWeight[i]);
            return new Constants { FftCos = vector("I2"), FftSin = vector("I3"), HqWeight = hqWeight, EnvFir = vector("env"), HilNum = hilNum, HilDen = hilDen };
        }

        /// <summary>For the self-check: the rest dump's own Hilbert coefficients ("hnum"/"hden"), unused by the engine.</summary>
        public static bool DumpedHilbert(out double[] num, out double[] den)
        {
            num = den = null;
            var numByIndex = new SortedDictionary<int, double>();
            var denByIndex = new SortedDictionary<int, double>();
            foreach (string[] row in Rows(RestConst))
            {
                int index;
                if (row.Length < 3 || !int.TryParse(row[1], out index)) continue;
                if (row[0] == "hnum") numByIndex[index] = N.ParseDouble(row[2]);
                if (row[0] == "hden") denByIndex[index] = N.ParseDouble(row[2]);
            }
            if (numByIndex.Count == 0) return false;
            num = new double[numByIndex.Count];
            den = new double[denByIndex.Count];
            numByIndex.Values.CopyTo(num, 0);
            denByIndex.Values.CopyTo(den, 0);
            return true;
        }
    }
}
