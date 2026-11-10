using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BspUniform1.bspFileFormat;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace HyperQBatch.Export
{
    /// <summary>The twelve leads as the templates name them: Ⅰ导联 … V6导联.</summary>
    internal static class ExportLeads
    {
        public static readonly LeadName[] All =
        {
            LeadName.I, LeadName.II, LeadName.III, LeadName.aVR, LeadName.aVL, LeadName.aVF,
            LeadName.V1, LeadName.V2, LeadName.V3, LeadName.V4, LeadName.V5, LeadName.V6
        };

        /// <summary>The caption in a header (Roman numerals Ⅰ Ⅱ Ⅲ, as in the templates).</summary>
        public static string Caption(LeadName lead)
        {
            switch (lead)
            {
                case LeadName.I: return "Ⅰ";
                case LeadName.II: return "Ⅱ";
                case LeadName.III: return "Ⅲ";
                default: return lead.ToString();
            }
        }

        /// <summary>"Ⅰ导联" (the lead row of a two-row header).</summary>
        public static string Label(LeadName lead)
        {
            return Caption(lead) + "导联";
        }

        // Longest first, so that "III导联" is not read as "I导联"; the ASCII spellings are accepted too.
        private static readonly KeyValuePair<string, LeadName>[] Suffixes = All
            .SelectMany(l => new[]
            {
                new KeyValuePair<string, LeadName>(Caption(l) + "导联", l),
                new KeyValuePair<string, LeadName>(l + "导联", l)
            })
            .GroupBy(p => p.Key, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
            .OrderByDescending(p => p.Key.Length)
            .ToArray();

        /// <summary>Splits "相对下降Ⅰ导联" into "相对下降" and lead I; false for a header of no lead.</summary>
        public static bool TrySplit(string header, out string measure, out LeadName lead)
        {
            foreach (KeyValuePair<string, LeadName> suffix in Suffixes)
            {
                if (header.Length > suffix.Key.Length && header.EndsWith(suffix.Key, StringComparison.OrdinalIgnoreCase))
                {
                    measure = header.Substring(0, header.Length - suffix.Key.Length);
                    lead = suffix.Value;
                    return true;
                }
            }
            measure = null;
            lead = LeadName.I;
            return false;
        }

        /// <summary>Reads a lead label on its own: "Ⅰ导联", "aVR导联", "V6" ….</summary>
        public static bool TryParseLabel(string text, out LeadName lead)
        {
            text = (text ?? "").Trim();
            foreach (KeyValuePair<string, LeadName> suffix in Suffixes)
            {
                string bare = suffix.Key.Substring(0, suffix.Key.Length - 2);
                if (string.Equals(text, suffix.Key, StringComparison.OrdinalIgnoreCase) || string.Equals(text, bare, StringComparison.OrdinalIgnoreCase))
                {
                    lead = suffix.Value;
                    return true;
                }
            }
            lead = LeadName.I;
            return false;
        }
    }

    /// <summary>One column of a template: its header and where its value comes from.</summary>
    internal sealed class ExportColumn
    {
        public int TemplateIndex;          // column in the template
        public string Header;              // the whole name, "相对下降值Ⅰ导联" or "姓名"; the key for the settings
        public string Measure;             // the group row's text of a lead column, else the header
        public ExportGroup Group;
        public bool HasLead;
        public LeadName Lead;
        public Func<BspSource, object> Value;

        public override string ToString()
        {
            return Header;
        }
    }

    /// <summary>
    /// A set of columns chosen together: a measure over the twelve leads (相对下降值, 平均电压, …),
    /// or a run of the template's single columns (基本信息, …).
    /// </summary>
    internal sealed class ExportGroup
    {
        public string Name;
        public bool IsLeadGroup;
        public bool NeedsEngine;           // stress values only the analyzer's engine computes
        public readonly List<ExportColumn> Columns = new List<ExportColumn>();
    }

    /// <summary>
    /// The columns of the export, read from the header of HyperQBatch's own templates
    /// (Export\Templates\export_stress.xlsx / export_rest.xlsx, embedded; the 南华大学附属二医院
    /// layout of 2026-11-09). The template decides which columns there are, their order and
    /// their header text; ExportCatalog only supplies each header's value.
    /// Two header layouts are read:
    /// - two rows: row 1 holds a single column's name, or a group's name merged over its
    ///   columns, and row 2 the lead of each group column (Ⅰ导联 … V6导联); data from row 3;
    /// - one row: "相对下降Ⅰ导联" style headers (the launcher's old templates); data from row 2.
    /// Templates\export_stress.xlsx / export_rest.xlsx beside the exe override the embedded
    /// copies. A header the catalog does not know is not offered (logged, and listed by the
    /// export window).
    /// </summary>
    internal sealed class ExportLayout
    {
        public TestKind Kind;
        public string TemplateSource;
        public byte[] TemplateBytes;
        public int HeaderRows = 1;         // rows above the data
        public readonly List<ExportGroup> Groups = new List<ExportGroup>();
        public readonly List<string> UnknownHeaders = new List<string>();

        public IEnumerable<ExportColumn> Columns => Groups.SelectMany(g => g.Columns).OrderBy(c => c.TemplateIndex);

        public static string TemplateName(TestKind kind)
        {
            return kind == TestKind.Stress ? "export_stress.xlsx" : "export_rest.xlsx";
        }

        public static ExportLayout Load(TestKind kind)
        {
            ExportLayout layout = new ExportLayout { Kind = kind };
            string name = TemplateName(kind);
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", name);
            if (File.Exists(file))
            {
                layout.TemplateBytes = File.ReadAllBytes(file);
                layout.TemplateSource = file;
            }
            else
            {
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("HyperQBatch.Export." + name))
                using (MemoryStream copy = new MemoryStream())
                {
                    if (stream == null)
                    {
                        throw new FileNotFoundException("找不到导出模板 " + name);
                    }
                    stream.CopyTo(copy);
                    layout.TemplateBytes = copy.ToArray();
                    layout.TemplateSource = "内置模板 " + name;
                }
            }

            Dictionary<string, ExportGroup> leadGroups = new Dictionary<string, ExportGroup>();
            ExportGroup singles = null;
            int singleRuns = 0;
            foreach (HeaderCell cell in ReadHeader(layout))
            {
                string measure = cell.Top;
                LeadName lead = LeadName.I;
                bool hasLead;
                if (layout.HeaderRows == 2)
                {
                    hasLead = cell.Bottom.Length > 0 && ExportLeads.TryParseLabel(cell.Bottom, out lead);
                }
                else
                {
                    string split;
                    hasLead = ExportLeads.TrySplit(cell.Top, out split, out lead);
                    if (hasLead)
                    {
                        measure = split;
                    }
                }
                if (measure.Length == 0)
                {
                    continue;
                }
                Func<BspSource, LeadName, object> leadValue;
                if (hasLead && ExportCatalog.TryGetLeadValue(kind, measure, out leadValue))
                {
                    singles = null;
                    ExportGroup group;
                    if (!leadGroups.TryGetValue(measure, out group))
                    {
                        group = new ExportGroup
                        {
                            Name = measure, IsLeadGroup = true, NeedsEngine = ExportCatalog.NeedsEngine(kind, measure)
                        };
                        leadGroups.Add(measure, group);
                        layout.Groups.Add(group);
                    }
                    LeadName captured = lead;
                    group.Columns.Add(new ExportColumn
                    {
                        TemplateIndex = cell.Column, Header = measure + ExportLeads.Label(lead), Measure = measure,
                        Group = group, HasLead = true, Lead = lead,
                        Value = s => leadValue(s, captured)
                    });
                    continue;
                }
                string header = hasLead ? measure + ExportLeads.Label(lead) : measure;
                Func<BspSource, object> value;
                if (!hasLead && ExportCatalog.TryGetValue(kind, header, out value))
                {
                    if (singles == null)
                    {
                        singleRuns++;
                        singles = new ExportGroup { Name = singleRuns == 1 ? "基本信息" : "综合指标" + (singleRuns > 2 ? (singleRuns - 1).ToString() : "") };
                        layout.Groups.Add(singles);
                    }
                    singles.Columns.Add(new ExportColumn
                    {
                        TemplateIndex = cell.Column, Header = header, Measure = header, Group = singles, Value = value
                    });
                    continue;
                }
                layout.UnknownHeaders.Add(header);
            }
            if (layout.UnknownHeaders.Count > 0)
            {
                BatchLog.Warn("Export template " + layout.TemplateSource + ": no value for " + layout.UnknownHeaders.Count
                    + " header(s): " + string.Join(", ", layout.UnknownHeaders));
            }
            return layout;
        }

        private struct HeaderCell
        {
            public int Column;
            public string Top;             // row 1, or the text of the merged range over it
            public string Bottom;          // row 2 of a two-row header
        }

        private static List<HeaderCell> ReadHeader(ExportLayout layout)
        {
            List<HeaderCell> cells = new List<HeaderCell>();
            using (MemoryStream stream = new MemoryStream(layout.TemplateBytes))
            {
                IWorkbook workbook = new XSSFWorkbook(stream);
                ISheet sheet = workbook.GetSheetAt(0);
                IRow top = sheet.GetRow(0);
                IRow bottom = sheet.GetRow(1);
                if (top == null)
                {
                    return cells;
                }
                int count = Math.Max(top.LastCellNum, bottom?.LastCellNum ?? 0);
                // A second row that names leads makes a two-row header.
                layout.HeaderRows = bottom != null && Enumerable.Range(0, count).Any(i =>
                {
                    LeadName lead;
                    return ExportLeads.TryParseLabel(Text(bottom.GetCell(i)), out lead);
                }) ? 2 : 1;
                string[] topTexts = new string[count];
                for (int i = 0; i < count; i++)
                {
                    topTexts[i] = Text(top.GetCell(i));
                }
                for (int r = 0; r < sheet.NumMergedRegions; r++)
                {
                    CellRangeAddress range = sheet.GetMergedRegion(r);
                    if (range.FirstRow == 0)
                    {
                        string text = topTexts.Length > range.FirstColumn ? topTexts[range.FirstColumn] : "";
                        for (int c = range.FirstColumn; c <= range.LastColumn && c < count; c++)
                        {
                            topTexts[c] = text;
                        }
                    }
                }
                for (int i = 0; i < count; i++)
                {
                    cells.Add(new HeaderCell
                    {
                        Column = i,
                        Top = topTexts[i],
                        Bottom = layout.HeaderRows == 2 ? Text(bottom.GetCell(i)) : ""
                    });
                }
            }
            return cells;
        }

        private static string Text(ICell cell)
        {
            return cell == null ? "" : cell.ToString().Trim();
        }
    }
}
