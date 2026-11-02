using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StressExamSplitter
{
    public sealed class DualMarkerSlider : Control
    {
        private int maximum = 1000;
        private int lowerValue = 250;
        private int upperValue = 750;
        private bool lowerActive = true;
        private bool dragging;
        private const int SidePadding = 28;
        private const int TrackY = 62;
        public static readonly Color RestColor = Color.FromArgb(43, 138, 120);
        public static readonly Color ExerciseColor = Color.FromArgb(42, 104, 190);
        public static readonly Color RecoveryColor = Color.FromArgb(187, 123, 42);

        public DualMarkerSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Color.White;
            MinimumSize = new Size(240, 140);
            AccessibleRole = AccessibleRole.Slider;
            AccessibleName = UiText.Get("TimelineAccessible");
            AccessibleDescription = UiText.Get("TimelineHint");
        }

        public event EventHandler ValuesChanged;
        public int Maximum => maximum;
        public int LowerValue => lowerValue;
        public int UpperValue => upperValue;
        public int SmallChange { get; set; } = 1;
        public Func<int, string> FormatValue { get; set; } = value => value.ToString();

        public void SetRange(int maximumValue, int lower, int upper)
        {
            if (maximumValue < 3 || lower < 1 || lower >= upper || upper >= maximumValue)
                throw new ArgumentOutOfRangeException(nameof(lower));
            bool changed = maximum != maximumValue || lowerValue != lower || upperValue != upper;
            maximum = maximumValue;
            lowerValue = lower;
            upperValue = upper;
            Invalidate();
            if (changed) ValuesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void MoveLower(int value)
        {
            SetRange(maximum, Math.Max(1, Math.Min(upperValue - 1, value)), upperValue);
        }

        public void MoveUpper(int value)
        {
            SetRange(maximum, lowerValue, Math.Max(lowerValue + 1, Math.Min(maximum - 1, value)));
        }

        private int Pixel(int value) => SidePadding + (int)Math.Round(value * (double)Math.Max(1, Width - 2 * SidePadding) / maximum);
        private int ValueAt(int pixel) => (int)Math.Round(Math.Max(0, Math.Min(1,
            (pixel - SidePadding) / (double)Math.Max(1, Width - 2 * SidePadding))) * maximum);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int first = Pixel(lowerValue);
            int second = Pixel(upperValue);
            int end = Pixel(maximum);
            using (var rest = new SolidBrush(Enabled ? RestColor : Color.LightGray))
            using (var exercise = new SolidBrush(Enabled ? ExerciseColor : Color.Silver))
            using (var recovery = new SolidBrush(Enabled ? RecoveryColor : Color.LightGray))
            {
                graphics.FillRectangle(rest, SidePadding, TrackY, first - SidePadding, 18);
                graphics.FillRectangle(exercise, first, TrackY, second - first, 18);
                graphics.FillRectangle(recovery, second, TrackY, end - second, 18);
            }
            DrawMarker(graphics, first, true);
            DrawMarker(graphics, second, false);
            TextRenderer.DrawText(graphics, FormatValue(0), Font, new Rectangle(SidePadding - 8, 117, 150, 22),
                ForeColor, TextFormatFlags.Left | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(graphics, FormatValue(maximum), Font, new Rectangle(Width - SidePadding - 142, 117, 150, 22),
                ForeColor, TextFormatFlags.Right | TextFormatFlags.NoPadding);
        }

        private void DrawMarker(Graphics graphics, int x, bool lower)
        {
            Color color = Enabled ? ExerciseColor : Color.Gray;
            int handleY = lower ? TrackY - 13 : TrackY + 26;
            using (var pen = new Pen(color, 2))
            using (var brush = new SolidBrush(color))
            {
                graphics.DrawLine(pen, x, TrackY - 6, x, TrackY + 24);
                graphics.FillEllipse(brush, x - 8, handleY - 8, 16, 16);
            }
            int labelWidth = 210;
            int left = Math.Max(0, Math.Min(Width - labelWidth, x - labelWidth / 2));
            string text = UiText.Get(lower ? "StartMarker" : "EndMarker") + "  " + FormatValue(lower ? lowerValue : upperValue);
            TextRenderer.DrawText(graphics, text, Font, new Rectangle(left, lower ? 12 : 94, labelWidth, 22),
                color, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            if (Focused && lowerActive == lower)
                ControlPaint.DrawFocusRectangle(graphics, new Rectangle(x - 12, handleY - 12, 24, 24));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            int firstDistance = Math.Abs(e.X - Pixel(lowerValue));
            int secondDistance = Math.Abs(e.X - Pixel(upperValue));
            lowerActive = firstDistance == secondDistance ? e.Y < TrackY + 9 : firstDistance < secondDistance;
            dragging = true;
            Capture = true;
            MoveActive(ValueAt(e.X));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) MoveActive(ValueAt(e.X));
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left) { dragging = false; Capture = false; }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture) dragging = false;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            return key == Keys.Left || key == Keys.Right || key == Keys.Up || key == Keys.Down ||
                key == Keys.Home || key == Keys.End || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int current = lowerActive ? lowerValue : upperValue;
            int step = Math.Max(1, SmallChange) * (e.Shift ? 10 : 1);
            switch (e.KeyCode)
            {
                case Keys.Space: case Keys.Up: case Keys.Down: lowerActive = !lowerActive; Invalidate(); break;
                case Keys.Left: MoveActive(Math.Max(0, current - step)); break;
                case Keys.Right: MoveActive((int)Math.Min(maximum, (long)current + step)); break;
                case Keys.Home: MoveActive(0); break;
                case Keys.End: MoveActive(maximum); break;
                default: return;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        private void MoveActive(int value)
        {
            if (lowerActive) MoveLower(value);
            else MoveUpper(value);
            Invalidate();
        }
    }
}
