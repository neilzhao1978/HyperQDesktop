using System;
using HyperQAnalysisRest.Settings;

namespace PrintPlugin
{
    /// <summary>
    /// The order of the printed / saved PDF pages, from Config\bsp.properties:
    ///
    ///   PRINT_PAGE_ORDER WAVEFORM_FIRST   the analyzer's waveform page, then the report table pages (default)
    ///   PRINT_PAGE_ORDER TABLE_FIRST      the report table pages, then the waveform page
    ///
    /// The key is optional; an unknown value falls back to the default with a warning.
    /// </summary>
    internal static class ReportPageOrder
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportPageOrder));

        public const string KEY = "PRINT_PAGE_ORDER";
        public const string WAVEFORM_FIRST = "WAVEFORM_FIRST";
        public const string TABLE_FIRST = "TABLE_FIRST";

        /// <summary>True when the report table pages are to print before the waveform page.</summary>
        public static bool TableFirst()
        {
            string propFile = BSPAppSettings.GetPropFile();
            string value = BspProperties.Read(propFile, KEY);
            if (value == null || string.Equals(value, WAVEFORM_FIRST, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            if (string.Equals(value, TABLE_FIRST, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            _log.Warn("Unknown " + KEY + " '" + value + "' in " + propFile + "; using " + WAVEFORM_FIRST);
            return false;
        }
    }
}
