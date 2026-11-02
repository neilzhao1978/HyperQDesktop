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

        internal static void StyleButton(Button button, bool primary = false)
        {
            button.AutoSize = true;
            button.MinimumSize = new Size(104, 36);
            button.Padding = new Padding(12, 4, 12, 4);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(210, 220, 231);
            button.BackColor = primary ? Accent : Color.White;
            button.ForeColor = primary ? Color.White : Text;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        internal static void SetPreview(PictureBox pictureBox, Image image)
        {
            Image previous = pictureBox.Image;
            pictureBox.Image = image;
            previous?.Dispose();
        }
    }
}
