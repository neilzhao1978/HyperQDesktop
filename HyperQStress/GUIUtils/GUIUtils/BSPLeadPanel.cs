using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPLeadPanel : UserControl
	{
		public delegate void ChangeLead(object sender, int lead);

		private static readonly Color DEFAULT_LEAD_SELECT_COLOR = Color.FromArgb(245, 230, 235);

		private int _leadSelected;

		private Color _leadSelectedColor = DEFAULT_LEAD_SELECT_COLOR;

		private Font _font;

		private Color _foreColor;

		private IContainer components;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label4;

		private Label labe7;

		private Label label10;

		private Label label7;

		private Label label6;

		private Label label8;

		private Label label5;

		private Label label9;

		private Label label11;

		private Label label12;

		private Timer timer1;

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
				foreach (Label control in base.Controls)
				{
					control.Font = _font;
				}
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
				foreach (Label control in base.Controls)
				{
					control.ForeColor = _foreColor;
				}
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
				if (_leadSelected != value)
				{
					_leadSelected = value;
					UpdateLeadsColor();
					if (this.OnChangeLead != null)
					{
						this.OnChangeLead(this, LeadSelected);
					}
				}
			}
		}

		[Browsable(true)]
		[Category("Appearance")]
		[Description("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public Color LeadSelectedColor
		{
			get
			{
				return _leadSelectedColor;
			}
			set
			{
				_leadSelectedColor = value;
				UpdateLeadsColor();
			}
		}

		public event ChangeLead OnChangeLead;

		public BSPLeadPanel()
		{
			InitializeComponent();
			LeadSelected = 0;
		}

		private void UpdateLeadsColor()
		{
			foreach (Label control in base.Controls)
			{
				if (control.TabIndex == LeadSelected)
				{
					control.BackColor = _leadSelectedColor;
				}
				else
				{
					control.BackColor = Color.Transparent;
				}
			}
		}

		private void label_Click(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			LeadSelected = label.TabIndex;
			OnClick(e);
		}

		private void BSPLeadPanel_MouseMove(object sender, MouseEventArgs e)
		{
			timer1.Stop();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			timer1.Stop();
			base.Visible = false;
		}

		private void BSPLeadPanel_VisibleChanged(object sender, EventArgs e)
		{
			if (base.Visible)
			{
				timer1.Start();
			}
		}

		private void BSPLeadPanel_Leave(object sender, EventArgs e)
		{
			timer1.Start();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.BSPLeadPanel));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.labe7 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			base.SuspendLayout();
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 177);
			this.label1.Location = new System.Drawing.Point(6, 5);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(36, 28);
			this.label1.TabIndex = 0;
			this.label1.Tag = "";
			this.label1.Text = "I";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label1.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label1.Click += new System.EventHandler(label_Click);
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(6, 33);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(36, 28);
			this.label2.TabIndex = 1;
			this.label2.Tag = "";
			this.label2.Text = "II";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label2.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label2.Click += new System.EventHandler(label_Click);
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(6, 61);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(36, 28);
			this.label3.TabIndex = 2;
			this.label3.Tag = "";
			this.label3.Text = "III";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label3.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label3.Click += new System.EventHandler(label_Click);
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(42, 5);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(36, 28);
			this.label4.TabIndex = 3;
			this.label4.Tag = "";
			this.label4.Text = "aVR";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label4.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label4.Click += new System.EventHandler(label_Click);
			this.labe7.BackColor = System.Drawing.Color.Transparent;
			this.labe7.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.labe7.Location = new System.Drawing.Point(78, 5);
			this.labe7.Name = "labe7";
			this.labe7.Size = new System.Drawing.Size(36, 28);
			this.labe7.TabIndex = 6;
			this.labe7.Tag = "";
			this.labe7.Text = "V1";
			this.labe7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labe7.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.labe7.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.labe7.Click += new System.EventHandler(label_Click);
			this.label10.BackColor = System.Drawing.Color.Transparent;
			this.label10.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(114, 5);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(36, 28);
			this.label10.TabIndex = 9;
			this.label10.Tag = "";
			this.label10.Text = "V4";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label10.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label10.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label10.Click += new System.EventHandler(label_Click);
			this.label7.BackColor = System.Drawing.Color.Transparent;
			this.label7.Location = new System.Drawing.Point(47, 33);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(36, 28);
			this.label7.TabIndex = 6;
			this.label7.Text = "I";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(42, 61);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(36, 28);
			this.label6.TabIndex = 5;
			this.label6.Tag = "";
			this.label6.Text = "aVF";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label6.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label6.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label6.Click += new System.EventHandler(label_Click);
			this.label8.BackColor = System.Drawing.Color.Transparent;
			this.label8.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(78, 33);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(36, 28);
			this.label8.TabIndex = 7;
			this.label8.Tag = "";
			this.label8.Text = "V2";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label8.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label8.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label8.Click += new System.EventHandler(label_Click);
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(42, 33);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(36, 28);
			this.label5.TabIndex = 4;
			this.label5.Tag = "";
			this.label5.Text = "aVL";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label5.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label5.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label5.Click += new System.EventHandler(label_Click);
			this.label9.BackColor = System.Drawing.Color.Transparent;
			this.label9.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(78, 61);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(36, 28);
			this.label9.TabIndex = 8;
			this.label9.Tag = "";
			this.label9.Text = "V3";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label9.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label9.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label9.Click += new System.EventHandler(label_Click);
			this.label11.BackColor = System.Drawing.Color.Transparent;
			this.label11.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(114, 34);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(36, 28);
			this.label11.TabIndex = 10;
			this.label11.Tag = "";
			this.label11.Text = "V5";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label11.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label11.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label11.Click += new System.EventHandler(label_Click);
			this.label12.BackColor = System.Drawing.Color.Transparent;
			this.label12.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(114, 61);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(36, 28);
			this.label12.TabIndex = 11;
			this.label12.Tag = "";
			this.label12.Text = "V6";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label12.MouseLeave += new System.EventHandler(BSPLeadPanel_Leave);
			this.label12.MouseMove += new System.Windows.Forms.MouseEventHandler(BSPLeadPanel_MouseMove);
			this.label12.Click += new System.EventHandler(label_Click);
			this.timer1.Interval = 800;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.Controls.Add(this.label12);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.labe7);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Name = "BSPLeadPanel";
			base.Size = new System.Drawing.Size(156, 94);
			base.VisibleChanged += new System.EventHandler(BSPLeadPanel_VisibleChanged);
			base.Leave += new System.EventHandler(BSPLeadPanel_Leave);
			base.ResumeLayout(false);
		}
	}
}
