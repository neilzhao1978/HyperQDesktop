
using HyperQAnalysisRest;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcgUtilities
{
    // 12‑lead ECG names in the conventional order:
    // I, II, III, aVR, aVL, aVF, V1, V2, V3, V4, V5, V6
    public enum Lead
    {
        I = 0,
        II = 1,
        III = 2,
        aVR = 3,
        aVL = 4,
        aVF = 5,
        V1 = 6,
        V2 = 7,
        V3 = 8,
        V4 = 9,
        V5 = 10,
        V6 = 11
    }

    // Memory-only cache for ECG envelope arrays (12 leads) and their min/max values.
    // - Source: dataManager.HQHandler.GetEnvData(int leadIndex) returns float[]
    // - Public API uses Lead enum instead of int indices
    // - Thread-safe with a simple lock; returns copies to protect internal state
    public sealed class EcgEnvCache
    {
        private readonly DataManager _dataManager;

        // In-memory caches keyed by Lead
        private readonly Dictionary<Lead, float[]> _envCache = new Dictionary<Lead, float[]>();
        private readonly Dictionary<Lead, float> _envMaxCache = new Dictionary<Lead, float>();
        private readonly Dictionary<Lead, float> _envMinCache = new Dictionary<Lead, float>();

        private readonly object _sync = new object();


        // Singleton support
        private static readonly object _instanceSync = new object();
        private static EcgEnvCache _instance;

        public static bool IsInitialized
        {
            get { lock (_instanceSync) { return _instance != null; } }
        }

        // Initialize once; subsequent calls return the existing instance
        public static EcgEnvCache Initialize(DataManager dataManager)
        {
            if (dataManager == null) throw new ArgumentNullException(nameof(dataManager));
            lock (_instanceSync)
            {
                if (_instance == null)
                    _instance = new EcgEnvCache(dataManager);
                return _instance;
            }
        }

        // Force reinitialize with a new DataManager (replaces the singleton)
        public static EcgEnvCache Reinitialize(DataManager dataManager)
        {
            if (dataManager == null) throw new ArgumentNullException(nameof(dataManager));
            lock (_instanceSync)
            {
                _instance = new EcgEnvCache(dataManager);
                return _instance;
            }
        }

        // Get the singleton instance (throws if not initialized)
        public static EcgEnvCache Instance
        {
            get
            {
                lock (_instanceSync)
                {
                    if (_instance == null)
                        throw new InvalidOperationException("EcgEnvCache is not initialized. Call EcgEnvCache.Initialize(dataManager) first.");
                    return _instance;
                }
            }
        }

        // Optional: try-get without throwing
        public static bool TryGetInstance(out EcgEnvCache instance)
        {
            lock (_instanceSync)
            {
                instance = _instance;
                return instance != null;
            }
        }


        // Enumerate all leads in a fixed, conventional order
        private static readonly Lead[] AllLeadsOrdered = new[]
        {
            Lead.I, Lead.II, Lead.III, Lead.aVR, Lead.aVL, Lead.aVF,
            Lead.V1, Lead.V2, Lead.V3, Lead.V4, Lead.V5, Lead.V6
        };

        public EcgEnvCache(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
        }

        // Public API -----------------------------------------------------------

        // Get the envelope array for a lead, using cache if available; otherwise pull from source and cache.
        // Returns a copy (or an empty array if none).
        public float[] GetEnvDataCached(Lead lead)
        {
            EnsureValidLead(lead);

            // 1) In-memory
            lock (_sync)
            {
                if (_envCache.TryGetValue(lead, out var cached) && cached != null && cached.Length > 0)
                    return (float[])cached.Clone();
            }

            // 2) Source
            var source = GetEnvDataFromSource(lead);
            var cloned = CloneOrEmpty(source);
            var (min, max) = ComputeMinMaxSafe(cloned);

            lock (_sync)
            {
                _envCache[lead] = (float[])cloned.Clone();

                if (IsFinite(min)) _envMinCache[lead] = min; else _envMinCache.Remove(lead);
                if (IsFinite(max)) _envMaxCache[lead] = max; else _envMaxCache.Remove(lead);
            }

            return cloned;
        }

        // Average of all 12 leads' max values
        public float GetAverageOfMaxes()
        {
            return AverageOfMaxes(AllLeadsOrdered);
        }

        // Average of lead 0~5 max values (I, II, III, aVR, aVL, aVF)
        public float GetAverageOfMaxesLimb()
        {
            return AverageOfMaxes(AllLeadsOrdered.Take(6));
        }

        // Average of lead 6~11 max values (V1..V6)
        public float GetAverageOfMaxesChest()
        {
            return AverageOfMaxes(AllLeadsOrdered.Skip(6));
        }

        // Get the max envelope value for a lead.
        public float GetEnvMaxCached(Lead lead)
        {
            EnsureValidLead(lead);

            // 1) In-memory max
            lock (_sync)
            {
                if (_envMaxCache.TryGetValue(lead, out var max) && IsFinite(max))
                    return max;
            }

            // 2) Compute from in-memory array
            float[] inMem = null;
            lock (_sync)
            {
                if (_envCache.TryGetValue(lead, out var arr) && arr != null && arr.Length > 0)
                    inMem = (float[])arr.Clone();
            }
            if (inMem != null)
            {
                var computed = ComputeMaxSafe(inMem);
                if (IsFinite(computed))
                {
                    lock (_sync) { _envMaxCache[lead] = computed; }
                    return computed;
                }
            }

            // 3) Fetch array and compute
            var data = GetEnvDataCached(lead);
            var computedFromData = ComputeMaxSafe(data);

            if (IsFinite(computedFromData))
            {
                lock (_sync) { _envMaxCache[lead] = computedFromData; }
            }

            return computedFromData; // may be 0 if nothing valid
        }

        // Get the min envelope value for a lead.
        public float GetEnvMinCached(Lead lead)
        {
            EnsureValidLead(lead);

            // 1) In-memory min
            lock (_sync)
            {
                if (_envMinCache.TryGetValue(lead, out var min) && IsFinite(min))
                    return min;
            }

            // 2) Compute from in-memory array
            float[] inMem = null;
            lock (_sync)
            {
                if (_envCache.TryGetValue(lead, out var arr) && arr != null && arr.Length > 0)
                    inMem = (float[])arr.Clone();
            }
            if (inMem != null)
            {
                var computed = ComputeMinSafe(inMem);
                if (IsFinite(computed))
                {
                    lock (_sync) { _envMinCache[lead] = computed; }
                    return computed;
                }
            }

            // 3) Fetch array and compute
            var data = GetEnvDataCached(lead);
            var computedFromData = ComputeMinSafe(data);

            if (IsFinite(computedFromData))
            {
                lock (_sync) { _envMinCache[lead] = computedFromData; }
            }

            return computedFromData; // may be 0 if nothing valid
        }

        // Convenience: get both min and max for a lead in one pass when possible.
        public (float min, float max) GetEnvMinMaxCached(Lead lead)
        {
            EnsureValidLead(lead);

            // Serve from caches if both present
            bool haveMin, haveMax;
            float minVal = 0, maxVal = 0;
            lock (_sync)
            {
                haveMin = _envMinCache.TryGetValue(lead, out minVal) && IsFinite(minVal);
                haveMax = _envMaxCache.TryGetValue(lead, out maxVal) && IsFinite(maxVal);
                if (haveMin && haveMax) return (minVal, maxVal);
            }

            // Try compute from in-memory array
            float[] inMem = null;
            lock (_sync)
            {
                if (_envCache.TryGetValue(lead, out var arr) && arr != null && arr.Length > 0)
                    inMem = (float[])arr.Clone();
            }
            if (inMem != null)
            {
                (float mn, float mx) = ComputeMinMaxSafe(inMem);
                if (IsFinite(mn) && IsFinite(mx))
                {
                    lock (_sync)
                    {
                        _envMinCache[lead] = mn;
                        _envMaxCache[lead] = mx;
                    }
                    return (mn, mx);
                }
            }

            // Fetch data and compute once
            var data = GetEnvDataCached(lead);
            (float min, float max) pair = ComputeMinMaxSafe(data);

            if (IsFinite(pair.min) && IsFinite(pair.max))
            {
                lock (_sync)
                {
                    _envMinCache[lead] = pair.min;
                    _envMaxCache[lead] = pair.max;
                }
            }

            return pair;
        }

        // Convenience: get max values for all 12 leads.
        public Dictionary<Lead, float> GetAllEnvMaxes()
        {
            var result = new Dictionary<Lead, float>(12);
            foreach (var lead in AllLeadsOrdered)
                result[lead] = GetEnvMaxCached(lead);
            return result;
        }

        // Convenience: get min values for all 12 leads.
        public Dictionary<Lead, float> GetAllEnvMins()
        {
            var result = new Dictionary<Lead, float>(12);
            foreach (var lead in AllLeadsOrdered)
                result[lead] = GetEnvMinCached(lead);
            return result;
        }

        // NEW: Get the maximum of the per-lead max values across all 12 leads.
        public float GetMaxOfMaxes()
        {
            bool any = false;
            float best = float.MinValue;

            foreach (var lead in AllLeadsOrdered)
            {
                float m = GetEnvMaxCached(lead);
                if (!IsFinite(m)) continue;

                if (!any || m > best)
                {
                    best = m;
                    any = true;
                }
            }

            return any ? best : 0f;
        }

        // Helper: average of per-lead max values over a set of leads
        private float AverageOfMaxes(IEnumerable<Lead> leads)
        {
            if (leads == null) return 0f;

            double sum = 0.0;
            int count = 0;

            foreach (var lead in leads)
            {
                float m = GetEnvMaxCached(lead);
                if (!IsFinite(m)) continue;

                sum += m;
                count++;
            }

            return count > 0 ? (float)(sum / count) : 0f;
        }

        // NEW: Get the minimum of the per-lead max values across all 12 leads.
        public float GetMinOfMaxes()
        {
            bool any = false;
            float best = float.MaxValue;

            foreach (var lead in AllLeadsOrdered)
            {
                float m = GetEnvMaxCached(lead);
                if (!IsFinite(m)) continue;

                if (!any || m < best)
                {
                    best = m;
                    any = true;
                }
            }

            return any ? best : 0f;
        }

        // Warm up cache for all leads by loading arrays from source as needed.
        public void WarmEnvCacheForAllLeads()
        {
            foreach (var lead in AllLeadsOrdered)
                _ = GetEnvDataCached(lead);
        }

        // Force refresh from source (ignores cache), updates in-memory caches, and returns the fresh array.
        public float[] RefreshLeadFromSource(Lead lead)
        {
            EnsureValidLead(lead);

            var source = GetEnvDataFromSource(lead);
            var cloned = CloneOrEmpty(source);
            var (min, max) = ComputeMinMaxSafe(cloned);

            lock (_sync)
            {
                _envCache[lead] = (float[])cloned.Clone();

                if (IsFinite(min)) _envMinCache[lead] = min; else _envMinCache.Remove(lead);
                if (IsFinite(max)) _envMaxCache[lead] = max; else _envMaxCache.Remove(lead);
            }

            return cloned;
        }

        // Helpers to explicitly read/write the in-memory maps ------------------

        public bool TryGetEnvData(Lead lead, out float[] data)
        {
            EnsureValidLead(lead);

            lock (_sync)
            {
                if (_envCache.TryGetValue(lead, out var cached) && cached != null && cached.Length > 0)
                {
                    data = (float[])cached.Clone();
                    return true;
                }
            }

            data = Array.Empty<float>();
            return false;
        }

        public void SetEnvData(Lead lead, float[] data)
        {
            EnsureValidLead(lead);
            var cloned = CloneOrEmpty(data);
            var (min, max) = ComputeMinMaxSafe(cloned);

            lock (_sync)
            {
                _envCache[lead] = (float[])cloned.Clone();

                if (IsFinite(min)) _envMinCache[lead] = min; else _envMinCache.Remove(lead);
                if (IsFinite(max)) _envMaxCache[lead] = max; else _envMaxCache.Remove(lead);
            }
        }

        public bool TryGetEnvMax(Lead lead, out float max)
        {
            EnsureValidLead(lead);
            lock (_sync)
            {
                if (_envMaxCache.TryGetValue(lead, out var m) && IsFinite(m))
                {
                    max = m;
                    return true;
                }
            }
            max = 0f;
            return false;
        }

        public bool TryGetEnvMin(Lead lead, out float min)
        {
            EnsureValidLead(lead);
            lock (_sync)
            {
                if (_envMinCache.TryGetValue(lead, out var m) && IsFinite(m))
                {
                    min = m;
                    return true;
                }
            }
            min = 0f;
            return false;
        }

        public void ClearMemoryCache()
        {
            lock (_sync)
            {
                _envCache.Clear();
                _envMaxCache.Clear();
                _envMinCache.Clear();
            }
        }

        // Internals ------------------------------------------------------------

        private float[] GetEnvDataFromSource(Lead lead)
        {
            // Map enum to the int index expected by HQHandler (0..11)
            int idx = LeadToIndex(lead);
            return _dataManager?.HQHandler?.GetEnvData(idx) ?? Array.Empty<float>();
        }

        private static void EnsureValidLead(Lead lead)
        {
            // Validate that the cast int is in range and the value is defined
            int idx = (int)lead;
            if (idx < 0 || idx > 11 || !Enum.IsDefined(typeof(Lead), lead))
                throw new ArgumentOutOfRangeException(nameof(lead), "Lead must be one of the 12 standard ECG leads.");
        }

        private static int LeadToIndex(Lead lead) => (int)lead;

        private static bool IsFinite(float v) => !(float.IsNaN(v) || float.IsInfinity(v));

        // Robust min that ignores NaN/Infinity; returns 0 if no valid values.
        private static float ComputeMinSafe(IReadOnlyList<float> arr)
        {
            if (arr == null || arr.Count == 0) return 0f;

            bool any = false;
            float min = float.MaxValue;

            for (int i = 0; i < arr.Count; i++)
            {
                float v = arr[i];
                if (!IsFinite(v)) continue;

                if (!any || v < min)
                {
                    min = v;
                    any = true;
                }
            }

            return any ? min : 0f;
        }

        // Robust max that ignores NaN/Infinity; returns 0 if no valid values.
        private static float ComputeMaxSafe(IReadOnlyList<float> arr)
        {
            if (arr == null || arr.Count == 0) return 0f;

            bool any = false;
            float max = float.MinValue;

            for (int i = 0; i < arr.Count; i++)
            {
                float v = arr[i];
                if (!IsFinite(v)) continue;

                if (!any || v > max)
                {
                    max = v;
                    any = true;
                }
            }

            return any ? max : 0f;
        }

        // Compute min and max in a single pass.
        private static (float min, float max) ComputeMinMaxSafe(IReadOnlyList<float> arr)
        {
            if (arr == null || arr.Count == 0) return (0f, 0f);

            bool any = false;
            float min = float.MaxValue;
            float max = float.MinValue;

            for (int i = 0; i < arr.Count; i++)
            {
                float v = arr[i];
                if (!IsFinite(v)) continue;

                if (!any)
                {
                    min = max = v;
                    any = true;
                }
                else
                {
                    if (v < min) min = v;
                    if (v > max) max = v;
                }
            }

            return any ? (min, max) : (0f, 0f);
        }

        private static float[] CloneOrEmpty(float[] data) =>
            (data != null && data.Length > 0) ? (float[])data.Clone() : Array.Empty<float>();

        // Optional: legacy int-based wrappers (kept for compatibility). You can remove these if not needed.
        [Obsolete("Use GetEnvDataCached(Lead lead) instead.")]
        public float[] GetEnvDataCached(int leadIndex) => GetEnvDataCached(IndexToLead(leadIndex));

        [Obsolete("Use GetEnvMaxCached(Lead lead) instead.")]
        public float GetEnvMaxCached(int leadIndex) => GetEnvMaxCached(IndexToLead(leadIndex));

        [Obsolete("Use GetEnvMinCached(Lead lead) instead.")]
        public float GetEnvMinCached(int leadIndex) => GetEnvMinCached(IndexToLead(leadIndex));

        [Obsolete("Use RefreshLeadFromSource(Lead lead) instead.")]
        public float[] RefreshLeadFromSource(int leadIndex) => RefreshLeadFromSource(IndexToLead(leadIndex));

        private static Lead IndexToLead(int index)
        {
            if (index < 0 || index > 11) throw new ArgumentOutOfRangeException(nameof(index));
            return (Lead)index;
        }
    }
}
