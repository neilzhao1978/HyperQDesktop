using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace BspUniform1
{
    /// <summary>
    /// Represents a single dated feature/change entry from AddedFeatures.txt.
    /// </summary>
    internal sealed class FeatureLogEntry
    {
        public DateTime Date { get; }
        public string Title { get; }
        public IReadOnlyList<string> Details { get; }
        public int OriginalIndex { get; }

        public FeatureLogEntry(DateTime date, string title, IReadOnlyList<string> details, int originalIndex)
        {
            Date = date;
            Title = title ?? string.Empty;
            Details = details ?? Array.Empty<string>();
            OriginalIndex = originalIndex;
        }

        public string FormattedDate => Date.ToString("yyyy-MM-dd");

        public bool Matches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return true;
            }

            string needle = keyword.Trim();
            if (FormattedDate.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
            if (Title.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
            for (int i = 0; i < Details.Count; i++)
            {
                if (Details[i].IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>
    /// Loads, parses, filters, and sorts change log entries from the embedded AddedFeatures.txt resource.
    /// </summary>
    internal static class FeatureLogParser
    {
        private const string ResourceName = "BspUniform1.Resources.AddedFeatures.txt";
        private static readonly Regex HeaderPattern = new Regex(
            @"^\s*(\d{4})[-/](\d{1,2})[-/](\d{1,2})\s*[：:]\s*(.*)$",
            RegexOptions.Compiled);

        public static string LoadEmbeddedText()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
            {
                if (stream == null)
                {
                    return null;
                }
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        public static List<FeatureLogEntry> Parse(string content)
        {
            var entries = new List<FeatureLogEntry>();
            if (string.IsNullOrWhiteSpace(content))
            {
                return entries;
            }

            string normalized = content.Replace("\r\n", "\n").Replace("\r", "\n");
            string[] lines = normalized.Split('\n');

            DateTime currentDate = default(DateTime);
            string currentTitle = null;
            List<string> currentDetails = null;
            int index = 0;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                Match match = HeaderPattern.Match(line);
                if (match.Success && TryBuildDate(match, out DateTime parsedDate))
                {
                    if (currentTitle != null)
                    {
                        entries.Add(new FeatureLogEntry(currentDate, currentTitle, currentDetails, index++));
                    }

                    currentDate = parsedDate;
                    currentTitle = match.Groups[4].Value.Trim().TrimEnd('；', ';');
                    currentDetails = new List<string>();
                }
                else if (currentTitle != null)
                {
                    currentDetails.Add(line);
                }
            }

            if (currentTitle != null)
            {
                entries.Add(new FeatureLogEntry(currentDate, currentTitle, currentDetails, index));
            }

            return entries;
        }

        public static List<FeatureLogEntry> SortByDate(IEnumerable<FeatureLogEntry> entries, bool descending)
        {
            if (entries == null)
            {
                return new List<FeatureLogEntry>();
            }

            return descending
                ? entries.OrderByDescending(e => e.Date).ThenByDescending(e => e.OriginalIndex).ToList()
                : entries.OrderBy(e => e.Date).ThenBy(e => e.OriginalIndex).ToList();
        }

        private static bool TryBuildDate(Match match, out DateTime date)
        {
            date = default(DateTime);
            if (!int.TryParse(match.Groups[1].Value, out int year) ||
                !int.TryParse(match.Groups[2].Value, out int month) ||
                !int.TryParse(match.Groups[3].Value, out int day))
            {
                return false;
            }

            if (year < 1 || year > 9999 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                return false;
            }

            date = new DateTime(year, month, day);
            return true;
        }
    }
}
