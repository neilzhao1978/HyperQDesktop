using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// The 操作人员签名 box of the WH forms (MedicalAnalysisFormWH, RestMedicalAnalysisFormWH): a
    /// 选择操作人员 button that lists the launcher's users (LauncherUsers), the picked user's
    /// signature as the report prints it, and a status line. The name lives in the form's
    /// 操作人员 exam-information box (read-only on the form; filled here, from 保存 or from a
    /// saved report), so it is saved and printed like any other field; the signature goes to
    /// the report data through <c>setSignature</c>. The same file is in both print plugins.
    /// </summary>
    internal sealed class OperatorPicker
    {
        private readonly TextBox _operatorBox;
        private readonly string _caption;
        private readonly Action<byte[]> _setSignature;
        private readonly List<LauncherUsers.User> _users;

        public PictureBox Picture { get; private set; }
        public Button SelectButton { get; private set; }
        public Label Status { get; private set; }

        public OperatorPicker(TextBox operatorBox, string caption, Action<byte[]> setSignature)
        {
            _operatorBox = operatorBox;
            _caption = caption;
            _setSignature = setSignature;
            _users = LauncherUsers.Load();

            Picture = new PictureBox
            {
                Name = "picOperatorSignature",
                Height = 56,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(0, 4, 0, 0)
            };
            SelectButton = new Button { Name = "btnSelectOperator", Text = "选择" + caption };
            PrintFormStyle.StyleButton(SelectButton);
            SelectButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            SelectButton.Margin = new Padding(0, 6, 0, 0);
            SelectButton.Click += SelectButton_Click;
            Status = new Label
            {
                AutoSize = true,
                ForeColor = PrintFormStyle.Muted,
                Margin = new Padding(0, 4, 0, 0)
            };

            _operatorBox.TextChanged += (s, e) => Sync();
            Picture.Disposed += (s, e) => Picture.Image?.Dispose();
        }

        // The users under the button; the current one ticked. 不选择 clears the choice.
        private void SelectButton_Click(object sender, EventArgs e)
        {
            string current = CurrentName;
            ContextMenuStrip menu = new ContextMenuStrip();
            if (_users.Count == 0)
            {
                menu.Items.Add(new ToolStripMenuItem("（启动程序中没有用户）") { Enabled = false });
            }
            foreach (LauncherUsers.User user in _users)
            {
                string name = user.Name;
                ToolStripMenuItem item = new ToolStripMenuItem(user.Signature == null ? name + "（无签名图片）" : name)
                {
                    Checked = name == current
                };
                item.Click += (s, args) => _operatorBox.Text = name;
                menu.Items.Add(item);
            }
            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem none = new ToolStripMenuItem("不选择") { Enabled = current.Length > 0 };
            none.Click += (s, args) => _operatorBox.Text = string.Empty;
            menu.Items.Add(none);
            menu.Closed += (s, args) => menu.BeginInvoke((Action)menu.Dispose);
            menu.Show(SelectButton, new Point(0, SelectButton.Height));
        }

        private string CurrentName => (_operatorBox.Text ?? string.Empty).Trim();

        /// <summary>The signature and status after the name; also after the report data was replaced.</summary>
        public void Sync()
        {
            string name = CurrentName;
            LauncherUsers.User user = name.Length == 0 ? null : _users.Find(u => u.Name == name);
            _setSignature(user?.Signature);

            Image previous = Picture.Image;
            Picture.Image = CreateImage(user?.Signature);
            previous?.Dispose();
            if (name.Length == 0)
            {
                Status.Text = "请选择" + _caption;
            }
            else if (Picture.Image == null)
            {
                // Not a launcher user (any more), or one without a signature image.
                Status.Text = _caption + "：" + name + "（未设置签名图片，报告印姓名）";
            }
            else
            {
                Status.Text = _caption + "：" + name + "，签名印在" + _caption + "处";
            }
        }

        private static Image CreateImage(byte[] bytes)
        {
            if (bytes == null) return null;
            try
            {
                using (MemoryStream stream = new MemoryStream(bytes, false))
                using (Image picture = Image.FromStream(stream))
                {
                    return new Bitmap(picture);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
