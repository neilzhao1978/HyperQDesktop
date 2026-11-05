using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace BspUniform1
{
    /// <summary>
    /// The pictures behind the signature editor (SignatureImageForm), without any UI. Everything
    /// is opaque on white, because the signature is stored as a JPEG (see UserImageStore) and
    /// prints on a white report: what Display shows is what is saved.
    /// Source holds the crops and erasures; Display is Source with the background removal applied.
    /// </summary>
    internal sealed class SignatureEditSession : IDisposable
    {
        // A full-size copy per step; the launcher is a 32-bit process.
        private const int MaximumUndoSteps = 5;
        // Rows and columns with fewer dark pixels than this are specks, not signature.
        private const int MinimumInkPixels = 2;
        private const int InkLuminance = 235;
        private const int MinimumInkMargin = 4;

        private readonly Bitmap original;
        private readonly List<Bitmap> undoSteps = new List<Bitmap>();
        private Bitmap source;
        private int strength;

        internal SignatureEditSession(Bitmap image)
        {
            original = ToArgb(image);
            source = ToArgb(image);
            Display = ToArgb(image);
        }

        internal Bitmap Display { get; private set; }

        internal bool CanUndo => undoSteps.Count > 0;

        internal bool Edited => undoSteps.Count > 0 || strength > 0;

        /// <summary>0 turns the removal off; 1 to 100 removes more the higher it is.</summary>
        internal void SetBackgroundRemoval(int value)
        {
            strength = Math.Max(0, Math.Min(100, value));
            Refresh();
        }

        internal void Crop(Rectangle area)
        {
            area.Intersect(new Rectangle(0, 0, source.Width, source.Height));
            if (area.Width < 1 || area.Height < 1)
            {
                return;
            }
            PushUndo();
            Bitmap cropped = source.Clone(area, PixelFormat.Format32bppArgb);
            source.Dispose();
            source = cropped;
            Refresh();
        }

        /// <summary>Cuts the blank margins around the signature; false when there are none to cut.</summary>
        internal bool AutoCrop()
        {
            Rectangle ink;
            if (!FindInk(ReadPixels(Display), Display.Width, Display.Height, out ink))
            {
                return false;
            }
            int margin = Math.Max(MinimumInkMargin, ink.Height / 10);
            ink.Inflate(margin, margin);
            ink.Intersect(new Rectangle(0, 0, Display.Width, Display.Height));
            if (ink.Width >= Display.Width && ink.Height >= Display.Height)
            {
                return false;
            }
            Crop(ink);
            return true;
        }

        /// <summary>Call once per stroke, before its first EraseLine: one stroke is one undo step.</summary>
        internal void BeginErase()
        {
            PushUndo();
        }

        // Painted on both pictures: a stroke must not redo the background removal at every
        // mouse move, and white stays white through it.
        internal void EraseLine(Point from, Point to, int diameter)
        {
            EraseLine(source, from, to, diameter);
            EraseLine(Display, from, to, diameter);
        }

        internal void Undo()
        {
            if (undoSteps.Count == 0)
            {
                return;
            }
            int last = undoSteps.Count - 1;
            source.Dispose();
            source = undoSteps[last];
            undoSteps.RemoveAt(last);
            Refresh();
        }

        internal void Reset()
        {
            ClearUndo();
            strength = 0;
            source.Dispose();
            source = ToArgb(original);
            Refresh();
        }

        internal Bitmap CreateResult()
        {
            return ToArgb(Display);
        }

        public void Dispose()
        {
            ClearUndo();
            original.Dispose();
            source.Dispose();
            Display.Dispose();
        }

        /// <summary>Where a PictureBox in Zoom mode draws an image of this size.</summary>
        internal static Rectangle ZoomRectangle(Size image, Size box)
        {
            float ratio = Math.Min(box.Width / (float)image.Width, box.Height / (float)image.Height);
            int width = (int)(image.Width * ratio);
            int height = (int)(image.Height * ratio);
            return new Rectangle((box.Width - width) / 2, (box.Height - height) / 2, width, height);
        }

        /// <summary>
        /// Turns the paper white and keeps the ink. The paper's brightness is estimated per part of
        /// the image, so the shadows and uneven light of a photographed signature go too. A pixel
        /// counts as ink by how much darker it is than the paper around it; ink keeps its colour.
        /// </summary>
        internal static int[] RemoveBackground(int[] pixels, int width, int height, int value)
        {
            float[] paper = EstimatePaper(pixels, width, height, out int columns, out int rows, out int cell);
            float low = 0.02f + value * 0.006f;
            float high = low + 0.1f;
            var result = new int[pixels.Length];
            for (int y = 0; y < height; y++)
            {
                float rowPosition = Math.Max(0, Math.Min(rows - 1, (y + 0.5f) / cell - 0.5f));
                int row = (int)rowPosition;
                int nextRow = Math.Min(row + 1, rows - 1);
                float rowPart = rowPosition - row;
                for (int x = 0; x < width; x++)
                {
                    float columnPosition = Math.Max(0, Math.Min(columns - 1, (x + 0.5f) / cell - 0.5f));
                    int column = (int)columnPosition;
                    int nextColumn = Math.Min(column + 1, columns - 1);
                    float columnPart = columnPosition - column;
                    float top = paper[row * columns + column] * (1 - columnPart) + paper[row * columns + nextColumn] * columnPart;
                    float bottom = paper[nextRow * columns + column] * (1 - columnPart) + paper[nextRow * columns + nextColumn] * columnPart;
                    float background = Math.Max(1, top * (1 - rowPart) + bottom * rowPart);

                    int pixel = pixels[y * width + x];
                    float darkness = 1 - Luminance(pixel) / background;
                    float ink = (darkness - low) / (high - low);
                    ink = ink <= 0 ? 0 : ink >= 1 ? 1 : ink * ink * (3 - 2 * ink);
                    float gain = 255f / background;
                    result[y * width + x] = unchecked((int)0xFF000000)
                        | (Blend((pixel >> 16) & 0xFF, gain, ink) << 16)
                        | (Blend((pixel >> 8) & 0xFF, gain, ink) << 8)
                        | Blend(pixel & 0xFF, gain, ink);
                }
            }
            return result;
        }

        internal static bool FindInk(int[] pixels, int width, int height, out Rectangle ink)
        {
            var columnCounts = new int[width];
            var rowCounts = new int[height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (Luminance(pixels[y * width + x]) < InkLuminance)
                    {
                        columnCounts[x]++;
                        rowCounts[y]++;
                    }
                }
            }
            int left = Array.FindIndex(columnCounts, count => count >= MinimumInkPixels);
            int right = Array.FindLastIndex(columnCounts, count => count >= MinimumInkPixels);
            int top = Array.FindIndex(rowCounts, count => count >= MinimumInkPixels);
            int bottom = Array.FindLastIndex(rowCounts, count => count >= MinimumInkPixels);
            if (left < 0 || top < 0)
            {
                ink = Rectangle.Empty;
                return false;
            }
            ink = Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
            return true;
        }

        // A bright percentile per cell, so that sparse ink does not count; each cell then takes its
        // brightest neighbour, so that a cell lying wholly inside a thick stroke does not count either.
        private static float[] EstimatePaper(int[] pixels, int width, int height, out int columns, out int rows, out int cell)
        {
            cell = Math.Max(8, Math.Max(width, height) / 24);
            columns = (width + cell - 1) / cell;
            rows = (height + cell - 1) / cell;
            var histograms = new int[columns * rows][];
            for (int i = 0; i < histograms.Length; i++)
            {
                histograms[i] = new int[256];
            }
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    histograms[y / cell * columns + x / cell][Luminance(pixels[y * width + x])]++;
                }
            }

            var bright = new float[histograms.Length];
            for (int i = 0; i < histograms.Length; i++)
            {
                int total = 0;
                foreach (int count in histograms[i])
                {
                    total += count;
                }
                int target = (int)(total * 0.9);
                int seen = 0;
                int level = 0;
                while (level < 255 && seen + histograms[i][level] <= target)
                {
                    seen += histograms[i][level];
                    level++;
                }
                bright[i] = level;
            }

            var paper = new float[bright.Length];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    float best = 0;
                    for (int r = Math.Max(0, row - 1); r <= Math.Min(rows - 1, row + 1); r++)
                    {
                        for (int c = Math.Max(0, column - 1); c <= Math.Min(columns - 1, column + 1); c++)
                        {
                            best = Math.Max(best, bright[r * columns + c]);
                        }
                    }
                    paper[row * columns + column] = best;
                }
            }
            return paper;
        }

        private static int Blend(int channel, float gain, float ink)
        {
            float value = 255 * (1 - ink) + Math.Min(255, channel * gain) * ink;
            return (int)(value + 0.5f);
        }

        private static int Luminance(int pixel)
        {
            return (299 * ((pixel >> 16) & 0xFF) + 587 * ((pixel >> 8) & 0xFF) + 114 * (pixel & 0xFF)) / 1000;
        }

        private void Refresh()
        {
            Bitmap previous = Display;
            if (strength > 0)
            {
                int[] pixels = RemoveBackground(ReadPixels(source), source.Width, source.Height, strength);
                Display = FromPixels(pixels, source.Width, source.Height);
            }
            else
            {
                Display = ToArgb(source);
            }
            previous.Dispose();
        }

        private void PushUndo()
        {
            undoSteps.Add(ToArgb(source));
            if (undoSteps.Count > MaximumUndoSteps)
            {
                undoSteps[0].Dispose();
                undoSteps.RemoveAt(0);
            }
        }

        private void ClearUndo()
        {
            foreach (Bitmap step in undoSteps)
            {
                step.Dispose();
            }
            undoSteps.Clear();
        }

        private static void EraseLine(Bitmap bitmap, Point from, Point to, int diameter)
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.White, diameter) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(Color.White))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // A line of no length draws nothing, and a single click must still erase.
                graphics.FillEllipse(brush, from.X - diameter / 2f, from.Y - diameter / 2f, diameter, diameter);
                if (from != to)
                {
                    graphics.DrawLine(pen, from, to);
                }
            }
        }

        private static Bitmap ToArgb(Image image)
        {
            var copy = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(copy))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height));
            }
            return copy;
        }

        internal static int[] ReadPixels(Bitmap bitmap)
        {
            var area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData data = bitmap.LockBits(area, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                var pixels = new int[bitmap.Width * bitmap.Height];
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                return pixels;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        private static Bitmap FromPixels(int[] pixels, int width, int height)
        {
            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return bitmap;
        }
    }
}
