using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PrintPlugin
{
    // The look of the launcher's settings dialog (BspUniform1 Setting / UserManagementStyle):
    // a white title band, white cards with a bold blue title on a pale background, flat
    // buttons and a white button bar. The print forms build their layout from these pieces.
    // The Stress and Rest plugins carry the same file.
    internal static class PrintFormStyle
    {
        internal static readonly Color Background = Color.FromArgb(244, 247, 251);
        internal static readonly Color Accent = Color.FromArgb(36, 92, 151);
        internal static readonly Color Text = Color.FromArgb(35, 49, 66);
        internal static readonly Color Muted = Color.FromArgb(99, 115, 134);
        internal static readonly Color Border = Color.FromArgb(210, 220, 231);
        internal static readonly Color ReadOnlyField = Color.FromArgb(247, 250, 253);
        internal static readonly Color Selection = Color.FromArgb(222, 234, 246);
        private static readonly Color AccentDisabled = Color.FromArgb(150, 175, 202);
        internal static readonly Color Required = Color.FromArgb(212, 43, 43);

        internal const int RowHeight = 32;      // one row of caption + box inside a card
        internal const int CardGap = 8;         // between cards

        // Layout is what made the print form slow to open (3.5 s Rest, 4.7 s Stress). The cards are AutoSize
        // TableLayoutPanels nested six deep, and every change inside one - a control added, a
        // handle created, the form shown - re-measured the whole chain up to the scroll panel,
        // some 300 times before the first paint. So a container gets its children in one batch
        // (SuspendLayout, the adds, ResumeLayout(true)), and the forms hold the whole tree
        // (SuspendLayoutTree / ResumeLayoutTree) while their handles are created and while
        // they are shown. Keep every suspension that short: a container left suspended while
        // the rest of the tree lays out ends up at stale AutoSize sizes (tall cards, a narrow
        // right column).
        internal static void SuspendLayoutTree(Control root)
        {
            foreach (Control control in Descendants(root))
            {
                control.SuspendLayout();
            }
        }

        // Innermost first: each container lays out once, after its children and while its
        // parent still waits for it, so no change runs up the chain more than once. Resuming
        // a control that is not suspended does nothing. (Resuming parents first, or resuming
        // without layout and laying out from the top, both leave AutoSize cards at stale
        // heights.)
        internal static void ResumeLayoutTree(Control root)
        {
            List<Control> controls = Descendants(root).ToList();
            for (int i = controls.Count - 1; i >= 0; i--)
            {
                controls[i].ResumeLayout(true);
            }
        }

        // root, then each child's subtree in turn (every control after its parent).
        private static IEnumerable<Control> Descendants(Control root)
        {
            yield return root;
            foreach (Control child in root.Controls)
            {
                foreach (Control control in Descendants(child))
                {
                    yield return control;
                }
            }
        }

        internal static void StyleForm(Form form)
        {
            form.Font = new Font("Microsoft YaHei UI", 9F);
            form.ForeColor = Text;
            form.BackColor = Background;
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.AutoScaleMode = AutoScaleMode.Dpi;
        }

        // Title band: the form's title large and blue, a muted line under it.
        internal static Control CreateHeader(Font font, string title, string subtitle)
        {
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(24, 8, 24, 8), Margin = Padding.Empty
            };
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            header.SuspendLayout();
            header.Controls.Add(new Label
            {
                Text = title, Dock = DockStyle.Fill, AutoSize = true,
                Font = new Font(font.FontFamily, 17F, FontStyle.Bold),
                ForeColor = Accent, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            header.Controls.Add(new Label
            {
                Text = subtitle, Dock = DockStyle.Fill, AutoSize = true,
                ForeColor = Muted, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);
            header.ResumeLayout(true);
            return header;
        }

        // A white card: bold blue title, then the content. With fill the content takes the
        // card's whole height (the card itself docked to fill its cell).
        internal static TableLayoutPanel CreateCard(Font font, string name, string title, Control content, bool fill = false)
        {
            var card = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = !fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(16, 8, 16, 10),
                Margin = new Padding(0, 0, 0, CardGap)
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            card.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            card.SuspendLayout();
            card.Controls.Add(new Label
            {
                Text = title, AutoSize = true, Dock = DockStyle.Fill, Margin = Padding.Empty,
                Font = new Font(font, FontStyle.Bold), ForeColor = Accent,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            content.Dock = DockStyle.Fill;
            card.Controls.Add(content, 0, 1);
            card.ResumeLayout(true);
            return card;
        }

        // Controls one under the other, each row as tall as its control.
        internal static TableLayoutPanel CreateStack(string name, params Control[] rows)
        {
            var stack = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 1, RowCount = rows.Length, Margin = Padding.Empty
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stack.SuspendLayout();
            for (int row = 0; row < rows.Length; row++)
            {
                stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                stack.Controls.Add(rows[row], 0, row);
            }
            stack.ResumeLayout(true);
            return stack;
        }

        // A grid of caption + box pairs: pairs columns, each caption column as wide as its
        // widest caption, the boxes sharing the rest by the given weights.
        internal static TableLayoutPanel CreateFieldGrid(string name, int rows, params float[] boxWeights)
        {
            var grid = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 2 * boxWeights.Length, RowCount = rows, Margin = Padding.Empty
            };
            foreach (float weight in boxWeights)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));
            }
            for (int row = 0; row < rows; row++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, RowHeight));
            }
            return grid;
        }

        // Caption + box into pair column (pair) of a CreateFieldGrid grid; the last pair of a
        // row gets no right margin, so the boxes line up with the card's edge.
        internal static void AddField(TableLayoutPanel grid, int pair, int row, string caption, TextBox box)
        {
            grid.Controls.Add(CreateCaption(caption), 2 * pair, row);
            StyleTextBox(box);
            if (2 * pair + 2 >= grid.ColumnCount)
            {
                box.Margin = new Padding(0, 4, 0, 4);
            }
            grid.Controls.Add(box, 2 * pair + 1, row);
        }

        internal static Label CreateCaption(string text)
        {
            return new Label
            {
                Text = text, Dock = DockStyle.Fill, AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 6, 0)
            };
        }

        // A caption with a red * in front: the field must be filled in before 打印 / 保存PDF.
        internal static Control CreateRequiredCaption(string text)
        {
            var flow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
                Margin = new Padding(0, 0, 6, 0), Anchor = AnchorStyles.Left
            };
            flow.Controls.Add(new Label
            {
                Text = "*", AutoSize = true, ForeColor = Required, Margin = new Padding(0, 0, 2, 0)
            });
            flow.Controls.Add(new Label { Text = text, AutoSize = true, Margin = Padding.Empty });
            return flow;
        }

        // The red reminder next to a required field; shown while the field is still unfilled.
        internal static Label CreateRequiredHint(string name)
        {
            return new Label
            {
                Name = name, AutoSize = true, ForeColor = Required, Visible = false,
                Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 16, 0)
            };
        }

        // Flat box with a thin border; read-only boxes on a tinted background.
        internal static void StyleTextBox(TextBox box)
        {
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = box.ReadOnly ? ReadOnlyField : Color.White;
            box.ForeColor = Text;
            if (box.Multiline)
            {
                box.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                box.Margin = new Padding(0, 4, 0, 0);
            }
            else
            {
                box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                box.Margin = new Padding(0, 4, 16, 4);
            }
        }

        // Radio buttons side by side; each FlowLayoutPanel is its own radio group.
        internal static FlowLayoutPanel CreateOptions(string name, params RadioButton[] options)
        {
            var flow = new FlowLayoutPanel
            {
                Name = name, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false, Margin = Padding.Empty, Anchor = AnchorStyles.Left
            };
            flow.SuspendLayout();
            foreach (RadioButton option in options)
            {
                option.AutoSize = true;
                option.Margin = new Padding(0, 6, 20, 6);
                option.Cursor = Cursors.Hand;
                flow.Controls.Add(option);
            }
            flow.ResumeLayout(true);
            return flow;
        }

        internal static void StyleButton(Button button, bool primary = false)
        {
            button.AutoSize = true;
            button.MinimumSize = new Size(104, 34);
            button.Padding = new Padding(12, 2, 12, 2);
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            ApplyButtonColors(button, primary);
            // 打印 / 保存PDF are disabled until the form is complete: a paler blue then.
            button.EnabledChanged += (s, e) => ApplyButtonColors(button, primary);
        }

        private static void ApplyButtonColors(Button button, bool primary)
        {
            Color back = !primary ? Color.White : button.Enabled ? Accent : AccentDisabled;
            button.FlatAppearance.BorderColor = primary ? back : Border;
            button.BackColor = back;
            button.ForeColor = primary ? Color.White : Text;
        }

        internal static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 28;
            grid.RowTemplate.Height = 24;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Background;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.RowHeadersDefaultCellStyle.BackColor = Background;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = Text;
        }

        // The form's height, at most the screen's working area (small laptop screens): the
        // content then scrolls instead of the button bar falling off the screen.
        internal static void FitToScreen(Form form)
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            if (form.Height > area.Height)
            {
                form.Height = area.Height;
            }
            if (form.Width > area.Width)
            {
                form.Width = area.Width;
            }
        }
    }
}
