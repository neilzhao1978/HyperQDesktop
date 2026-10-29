using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GUIUtils
{

// Lays a dialog out the way Windows' own dialogs are: the system message font, a white content
// area with the captions in one column and their fields in the next, and a grey button bar
// along the bottom with the buttons on the right. The dialog's existing controls are moved into
// it, so their names, events and the code that fills them stay as they are; whatever the
// dialog does not hand over (the skin's frames and spacers) is taken off the window.
//
//   DialogLayout layout = new DialogLayout(this);
//   layout.Heading(labelStatus);
//   layout.Field(labelName, textName);
//   layout.Buttons(okButton, cancelButton);
//   layout.Finish();
//
// A fixed dialog sizes itself to its content; a resizable one (lists) gives the space to the
// control added with Fill. The Stress and Rest copies of GUIUtils carry the same file.
public sealed class DialogLayout
{
	// Marks the layout's own panels, whose colours SystemDialogStyle leaves alone.
	internal interface ISurface
	{
	}

	private sealed class Surface : TableLayoutPanel, ISurface
	{
	}

	private sealed class Strip : FlowLayoutPanel, ISurface
	{
	}

	public static readonly Color HeadingColor = Color.FromArgb(0, 51, 153);
	private static readonly Color FooterLine = Color.FromArgb(223, 223, 223);
	public const int FieldWidth = 220;
	private const int TextWidth = 420;

	private readonly Form form;
	private readonly bool resizable;
	private readonly Surface root = new Surface();
	private readonly Surface body = new Surface();
	private readonly Surface footer = new Surface();
	private readonly Strip leftButtons = new Strip();
	private readonly Strip rightButtons = new Strip();
	private readonly HashSet<Control> adopted = new HashSet<Control>();
	private Surface fields;

	public Font Font => form.Font;

	public DialogLayout(Form form, bool resizable = false)
	{
		this.form = form;
		this.resizable = resizable;
		form.SuspendLayout();
		// The designer's font scaling would stretch the fixed widths set here.
		form.AutoScaleMode = AutoScaleMode.None;
		form.Font = SystemFonts.MessageBoxFont;
		form.BackColor = SystemColors.Control;
		form.BackgroundImage = null;

		root.ColumnCount = 1;
		root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		root.RowCount = 2;
		root.RowStyles.Add(resizable ? new RowStyle(SizeType.Percent, 100f) : new RowStyle(SizeType.AutoSize));
		root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		root.Margin = Padding.Empty;
		root.Padding = Padding.Empty;
		root.BackColor = SystemColors.Control;

		body.ColumnCount = 1;
		body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		body.Dock = DockStyle.Fill;
		body.Margin = Padding.Empty;
		body.Padding = new Padding(20, 16, 20, 16);
		body.BackColor = SystemColors.Window;
		body.AutoSize = !resizable;
		body.AutoSizeMode = AutoSizeMode.GrowAndShrink;

		footer.ColumnCount = 2;
		footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		footer.RowCount = 1;
		footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		footer.Dock = DockStyle.Fill;
		footer.Margin = Padding.Empty;
		footer.Padding = new Padding(12, 11, 12, 11);
		footer.BackColor = SystemColors.Control;
		footer.AutoSize = true;
		footer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		footer.Paint += delegate(object sender, PaintEventArgs e)
		{
			using (Pen pen = new Pen(FooterLine))
			{
				e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
			}
		};
		foreach (Strip strip in new[] { leftButtons, rightButtons })
		{
			strip.AutoSize = true;
			strip.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			strip.WrapContents = false;
			strip.Margin = Padding.Empty;
			strip.Padding = Padding.Empty;
			strip.BackColor = Color.Transparent;
		}
		leftButtons.Anchor = AnchorStyles.Left;
		rightButtons.Anchor = AnchorStyles.Right;
		rightButtons.FlowDirection = FlowDirection.RightToLeft;
		footer.Controls.Add(leftButtons, 0, 0);
		footer.Controls.Add(rightButtons, 1, 0);

		root.Controls.Add(body, 0, 0);
		root.Controls.Add(footer, 0, 1);
	}

	// The dialog's main instruction: larger and blue, above everything else.
	public void Heading(Control label)
	{
		Adopt(label);
		label.Font = new Font(form.Font.FontFamily, 12f);
		label.ForeColor = HeadingColor;
		label.Margin = new Padding(0, 0, 0, 12);
		Wrap(label);
		AddRow(label);
	}

	// A paragraph across the whole width.
	public void Text(Control label, Color? color = null)
	{
		Adopt(label);
		label.ForeColor = color ?? SystemColors.WindowText;
		label.Margin = new Padding(0, 0, 0, 10);
		Wrap(label);
		AddRow(label);
	}

	// A caption and its field, with an optional note (a unit, a hint) after the field.
	// The captions of consecutive fields share one column.
	public void Field(Control caption, Control field, Control note = null, int width = FieldWidth)
	{
		if (fields == null)
		{
			fields = new Surface
			{
				ColumnCount = 3,
				AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink,
				Margin = new Padding(0, 0, 0, 6),
				Padding = Padding.Empty,
				BackColor = Color.Transparent
			};
			fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			AddRow(fields);
			fields.RowCount = 0;
		}
		int row = fields.RowCount++;
		fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		if (caption != null)
		{
			Adopt(caption);
			Caption(caption);
			caption.Anchor = AnchorStyles.Left;
			caption.Margin = new Padding(0, 4, 16, 4);
			fields.Controls.Add(caption, 0, row);
		}
		Adopt(field);
		if (width > 0 && !field.AutoSize)
		{
			field.Width = width;
		}
		field.Anchor = AnchorStyles.Left;
		field.Margin = new Padding(0, 4, 0, 4);
		fields.Controls.Add(field, 1, row);
		if (note != null)
		{
			Adopt(note);
			note.ForeColor = SystemColors.GrayText;
			note.Anchor = AnchorStyles.Left;
			note.Margin = new Padding(8, 4, 0, 4);
			if (note is Label)
			{
				note.AutoSize = true;
			}
			fields.Controls.Add(note, 2, row);
		}
	}

	// An About box's top: the logo, and next to it the product name and version in large type
	// with further lines (the licence) under them.
	public void ProductHeader(PictureBox logo, Control[] title, params Control[] lines)
	{
		logo.SizeMode = PictureBoxSizeMode.Zoom;
		FlowLayoutPanel titleLine = Group(FlowDirection.LeftToRight, title);
		foreach (Control part in title)
		{
			part.Font = new Font(form.Font.FontFamily, 14f);
			part.Margin = new Padding(0, 0, 4, 0);
		}
		List<Control> stack = new List<Control> { titleLine };
		stack.AddRange(lines);
		FlowLayoutPanel text = Group(FlowDirection.TopDown, stack.ToArray());
		titleLine.Margin = new Padding(0, 0, 0, 6);
		FlowLayoutPanel header = Line(logo, text);
		logo.Margin = new Padding(0, 0, 20, 0);
		header.Margin = new Padding(0, 0, 0, 16);
	}

	// A web address on a row of its own, drawn as a link (its Click handler opens it).
	public void Link(Label label)
	{
		Row(label);
		label.ForeColor = SystemColors.HotTrack;
		label.Font = new Font(form.Font, FontStyle.Underline);
		label.Cursor = Cursors.Hand;
		label.Margin = new Padding(0, 0, 0, 12);
	}

	// Lines of text one under the other, closer together than paragraphs; a line may be a
	// Group (a caption and its value).
	public void Lines(params Control[] lines)
	{
		FlowLayoutPanel stack = Group(FlowDirection.TopDown, lines);
		foreach (Control line in lines)
		{
			line.Margin = new Padding(0, 0, 0, 5);
		}
		stack.Margin = new Padding(0, 0, 0, 8);
		Adopt(stack);
		stack.Anchor = AnchorStyles.Left;
		AddRow(stack);
	}

	// Grey text under the field above it (the allowed length, the allowed characters).
	public void Hint(Control label)
	{
		Field(null, label, null, 0);
		label.ForeColor = SystemColors.GrayText;
		label.Margin = new Padding(0, 0, 0, 4);
		Wrap(label);
		label.MaximumSize = new Size(FieldWidth + 120, 0);
		fields.SetColumnSpan(label, 2);
	}

	// Any control on a row of its own. fill gives it the rest of a resizable dialog.
	public void Row(Control control, bool fill = false, AnchorStyles anchor = AnchorStyles.Left)
	{
		Adopt(control);
		if (fill)
		{
			control.Dock = DockStyle.Fill;
		}
		else
		{
			control.Anchor = anchor;
		}
		AddRow(control, fill);
	}

	// Several controls side by side on one row (a key in four boxes, a search box and its buttons).
	public FlowLayoutPanel Line(params Control[] controls)
	{
		FlowLayoutPanel strip = Group(FlowDirection.LeftToRight, controls);
		strip.Margin = new Padding(0, 0, 0, 8);
		Adopt(strip);
		strip.Anchor = AnchorStyles.Left;
		AddRow(strip);
		return strip;
	}

	// Controls side by side or one under the other, to put in a Line (a logo next to the
	// lines of text it belongs to). Side by side they are centred on each other.
	public FlowLayoutPanel Group(FlowDirection direction, params Control[] controls)
	{
		Strip strip = new Strip
		{
			AutoSize = true,
			AutoSizeMode = AutoSizeMode.GrowAndShrink,
			WrapContents = false,
			FlowDirection = direction,
			Margin = Padding.Empty,
			Padding = Padding.Empty,
			BackColor = Color.Transparent
		};
		bool across = direction == FlowDirection.LeftToRight;
		foreach (Control control in controls)
		{
			if (!adopted.Contains(control))
			{
				Adopt(control);
			}
			control.Anchor = AnchorStyles.Left;
			control.Margin = across ? new Padding(0, 0, 8, 0) : new Padding(0, 0, 0, 4);
			strip.Controls.Add(control);
		}
		return strip;
	}

	// The buttons on the right of the bar, in reading order: OK first, then Cancel.
	public void Buttons(params Button[] buttons)
	{
		for (int i = buttons.Length - 1; i >= 0; i--)
		{
			AddButton(rightButtons, buttons[i], new Padding(8, 0, 0, 0));
		}
	}

	// Buttons on the left of the bar (defaults, extras).
	public void LeftButtons(params Control[] controls)
	{
		foreach (Control control in controls)
		{
			Button button = control as Button;
			if (button != null)
			{
				AddButton(leftButtons, button, new Padding(0, 0, 8, 0));
			}
			else
			{
				Adopt(control);
				control.Anchor = AnchorStyles.Left;
				control.Margin = new Padding(0, 6, 16, 0);
				leftButtons.Controls.Add(control);
			}
		}
	}

	// Puts the layout on the window. Every control the dialog did not hand over leaves it.
	// clientSize is the starting size of a resizable dialog (its minimum is the layout's
	// own); a fixed one gets at least minWidth.
	public void Finish(Size? clientSize = null, int minWidth = 0)
	{
		List<Control> leftovers = form.Controls.Cast<Control>().ToList();
		foreach (Control control in leftovers)
		{
			form.Controls.Remove(control);
		}
		form.Disposed += delegate
		{
			foreach (Control control in leftovers)
			{
				control.Dispose();
			}
		};
		form.MinimumSize = Size.Empty;
		form.MaximumSize = Size.Empty;
		form.Padding = Padding.Empty;
		if (form.FormBorderStyle == FormBorderStyle.None)
		{
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
		}
		form.MinimizeBox = false;
		form.ShowIcon = false;
		if (form.StartPosition == FormStartPosition.Manual || form.StartPosition == FormStartPosition.WindowsDefaultLocation)
		{
			form.StartPosition = FormStartPosition.CenterParent;
		}
		if (resizable)
		{
			form.FormBorderStyle = FormBorderStyle.Sizable;
			form.MaximizeBox = true;
			root.Dock = DockStyle.Fill;
			form.Controls.Add(root);
			Size min = root.GetPreferredSize(Size.Empty);
			if (clientSize.HasValue)
			{
				form.ClientSize = clientSize.Value;
			}
			form.MinimumSize = new Size(Math.Max(min.Width, 360), Math.Max(min.Height, 240)) + (form.Size - form.ClientSize);
		}
		else
		{
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
			form.MaximizeBox = false;
			root.AutoSize = true;
			root.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			root.MinimumSize = new Size(Math.Max(minWidth, 320), 0);
			root.Location = Point.Empty;
			form.Controls.Add(root);
			form.AutoSize = true;
			form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		}
		form.ResumeLayout(true);
	}

	// A caption ends in a colon whatever its source wrote ("年龄: ", "日期格式", ...).
	private static void Caption(Control caption)
	{
		Normalize(caption);
		caption.TextChanged += delegate
		{
			Normalize(caption);
		};
	}

	private static void Normalize(Control caption)
	{
		string text = caption.Text.Trim();
		if (text.Length == 0)
		{
			return;
		}
		string trimmed = text.TrimEnd(':', '：').TrimEnd();
		string colon = trimmed.Any(c => c >= '⺀') ? "：" : ":";
		if (caption.Text != trimmed + colon)
		{
			caption.Text = trimmed + colon;
		}
	}

	private static void Wrap(Control label)
	{
		Label plain = label as Label;
		if (plain != null)
		{
			plain.AutoSize = true;
			plain.MaximumSize = new Size(TextWidth, 0);
		}
	}

	private void AddRow(Control control, bool fill = false)
	{
		if (control != fields)
		{
			fields = null;
		}
		int row = body.RowCount++;
		body.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100f) : new RowStyle(SizeType.AutoSize));
		body.Controls.Add(control, 0, row);
	}

	private void AddButton(FlowLayoutPanel strip, Button button, Padding margin)
	{
		Adopt(button);
		button.FlatStyle = FlatStyle.Standard;
		button.UseVisualStyleBackColor = true;
		button.AutoSize = true;
		button.AutoSizeMode = AutoSizeMode.GrowOnly;
		button.MinimumSize = new Size(88, 26);
		button.Size = button.MinimumSize;
		button.Padding = new Padding(6, 0, 6, 0);
		button.Margin = margin;
		strip.Controls.Add(button);
	}

	// Takes a control off wherever the designer put it and gives it the system look.
	private void Adopt(Control control)
	{
		if (!adopted.Add(control))
		{
			throw new InvalidOperationException(control.Name + " is already in the dialog layout");
		}
		control.Parent?.Controls.Remove(control);
		control.Dock = DockStyle.None;
		control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		control.Font = form.Font;
		control.BackgroundImage = null;
		BSPImageButton imageButton = control as BSPImageButton;
		if (imageButton != null)
		{
			imageButton.SystemLook = true;
		}
		BSPLabel bspLabel = control as BSPLabel;
		if (bspLabel != null)
		{
			bspLabel.SystemLook = true;
		}
		if (control is Label)
		{
			Label label = (Label)control;
			label.AutoSize = true;
			label.BackColor = Color.Transparent;
			label.ForeColor = SystemColors.WindowText;
			label.TextAlign = ContentAlignment.MiddleLeft;
			label.Image = null;
		}
		else if (control is TextBoxBase)
		{
			((TextBoxBase)control).BorderStyle = BorderStyle.Fixed3D;
			control.BackColor = SystemColors.Window;
			control.ForeColor = SystemColors.WindowText;
		}
		else if (control is ComboBox || control is NumericUpDown || control is ListBox)
		{
			control.BackColor = SystemColors.Window;
			control.ForeColor = SystemColors.WindowText;
		}
		else if (control is CheckBox || control is RadioButton)
		{
			control.BackColor = Color.Transparent;
			control.ForeColor = SystemColors.WindowText;
		}
		NumericUpDown upDown = control as NumericUpDown;
		if (upDown != null)
		{
			upDown.BorderStyle = BorderStyle.Fixed3D;
		}
		DataGridView grid = control as DataGridView;
		if (grid != null)
		{
			StyleGrid(grid);
		}
	}

	// A list in the Explorer manner: system header, light horizontal lines, the system
	// selection colour and rows tall enough for the font.
	private void StyleGrid(DataGridView grid)
	{
		BSPDataGridView bspGrid = grid as BSPDataGridView;
		if (bspGrid != null)
		{
			bspGrid.SystemLook = true;
		}
		grid.BorderStyle = BorderStyle.FixedSingle;
		grid.BackgroundColor = SystemColors.Window;
		grid.GridColor = Color.FromArgb(234, 234, 234);
		grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
		grid.EnableHeadersVisualStyles = true;
		grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
		grid.ColumnHeadersDefaultCellStyle.Font = form.Font;
		grid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
		grid.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
		grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
		grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		grid.ColumnHeadersHeight = form.Font.Height + 12;
		foreach (DataGridViewCellStyle style in new[] { grid.DefaultCellStyle, grid.RowTemplate.DefaultCellStyle, grid.RowsDefaultCellStyle })
		{
			style.Font = form.Font;
			style.SelectionBackColor = SystemColors.Highlight;
			style.SelectionForeColor = SystemColors.HighlightText;
		}
		grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
		grid.RowTemplate.Height = form.Font.Height + 10;
		foreach (DataGridViewColumn column in grid.Columns)
		{
			column.DefaultCellStyle.Font = null;
			column.HeaderCell.Style.Font = null;
		}
	}
}
}
