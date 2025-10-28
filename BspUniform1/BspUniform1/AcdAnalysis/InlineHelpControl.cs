using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace BspUniform1.AcdAnalysis
{
    /// <summary>
    /// 可折叠的内联帮助控件（避免弹窗）。
    /// 用法：
    ///   var help = new InlineHelpControl { Dock = DockStyle.Top, HelpText = "这里是帮助内容..." };
    ///   this.Controls.Add(help);
    /// </summary>
    public class InlineHelpControl : UserControl
    {
        private readonly LinkLabel _linkToggle;
        private readonly Panel _contentPanel;
        private readonly Label _lblHelp;

        private bool _expanded;

        public InlineHelpControl()
        {
            // 控件基础设置
            this.AutoSize = true;                  // 根据内容自适应高度
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.Padding = new Padding(0);
            this.Margin = new Padding(0);

            // 顶部切换链接
            _linkToggle = new LinkLabel
            {
                Text = "显示帮助",
                AutoSize = true,
                LinkColor = Color.RoyalBlue,
                ActiveLinkColor = Color.OrangeRed,
                VisitedLinkColor = Color.RoyalBlue,
                Margin = new Padding(0),
                Padding = new Padding(0),
                Dock = DockStyle.Top
            };
            _linkToggle.Click += (s, e) => Expanded = !Expanded;

            // 内容区（带背景色，提升可读性）
            _contentPanel = new Panel
            {
                Visible = false,
                BackColor = SystemColors.Info,     // 类似提示背景
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                Dock = DockStyle.Top,
                Margin = new Padding(0),
                Height = 80                        // 初始高度，AutoSize 的 Label 会决定实际高度
            };

            // 文本标签（自动换行）
            _lblHelp = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(this.Width - 16, 0), // 跟随控件宽度限制换行
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            _contentPanel.Controls.Add(_lblHelp);

            // 构建层级（顺序：先内容后链接，再 Dock = Top，才能让链接在上，内容在下）
            this.Controls.Add(_contentPanel);
            this.Controls.Add(_linkToggle);

            // 处理尺寸变化以重新计算换行宽度
            this.Resize += (s, e) =>
            {
                _lblHelp.MaximumSize = new Size(Math.Max(0, this.Width - 16), 0);
            };
        }

        /// <summary>
        /// 是否展开帮助内容。
        /// </summary>
        [DefaultValue(false)]
        public bool Expanded
        {
            get => _expanded;
            set
            {
                if (_expanded == value) return;
                _expanded = value;
                _contentPanel.Visible = _expanded;
                _linkToggle.Text = _expanded ? "隐藏帮助" : "显示帮助";
                RelayoutContentHeight();
            }
        }

        /// <summary>
        /// 帮助文本内容（支持多行）。
        /// </summary>
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string HelpText
        {
            get => _lblHelp.Text;
            set
            {
                _lblHelp.Text = value ?? string.Empty;
                RelayoutContentHeight();
            }
        }

        /// <summary>
        /// 帮助区域最大高度（超出则会出现滚动条）。设置 0 或负数表示不限制。
        /// </summary>
        [Browsable(true)]
        [DefaultValue(0)]
        public int MaxContentHeight { get; set; }

        /// <summary>
        /// 可选：自定义链接文字
        /// </summary>
        public string ShowText { get; set; } = "显示帮助";
        public string HideText { get; set; } = "隐藏帮助";

        private void RelayoutContentHeight()
        {
            // 更新切换文字（如有自定义）
            _linkToggle.Text = _expanded ? HideText : ShowText;

            if (!_expanded) return;

            // 根据 Label 的首选大小调整内容区高度
            _lblHelp.MaximumSize = new Size(Math.Max(0, this.Width - 16), 0);
            var preferred = _lblHelp.GetPreferredSize(_lblHelp.MaximumSize);

            // 预留内边距 + 边框
            int desired = preferred.Height + _contentPanel.Padding.Vertical + 2;

            if (MaxContentHeight > 0 && desired > MaxContentHeight)
            {
                // 超过最大高度时启用滚动
                _contentPanel.AutoScroll = true;
                _contentPanel.Height = MaxContentHeight;
            }
            else
            {
                _contentPanel.AutoScroll = false;
                _contentPanel.Height = desired;
            }

            // 触发布局更新
            this.PerformLayout();
            this.Invalidate();
        }
    }
}