using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{

public partial class BSPBaseTransparentForm : Form
{
	private IContainer components;

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ActiveCaption;
		base.ClientSize = new System.Drawing.Size(284, 261);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "BSPBaseTransparentForm";
		this.Text = "BSPBaseTransparentForm";
		base.ResumeLayout(false);
	}

	public BSPBaseTransparentForm()
	{
		InitializeComponent();
	}
}
}
