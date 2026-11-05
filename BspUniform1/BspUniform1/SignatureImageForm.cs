using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 编辑签名图片: crops a signature, removes its background and erases marks. Opened by the
    /// user form after a file is chosen and by its 编辑图片… button; the pictures and the image
    /// work are in SignatureEditSession.
    /// </summary>
    internal partial class SignatureImageForm : Form
    {
        // A smaller selection is taken for a slip of the mouse.
        private const int MinimumSelectionSide = 8;

        private readonly SignatureEditSession session;
        private Rectangle selection = Rectangle.Empty;
        private Point dragStart;
        private bool selecting;
        private bool erasing;
        private Point lastErase;
        private Point? hover;

        internal SignatureImageForm(Bitmap image)
        {
            session = new SignatureEditSession(image);
            InitializeComponent();
            imageBox.Image = session.Display;
            UpdateTools();
        }

        internal bool Edited => session.Edited;

        internal Bitmap CreateResult()
        {
            return session.CreateResult();
        }

        // The session replaces Display, disposing the old one, so the box lets go of it first.
        private void Change(Action action)
        {
            imageBox.Image = null;
            try
            {
                action();
            }
            finally
            {
                imageBox.Image = session.Display;
                UpdateTools();
            }
        }

        private void UpdateTools(string message = null)
        {
            bool erase = eraseTool.Checked;
            brushCaption.Enabled = erase;
            brushSize.Enabled = erase;
            applyCropButton.Enabled = !selection.IsEmpty;
            strengthCaption.Enabled = removeBackground.Checked;
            strength.Enabled = removeBackground.Checked;
            undoButton.Enabled = session.CanUndo;
            resetButton.Enabled = session.Edited;
            imageBox.Cursor = erase ? Cursors.Default : Cursors.Cross;
            hintLabel.Text = message ?? UserManagementResources.Get(erase ? "SignatureEraseHint" : "SignatureCropHint");
            sizeLabel.Text = string.Format(UserManagementResources.Get("SignatureSize"), session.Display.Width, session.Display.Height);
        }

        private Rectangle ImageArea()
        {
            return SignatureEditSession.ZoomRectangle(session.Display.Size, imageBox.ClientSize);
        }

        private Point ToImage(Point point)
        {
            Rectangle area = ImageArea();
            int x = (int)((point.X - area.X) * (long)session.Display.Width / Math.Max(1, area.Width));
            int y = (int)((point.Y - area.Y) * (long)session.Display.Height / Math.Max(1, area.Height));
            return new Point(Math.Max(0, Math.Min(session.Display.Width, x)), Math.Max(0, Math.Min(session.Display.Height, y)));
        }

        private Rectangle ToScreen(Rectangle rectangle)
        {
            Rectangle area = ImageArea();
            float scale = area.Width / (float)session.Display.Width;
            return Rectangle.Round(new RectangleF(area.X + rectangle.X * scale, area.Y + rectangle.Y * scale,
                rectangle.Width * scale, rectangle.Height * scale));
        }

        private int BrushDiameter()
        {
            float scale = ImageArea().Width / (float)session.Display.Width;
            return Math.Max(1, (int)Math.Round(brushSize.Value / Math.Max(0.001f, scale)));
        }

        private void imageBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            Point point = ToImage(e.Location);
            if (eraseTool.Checked)
            {
                erasing = true;
                lastErase = point;
                session.BeginErase();
                session.EraseLine(point, point, BrushDiameter());
                UpdateTools();
            }
            else
            {
                selecting = true;
                dragStart = point;
                selection = Rectangle.Empty;
            }
            imageBox.Invalidate();
        }

        private void imageBox_MouseMove(object sender, MouseEventArgs e)
        {
            hover = e.Location;
            Point point = ToImage(e.Location);
            if (erasing)
            {
                session.EraseLine(lastErase, point, BrushDiameter());
                lastErase = point;
            }
            else if (selecting)
            {
                selection = Rectangle.FromLTRB(Math.Min(dragStart.X, point.X), Math.Min(dragStart.Y, point.Y),
                    Math.Max(dragStart.X, point.X), Math.Max(dragStart.Y, point.Y));
            }
            imageBox.Invalidate();
        }

        private void imageBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            if (selecting && (selection.Width < MinimumSelectionSide || selection.Height < MinimumSelectionSide))
            {
                selection = Rectangle.Empty;
            }
            selecting = false;
            erasing = false;
            UpdateTools();
            imageBox.Invalidate();
        }

        private void imageBox_MouseLeave(object sender, EventArgs e)
        {
            hover = null;
            imageBox.Invalidate();
        }

        private void imageBox_Paint(object sender, PaintEventArgs e)
        {
            if (!selection.IsEmpty)
            {
                Rectangle area = ImageArea();
                Rectangle kept = ToScreen(selection);
                using (var outside = new Region(area))
                using (var shade = new SolidBrush(Color.FromArgb(120, 35, 49, 66)))
                using (var pen = new Pen(UserManagementStyle.Accent) { DashStyle = DashStyle.Dash })
                {
                    outside.Exclude(kept);
                    e.Graphics.FillRegion(shade, outside);
                    e.Graphics.DrawRectangle(pen, kept);
                }
            }
            if (eraseTool.Checked && hover.HasValue)
            {
                int size = brushSize.Value;
                using (var pen = new Pen(UserManagementStyle.Accent))
                {
                    e.Graphics.DrawEllipse(pen, hover.Value.X - size / 2, hover.Value.Y - size / 2, size, size);
                }
            }
        }

        private void tool_CheckedChanged(object sender, EventArgs e)
        {
            selection = Rectangle.Empty;
            UpdateTools();
            imageBox.Invalidate();
        }

        private void applyCropButton_Click(object sender, EventArgs e)
        {
            ApplySelection();
        }

        private void ApplySelection()
        {
            if (selection.IsEmpty)
            {
                return;
            }
            Rectangle area = selection;
            selection = Rectangle.Empty;
            Change(() => session.Crop(area));
        }

        private void autoCropButton_Click(object sender, EventArgs e)
        {
            selection = Rectangle.Empty;
            bool cropped = false;
            Change(() => cropped = session.AutoCrop());
            if (!cropped)
            {
                UpdateTools(UserManagementResources.Get("SignatureNoMargin"));
            }
        }

        private void removeBackground_CheckedChanged(object sender, EventArgs e)
        {
            ApplyBackgroundRemoval();
        }

        // The slider waits for a pause: removal takes a moment on a large photograph.
        private void strength_ValueChanged(object sender, EventArgs e)
        {
            strengthTimer.Stop();
            strengthTimer.Start();
        }

        private void strengthTimer_Tick(object sender, EventArgs e)
        {
            strengthTimer.Stop();
            ApplyBackgroundRemoval();
        }

        private void ApplyBackgroundRemoval()
        {
            Change(() => session.SetBackgroundRemoval(removeBackground.Checked ? strength.Value : 0));
        }

        private void undoButton_Click(object sender, EventArgs e)
        {
            selection = Rectangle.Empty;
            Change(session.Undo);
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            selection = Rectangle.Empty;
            strengthTimer.Stop();
            Change(session.Reset);
            // Unticking applies "off" to a session that is already off.
            removeBackground.Checked = false;
        }

        // A selection still on the picture is what the user meant to keep.
        private void okButton_Click(object sender, EventArgs e)
        {
            if (strengthTimer.Enabled)
            {
                strengthTimer.Stop();
                ApplyBackgroundRemoval();
            }
            ApplySelection();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
