using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BspUniform1.AcdAnalysis
{
    [DefaultEvent(nameof(ValueChanged))]
    public class TextTrackBar : UserControl
    {
        // Native trackbar kept for range/value/events and fallback
        private readonly TrackBar _track;

        // Label settings
        private string[] _textLabels = Array.Empty<string>();
        private int _labelMargin = 2;
        private int _extraPadding = 0;
        private Color _labelColor = Color.Black;
        private Font _labelFont;

        // Custom thumb/track rendering
        private bool _useCustomThumb = true; // bigger marker by default
        private int _thumbWidth = 18;
        private int _thumbHeight = 18;
        private int _trackThickness = 3;
        private int _trackPadding = 10; // left/right margin inside the control
        private Color _trackColor = Color.FromArgb(210, 210, 210);
        private Color _trackFillColor = Color.DodgerBlue;
        private Color _thumbColor = Color.DodgerBlue;
        private Color _tickColor = Color.FromArgb(140, 140, 140);
        private bool _isDragging;

        private const int WM_USER = 0x0400;
        private const int TBM_GETCHANNELRECT = WM_USER + 26;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref RECT lParam);

        public TextTrackBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.Selectable, true);

            _labelFont = base.Font;

            _track = new TrackBar
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 20,
                TickStyle = TickStyle.BottomRight
            };

            _track.ValueChanged += (sender, e) => { Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); };
            _track.Scroll += (sender, e) => Scroll?.Invoke(this, EventArgs.Empty);
            _track.Resize += (sender, e) => Invalidate();
            _track.SizeChanged += (sender, e) => Invalidate();

            Controls.Add(_track);

            // Compact overall height so labels stay visible under a GroupBox
            Height = _track.Height + MeasureLabelHeight() + _extraPadding + _labelMargin;

            UpdateNativeVisibility();
        }

        // Events
        [Category("Behavior")] public event EventHandler ValueChanged;
        [Category("Behavior")] public event EventHandler Scroll;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TrackBar InnerTrackBar => _track;

        // Labels
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public string[] TextLabels
        {
            get => _textLabels;
            set { _textLabels = value ?? Array.Empty<string>(); AdjustHeightForLabels(); Invalidate(); }
        }

        [Category("Appearance")]
        public Color LabelColor
        {
            get => _labelColor;
            set { _labelColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Font LabelFont
        {
            get => _labelFont;
            set { _labelFont = value ?? Font; AdjustHeightForLabels(); Invalidate(); }
        }

        [Category("Layout")]
        public int LabelMargin
        {
            get => _labelMargin;
            set { _labelMargin = Math.Max(0, value); AdjustHeightForLabels(); Invalidate(); }
        }

        [Category("Layout")]
        public int ExtraPadding
        {
            get => _extraPadding;
            set { _extraPadding = Math.Max(0, value); AdjustHeightForLabels(); Invalidate(); }
        }

        // Range/value passthrough
        [Category("Behavior")] public int Minimum { get => _track.Minimum; set { _track.Minimum = value; Invalidate(); } }
        [Category("Behavior")] public int Maximum { get => _track.Maximum; set { _track.Maximum = value; Invalidate(); } }
        [Category("Behavior")] public int Value { get => _track.Value; set { _track.Value = Math.Max(Minimum, Math.Min(Maximum, value)); Invalidate(); } }
        [Category("Behavior")] public int TickFrequency { get => _track.TickFrequency; set { _track.TickFrequency = Math.Max(1, value); Invalidate(); } }
        [Category("Appearance")] public TickStyle TickStyle { get => _track.TickStyle; set { _track.TickStyle = value; Invalidate(); } }
        [Category("Appearance")]
        public Orientation Orientation
        {
            get => _track.Orientation;
            set { _track.Orientation = value; AdjustHeightForLabels(); Invalidate(); }
        }
        [Category("Appearance")] public bool RightToLeftLayout { get => _track.RightToLeftLayout; set { _track.RightToLeftLayout = value; Invalidate(); } }

        // Custom-render properties
        [Category("Appearance")]
        [Description("Draw a custom track and thumb so the marker size can be changed.")]
        public bool UseCustomThumb
        {
            get => _useCustomThumb;
            set { _useCustomThumb = value; UpdateNativeVisibility(); Invalidate(); }
        }

        [Category("Appearance")] public int ThumbWidth { get => _thumbWidth; set { _thumbWidth = Math.Max(8, value); Invalidate(); } }
        [Category("Appearance")] public int ThumbHeight { get => _thumbHeight; set { _thumbHeight = Math.Max(8, value); Invalidate(); } }
        [Category("Appearance")] public int TrackThickness { get => _trackThickness; set { _trackThickness = Math.Max(2, value); Invalidate(); } }
        [Category("Layout")] public int TrackPadding { get => _trackPadding; set { _trackPadding = Math.Max(0, value); Invalidate(); } }

        [Category("Appearance")] public Color TrackColor { get => _trackColor; set { _trackColor = value; Invalidate(); } }
        [Category("Appearance")] public Color TrackFillColor { get => _trackFillColor; set { _trackFillColor = value; Invalidate(); } }
        [Category("Appearance")] public Color ThumbColor { get => _thumbColor; set { _thumbColor = value; Invalidate(); } }
        [Category("Appearance")] public Color TickColor { get => _tickColor; set { _tickColor = value; Invalidate(); } }

        private void UpdateNativeVisibility()
        {
            // When using custom thumb, hide the native control and let us handle input
            _track.Visible = !_useCustomThumb;
            _track.Enabled = !_useCustomThumb;
            _track.Height = _useCustomThumb ? 1 : 20; // keep minimal footprint when hidden
        }

        private void AdjustHeightForLabels()
        {
            var labelHeight = MeasureLabelHeight();
            int trackArea = _useCustomThumb ? Math.Max(_thumbHeight, 16) : _track.Height;
            Height = trackArea + labelHeight + _extraPadding + _labelMargin + 4;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_labelFont == null || _labelFont == base.Font) _labelFont = base.Font;
            AdjustHeightForLabels();
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_useCustomThumb && Orientation == Orientation.Horizontal)
            {
                DrawCustomTrackAndThumb(e.Graphics);
            }

            DrawLabels(e.Graphics);
        }

        private int MeasureLabelHeight()
        {
            if (_textLabels == null || _textLabels.Length == 0)
                return TextRenderer.MeasureText("X", _labelFont).Height;

            int maxH = 0;
            foreach (var s in _textLabels)
                maxH = Math.Max(maxH, TextRenderer.MeasureText(s ?? "", _labelFont).Height);
            return maxH;
        }

        // Compute the track rectangle used for custom rendering (horizontal only)
        private Rectangle GetCustomTrackRect()
        {
            int top = 2 + (Math.Max(_thumbHeight, 16) - _trackThickness) / 2;
            int left = _trackPadding + _thumbWidth / 2;
            int right = Width - _trackPadding - _thumbWidth / 2;
            int width = Math.Max(1, right - left);
            return new Rectangle(left, top, width, _trackThickness);
        }

        private void DrawCustomTrackAndThumb(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var trackRect = GetCustomTrackRect();

            // Track background
            using (var trackPen = new Pen(_trackColor, _trackThickness))
            {
                trackPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                trackPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(trackPen, trackRect.Left, trackRect.Top + trackRect.Height / 2, trackRect.Right, trackRect.Top + trackRect.Height / 2);
            }

            // Filled part up to current value
            float t = (Maximum > Minimum) ? (float)(Value - Minimum) / (Maximum - Minimum) : 0f;
            if (RightToLeftLayout) t = 1f - t;
            int cx = trackRect.Left + (int)Math.Round(t * trackRect.Width);

            using (var fillPen = new Pen(_trackFillColor, _trackThickness))
            {
                fillPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                fillPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(fillPen, trackRect.Left, trackRect.Top + trackRect.Height / 2, cx, trackRect.Top + trackRect.Height / 2);
            }

            // Ticks under the track at label positions
            if (_textLabels != null && _textLabels.Length > 1)
            {
                using (var tickPen = new Pen(_tickColor, 1))
                {
                    for (int i = 0; i < _textLabels.Length; i++)
                    {
                        float tt = (float)i / (_textLabels.Length - 1);
                        if (RightToLeftLayout) tt = 1f - tt;
                        int tx = trackRect.Left + (int)Math.Round(tt * trackRect.Width);
                        g.DrawLine(tickPen, tx, trackRect.Bottom + 2, tx, trackRect.Bottom + 6);
                    }
                }
            }

            // Thumb (rounded rectangle)
            var thumbRect = new Rectangle(cx - _thumbWidth / 2, trackRect.Top + trackRect.Height / 2 - _thumbHeight / 2, _thumbWidth, _thumbHeight);
            using (var thumbBrush = new SolidBrush(_thumbColor))
            using (var thumbPen = new Pen(Color.FromArgb(60, Color.Black)))
            {
                int radius = Math.Min(thumbRect.Width, thumbRect.Height) / 2;
                FillRoundedRect(g, thumbBrush, thumbRect, radius);
                DrawRoundedRect(g, thumbPen, thumbRect, radius);
            }
        }

        private void DrawLabels(Graphics g)
        {
            var labels = _textLabels;
            if (labels == null || labels.Length == 0)
                return;

            var flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            int y = GetLabelsTop();

            if (_useCustomThumb && Orientation == Orientation.Horizontal)
            {
                var trackRect = GetCustomTrackRect();
                for (int i = 0; i < labels.Length; i++)
                {
                    float t = (labels.Length == 1) ? 0f : (float)i / (labels.Length - 1);
                    if (RightToLeftLayout) t = 1f - t;
                    int cx = trackRect.Left + (int)Math.Round(t * trackRect.Width);

                    string text = labels[i] ?? "";
                    var size = TextRenderer.MeasureText(text, _labelFont, new Size(int.MaxValue, int.MaxValue), flags);
                    var rect = new Rectangle(cx - size.Width / 2, y, size.Width, size.Height);
                    TextRenderer.DrawText(g, text, _labelFont, rect, _labelColor, flags | TextFormatFlags.HorizontalCenter);
                }
                return;
            }

            // Fallback: align to native channel rect
            var rc = new RECT();
            if (_track.IsHandleCreated) SendMessage(_track.Handle, TBM_GETCHANNELRECT, IntPtr.Zero, ref rc);
            var channel = Rectangle.FromLTRB(rc.Left, rc.Top, rc.Right, rc.Bottom);
            if (channel.Width <= 0)
            {
                int left = 6, right = Width - 6;
                for (int i = 0; i < labels.Length; i++)
                {
                    float t = (labels.Length == 1) ? 0f : (float)i / (labels.Length - 1);
                    int cx = left + (int)Math.Round(t * (right - left));
                    var text = labels[i] ?? "";
                    var size = TextRenderer.MeasureText(text, _labelFont, new Size(int.MaxValue, int.MaxValue), flags);
                    TextRenderer.DrawText(g, text, _labelFont, new Rectangle(cx - size.Width / 2, y, size.Width, size.Height), _labelColor, flags);
                }
            }
            else
            {
                var tl = _track.PointToScreen(new Point(channel.Left, channel.Top));
                tl = PointToClient(tl);
                var br = _track.PointToScreen(new Point(channel.Right, channel.Bottom));
                br = PointToClient(br);
                var ch = Rectangle.FromLTRB(tl.X, tl.Y, br.X, br.Y);

                for (int i = 0; i < labels.Length; i++)
                {
                    float t = (labels.Length == 1) ? 0f : (float)i / (labels.Length - 1);
                    if (RightToLeftLayout) t = 1f - t;
                    int cx = ch.Left + (int)Math.Round(t * ch.Width);

                    string text = labels[i] ?? "";
                    var size = TextRenderer.MeasureText(text, _labelFont, new Size(int.MaxValue, int.MaxValue), flags);
                    var rect = new Rectangle(cx - size.Width / 2, y, size.Width, size.Height);
                    TextRenderer.DrawText(g, text, _labelFont, rect, _labelColor, flags | TextFormatFlags.HorizontalCenter);
                }
            }
        }

        [Browsable(false)]
        public int CurrentLabelIndex
        {
            get
            {
                if (_textLabels == null || _textLabels.Length == 0) return -1;
                if (Maximum <= Minimum) return 0;

                // Normalize value to 0..1
                float t = (float)(Value - Minimum) / (Maximum - Minimum);

                // If RightToLeftLayout is on, labels are drawn reversed
                if (RightToLeftLayout) t = 1f - t;

                // Map to nearest label index
                int idx = (int)Math.Round(t * (_textLabels.Length - 1));
                if (idx < 0) idx = 0;
                if (idx >= _textLabels.Length) idx = _textLabels.Length - 1;
                return idx;
            }
            set
            {
                SetValueByLabelIndex(value);
            }
        }

        // Get or set the currently selected label text
        [Browsable(false)]
        public string CurrentLabel
        {
            get
            {
                int idx = CurrentLabelIndex;
                if (_textLabels == null || _textLabels.Length == 0 || idx < 0) return null;
                return _textLabels[idx];
            }
            set
            {
                if (value == null || _textLabels == null) return;
                int idx = IndexOfLabel(value);
                if (idx >= 0) SetValueByLabelIndex(idx);
            }
        }

        // Public helper: select by label text, case-insensitive
        public bool TrySelectLabel(string label)
        {
            int idx = IndexOfLabel(label);
            if (idx < 0) return false;
            SetValueByLabelIndex(idx);
            return true;
        }

        // --- private helpers ---

        private void SetValueByLabelIndex(int idx)
        {
            if (_textLabels == null || _textLabels.Length == 0) return;

            if (idx < 0) idx = 0;
            if (idx > _textLabels.Length - 1) idx = _textLabels.Length - 1;

            if (Maximum <= Minimum)
            {
                Value = Minimum;
                return;
            }

            float t = (_textLabels.Length == 1) ? 0f : (float)idx / (_textLabels.Length - 1);
            if (RightToLeftLayout) t = 1f - t;

            int newValue = Minimum + (int)Math.Round(t * (Maximum - Minimum));
            Value = newValue;
        }

        private int IndexOfLabel(string label)
        {
            if (label == null || _textLabels == null) return -1;
            for (int i = 0; i < _textLabels.Length; i++)
            {
                if (string.Equals(_textLabels[i], label, StringComparison.CurrentCultureIgnoreCase))
                    return i;
            }
            return -1;
        }
        private int GetLabelsTop()
        {
            if (_useCustomThumb)
            {
                var trackRect = GetCustomTrackRect();
                return trackRect.Bottom + _labelMargin + _extraPadding;
            }
            return _track.Bottom + _labelMargin + _extraPadding;
        }

        // Mouse/keyboard input for custom rendering
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!_useCustomThumb || Orientation != Orientation.Horizontal) return;
            Focus();
            _isDragging = true;
            SetValueFromPoint(e.Location);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_useCustomThumb || Orientation != Orientation.Horizontal) return;
            if (_isDragging) SetValueFromPoint(e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isDragging = false;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                    return true;
                default:
                    return base.IsInputKey(keyData);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!_useCustomThumb) return;

            int step = Math.Max(1, TickFrequency);
            switch (e.KeyCode)
            {
                case Keys.Left:
                    Value += RightToLeftLayout ? step : -step; e.Handled = true; break;
                case Keys.Right:
                    Value += RightToLeftLayout ? -step : step; e.Handled = true; break;
                case Keys.Home:
                    Value = Minimum; e.Handled = true; break;
                case Keys.End:
                    Value = Maximum; e.Handled = true; break;
                case Keys.PageDown:
                    Value += RightToLeftLayout ? step * 5 : -step * 5; e.Handled = true; break;
                case Keys.PageUp:
                    Value += RightToLeftLayout ? -step * 5 : step * 5; e.Handled = true; break;
            }
        }

        private void SetValueFromPoint(Point p)
        {
            var trackRect = GetCustomTrackRect();
            int x = Math.Max(trackRect.Left, Math.Min(trackRect.Right, p.X));
            float t = (trackRect.Width == 0) ? 0f : (float)(x - trackRect.Left) / trackRect.Width;
            if (RightToLeftLayout) t = 1f - t;

            int newValue = Minimum + (int)Math.Round(t * (Maximum - Minimum));
            if (newValue != Value)
                Value = newValue;
        }

        // Helpers to draw rounded rectangles
        private static void FillRoundedRect(Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using (var path = RoundedRect(rect, radius))
            {
                g.FillPath(brush, path);
            }
        }
        private static void DrawRoundedRect(Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using (var path = RoundedRect(rect, radius))
            {
                g.DrawPath(pen, path);
            }
        }
        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            if (d > 0)
            {
                path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
                path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
                path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
            }
            else
            {
                path.AddRectangle(bounds);
            }
            return path;
        }
    }
}