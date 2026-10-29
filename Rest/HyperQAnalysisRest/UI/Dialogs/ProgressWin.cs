using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysisRest.Properties;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class ProgressWin : BSPBaseForm
	{
		private const int NUMBER_OF_TESTS_ALERT = 5;
		private BackgroundWorker _worker;
		private IContainer components;
		private ProgressPanel progressPanel;
		protected BSPImageButton buttonCancel;
		private Label labelProgress;
		private PictureBox pictureBoxMiddle;
		private ProgressBar progressBar;
		private Label lowTestNumberAlertLine1;
		private Label lowTestNumberAlertLine2;

		public ProgressWin(string title, string startupProgressLabel, BackgroundWorker worker, int numberOfTestsLeft)
		{
			InitializeComponent();
			// A standard progress bar in place of the skin's gradient panel and its blue frame.
			progressBar = new ProgressBar
			{
				Maximum = 100,
				Size = new Size(400, 18)
			};
			if (numberOfTestsLeft <= 5)
			{
				lowTestNumberAlertLine1.Text = string.Format(Texts.LicenseLowTestNumberLine1, numberOfTestsLeft);
				lowTestNumberAlertLine2.Text = Texts.LicenseLowTestNumberLine2;
				lowTestNumberAlertLine1.Visible = true;
				lowTestNumberAlertLine2.Visible = true;
			}
			buttonCancel.Parent = pictureBackground;
			labelProgress.Parent = pictureBackground;
			labelTitle.Text = title;
			_worker = worker;
			_worker.ProgressChanged += UpdateProgress;
			_worker.RunWorkerCompleted += WorkCompleted;
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			Color alert = lowTestNumberAlertLine1.ForeColor;
			layout.Text(lowTestNumberAlertLine1, alert);
			layout.Text(lowTestNumberAlertLine2, alert);
			lowTestNumberAlertLine1.Margin = Padding.Empty;
			lowTestNumberAlertLine1.Font = new Font(base.Font, FontStyle.Bold);
			lowTestNumberAlertLine2.Font = lowTestNumberAlertLine1.Font;
			layout.Row(labelProgress);
			// One line that does not resize the dialog as the step text changes.
			labelProgress.AutoSize = false;
			labelProgress.AutoEllipsis = true;
			labelProgress.Size = new Size(400, base.Font.Height + 4);
			labelProgress.Margin = new Padding(0, 0, 0, 6);
			layout.Row(progressBar);
			progressBar.Margin = new Padding(0, 0, 0, 4);
			layout.Buttons(buttonCancel);
			layout.Finish();
		}

		private void LoadResources()
		{
			buttonCancel.Text = Texts.Cancel;
		}

		private void WorkCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			base.DialogResult = DialogResult.OK;
		}

		private void UpdateProgress(object sender, ProgressChangedEventArgs args)
		{
			progressPanel.Stage = args.ProgressPercentage;
			progressBar.Value = Math.Max(0, Math.Min(100, args.ProgressPercentage));
			labelProgress.Text = (string)args.UserState;
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			buttonCancel.SetState(CompState.Pushed);
			_worker.CancelAsync();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.ProgressWin));
			this.progressPanel = new GUIUtils.ProgressPanel();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.labelProgress = new System.Windows.Forms.Label();
			this.pictureBoxMiddle = new System.Windows.Forms.PictureBox();
			this.lowTestNumberAlertLine1 = new System.Windows.Forms.Label();
			this.lowTestNumberAlertLine2 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxMiddle).BeginInit();
			base.SuspendLayout();
			base.labelTitle.BackColor = System.Drawing.Color.White;
			base.labelTitle.Location = new System.Drawing.Point(16, 13);
			base.pictureBackground.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBackground.BackgroundImage");
			base.pictureBackground.Size = new System.Drawing.Size(405, 212);
			base.buttonClose.FlatAppearance.BorderSize = 0;
			base.buttonClose.Location = new System.Drawing.Point(2600, 8);
			this.progressPanel.BackgroundImage = (System.Drawing.Image)resources.GetObject("progressPanel.BackgroundImage");
			this.progressPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.progressPanel.ForeColor = System.Drawing.Color.White;
			this.progressPanel.GradientEndColor = System.Drawing.Color.FromArgb(215, 252, 255);
			this.progressPanel.GradientFillMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
			this.progressPanel.GradientStartColor = System.Drawing.Color.FromArgb(215, 252, 255);
			this.progressPanel.Location = new System.Drawing.Point(21, 106);
			this.progressPanel.Name = "progressPanel";
			this.progressPanel.Size = new System.Drawing.Size(360, 17);
			this.progressPanel.Stage = 0;
			this.progressPanel.TabIndex = 6;
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonCancel.Down = false;
			this.buttonCancel.FlatAppearance.BorderSize = 0;
			this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCancel.Font = new System.Drawing.Font("Verdana", 9f);
			this.buttonCancel.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.buttonCancel.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonCancel.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.IconInactive = null;
			this.buttonCancel.IconMouseOver = null;
			this.buttonCancel.IconNormal = null;
			this.buttonCancel.IconPressed = null;
			this.buttonCancel.Image = null;
			this.buttonCancel.ImageInactive = null;
			this.buttonCancel.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.buttonCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonCancel.Location = new System.Drawing.Point(167, 171);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.OffsetPressedContent = true;
			this.buttonCancel.PressedDisable = 0;
			this.buttonCancel.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonCancel.Size = new System.Drawing.Size(71, 26);
			this.buttonCancel.StretchImage = false;
			this.buttonCancel.TabIndex = 17;
			this.buttonCancel.TabStop = false;
			this.buttonCancel.Text = "Cancel";
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			this.labelProgress.BackColor = System.Drawing.Color.White;
			this.labelProgress.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelProgress.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.labelProgress.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelProgress.Location = new System.Drawing.Point(23, 62);
			this.labelProgress.Name = "labelProgress";
			this.labelProgress.Size = new System.Drawing.Size(358, 13);
			this.labelProgress.TabIndex = 18;
			this.labelProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.pictureBoxMiddle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pictureBoxMiddle.Image = (System.Drawing.Image)resources.GetObject("pictureBoxMiddle.Image");
			this.pictureBoxMiddle.Location = new System.Drawing.Point(8, 78);
			this.pictureBoxMiddle.Name = "pictureBoxMiddle";
			this.pictureBoxMiddle.Size = new System.Drawing.Size(388, 72);
			this.pictureBoxMiddle.TabIndex = 19;
			this.pictureBoxMiddle.TabStop = false;
			this.lowTestNumberAlertLine1.AutoSize = true;
			this.lowTestNumberAlertLine1.BackColor = System.Drawing.Color.White;
			this.lowTestNumberAlertLine1.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold);
			this.lowTestNumberAlertLine1.ForeColor = System.Drawing.Color.Maroon;
			this.lowTestNumberAlertLine1.Location = new System.Drawing.Point(18, 39);
			this.lowTestNumberAlertLine1.Name = "lowTestNumberAlertLine1";
			this.lowTestNumberAlertLine1.Size = new System.Drawing.Size(291, 17);
			this.lowTestNumberAlertLine1.TabIndex = 20;
			this.lowTestNumberAlertLine1.Text = "There are 5 tests left. Please contact";
			this.lowTestNumberAlertLine1.Visible = false;
			this.lowTestNumberAlertLine2.AutoSize = true;
			this.lowTestNumberAlertLine2.BackColor = System.Drawing.Color.White;
			this.lowTestNumberAlertLine2.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold);
			this.lowTestNumberAlertLine2.ForeColor = System.Drawing.Color.Maroon;
			this.lowTestNumberAlertLine2.Location = new System.Drawing.Point(88, 59);
			this.lowTestNumberAlertLine2.Name = "lowTestNumberAlertLine2";
			this.lowTestNumberAlertLine2.Size = new System.Drawing.Size(293, 17);
			this.lowTestNumberAlertLine2.TabIndex = 21;
			this.lowTestNumberAlertLine2.Text = "your SCHILLER sales representative.";
			this.lowTestNumberAlertLine2.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.ClientSize = new System.Drawing.Size(405, 212);
			base.Controls.Add(this.lowTestNumberAlertLine2);
			base.Controls.Add(this.lowTestNumberAlertLine1);
			base.Controls.Add(this.buttonCancel);
			base.Controls.Add(this.labelProgress);
			base.Controls.Add(this.progressPanel);
			base.Controls.Add(this.pictureBoxMiddle);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "ProgressWin";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ProgressWin";
			base.Transparent = true;
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.pictureBoxMiddle, 0);
			base.Controls.SetChildIndex(this.progressPanel, 0);
			base.Controls.SetChildIndex(this.labelProgress, 0);
			base.Controls.SetChildIndex(this.buttonCancel, 0);
			base.Controls.SetChildIndex(this.lowTestNumberAlertLine1, 0);
			base.Controls.SetChildIndex(this.lowTestNumberAlertLine2, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBoxMiddle).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
