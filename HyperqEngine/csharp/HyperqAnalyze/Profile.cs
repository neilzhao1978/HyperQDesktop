using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace HyperqEngine
{
    /// <summary>
    /// Development aid: with the environment variable HQ_PROFILE set (to anything), the time spent in each stage is
    /// added up and written to stderr at the end. Stages are measured on the calling thread; a stage that runs its
    /// leads in parallel is measured as a whole.
    /// </summary>
    internal static class Profile
    {
        public static readonly bool Enabled = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("HQ_PROFILE"));
        private static readonly Dictionary<string, long> Ticks = new Dictionary<string, long>();
        private static readonly List<string> Order = new List<string>();

        private sealed class Timer : IDisposable
        {
            private readonly string stage;
            private readonly long start = Stopwatch.GetTimestamp();
            public Timer(string name) { stage = name; }
            public void Dispose() { Add(stage, Stopwatch.GetTimestamp() - start); }
        }

        /// <summary>using (Profile.Stage("name")) { ... }; returns null (no cost) when profiling is off.</summary>
        public static IDisposable Stage(string name)
        {
            return Enabled ? new Timer(name) : null;
        }

        public static void Add(string stage, long ticks)
        {
            lock (Ticks)
            {
                long sum;
                if (!Ticks.TryGetValue(stage, out sum)) Order.Add(stage);
                Ticks[stage] = sum + ticks;
            }
        }

        public static void Report()
        {
            if (!Enabled) return;
            double total = Ticks.Values.Sum();
            foreach (string stage in Order)
                Console.Error.WriteLine(string.Format(CultureInfo.InvariantCulture, "  {0,-24} {1,8:0.000} s  {2,5:0.0} %",
                    stage, Ticks[stage] / (double)Stopwatch.Frequency, total > 0 ? 100.0 * Ticks[stage] / total : 0.0));
        }
    }
}
