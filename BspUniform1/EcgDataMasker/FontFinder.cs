using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;

namespace EcgDataMasker
{
    /// <summary>
    /// Finds an installed font that has every character of a text, for writing a replacement
    /// (the fake name) into a PDF whose own embedded fonts lack those characters. The report's
    /// own family comes first (litePDF names it without spaces, "MicrosoftYaHei"), then the
    /// usual Chinese Windows fonts.
    /// </summary>
    internal static class FontFinder
    {
        private static readonly string[] Candidates =
        {
            "Microsoft YaHei", "SimHei", "DengXian", "SimSun", "NSimSun", "KaiTi", "FangSong",
            "Microsoft JhengHei", "MingLiU", "MS Gothic", "Yu Gothic", "Malgun Gothic", "Arial Unicode MS", "Arial"
        };

        private static List<string> _installed;

        private const int GGI_MARK_NONEXISTING_GLYPHS = 1;

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetGlyphIndicesW(IntPtr hdc, string text, int count, ushort[] glyphs, int flags);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr gdiObject);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr gdiObject);

        /// <summary>The family to write text with, or null when no installed font has all its characters.</summary>
        public static string Find(string text, string preferred)
        {
            if (_installed == null)
            {
                using (InstalledFontCollection fonts = new InstalledFontCollection())
                {
                    _installed = fonts.Families.Select((FontFamily f) => f.Name).ToList();
                }
            }
            IEnumerable<string> order = Candidates;
            string own = Installed(preferred);
            if (own != null)
            {
                order = new[] { own }.Concat(order);
            }
            return order.Select(Installed).Where((string f) => f != null).Distinct().FirstOrDefault((string f) => Covers(f, text) && CanEmbed(f));
        }

        private static readonly Dictionary<string, bool> Embeddable = new Dictionary<string, bool>();

        // PdfSharp 1.50 reads only single fonts (.ttf/.otf), not collections (.ttc): Microsoft
        // YaHei and SimSun are collections, SimHei, DengXian, KaiTi and FangSong are not.
        private static bool CanEmbed(string family)
        {
            bool ok;
            if (!Embeddable.TryGetValue(family, out ok))
            {
                try
                {
                    new PdfSharp.Drawing.XFont(family, 10, PdfSharp.Drawing.XFontStyle.Regular,
                        new PdfSharp.Drawing.XPdfFontOptions(PdfSharp.Pdf.PdfFontEncoding.Unicode));
                    ok = true;
                }
                catch (Exception)
                {
                    ok = false;
                }
                Embeddable[family] = ok;
            }
            return ok;
        }

        // The installed family whose name, without spaces, is name ("MicrosoftYaHei" → "Microsoft YaHei").
        private static string Installed(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string key = name.Replace(" ", "").Replace("-", "");
            int comma = key.IndexOf(',');
            if (comma > 0) key = key.Substring(0, comma);
            return _installed.FirstOrDefault((string f) => string.Equals(f.Replace(" ", ""), key, StringComparison.OrdinalIgnoreCase));
        }

        private static bool Covers(string family, string text)
        {
            try
            {
                using (Bitmap bitmap = new Bitmap(1, 1))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                using (Font font = new Font(family, 12f))
                {
                    IntPtr hdc = graphics.GetHdc();
                    IntPtr hfont = font.ToHfont();
                    try
                    {
                        IntPtr old = SelectObject(hdc, hfont);
                        ushort[] glyphs = new ushort[text.Length];
                        int done = GetGlyphIndicesW(hdc, text, text.Length, glyphs, GGI_MARK_NONEXISTING_GLYPHS);
                        SelectObject(hdc, old);
                        return done == text.Length && glyphs.All((ushort g) => g != 0xFFFF);
                    }
                    finally
                    {
                        DeleteObject(hfont);
                        graphics.ReleaseHdc(hdc);
                    }
                }
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
