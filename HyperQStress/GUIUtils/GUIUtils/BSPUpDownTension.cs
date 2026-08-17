using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPUpDownTension : UserControl
	{
		public delegate void ChangeValue(object sender, TensionsScale value);

		public delegate void UpClick(object sender, EventArgs e);

		public delegate void DownClick(object sender, EventArgs e);

		private TensionsScale _tensionScale = TensionsScale.scale_10_mm_mV;

		private string[] TensionsScaleString = new string[4] { "5 mm/mV", "10 mm/mV", "20 mm/mV", "40 mm/mV" };

		private IContainer components;

		private BSPImageButton buttonAdd;

		private BSPImageButton buttonMinus;

		private BSPVerticalLabel label;

		[Browsable(false)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Scale of tension in mm/sec")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public TensionsScale TensionScale
		{
			get
			{
				return _tensionScale;
			}
			set
			{
				if (_tensionScale != value)
				{
					_tensionScale = value;
					UpdateLabel();
					if (this.OnChangeValue != null)
					{
						this.OnChangeValue(this, _tensionScale);
					}
				}
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is normal state")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUpNormal
		{
			get
			{
				return buttonAdd.ImageNormal;
			}
			set
			{
				buttonAdd.ImageNormal = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is pressed")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUpPressed
		{
			get
			{
				return buttonAdd.ImagePressed;
			}
			set
			{
				buttonAdd.ImagePressed = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is Mouse Over")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageUpMouseOver
		{
			get
			{
				return buttonAdd.ImageMouseOver;
			}
			set
			{
				buttonAdd.ImageMouseOver = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is normal state")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageDownNormal
		{
			get
			{
				return buttonMinus.ImageNormal;
			}
			set
			{
				buttonMinus.ImageNormal = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is pressed")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageDownPressed
		{
			get
			{
				return buttonMinus.ImagePressed;
			}
			set
			{
				buttonMinus.ImagePressed = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Image to be displayed while the button state is Mouse Over")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageDownMouseOver
		{
			get
			{
				return buttonMinus.ImageMouseOver;
			}
			set
			{
				buttonMinus.ImageMouseOver = value;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Background image of the center")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Image ImageLabel
		{
			get
			{
				return label.Image;
			}
			set
			{
				label.Image = value;
			}
		}

		public event ChangeValue OnChangeValue;

		public event UpClick ButtonUpClick;

		public event DownClick ButtonDownClick;

		public BSPUpDownTension()
		{
			InitializeComponent();
			UpdateLabel();
			buttonAdd.MouseMove += OnMouseMove;
			buttonMinus.MouseMove += OnMouseMove;
			label.MouseMove += OnMouseMove;
		}

		private void OnMouseMove(object sender, MouseEventArgs e)
		{
			base.OnMouseMove(e);
		}

		private void UpdateLabel()
		{
			label.Text = TensionsScaleString[(int)_tensionScale];
			Refresh();
		}

		private void buttonMinus_Click(object sender, EventArgs e)
		{
			if (TensionScale > TensionsScale.scale_5_mm_mV)
			{
				TensionScale--;
			}
			else
			{
				TensionScale = TensionsScale.scale_5_mm_mV;
			}
			if (this.ButtonDownClick != null)
			{
				this.ButtonDownClick(this, e);
			}
		}

		private void ButtonAdd_Click(object sender, EventArgs e)
		{
			if (TensionScale < TensionsScale.scale_40_mm_mV)
			{
				TensionScale++;
			}
			else
			{
				TensionScale = TensionsScale.scale_40_mm_mV;
			}
			if (this.ButtonUpClick != null)
			{
				this.ButtonUpClick(this, e);
			}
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
			this.buttonAdd = new GUIUtils.BSPImageButton();
			this.buttonMinus = new GUIUtils.BSPImageButton();
			this.label = new GUIUtils.BSPVerticalLabel();
			base.SuspendLayout();
			this.buttonAdd.BackColor = System.Drawing.Color.Transparent;
			this.buttonAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonAdd.Down = false;
			this.buttonAdd.FlatAppearance.BorderSize = 0;
			this.buttonAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonAdd.Font = new System.Drawing.Font("Courier New", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonAdd.FontColorInactive = System.Drawing.Color.Black;
			this.buttonAdd.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonAdd.FontColorNormal = System.Drawing.Color.Black;
			this.buttonAdd.FontColorPressed = System.Drawing.Color.Black;
			this.buttonAdd.ForeColor = System.Drawing.Color.Black;
			this.buttonAdd.IconInactive = null;
			this.buttonAdd.IconMouseOver = null;
			this.buttonAdd.IconNormal = null;
			this.buttonAdd.IconPressed = null;
			this.buttonAdd.Image = null;
			this.buttonAdd.ImageInactive = null;
			this.buttonAdd.ImageMouseOver = GUIUtils.Resource._844_zoom_ctrl_minus_v_MO;
			this.buttonAdd.ImageNormal = null;
			this.buttonAdd.ImagePressed = GUIUtils.Resource._844_zoom_ctrl_minus_v_P;
			this.buttonAdd.Location = new System.Drawing.Point(5, 2);
			this.buttonAdd.Name = "buttonAdd";
			this.buttonAdd.OffsetPressedContent = true;
			this.buttonAdd.PressedDisable = 0;
			this.buttonAdd.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonAdd.Size = new System.Drawing.Size(30, 27);
			this.buttonAdd.StretchImage = false;
			this.buttonAdd.TabIndex = 6;
			this.buttonAdd.UseVisualStyleBackColor = true;
			this.buttonAdd.Click += new System.EventHandler(ButtonAdd_Click);
			this.buttonMinus.BackColor = System.Drawing.Color.Transparent;
			this.buttonMinus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonMinus.Down = false;
			this.buttonMinus.FlatAppearance.BorderSize = 0;
			this.buttonMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonMinus.Font = new System.Drawing.Font("Courier New", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonMinus.FontColorInactive = System.Drawing.Color.FromArgb(0, 0, 192);
			this.buttonMinus.FontColorMouseOver = System.Drawing.Color.FromArgb(0, 0, 192);
			this.buttonMinus.FontColorNormal = System.Drawing.Color.FromArgb(0, 0, 192);
			this.buttonMinus.FontColorPressed = System.Drawing.Color.FromArgb(0, 0, 192);
			this.buttonMinus.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			this.buttonMinus.IconInactive = null;
			this.buttonMinus.IconMouseOver = null;
			this.buttonMinus.IconNormal = null;
			this.buttonMinus.IconPressed = null;
			this.buttonMinus.Image = null;
			this.buttonMinus.ImageInactive = null;
			this.buttonMinus.ImageMouseOver = GUIUtils.Resource._843_zoom_ctrl_minus_v_MO;
			this.buttonMinus.ImageNormal = null;
			this.buttonMinus.ImagePressed = GUIUtils.Resource._843_zoom_ctrl_minus_v_P;
			this.buttonMinus.Location = new System.Drawing.Point(5, 74);
			this.buttonMinus.Name = "buttonMinus";
			this.buttonMinus.OffsetPressedContent = true;
			this.buttonMinus.PressedDisable = 0;
			this.buttonMinus.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonMinus.Size = new System.Drawing.Size(30, 25);
			this.buttonMinus.StretchImage = false;
			this.buttonMinus.TabIndex = 4;
			this.buttonMinus.UseVisualStyleBackColor = true;
			this.buttonMinus.Click += new System.EventHandler(buttonMinus_Click);
			this.label.AntiAlias = false;
			this.label.BackColor = System.Drawing.Color.Transparent;
			this.label.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label.LeftDirection = true;
			this.label.Location = new System.Drawing.Point(8, 33);
			this.label.Name = "label";
			this.label.Size = new System.Drawing.Size(24, 42);
			this.label.TabIndex = 7;
			this.label.Text = "10 mm/mV";
			this.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			this.BackgroundImage = GUIUtils.Resource._842_zoom_ctrl_vertical_N;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			base.Controls.Add(this.buttonAdd);
			base.Controls.Add(this.buttonMinus);
			base.Controls.Add(this.label);
			this.Font = new System.Drawing.Font("Tahoma", 8f);
			base.Name = "BSPUpDownTension";
			base.Size = new System.Drawing.Size(41, 106);
			base.ResumeLayout(false);
		}
	}
}
