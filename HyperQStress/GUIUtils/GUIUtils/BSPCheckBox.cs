using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPCheckBox : CheckBox
	{
		private const int SPACE_TEXT_IMAGE = 8;
		private Image[] _imageNormal = new Image[2];
		private Image[] _imagePressed = new Image[2];
		private Image[] _imageMouseOver = new Image[2];
		private Image[] _imageInactive = new Image[2];
		private bool _modified;
		private CompState state = CompState.Normal;
		private CompState _originalState = CompState.Normal;
		private Color _originalColor = Color.Black;
		private bool _antiAliasText = true;

		[Browsable(false)]
		public new Image Image
		{
			get
			{
				return base.Image;
			}
			set
			{
				base.Image = value;
			}
		}

		[Browsable(false)]
		public new ImageList ImageList
		{
			get
			{
				return base.ImageList;
			}
			set
			{
				base.ImageList = value;
			}
		}

		[Browsable(false)]
		public new int ImageIndex
		{
			get
			{
				return base.ImageIndex;
			}
			set
			{
				base.ImageIndex = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is in normal state and checked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageCheckedNormal
		{
			get
			{
				return _imageNormal[1];
			}
			set
			{
				_imageNormal[1] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox is inactive and checked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageCheckedInactive
		{
			get
			{
				return _imageInactive[1];
			}
			set
			{
				_imageInactive[1] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is pressed and checked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageCheckedPressed
		{
			get
			{
				return _imagePressed[1];
			}
			set
			{
				_imagePressed[1] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is MouseOver and checked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageCheckedMouseOver
		{
			get
			{
				return _imageMouseOver[1];
			}
			set
			{
				_imageMouseOver[1] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is in normal state and checked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUncheckedNormal
		{
			get
			{
				return _imageNormal[0];
			}
			set
			{
				_imageNormal[0] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox is inactive and unchecked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUncheckedInactive
		{
			get
			{
				return _imageInactive[0];
			}
			set
			{
				_imageInactive[0] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is pressed and unchecked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUncheckedPressed
		{
			get
			{
				return _imagePressed[0];
			}
			set
			{
				_imagePressed[0] = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the checkbox state is MouseOver and unchecked.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUncheckedMouseOver
		{
			get
			{
				return _imageMouseOver[0];
			}
			set
			{
				_imageMouseOver[0] = value;
			}
		}

		public bool Modified
		{
			get
			{
				return _modified;
			}
			set
			{
				_modified = value;
			}
		}

		public bool AntiAliasText
		{
			get
			{
				return _antiAliasText;
			}
			set
			{
				_antiAliasText = value;
			}
		}

		public BSPCheckBox()
		{
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			BackColor = Color.Transparent;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (e == null || e.Graphics == null)
			{
				return;
			}
			Image currentImage = GetCurrentImage();
			if (currentImage == null)
			{
				base.OnPaint(e);
				return;
			}
			base.OnPaintBackground(e);
			Rectangle clientRectangle = base.ClientRectangle;
			Graphics graphics = e.Graphics;
			int checkSize = SystemInformation.MenuCheckSize.Width;
			clientRectangle = ((base.CheckAlign != ContentAlignment.MiddleLeft) ? Rectangle.FromLTRB(clientRectangle.Right - checkSize - 1, (clientRectangle.Height - checkSize) / 2, clientRectangle.Right, (clientRectangle.Height + checkSize) / 2) : Rectangle.FromLTRB(0, (clientRectangle.Height - checkSize) / 2, checkSize, (clientRectangle.Height + checkSize) / 2));
			graphics.DrawImage(currentImage, clientRectangle);
			PointF pos = new PointF(0f, 0f);
			if (currentImage != null)
			{
				SizeF textSize = e.Graphics.MeasureString(Text, Font);
				pos.X = currentImage.Width + 8;
				pos.Y = ((float)base.Height - textSize.Height) / 2f;
			}
			PaintText(graphics, pos);
		}

		protected void PaintText(Graphics g, PointF pos)
		{
			if (AntiAliasText)
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				g.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			g.DrawString(Text, Font, new SolidBrush(ForeColor), pos);
		}

		private Image GetCurrentImage()
		{
			int checkedIndex = (base.Checked ? 1 : 0);
			Image image = _imageNormal[checkedIndex];
			switch (state)
			{
			case CompState.MouseOver:
				if (_imageMouseOver != null)
				{
					image = _imageMouseOver[checkedIndex];
				}
				break;
			case CompState.Pushed:
				if (_imagePressed != null)
				{
					image = _imagePressed[checkedIndex];
				}
				break;
			case CompState.Inactive:
				if (_imageInactive != null)
				{
					image = _imageInactive[checkedIndex];
				}
				else if (image != null)
				{
					_imageInactive[checkedIndex] = BSPControlFunctions.ConvertToGrayscale(new Bitmap(_imageNormal[checkedIndex]));
				}
				break;
			}
			return image;
		}

		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (base.Enabled)
			{
				state = _originalState;
				ForeColor = _originalColor;
			}
			else
			{
				_originalState = state;
				state = CompState.Inactive;
				_originalColor = ForeColor;
				ForeColor = Color.FromArgb(150, 150, 150);
			}
			Invalidate();
		}

		protected override void OnCheckedChanged(EventArgs e)
		{
			Refresh();
			_modified = !_modified;
			base.OnCheckedChanged(e);
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			state = CompState.MouseOver;
			Invalidate();
			base.OnMouseEnter(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			state = CompState.Normal;
			Invalidate();
			base.OnMouseLeave(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
			{
				state = CompState.Pushed;
				Invalidate();
				base.OnMouseDown(e);
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
			{
				state = CompState.Normal;
			}
			Invalidate();
			base.OnMouseUp(e);
		}
	}
}
