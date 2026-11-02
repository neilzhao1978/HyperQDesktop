using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GUIUtils
{

// The analyzers' dialogs were skinned: borderless windows drawn from stretched background
// images (a rounded frame, pill-shaped image buttons, a hand-drawn title and close button,
// fake transparency). This turns a dialog into a standard Windows one - system border and
// title bar with a close box, system colours, no background images, standard push buttons.
// Pictures that are content - a PictureBox's Image (logos, icons), a button's icon (the
// search arrows) - stay, and so do text colours. BSPBaseForm applies it to every dialog
// derived from it; the About boxes call it themselves. The Stress and Rest copies of
// GUIUtils carry the same file.
public static class SystemDialogStyle
{
	// Space between the title bar and the content once TrimTop has moved it up.
	private const int ContentMargin = 12;

	// The frame. Call it from the constructor, before the window exists.
	public static void ApplyFrame(Form form)
	{
		if (form.FormBorderStyle == FormBorderStyle.None)
		{
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
		}
		form.MinimizeBox = false;
		form.MaximizeBox = false;
	}

	// Colours, background images and buttons. Call it when the dialog loads, after the
	// derived form's InitializeComponent has set its own colours and images.
	public static void ApplyContent(Form form)
	{
		form.BackgroundImage = null;
		form.BackColor = SystemColors.Control;
		foreach (Control control in form.Controls)
		{
			ApplyTo(control);
		}
	}

	// The skin drew its title inside the window, so the content starts well below the top
	// edge. With the title in the system title bar that band is empty: the content moves up
	// and the dialog gets shorter by the same amount. surface is a window-sized panel some
	// dialogs put their controls on (BSPBaseForm's background picture); skin lists the
	// controls to leave where they are. Nothing moves if any control is docked.
	public static void TrimTop(Form form, Control surface, params Control[] skin)
	{
		List<Control> content = new List<Control>();
		foreach (Control control in form.Controls)
		{
			if (control != surface && Array.IndexOf(skin, control) < 0)
			{
				content.Add(control);
			}
		}
		if (surface != null)
		{
			foreach (Control control in surface.Controls)
			{
				if (Array.IndexOf(skin, control) < 0)
				{
					content.Add(control);
				}
			}
		}
		if (content.Count == 0 || content.Any(c => c.Dock != DockStyle.None || c is DialogLayout.ISurface))
		{
			return;
		}
		int shift = content.Min(c => c.Top) - ContentMargin;
		if (shift <= 0)
		{
			return;
		}
		foreach (Control control in content)
		{
			bool top = (control.Anchor & AnchorStyles.Top) != 0;
			bool bottom = (control.Anchor & AnchorStyles.Bottom) != 0;
			if (top && bottom)
			{
				// Keeps its bottom edge here; the smaller dialog then lifts it by shift.
				control.SetBounds(control.Left, control.Top - shift, control.Width, control.Height + shift);
			}
			else if (top)
			{
				control.Top -= shift;
			}
			else if (!bottom)
			{
				// Unanchored: the smaller dialog moves it by half the change itself.
				control.Top -= shift - shift / 2;
			}
			// Bottom-anchored controls follow the bottom edge when the dialog shrinks.
		}
		form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height - shift);
	}

	private static void ApplyTo(Control control)
	{
		// A DialogLayout keeps its own colours (white content, grey button bar).
		if (control is DialogLayout.ISurface)
		{
			foreach (Control child in control.Controls)
			{
				ApplyTo(child);
			}
			return;
		}
		BSPImageButton button = control as BSPImageButton;
		if (button != null)
		{
			button.SystemLook = true;
		}
		// Background images were all skin (frames, gradients, pill buttons); logos and icons
		// are a PictureBox's Image, which stays.
		control.BackgroundImage = null;
		// Captions and plain containers take the dialog's own colour (the skin gave them
		// tints that matched its background picture).
		if (control is Label || control is CheckBox || control is RadioButton || control is GroupBox
			|| control.GetType() == typeof(Panel) || control is TableLayoutPanel || control is FlowLayoutPanel)
		{
			control.BackColor = Color.Transparent;
		}
		DataGridView grid = control as DataGridView;
		if (grid != null)
		{
			grid.EnableHeadersVisualStyles = true;
			grid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
			grid.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
		}
		foreach (Control child in control.Controls)
		{
			ApplyTo(child);
		}
	}
}
}
