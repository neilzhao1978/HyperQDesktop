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
        private readonly Dictionary<int, string> _toText = new Dictionary<int, string>();
        private readonly Dictionary<string, int> _fromText = new Dictionary<string, int>();
        private bool _hasMap;

        private static readonly Regex HexToken = new Regex("<([0-9A-Fa-f]*)>", RegexOptions.Compiled);

        public static PdfFontCodes From(PdfDictionary font)
        {
            PdfFontCodes codes = new PdfFontCodes();
            codes.TwoByte = font != null && font.Elements.GetName("/Subtype") == "/Type0";
            PdfDictionary toUnicode = font?.Elements.GetDictionary("/ToUnicode");
            if (toUnicode?.Stream != null)
            {
                codes.ReadCMap(Encoding.GetEncoding(28591).GetString(toUnicode.Stream.UnfilteredValue));
            }
            return codes;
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

    /// <summary>One string operand of a text operator: where it is in the content and its codes.</summary>
    internal sealed class PdfStringPiece
    {
        public int Start;
        public int End;
        public List<int> Codes = new List<int>();
        public bool Changed;
    }

    /// <summary>The text one Tj / TJ / ' / " operator shows.</summary>
    internal sealed class PdfTextRun
    {
        public PdfFontCodes Font;
        public double X;
        public double Y;
        public readonly List<PdfStringPiece> Pieces = new List<PdfStringPiece>();
        // Per character of Text: the piece and code index it comes from.
        private readonly List<KeyValuePair<int, int>> _origin = new List<KeyValuePair<int, int>>();
        public string Text = "";

        public void Decode()
        {
            StringBuilder sb = new StringBuilder();
            _origin.Clear();
            for (int p = 0; p < Pieces.Count; p++)
            {
                for (int c = 0; c < Pieces[p].Codes.Count; c++)
                {
                    string text = Font.Text(Pieces[p].Codes[c]);
                    for (int k = 0; k < text.Length; k++)
                    {
                        _origin.Add(new KeyValuePair<int, int>(p, c));
                    }
                    sb.Append(text);
                }
            }
            Text = sb.ToString();
        }

        /// <summary>
        /// Replaces Text[start, start+length) by replacement: the codes behind those characters
        /// are removed, and the replacement's codes put where the first one was. A replacement
        /// the font cannot show is left out, so the value is removed without a substitute.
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
            KeyValuePair<int, int> first = _origin[start];
            HashSet<KeyValuePair<int, int>> removed = new HashSet<KeyValuePair<int, int>>(_origin.Skip(start).Take(length));
            for (int p = 0; p < Pieces.Count; p++)
            {
                List<int> kept = new List<int>();
                for (int c = 0; c < Pieces[p].Codes.Count; c++)
                {
                    KeyValuePair<int, int> key = new KeyValuePair<int, int>(p, c);
                    if (key.Equals(first) && codes != null)
                    {
                        kept.AddRange(codes);
                    }
                    if (!removed.Contains(key))
                    {
                        kept.Add(Pieces[p].Codes[c]);
                    }
                }
                if (!kept.SequenceEqual(Pieces[p].Codes))
                {
                    Pieces[p].Codes = kept;
                    Pieces[p].Changed = true;
                }
            }
            Decode();
            return shown;
        }

        public string Encoded(PdfStringPiece piece)
        {
            StringBuilder sb = new StringBuilder("<");
            foreach (int code in piece.Codes)
            {
                sb.Append(Font.TwoByte ? code.ToString("X4", CultureInfo.InvariantCulture) : code.ToString("X2", CultureInfo.InvariantCulture));
            }
            return sb.Append('>').ToString();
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
            List<KeyValuePair<PdfStringPiece, PdfTextRun>> changed = Runs
                .SelectMany((PdfTextRun r) => r.Pieces.Where((PdfStringPiece p) => p.Changed).Select((PdfStringPiece p) => new KeyValuePair<PdfStringPiece, PdfTextRun>(p, r)))
                .OrderBy(kv => kv.Key.Start)
                .ToList();
            StringBuilder sb = new StringBuilder(_content.Length);
            int at = 0;
            foreach (KeyValuePair<PdfStringPiece, PdfTextRun> kv in changed)
            {
                sb.Append(_content, at, kv.Key.Start - at);
                sb.Append(kv.Value.Encoded(kv.Key));
                at = kv.Key.End;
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
                    PdfTextRun run = new PdfTextRun { Font = font, X = lineX, Y = lineY };
                    IEnumerable<Tok> strings = op == "TJ" ? operands.Where((Tok t) => t.Kind == Kind.String)
                        : operands.Where((Tok t) => t.Kind == Kind.String).Reverse().Take(1);
                    foreach (Tok s in strings)
                    {
                        run.Pieces.Add(new PdfStringPiece { Start = s.Start, End = s.End, Codes = Codes(s, font) });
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

        private List<int> Codes(Tok s, PdfFontCodes font)
        {
            byte[] bytes = StringBytes(s);
            List<int> codes = new List<int>();
            if (font.TwoByte)
            {
                for (int k = 0; k + 1 < bytes.Length; k += 2) codes.Add((bytes[k] << 8) | bytes[k + 1]);
            }
            else
            {
                codes.AddRange(bytes.Select((byte b) => (int)b));
            }
            return codes;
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
