using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using HyperQAnalysis.UI.Dialogs;
using License;
using log4net;

namespace HyperQAnalysis.UI.Controls
{
	public class MenuHelp : MenuForm, IResourceLoadable
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MenuHelp));
		private readonly HyperQWin _hyperQWin;
		private IContainer components;
		private BSPImageButton buttonAbout;
		private BSPImageButton buttonUserGuide;
		private BSPImageButton buttonUpdateLicense;
		private BSPImageButton buttonSwitchLanguage;
		private BSPImageButton buttonChangePassword;

		public MenuHelp(HyperQWin hyperQWin)
		{
			InitializeComponent();
			LoadResources();
			_hyperQWin = hyperQWin;
			if (!AppType.CanSwitchLanguage)
			{
				buttonSwitchLanguage.Visible = false;
				buttonUpdateLicense.Location = new Point(buttonUpdateLicense.Location.X, buttonUpdateLicense.Location.Y - buttonSwitchLanguage.Height);
				buttonChangePassword.Location = new Point(buttonChangePassword.Location.X, buttonChangePassword.Location.Y - buttonChangePassword.Height);
			}
			if (RegistryHelper.HasUnlimitedTests(ProductType.Stress, HyperQWin.Version))
			{
				buttonUpdateLicense.Visible = false;
				buttonChangePassword.Location = new Point(buttonChangePassword.Location.X, buttonChangePassword.Location.Y - buttonChangePassword.Height);
			}
			buttonChangePassword.Visible = AppType.LoginRequired;
			base.Height = buttonAbout.Height * VisibleButtons();
		}

		private int VisibleButtons()
		{
			int visibleCount = 0;
			if (buttonAbout.Visible)
			{
				visibleCount++;
			}
			if (buttonSwitchLanguage.Visible)
			{
				visibleCount++;
			}
			if (buttonUpdateLicense.Visible)
			{
				visibleCount++;
			}
			if (buttonChangePassword.Visible)
			{
				visibleCount++;
			}
			return visibleCount;
		}

		private void buttonUserGuide_Click(object sender, EventArgs e)
		{
			try
			{
				_hyperQWin.TopMost = false;
				_hyperQWin.WindowState = FormWindowState.Maximized;
				_hyperQWin.WindowState = FormWindowState.Normal;
				Process.Start(BSPAppSettings.GetHelpFile());
			}
			catch (Exception ex)
			{
				_log.Error(ex.Message);
				BSPMessageBox.Show(Texts.OpenHelpFileError, string.Empty, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
			}
			Close();
		}

		private void buttonAbout_Click(object sender, EventArgs e)
		{
			AppType.AboutForm.ShowDialog(_hyperQWin);
			Close();
		}

		private void buttonUpdateLicense_Click(object sender, EventArgs e)
		{
			_hyperQWin.GetNewLicense(Texts.LicenseUpdate);
		}

		public void LoadResources()
		{
			buttonAbout.Text = Texts.About;
			buttonSwitchLanguage.Text = Texts.SwitchLanguage;
			buttonUpdateLicense.Text = Texts.UpdateLicense;
			buttonChangePassword.Text = Texts.ChangePassword;
		}

		private void buttonSwitchLanguage_Click(object sender, EventArgs e)
		{
			string languageCode = ConfigurationManager.AppSettings["language"];
			if (languageCode == "cn")
			{
				languageCode = "en";
			}
			else
			{
				languageCode = "cn";
				BSPAppSettings.UpdateSettingParam("yyyy/MM/dd", 9);
			}
			UpdateSetting("language", languageCode);
		}

		private static void UpdateSetting(string key, string value)
		{
			Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
			configuration.AppSettings.Settings[key].Value = value;
			configuration.Save();
			ConfigurationManager.RefreshSection("appSettings");
			MessageBox.Show("Please restart the application for the applied changes to take effect.");
		}

		private void buttonChangePassword_Click(object sender, EventArgs e)
		{
			ChangePasswordWin changePasswordWin = new ChangePasswordWin();
			if (changePasswordWin.ShowDialog() == DialogResult.OK)
			{
				BSPAppSettings.UpdateSettingParam(changePasswordWin.NewPassword, 11);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Controls.MenuHelp));
			this.buttonChangePassword = new GUIUtils.BSPImageButton();
			this.buttonSwitchLanguage = new GUIUtils.BSPImageButton();
			this.buttonUpdateLicense = new GUIUtils.BSPImageButton();
			this.buttonAbout = new GUIUtils.BSPImageButton();
			this.buttonUserGuide = new GUIUtils.BSPImageButton();
			base.panelBackground.SuspendLayout();
			base.SuspendLayout();
			base.panelBackground.BackgroundImage = null;
			base.panelBackground.Controls.Add(this.buttonChangePassword);
			base.panelBackground.Controls.Add(this.buttonSwitchLanguage);
			base.panelBackground.Controls.Add(this.buttonUpdateLicense);
			base.panelBackground.Controls.Add(this.buttonAbout);
			base.panelBackground.Controls.Add(this.buttonUserGuide);
			base.panelBackground.Size = new System.Drawing.Size(146, 148);
			this.buttonChangePassword.BackColor = System.Drawing.Color.Transparent;
			this.buttonChangePassword.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonChangePassword.BackgroundImage");
			this.buttonChangePassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonChangePassword.Down = false;
			this.buttonChangePassword.FlatAppearance.BorderSize = 0;
			this.buttonChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonChangePassword.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonChangePassword.FontColorInactive = System.Drawing.Color.Black;
			this.buttonChangePassword.FontColorMouseOver = System.Drawing.Color.White;
			this.buttonChangePassword.FontColorNormal = System.Drawing.Color.White;
			this.buttonChangePassword.FontColorPressed = System.Drawing.Color.Black;
			this.buttonChangePassword.ForeColor = System.Drawing.Color.White;
			this.buttonChangePassword.IconInactive = null;
			this.buttonChangePassword.IconMouseOver = null;
			this.buttonChangePassword.IconNormal = null;
			this.buttonChangePassword.IconPressed = null;
			this.buttonChangePassword.Image = null;
			this.buttonChangePassword.ImageInactive = null;
			this.buttonChangePassword.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonChangePassword.ImageMouseOver");
			this.buttonChangePassword.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonChangePassword.ImageNormal");
			this.buttonChangePassword.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonChangePassword.ImagePressed");
			this.buttonChangePassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonChangePassword.Location = new System.Drawing.Point(0, 111);
			this.buttonChangePassword.Margin = new System.Windows.Forms.Padding(0);
			this.buttonChangePassword.Name = "buttonChangePassword";
			this.buttonChangePassword.OffsetPressedContent = true;
			this.buttonChangePassword.PressedDisable = 0;
			this.buttonChangePassword.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonChangePassword.Size = new System.Drawing.Size(146, 37);
			this.buttonChangePassword.StretchImage = true;
			this.buttonChangePassword.TabIndex = 8;
			this.buttonChangePassword.Text = "Change Password";
			this.buttonChangePassword.UseVisualStyleBackColor = true;
			this.buttonChangePassword.Click += new System.EventHandler(buttonChangePassword_Click);
			this.buttonSwitchLanguage.BackColor = System.Drawing.Color.Transparent;
			this.buttonSwitchLanguage.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonSwitchLanguage.BackgroundImage");
			this.buttonSwitchLanguage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonSwitchLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonSwitchLanguage.Down = false;
			this.buttonSwitchLanguage.FlatAppearance.BorderSize = 0;
			this.buttonSwitchLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonSwitchLanguage.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonSwitchLanguage.FontColorInactive = System.Drawing.Color.Black;
			this.buttonSwitchLanguage.FontColorMouseOver = System.Drawing.Color.White;
			this.buttonSwitchLanguage.FontColorNormal = System.Drawing.Color.White;
			this.buttonSwitchLanguage.FontColorPressed = System.Drawing.Color.Black;
			this.buttonSwitchLanguage.ForeColor = System.Drawing.Color.White;
			this.buttonSwitchLanguage.IconInactive = null;
			this.buttonSwitchLanguage.IconMouseOver = null;
			this.buttonSwitchLanguage.IconNormal = null;
			this.buttonSwitchLanguage.IconPressed = null;
			this.buttonSwitchLanguage.Image = null;
			this.buttonSwitchLanguage.ImageInactive = null;
			this.buttonSwitchLanguage.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonSwitchLanguage.ImageMouseOver");
			this.buttonSwitchLanguage.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonSwitchLanguage.ImageNormal");
			this.buttonSwitchLanguage.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonSwitchLanguage.ImagePressed");
			this.buttonSwitchLanguage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonSwitchLanguage.Location = new System.Drawing.Point(0, 37);
			this.buttonSwitchLanguage.Margin = new System.Windows.Forms.Padding(0);
			this.buttonSwitchLanguage.Name = "buttonSwitchLanguage";
			this.buttonSwitchLanguage.OffsetPressedContent = true;
			this.buttonSwitchLanguage.PressedDisable = 0;
			this.buttonSwitchLanguage.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonSwitchLanguage.Size = new System.Drawing.Size(146, 37);
			this.buttonSwitchLanguage.StretchImage = false;
			this.buttonSwitchLanguage.TabIndex = 7;
			this.buttonSwitchLanguage.Text = "English";
			this.buttonSwitchLanguage.UseVisualStyleBackColor = true;
			this.buttonSwitchLanguage.Click += new System.EventHandler(buttonSwitchLanguage_Click);
			this.buttonUpdateLicense.BackColor = System.Drawing.Color.Transparent;
			this.buttonUpdateLicense.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonUpdateLicense.BackgroundImage");
			this.buttonUpdateLicense.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonUpdateLicense.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonUpdateLicense.Down = false;
			this.buttonUpdateLicense.FlatAppearance.BorderSize = 0;
			this.buttonUpdateLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonUpdateLicense.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonUpdateLicense.FontColorInactive = System.Drawing.Color.Black;
			this.buttonUpdateLicense.FontColorMouseOver = System.Drawing.Color.White;
			this.buttonUpdateLicense.FontColorNormal = System.Drawing.Color.White;
			this.buttonUpdateLicense.FontColorPressed = System.Drawing.Color.Black;
			this.buttonUpdateLicense.ForeColor = System.Drawing.Color.White;
			this.buttonUpdateLicense.IconInactive = null;
			this.buttonUpdateLicense.IconMouseOver = null;
			this.buttonUpdateLicense.IconNormal = null;
			this.buttonUpdateLicense.IconPressed = null;
			this.buttonUpdateLicense.Image = null;
			this.buttonUpdateLicense.ImageInactive = null;
			this.buttonUpdateLicense.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonUpdateLicense.ImageMouseOver");
			this.buttonUpdateLicense.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonUpdateLicense.ImageNormal");
			this.buttonUpdateLicense.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonUpdateLicense.ImagePressed");
			this.buttonUpdateLicense.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonUpdateLicense.Location = new System.Drawing.Point(0, 74);
			this.buttonUpdateLicense.Margin = new System.Windows.Forms.Padding(0);
			this.buttonUpdateLicense.Name = "buttonUpdateLicense";
			this.buttonUpdateLicense.OffsetPressedContent = true;
			this.buttonUpdateLicense.PressedDisable = 0;
			this.buttonUpdateLicense.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonUpdateLicense.Size = new System.Drawing.Size(146, 37);
			this.buttonUpdateLicense.StretchImage = false;
			this.buttonUpdateLicense.TabIndex = 6;
			this.buttonUpdateLicense.Text = "Update License";
			this.buttonUpdateLicense.UseVisualStyleBackColor = true;
			this.buttonUpdateLicense.Click += new System.EventHandler(buttonUpdateLicense_Click);
			this.buttonAbout.BackColor = System.Drawing.Color.Transparent;
			this.buttonAbout.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonAbout.BackgroundImage");
			this.buttonAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonAbout.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonAbout.Down = false;
			this.buttonAbout.FlatAppearance.BorderSize = 0;
			this.buttonAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonAbout.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonAbout.FontColorInactive = System.Drawing.Color.Black;
			this.buttonAbout.FontColorMouseOver = System.Drawing.Color.White;
			this.buttonAbout.FontColorNormal = System.Drawing.Color.White;
			this.buttonAbout.FontColorPressed = System.Drawing.Color.Black;
			this.buttonAbout.ForeColor = System.Drawing.Color.White;
			this.buttonAbout.IconInactive = null;
			this.buttonAbout.IconMouseOver = null;
			this.buttonAbout.IconNormal = null;
			this.buttonAbout.IconPressed = null;
			this.buttonAbout.Image = null;
			this.buttonAbout.ImageInactive = null;
			this.buttonAbout.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonAbout.ImageMouseOver");
			this.buttonAbout.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonAbout.ImageNormal");
			this.buttonAbout.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonAbout.ImagePressed");
			this.buttonAbout.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonAbout.Location = new System.Drawing.Point(0, 0);
			this.buttonAbout.Margin = new System.Windows.Forms.Padding(0);
			this.buttonAbout.Name = "buttonAbout";
			this.buttonAbout.OffsetPressedContent = true;
			this.buttonAbout.PressedDisable = 0;
			this.buttonAbout.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonAbout.Size = new System.Drawing.Size(146, 37);
			this.buttonAbout.StretchImage = false;
			this.buttonAbout.TabIndex = 5;
			this.buttonAbout.Text = "About";
			this.buttonAbout.UseVisualStyleBackColor = true;
			this.buttonAbout.Click += new System.EventHandler(buttonAbout_Click);
			this.buttonUserGuide.BackColor = System.Drawing.Color.Transparent;
			this.buttonUserGuide.BackgroundImage = HyperQAnalysis.Properties.Resources.User_Guide_en_SubMenu_Default;
			this.buttonUserGuide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonUserGuide.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonUserGuide.Down = false;
			this.buttonUserGuide.FlatAppearance.BorderSize = 0;
			this.buttonUserGuide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonUserGuide.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonUserGuide.FontColorInactive = System.Drawing.Color.Black;
			this.buttonUserGuide.FontColorMouseOver = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUserGuide.FontColorNormal = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUserGuide.FontColorPressed = System.Drawing.Color.FromArgb(17, 174, 255);
			this.buttonUserGuide.ForeColor = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUserGuide.IconInactive = null;
			this.buttonUserGuide.IconMouseOver = null;
			this.buttonUserGuide.IconNormal = null;
			this.buttonUserGuide.IconPressed = null;
			this.buttonUserGuide.Image = null;
			this.buttonUserGuide.ImageInactive = null;
			this.buttonUserGuide.ImageMouseOver = null;
			this.buttonUserGuide.ImageNormal = HyperQAnalysis.Properties.Resources.User_Guide_en_SubMenu_Default;
			this.buttonUserGuide.ImagePressed = null;
			this.buttonUserGuide.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonUserGuide.Location = new System.Drawing.Point(0, 0);
			this.buttonUserGuide.Margin = new System.Windows.Forms.Padding(0);
			this.buttonUserGuide.Name = "buttonUserGuide";
			this.buttonUserGuide.OffsetPressedContent = true;
			this.buttonUserGuide.PressedDisable = 0;
			this.buttonUserGuide.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonUserGuide.Size = new System.Drawing.Size(146, 37);
			this.buttonUserGuide.StretchImage = false;
			this.buttonUserGuide.TabIndex = 4;
			this.buttonUserGuide.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.buttonUserGuide.UseVisualStyleBackColor = true;
			this.buttonUserGuide.Visible = false;
			this.buttonUserGuide.Click += new System.EventHandler(buttonUserGuide_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.ClientSize = new System.Drawing.Size(146, 148);
			base.Name = "MenuHelp";
			this.Text = "MenuHelp";
			base.panelBackground.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
