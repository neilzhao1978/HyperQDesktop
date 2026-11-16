using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// A list of the launcher's suggestions (SuggestionCatalog, 设置 → 建议管理) beside the print
    /// form, filtered by type, whose ticks add or remove a suggestion as a line of one text box.
    /// Reopened, it ticks what that box already holds. The Sprint_WH form has three: 显示结论 of
    /// 1、ECG (type ECG结论) and of 2、高频QRS (every type but 检查建议 and ECG结论), and 显示建议
    /// (检查建议) for 3、建议; the Rprint_WH form one each for 检查结论 and 建议. A list with no
    /// matching row says where to add some. The same file is in both print plugins.
    /// </summary>
    internal sealed class SuggestionPicker
    {
        private readonly Form _owner;
        private readonly TextBox _target;
        private readonly Func<string, bool> _acceptType;
        private readonly string _title;
        private readonly string _testType;
        private Form _window;
        private DataTable _table;
        private DataGridView _grid;
        private bool _filling;

        /// <summary>Raised when the list is shown or hidden.</summary>
        public event EventHandler ShownChanged;

        // testType: SuggestionCatalog.STRESS or REST.
        public SuggestionPicker(Form owner, TextBox target, string testType, string title, Func<string, bool> acceptType)
        {
            _owner = owner;
            _target = target;
            _title = title;
            _testType = testType;
            _acceptType = acceptType;
            _owner.Move += (s, e) => { if (Visible) Position(); };
            _owner.Resize += (s, e) => { if (Visible) Position(); };
            _owner.FormClosed += (s, e) => _window?.Dispose();
        }

        public bool Visible => _window != null && !_window.IsDisposed && _window.Visible;

        public void Toggle()
        {
            if (Visible) Hide(); else Show();
        }

        public void Hide()
        {
            if (Visible)
            {
                _window.Hide();
                ShownChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Show()
        {
            if (_window == null || _window.IsDisposed)
            {
                Build();
            }
            // Read each time, so edits made in the launcher show.
            if (!Fill()) return;
            Position();
            _window.Show(_owner);
            ShownChanged?.Invoke(this, EventArgs.Empty);
        }

        private void Build()
        {
            _window = new Form
            {
                Text = _title,
                Size = new Size(420, _owner.Height),
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.SizableToolWindow,
                ShowInTaskbar = false
            };
            // The close box hides the list; it is shown again by its button.
            _window.FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    Hide();
                }
            };

            _table = new DataTable();
            _table.Columns.Add("Selected", typeof(bool));
            _table.Columns.Add("类型", typeof(string));
            _table.Columns.Add("描述", typeof(string));

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSelected", DataPropertyName = "Selected", HeaderText = "",
                Width = 36, AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colType", DataPropertyName = "类型", HeaderText = "类型", ReadOnly = true,
                FillWeight = 17.5f, MinimumWidth = 60
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDesc", DataPropertyName = "描述", HeaderText = "描述", ReadOnly = true,
                FillWeight = 82.5f,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });
            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            _grid.DataSource = _table;
            PrintFormStyle.StyleGrid(_grid);

            // A tick takes effect at once, not when the cell is left.
            _grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (_grid.IsCurrentCellDirty)
                    _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            _grid.CellValueChanged += Grid_CellValueChanged;
            _window.Controls.Add(_grid);
        }

        // False (with a message) when there is no list to show.
        private bool Fill()
        {
            List<SuggestionCatalog.Suggestion> suggestions = SuggestionCatalog.Load(_testType);
            if (suggestions == null)
            {
                MessageBox.Show(_owner, "未找到建议列表，请在启动程序的“设置 → 数据管理 → 建议管理”中维护。", _title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (!suggestions.Any(x => _acceptType(x.Type ?? string.Empty)))
            {
                MessageBox.Show(_owner, "列表中还没有可选的条目，请在启动程序的“设置 → 数据管理 → 建议管理”中添加。", _title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            HashSet<string> present = new HashSet<string>(Lines(_target.Text));
            _filling = true;
            try
            {
                _table.Clear();
                foreach (SuggestionCatalog.Suggestion suggestion in suggestions.Where(x => _acceptType(x.Type ?? string.Empty)))
                {
                    _table.Rows.Add(present.Contains(suggestion.Description), suggestion.Type, suggestion.Description);
                }
            }
            finally
            {
                _filling = false;
            }
            return true;
        }

        private void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_filling || e.RowIndex < 0 || e.ColumnIndex != _grid.Columns["colSelected"].Index) return;
            DataGridViewRow row = _grid.Rows[e.RowIndex];
            string description = Convert.ToString(row.Cells["colDesc"].Value)?.Trim();
            if (string.IsNullOrEmpty(description)) return;
            object value = row.Cells["colSelected"].Value;
            bool ticked = value != null && value != DBNull.Value && Convert.ToBoolean(value);

            List<string> lines = _target.Text.Replace("\r\n", "\n").Split('\n').ToList();
            if (ticked)
            {
                if (lines.Any(l => l.Trim() == description)) return;
                _target.Text = _target.Text.TrimEnd().Length == 0
                    ? description
                    : _target.Text.TrimEnd() + Environment.NewLine + description;
            }
            else
            {
                lines.RemoveAll(l => l.Trim() == description);
                _target.Text = string.Join(Environment.NewLine, lines).Trim();
            }
        }

        private static IEnumerable<string> Lines(string text)
        {
            return (text ?? string.Empty).Replace("\r\n", "\n").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0);
        }

        // To the right of the print form, as tall as it, inside the screen.
        private void Position()
        {
            Rectangle area = Screen.FromControl(_owner).WorkingArea;
            int width = _window.Width > 0 ? _window.Width : 420;
            int height = Math.Min(_owner.Height, area.Height);
            int x = _owner.Right - 8;
            int y = _owner.Top;
            if (x + width > area.Right) x = Math.Max(area.Left, area.Right - width);
            if (y + height > area.Bottom) y = Math.Max(area.Top, area.Bottom - height);
            _window.Bounds = new Rectangle(x, y, width, height);
        }
    }
}
