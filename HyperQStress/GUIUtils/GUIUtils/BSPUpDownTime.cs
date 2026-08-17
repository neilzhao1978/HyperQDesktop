using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPUpDownTime : UserControl
	{
		public delegate void ChangeValue(object sender, TimesScale value);

		public delegate void UpClick(object sender, EventArgs e);

		public delegate void DownClick(object sender, EventArgs e);

		private TimesScale _timeScale = TimesScale.scale_25_mm_sec;

		private string[] TimesScaleString = new string[4] { "12.5 mm/sec", "25 mm/sec", "50 mm/sec", "100 mm/sec" };

		private IContainer components;

		private BSPImageButton buttonDown;

		private Label label;

		private BSPImageButton buttonAdd;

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
		public TimesScale TimeScale
		{
			get
			{
				return _timeScale;
			}
			set
			{
				if (_timeScale != value)
				{
					_timeScale = value;
					UpdateLabel();
					if (this.OnChangeValue != null)
					{
						this.OnChangeValue(this, _timeScale);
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
				return buttonDown.ImageNormal;
			}
			set
			{
				buttonDown.ImageNormal = value;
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
				return buttonDown.ImagePressed;
			}
			set
			{
				buttonDown.ImagePressed = value;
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
				return buttonDown.ImageMouseOver;
			}
			set
			{
				buttonDown.ImageMouseOver = value;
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

		public BSPUpDownTime()
		{
			InitializeComponent();
			UpdateLabel();
			buttonAdd.MouseMove += OnMouseMove;
			buttonDown.MouseMove += OnMouseMove;
			label.MouseMove += OnMouseMove;
		}

		private void OnMouseMove(object sender, MouseEventArgs e)
		{
			base.OnMouseMove(e);
		}

		private void UpdateLabel()
		{
			label.Text = TimesScaleString[(int)_timeScale];
			Refresh();
		}

		private void buttonMinus_Click(object sender, EventArgs e)
		{
			if (TimeScale > TimesScale.scale_12_5_mm_sec)
			{
				TimeScale--;
			}
			else
			{
				TimeScale = TimesScale.scale_12_5_mm_sec;
			}
			if (this.ButtonDownClick != null)
			{
				this.ButtonDownClick(this, e);
			}
		}

		private void ButtonAdd_Click(object sender, EventArgs e)
		{
			if (TimeScale < TimesScale.scale_100_mm_sec)
			{
				TimeScale++;
			}
			else
			{
				TimeScale = TimesScale.scale_100_mm_sec;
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
			this.label = new System.Windows.Forms.Label();
			this.buttonAdd = new GUIUtils.BSPImageButton();
			this.buttonDown = new GUIUtils.BSPImageButton();
			base.SuspendLayout();
			this.label.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label.Location = new System.Drawing.Point(30, 9);
			this.label.Name = "label";
			this.label.Size = new System.Drawing.Size(48, 26);
			this.label.TabIndex = 2;
			this.label.Text = "25 mm/sec";
			this.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.buttonAdd.BackColor = System.Drawing.Color.Transparent;
			this.buttonAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonAdd.Down = false;
			this.buttonAdd.FlatAppearance.BorderSize = 0;
			this.buttonAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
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
			this.buttonAdd.ImageMouseOver = GUIUtils.Resource._840_zoom_ctrl_plus_h_MO;
			this.buttonAdd.ImageNormal = null;
			this.buttonAdd.ImagePressed = GUIUtils.Resource._840_zoom_ctrl_plus_h_P;
			this.buttonAdd.Location = new System.Drawing.Point(75, 0);
			this.buttonAdd.Name = "buttonAdd";
			this.buttonAdd.OffsetPressedContent = true;
			this.buttonAdd.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonAdd.Size = new System.Drawing.Size(27, 43);
			this.buttonAdd.StretchImage = false;
			this.buttonAdd.TabIndex = 3;
			this.buttonAdd.UseVisualStyleBackColor = true;
			this.buttonAdd.Click += new System.EventHandler(ButtonAdd_Click);
			this.buttonDown.BackColor = System.Drawing.Color.Transparent;
			this.buttonDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonDown.Down = false;
			this.buttonDown.FlatAppearance.BorderSize = 0;
			this.buttonDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonDown.FontColorInactive = System.Drawing.Color.Black;
			this.buttonDown.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonDown.FontColorNormal = System.Drawing.Color.Black;
			this.buttonDown.FontColorPressed = System.Drawing.Color.Black;
			this.buttonDown.ForeColor = System.Drawing.Color.Black;
			this.buttonDown.IconInactive = null;
			this.buttonDown.IconMouseOver = null;
			this.buttonDown.IconNormal = null;
			this.buttonDown.IconPressed = null;
			this.buttonDown.Image = null;
			this.buttonDown.ImageInactive = null;
			this.buttonDown.ImageMouseOver = GUIUtils.Resource._839_zoom_ctrl_minus_h_MO;
			this.buttonDown.ImageNormal = null;
			this.buttonDown.ImagePressed = GUIUtils.Resource._839_zoom_ctrl_minus_h_P;
			this.buttonDown.Location = new System.Drawing.Point(0, 0);
			this.buttonDown.Name = "buttonDown";
			this.buttonDown.OffsetPressedContent = true;
			this.buttonDown.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonDown.Size = new System.Drawing.Size(30, 43);
			this.buttonDown.StretchImage = false;
			this.buttonDown.TabIndex = 0;
			this.buttonDown.UseVisualStyleBackColor = true;
			this.buttonDown.Click += new System.EventHandler(buttonMinus_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			this.BackgroundImage = GUIUtils.Resource._838_zoom_ctrl_horizontal_N;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			base.Controls.Add(this.buttonAdd);
			base.Controls.Add(this.label);
			base.Controls.Add(this.buttonDown);
			base.Name = "BSPUpDownTime";
			base.Size = new System.Drawing.Size(102, 43);
			base.ResumeLayout(false);
		}
	}
}
