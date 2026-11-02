using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// Turns the 48小时内用药 text box into an editable dropdown over the launcher's medicine
    /// list (MedicineCatalog). Typing a name or its pinyin initials ("asp") lists the matching
    /// medicines under the box; ↑/↓ choose, Enter, Tab or a click takes one, Esc closes the
    /// list. The arrow at the box's right end, or ↓, shows the whole list. Several medicines
    /// can be listed: the one being typed is the text after the last 、 , ， ; ； or space (or
    /// after a listed medicine, so letters typed right after a chosen one search again), and
    /// a chosen medicine replaces it, the field then being joined with 、. Any other text can
    /// still be typed, so a medicine missing from the list (or no list at all) still prints.
    /// The box stays a TextBox, so the form's own wiring (Wire, SetTextSilently) is unchanged.
    /// The list is read when it is first needed, not while the window opens. The same file is
    /// in both print plugins.
    /// </summary>
    internal sealed class MedicineSuggest
    {
        private const string SEPARATOR = "、";
        private static readonly char[] Separators = new char[7] { '、', ',', '，', ';', '；', ' ', '　' };
        private const int VISIBLE_ITEMS = 10;
        private const int ARROW_WIDTH = 20;
        private const string CUE = "输入药品名称或拼音首字母，如 asp";

        private const int EM_SETMARGINS = 0xD3;
        private const int EC_RIGHTMARGIN = 2;
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly TextBox _box;
        private readonly ListBox _list;
        private List<MedicineCatalog.Medicine> _medicines;
        private bool _accepting;
        // Whether the medicine chosen from the open list replaces the text after the last separator.
        private bool _replaceToken;

        public static MedicineSuggest Attach(TextBox box)
        {
            return new MedicineSuggest(box);
        }

        private MedicineSuggest(TextBox box)
        {
            _box = box;
            _list = new ListBox
            {
                Name = box.Name + "Suggestions",
                Visible = false,
                TabStop = false,
                IntegralHeight = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = box.Font
            };
            _list.MouseMove += List_MouseMove;
            _list.MouseClick += List_MouseClick;

            Button arrow = new Button
            {
                Name = box.Name + "DropDown",
                Dock = DockStyle.Right,
                Width = ARROW_WIDTH,
                FlatStyle = FlatStyle.Flat,
                TabStop = false,
                Cursor = Cursors.Default,
                BackColor = Color.White
            };
            arrow.FlatAppearance.BorderSize = 0;
            arrow.Paint += Arrow_Paint;
            arrow.Click += Arrow_Click;
            box.Controls.Add(arrow);

            box.HandleCreated += Box_HandleCreated;
            box.TextChanged += Box_TextChanged;
            box.PreviewKeyDown += Box_PreviewKeyDown;
            box.KeyDown += Box_KeyDown;
            box.Leave += Box_Leave;
            box.VisibleChanged += delegate { if (!_box.Visible) Hide(); };
            box.FontChanged += delegate { _list.Font = _box.Font; };
        }

        private List<MedicineCatalog.Medicine> Medicines
        {
            get
            {
                if (_medicines == null)
                {
                    _medicines = MedicineCatalog.Load();
                }
                return _medicines;
            }
        }

        // Keeps typed text clear of the arrow, and shows a hint in the empty box.
        private void Box_HandleCreated(object sender, EventArgs e)
        {
            SendMessage(_box.Handle, EM_SETMARGINS, (IntPtr)EC_RIGHTMARGIN, (IntPtr)((ARROW_WIDTH + 2) << 16));
            SendMessage(_box.Handle, EM_SETCUEBANNER, (IntPtr)1, CUE);
        }

        private void Arrow_Paint(object sender, PaintEventArgs e)
        {
            Control arrow = (Control)sender;
            int x = arrow.Width / 2;
            int y = arrow.Height / 2;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Brush brush = new SolidBrush(Color.FromArgb(96, 96, 96)))
            {
                e.Graphics.FillPolygon(brush, new Point[3]
                {
                    new Point(x - 4, y - 2), new Point(x + 4, y - 2), new Point(x, y + 3)
                });
            }
        }

        private void Arrow_Click(object sender, EventArgs e)
        {
            if (_list.Visible)
            {
                Hide();
                return;
            }
            _box.Focus();
            _box.SelectionStart = _box.TextLength;
            Show(CurrentToken(), showAll: true);
        }

        private void Box_TextChanged(object sender, EventArgs e)
        {
            // Only typing opens the list - not a value the form or ENS fills in.
            if (!_accepting && _box.Focused)
            {
                Show(CurrentToken(), showAll: false);
            }
        }

        private void Box_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            // Without this, Enter and Esc would reach the form's accept/cancel buttons.
            if (_list.Visible && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Tab ||
                e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
            {
                e.IsInputKey = true;
            }
        }

        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_list.Visible)
            {
                if (e.KeyCode == Keys.Down)
                {
                    e.Handled = true;
                    Show(CurrentToken(), showAll: true);
                }
                return;
            }
            switch (e.KeyCode)
            {
            case Keys.Down:
                _list.SelectedIndex = Math.Min(_list.SelectedIndex + 1, _list.Items.Count - 1);
                break;
            case Keys.Up:
                _list.SelectedIndex = Math.Max(_list.SelectedIndex - 1, 0);
                break;
            case Keys.Enter:
            case Keys.Tab:
                if (_list.SelectedIndex >= 0)
                {
                    Accept((string)_list.SelectedItem);
                }
                else
                {
                    Hide();
                }
                break;
            case Keys.Escape:
                Hide();
                break;
            default:
                return;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void Box_Leave(object sender, EventArgs e)
        {
            // A click on the list moves the focus first; let the click choose the item.
            if (!_list.Visible || _list.ClientRectangle.Contains(_list.PointToClient(Control.MousePosition)))
            {
                return;
            }
            Hide();
        }

        private void List_MouseMove(object sender, MouseEventArgs e)
        {
            int index = _list.IndexFromPoint(e.Location);
            if (index >= 0 && index != _list.SelectedIndex)
            {
                _list.SelectedIndex = index;
            }
        }

        private void List_MouseClick(object sender, MouseEventArgs e)
        {
            int index = _list.IndexFromPoint(e.Location);
            if (index >= 0)
            {
                Accept((string)_list.Items[index]);
            }
        }

        // The medicine being typed: the text after the last separator.
        private string CurrentToken()
        {
            string head;
            return CurrentToken(out head);
        }

        // As above, with head the text before the token. Letters typed straight after a listed
        // medicine ("阿司匹林a", typed after choosing 阿司匹林) are a new search, as if a
        // separator came between them.
        private string CurrentToken(out string head)
        {
            string text = _box.Text;
            int start = text.LastIndexOfAny(Separators) + 1;
            string tail = text.Substring(start);
            string trimmed = tail.TrimStart();
            string medicine = Medicines
                .Select((MedicineCatalog.Medicine m) => m.Name)
                .Where((string name) => trimmed.Length > name.Length && trimmed.StartsWith(name, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending((string name) => name.Length)
                .FirstOrDefault();
            if (medicine != null)
            {
                start += tail.Length - trimmed.Length + medicine.Length;
            }
            head = text.Substring(0, start);
            return text.Substring(start).Trim();
        }

        private void Show(string token, bool showAll)
        {
            if (token.Length == 0 && !showAll)
            {
                Hide();
                return;
            }
            // The arrow (or ↓) after a complete medicine lists the others, and the one chosen is
            // added after it; otherwise the chosen one replaces what is being typed.
            if (showAll && Medicines.Any((MedicineCatalog.Medicine m) => string.Equals(m.Name, token, StringComparison.OrdinalIgnoreCase)))
            {
                token = string.Empty;
            }
            _replaceToken = token.Length > 0;
            string head;
            CurrentToken(out head);
            HashSet<string> listed = new HashSet<string>(_box.Text.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                .Concat(head.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
                .Select((string name) => name.Trim()), StringComparer.OrdinalIgnoreCase);
            listed.Remove(token);
            // Initials that start with the token first, then names that contain it.
            List<string> names = Medicines
                .Where((MedicineCatalog.Medicine m) => !listed.Contains(m.Name))
                .Select((MedicineCatalog.Medicine m) => new
                {
                    m.Name,
                    Rank = (token.Length == 0) ? 0
                        : m.Initials.StartsWith(token, StringComparison.OrdinalIgnoreCase) ? 0
                        : (m.Name.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0) ? 1
                        : (m.Initials.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0) ? 2 : -1
                })
                .Where(m => m.Rank >= 0)
                .OrderBy(m => m.Rank)
                .Select(m => m.Name)
                .ToList();
            if (names.Count == 0 || (names.Count == 1 && string.Equals(names[0], token, StringComparison.OrdinalIgnoreCase)))
            {
                Hide();
                return;
            }
            Form form = _box.FindForm();
            if (form == null)
            {
                return;
            }
            if (_list.Parent != form)
            {
                form.Controls.Add(_list);
            }
            _list.BeginUpdate();
            _list.Items.Clear();
            _list.Items.AddRange(names.Cast<object>().ToArray());
            _list.SelectedIndex = 0;
            _list.EndUpdate();
            Point below = form.PointToClient(_box.PointToScreen(new Point(0, _box.Height)));
            int height = _list.ItemHeight * Math.Min(names.Count, VISIBLE_ITEMS) + 4;
            if (below.Y + height > form.ClientSize.Height)
            {
                // Not enough room below the box: open upwards.
                below.Y = form.PointToClient(_box.PointToScreen(Point.Empty)).Y - height;
            }
            _list.SetBounds(below.X, below.Y, Math.Max(_box.Width, 180), height);
            _list.Visible = true;
            _list.BringToFront();
        }

        private void Hide()
        {
            _list.Visible = false;
        }

        private void Accept(string name)
        {
            // Replacing: keep what comes before the token; otherwise add to the whole text.
            string head;
            string token = CurrentToken(out head);
            string kept = (_replaceToken && token.Length > 0) ? head : _box.Text;
            List<string> names = kept.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                .Select((string part) => part.Trim()).Where((string part) => part.Length > 0).ToList();
            names.Add(name);
            _accepting = true;
            _box.Text = string.Join(SEPARATOR, names);
            _box.SelectionStart = _box.TextLength;
            _accepting = false;
            Hide();
            _box.Focus();
        }
    }
}
