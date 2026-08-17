using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPLeadComboBox : UserControl
	{
		public delegate void ClickControl(object sender);

		private int _leadSelected;

		public static string[] LeadName = new string[12]
		{
			"I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4",
			"V5", "V6"
		};

		private Font _font;

		private Color _foreColor;

		private IContainer components;

		private Label label;

		[Browsable(true)]
		[Category("Appearance")]
		[Description("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public new Font Font
		{
			get
			{
				return _font;
			}
			set
			{
				_font = value;
				label.Font = _font;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public new Color ForeColor
		{
			get
			{
				return _foreColor;
			}
			set
			{
				_foreColor = value;
				label.ForeColor = _foreColor;
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int LeadSelected
		{
			get
			{
				return _leadSelected;
			}
			set
			{
				if (value >= 0 && value <= 11)
				{
					_leadSelected = value;
					label.Text = LeadName[value];
				}
			}
		}

		public event ClickControl OnClickControl;

		public BSPLeadComboBox()
		{
			InitializeComponent();
		}

		private void BSPLeadComboBox_Click(object sender, EventArgs e)
		{
			if (this.OnClickControl != null)
			{
				this.OnClickControl(sender);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.BSPLeadComboBox));
			this.label = new System.Windows.Forms.Label();
			base.SuspendLayout();
			this.label.BackColor = System.Drawing.Color.Transparent;
			this.label.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label.Location = new System.Drawing.Point(0, 0);
			this.label.Name = "label";
			this.label.Size = new System.Drawing.Size(32, 18);
			this.label.TabIndex = 0;
			this.label.Text = "aVR";
			this.label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label.Click += new System.EventHandler(BSPLeadComboBox_Click);
			this.label.DoubleClick += new System.EventHandler(BSPLeadComboBox_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
			base.Controls.Add(this.label);
			base.Name = "BSPLeadComboBox";
			base.Size = new System.Drawing.Size(49, 18);
			base.Click += new System.EventHandler(BSPLeadComboBox_Click);
			base.DoubleClick += new System.EventHandler(BSPLeadComboBox_Click);
			base.ResumeLayout(false);
		}
	}
}
