using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class MenuForm : Form
	{
		private bool _closeParent = true;

		public MenuForm ParentMenu;

		private IContainer components;

		protected Panel panelBackground;

		public MenuForm()
		{
			InitializeComponent();
			base.Opacity = 0.99;
			SetStyle(ControlStyles.UserPaint, value: true);
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			SetStyle(ControlStyles.ResizeRedraw, value: true);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (!base.DesignMode)
			{
				e.Graphics.CopyFromScreen(PointToScreen(new Point(0, 0)), new Point(0, 0), base.Size);
			}
		}

		private void MenuForm_Deactivate(object sender, EventArgs e)
		{
			if (base.OwnedForms.Length == 0)
			{
				base.Visible = false;
			}
			if (ParentMenu != null && _closeParent)
			{
				ParentMenu.Visible = false;
			}
		}

		public void CloseAndLeaveMe()
		{
			_closeParent = false;
			Close();
		}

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
			this.panelBackground = new System.Windows.Forms.Panel();
			base.SuspendLayout();
			this.panelBackground.BackColor = System.Drawing.Color.Transparent;
			this.panelBackground.BackgroundImage = GUIUtils.Resource._142_Tools_Submenu;
			this.panelBackground.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelBackground.Location = new System.Drawing.Point(0, 0);
			this.panelBackground.Name = "panelBackground";
			this.panelBackground.Size = new System.Drawing.Size(188, 154);
			this.panelBackground.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			base.ClientSize = new System.Drawing.Size(188, 154);
			base.ControlBox = false;
			base.Controls.Add(this.panelBackground);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "MenuForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			base.Deactivate += new System.EventHandler(MenuForm_Deactivate);
			base.ResumeLayout(false);
		}
	}
}
