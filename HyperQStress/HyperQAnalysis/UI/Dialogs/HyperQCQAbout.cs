using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using License;

namespace HyperQAnalysis.UI.Dialogs
{
	public class HyperQCQAbout : Form, IResourceLoadable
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
		private Label label11;
		private Label label10;
		private Label label9;
		private Label shortVersion;
		private Label label8;
		private Label productName;
		private Label label7;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label1;
		private Label label16;
		private Label label14;
		private Label label13;
		private Label label15;
		private Label label12;

		public HyperQCQAbout()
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
			// The registration particulars (注册人, 生产企业, 注册证), in the order the box showed them.
			layout.Lines(label1, label5, label12, label6, layout.Group(FlowDirection.LeftToRight, label7, productName), layout.Group(FlowDirection.LeftToRight, label8, shortVersion), label13, label14, label9, label15, label10, label11, label16);
			layout.Text(label3);
			layout.Buttons(buttonOK);
			layout.Finish();
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		public void LoadResources()
		{
			labelText.Text = Texts.ProductName;
			buttonOK.Text = Texts.OK;
			licenseTitle.Text = Texts.LicenseTitle;
			label4.Text = Texts.Copyright;
			productName.Text = Texts.ProductName;
			shortVersion.Text = "V" + AppType.ProductVersion.Substring(0, AppType.ProductVersion.IndexOf("."));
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
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.labelText = new System.Windows.Forms.Label();
			this.labelVersion = new System.Windows.Forms.Label();
			this.licenseTitle = new System.Windows.Forms.Label();
			this.licensetype = new System.Windows.Forms.Label();
			this.formBorder = new System.Windows.Forms.Panel();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.shortVersion = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.productName = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.buttonOK = new GUIUtils.BSPImageButton();
			this.label12 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.formBorder.SuspendLayout();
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
			this.formBorder.Controls.Add(this.label16);
			this.formBorder.Controls.Add(this.label11);
			this.formBorder.Controls.Add(this.label10);
			this.formBorder.Controls.Add(this.label14);
			this.formBorder.Controls.Add(this.label13);
			this.formBorder.Controls.Add(this.label15);
			this.formBorder.Controls.Add(this.label9);
			this.formBorder.Controls.Add(this.shortVersion);
			this.formBorder.Controls.Add(this.label8);
			this.formBorder.Controls.Add(this.productName);
			this.formBorder.Controls.Add(this.label7);
			this.formBorder.Controls.Add(this.label6);
			this.formBorder.Controls.Add(this.label12);
			this.formBorder.Controls.Add(this.label5);
			this.formBorder.Controls.Add(this.label4);
			this.formBorder.Controls.Add(this.label1);
			this.formBorder.Controls.Add(this.label2);
			this.formBorder.Controls.Add(this.label3);
			this.formBorder.Controls.Add(this.labelVersion);
			this.formBorder.Controls.Add(this.licensetype);
			this.formBorder.Controls.Add(this.licenseTitle);
			this.formBorder.Controls.Add(this.buttonOK);
			this.formBorder.Dock = System.Windows.Forms.DockStyle.Fill;
			this.formBorder.Location = new System.Drawing.Point(0, 0);
			this.formBorder.Name = "formBorder";
			this.formBorder.Size = new System.Drawing.Size(553, 446);
			this.formBorder.TabIndex = 24;
			this.formBorder.MouseDown += new System.Windows.Forms.MouseEventHandler(formBorder_MouseDown);
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(17, 365);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(272, 13);
			this.label11.TabIndex = 26;
			this.label11.Text = "生产企业地址：重庆市北碚区方正大道96号A4区1楼";
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(17, 341);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(296, 13);
			this.label10.TabIndex = 26;
			this.label10.Text = "注册人地址：重庆市北碚区方正大道96号A4区1楼0102室";
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(17, 293);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(294, 13);
			this.label9.TabIndex = 26;
			this.label9.Text = "注册人/生产企业名称：毕胜普生物科技（重庆）有限公司";
			this.shortVersion.AutoSize = true;
			this.shortVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.shortVersion.Location = new System.Drawing.Point(105, 219);
			this.shortVersion.Name = "shortVersion";
			this.shortVersion.Size = new System.Drawing.Size(25, 17);
			this.shortVersion.TabIndex = 26;
			this.shortVersion.Text = "V2";
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(17, 221);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(82, 13);
			this.label8.TabIndex = 26;
			this.label8.Text = "软件发布版本:";
			this.productName.AutoSize = true;
			this.productName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.productName.Location = new System.Drawing.Point(57, 195);
			this.productName.Name = "productName";
			this.productName.Size = new System.Drawing.Size(165, 17);
			this.productName.TabIndex = 26;
			this.productName.Text = "HyperQ Analyzer-Stress ";
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(17, 197);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(34, 13);
			this.label7.TabIndex = 26;
			this.label7.Text = "型号:";
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(17, 173);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(157, 13);
			this.label6.TabIndex = 26;
			this.label6.Text = "软件名称：心电数据分析软件";
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(17, 125);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(118, 13);
			this.label5.TabIndex = 26;
			this.label5.Text = "医疗器械注册证编号:";
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(17, 101);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(169, 13);
			this.label4.TabIndex = 26;
			this.label4.Text = "医疗器械生产企业许可证编号：\r\n";
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 101);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(169, 13);
			this.label1.TabIndex = 26;
			this.label1.Text = "医疗器械生产企业许可证编号：\r\n";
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
			this.label3.Location = new System.Drawing.Point(181, 415);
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
			this.buttonOK.Location = new System.Drawing.Point(409, 372);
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
			this.label12.AutoSize = true;
			this.label12.Location = new System.Drawing.Point(17, 149);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(106, 13);
			this.label12.TabIndex = 26;
			this.label12.Text = "产品技术要求编号:";
			this.label13.AutoSize = true;
			this.label13.Location = new System.Drawing.Point(17, 245);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(109, 13);
			this.label13.TabIndex = 26;
			this.label13.Text = "生产日期：见外包装";
			this.label14.AutoSize = true;
			this.label14.Location = new System.Drawing.Point(17, 269);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(79, 13);
			this.label14.TabIndex = 26;
			this.label14.Text = "使用期限：2年";
			this.label15.AutoSize = true;
			this.label15.Location = new System.Drawing.Point(17, 317);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(219, 13);
			this.label15.TabIndex = 26;
			this.label15.Text = "注册人/生产企业联系方式：023-63220739";
			this.label16.AutoSize = true;
			this.label16.Location = new System.Drawing.Point(17, 389);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(91, 13);
			this.label16.TabIndex = 26;
			this.label16.Text = "其他详见说明书";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(232, 232, 232);
			base.ClientSize = new System.Drawing.Size(553, 446);
			base.Controls.Add(this.labelText);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.formBorder);
			this.DoubleBuffered = true;
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "HyperQCQAbout";
			this.Text = "About";
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.formBorder.ResumeLayout(false);
			this.formBorder.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
