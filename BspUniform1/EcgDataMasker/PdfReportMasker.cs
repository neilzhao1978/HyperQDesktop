using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace EcgDataMasker
{
    /// <summary>
    /// Masks a PDF report (the SE-1515 rest and stress reports) by taking the values out of the
    /// page text itself; nothing is painted over them, so they cannot be copied or extracted
    /// afterwards. A replacement (a masked ID, a shifted date) is written when the report's
    /// embedded font has its characters; otherwise the value is removed. The values come
    /// from the XML files of the same run, and from the report's own header line ("ID:..." with
    /// the name, sex and age beside it) for a report whose XML is not in the run.
    /// </summary>
    internal static class PdfReportMasker
    {
        private static readonly Regex IdLabel = new Regex(@"ID\s*[:：]\s*([0-9A-Za-z-]{4,})", RegexOptions.Compiled);
        private static readonly Regex AgeText = new Regex(@"(?<![0-9])[0-9]{1,3}\s*岁", RegexOptions.Compiled);
        private static readonly Regex AgeLabel = new Regex(@"年龄\s*[:：]\s*([0-9]{1,3})", RegexOptions.Compiled);
        private static readonly Regex SexLabel = new Regex(@"性别\s*[:：]\s*([男女])", RegexOptions.Compiled);
        private static readonly Regex SexWord = new Regex(@"(?<=^|\s)[男女](?=\s|$)", RegexOptions.Compiled);
        internal static readonly Regex ProtocolSex = new Regex(@"[男女](?=\s*[(（][0-9]+\s*-\s*[0-9]+[)）])", RegexOptions.Compiled);
        private static readonly Regex HeightLabel = new Regex(@"身高\s*(?:\(cm\))?\s*[:：]\s*([0-9]+(?:\.[0-9]+)?\s*(?:cm)?)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex WeightLabel = new Regex(@"体重\s*(?:\(kg\))?\s*[:：]\s*([0-9]+(?:\.[0-9]+)?\s*(?:kg)?)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex BirthLabel = new Regex(@"出生日期\s*[:：]\s*(\S+)", RegexOptions.Compiled);
        private static readonly Regex DateText = new Regex(@"(?<![0-9])((?:19|20)[0-9]{2})([-/.年])([0-9]{1,2})([-/.月])([0-9]{1,2})(日?)(?![0-9])", RegexOptions.Compiled);
        private static readonly Regex CompactDate = new Regex(@"(?<![0-9])((?:19|20)[0-9]{2}[01][0-9][0-3][0-9])(?![0-9])", RegexOptions.Compiled);

        public static bool IsPdf(string path)
        {
            try
            {
                using (FileStream stream = File.OpenRead(path))
                {
                    byte[] head = new byte[5];
                    return stream.Read(head, 0, 5) == 5 && head[0] == '%' && head[1] == 'P' && head[2] == 'D' && head[3] == 'F';
                }
            }
            catch (IOException)
            {
                return false;
            }
        }

        public sealed class Result
        {
            public int Replaced;
            public int Removed;
            public PatientIdentity Patient;
            /// <summary>A replacement could not be written: no installed font has its characters.</summary>
            public bool FontMissing;
        }

        public static Result Mask(string source, string target, MaskSession session)
        {
            Result result = new Result();
            PdfDocument document = PdfReader.Open(source, PdfDocumentOpenMode.Modify);
            List<PdfPage> pages = document.Pages.Cast<PdfPage>().ToList();
            List<Page> read = pages.Select((PdfPage p) => new Page(p)).ToList();

            // The patients this report may belong to: those of the XML files, plus what its
            // own header says when its ID is not among them.
            List<PatientIdentity> patients = session.Patients.ToList();
            PatientIdentity own = FromHeader(read.SelectMany((Page p) => p.AllRuns()).ToList(), patients);
            if (own != null)
            {
                session.AddPatient(own);
                patients = session.Patients.ToList();
            }
            result.Patient = own ?? patients.FirstOrDefault((PatientIdentity p) => read.Any((Page page) => page.AllRuns().Any((PdfTextRun r) => p.PatientId.Length > 0 && r.Text.Contains(p.PatientId))));

            foreach (Page page in read)
            {
                foreach (PdfTextRun run in page.AllRuns())
                {
                    MaskRun(run, patients, session, result, page);
                }
                page.Save();
                page.DrawReplacements(result);
            }
            ClearMetadata(document);
            document.Options.CompressContentStreams = true;
            document.Save(target);
            return result;
        }

        /// <summary>The original values still readable in a masked report (for the final check).</summary>
        public static List<string> Leftovers(string path, IEnumerable<string> originals)
        {
            PdfDocument document = PdfReader.Open(path, PdfDocumentOpenMode.Import);
            string all = string.Join("\n", document.Pages.Cast<PdfPage>().SelectMany((PdfPage p) => new Page(p).AllRuns()).Select((PdfTextRun r) => r.Text));
            return originals.Where((string o) => !string.IsNullOrEmpty(o) && all.Contains(o)).Distinct().ToList();
        }

        private static void MaskRun(PdfTextRun run, List<PatientIdentity> patients, MaskSession session, Result result, Page page)
        {
            MaskOptions options = session.Options;
            foreach (PatientIdentity p in patients)
            {
                if (options.Has(MaskField.Name) && p.Name.Length >= 2)
                {
                    ReplaceAll(run, p.Name, session.MaskedName(p.Name), result, page);
                }
                if (options.Has(MaskField.PatientId) && p.PatientId.Length >= 4)
                {
                    ReplaceNumber(run, p.PatientId, session.MaskedNumber(p.PatientId), result);
                }
                if (options.Has(MaskField.ExamId))
                {
                    foreach (string examId in p.ExamIds.Where((string e) => e.Length >= 4))
                    {
                        ReplaceNumber(run, examId, session.MaskedNumber(examId), result);
                    }
                }
                if (options.Has(MaskField.Hospital))
                {
                    foreach (string hospital in p.Hospitals.Where((string h) => h.Length >= 2)) ReplaceAll(run, hospital, "", result);
                }
                if (options.Has(MaskField.Doctor))
                {
                    foreach (string doctor in p.Doctors.Where((string d) => d.Length >= 2)) ReplaceAll(run, doctor, "", result);
                }
                if (options.Has(MaskField.Device))
                {
                    foreach (string device in p.Devices.Where((string d) => d.Length >= 4)) ReplaceAll(run, device, "", result);
                }
                if (options.Has(MaskField.BirthDate) && p.BirthDate.Length >= 8)
                {
                    DateTime birth;
                    if (DateTime.TryParseExact(p.BirthDate.Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out birth))
                    {
                        foreach (string form in new[] { "yyyy-MM-dd", "yyyy/MM/dd", "yyyy.MM.dd", "yyyyMMdd", "yyyy年M月d日", "yyyy-M-d" })
                        {
                            ReplaceAll(run, birth.ToString(form, CultureInfo.InvariantCulture), "", result);
                        }
                    }
                }
            }
            if (options.Has(MaskField.BirthDate)) ReplaceGroup(run, BirthLabel, result);
            if (options.Has(MaskField.Age))
            {
                ReplacePattern(run, AgeText, (Match m) => "", result);
                ReplaceGroup(run, AgeLabel, result);
            }
            if (options.Has(MaskField.Sex))
            {
                // "男" as a word of its own: a run of its own, or between spaces in a header
                // line such as "姓名    男    63岁    ID:...".
                ReplacePattern(run, SexWord, (Match m) => "", result);
                ReplaceGroup(run, SexLabel, result);
                // The exercise protocol is chosen by sex: "男(50-100)".
                ReplacePattern(run, ProtocolSex, (Match m) => "", result);
            }
            if (options.Has(MaskField.HeightWeight))
            {
                ReplaceGroup(run, HeightLabel, result);
                ReplaceGroup(run, WeightLabel, result);
                foreach (PatientIdentity p in patients)
                {
                    string trimmed = run.Text.Trim();
                    if ((p.Height.Length > 0 && Regex.IsMatch(trimmed, "^" + Regex.Escape(p.Height) + @"\s*cm$", RegexOptions.IgnoreCase)) ||
                        (p.Weight.Length > 0 && Regex.IsMatch(trimmed, "^" + Regex.Escape(p.Weight) + @"\s*kg$", RegexOptions.IgnoreCase)))
                    {
                        Count(run.Replace(run.Text.IndexOf(trimmed, StringComparison.Ordinal), trimmed.Length, ""), result);
                    }
                }
            }
            if (options.Has(MaskField.ExamDate))
            {
                ReplacePattern(run, DateText, (Match m) => ShiftDate(m, session), result);
                ReplacePattern(run, CompactDate, (Match m) => EcgXmlMasker.ShiftDate(m.Value, session), result);
            }
        }

        // The report's own header: "ID:<id>" and, on the same line left of it, the name (the
        // first text), the sex ("男"/"女") and the age ("63岁"). Used when no XML of the run
        // has this ID, so a report on its own is still masked.
        private static PatientIdentity FromHeader(List<PdfTextRun> runs, List<PatientIdentity> known)
        {
            foreach (PdfTextRun idRun in runs)
            {
                Match id = IdLabel.Match(idRun.Text);
                if (!id.Success)
                {
                    continue;
                }
                string patientId = id.Groups[1].Value;
                if (known.Any((PatientIdentity p) => p.PatientId == patientId))
                {
                    return null;
                }
                PatientIdentity identity = new PatientIdentity { PatientId = patientId };
                List<PdfTextRun> row = runs.Where((PdfTextRun r) => Math.Abs(r.Y - idRun.Y) < 1.0 && r.X < idRun.X && r.Text.Trim().Length > 0)
                    .OrderBy((PdfTextRun r) => r.X).ToList();
                PdfTextRun first = row.FirstOrDefault();
                if (first != null && !first.Text.Contains(":") && !first.Text.Contains("：") && !Regex.IsMatch(first.Text, "[0-9]"))
                {
                    identity.Name = first.Text.Trim();
                }
                return identity;
            }
            return null;
        }

        // With a page, a replacement that the report's font cannot show, or that would run into
        // the next text, is removed from the run and drawn in its place afterwards
        // (Page.DrawReplacements), set smaller when needed.
        private static void ReplaceAll(PdfTextRun run, string value, string replacement, Result result, Page page = null)
        {
            if (replacement.Contains(value)) return;
            int at;
            int guard = 0;
            while ((at = run.Text.IndexOf(value, StringComparison.Ordinal)) >= 0 && guard++ < 50)
            {
                if (page != null && replacement.Length > 0 && !run.Fits(at, value.Length, replacement))
                {
                    double x = run.OffsetX(at);
                    run.Replace(at, value.Length, "");
                    // Counted as removed until DrawReplacements writes it.
                    Count(false, result);
                    page.AddReplacement(run, x, at, replacement);
                }
                else
                {
                    Count(run.Replace(at, value.Length, replacement), result);
                }
            }
        }

        private static void ReplaceNumber(PdfTextRun run, string number, string replacement, Result result)
        {
            ReplacePattern(run, new Regex("(?<![0-9])" + Regex.Escape(number) + "(?![0-9])"), (Match m) => replacement, result);
        }

        // Replaces each match; works from the last one back, as a replacement changes the text.
        private static void ReplacePattern(PdfTextRun run, Regex pattern, Func<Match, string> replacement, Result result)
        {
            List<Match> matches = pattern.Matches(run.Text).Cast<Match>().OrderByDescending((Match m) => m.Index).ToList();
            foreach (Match m in matches)
            {
                string value = replacement(m);
                if (value != m.Value)
                {
                    Count(run.Replace(m.Index, m.Length, value), result);
                }
            }
        }

        // Removes the value (group 1) after a label, keeping the label.
        private static void ReplaceGroup(PdfTextRun run, Regex pattern, Result result)
        {
            Match m = pattern.Match(run.Text);
            if (m.Success && m.Groups[1].Length > 0)
            {
                Count(run.Replace(m.Groups[1].Index, m.Groups[1].Length, ""), result);
            }
        }

        private static string ShiftDate(Match m, MaskSession session)
        {
            int year = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            int month = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
            int day = int.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture);
            if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                return m.Value;
            }
            DateTime shifted = session.Shift(new DateTime(year, month, day));
            bool padded = m.Groups[3].Value.Length == 2 || m.Groups[5].Value.Length == 2;
            string mm = padded ? shifted.Month.ToString("00", CultureInfo.InvariantCulture) : shifted.Month.ToString(CultureInfo.InvariantCulture);
            string dd = padded ? shifted.Day.ToString("00", CultureInfo.InvariantCulture) : shifted.Day.ToString(CultureInfo.InvariantCulture);
            return shifted.Year.ToString(CultureInfo.InvariantCulture) + m.Groups[2].Value + mm + m.Groups[4].Value + dd + m.Groups[6].Value;
        }

        private static void Count(bool shown, Result result)
        {
            if (shown) result.Replaced++;
            else result.Removed++;
        }

        private static void ClearMetadata(PdfDocument document)
        {
            document.Info.Title = "";
            document.Info.Author = "";
            document.Info.Subject = "";
            document.Info.Keywords = "";
            document.Info.Creator = "";
            document.Internals.Catalog.Elements.Remove("/Metadata");
        }

        /// <summary>A page's content and the form XObjects it draws, read as text runs.</summary>
        private sealed class Page
        {
            private readonly PdfPage _page;
            private readonly PdfContentText _content;
            private readonly List<KeyValuePair<PdfDictionary, PdfContentText>> _forms = new List<KeyValuePair<PdfDictionary, PdfContentText>>();

            public Page(PdfPage page)
            {
                _page = page;
                List<byte> bytes = new List<byte>();
                foreach (PdfItem item in page.Contents.Elements)
                {
                    PdfDictionary stream = (item as PdfReference)?.Value as PdfDictionary ?? item as PdfDictionary;
                    if (stream?.Stream == null) continue;
                    bytes.AddRange(stream.Stream.UnfilteredValue);
                    bytes.Add((byte)'\n');
                }
                _content = new PdfContentText(bytes.ToArray(), page.Elements.GetDictionary("/Resources"));
                ReadForms(_content, page.Elements.GetDictionary("/Resources"), new HashSet<PdfDictionary>());
            }

            public IEnumerable<PdfTextRun> AllRuns()
            {
                return _content.Runs.Concat(_forms.SelectMany(kv => kv.Value.Runs));
            }

            private sealed class Replacement
            {
                public double X;
                public double Y;
                public double Size;
                public double Room;
                public string Text;
                public string ReportFont;
            }

            private readonly List<Replacement> _replacements = new List<Replacement>();

            /// <summary>
            /// Remembers a replacement the run's font cannot show, at x (where the removed value
            /// started) on the run's baseline. Only for the page's own text: a form XObject may
            /// be drawn with a transformation, so its positions are not page positions.
            /// </summary>
            public void AddReplacement(PdfTextRun run, double x, int at, string text)
            {
                if (!_content.Runs.Contains(run) || run.FontSize <= 0)
                {
                    return;
                }
                // Room up to the next visible character of the same run.
                double room = double.MaxValue;
                for (int i = at; i < run.Text.Length; i++)
                {
                    if (!char.IsWhiteSpace(run.Text[i]))
                    {
                        room = run.OffsetX(i) - x;
                        break;
                    }
                }
                _replacements.Add(new Replacement { X = x, Y = run.Y, Size = run.FontSize, Room = room, Text = text, ReportFont = run.Font.BaseName });
            }

            /// <summary>
            /// Writes the remembered replacements on top of the page's text, with an installed
            /// font that has their characters (embedded as a subset, so the PDF shows them on
            /// any computer). A replacement wider than the room before the next text is set
            /// smaller, down to 60 %. Without such a font the value stays removed.
            /// </summary>
            public void DrawReplacements(Result result)
            {
                if (_replacements.Count == 0)
                {
                    return;
                }
                double height = _page.Height.Point;
                List<PdfTextRun> runs = _content.Runs.Where((PdfTextRun r) => r.Text.Trim().Length > 0).ToList();
                using (XGraphics graphics = XGraphics.FromPdfPage(_page, XGraphicsPdfPageOptions.Append))
                {
                    foreach (Replacement r in _replacements)
                    {
                        string family = FontFinder.Find(r.Text, r.ReportFont);
                        if (family == null)
                        {
                            result.FontMissing = true;
                            continue;
                        }
                        // Room up to the next text on the same line, in another run.
                        double room = runs.Where((PdfTextRun t) => Math.Abs(t.Y - r.Y) < 1.0 && t.X > r.X + 0.5)
                            .Select((PdfTextRun t) => t.X - r.X).DefaultIfEmpty(double.MaxValue).Min();
                        room = Math.Min(room, r.Room) - r.Size * 0.3;
                        XPdfFontOptions options = new XPdfFontOptions(PdfFontEncoding.Unicode);
                        XFont font = new XFont(family, r.Size, XFontStyle.Regular, options);
                        double width = graphics.MeasureString(r.Text, font).Width;
                        if (width > room && room > 0)
                        {
                            font = new XFont(family, Math.Max(r.Size * 0.6, r.Size * room / width), XFontStyle.Regular, options);
                        }
                        graphics.DrawString(r.Text, font, XBrushes.Black, new XPoint(r.X, height - r.Y), XStringFormats.BaseLineLeft);
                        result.Removed--;
                        result.Replaced++;
                    }
                }
            }

            public void Save()
            {
                if (_content.Changed)
                {
                    // One new stream holds the page's whole content.
                    PdfArray contents = _page.Contents;
                    PdfDictionary first = (contents.Elements[0] as PdfReference)?.Value as PdfDictionary ?? contents.Elements[0] as PdfDictionary;
                    SetStream(first, _content.Write());
                    while (contents.Elements.Count > 1)
                    {
                        contents.Elements.RemoveAt(1);
                    }
                }
                foreach (KeyValuePair<PdfDictionary, PdfContentText> form in _forms.Where(kv => kv.Value.Changed))
                {
                    SetStream(form.Key, form.Value.Write());
                }
            }

            private void ReadForms(PdfContentText content, PdfDictionary resources, HashSet<PdfDictionary> seen)
            {
                PdfDictionary xobjects = resources?.Elements.GetDictionary("/XObject");
                if (xobjects == null) return;
                foreach (string name in content.FormNames.Distinct())
                {
                    PdfDictionary form = xobjects.Elements.GetDictionary(name);
                    if (form?.Stream == null || form.Elements.GetName("/Subtype") != "/Form" || !seen.Add(form)) continue;
                    PdfDictionary formResources = form.Elements.GetDictionary("/Resources") ?? resources;
                    PdfContentText text = new PdfContentText(form.Stream.UnfilteredValue, formResources);
                    _forms.Add(new KeyValuePair<PdfDictionary, PdfContentText>(form, text));
                    ReadForms(text, formResources, seen);
                }
            }

            // Stored unfiltered; PdfSharp compresses the page content when it saves
            // (CompressContentStreams), also after XGraphics appended to it.
            private static void SetStream(PdfDictionary dictionary, byte[] data)
            {
                dictionary.Elements.Remove("/Filter");
                dictionary.Elements.Remove("/DecodeParms");
                dictionary.Stream.Value = data;
            }
        }
    }
}
