using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    internal static class UserManagementStyle
    {
        internal static readonly Color Background = Color.FromArgb(244, 247, 251);
        internal static readonly Color Accent = Color.FromArgb(36, 92, 151);
        internal static readonly Color Text = Color.FromArgb(35, 49, 66);
        internal static readonly Color Muted = Color.FromArgb(99, 115, 134);
        private static readonly Color AccentDisabled = Color.FromArgb(150, 175, 202);

        internal static void StyleButton(Button button, bool primary = false)
        {
            button.AutoSize = true;
            button.MinimumSize = new Size(104, 36);
            button.Padding = new Padding(12, 4, 12, 4);
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            ApplyButtonColors(button, primary);
            if (primary)
            {
                // A disabled primary button (保存修改 before anything is selected) turns a paler
                // blue. Windows draws a disabled caption in grey, which is unreadable on blue,
                // so the caption is drawn over in white.
                button.EnabledChanged += (sender, e) => ApplyButtonColors(button, true);
                button.Paint += (sender, e) =>
                {
                    if (!button.Enabled)
                    {
                        Rectangle inner = Rectangle.Inflate(button.ClientRectangle, -1, -1);
                        using (var brush = new SolidBrush(AccentDisabled))
                        {
                            e.Graphics.FillRectangle(brush, inner);
                        }
                        TextRenderer.DrawText(e.Graphics, button.Text, button.Font, inner, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    }
                };
            }
        }

        private static void ApplyButtonColors(Button button, bool primary)
        {
            Color back = !primary ? Color.White : button.Enabled ? Accent : AccentDisabled;
            button.FlatAppearance.BorderColor = primary ? back : Color.FromArgb(210, 220, 231);
            button.BackColor = back;
            button.ForeColor = primary ? Color.White : Text;
        }

        // The column header keeps its own colours when it is selected: with the grid's
        // SelectionMode, clicking a header (or the first cell) painted it in the system
        // highlight blue, with the grey header text on top.
        internal static void StyleGridHeader(DataGridView grid)
        {
            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = Background;
            header.ForeColor = Muted;
            header.SelectionBackColor = Background;
            header.SelectionForeColor = Muted;
        }

        internal static void SetPreview(PictureBox pictureBox, Image image)
        {
            Image previous = pictureBox.Image;
            pictureBox.Image = image;
            previous?.Dispose();
        }
    }
}
