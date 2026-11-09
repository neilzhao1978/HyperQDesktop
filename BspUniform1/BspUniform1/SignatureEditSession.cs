using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace BspUniform1
{
    /// <summary>
    /// The pictures behind the signature editor (SignatureImageForm), without any UI.
    /// Photo is the chosen picture with the erased parts white; Cutout is the same size with the
    /// paper transparent and the ink kept; Frame is the part that becomes the signature.
    /// The source is never painted on: erasing goes into a separate mask, because white marks
    /// in the source would raise the paper brightness estimated around them.
    /// </summary>
    internal sealed class SignatureEditSession : IDisposable
    {
        internal const int DefaultStrength = 25;
        internal const int MinimumFrameSide = 8;
        // A full-size copy per step; the launcher is a 32-bit process.
        private const int MaximumUndoSteps = 5;
        // Rows and columns with fewer ink pixels than this are specks, not signature.
        private const int MinimumInkPixels = 2;
        private const int MinimumInkAlpha = 128;
        private const int MinimumInkMargin = 4;
        // White, so that scaling the PNG leaves no dark fringe around the strokes.
        private const int TransparentPixel = 0x00FFFFFF;

        private readonly Bitmap source;
        private readonly List<Bitmap> undoSteps = new List<Bitmap>();
        private readonly Rectangle initialFrame;
        // White where erased, transparent elsewhere.
        private Bitmap erased;
        private bool undoStepsDropped;

        internal SignatureEditSession(Bitmap image)
        {
            source = ToArgb(image);
            erased = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
            Photo = ToArgb(source);
            Cutout = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
            Strength = DefaultStrength;
            Refresh();
            initialFrame = FindFrame();
            Frame = initialFrame;
        }

        // Both stay the same objects for the whole session, so a PictureBox can keep showing them.
        internal Bitmap Photo { get; }

        internal Bitmap Cutout { get; }

        internal Rectangle Frame { get; private set; }

        internal int Strength { get; private set; }

        internal bool CanUndo => undoSteps.Count > 0;

        internal bool Edited => undoSteps.Count > 0 || undoStepsDropped || Strength != DefaultStrength || Frame != initialFrame;

        /// <summary>1 keeps the most ink, 100 removes the most background.</summary>
        internal void SetStrength(int value)
        {
            value = Math.Max(1, Math.Min(100, value));
            if (value != Strength)
            {
                Strength = value;
                Refresh();
            }
        }

        /// <summary>A frame smaller than MinimumFrameSide is ignored: it is a slip of the mouse.</summary>
        internal void SetFrame(Rectangle area)
        {
            area.Intersect(new Rectangle(0, 0, source.Width, source.Height));
            if (area.Width >= Math.Min(MinimumFrameSide, source.Width) && area.Height >= Math.Min(MinimumFrameSide, source.Height))
            {
                Frame = area;
            }
        }

        /// <summary>Call once per stroke, before its first EraseLine: one stroke is one undo step.</summary>
        internal void BeginErase()
        {
            undoSteps.Add(new Bitmap(erased));
            if (undoSteps.Count > MaximumUndoSteps)
            {
                undoSteps[0].Dispose();
                undoSteps.RemoveAt(0);
                undoStepsDropped = true;
            }
        }

        // Painted on all three pictures: a stroke must not redo the cut-out at every mouse move.
        internal void EraseLine(Point from, Point to, int diameter)
        {
            PaintStroke(erased, Color.White, from, to, diameter);
            PaintStroke(Photo, Color.White, from, to, diameter);
            PaintStroke(Cutout, Color.FromArgb(0, 255, 255, 255), from, to, diameter);
        }

        internal void Undo()
        {
            if (undoSteps.Count == 0)
            {
                return;
            }
            int last = undoSteps.Count - 1;
            erased.Dispose();
            erased = undoSteps[last];
            undoSteps.RemoveAt(last);
            Refresh();
        }

        internal void Reset()
        {
            ClearUndo();
            undoStepsDropped = false;
            Strength = DefaultStrength;
            Frame = initialFrame;
            using (Graphics graphics = Graphics.FromImage(erased))
            {
                graphics.Clear(Color.Transparent);
            }
            Refresh();
        }

        /// <summary>The framed part of the cut-out.</summary>
        internal Bitmap CreateResult()
        {
            return Cutout.Clone(Frame, PixelFormat.Format32bppArgb);
        }

        public void Dispose()
        {
            ClearUndo();
            source.Dispose();
            erased.Dispose();
            Photo.Dispose();
            Cutout.Dispose();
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
        /// Makes the paper transparent and keeps the ink. The paper's brightness is estimated per
        /// part of the image, so the shadows and uneven light of a photographed signature go too.
        /// A pixel counts as ink by how much darker it is than the paper around it; that is its
        /// opacity, and its colour is what is left after taking the paper out.
        /// </summary>
        internal static int[] CutOut(int[] pixels, int width, int height, int value)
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
                    if (ink <= 0)
                    {
                        result[y * width + x] = TransparentPixel;
                        continue;
                    }
                    ink = ink >= 1 ? 1 : ink * ink * (3 - 2 * ink);
                    float gain = 255f / background;
                    result[y * width + x] = ((int)(ink * 255 + 0.5f) << 24)
                        | (InkChannel((pixel >> 16) & 0xFF, gain, ink) << 16)
                        | (InkChannel((pixel >> 8) & 0xFF, gain, ink) << 8)
                        | InkChannel(pixel & 0xFF, gain, ink);
                }
            }
            return result;
        }

        /// <summary>The bounds of the opaque part of a cut-out.</summary>
        internal static bool FindInk(int[] pixels, int width, int height, out Rectangle ink)
        {
            var columnCounts = new int[width];
            var rowCounts = new int[height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (((pixels[y * width + x] >> 24) & 0xFF) >= MinimumInkAlpha)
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

        // The first frame: around the signature with a small margin, else the whole picture.
        private Rectangle FindFrame()
        {
            var whole = new Rectangle(0, 0, source.Width, source.Height);
            Rectangle ink;
            if (!FindInk(ReadPixels(Cutout), source.Width, source.Height, out ink))
            {
                return whole;
            }
            int margin = Math.Max(MinimumInkMargin, ink.Height / 10);
            ink.Inflate(margin, margin);
            ink.Intersect(whole);
            return ink;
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

        // The pixel is ink over white paper, by the share ink, once the paper is brought to white;
        // this solves that for the ink's own colour.
        private static int InkChannel(int channel, float gain, float ink)
        {
            float value = (Math.Min(255, channel * gain) - 255 * (1 - ink)) / ink;
            return value <= 0 ? 0 : value >= 255 ? 255 : (int)(value + 0.5f);
        }

        private static int Luminance(int pixel)
        {
            return (299 * ((pixel >> 16) & 0xFF) + 587 * ((pixel >> 8) & 0xFF) + 114 * (pixel & 0xFF)) / 1000;
        }

        private void Refresh()
        {
            var area = new Rectangle(0, 0, source.Width, source.Height);
            using (Graphics graphics = Graphics.FromImage(Photo))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.DrawImage(source, area);
                graphics.CompositingMode = CompositingMode.SourceOver;
                graphics.DrawImage(erased, area);
            }

            int[] pixels = CutOut(ReadPixels(source), source.Width, source.Height, Strength);
            int[] mask = ReadPixels(erased);
            for (int i = 0; i < pixels.Length; i++)
            {
                if (((mask[i] >> 24) & 0xFF) != 0)
                {
                    pixels[i] = TransparentPixel;
                }
            }
            WritePixels(Cutout, pixels);
        }

        private void ClearUndo()
        {
            foreach (Bitmap step in undoSteps)
            {
                step.Dispose();
            }
            undoSteps.Clear();
        }

        // No smoothing and replacing what is there: the mask stays all or nothing, and a
        // transparent colour really clears the cut-out.
        private static void PaintStroke(Bitmap bitmap, Color color, Point from, Point to, int diameter)
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(color, diameter) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(color))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.SmoothingMode = SmoothingMode.None;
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

        private static void WritePixels(Bitmap bitmap, int[] pixels)
        {
            var area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData data = bitmap.LockBits(area, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }
    }
}
