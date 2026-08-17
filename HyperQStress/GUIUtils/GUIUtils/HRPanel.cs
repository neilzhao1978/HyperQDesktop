using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class HRPanel : UserControl
	{
		private static Color COLOR_NORMAL = Color.FromArgb(233, 144, 5);

		private static Color COLOR_ALARM = Color.FromArgb(250, 0, 0);

		private int _maxHR;

		private int _trgHR;

		private int _lastHR;

		private IContainer components;

		private Label labelMaxHRVal;

		private Label labelTargetHRVal;

		private Label labelMaxHR;

		private Label labelTarget;

		private OnlineProgressBar hrProgressBar;

		private PictureBox pictureBoxHR;

		private Label labelHRVal;

		private Label labelHRPercentage;

		public HRPanel()
		{
			InitializeComponent();
		}

		public void Init()
		{
			_lastHR = 0;
			labelHRVal.Text = string.Empty;
			labelMaxHRVal.Text = string.Empty;
			labelTargetHRVal.Text = string.Empty;
			hrProgressBar.Init();
		}

		public void Init(int maxHR, int trgHR)
		{
			_maxHR = maxHR;
			_trgHR = trgHR;
			labelMaxHRVal.Text = Convert.ToString(maxHR);
			labelTargetHRVal.Text = Convert.ToString(trgHR);
			hrProgressBar.Init(maxHR);
			hrProgressBar.UpdateVal(_lastHR);
		}

		public void UpdateHR(int hr, bool alarm)
		{
			_lastHR = hr;
			if (hr == 0)
			{
				labelHRVal.Text = string.Empty;
			}
			else
			{
				labelHRVal.Text = Convert.ToString(hr);
			}
			if (alarm)
			{
				labelHRVal.ForeColor = COLOR_ALARM;
			}
			else
			{
				labelHRVal.ForeColor = COLOR_NORMAL;
			}
			hrProgressBar.UpdateVal(hr);
		}

		public void SetAboveTrgHR(bool val)
		{
			if (val)
			{
				hrProgressBar.FillColorAboveTarget();
			}
			else
			{
				hrProgressBar.FillColorBelowTarget();
			}
		}

		public void CriticalHRAlarm()
		{
			labelHRVal.Text = "--";
			for (int i = 0; i < 3; i++)
			{
				Console.Beep();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.HRPanel));
			this.labelMaxHRVal = new System.Windows.Forms.Label();
			this.labelTargetHRVal = new System.Windows.Forms.Label();
			this.labelMaxHR = new System.Windows.Forms.Label();
			this.labelTarget = new System.Windows.Forms.Label();
			this.pictureBoxHR = new System.Windows.Forms.PictureBox();
			this.labelHRVal = new System.Windows.Forms.Label();
			this.hrProgressBar = new GUIUtils.OnlineProgressBar();
			this.labelHRPercentage = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHR).BeginInit();
			this.hrProgressBar.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.labelMaxHRVal, "labelMaxHRVal");
			this.labelMaxHRVal.BackColor = System.Drawing.Color.Transparent;
			this.labelMaxHRVal.ForeColor = System.Drawing.Color.FromArgb(233, 144, 5);
			this.labelMaxHRVal.Name = "labelMaxHRVal";
			componentResourceManager.ApplyResources(this.labelTargetHRVal, "labelTargetHRVal");
			this.labelTargetHRVal.BackColor = System.Drawing.Color.Transparent;
			this.labelTargetHRVal.ForeColor = System.Drawing.Color.FromArgb(233, 144, 5);
			this.labelTargetHRVal.Name = "labelTargetHRVal";
			componentResourceManager.ApplyResources(this.labelMaxHR, "labelMaxHR");
			this.labelMaxHR.BackColor = System.Drawing.Color.Transparent;
			this.labelMaxHR.ForeColor = System.Drawing.Color.FromArgb(233, 144, 5);
			this.labelMaxHR.Name = "labelMaxHR";
			componentResourceManager.ApplyResources(this.labelTarget, "labelTarget");
			this.labelTarget.BackColor = System.Drawing.Color.Transparent;
			this.labelTarget.ForeColor = System.Drawing.Color.FromArgb(233, 144, 5);
			this.labelTarget.Name = "labelTarget";
			this.pictureBoxHR.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.pictureBoxHR, "pictureBoxHR");
			this.pictureBoxHR.Name = "pictureBoxHR";
			this.pictureBoxHR.TabStop = false;
			componentResourceManager.ApplyResources(this.labelHRVal, "labelHRVal");
			this.labelHRVal.BackColor = System.Drawing.Color.Transparent;
			this.labelHRVal.ForeColor = System.Drawing.Color.FromArgb(233, 144, 5);
			this.labelHRVal.Name = "labelHRVal";
			this.hrProgressBar.Controls.Add(this.labelHRPercentage);
			componentResourceManager.ApplyResources(this.hrProgressBar, "hrProgressBar");
			this.hrProgressBar.Name = "hrProgressBar";
			componentResourceManager.ApplyResources(this.labelHRPercentage, "labelHRPercentage");
			this.labelHRPercentage.Name = "labelHRPercentage";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.Controls.Add(this.labelMaxHRVal);
			base.Controls.Add(this.labelTargetHRVal);
			base.Controls.Add(this.labelMaxHR);
			base.Controls.Add(this.labelTarget);
			base.Controls.Add(this.hrProgressBar);
			base.Controls.Add(this.pictureBoxHR);
			base.Controls.Add(this.labelHRVal);
			base.Name = "HRPanel";
			((System.ComponentModel.ISupportInitialize)this.pictureBoxHR).EndInit();
			this.hrProgressBar.ResumeLayout(false);
			this.hrProgressBar.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
