using System;
using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1.AcdAnalysis
{
    public class HelpOverlayForm : Form
    {
        private readonly Panel _content;
        private readonly Label _lbl;
        private readonly LinkLabel _btnClose;

        private Control _anchor;
        private Form _ownerForm;
        private Point _offset;

        // Win32 样式常量
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int CS_DROPSHADOW = 0x00020000;

        public HelpOverlayForm(string text = "", int width = 320)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            //BackColor = System.Drawing.Color.Transparent; // 外层透明，仅内容 panel 可见
            // 不需要 TopMost，只要设置 Owner 即可保持在其之上；如需强制顶层可设 true。
            // TopMost = true;

            // 内容 panel（背景、边框、内边距）
            _content = new Panel
            {
                BackColor = SystemColors.Info,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10),
                Location = new Point(0, 0),
                AutoSize = true
            };

            // 帮助文本
            _lbl = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(width, 0),
                Text = text
            };

            // 关闭按钮（右上角）
            _btnClose = new LinkLabel
            {
                Text = "×",
                AutoSize = true,
                LinkBehavior = LinkBehavior.NeverUnderline,
                LinkColor = Color.DimGray,
                ActiveLinkColor = Color.DarkRed,
                VisitedLinkColor = Color.DimGray,
                BackColor = Color.Transparent
            };
            _btnClose.Click += (s, e) => Close();

            _content.Controls.Add(_lbl);
            Controls.Add(_content);

            // 初次布局
            Layout += (s, e) => RepositionCloseButton();

            // 鼠标拖拽移动（可选）
            _content.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) _dragOrigin = e.Location; };
            _content.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    var dx = e.X - _dragOrigin.X;
                    var dy = e.Y - _dragOrigin.Y;
                    Location = new Point(Location.X + dx, Location.Y + dy);
                }
            };
        }

        private Point _dragOrigin;

        // 不获取焦点显示，避免“打断”用户操作感
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW; // 非激活、工具窗体（不在Alt+Tab/任务栏）
                if (ClickThrough) cp.ExStyle |= WS_EX_TRANSPARENT; // 可选：点击穿透
                cp.ClassStyle |= CS_DROPSHADOW; // 阴影（部分系统/主题下生效）
                return cp;
            }
        }

        /// <summary>
        /// 是否允许鼠标点击穿透到下方窗口。默认 false。
        /// 注意：开启后浮层无法响应鼠标点击（例如关闭按钮）。
        /// </summary>
        public bool ClickThrough { get; set; } = false;

        /// <summary>
        /// 设置/更新帮助文本
        /// </summary>
        public string HelpText
        {
            get => _lbl.Text;
            set
            {
                _lbl.Text = value ?? string.Empty;
                _lbl.MaximumSize = new Size(_lbl.MaximumSize.Width, 0);
                _content.PerformLayout();
                RepositionCloseButton();
                AutoSizeToContent();
            }
        }

        /// <summary>
        /// 在锚点控件附近显示浮层
        /// </summary>
        public void ShowNear(Control anchor, Point offset, int width = 320)
        {
            if (anchor == null) throw new ArgumentNullException(nameof(anchor));
            _anchor = anchor;
            _ownerForm = anchor.FindForm();
            _offset = offset;

            Owner = _ownerForm;        // 成为“拥有窗体”，自动置于其前
            _lbl.MaximumSize = new Size(width, 0);

            var screen = anchor.PointToScreen(Point.Empty);
            var target = new Point(screen.X + offset.X, screen.Y + anchor.Height + offset.Y);

            AutoSizeToContent();
            Location = target;

            HookOwnerEvents(true);
            Show(); // 非模态
            BringToFront();
        }

        /// <summary>
        /// 在指定屏幕坐标处显示
        /// </summary>
        public void ShowAt(Form owner, Point screenLocation, int width = 320)
        {
            _ownerForm = owner ?? throw new ArgumentNullException(nameof(owner));
            Owner = _ownerForm;
            _lbl.MaximumSize = new Size(width, 0);

            AutoSizeToContent();
            Location = screenLocation;

            HookOwnerEvents(true);
            Show();
            BringToFront();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            HookOwnerEvents(false);
            base.OnFormClosed(e);
        }

        private void HookOwnerEvents(bool hook)
        {
            if (_ownerForm == null) return;
            if (hook)
            {
                _ownerForm.Move += Owner_MoveResize;
                _ownerForm.Resize += Owner_MoveResize;
                if (_anchor != null)
                {
                    _anchor.LocationChanged += Owner_MoveResize;
                    _anchor.SizeChanged += Owner_MoveResize;
                    _anchor.Disposed += (s, e) => { try { Close(); } catch { } };
                }
            }
            else
            {
                _ownerForm.Move -= Owner_MoveResize;
                _ownerForm.Resize -= Owner_MoveResize;
                if (_anchor != null)
                {
                    _anchor.LocationChanged -= Owner_MoveResize;
                    _anchor.SizeChanged -= Owner_MoveResize;
                }
            }
        }

        private void Owner_MoveResize(object sender, EventArgs e)
        {
            if (_anchor == null || _ownerForm == null || _ownerForm.IsDisposed) return;
            var screen = _anchor.PointToScreen(Point.Empty);
            var target = new Point(screen.X + _offset.X, screen.Y + _anchor.Height + _offset.Y);
            Location = target;
        }

        private void AutoSizeToContent()
        {
            // 内容自适应后，再设置窗体尺寸匹配内容（含边框）
            _content.PerformLayout();
            _content.Size = _content.PreferredSize;
            Size = _content.Size;
            RepositionCloseButton();
        }

        private void RepositionCloseButton()
        {
            if (!_content.Controls.Contains(_btnClose))
                _content.Controls.Add(_btnClose);

            // 放在右上角
            var x = _content.Width - _btnClose.Width - 6;
            var y = 4;
            _btnClose.Location = new Point(Math.Max(0, x), Math.Max(0, y));
            _btnClose.BringToFront();
        }
    }
}