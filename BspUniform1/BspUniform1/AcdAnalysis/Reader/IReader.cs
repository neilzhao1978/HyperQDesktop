using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis.Reader
{
    public interface IReader<TInput, TResult>
    {
        string Name { get; }
        TResult Read(TInput input);
    }

    public sealed class PositiveLeadResult
    {
        public List<string> Leads { get; set; }
        public string DisplayText { get; set; }
    }
    public sealed class HfmiResult
    {
        public List<string> Leads { get; set; }
        public List<float> Values { get; set; } // Same length/order as Leads

        // Returns the maximum numeric value in Values, ignoring NaN.
        // If Values is null/empty or all entries are NaN, returns float.NaN.
        public float GetMaxValue()
        {
            if (Values == null || Values.Count == 0)
                return float.NaN;

            float max = float.NegativeInfinity;
            bool found = false;

            for (int i = 0; i < Values.Count; i++)
            {
                var v = Values[i];
                if (float.IsNaN(v)) continue;

                if (!found || v > max)
                {
                    max = v;
                    found = true;
                }
            }

            return found ? max : float.NaN;
        }

        // Tries to get the maximum numeric value and its corresponding lead.
        // Returns true if a numeric max was found; otherwise false (lead null, value NaN).
        public bool TryGetMaxValueWithLead(out string lead, out float value)
        {
            lead = null;
            value = float.NaN;

            if (Values == null || Values.Count == 0)
                return false;

            float max = float.NegativeInfinity;
            int maxIndex = -1;

            for (int i = 0; i < Values.Count; i++)
            {
                var v = Values[i];
                if (float.IsNaN(v)) continue;

                if (maxIndex < 0 || v > max)
                {
                    max = v;
                    maxIndex = i;
                }
            }

            if (maxIndex < 0)
                return false;

            value = max;

            if (Leads != null && maxIndex < Leads.Count)
                lead = Leads[maxIndex];

            return true;
        }
    }
}
