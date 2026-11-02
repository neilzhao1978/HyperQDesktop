using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace EcgDataMasker
{
    /// <summary>
    /// How a font's character codes map to text and back: its ToUnicode CMap. Type0 fonts with
    /// Identity-H (what the SE-1515 report writer, litePDF, uses) have 2-byte codes; simple
    /// fonts 1-byte codes, read as Latin-1 when they carry no CMap.
    /// </summary>
    internal sealed class PdfFontCodes
    {
        public bool TwoByte;
        /// <summary>The font's name without the subset tag ("BAAAAA+MicrosoftYaHei" → "MicrosoftYaHei").</summary>
        public string BaseName = "";
        private readonly Dictionary<int, string> _toText = new Dictionary<int, string>();
        private readonly Dictionary<string, int> _fromText = new Dictionary<string, int>();
        private readonly Dictionary<int, double> _widths = new Dictionary<int, double>();
        private double _defaultWidth = 1000;
        private bool _hasMap;

        private static readonly Regex HexToken = new Regex("<([0-9A-Fa-f]*)>", RegexOptions.Compiled);

        public static PdfFontCodes From(PdfDictionary font)
        {
            PdfFontCodes codes = new PdfFontCodes();
            codes.TwoByte = font != null && font.Elements.GetName("/Subtype") == "/Type0";
            string baseFont = (font?.Elements.GetName("/BaseFont") ?? "").TrimStart('/');
            int plus = baseFont.IndexOf('+');
            codes.BaseName = plus == 6 ? baseFont.Substring(plus + 1) : baseFont;
            PdfDictionary toUnicode = font?.Elements.GetDictionary("/ToUnicode");
            if (toUnicode?.Stream != null)
            {
                codes.ReadCMap(Encoding.GetEncoding(28591).GetString(toUnicode.Stream.UnfilteredValue));
            }
            if (font != null)
            {
                codes.ReadWidths(font);
            }
            return codes;
        }

        /// <summary>A glyph's advance in thousandths of the font size.</summary>
        public double Width(int code)
        {
            double width;
            return _widths.TryGetValue(code, out width) ? width : _defaultWidth;
        }

        // Type0: the descendant font's /W ("c [w1 w2 ...]" or "first last w") and /DW;
        // simple fonts: /FirstChar and /Widths.
        private void ReadWidths(PdfDictionary font)
        {
            if (TwoByte)
            {
                PdfDictionary cid = font.Elements.GetArray("/DescendantFonts")?.Elements.GetDictionary(0);
                if (cid == null) return;
                if (cid.Elements.ContainsKey("/DW")) _defaultWidth = cid.Elements.GetReal("/DW");
                PdfArray w = cid.Elements.GetArray("/W");
                if (w == null) return;
                List<PdfItem> items = w.Elements.Select((PdfItem i) => i is PdfReference r ? r.Value : i).ToList();
                for (int i = 0; i < items.Count;)
                {
                    int first = (int)Number(items[i]);
                    if (i + 1 < items.Count && items[i + 1] is PdfArray list)
                    {
                        for (int k = 0; k < list.Elements.Count; k++) _widths[first + k] = Number(list.Elements[k]);
                        i += 2;
                    }
                    else if (i + 2 < items.Count)
                    {
                        int last = (int)Number(items[i + 1]);
                        double width = Number(items[i + 2]);
                        for (int c = first; c <= last && c - first < 65536; c++) _widths[c] = width;
                        i += 3;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                PdfArray widths = font.Elements.GetArray("/Widths");
                if (widths == null) return;
                int firstChar = font.Elements.GetInteger("/FirstChar");
                for (int k = 0; k < widths.Elements.Count; k++) _widths[firstChar + k] = Number(widths.Elements[k]);
                PdfDictionary descriptor = font.Elements.GetDictionary("/FontDescriptor");
                _defaultWidth = descriptor != null && descriptor.Elements.ContainsKey("/MissingWidth") ? descriptor.Elements.GetReal("/MissingWidth") : 0;
            }
        }

        private static double Number(PdfItem item)
        {
            if (item is PdfReference reference) item = reference.Value;
            if (item is PdfInteger integer) return integer.Value;
            if (item is PdfReal real) return real.Value;
            if (item is PdfIntegerObject integerObject) return integerObject.Value;
            if (item is PdfRealObject realObject) return realObject.Value;
            double value;
            return double.TryParse(item?.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        public string Text(int code)
        {
            string text;
            if (_toText.TryGetValue(code, out text))
            {
                return text;
            }
            if (!_hasMap && !TwoByte)
            {
                return ((char)code).ToString();
            }
            return "�";
        }

        /// <summary>The codes for a text, or null when the font cannot show one of its characters.</summary>
        public List<int> Encode(string text)
        {
            List<int> result = new List<int>();
            foreach (string ch in Characters(text))
            {
                int code;
                if (_fromText.TryGetValue(ch, out code))
                {
                    result.Add(code);
                }
                else if (!_hasMap && !TwoByte && ch.Length == 1 && ch[0] < 256)
                {
                    result.Add(ch[0]);
                }
                else
                {
                    return null;
                }
            }
            return result;
        }

        private void ReadCMap(string cmap)
        {
            foreach (Match block in Regex.Matches(cmap, @"beginbfchar(.*?)endbfchar", RegexOptions.Singleline))
            {
                MatchCollection hex = HexToken.Matches(block.Groups[1].Value);
                for (int i = 0; i + 1 < hex.Count; i += 2)
                {
                    Add(Hex(hex[i].Groups[1].Value), Utf16(hex[i + 1].Groups[1].Value));
                }
            }
            foreach (Match block in Regex.Matches(cmap, @"beginbfrange(.*?)endbfrange", RegexOptions.Singleline))
            {
                foreach (Match entry in Regex.Matches(block.Groups[1].Value, @"<([0-9A-Fa-f]+)>\s*<([0-9A-Fa-f]+)>\s*(<[0-9A-Fa-f]*>|\[[^\]]*\])"))
                {
                    int low = Hex(entry.Groups[1].Value);
                    int high = Hex(entry.Groups[2].Value);
                    string target = entry.Groups[3].Value;
                    if (target.StartsWith("["))
                    {
                        MatchCollection list = HexToken.Matches(target);
                        for (int i = 0; i < list.Count && low + i <= high; i++)
                        {
                            Add(low + i, Utf16(list[i].Groups[1].Value));
                        }
                    }
                    else
                    {
                        string first = Utf16(target.Substring(1, target.Length - 2));
                        for (int code = low; code <= high && code - low < 65536; code++)
                        {
                            // The last UTF-16 unit counts up across the range.
                            Add(code, first.Substring(0, first.Length - 1) + (char)(first[first.Length - 1] + (code - low)));
                        }
                    }
                }
            }
        }

        private void Add(int code, string text)
        {
            _hasMap = true;
            _toText[code] = text;
            if (!_fromText.ContainsKey(text))
            {
                _fromText[text] = code;
            }
        }

        private static int Hex(string hex)
        {
            return hex.Length == 0 ? 0 : int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        private static string Utf16(string hex)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i + 3 < hex.Length; i += 4)
            {
                sb.Append((char)Hex(hex.Substring(i, 4)));
            }
            return sb.ToString();
        }

        // Text elements, keeping surrogate pairs together.
        public static IEnumerable<string> Characters(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length)
                {
                    yield return text.Substring(i++, 2);
                }
                else
                {
                    yield return text[i].ToString();
                }
            }
        }
    }

    /// <summary>
    /// A shown character code, and the TJ position adjustment written after it (thousandths of
    /// the font size; a positive number moves the following text left).
    /// </summary>
    internal sealed class PdfGlyph
    {
        public int Code;
        public double After;
    }

    /// <summary>One string operand of a text operator: where it is in the content and its codes.</summary>
    internal sealed class PdfStringPiece
    {
        public int Start;
        public int End;
        public List<PdfGlyph> Glyphs = new List<PdfGlyph>();
        /// <summary>An adjustment written before the first glyph.</summary>
        public double Leading;
        /// <summary>The TJ numbers that stood before this string in the original array.</summary>
        public double KernBefore;
        public bool Changed;
    }

    /// <summary>The text one Tj / TJ / ' / " operator shows, with the text state it was shown in.</summary>
    internal sealed class PdfTextRun
    {
        public PdfFontCodes Font;
        public double X;
        public double Y;
        public double FontSize;
        public double CharSpacing;
        public double WordSpacing;
        public double Scale = 1;
        /// <summary>The operator: "Tj", "TJ", "'" or "\"", and where it is in the content.</summary>
        public string Operator = "";
        public int OperatorStart;
        public int OperatorEnd;
        public readonly List<PdfStringPiece> Pieces = new List<PdfStringPiece>();
        // Per character of Text: the piece and glyph index it comes from.
        private readonly List<KeyValuePair<int, int>> _origin = new List<KeyValuePair<int, int>>();
        public string Text = "";

        // Positions can be kept with TJ numbers: in a TJ array, or by turning a Tj into a TJ.
        private bool CanAdjust => (Operator == "TJ" || Operator == "Tj") && FontSize > 0;

        /// <summary>A Tj whose string gained adjustments, so it has to be written as a TJ.</summary>
        public bool NeedsArray => Operator == "Tj" && Pieces.Any((PdfStringPiece p) => p.Leading != 0 || p.Glyphs.Any((PdfGlyph g) => g.After != 0));

        public void Decode()
        {
            StringBuilder sb = new StringBuilder();
            _origin.Clear();
            for (int p = 0; p < Pieces.Count; p++)
            {
                for (int c = 0; c < Pieces[p].Glyphs.Count; c++)
                {
                    string text = Font.Text(Pieces[p].Glyphs[c].Code);
                    for (int k = 0; k < text.Length; k++)
                    {
                        _origin.Add(new KeyValuePair<int, int>(p, c));
                    }
                    sb.Append(text);
                }
            }
            Text = sb.ToString();
        }

        /// <summary>Where Text[charIndex] starts on the page (x, in text space with the run's origin).</summary>
        public double OffsetX(int charIndex)
        {
            KeyValuePair<int, int> target = charIndex < _origin.Count ? _origin[charIndex] : new KeyValuePair<int, int>(Pieces.Count, 0);
            double units = 0;
            for (int p = 0; p < Pieces.Count && p <= target.Key; p++)
            {
                units -= Pieces[p].KernBefore + Pieces[p].Leading;
                int count = p < target.Key ? Pieces[p].Glyphs.Count : target.Value;
                for (int c = 0; c < count; c++)
                {
                    units += Advance(Pieces[p].Glyphs[c].Code) - Pieces[p].Glyphs[c].After;
                }
            }
            return X + units / 1000.0 * FontSize * Scale;
        }

        /// <summary>
        /// Whether replacement can be written in place of Text[start, start+length) with this
        /// run's font and still end before the next visible character of the run (with a
        /// small gap), so that nothing overlaps once the following text keeps its place.
        /// </summary>
        public bool Fits(int start, int length, string replacement)
        {
            List<int> codes = Font.Encode(replacement);
            if (codes == null || FontSize <= 0)
            {
                return false;
            }
            double width = codes.Sum((int code) => Advance(code)) / 1000.0 * FontSize * Scale;
            for (int i = start + length; i < Text.Length; i++)
            {
                if (!char.IsWhiteSpace(Text[i]))
                {
                    return width <= OffsetX(i) - OffsetX(start) - 0.3 * FontSize * Scale;
                }
            }
            return true;
        }

        /// <summary>The width a text takes in this run's font (text space), or 0 when unknown.</summary>
        public double Width(int start, int length)
        {
            return start + length <= _origin.Count ? OffsetX(start + length) - OffsetX(start) : 0;
        }

        /// <summary>
        /// Replaces Text[start, start+length) by replacement: the codes behind those characters
        /// are removed, and the replacement's codes put where the first one was. A replacement
        /// the font cannot show is left out, so the value is removed without a substitute.
        /// The text after it keeps its place (a TJ adjustment makes up the difference in width).
        /// Returns false when the replacement had to be dropped.
        /// </summary>
        public bool Replace(int start, int length, string replacement)
        {
            if (length <= 0 || start < 0 || start + length > _origin.Count)
            {
                return true;
            }
            List<int> codes = string.IsNullOrEmpty(replacement) ? new List<int>() : Font.Encode(replacement);
            bool shown = codes != null;
            codes = codes ?? new List<int>();
            KeyValuePair<int, int> first = _origin[start];
            HashSet<KeyValuePair<int, int>> removed = new HashSet<KeyValuePair<int, int>>(_origin.Skip(start).Take(length));

            // How far the removed glyphs moved the text, and how far the new ones do.
            double removedUnits = removed.Sum((KeyValuePair<int, int> k) => Advance(Pieces[k.Key].Glyphs[k.Value].Code) - Pieces[k.Key].Glyphs[k.Value].After);
            double insertedUnits = codes.Sum((int code) => Advance(code));
            double compensation = CanAdjust ? -(removedUnits - insertedUnits) : 0;
            if (Math.Abs(compensation) < 0.01) compensation = 0;

            for (int p = 0; p < Pieces.Count; p++)
            {
                PdfStringPiece piece = Pieces[p];
                List<PdfGlyph> kept = new List<PdfGlyph>();
                for (int c = 0; c < piece.Glyphs.Count; c++)
                {
                    KeyValuePair<int, int> key = new KeyValuePair<int, int>(p, c);
                    if (key.Equals(first))
                    {
                        List<PdfGlyph> added = codes.Select((int code) => new PdfGlyph { Code = code }).ToList();
                        kept.AddRange(added);
                        if (compensation != 0)
                        {
                            if (added.Count > 0) added[added.Count - 1].After += compensation;
                            else if (kept.Count > 0) kept[kept.Count - 1].After += compensation;
                            else piece.Leading += compensation;
                        }
                        piece.Changed = true;
                    }
                    if (!removed.Contains(key))
                    {
                        kept.Add(piece.Glyphs[c]);
                    }
                    else
                    {
                        piece.Changed = true;
                    }
                }
                piece.Glyphs = kept;
            }
            Decode();
            return shown;
        }

        // A glyph's advance in thousandths of the font size, with character and word spacing.
        private double Advance(int code)
        {
            double spacing = CharSpacing + (!Font.TwoByte && code == 32 ? WordSpacing : 0);
            return Font.Width(code) + (FontSize > 0 ? spacing * 1000.0 / FontSize : 0);
        }

        public string Encoded(PdfStringPiece piece)
        {
            List<string> parts = new List<string>();
            if (piece.Leading != 0) parts.Add(Number(piece.Leading));
            StringBuilder hex = new StringBuilder("<");
            foreach (PdfGlyph glyph in piece.Glyphs)
            {
                hex.Append(Font.TwoByte ? glyph.Code.ToString("X4", CultureInfo.InvariantCulture) : glyph.Code.ToString("X2", CultureInfo.InvariantCulture));
                if (glyph.After != 0)
                {
                    parts.Add(hex.Append('>').ToString());
                    parts.Add(Number(glyph.After));
                    hex = new StringBuilder("<");
                }
            }
            if (hex.Length > 1 || parts.Count == 0) parts.Add(hex.Append('>').ToString());
            string text = string.Join(" ", parts);
            return NeedsArray ? "[" + text + "]" : text;
        }

        private static string Number(double value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Reads the text runs of one content stream (a page's, or a form XObject's) with a small
    /// PDF content tokenizer, and writes the stream back with the changed runs. Only the string
    /// operands of changed runs are rewritten; everything else is copied byte for byte.
    /// </summary>
    internal sealed class PdfContentText
    {
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);
        private readonly string _content;
        public readonly List<PdfTextRun> Runs = new List<PdfTextRun>();
        public readonly List<string> FormNames = new List<string>();

        public PdfContentText(byte[] content, PdfDictionary resources)
        {
            _content = Latin1.GetString(content);
            Dictionary<string, PdfFontCodes> fonts = new Dictionary<string, PdfFontCodes>();
            PdfDictionary fontDict = resources?.Elements.GetDictionary("/Font");
            Parse(name =>
            {
                PdfFontCodes codes;
                if (!fonts.TryGetValue(name, out codes))
                {
                    codes = PdfFontCodes.From(fontDict?.Elements.GetDictionary(name));
                    fonts[name] = codes;
                }
                return codes;
            });
            foreach (PdfTextRun run in Runs)
            {
                run.Decode();
            }
        }

        public bool Changed => Runs.Any((PdfTextRun r) => r.Pieces.Any((PdfStringPiece p) => p.Changed));

        public byte[] Write()
        {
            // (start, end, new text): the changed strings, and "Tj" → "TJ" where a Tj became an array.
            List<Tuple<int, int, string>> edits = new List<Tuple<int, int, string>>();
            foreach (PdfTextRun run in Runs)
            {
                foreach (PdfStringPiece piece in run.Pieces.Where((PdfStringPiece p) => p.Changed))
                {
                    edits.Add(Tuple.Create(piece.Start, piece.End, run.Encoded(piece)));
                }
                if (run.NeedsArray)
                {
                    edits.Add(Tuple.Create(run.OperatorStart, run.OperatorEnd, "TJ"));
                }
            }
            StringBuilder sb = new StringBuilder(_content.Length);
            int at = 0;
            foreach (Tuple<int, int, string> edit in edits.OrderBy(e => e.Item1))
            {
                sb.Append(_content, at, edit.Item1 - at);
                sb.Append(edit.Item3);
                at = edit.Item2;
            }
            sb.Append(_content, at, _content.Length - at);
            return Latin1.GetBytes(sb.ToString());
        }

        private enum Kind { Number, Name, String, ArrayStart, ArrayEnd, Operator, Other }

        private struct Tok
        {
            public Kind Kind;
            public int Start;
            public int End;
        }

        private void Parse(Func<string, PdfFontCodes> fontByName)
        {
            List<Tok> operands = new List<Tok>();
            int arrayDepth = 0;
            PdfFontCodes font = PdfFontCodes.From(null);
            double lineX = 0, lineY = 0;
            double fontSize = 0, charSpacing = 0, wordSpacing = 0, scale = 1;
            int i = 0;
            int n = _content.Length;
            while (i < n)
            {
                char c = _content[i];
                if (IsSpace(c)) { i++; continue; }
                if (c == '%')
                {
                    while (i < n && _content[i] != '\n' && _content[i] != '\r') i++;
                    continue;
                }
                Tok tok = new Tok { Start = i };
                if (c == '(')
                {
                    i = SkipLiteral(i);
                    tok.Kind = Kind.String;
                }
                else if (c == '<' && i + 1 < n && _content[i + 1] == '<')
                {
                    i = SkipDictionary(i);
                    tok.Kind = Kind.Other;
                }
                else if (c == '<')
                {
                    int close = _content.IndexOf('>', i);
                    i = close < 0 ? n : close + 1;
                    tok.Kind = Kind.String;
                }
                else if (c == '[') { i++; tok.Kind = Kind.ArrayStart; }
                else if (c == ']') { i++; tok.Kind = Kind.ArrayEnd; }
                else if (c == '/')
                {
                    i++;
                    while (i < n && !IsSpace(_content[i]) && !IsDelimiter(_content[i])) i++;
                    tok.Kind = Kind.Name;
                }
                else if (char.IsDigit(c) || c == '-' || c == '+' || c == '.')
                {
                    i++;
                    while (i < n && (char.IsDigit(_content[i]) || _content[i] == '.')) i++;
                    tok.Kind = Kind.Number;
                }
                else if (IsDelimiter(c)) { i++; tok.Kind = Kind.Other; }
                else
                {
                    while (i < n && !IsSpace(_content[i]) && !IsDelimiter(_content[i])) i++;
                    tok.Kind = Kind.Operator;
                }
                tok.End = i;

                if (tok.Kind == Kind.ArrayStart) arrayDepth++;
                if (tok.Kind == Kind.ArrayEnd) arrayDepth = Math.Max(0, arrayDepth - 1);
                if (tok.Kind != Kind.Operator || arrayDepth > 0)
                {
                    operands.Add(tok);
                    continue;
                }

                string op = _content.Substring(tok.Start, tok.End - tok.Start);
                switch (op)
                {
                case "BI":
                    i = SkipInlineImage(i);
                    break;
                case "BT":
                    lineX = 0; lineY = 0;
                    break;
                case "Tf":
                    Tok name = operands.LastOrDefault((Tok t) => t.Kind == Kind.Name);
                    if (name.End > name.Start) font = fontByName(Text(name));
                    fontSize = Number(operands, 1);
                    break;
                case "Tc":
                    charSpacing = Number(operands, 1);
                    break;
                case "Tw":
                    wordSpacing = Number(operands, 1);
                    break;
                case "Tz":
                    scale = Number(operands, 1) / 100.0;
                    break;
                case "Td":
                case "TD":
                    lineX += Number(operands, 2);
                    lineY += Number(operands, 1);
                    break;
                case "Tm":
                    lineX = Number(operands, 2);
                    lineY = Number(operands, 1);
                    break;
                case "Tj":
                case "'":
                case "\"":
                case "TJ":
                    PdfTextRun run = new PdfTextRun
                    {
                        Font = font, X = lineX, Y = lineY, FontSize = Math.Abs(fontSize), CharSpacing = charSpacing,
                        WordSpacing = wordSpacing, Scale = scale, Operator = op, OperatorStart = tok.Start, OperatorEnd = tok.End
                    };
                    if (op == "TJ")
                    {
                        // The numbers between the strings move the text; they count for positions.
                        double kern = 0;
                        foreach (Tok t in operands)
                        {
                            if (t.Kind == Kind.Number)
                            {
                                double value;
                                if (double.TryParse(Text(t), NumberStyles.Float, CultureInfo.InvariantCulture, out value)) kern += value;
                            }
                            else if (t.Kind == Kind.String)
                            {
                                run.Pieces.Add(new PdfStringPiece { Start = t.Start, End = t.End, KernBefore = kern, Glyphs = Glyphs(t, font) });
                                kern = 0;
                            }
                        }
                    }
                    else
                    {
                        foreach (Tok s in operands.Where((Tok t) => t.Kind == Kind.String).Reverse().Take(1))
                        {
                            run.Pieces.Add(new PdfStringPiece { Start = s.Start, End = s.End, Glyphs = Glyphs(s, font) });
                        }
                    }
                    Runs.Add(run);
                    break;
                case "Do":
                    Tok xobject = operands.LastOrDefault((Tok t) => t.Kind == Kind.Name);
                    if (xobject.End > xobject.Start) FormNames.Add(Text(xobject));
                    break;
                }
                operands.Clear();
            }
        }

        private List<PdfGlyph> Glyphs(Tok s, PdfFontCodes font)
        {
            byte[] bytes = StringBytes(s);
            List<PdfGlyph> glyphs = new List<PdfGlyph>();
            if (font.TwoByte)
            {
                for (int k = 0; k + 1 < bytes.Length; k += 2) glyphs.Add(new PdfGlyph { Code = (bytes[k] << 8) | bytes[k + 1] });
            }
            else
            {
                glyphs.AddRange(bytes.Select((byte b) => new PdfGlyph { Code = b }));
            }
            return glyphs;
        }

        private byte[] StringBytes(Tok s)
        {
            string raw = _content.Substring(s.Start, s.End - s.Start);
            List<byte> bytes = new List<byte>();
            if (raw.StartsWith("<"))
            {
                string hex = new string(raw.Where(Uri.IsHexDigit).ToArray());
                if (hex.Length % 2 == 1) hex += "0";
                for (int k = 0; k < hex.Length; k += 2)
                {
                    bytes.Add(byte.Parse(hex.Substring(k, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                }
                return bytes.ToArray();
            }
            // Literal string: (...) with backslash escapes.
            for (int k = 1; k < raw.Length - 1; k++)
            {
                char ch = raw[k];
                if (ch != '\\') { bytes.Add((byte)ch); continue; }
                k++;
                if (k >= raw.Length - 1) break;
                char e = raw[k];
                switch (e)
                {
                case 'n': bytes.Add(10); break;
                case 'r': bytes.Add(13); break;
                case 't': bytes.Add(9); break;
                case 'b': bytes.Add(8); break;
                case 'f': bytes.Add(12); break;
                case '\r': if (k + 1 < raw.Length && raw[k + 1] == '\n') k++; break;
                case '\n': break;
                default:
                    if (e >= '0' && e <= '7')
                    {
                        int value = 0, digits = 0;
                        while (digits < 3 && k < raw.Length - 1 && raw[k] >= '0' && raw[k] <= '7')
                        {
                            value = value * 8 + (raw[k] - '0');
                            k++; digits++;
                        }
                        k--;
                        bytes.Add((byte)value);
                    }
                    else
                    {
                        bytes.Add((byte)e);
                    }
                    break;
                }
            }
            return bytes.ToArray();
        }

        private string Text(Tok t)
        {
            return _content.Substring(t.Start, t.End - t.Start);
        }

        // The operand counted from the end (1 = last) as a number, 0 when it is none.
        private double Number(List<Tok> operands, int fromEnd)
        {
            if (operands.Count < fromEnd) return 0;
            Tok t = operands[operands.Count - fromEnd];
            double value;
            return t.Kind == Kind.Number && double.TryParse(Text(t), NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        private int SkipLiteral(int i)
        {
            int depth = 0;
            for (; i < _content.Length; i++)
            {
                char c = _content[i];
                if (c == '\\') { i++; continue; }
                if (c == '(') depth++;
                else if (c == ')' && --depth == 0) return i + 1;
            }
            return _content.Length;
        }

        private int SkipDictionary(int i)
        {
            int depth = 0;
            while (i < _content.Length)
            {
                if (_content[i] == '<' && i + 1 < _content.Length && _content[i + 1] == '<') { depth++; i += 2; continue; }
                if (_content[i] == '>' && i + 1 < _content.Length && _content[i + 1] == '>') { i += 2; if (--depth == 0) return i; continue; }
                if (_content[i] == '(') { i = SkipLiteral(i); continue; }
                i++;
            }
            return i;
        }

        // From after "BI" to after the "EI" that ends the image data.
        private int SkipInlineImage(int i)
        {
            int id = _content.IndexOf("ID", i, StringComparison.Ordinal);
            if (id < 0) return _content.Length;
            int at = id + 3;
            while (at < _content.Length)
            {
                int ei = _content.IndexOf("EI", at, StringComparison.Ordinal);
                if (ei < 0) return _content.Length;
                bool before = ei > 0 && IsSpace(_content[ei - 1]);
                bool after = ei + 2 >= _content.Length || IsSpace(_content[ei + 2]);
                if (before && after) return ei + 2;
                at = ei + 2;
            }
            return _content.Length;
        }

        private static bool IsSpace(char c)
        {
            return c == ' ' || c == '\n' || c == '\r' || c == '\t' || c == '\f' || c == '\0';
        }

        private static bool IsDelimiter(char c)
        {
            return c == '(' || c == ')' || c == '<' || c == '>' || c == '[' || c == ']' || c == '{' || c == '}' || c == '/' || c == '%';
        }
    }
}
