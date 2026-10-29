using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using License;
using log4net;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class LicenseWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LicenseWin));
		private string _licenseID;
		private string _CPUID;
		private BSPMessageBox.MessageBoxIcon _icon;
		private IContainer components;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private ToolTip toolTip1;
		private BSPLabel labelLicenseStatus;
		private BSPLabel bspLabel2;
		private BSPLabel bspLabel4;
		private BSPLabel bspLabel5;
		private ExtendedTextBox textBox1;
		private ExtendedTextBox textBox3;
		private ExtendedTextBox textBox2;
		private ExtendedTextBox textBox4;
		protected BSPImageButton bspImageButton1;
		protected BSPImageButton buttonFreeTests;
		private NumericUpDown freeTestsNum;

		public string Title
		{
			get
			{
				return labelLicenseStatus.Text;
			}
			set
			{
				labelLicenseStatus.Text = value;
			}
		}

		public new BSPMessageBox.MessageBoxIcon Icon
		{
			get
			{
				return _icon;
			}
			set
			{
				_icon = value;
			}
		}

		public string CPUID
		{
			get
			{
				return _CPUID;
			}
			set
			{
				_CPUID = value;
			}
		}

		public string LicenseID
		{
			get
			{
				return _licenseID;
			}
			set
			{
				_licenseID = value;
			}
		}

		public LicenseWin()
		{
			InitializeComponent();
			bspLabel4.Parent = pictureBackground;
			labelLicenseStatus.Parent = pictureBackground;
			bspLabel2.Parent = pictureBackground;
			bspLabel5.Parent = pictureBackground;
			base.ActiveControl = textBox1;
			bool visible = false;
			buttonFreeTests.Visible = visible;
			freeTestsNum.Visible = visible;
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.Heading(labelLicenseStatus);
			layout.Text(bspLabel2);
			bspImageButton1.AutoSize = true;
			bspImageButton1.MinimumSize = new Size(88, 26);
			bspImageButton1.Size = bspImageButton1.MinimumSize;
			layout.Line(bspLabel5, bspImageButton1);
			layout.Text(bspLabel4);
			foreach (TextBox box in new TextBox[4] { textBox1, textBox2, textBox3, textBox4 })
			{
				box.Width = 64;
				box.TextAlign = HorizontalAlignment.Center;
			}
			layout.Line(textBox1, textBox2, textBox3, textBox4);
			layout.LeftButtons(freeTestsNum, buttonFreeTests);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish(null, 440);
		}

		private void LoadResources()
		{
			bspLabel2.Text = Texts.ContactBSP;
			bspLabel4.Text = Texts.EnterProductKey;
			buttonCancel.Text = Texts.Cancel;
			OKbutton.Text = Texts.OK;
			bspImageButton1.Text = Texts.CopyID;
			labelTitle.Text = Texts.LicenseTitle;
		}

		private void LicenseWin_Load(object sender, EventArgs e)
		{
			Init();
		}

		protected void Init()
		{
			if (!base.DesignMode)
			{
				Cursor = Cursors.WaitCursor;
				Cursor = Cursors.Default;
			}
			bspLabel5.Text = _CPUID;
		}

		protected virtual void buttonCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			Close();
		}

		private void patientDataGrid_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			OKbutton_Click(sender, null);
		}

		public bool ShowDialogAndApply(IWin32Window owner, ProductType productType)
		{
			for (DialogResult dialogResult = ShowDialog(owner); dialogResult != DialogResult.Cancel; dialogResult = ShowDialog(owner))
			{
				if (dialogResult == DialogResult.Ignore || RegistryHelper.ApplyProductKey(new ProductKey(LicenseID), productType, HyperQWin.Version) == RegistryHelper.ApplyKeyResult.OK)
				{
					return true;
				}
				BSPMessageBox.Show(Texts.LicenseInvalid, Texts.LicenseTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
			}
			return false;
		}

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			string productKey = textBox1.Text + textBox2.Text + textBox3.Text + textBox4.Text;
			if (productKey.Length == ProductKey.ProductKeyLength)
			{
				if (!ProductKey.Validate(new ProductKey(productKey), MachineId.GetMachineId(ProductType.Rest, HyperQWin.Version)))
				{
					BSPMessageBox.Show(Texts.LicenseInvalid, Texts.LicenseTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
					return;
				}
				_licenseID = productKey;
				base.DialogResult = DialogResult.OK;
				Close();
			}
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("mailto:info@bsp.co.il");
		}

		private void textBox_TextChanged(object sender, EventArgs e)
		{
			if (((TextBox)sender).TextLength == 4)
			{
				SelectNextControl(base.ActiveControl, forward: true, tabStopOnly: true, nested: true, wrap: true);
			}
		}

		private void bspImageButton1_Click(object sender, EventArgs e)
		{
			Thread thread = new Thread(ThreadMethod);
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
		}

		private void ThreadMethod()
		{
			try
			{
				Clipboard.SetText(_CPUID);
			}
			catch (Exception ex)
			{
				BSPMessageBox.Show(ex.Message, Texts.Print, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Info);
			}
		}

		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void buttonFreeTests_Click(object sender, EventArgs e)
		{
			if (RegistryHelper.SetFreeTests(ProductType.Rest, HyperQWin.Version, (int)freeTestsNum.Value))
			{
				base.DialogResult = DialogResult.Ignore;
				Close();
			}
		}

		private void textBox_Pasted(object sender, ClipboardEventArgs e)
		{
			try
			{
				string clipboardText = e.ClipboardText;
				if (!string.IsNullOrEmpty(clipboardText) && clipboardText.Contains("-") && clipboardText.Split('-').Length == ProductKey.ProductKeyLength / 4)
				{
					string[] keyParts = clipboardText.Split('-');
					textBox1.Text = keyParts[0];
					textBox2.Text = keyParts[1];
					textBox3.Text = keyParts[2];
					textBox4.Text = keyParts[3];
					((ExtendedTextBox)sender).PasteHandled = true;
				}
				else if (!clipboardText.Contains("-") && clipboardText.Length == ProductKey.ProductKeyLength)
				{
					textBox1.Text = clipboardText.Substring(0, 4);
					textBox2.Text = clipboardText.Substring(4, 4);
					textBox3.Text = clipboardText.Substring(8, 4);
					textBox4.Text = clipboardText.Substring(12, 4);
					((ExtendedTextBox)sender).PasteHandled = true;
				}
				else
				{
					((ExtendedTextBox)sender).PasteHandled = false;
				}
			}
			catch
			{
				((ExtendedTextBox)sender).PasteHandled = false;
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.LicenseWin));
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.labelLicenseStatus = new GUIUtils.BSPLabel();
			this.bspLabel2 = new GUIUtils.BSPLabel();
			this.bspLabel4 = new GUIUtils.BSPLabel();
			this.bspLabel5 = new GUIUtils.BSPLabel();
			this.textBox1 = new CommonUtils.ExtendedTextBox();
			this.textBox3 = new CommonUtils.ExtendedTextBox();
			this.textBox2 = new CommonUtils.ExtendedTextBox();
			this.textBox4 = new CommonUtils.ExtendedTextBox();
			this.bspImageButton1 = new GUIUtils.BSPImageButton();
			this.buttonFreeTests = new GUIUtils.BSPImageButton();
			this.freeTestsNum = new System.Windows.Forms.NumericUpDown();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			this.panelBackButtons.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.freeTestsNum).BeginInit();
			base.SuspendLayout();
			resources.ApplyResources(base.labelTitle, "labelTitle");
			resources.ApplyResources(base.pictureBackground, "pictureBackground");
			base.buttonClose.FlatAppearance.BorderSize = 0;
			resources.ApplyResources(base.buttonClose, "buttonClose");
			resources.ApplyResources(this.panelBackButtons, "panelBackButtons");
			this.panelBackButtons.Controls.Add(this.OKbutton);
			this.panelBackButtons.Controls.Add(this.buttonCancel);
			this.panelBackButtons.Name = "panelBackButtons";
			resources.ApplyResources(this.OKbutton, "OKbutton");
			this.OKbutton.BackColor = System.Drawing.Color.Transparent;
			this.OKbutton.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.OKbutton.Down = false;
			this.OKbutton.FlatAppearance.BorderSize = 0;
			this.OKbutton.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.OKbutton.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.OKbutton.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.OKbutton.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.OKbutton.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.OKbutton.IconInactive = null;
			this.OKbutton.IconMouseOver = null;
			this.OKbutton.IconNormal = null;
			this.OKbutton.IconPressed = null;
			this.OKbutton.ImageInactive = null;
			this.OKbutton.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.OKbutton.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.OKbutton.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.OKbutton.Name = "OKbutton";
			this.OKbutton.OffsetPressedContent = true;
			this.OKbutton.PressedDisable = 0;
			this.OKbutton.Shape = GUIUtils.BtnShape.Rectangle;
			this.OKbutton.StretchImage = false;
			this.OKbutton.UseVisualStyleBackColor = false;
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			resources.ApplyResources(this.buttonCancel, "buttonCancel");
			this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonCancel.Down = false;
			this.buttonCancel.FlatAppearance.BorderSize = 0;
			this.buttonCancel.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.buttonCancel.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonCancel.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.IconInactive = null;
			this.buttonCancel.IconMouseOver = null;
			this.buttonCancel.IconNormal = null;
			this.buttonCancel.IconPressed = null;
			this.buttonCancel.ImageInactive = null;
			this.buttonCancel.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.OffsetPressedContent = true;
			this.buttonCancel.PressedDisable = 0;
			this.buttonCancel.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonCancel.StretchImage = false;
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			this.labelLicenseStatus.AntiAlias = true;
			this.labelLicenseStatus.BackColor = System.Drawing.Color.Transparent;
			this.labelLicenseStatus.Cursor = System.Windows.Forms.Cursors.Default;
			resources.ApplyResources(this.labelLicenseStatus, "labelLicenseStatus");
			this.labelLicenseStatus.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.labelLicenseStatus.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelLicenseStatus.ImagePosition");
			this.labelLicenseStatus.Name = "labelLicenseStatus";
			this.toolTip1.SetToolTip(this.labelLicenseStatus, resources.GetString("labelLicenseStatus.ToolTip"));
			this.bspLabel2.AntiAlias = true;
			this.bspLabel2.BackColor = System.Drawing.Color.Transparent;
			this.bspLabel2.Cursor = System.Windows.Forms.Cursors.Default;
			resources.ApplyResources(this.bspLabel2, "bspLabel2");
			this.bspLabel2.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel2.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel2.ImagePosition");
			this.bspLabel2.Name = "bspLabel2";
			this.toolTip1.SetToolTip(this.bspLabel2, resources.GetString("bspLabel2.ToolTip"));
			this.bspLabel4.AntiAlias = true;
			this.bspLabel4.BackColor = System.Drawing.Color.Transparent;
			this.bspLabel4.Cursor = System.Windows.Forms.Cursors.Default;
			resources.ApplyResources(this.bspLabel4, "bspLabel4");
			this.bspLabel4.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel4.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel4.ImagePosition");
			this.bspLabel4.Name = "bspLabel4";
			this.toolTip1.SetToolTip(this.bspLabel4, resources.GetString("bspLabel4.ToolTip"));
			this.bspLabel5.AntiAlias = true;
			this.bspLabel5.BackColor = System.Drawing.Color.Transparent;
			this.bspLabel5.Cursor = System.Windows.Forms.Cursors.Default;
			resources.ApplyResources(this.bspLabel5, "bspLabel5");
			this.bspLabel5.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel5.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel5.ImagePosition");
			this.bspLabel5.Name = "bspLabel5";
			this.toolTip1.SetToolTip(this.bspLabel5, resources.GetString("bspLabel5.ToolTip"));
			resources.ApplyResources(this.textBox1, "textBox1");
			this.textBox1.Name = "textBox1";
			this.textBox1.PasteHandled = false;
			this.textBox1.Pasted += new System.EventHandler<CommonUtils.ClipboardEventArgs>(textBox_Pasted);
			this.textBox1.TextChanged += new System.EventHandler(textBox_TextChanged);
			this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox1_KeyPress);
			resources.ApplyResources(this.textBox3, "textBox3");
			this.textBox3.Name = "textBox3";
			this.textBox3.PasteHandled = false;
			this.textBox3.Pasted += new System.EventHandler<CommonUtils.ClipboardEventArgs>(textBox_Pasted);
			this.textBox3.TextChanged += new System.EventHandler(textBox_TextChanged);
			resources.ApplyResources(this.textBox2, "textBox2");
			this.textBox2.Name = "textBox2";
			this.textBox2.PasteHandled = false;
			this.textBox2.Pasted += new System.EventHandler<CommonUtils.ClipboardEventArgs>(textBox_Pasted);
			this.textBox2.TextChanged += new System.EventHandler(textBox_TextChanged);
			resources.ApplyResources(this.textBox4, "textBox4");
			this.textBox4.Name = "textBox4";
			this.textBox4.PasteHandled = false;
			this.textBox4.Pasted += new System.EventHandler<CommonUtils.ClipboardEventArgs>(textBox_Pasted);
			this.textBox4.TextChanged += new System.EventHandler(textBox_TextChanged);
			resources.ApplyResources(this.bspImageButton1, "bspImageButton1");
			this.bspImageButton1.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			this.bspImageButton1.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.bspImageButton1.Down = false;
			this.bspImageButton1.FlatAppearance.BorderSize = 0;
			this.bspImageButton1.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.bspImageButton1.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.bspImageButton1.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.bspImageButton1.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.bspImageButton1.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.bspImageButton1.IconInactive = null;
			this.bspImageButton1.IconMouseOver = null;
			this.bspImageButton1.IconNormal = null;
			this.bspImageButton1.IconPressed = null;
			this.bspImageButton1.ImageInactive = null;
			this.bspImageButton1.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.bspImageButton1.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.bspImageButton1.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.bspImageButton1.Name = "bspImageButton1";
			this.bspImageButton1.OffsetPressedContent = true;
			this.bspImageButton1.PressedDisable = 0;
			this.bspImageButton1.Shape = GUIUtils.BtnShape.Rectangle;
			this.bspImageButton1.StretchImage = false;
			this.bspImageButton1.TabStop = false;
			this.bspImageButton1.UseVisualStyleBackColor = false;
			this.bspImageButton1.Click += new System.EventHandler(bspImageButton1_Click);
			this.buttonFreeTests.BackColor = System.Drawing.Color.FromArgb(218, 222, 224);
			this.buttonFreeTests.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			resources.ApplyResources(this.buttonFreeTests, "buttonFreeTests");
			this.buttonFreeTests.Down = false;
			this.buttonFreeTests.FlatAppearance.BorderSize = 0;
			this.buttonFreeTests.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.buttonFreeTests.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonFreeTests.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonFreeTests.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonFreeTests.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonFreeTests.IconInactive = null;
			this.buttonFreeTests.IconMouseOver = null;
			this.buttonFreeTests.IconNormal = null;
			this.buttonFreeTests.IconPressed = null;
			this.buttonFreeTests.ImageInactive = null;
			this.buttonFreeTests.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.buttonFreeTests.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonFreeTests.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.buttonFreeTests.Name = "buttonFreeTests";
			this.buttonFreeTests.OffsetPressedContent = true;
			this.buttonFreeTests.PressedDisable = 0;
			this.buttonFreeTests.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonFreeTests.StretchImage = false;
			this.buttonFreeTests.TabStop = false;
			this.buttonFreeTests.UseVisualStyleBackColor = false;
			this.buttonFreeTests.Click += new System.EventHandler(buttonFreeTests_Click);
			this.freeTestsNum.BackColor = System.Drawing.Color.FromArgb(234, 245, 255);
			this.freeTestsNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
			resources.ApplyResources(this.freeTestsNum, "freeTestsNum");
			this.freeTestsNum.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.freeTestsNum.Name = "freeTestsNum";
			this.freeTestsNum.TabStop = false;
			this.freeTestsNum.Value = new decimal(new int[4] { 100, 0, 0, 0 });
			base.AcceptButton = this.OKbutton;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.CancelButton = this.buttonCancel;
			base.Controls.Add(this.freeTestsNum);
			base.Controls.Add(this.buttonFreeTests);
			base.Controls.Add(this.bspImageButton1);
			base.Controls.Add(this.textBox4);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.bspLabel5);
			base.Controls.Add(this.bspLabel4);
			base.Controls.Add(this.bspLabel2);
			base.Controls.Add(this.labelLicenseStatus);
			base.Controls.Add(this.panelBackButtons);
			base.Name = "LicenseWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(LicenseWin_Load);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.labelLicenseStatus, 0);
			base.Controls.SetChildIndex(this.bspLabel2, 0);
			base.Controls.SetChildIndex(this.bspLabel4, 0);
			base.Controls.SetChildIndex(this.bspLabel5, 0);
			base.Controls.SetChildIndex(this.textBox1, 0);
			base.Controls.SetChildIndex(this.textBox2, 0);
			base.Controls.SetChildIndex(this.textBox3, 0);
			base.Controls.SetChildIndex(this.textBox4, 0);
			base.Controls.SetChildIndex(this.bspImageButton1, 0);
			base.Controls.SetChildIndex(this.buttonFreeTests, 0);
			base.Controls.SetChildIndex(this.freeTestsNum, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			this.panelBackButtons.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.freeTestsNum).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
