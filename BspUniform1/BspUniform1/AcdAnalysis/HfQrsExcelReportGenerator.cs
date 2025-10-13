using System;
using System.IO;
using System.Linq;
using System.Text;
using GemBox.Spreadsheet;

namespace BspUniform1.AcdAnalysis
{
    // .NET Framework 4.8 compatible
    public sealed class HfQrsExcelReportGenerator
    {
        // Cell map from your template:
        // C4: 姓名, D4: 性别, E4: 年龄, G4: BMI
        // C5: 用药
        // C7:H8: 检查所见（= 基本检查数据，要求单行简写）
        // C9:H10: 诊断提示（= 检查结论）
        // C11:H13: 后续检查与管理建议
        // C14: 报告日期, E14: 报告医生, G14: 审核医生

        public sealed class ReportOptions
        {
            public string ReportDoctor { get; set; }          // 报告医生（E14）
            public string ReviewerDoctor { get; set; }        // 审核医生（G14）
            public DateTime? ReportDate { get; set; }         // 报告日期（C14），null=今天
            public string WorksheetName { get; set; }         // 指定Sheet名，null=第一个工作表
            public bool AutoAdjustRows { get; set; }          // 自适应行高
            public string DateNumberFormat { get; set; }      // 日期格式

            public ReportOptions()
            {
                ReportDoctor = string.Empty;
                ReviewerDoctor = string.Empty;
                ReportDate = null;
                WorksheetName = null;
                AutoAdjustRows = true;
                DateNumberFormat = "yyyy年m月d日";
            }
        }



        public void GenerateReport(
            RestPatientData restPatient,
            string fullTextConclusion,
            string templatePath,
            string outputPath,
            ReportOptions options)
        {
            if (restPatient == null) throw new ArgumentNullException("restPatient");
            if (string.IsNullOrWhiteSpace(fullTextConclusion)) throw new ArgumentNullException("fullTextConclusion");
            if (string.IsNullOrWhiteSpace(templatePath) || !File.Exists(templatePath))
                throw new FileNotFoundException("Template not found", templatePath);
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentNullException("outputPath");
            if (options == null) options = new ReportOptions();

            // Ensure output directory exists
            var fullOut = Path.GetFullPath(outputPath);
            var outDir = Path.GetDirectoryName(fullOut);
            if (!string.IsNullOrEmpty(outDir))
                Directory.CreateDirectory(outDir);

            // Copy template to output (overwrite)

            //File.Copy(templatePath, fullOut, true);

            // Parse the three sections from BuildFullTextConclusion output
            var sections = ReportSections.Parse(fullTextConclusion);
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
            // Condense “基本检查数据” to a single line
            var basicExamSingleLine = CondenseToSingleLine(sections.BasicExam);

            var workbook = ExcelFile.Load(templatePath);
            var ws = workbook.Worksheets[0]; // Or use named sheet if you like

            // Header fields
            ws.Cells["B4"].Value = restPatient.Name ?? string.Empty;
            ws.Cells["D4"].Value = restPatient.Gender ?? string.Empty;
            ws.Cells["F4"].Value = restPatient.Age; // numeric cell
            ws.Cells["H4"].Value = restPatient.BMI; // numeric cell

            // Medication
            // Sections
            ws.Cells["A8"].Value = basicExamSingleLine;
            ws.Cells["A10"].Value = (sections.Result ?? string.Empty).Trim();
            ws.Cells["A12"].Value = (sections.Recommendations ?? string.Empty).Trim();

            // Footer
            var dateToWrite = options.ReportDate.HasValue ? options.ReportDate.Value : DateTime.Today;
            ws.Cells["C14"].Value = dateToWrite.ToString("yyyy-MM-dd");

            ws.Cells["F14"].Value = options.ReportDoctor ?? string.Empty;
            ws.Cells["H14"].Value = options.ReviewerDoctor ?? string.Empty;

            workbook.Save(outputPath);
        }

        private static string CondenseToSingleLine(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            // Normalize line breaks
            string s = text.Replace("\r\n", "\n").Replace('\r', '\n').Trim();

            // Find "数据解释" header
            int hdr = s.IndexOf("数据解释", StringComparison.Ordinal);
            if (hdr < 0)
            {
                // No header; fallback to single-line condense
                var lines = s
                    .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x.Length > 0)
                    .Select(x => x.TrimStart('•', ' ', '\t'));
                var joined = string.Join("；", lines);
                while (joined.Contains("  ")) joined = joined.Replace("  ", " ");
                return joined.Replace("\n", " ").Replace("\t", " ");
            }

            // Split to: metrics (before header) and explanation (header + after)
            string metricsPart = s.Substring(0, hdr);
            string explainPart = s.Substring(hdr);

            // Locate the colon after "数据解释"
            int colon = explainPart.IndexOf('：');
            if (colon < 0) colon = explainPart.IndexOf(':');
            int headerEnd = (colon >= 0) ? colon + 1 : "数据解释".Length;

            string afterHeader = explainPart.Substring(headerEnd);

            // 1) Build metrics line by splitting on Chinese/ASCII semicolons and line breaks
            var metrics = new System.Collections.Generic.List<string>();
            string metricsUnified = metricsPart.Replace("\n", "；");
            string[] metricItems = metricsUnified.Split(new[] { '；', ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < metricItems.Length; i++)
            {
                string p = metricItems[i].Trim();
                if (p.Length == 0) continue;
                p = p.TrimStart('•', '·', '—', '-', ' ', '\t'); // remove bullet-like markers on metrics
                p = p.TrimEnd('；', ';', ' ');
                if (p.Length > 0) metrics.Add(p);
            }
            string metricsJoined = string.Join("；", metrics);

            // 2) Parse bullets after "数据解释"
            // Remove immediate trailing semicolons/spaces after the header
            string rem = afterHeader.TrimStart('；', ';', ' ', '\t');

            var bullets = new System.Collections.Generic.List<string>();

            // Scan for "- " bullet starts; keep inner '；' inside a bullet intact.
            int pos = 0;
            while (pos < rem.Length)
            {
                // Find next "- " occurrence
                int start = -1;
                for (int i = pos; i < rem.Length - 1; i++)
                {
                    if (rem[i] == '-' && (rem[i + 1] == ' ' || rem[i + 1] == '\t'))
                    {
                        start = i;
                        break;
                    }
                }
                if (start < 0) break;

                // Find following "- " to delimit current bullet
                int next = -1;
                for (int i = start + 2; i < rem.Length - 1; i++)
                {
                    if (rem[i] == '-' && (rem[i + 1] == ' ' || rem[i + 1] == '\t'))
                    {
                        next = i;
                        break;
                    }
                }

                string item = (next < 0) ? rem.Substring(start) : rem.Substring(start, next - start);
                item = item.Trim();

                // Normalize bullet prefix and remove trailing semicolons
                if (!item.StartsWith("-"))
                {
                    if (item.Length > 0 && (item[0] == '•' || item[0] == '·' || item[0] == '—'))
                        item = "- " + item.Substring(1).TrimStart();
                    else
                        item = "- " + item.TrimStart('；', ';', ' ', '\t');
                }
                else if (item.Length >= 2 && item[1] != ' ')
                {
                    item = "- " + item.Substring(1).TrimStart();
                }

                item = item.TrimEnd('；', ';', ' ');
                if (item.Length > 0) bullets.Add(item);

                if (next < 0) break;
                pos = next;
            }

            // 3) Assemble: metrics (single line) + newline + "数据解释：" + newline + each bullet on its own line
            var sb = new System.Text.StringBuilder();
            if (metricsJoined.Length > 0)
                sb.Append(metricsJoined);

            if (sb.Length > 0) sb.Append("\n");
            sb.Append("数据解释：");

            if (bullets.Count > 0)
            {
                sb.Append("\n");
                sb.Append(string.Join("\n", bullets));
            }

            return sb.ToString();
        }

        private sealed class ReportSections
        {
            public string BasicExam { get; private set; }
            public string Result { get; private set; }
            public string Recommendations { get; private set; }

            public static ReportSections Parse(string full)
            {
                var rs = new ReportSections();
                rs.BasicExam = string.Empty;
                rs.Result = string.Empty;
                rs.Recommendations = string.Empty;

                if (string.IsNullOrWhiteSpace(full)) return rs;

                var s = full.Replace("\r\n", "\n").Replace('\r', '\n');

                // Headings used by your BuildFullTextConclusion:
                const string H1 = "基本检查数据";
                const string H2 = "检查结论";
                const string H3 = "后续检查与管理建议";

                rs.BasicExam = Extract(s, H1, H2);
                rs.Result = Extract(s, H2, H3);
                rs.Recommendations = Extract(s, H3, null);

                return rs;
            }

            private static string Extract(string src, string startKey, string endKeyOrNull)
            {
                int start = src.IndexOf(startKey, StringComparison.Ordinal);
                if (start < 0) return string.Empty;
                start += startKey.Length;

                int end = -1;
                if (!string.IsNullOrEmpty(endKeyOrNull))
                    end = src.IndexOf(endKeyOrNull, start, StringComparison.Ordinal);

                string slice = end < 0 ? src.Substring(start) : src.Substring(start, end - start);
                return slice.Trim();
            }
        }
    }
}