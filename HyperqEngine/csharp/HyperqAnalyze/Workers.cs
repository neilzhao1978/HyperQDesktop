using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace HyperqEngine
{
    /// <summary>
    /// Runs per-lead work on several cores. Each lead's computation only touches that lead's own state and reads
    /// shared read-only data, so the results are the same bits whatever the number of threads (checked against the
    /// sequential run on the test recordings). Threads = 1 runs the leads one after another, as before.
    /// </summary>
    internal static class Workers
    {
        /// <summary>Set by --threads; default = the logical processors of the PC.</summary>
        public static int Threads = Environment.ProcessorCount;

        /// <summary>body(0) … body(count − 1), in parallel when Threads &gt; 1.</summary>
        public static void ForEach(int count, Action<int> body)
        {
            if (Threads <= 1 || count <= 1)
            {
                for (int i = 0; i < count; i++) body(i);
                return;
            }
            // A sequential run stops at the first failing item; rethrow the lowest-numbered failure the same way,
            // so the error message does not depend on which thread failed first.
            var errors = new Exception[count];
            Parallel.For(0, count, new ParallelOptions { MaxDegreeOfParallelism = Threads }, i =>
            {
                try { body(i); }
                catch (Exception ex) { errors[i] = ex; }
            });
            foreach (Exception error in errors)
                if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }
    }
}
