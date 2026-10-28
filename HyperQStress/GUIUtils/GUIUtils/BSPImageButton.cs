using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPImageButton : Button
	{
		public delegate void OnMouseUpCallback(MouseEventArgs e);
		private const int SPACE_TEXT_IMAGE = 5;
		private Image _imageNormal;
		private Image _imagePressed;
		private Image _imageMouseOver;
		private Image _imageInactive;
		private Image _iconNormal;
		private Image _iconPressed;
		private Image _iconMouseOver;
		private Image _iconInactive;
		private Color _fontColorNormal = Color.Black;
		private Color _fontColorPressed = Color.Black;
		private Color _fontColorMouseOver = Color.Black;
		private Color _fontColorInactive = Color.Black;
		private bool _stretchImage;
		private bool _offsetPressedContent = true;
		private CompState _btnState = CompState.Normal;
		private bool _capturingMouse;
		private GraphicsPath _gpath;
		private BtnShape _shape = BtnShape.Rectangle;
		private bool _down;
		private int _pressedDisable;
		private Timer _disableTimer;
		private Container components;

		private bool _systemLook;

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
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = (_systemLook ? null : value);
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

		[Browsable(false)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("stretch the impage to the size of the button")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool StretchImage
		{
			get
			{
				return _stretchImage;
			}
			set
			{
				_stretchImage = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Set to true if to offset image/text when button is pressed")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool OffsetPressedContent
		{
			get
			{
				return _offsetPressedContent;
			}
			set
			{
				_offsetPressedContent = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Change the state to down (Pushed) of the button")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool Down
		{
			get
			{
				return _down;
			}
			set
			{
				_down = value;
				SetState(CompState.Normal);
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Shape of the real image to be consistent with the clickable region")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public BtnShape Shape
		{
			get
			{
				return _shape;
			}
			set
			{
				_shape = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is in normal state")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageNormal
		{
			get
			{
				return _imageNormal;
			}
			set
			{
				_imageNormal = value;
				UpdateCurrentImage();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button is inactive")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageInactive
		{
			get
			{
				return _imageInactive;
			}
			set
			{
				_imageInactive = value;
				UpdateCurrentImage();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is pressed")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImagePressed
		{
			get
			{
				return _imagePressed;
			}
			set
			{
				_imagePressed = value;
				UpdateCurrentImage();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is MouseOver")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageMouseOver
		{
			get
			{
				return _imageMouseOver;
			}
			set
			{
				_imageMouseOver = value;
				UpdateCurrentImage();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is MouseOver")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image IconNormal
		{
			get
			{
				return _iconNormal;
			}
			set
			{
				_iconNormal = value;
				UpdateCurrentIcon();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is MouseOver")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image IconInactive
		{
			get
			{
				return _iconInactive;
			}
			set
			{
				_iconInactive = value;
				UpdateCurrentIcon();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is MouseOver")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image IconPressed
		{
			get
			{
				return _iconPressed;
			}
			set
			{
				_iconPressed = value;
				UpdateCurrentIcon();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is MouseOver")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image IconMouseOver
		{
			get
			{
				return _iconMouseOver;
			}
			set
			{
				_iconMouseOver = value;
				UpdateCurrentIcon();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Font to be displayed with the normal image.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Color FontColorNormal
		{
			get
			{
				return _fontColorNormal;
			}
			set
			{
				_fontColorNormal = value;
				UpdateCurrentFont();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Font to be displayed with the inactive image.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Color FontColorInactive
		{
			get
			{
				return _fontColorInactive;
			}
			set
			{
				_fontColorInactive = value;
				UpdateCurrentFont();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Font to be displayed with the pressed image.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Color FontColorPressed
		{
			get
			{
				return _fontColorPressed;
			}
			set
			{
				_fontColorPressed = value;
				UpdateCurrentFont();
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Font to be displayed with the MouseOver image.")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Color FontColorMouseOver
		{
			get
			{
				return _fontColorMouseOver;
			}
			set
			{
				_fontColorMouseOver = value;
				UpdateCurrentFont();
			}
		}

		public int PressedDisable
		{
			get
			{
				return _pressedDisable;
			}
			set
			{
				_pressedDisable = value;
			}
		}

		// Drawn as a standard Windows push button: system colours and theme, the button text and
		// its Image (an icon such as the search arrows), and no background image. The dialogs turn
		// it on through SystemDialogStyle.
		[Browsable(false)]
		public bool SystemLook
		{
			get
			{
				return _systemLook;
			}
			set
			{
				_systemLook = value;
				if (value)
				{
					base.FlatStyle = FlatStyle.Standard;
					BackColor = SystemColors.Control;
					base.UseVisualStyleBackColor = true;
					base.ForeColor = SystemColors.ControlText;
					base.BackgroundImage = null;
					base.Region = null;
				}
				Invalidate();
			}
		}

		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				if (_disableTimer != null)
				{
					_disableTimer.Stop();
				}
			}
		}

		public BSPImageButton()
		{
			base.FlatStyle = FlatStyle.Flat;
			base.FlatAppearance.BorderSize = 0;
			BackColor = Color.Transparent;
			BackgroundImageLayout = ImageLayout.Center;
			InitializeComponent();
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
			this.components = new System.ComponentModel.Container();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (_systemLook)
			{
				base.OnPaint(e);
				return;
			}
			if (e != null && e.Graphics != null)
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				Rectangle clientRectangle = base.ClientRectangle;
				base.OnPaintBackground(e);
				clientRectangle.X += base.Padding.Left;
				clientRectangle.Y += base.Padding.Top;
				clientRectangle.Width -= base.Padding.Horizontal;
				clientRectangle.Height -= base.Padding.Vertical;
				StringFormat stringFormat = new StringFormat();
				stringFormat.Alignment = BSPControlFunctions.ConvertToHorAlign(TextAlign);
				stringFormat.LineAlignment = BSPControlFunctions.ConvertToVertAlign(TextAlign);
				PaintImageIcon(graphics, clientRectangle, stringFormat);
				PaintText(graphics, clientRectangle, stringFormat);
			}
		}

		protected void PaintImageIcon(Graphics g, Rectangle rect, StringFormat format)
		{
			if (base.Image != null)
			{
				rect.Width -= base.Image.Width;
				rect.Height -= base.Image.Height;
				if (Text != "")
				{
					SizeF textSize = g.MeasureString(Text, Font);
					rect.Width -= (int)(textSize.Width + 5f);
				}
				int imageX = rect.X;
				int imageY = rect.Y;
				switch (format.Alignment)
				{
				case StringAlignment.Center:
					imageX += rect.Width / 2;
					break;
				case StringAlignment.Far:
					imageX += rect.Width;
					break;
				}
				switch (format.LineAlignment)
				{
				case StringAlignment.Center:
					imageY += rect.Height / 2;
					break;
				case StringAlignment.Far:
					imageY += rect.Height;
					break;
				}
				g.DrawImage(rect: new Rectangle(imageX, imageY, base.Image.Width, base.Image.Height), image: base.Image);
			}
		}

		protected void PaintText(Graphics g, Rectangle textRect, StringFormat format)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.TextRenderingHint = TextRenderingHint.AntiAlias;
			Rectangle rectangle = textRect;
			if (base.Image != null)
			{
				rectangle.X += base.Image.Width + 5;
				rectangle.Width -= base.Image.Width + 5;
			}
			if (format.LineAlignment != StringAlignment.Center && _shape == BtnShape.Ellipse)
			{
				rectangle.Inflate(-(int)((double)rectangle.Width / 7.5), -(int)((double)rectangle.Height / 7.5));
			}
			if (_btnState == CompState.Pushed && _offsetPressedContent)
			{
				rectangle.Offset(1, 1);
			}
			g.DrawString(Text, Font, new SolidBrush(ForeColor), rectangle, format);
		}

		protected virtual void SetClickableRegion()
		{
			_gpath = new GraphicsPath();
			if (_shape == BtnShape.Ellipse)
			{
				_gpath.AddEllipse(base.ClientRectangle);
			}
			else
			{
				_gpath.AddRectangle(base.ClientRectangle);
			}
			base.Region = new Region(_gpath);
		}

		public void UpdateState()
		{
			SetState(_btnState);
		}

		public void SetState(CompState state)
		{
			if (_down)
			{
				state = CompState.Pushed;
			}
			_btnState = state;
			UpdateCurrentImage();
			UpdateCurrentIcon();
			UpdateCurrentFont();
		}

		public void Disable(int numMiliiSec)
		{
			if (Enabled && numMiliiSec > 0)
			{
				Enabled = false;
				ActivateDisableTimer(numMiliiSec);
			}
		}

		private void ActivateDisableTimer(int numMiliiSec)
		{
			if (_disableTimer == null)
			{
				_disableTimer = new Timer();
				_disableTimer.Tick += EnableButton;
			}
			_disableTimer.Stop();
			_disableTimer.Interval = numMiliiSec;
			_disableTimer.Start();
		}

		private void EnableButton(object sender, EventArgs e)
		{
			Enabled = true;
		}

		private void UpdateCurrentFont()
		{
			if (_systemLook)
			{
				return;
			}
			if (!Enabled)
			{
				base.ForeColor = _fontColorInactive;
				return;
			}
			switch (_btnState)
			{
			case CompState.Normal:
				base.ForeColor = _fontColorNormal;
				break;
			case CompState.Pushed:
				base.ForeColor = _fontColorPressed;
				break;
			case CompState.MouseOver:
				base.ForeColor = _fontColorMouseOver;
				break;
			}
		}

		private void UpdateCurrentImage()
		{
			if (_systemLook)
			{
				base.BackgroundImage = null;
				return;
			}
			Image backgroundImage = _imageNormal;
			if (!Enabled)
			{
				if (_imageInactive != null)
				{
					backgroundImage = _imageInactive;
				}
				else if (_imageNormal != null)
				{
					_imageInactive = BSPControlFunctions.ConvertToGrayscale(new Bitmap(_imageNormal));
				}
			}
			else
			{
				switch (_btnState)
				{
				case CompState.MouseOver:
					if (_imageMouseOver != null)
					{
						backgroundImage = _imageMouseOver;
					}
					break;
				case CompState.Pushed:
					if (_imagePressed != null)
					{
						backgroundImage = _imagePressed;
					}
					break;
				}
			}
			base.BackgroundImage = backgroundImage;
		}

		private void UpdateCurrentIcon()
		{
			Image image = _iconNormal;
			if (!Enabled)
			{
				if (_iconInactive != null)
				{
					image = _iconInactive;
				}
				else if (_iconNormal != null)
				{
					_iconInactive = BSPControlFunctions.ConvertToGrayscale(new Bitmap(_iconNormal));
				}
			}
			else
			{
				switch (_btnState)
				{
				case CompState.MouseOver:
					if (_iconMouseOver != null)
					{
						image = _iconMouseOver;
					}
					break;
				case CompState.Pushed:
					if (_iconPressed != null)
					{
						image = _iconPressed;
					}
					break;
				}
			}
			base.Image = image;
		}

		protected override void OnMouseClick(MouseEventArgs e)
		{
			base.OnMouseClick(e);
			if (_pressedDisable > 0)
			{
				ActivateDisableTimer(_pressedDisable);
			}
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			base.Capture = true;
			_capturingMouse = true;
			SetState(CompState.Pushed);
			Invalidate();
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			SetState(CompState.Normal);
			Invalidate();
			_capturingMouse = false;
			base.Capture = false;
			Invalidate();
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			if (_btnState != CompState.MouseOver)
			{
				SetState(CompState.MouseOver);
				Invalidate();
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (!_capturingMouse)
			{
				SetState(CompState.Normal);
				Invalidate();
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (_capturingMouse)
			{
				Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
				SetState(CompState.Normal);
				if (e.X >= rectangle.Left && e.X <= rectangle.Right && e.Y >= rectangle.Top && e.Y <= rectangle.Bottom)
				{
					SetState(CompState.Pushed);
				}
				base.Capture = true;
				Invalidate();
			}
			else if (_btnState != CompState.MouseOver)
			{
				SetState(CompState.MouseOver);
				Invalidate();
			}
		}

		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			UpdateState();
			Invalidate();
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (Enabled)
			{
				SetState(CompState.Normal);
			}
			Invalidate();
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (Enabled)
			{
				SetState(CompState.MouseOver);
			}
			Invalidate();
		}
	}
}
