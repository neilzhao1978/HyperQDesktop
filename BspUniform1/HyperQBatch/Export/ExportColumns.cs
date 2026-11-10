using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BspUniform1.bspFileFormat;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace HyperQBatch.Export
{
    /// <summary>The twelve leads as the templates name them: 相对下降Ⅰ导联 … 相对下降V6导联.</summary>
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
    }

    /// <summary>One column of a template: its header and where its value comes from.</summary>
    internal sealed class ExportColumn
    {
        public int TemplateIndex;          // column in the template's header row
        public string Header;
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
    /// A set of columns chosen together: a measure over the twelve leads (相对下降, 平均电压, …),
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
    /// The columns of the export, read from the header row of the launcher's template
    /// (template.xlsx for stress, template_rest.xlsx for rest): the template decides which
    /// columns there are, their order and their header text; ExportCatalog only supplies each
    /// header's value. Templates\&lt;name&gt;.xlsx beside the exe overrides the embedded copy, as in
    /// the launcher. A header the catalog does not know is not offered (logged, and listed by
    /// the export window).
    /// </summary>
    internal sealed class ExportLayout
    {
        public TestKind Kind;
        public string TemplateSource;
        public byte[] TemplateBytes;
        public readonly List<ExportGroup> Groups = new List<ExportGroup>();
        public readonly List<string> UnknownHeaders = new List<string>();

        public IEnumerable<ExportColumn> Columns => Groups.SelectMany(g => g.Columns).OrderBy(c => c.TemplateIndex);

        public static string TemplateName(TestKind kind)
        {
            return kind == TestKind.Stress ? "template.xlsx" : "template_rest.xlsx";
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

            List<string> headers = ReadHeaders(layout.TemplateBytes);
            Dictionary<string, ExportGroup> leadGroups = new Dictionary<string, ExportGroup>();
            ExportGroup singles = null;
            int singleRuns = 0;
            for (int i = 0; i < headers.Count; i++)
            {
                string header = headers[i];
                if (header.Length == 0)
                {
                    continue;
                }
                string measure;
                LeadName lead;
                Func<BspSource, LeadName, object> leadValue;
                if (ExportLeads.TrySplit(header, out measure, out lead) && ExportCatalog.TryGetLeadValue(kind, measure, out leadValue))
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
                        TemplateIndex = i, Header = header, Group = group, HasLead = true, Lead = lead,
                        Value = s => leadValue(s, captured)
                    });
                    continue;
                }
                Func<BspSource, object> value;
                if (ExportCatalog.TryGetValue(kind, header, out value))
                {
                    if (singles == null)
                    {
                        singleRuns++;
                        singles = new ExportGroup { Name = singleRuns == 1 ? "基本信息" : "综合指标" + (singleRuns > 2 ? (singleRuns - 1).ToString() : "") };
                        layout.Groups.Add(singles);
                    }
                    singles.Columns.Add(new ExportColumn { TemplateIndex = i, Header = header, Group = singles, Value = value });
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

        private static List<string> ReadHeaders(byte[] template)
        {
            List<string> headers = new List<string>();
            using (MemoryStream stream = new MemoryStream(template))
            {
                IWorkbook workbook = new XSSFWorkbook(stream);
                IRow row = workbook.GetSheetAt(0).GetRow(0);
                if (row == null)
                {
                    return headers;
                }
                for (int i = 0; i < row.LastCellNum; i++)
                {
                    ICell cell = row.GetCell(i);
                    headers.Add(cell == null ? "" : cell.ToString().Trim());
                }
            }
            return headers;
        }
    }
}
