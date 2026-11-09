using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// 我的签名: the chosen picture with a frame around the signature, and under it the cut-out on
    /// a checkerboard, as it will be stored. Opened by the user form after a file is chosen and by
    /// its 编辑图片… button; the pictures and the image work are in SignatureEditSession.
    /// </summary>
    internal partial class SignatureImageForm : Form
    {
        private enum DragKind { None, MoveFrame, SizeFrame, Erase }

        // How close to a corner of the frame counts as taking that corner, on the screen.
        private const int CornerReach = 9;
        private const int CornerSize = 8;
        private const int PreviewMargin = 12;

        private SignatureEditSession session;
        private bool replaced;
        private DragKind drag = DragKind.None;
        private Point dragStart;
        private Rectangle frameAtStart;
        private Point anchor;
        private Point lastErase;
        private Point? hover;

        internal SignatureImageForm(Bitmap image)
        {
            session = new SignatureEditSession(image);
            InitializeComponent();
            imageBox.Image = session.Photo;
            UpdateTools();
        }

        internal bool Edited => replaced || session.Edited;

        internal Bitmap CreateResult()
        {
            return session.CreateResult();
        }

        /// <summary>
        /// Asks for a picture; null when cancelled. An unusable file gets a message and leaves the
        /// file dialog open, because FileOk runs before the dialog accepts a choice.
        /// </summary>
        internal static Bitmap ChooseFile(IWin32Window owner)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = UserManagementResources.Get("ImageDialogTitle");
                dialog.Filter = UserManagementResources.Get("ImageFilter");
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                dialog.RestoreDirectory = true;
                Bitmap image = null;
                dialog.FileOk += delegate(object sender, CancelEventArgs args)
                {
                    try
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        image?.Dispose();
                        image = UserImageStore.LoadEditable(dialog.FileName);
                    }
                    catch (Exception ex) when (AddUpdateUserForm.IsImageException(ex))
                    {
                        image = null;
                        args.Cancel = true;
                        MessageBox.Show(owner, string.Format(UserManagementResources.Get("ImageReadFailed"), ex.Message),
                            dialog.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                    }
                };
                if (dialog.ShowDialog(owner) == DialogResult.OK)
                {
                    return image;
                }
                image?.Dispose();
                return null;
            }
        }

        private void UpdateTools()
        {
            bool erase = eraseTool.Checked;
            brushCaption.Enabled = erase;
            brushSize.Enabled = erase;
            undoButton.Enabled = session.CanUndo;
            resetButton.Enabled = session.Edited;
            hintLabel.Text = UserManagementResources.Get(erase ? "SignatureEraseHint" : "SignatureFrameHint");
        }

        private void RedrawPictures()
        {
            imageBox.Invalidate();
            previewBox.Invalidate();
        }

        private Rectangle ImageArea()
        {
            return SignatureEditSession.ZoomRectangle(session.Photo.Size, imageBox.ClientSize);
        }

        private Point ToImage(Point point)
        {
            Rectangle area = ImageArea();
            int x = (int)((point.X - area.X) * (long)session.Photo.Width / Math.Max(1, area.Width));
            int y = (int)((point.Y - area.Y) * (long)session.Photo.Height / Math.Max(1, area.Height));
            return new Point(Math.Max(0, Math.Min(session.Photo.Width, x)), Math.Max(0, Math.Min(session.Photo.Height, y)));
        }

        private Rectangle ToScreen(Rectangle rectangle)
        {
            Rectangle area = ImageArea();
            float scale = area.Width / (float)session.Photo.Width;
            return Rectangle.Round(new RectangleF(area.X + rectangle.X * scale, area.Y + rectangle.Y * scale,
                rectangle.Width * scale, rectangle.Height * scale));
        }

        private int BrushDiameter()
        {
            float scale = ImageArea().Width / (float)session.Photo.Width;
            return Math.Max(1, (int)Math.Round(brushSize.Value / Math.Max(0.001f, scale)));
        }

        // Top left, top right, bottom right, bottom left: the opposite of corner i is (i + 2) % 4.
        private static Point[] Corners(Rectangle rectangle)
        {
            return new[]
            {
                new Point(rectangle.Left, rectangle.Top), new Point(rectangle.Right, rectangle.Top),
                new Point(rectangle.Right, rectangle.Bottom), new Point(rectangle.Left, rectangle.Bottom)
            };
        }

        private int CornerAt(Point mouse)
        {
            Point[] corners = Corners(ToScreen(session.Frame));
            for (int i = 0; i < corners.Length; i++)
            {
                if (Math.Abs(mouse.X - corners[i].X) <= CornerReach && Math.Abs(mouse.Y - corners[i].Y) <= CornerReach)
                {
                    return i;
                }
            }
            return -1;
        }

        private void UpdateCursor(Point mouse)
        {
            if (eraseTool.Checked)
            {
                imageBox.Cursor = Cursors.Default;
                return;
            }
            int corner = CornerAt(mouse);
            imageBox.Cursor = corner >= 0 ? (corner % 2 == 0 ? Cursors.SizeNWSE : Cursors.SizeNESW)
                : ToScreen(session.Frame).Contains(mouse) ? Cursors.SizeAll : Cursors.Cross;
        }

        private void imageBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            Point point = ToImage(e.Location);
            int corner = CornerAt(e.Location);
            if (eraseTool.Checked)
            {
                drag = DragKind.Erase;
                lastErase = point;
                session.BeginErase();
                session.EraseLine(point, point, BrushDiameter());
                UpdateTools();
            }
            else if (corner >= 0)
            {
                drag = DragKind.SizeFrame;
                anchor = Corners(session.Frame)[(corner + 2) % 4];
            }
            else if (ToScreen(session.Frame).Contains(e.Location))
            {
                drag = DragKind.MoveFrame;
                dragStart = point;
                frameAtStart = session.Frame;
            }
            else
            {
                // A new frame, from here. The old one stays until the new one has some size.
                drag = DragKind.SizeFrame;
                anchor = point;
            }
            RedrawPictures();
        }

        private void imageBox_MouseMove(object sender, MouseEventArgs e)
        {
            hover = e.Location;
            Point point = ToImage(e.Location);
            switch (drag)
            {
                case DragKind.Erase:
                    session.EraseLine(lastErase, point, BrushDiameter());
                    lastErase = point;
                    previewBox.Invalidate();
                    break;
                case DragKind.MoveFrame:
                    int x = Math.Max(0, Math.Min(session.Photo.Width - frameAtStart.Width, frameAtStart.X + point.X - dragStart.X));
                    int y = Math.Max(0, Math.Min(session.Photo.Height - frameAtStart.Height, frameAtStart.Y + point.Y - dragStart.Y));
                    session.SetFrame(new Rectangle(x, y, frameAtStart.Width, frameAtStart.Height));
                    previewBox.Invalidate();
                    break;
                case DragKind.SizeFrame:
                    session.SetFrame(Rectangle.FromLTRB(Math.Min(anchor.X, point.X), Math.Min(anchor.Y, point.Y),
                        Math.Max(anchor.X, point.X), Math.Max(anchor.Y, point.Y)));
                    previewBox.Invalidate();
                    break;
                default:
                    UpdateCursor(e.Location);
                    break;
            }
            imageBox.Invalidate();
        }

        private void imageBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            drag = DragKind.None;
            UpdateTools();
            UpdateCursor(e.Location);
            RedrawPictures();
        }

        private void imageBox_MouseLeave(object sender, EventArgs e)
        {
            hover = null;
            imageBox.Invalidate();
        }

        private void imageBox_Paint(object sender, PaintEventArgs e)
        {
            Rectangle area = ImageArea();
            Rectangle frame = ToScreen(session.Frame);
            using (var outside = new Region(area))
            using (var shade = new SolidBrush(Color.FromArgb(90, 35, 49, 66)))
            using (var pen = new Pen(UserManagementStyle.Accent, 2))
            using (var fill = new SolidBrush(UserManagementStyle.Accent))
            {
                outside.Exclude(frame);
                e.Graphics.FillRegion(shade, outside);
                e.Graphics.DrawRectangle(pen, frame);
                if (!eraseTool.Checked)
                {
                    foreach (Point corner in Corners(frame))
                    {
                        e.Graphics.FillRectangle(fill, corner.X - CornerSize / 2, corner.Y - CornerSize / 2, CornerSize, CornerSize);
                    }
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

        private void previewBox_Paint(object sender, PaintEventArgs e)
        {
            using (var checker = new HatchBrush(HatchStyle.LargeCheckerBoard, Color.FromArgb(232, 238, 245), Color.White))
            {
                e.Graphics.FillRectangle(checker, previewBox.ClientRectangle);
            }
            Rectangle inner = Rectangle.Inflate(previewBox.ClientRectangle, -PreviewMargin, -PreviewMargin);
            if (inner.Width <= 0 || inner.Height <= 0)
            {
                return;
            }
            Rectangle frame = session.Frame;
            Rectangle target = SignatureEditSession.ZoomRectangle(frame.Size, inner.Size);
            target.Offset(inner.Location);
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.DrawImage(session.Cutout, target, frame, GraphicsUnit.Pixel);
        }

        private void eraseTool_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTools();
            imageBox.Cursor = eraseTool.Checked ? Cursors.Default : Cursors.Cross;
            imageBox.Invalidate();
        }

        // The slider waits for a pause: the cut-out takes a moment on a large photograph.
        private void strength_ValueChanged(object sender, EventArgs e)
        {
            strengthTimer.Stop();
            strengthTimer.Start();
        }

        private void strengthTimer_Tick(object sender, EventArgs e)
        {
            ApplyStrength();
        }

        private void ApplyStrength()
        {
            strengthTimer.Stop();
            session.SetStrength(strength.Value);
            UpdateTools();
            RedrawPictures();
        }

        private void ShowSessionState()
        {
            strength.Value = session.Strength;
            strengthTimer.Stop();
            UpdateTools();
            RedrawPictures();
        }

        private void replaceButton_Click(object sender, EventArgs e)
        {
            using (Bitmap image = ChooseFile(this))
            {
                if (image == null)
                {
                    return;
                }
                SignatureEditSession previous = session;
                session = new SignatureEditSession(image);
                imageBox.Image = session.Photo;
                previous.Dispose();
            }
            replaced = true;
            eraseTool.Checked = false;
            ShowSessionState();
        }

        private void undoButton_Click(object sender, EventArgs e)
        {
            session.Undo();
            ShowSessionState();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            session.Reset();
            ShowSessionState();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (strengthTimer.Enabled)
            {
                ApplyStrength();
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
