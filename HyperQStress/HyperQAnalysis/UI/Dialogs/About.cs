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
	public class About : Form, IResourceLoadable
	{
		public const int WM_NCLBUTTONDOWN = 161;
		public const int HT_CAPTION = 2;
		private IContainer components;
		private PictureBox pictureBox1;
		private Label labelText;
		private Label labelVersion;
		private Label licenseTitle;
		private Label licensetype;
		private Label label4;
		private Label labelLink;
		private BSPImageButton buttonOK;
		private PictureBox pictureBox2;
		private Label label1;
		private PictureBox pictureBox3;
		private Label label2;
		private PictureBox pictureBox4;
		private Panel formBorder;
		private Label label3;
		private PictureBox barcode;
		private PictureBox pictureBox5;
		private Label label5;

		public About()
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
			labelVersion.Text = Texts.ProductVersion;
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.ProductHeader(pictureBox1, new Control[2] { labelText, labelVersion }, layout.Group(FlowDirection.LeftToRight, licenseTitle, licensetype));
			layout.Text(label4);
			label4.Margin = Padding.Empty;
			layout.Link(labelLink);
			// Manufacturer and date of manufacture, the EU representative, the UDI and the CE mark.
			layout.Line(pictureBox2, label1, pictureBox5, label5);
			pictureBox2.Margin = new Padding(0, 0, 12, 0);
			label1.Margin = new Padding(0, 0, 24, 0);
			layout.Line(pictureBox4, label2);
			pictureBox4.Margin = new Padding(0, 0, 12, 0);
			layout.Line(barcode, pictureBox3);
			barcode.Margin = new Padding(0, 0, 24, 0);
			pictureBox3.Size = new Size(84, 69);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.About));
			this.labelText = new System.Windows.Forms.Label();
			this.labelVersion = new System.Windows.Forms.Label();
			this.licenseTitle = new System.Windows.Forms.Label();
			this.licensetype = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.labelLink = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.formBorder = new System.Windows.Forms.Panel();
			this.barcode = new System.Windows.Forms.PictureBox();
			this.pictureBox5 = new System.Windows.Forms.PictureBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.pictureBox3 = new System.Windows.Forms.PictureBox();
			this.buttonOK = new GUIUtils.BSPImageButton();
			this.pictureBox4 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.formBorder.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.barcode).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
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
			this.labelVersion.Location = new System.Drawing.Point(426, 17);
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
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label4.Location = new System.Drawing.Point(10, 90);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(290, 13);
			this.label4.TabIndex = 19;
			this.label4.Text = "Copyright © BSP Medical Ltd. All rights reserved.";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelLink.AutoSize = true;
			this.labelLink.BackColor = System.Drawing.Color.Transparent;
			this.labelLink.Cursor = System.Windows.Forms.Cursors.Hand;
			this.labelLink.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.labelLink.ForeColor = System.Drawing.Color.FromArgb(69, 128, 172);
			this.labelLink.Location = new System.Drawing.Point(10, 106);
			this.labelLink.Name = "labelLink";
			this.labelLink.Size = new System.Drawing.Size(130, 13);
			this.labelLink.TabIndex = 20;
			this.labelLink.Text = "www.bspmedical.com";
			this.labelLink.Click += new System.EventHandler(labelLink_Click);
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label1.Location = new System.Drawing.Point(67, 149);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(217, 40);
			this.label1.TabIndex = 19;
			this.label1.Text = "BSP Medical Ltd.\r\nMenachem Begin 125 Street, Tel Aviv-Yafo 6107002, Israel";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label2.Location = new System.Drawing.Point(139, 207);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(234, 91);
			this.label2.TabIndex = 19;
			this.label2.Text = "Obelis s.a\r\nBoulevard Général Wahis 53\r\n1030 Brussels, BELGIUM\r\nTel:   +(32) 2. 732.59.54\r\nFax:  +(32) 2.732.60.03\r\nE-Mail : mail@obelis.net";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.formBorder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.formBorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.formBorder.Controls.Add(this.barcode);
			this.formBorder.Controls.Add(this.pictureBox5);
			this.formBorder.Controls.Add(this.label5);
			this.formBorder.Controls.Add(this.label3);
			this.formBorder.Controls.Add(this.labelLink);
			this.formBorder.Controls.Add(this.labelVersion);
			this.formBorder.Controls.Add(this.licensetype);
			this.formBorder.Controls.Add(this.pictureBox3);
			this.formBorder.Controls.Add(this.licenseTitle);
			this.formBorder.Controls.Add(this.buttonOK);
			this.formBorder.Controls.Add(this.label4);
			this.formBorder.Controls.Add(this.pictureBox4);
			this.formBorder.Controls.Add(this.label2);
			this.formBorder.Dock = System.Windows.Forms.DockStyle.Fill;
			this.formBorder.Location = new System.Drawing.Point(0, 0);
			this.formBorder.Name = "formBorder";
			this.formBorder.Size = new System.Drawing.Size(553, 379);
			this.formBorder.TabIndex = 24;
			this.formBorder.MouseDown += new System.Windows.Forms.MouseEventHandler(formBorder_MouseDown);
			this.barcode.Image = (System.Drawing.Image)resources.GetObject("barcode.Image");
			this.barcode.Location = new System.Drawing.Point(3, 315);
			this.barcode.Name = "barcode";
			this.barcode.Size = new System.Drawing.Size(332, 57);
			this.barcode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.barcode.TabIndex = 28;
			this.barcode.TabStop = false;
			this.pictureBox5.Image = (System.Drawing.Image)resources.GetObject("pictureBox5.Image");
			this.pictureBox5.Location = new System.Drawing.Point(287, 148);
			this.pictureBox5.Name = "pictureBox5";
			this.pictureBox5.Size = new System.Drawing.Size(48, 40);
			this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox5.TabIndex = 27;
			this.pictureBox5.TabStop = false;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label5.Location = new System.Drawing.Point(341, 161);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(85, 40);
			this.label5.TabIndex = 26;
			this.label5.Text = "2020-11-23";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
			this.pictureBox3.Image = (System.Drawing.Image)resources.GetObject("pictureBox3.Image");
			this.pictureBox3.Location = new System.Drawing.Point(436, 90);
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.Size = new System.Drawing.Size(112, 92);
			this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox3.TabIndex = 23;
			this.pictureBox3.TabStop = false;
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
			this.buttonOK.Location = new System.Drawing.Point(420, 321);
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
			this.pictureBox4.Image = (System.Drawing.Image)resources.GetObject("pictureBox4.Image");
			this.pictureBox4.Location = new System.Drawing.Point(11, 207);
			this.pictureBox4.Name = "pictureBox4";
			this.pictureBox4.Size = new System.Drawing.Size(122, 70);
			this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox4.TabIndex = 23;
			this.pictureBox4.TabStop = false;
			this.pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
			this.pictureBox2.Location = new System.Drawing.Point(13, 149);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(48, 40);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 22;
			this.pictureBox2.TabStop = false;
			this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
			this.pictureBox1.Location = new System.Drawing.Point(13, 13);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(141, 64);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(232, 232, 232);
			base.ClientSize = new System.Drawing.Size(553, 379);
			base.Controls.Add(this.pictureBox2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.labelText);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.formBorder);
			this.DoubleBuffered = true;
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "About";
			this.Text = "About";
			this.formBorder.ResumeLayout(false);
			this.formBorder.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.barcode).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
