using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using License;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class AboutWin : BSPBaseForm, IResourceLoadable
	{
		private IContainer components;
		private Label labelText;
		private Label labelVersion;
		private Label labelLink;
		private Label label4;
		private BSPImageButton buttonOK;
		private Label licensetype;
		private Label licenseTitle;
		private Label label2;

		public AboutWin()
		{
			InitializeComponent();
			LoadResources();
			string licenseText = "";
			long counter;
			switch (Helper.GetLicenseType(ProductType.Rest, out counter, HyperQWin.Version))
			{
			case Helper.LicenseTypes.UnlimitedDongle:
				licenseText = Texts.LicenseTypeUnlimitedDongle;
				break;
			case Helper.LicenseTypes.UnlimitedSoftware:
				licenseText = Texts.LicenseTypeUnlimitedSoftware;
				break;
			case Helper.LicenseTypes.LimitedDongle:
				licenseText = string.Format(Texts.LicenseTypeLimitedDongle, counter);
				break;
			case Helper.LicenseTypes.LimitedSoftware:
				licenseText = string.Format(Texts.LicenseTypeLimitedSoftware, counter);
				break;
			default:
				licenseText = Texts.LicenseTypeNoLicense;
				break;
			}
			licensetype.Text = licenseText;
			licenseTitle.Parent = pictureBackground;
			licensetype.Parent = pictureBackground;
			buttonOK.Parent = pictureBackground;
			labelText.Parent = pictureBackground;
			labelVersion.Parent = pictureBackground;
			label4.Parent = pictureBackground;
			labelLink.Parent = pictureBackground;
			labelVersion.Text = Texts.ProductVersion;
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void labelLink_MouseClick(object sender, MouseEventArgs e)
		{
			Process process = new Process();
			process.StartInfo.UseShellExecute = true;
			process.StartInfo.FileName = labelLink.Text;
			process.Start();
		}

		public void LoadResources()
		{
			labelText.Text = Texts.ProductName;
			buttonOK.Text = Texts.OK;
			licenseTitle.Text = Texts.LicenseTitle;
			label4.Text = Texts.LicenseLowTestNumberLine2;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.AboutWin));
			this.labelText = new System.Windows.Forms.Label();
			this.labelVersion = new System.Windows.Forms.Label();
			this.labelLink = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.buttonOK = new GUIUtils.BSPImageButton();
			this.licensetype = new System.Windows.Forms.Label();
			this.licenseTitle = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			base.SuspendLayout();
			base.labelTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
			base.labelTitle.Size = new System.Drawing.Size(0, 25);
			base.labelTitle.Text = "";
			base.pictureBackground.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBackground.BackgroundImage");
			base.pictureBackground.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
			base.pictureBackground.Size = new System.Drawing.Size(712, 431);
			base.buttonClose.FlatAppearance.BorderSize = 0;
			base.buttonClose.Location = new System.Drawing.Point(4312, 23);
			base.buttonClose.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
			base.buttonClose.Size = new System.Drawing.Size(22, 17);
			this.labelText.AutoSize = true;
			this.labelText.BackColor = System.Drawing.Color.Transparent;
			this.labelText.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelText.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelText.Location = new System.Drawing.Point(196, 177);
			this.labelText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelText.Name = "labelText";
			this.labelText.Size = new System.Drawing.Size(209, 22);
			this.labelText.TabIndex = 9;
			this.labelText.Text = "HyperQ Analyzer Rest";
			this.labelVersion.AutoSize = true;
			this.labelVersion.BackColor = System.Drawing.Color.Transparent;
			this.labelVersion.Font = new System.Drawing.Font("Verdana", 9f);
			this.labelVersion.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelVersion.Location = new System.Drawing.Point(413, 177);
			this.labelVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelVersion.Name = "labelVersion";
			this.labelVersion.Size = new System.Drawing.Size(39, 22);
			this.labelVersion.TabIndex = 12;
			this.labelVersion.Text = "1.1";
			this.labelLink.AutoSize = true;
			this.labelLink.BackColor = System.Drawing.Color.Transparent;
			this.labelLink.Cursor = System.Windows.Forms.Cursors.Hand;
			this.labelLink.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.labelLink.ForeColor = System.Drawing.Color.FromArgb(69, 128, 172);
			this.labelLink.Location = new System.Drawing.Point(253, 312);
			this.labelLink.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelLink.Name = "labelLink";
			this.labelLink.Size = new System.Drawing.Size(196, 20);
			this.labelLink.TabIndex = 13;
			this.labelLink.Text = "www.bspmedical.com";
			this.labelLink.MouseClick += new System.Windows.Forms.MouseEventHandler(labelLink_MouseClick);
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label4.Location = new System.Drawing.Point(131, 268);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(459, 31);
			this.label4.TabIndex = 14;
			this.label4.Text = "Copyright © BSP Medical Ltd. All rights reserved.";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.buttonOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.buttonOK.BackColor = System.Drawing.Color.Transparent;
			this.buttonOK.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonOK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonOK.Down = false;
			this.buttonOK.FlatAppearance.BorderSize = 0;
			this.buttonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonOK.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonOK.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.buttonOK.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonOK.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonOK.FontColorPressed = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonOK.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonOK.IconInactive = null;
			this.buttonOK.IconMouseOver = null;
			this.buttonOK.IconNormal = null;
			this.buttonOK.IconPressed = null;
			this.buttonOK.Image = null;
			this.buttonOK.ImageInactive = null;
			this.buttonOK.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.buttonOK.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonOK.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.buttonOK.Location = new System.Drawing.Point(304, 355);
			this.buttonOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.OffsetPressedContent = true;
			this.buttonOK.PressedDisable = 0;
			this.buttonOK.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonOK.Size = new System.Drawing.Size(106, 40);
			this.buttonOK.StretchImage = false;
			this.buttonOK.TabIndex = 15;
			this.buttonOK.Text = "OK";
			this.buttonOK.UseVisualStyleBackColor = false;
			this.buttonOK.Click += new System.EventHandler(buttonOK_Click);
			this.licensetype.AutoSize = true;
			this.licensetype.BackColor = System.Drawing.Color.Transparent;
			this.licensetype.Font = new System.Drawing.Font("Verdana", 9f);
			this.licensetype.Location = new System.Drawing.Point(315, 224);
			this.licensetype.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.licensetype.Name = "licensetype";
			this.licensetype.Size = new System.Drawing.Size(106, 22);
			this.licensetype.TabIndex = 19;
			this.licensetype.Text = "No License";
			this.licenseTitle.AutoSize = true;
			this.licenseTitle.BackColor = System.Drawing.Color.Transparent;
			this.licenseTitle.Font = new System.Drawing.Font("Verdana", 9f);
			this.licenseTitle.Location = new System.Drawing.Point(218, 224);
			this.licenseTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.licenseTitle.Name = "licenseTitle";
			this.licenseTitle.Size = new System.Drawing.Size(84, 22);
			this.licenseTitle.TabIndex = 18;
			this.licenseTitle.Text = "License:";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label2.Location = new System.Drawing.Point(361, 55);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(307, 22);
			this.label2.TabIndex = 20;
			this.label2.Text = "(NOT FOR COMMERCIAL USE)";
			this.label2.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(9f, 20f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(712, 431);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.licensetype);
			base.Controls.Add(this.licenseTitle);
			base.Controls.Add(this.buttonOK);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.labelLink);
			base.Controls.Add(this.labelVersion);
			base.Controls.Add(this.labelText);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
			base.Name = "AboutWin";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "HyperQ Stress - About";
			base.Transparent = true;
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.labelText, 0);
			base.Controls.SetChildIndex(this.labelVersion, 0);
			base.Controls.SetChildIndex(this.labelLink, 0);
			base.Controls.SetChildIndex(this.label4, 0);
			base.Controls.SetChildIndex(this.buttonOK, 0);
			base.Controls.SetChildIndex(this.licenseTitle, 0);
			base.Controls.SetChildIndex(this.licensetype, 0);
			base.Controls.SetChildIndex(this.label2, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
