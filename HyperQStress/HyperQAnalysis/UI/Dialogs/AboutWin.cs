using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using License;

namespace HyperQAnalysis.UI.Dialogs
{
	public class AboutWin : BSPBaseForm, IResourceLoadable
	{
		private IContainer components;
		private Label labelText;
		private Label labelVersion;
		private Label labelLink;
		private Label label4;
		private BSPImageButton buttonOK;
		private Label licenseTitle;
		private Label licensetype;
		private Label label2;
		private PictureBox pictureBox1;
		private Label label1;
		private Label label3;

		public AboutWin()
		{
			InitializeComponent();
			LoadResources();
			string licenseTypeText = "";
			long counter;
			switch (License.Helper.GetLicenseType(ProductType.Stress, out counter, HyperQWin.Version))
			{
			case License.Helper.LicenseTypes.UnlimitedDongle:
				licenseTypeText = Texts.LicenseTypeUnlimitedDongle;
				break;
			case License.Helper.LicenseTypes.UnlimitedSoftware:
				licenseTypeText = Texts.LicenseTypeUnlimitedSoftware;
				break;
			case License.Helper.LicenseTypes.LimitedDongle:
				licenseTypeText = string.Format(Texts.LicenseTypeLimitedDongle, counter);
				break;
			case License.Helper.LicenseTypes.LimitedSoftware:
				licenseTypeText = string.Format(Texts.LicenseTypeLimitedSoftware, counter);
				break;
			default:
				licenseTypeText = Texts.LicenseTypeNoLicense;
				break;
			}
			licensetype.Text = licenseTypeText;
			buttonOK.Parent = pictureBackground;
			licenseTitle.Parent = pictureBackground;
			licensetype.Parent = pictureBackground;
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

		private void labelVersion_Click(object sender, EventArgs e)
		{
		}

		private void pictureBackground_Click(object sender, EventArgs e)
		{
		}

		private void label4_Click(object sender, EventArgs e)
		{
		}

		public void LoadResources()
		{
			labelText.Text = Texts.ProductName;
			buttonOK.Text = Texts.OK;
			licenseTitle.Text = Texts.LicenseTitle;
			label4.Text = Texts.Copyright;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.AboutWin));
			this.labelText = new System.Windows.Forms.Label();
			this.labelVersion = new System.Windows.Forms.Label();
			this.labelLink = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.buttonOK = new GUIUtils.BSPImageButton();
			this.licenseTitle = new System.Windows.Forms.Label();
			this.licensetype = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			base.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			base.labelTitle.Size = new System.Drawing.Size(0, 17);
			base.labelTitle.Text = "";
			base.pictureBackground.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBackground.BackgroundImage");
			base.pictureBackground.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.pictureBackground.Size = new System.Drawing.Size(568, 377);
			base.pictureBackground.Click += new System.EventHandler(pictureBackground_Click);
			base.buttonClose.FlatAppearance.BorderSize = 0;
			base.buttonClose.Location = new System.Drawing.Point(3894, 15);
			base.buttonClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.buttonClose.Size = new System.Drawing.Size(15, 11);
			this.labelText.AutoSize = true;
			this.labelText.BackColor = System.Drawing.Color.Transparent;
			this.labelText.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelText.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelText.Location = new System.Drawing.Point(192, 126);
			this.labelText.Name = "labelText";
			this.labelText.Size = new System.Drawing.Size(144, 14);
			this.labelText.TabIndex = 9;
			this.labelText.Text = "HyperQ Analyzer Rest";
			this.labelVersion.AutoSize = true;
			this.labelVersion.BackColor = System.Drawing.Color.Transparent;
			this.labelVersion.Font = new System.Drawing.Font("Verdana", 9f);
			this.labelVersion.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelVersion.Location = new System.Drawing.Point(345, 126);
			this.labelVersion.Name = "labelVersion";
			this.labelVersion.Size = new System.Drawing.Size(39, 14);
			this.labelVersion.TabIndex = 12;
			this.labelVersion.Text = "1.4.5";
			this.labelVersion.Click += new System.EventHandler(labelVersion_Click);
			this.labelLink.AutoSize = true;
			this.labelLink.BackColor = System.Drawing.Color.Transparent;
			this.labelLink.Cursor = System.Windows.Forms.Cursors.Hand;
			this.labelLink.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.labelLink.ForeColor = System.Drawing.Color.FromArgb(69, 128, 172);
			this.labelLink.Location = new System.Drawing.Point(225, 218);
			this.labelLink.Name = "labelLink";
			this.labelLink.Size = new System.Drawing.Size(130, 13);
			this.labelLink.TabIndex = 13;
			this.labelLink.Text = "www.bspmedical.com";
			this.labelLink.MouseClick += new System.Windows.Forms.MouseEventHandler(labelLink_MouseClick);
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label4.Location = new System.Drawing.Point(147, 194);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(290, 13);
			this.label4.TabIndex = 14;
			this.label4.Text = "Copyright © BSP Medical Ltd. All rights reserved.";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Click += new System.EventHandler(label4_Click);
			this.buttonOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.buttonOK.BackColor = System.Drawing.Color.Transparent;
			this.buttonOK.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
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
			this.buttonOK.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.buttonOK.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.buttonOK.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.buttonOK.Location = new System.Drawing.Point(254, 248);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.OffsetPressedContent = true;
			this.buttonOK.PressedDisable = 0;
			this.buttonOK.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonOK.Size = new System.Drawing.Size(71, 26);
			this.buttonOK.StretchImage = false;
			this.buttonOK.TabIndex = 15;
			this.buttonOK.Text = "OK";
			this.buttonOK.UseVisualStyleBackColor = false;
			this.buttonOK.Click += new System.EventHandler(buttonOK_Click);
			this.licenseTitle.AutoSize = true;
			this.licenseTitle.BackColor = System.Drawing.Color.Transparent;
			this.licenseTitle.Font = new System.Drawing.Font("Verdana", 9f);
			this.licenseTitle.Location = new System.Drawing.Point(192, 161);
			this.licenseTitle.Name = "licenseTitle";
			this.licenseTitle.Size = new System.Drawing.Size(59, 14);
			this.licenseTitle.TabIndex = 16;
			this.licenseTitle.Text = "License:";
			this.licensetype.AutoSize = true;
			this.licensetype.BackColor = System.Drawing.Color.Transparent;
			this.licensetype.Font = new System.Drawing.Font("Verdana", 9f);
			this.licensetype.Location = new System.Drawing.Point(259, 161);
			this.licensetype.Name = "licensetype";
			this.licensetype.Size = new System.Drawing.Size(75, 14);
			this.licensetype.TabIndex = 17;
			this.licensetype.Text = "No License";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label2.Location = new System.Drawing.Point(231, 25);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(208, 14);
			this.label2.TabIndex = 18;
			this.label2.Text = "(NOT FOR COMMERCIAL USE)";
			this.label2.Visible = false;
			this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
			this.pictureBox1.Location = new System.Drawing.Point(45, 291);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(48, 40);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 19;
			this.pictureBox1.TabStop = false;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label1.Location = new System.Drawing.Point(96, 291);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(129, 17);
			this.label1.TabIndex = 20;
			this.label1.Text = "BSP Medical Ltd.";
			this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label3.Location = new System.Drawing.Point(96, 313);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(290, 13);
			this.label3.TabIndex = 21;
			this.label3.Text = "30 Habarezel Street, Tel-Aviv, Israel";
			this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
			base.ClientSize = new System.Drawing.Size(568, 377);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.licensetype);
			base.Controls.Add(this.licenseTitle);
			base.Controls.Add(this.buttonOK);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.labelLink);
			base.Controls.Add(this.labelVersion);
			base.Controls.Add(this.labelText);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
			base.Controls.SetChildIndex(this.pictureBox1, 0);
			base.Controls.SetChildIndex(this.label1, 0);
			base.Controls.SetChildIndex(this.label3, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
