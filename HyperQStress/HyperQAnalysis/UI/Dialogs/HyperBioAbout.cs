using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using License;

namespace HyperQAnalysis.UI.Dialogs
{
	public class HyperBioAbout : Form, IResourceLoadable
	{
		public const int WM_NCLBUTTONDOWN = 161;
		public const int HT_CAPTION = 2;
		private IContainer components;
		private PictureBox pictureBox1;
		private Label labelText;
		private Label labelVersion;
		private Label licenseTitle;
		private Label licensetype;
		private BSPImageButton buttonOK;
		private Panel formBorder;
		private Label label3;
		private Label label2;
		private Label label1;
		private Label labelLink;
		private Label label4;
		private PictureBox pictureBox2;

		public HyperBioAbout()
		{
			InitializeComponent();
			LoadResources();
			Text = Texts.About;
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
			labelVersion.Text = Texts.ProductVersionHyperBio;
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.ProductHeader(pictureBox1, new Control[3] { labelText, label2, labelVersion }, layout.Group(FlowDirection.LeftToRight, licenseTitle, licensetype));
			layout.Text(label4);
			label4.Margin = Padding.Empty;
			layout.Link(labelLink);
			// The manufacturer.
			layout.Line(pictureBox2, label1);
			pictureBox2.Margin = new Padding(0, 0, 12, 0);
			label1.MaximumSize = new Size(360, 0);
			layout.Text(label3);
			layout.Buttons(buttonOK);
			layout.Finish();
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void labelLink_Click(object sender, EventArgs e)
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
			label4.Text = Texts.Copyright;
		}

		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		private void formBorder_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				ReleaseCapture();
				SendMessage(base.Handle, 161, 2, 0);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.HyperBioAbout));
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.labelText = new System.Windows.Forms.Label();
			this.labelVersion = new System.Windows.Forms.Label();
			this.licenseTitle = new System.Windows.Forms.Label();
			this.licensetype = new System.Windows.Forms.Label();
			this.formBorder = new System.Windows.Forms.Panel();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.buttonOK = new GUIUtils.BSPImageButton();
			this.label1 = new System.Windows.Forms.Label();
			this.labelLink = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.formBorder.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
			base.SuspendLayout();
			this.pictureBox1.Image = HyperQAnalysis.Properties.Resources.HyperBio_logo;
			this.pictureBox1.Location = new System.Drawing.Point(13, 13);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(165, 64);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.labelText.AutoSize = true;
			this.labelText.BackColor = System.Drawing.Color.Transparent;
			this.labelText.Font = new System.Drawing.Font("Verdana", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelText.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelText.Location = new System.Drawing.Point(183, 18);
			this.labelText.Name = "labelText";
			this.labelText.Size = new System.Drawing.Size(218, 23);
			this.labelText.TabIndex = 10;
			this.labelText.Text = "HyperQ Analyzer Rest";
			this.labelVersion.AutoSize = true;
			this.labelVersion.BackColor = System.Drawing.Color.Transparent;
			this.labelVersion.Font = new System.Drawing.Font("Verdana", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labelVersion.ForeColor = System.Drawing.SystemColors.ControlText;
			this.labelVersion.Location = new System.Drawing.Point(446, 17);
			this.labelVersion.Name = "labelVersion";
			this.labelVersion.Size = new System.Drawing.Size(60, 23);
			this.labelVersion.TabIndex = 13;
			this.labelVersion.Text = "1.4.5";
			this.licenseTitle.AutoSize = true;
			this.licenseTitle.BackColor = System.Drawing.Color.Transparent;
			this.licenseTitle.Font = new System.Drawing.Font("Verdana", 9f);
			this.licenseTitle.Location = new System.Drawing.Point(183, 49);
			this.licenseTitle.Name = "licenseTitle";
			this.licenseTitle.Size = new System.Drawing.Size(59, 14);
			this.licenseTitle.TabIndex = 17;
			this.licenseTitle.Text = "License:";
			this.licensetype.AutoSize = true;
			this.licensetype.BackColor = System.Drawing.Color.Transparent;
			this.licensetype.Font = new System.Drawing.Font("Verdana", 9f);
			this.licensetype.Location = new System.Drawing.Point(252, 49);
			this.licensetype.Name = "licensetype";
			this.licensetype.Size = new System.Drawing.Size(75, 14);
			this.licensetype.TabIndex = 18;
			this.licensetype.Text = "No License";
			this.formBorder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.formBorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.formBorder.Controls.Add(this.label1);
			this.formBorder.Controls.Add(this.labelLink);
			this.formBorder.Controls.Add(this.label4);
			this.formBorder.Controls.Add(this.pictureBox2);
			this.formBorder.Controls.Add(this.label2);
			this.formBorder.Controls.Add(this.label3);
			this.formBorder.Controls.Add(this.labelVersion);
			this.formBorder.Controls.Add(this.licensetype);
			this.formBorder.Controls.Add(this.licenseTitle);
			this.formBorder.Controls.Add(this.buttonOK);
			this.formBorder.Dock = System.Windows.Forms.DockStyle.Fill;
			this.formBorder.Location = new System.Drawing.Point(0, 0);
			this.formBorder.Name = "formBorder";
			this.formBorder.Size = new System.Drawing.Size(553, 323);
			this.formBorder.TabIndex = 24;
			this.formBorder.MouseDown += new System.Windows.Forms.MouseEventHandler(formBorder_MouseDown);
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label2.Location = new System.Drawing.Point(419, 22);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(26, 16);
			this.label2.TabIndex = 25;
			this.label2.Text = "v.";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label3.Location = new System.Drawing.Point(192, 295);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(208, 14);
			this.label3.TabIndex = 24;
			this.label3.Text = "(NOT FOR COMMERCIAL USE)";
			this.label3.Visible = false;
			this.buttonOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.buttonOK.BackColor = System.Drawing.Color.Transparent;
			this.buttonOK.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.buttonOK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonOK.Cursor = System.Windows.Forms.Cursors.Hand;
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
			this.buttonOK.Location = new System.Drawing.Point(420, 252);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.OffsetPressedContent = true;
			this.buttonOK.PressedDisable = 0;
			this.buttonOK.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonOK.Size = new System.Drawing.Size(120, 51);
			this.buttonOK.StretchImage = false;
			this.buttonOK.TabIndex = 21;
			this.buttonOK.Text = "OK";
			this.buttonOK.UseVisualStyleBackColor = false;
			this.buttonOK.Click += new System.EventHandler(buttonOK_Click);
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label1.Location = new System.Drawing.Point(66, 148);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(261, 40);
			this.label1.TabIndex = 26;
			this.label1.Text = "湖南长沙高新开发区文轩路27号麓谷钰园B8栋广电计量大厦16楼1601-2号";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelLink.AutoSize = true;
			this.labelLink.BackColor = System.Drawing.Color.Transparent;
			this.labelLink.Cursor = System.Windows.Forms.Cursors.Hand;
			this.labelLink.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.labelLink.ForeColor = System.Drawing.Color.FromArgb(69, 128, 172);
			this.labelLink.Location = new System.Drawing.Point(9, 105);
			this.labelLink.Name = "labelLink";
			this.labelLink.Size = new System.Drawing.Size(130, 13);
			this.labelLink.TabIndex = 28;
			this.labelLink.Text = "www.bspmedical.com";
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label4.Location = new System.Drawing.Point(9, 89);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(290, 13);
			this.label4.TabIndex = 27;
			this.label4.Text = "Copyright © BSP Medical Ltd. All rights reserved.";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
			this.pictureBox2.Location = new System.Drawing.Point(12, 148);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(48, 40);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 29;
			this.pictureBox2.TabStop = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(232, 232, 232);
			base.ClientSize = new System.Drawing.Size(553, 323);
			base.Controls.Add(this.labelText);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.formBorder);
			this.DoubleBuffered = true;
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "HyperBioAbout";
			this.Text = "About";
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.formBorder.ResumeLayout(false);
			this.formBorder.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
