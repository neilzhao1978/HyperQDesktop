using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPBaseForm : Form
	{
		private bool _transparent;
		private bool _showCloseButton = true;
		protected bool _isDragging;
		private Point _draggingStartPoint = new Point(0, 0);
		private IContainer components;
		private const int WM_SETICON = 128;
		private const int GW_OWNER = 4;
		private const int ICON_SMALL = 0;
		private const int ICON_BIG = 1;
		private IntPtr _owner;
		protected Label labelTitle;
		protected PictureBox pictureBackground;
		protected BSPImageButton buttonClose;

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Show transparent background")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool Transparent
		{
			get
			{
				return _transparent;
			}
			set
			{
				_transparent = value;
				Refresh();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Show Close Button")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool ShowCloseButton
		{
			get
			{
				return _showCloseButton;
			}
			set
			{
				_showCloseButton = value;
				base.ControlBox = value;
			}
		}

		public new double Opacity => 1.0;

		public BSPBaseForm()
		{
			InitializeComponent();
			pictureBackground.Controls.Add(labelTitle);
			pictureBackground.Controls.Add(buttonClose);
			// A standard Windows dialog (SystemDialogStyle): the skin - background picture, drawn
			// title and close button, dragging by the background, near-opaque layered window - is
			// off. The title goes to the system title bar.
			labelTitle.Visible = false;
			buttonClose.Visible = false;
			pictureBackground.MouseDown -= BSPBaseForm_MouseDown;
			pictureBackground.MouseMove -= BSPBaseForm_MouseMove;
			pictureBackground.MouseUp -= BSPBaseForm_MouseUp;
			labelTitle.TextChanged += delegate
			{
				Text = labelTitle.Text;
			};
			SystemDialogStyle.ApplyFrame(this);
			SetStyle(ControlStyles.UserPaint, value: true);
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			SetStyle(ControlStyles.ResizeRedraw, value: true);
			base.ControlBox = _showCloseButton;
			buttonClose.Location = new Point(base.Width - 23, 8);
			buttonClose.BringToFront();
		}

		// After the derived form has set its own colours and images.
		protected override void OnLoad(EventArgs e)
		{
			_transparent = false;
			pictureBackground.BackgroundImage = null;
			pictureBackground.BackColor = SystemColors.Control;
			// A derived designer may have reset the caption after the title was set.
			if (labelTitle.Text.Length > 0 && labelTitle.Text != "Title")
			{
				Text = labelTitle.Text;
			}
			SystemDialogStyle.ApplyContent(this);
			base.OnLoad(e);
			// After the Load handlers, which may still place controls.
			SystemDialogStyle.TrimTop(this, pictureBackground, labelTitle, buttonClose);
		}

		protected override void OnLocationChanged(EventArgs e)
		{
			base.OnLocationChanged(e);
			Invalidate();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.DesignMode || !_transparent)
			{
				base.OnPaint(e);
			}
			else
			{
				e.Graphics.CopyFromScreen(PointToScreen(new Point(0, 0)), new Point(0, 0), base.Size);
			}
		}

		protected DateTime toDateTime(string d, string df)
		{
			return DateTime.ParseExact(d, df, CultureInfo.InvariantCulture);
		}

		protected virtual void BSPBaseForm_MouseDown(object sender, MouseEventArgs e)
		{
			_isDragging = true;
			_draggingStartPoint.X = e.X;
			_draggingStartPoint.Y = e.Y;
		}

		protected virtual void BSPBaseForm_MouseUp(object sender, MouseEventArgs e)
		{
			_isDragging = false;
		}

		protected virtual void BSPBaseForm_MouseMove(object sender, MouseEventArgs e)
		{
			if (_isDragging)
			{
				base.Left += e.X - _draggingStartPoint.X;
				base.Top += e.Y - _draggingStartPoint.Y;
			}
		}

		protected virtual void buttonClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				buttonClose_Click(this, null);
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private void BSPBaseForm_Activated(object sender, EventArgs e)
		{
			base.Location = new Point(base.Location.X, base.Location.Y - 1);
			base.Location = new Point(base.Location.X, base.Location.Y + 1);
			Invalidate();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		[DllImport("user32.dll")]
		private static extern int SendMessage(IntPtr hwnd, int message, int wParam, IntPtr lParam);

		[DllImport("user32.dll", ExactSpelling = true)]
		private static extern IntPtr GetWindow(IntPtr hwnd, int cmd);

		private static IntPtr GetTopLevelOwner(Control c)
		{
			IntPtr ownerHandle = c.Handle;
			IntPtr handle = c.Handle;
			while (handle != (IntPtr)0)
			{
				handle = GetWindow(handle, 4);
				if (handle != (IntPtr)0)
				{
					ownerHandle = handle;
				}
			}
			return ownerHandle;
		}

		private void BSPBaseForm_Load(object sender, EventArgs e)
		{
			_owner = GetTopLevelOwner(this);
			_ = base.Modal;
		}

		private void BSPBaseForm_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.BSPBaseForm));
			this.labelTitle = new System.Windows.Forms.Label();
			this.pictureBackground = new System.Windows.Forms.PictureBox();
			this.buttonClose = new GUIUtils.BSPImageButton();
			((System.ComponentModel.ISupportInitialize)this.pictureBackground).BeginInit();
			base.SuspendLayout();
			this.labelTitle.AutoSize = true;
			this.labelTitle.BackColor = System.Drawing.Color.Transparent;
			this.labelTitle.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold);
			this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.labelTitle.Location = new System.Drawing.Point(18, 17);
			this.labelTitle.Name = "labelTitle";
			this.labelTitle.Size = new System.Drawing.Size(41, 17);
			this.labelTitle.TabIndex = 3;
			this.labelTitle.Text = "Title";
			this.pictureBackground.BackColor = System.Drawing.Color.Transparent;
			this.pictureBackground.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBackground.BackgroundImage");
			this.pictureBackground.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pictureBackground.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pictureBackground.ErrorImage = null;
			this.pictureBackground.InitialImage = null;
			this.pictureBackground.Location = new System.Drawing.Point(0, 0);
			this.pictureBackground.Name = "pictureBackground";
			this.pictureBackground.Size = new System.Drawing.Size(291, 283);
			this.pictureBackground.TabIndex = 5;
			this.pictureBackground.TabStop = false;
			this.pictureBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPBaseForm_MouseMove);
			this.pictureBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(BSPBaseForm_MouseDown);
			this.pictureBackground.MouseUp += new System.Windows.Forms.MouseEventHandler(BSPBaseForm_MouseUp);
			this.buttonClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.buttonClose.BackColor = System.Drawing.Color.Transparent;
			this.buttonClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonClose.BackgroundImage");
			this.buttonClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonClose.Down = false;
			this.buttonClose.FlatAppearance.BorderSize = 0;
			this.buttonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonClose.FontColorInactive = System.Drawing.Color.Black;
			this.buttonClose.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonClose.FontColorNormal = System.Drawing.Color.Black;
			this.buttonClose.FontColorPressed = System.Drawing.Color.Black;
			this.buttonClose.ForeColor = System.Drawing.Color.Black;
			this.buttonClose.IconInactive = null;
			this.buttonClose.IconMouseOver = null;
			this.buttonClose.IconNormal = null;
			this.buttonClose.IconPressed = null;
			this.buttonClose.Image = null;
			this.buttonClose.ImageInactive = null;
			this.buttonClose.ImageMouseOver = null;
			this.buttonClose.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonClose.ImageNormal");
			this.buttonClose.ImagePressed = null;
			this.buttonClose.Location = new System.Drawing.Point(261, 17);
			this.buttonClose.Name = "buttonClose";
			this.buttonClose.OffsetPressedContent = true;
			this.buttonClose.PressedDisable = 0;
			this.buttonClose.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonClose.Size = new System.Drawing.Size(11, 11);
			this.buttonClose.StretchImage = false;
			this.buttonClose.TabIndex = 6;
			this.buttonClose.TabStop = false;
			this.buttonClose.UseVisualStyleBackColor = true;
			this.buttonClose.Click += new System.EventHandler(buttonClose_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
			base.ClientSize = new System.Drawing.Size(291, 283);
			base.Controls.Add(this.buttonClose);
			base.Controls.Add(this.labelTitle);
			base.Controls.Add(this.pictureBackground);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "BSPBaseForm";
			base.Load += new System.EventHandler(BSPBaseForm_Load);
			base.Activated += new System.EventHandler(BSPBaseForm_Activated);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(BSPBaseForm_FormClosed);
			((System.ComponentModel.ISupportInitialize)this.pictureBackground).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
