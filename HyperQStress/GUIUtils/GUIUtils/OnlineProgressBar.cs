using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class OnlineProgressBar : UserControl
	{
		private float _step = 1f;
		private int _maxVal;
		private IContainer components;
		private Panel panelBK;
		private Panel panelFill;
		private Label labelPercentageBK;
		private Label labelPercentageFill;

		public OnlineProgressBar()
		{
			InitializeComponent();
		}

		public void Init()
		{
			panelFill.BackgroundImage = Resource._815_blood_p_bar_full;
			panelFill.Size = new Size(0, panelFill.Height);
			labelPercentageFill.Text = "0%";
			labelPercentageBK.Text = "0%";
		}

		public void Init(int maxVal)
		{
			_maxVal = maxVal;
			_step = (float)panelBK.Width / (float)maxVal;
		}

		public void FillColorAboveTarget()
		{
			panelFill.BackgroundImage = Resource._815_blood_p_bar_full_g1;
		}

		public void FillColorBelowTarget()
		{
			panelFill.BackgroundImage = Resource._815_blood_p_bar_full;
		}

		public void UpdateVal(int val)
		{
			int fillWidth = Math.Min((int)((float)val * _step), panelBK.Width);
			panelFill.Size = new Size(fillWidth, panelFill.Size.Height);
			if (val > 0)
			{
				double percentage = (double)val / (double)_maxVal * 100.0;
				labelPercentageBK.Text = (int)percentage + "%";
				labelPercentageFill.Text = (int)percentage + "%";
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.OnlineProgressBar));
			this.panelBK = new System.Windows.Forms.Panel();
			this.panelFill = new System.Windows.Forms.Panel();
			this.labelPercentageFill = new System.Windows.Forms.Label();
			this.labelPercentageBK = new System.Windows.Forms.Label();
			this.panelBK.SuspendLayout();
			this.panelFill.SuspendLayout();
			base.SuspendLayout();
			this.panelBK.BackColor = System.Drawing.Color.Transparent;
			this.panelBK.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelBK.BackgroundImage");
			this.panelBK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.panelBK.Controls.Add(this.panelFill);
			this.panelBK.Controls.Add(this.labelPercentageBK);
			this.panelBK.Location = new System.Drawing.Point(0, 0);
			this.panelBK.Name = "panelBK";
			this.panelBK.Size = new System.Drawing.Size(182, 21);
			this.panelBK.TabIndex = 0;
			this.panelFill.BackgroundImage = GUIUtils.Resource._815_blood_p_bar_full;
			this.panelFill.Controls.Add(this.labelPercentageFill);
			this.panelFill.Location = new System.Drawing.Point(0, 0);
			this.panelFill.Name = "panelFill";
			this.panelFill.Size = new System.Drawing.Size(182, 21);
			this.panelFill.TabIndex = 0;
			this.labelPercentageFill.AutoSize = true;
			this.labelPercentageFill.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 177);
			this.labelPercentageFill.ForeColor = System.Drawing.Color.White;
			this.labelPercentageFill.Location = new System.Drawing.Point(75, 2);
			this.labelPercentageFill.Name = "labelPercentageFill";
			this.labelPercentageFill.Size = new System.Drawing.Size(30, 16);
			this.labelPercentageFill.TabIndex = 1;
			this.labelPercentageFill.Text = "0%";
			this.labelPercentageBK.AutoSize = true;
			this.labelPercentageBK.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 177);
			this.labelPercentageBK.ForeColor = System.Drawing.Color.White;
			this.labelPercentageBK.Location = new System.Drawing.Point(75, 2);
			this.labelPercentageBK.Name = "labelPercentageBK";
			this.labelPercentageBK.Size = new System.Drawing.Size(30, 16);
			this.labelPercentageBK.TabIndex = 0;
			this.labelPercentageBK.Text = "0%";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.panelBK);
			base.Name = "OnlineProgressBar";
			base.Size = new System.Drawing.Size(182, 21);
			this.panelBK.ResumeLayout(false);
			this.panelBK.PerformLayout();
			this.panelFill.ResumeLayout(false);
			this.panelFill.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
