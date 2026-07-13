using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using HyperQAnalysisRest.UI.Dialogs;
using License;
using log4net;

namespace HyperQAnalysisRest.UI.Controls
{
	public class MenuHelp : MenuForm, IResourceLoadable
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MenuHelp));
		private readonly HyperQWin _hyperQWin;
		private IContainer components;
		private BSPImageButton buttonAbout;
		private BSPImageButton buttonUserGuide;
		private BSPImageButton buttonUpdateLicense;

		public MenuHelp(HyperQWin hyperQWin)
		{
			InitializeComponent();
			LoadResources();
			_hyperQWin = hyperQWin;
			SetUpdateLicenseButton(!RegistryHelper.HasUnlimitedTests(ProductType.Rest, HyperQWin.Version));
		}

		private void SetUpdateLicenseButton(bool visible)
		{
			buttonUpdateLicense.Visible = visible;
			base.Height = (visible ? (buttonAbout.Height * 2) : buttonAbout.Height);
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
			(HyperQWin.IsHyperBio ? ((Form)new HyperBioAbout()) : ((Form)new About())).ShowDialog(_hyperQWin);
			Close();
		}

		private void buttonUpdateLicense_Click(object sender, EventArgs e)
		{
			_hyperQWin.GetNewLicense(Texts.LicenseUpdate);
		}

		public void LoadResources()
		{
			buttonAbout.ImageNormal = ResourcesUtils.GetImageByName(ButtonImages.AboutSubMenuItem(ButtonImages.State.Default));
			buttonUserGuide.ImageNormal = ResourcesUtils.GetImageByName(ButtonImages.UserGuideSubMenuItem(ButtonImages.State.Default));
			buttonUpdateLicense.ImageNormal = ResourcesUtils.GetImageByName(ButtonImages.UpdateLicenseSubMenuItem(ButtonImages.State.Default));
			buttonAbout.ImageMouseOver = ResourcesUtils.GetImageByName(ButtonImages.AboutSubMenuItem(ButtonImages.State.Hover));
			buttonUserGuide.ImageMouseOver = ResourcesUtils.GetImageByName(ButtonImages.UserGuideSubMenuItem(ButtonImages.State.Hover));
			buttonUpdateLicense.ImageMouseOver = ResourcesUtils.GetImageByName(ButtonImages.UpdateLicenseSubMenuItem(ButtonImages.State.Hover));
			buttonAbout.ImagePressed = ResourcesUtils.GetImageByName(ButtonImages.AboutSubMenuItem(ButtonImages.State.Default));
			buttonUserGuide.ImagePressed = ResourcesUtils.GetImageByName(ButtonImages.UserGuideSubMenuItem(ButtonImages.State.Default));
			buttonUpdateLicense.ImagePressed = ResourcesUtils.GetImageByName(ButtonImages.UpdateLicenseSubMenuItem(ButtonImages.State.Default));
		}

		private void buttonSwitchLanguage_Click(object sender, EventArgs e)
		{
			string language = ConfigurationManager.AppSettings["language"];
			language = ((!(language == "cn")) ? "cn" : "en");
			UpdateSetting("language", language);
		}

		private static void UpdateSetting(string key, string value)
		{
			Configuration configuration = ConfigurationManager.OpenExeConfiguration(Assembly.GetEntryAssembly().Location);
			configuration.AppSettings.Settings[key].Value = value;
			configuration.Save();
			ConfigurationManager.RefreshSection("appSettings");
			MessageBox.Show("Please restart the application for the applied changes to take effect.");
		}

		private void panelBackground_Paint(object sender, PaintEventArgs e)
		{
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
			this.buttonUpdateLicense = new GUIUtils.BSPImageButton();
			this.buttonAbout = new GUIUtils.BSPImageButton();
			this.buttonUserGuide = new GUIUtils.BSPImageButton();
			base.panelBackground.SuspendLayout();
			base.SuspendLayout();
			base.panelBackground.BackgroundImage = null;
			base.panelBackground.Controls.Add(this.buttonUpdateLicense);
			base.panelBackground.Controls.Add(this.buttonAbout);
			base.panelBackground.Controls.Add(this.buttonUserGuide);
			base.panelBackground.Size = new System.Drawing.Size(146, 74);
			this.buttonUpdateLicense.BackColor = System.Drawing.Color.Transparent;
			this.buttonUpdateLicense.BackgroundImage = HyperQAnalysisRest.Properties.Resources.Update_License_en_SubMenu_Default;
			this.buttonUpdateLicense.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonUpdateLicense.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonUpdateLicense.Down = false;
			this.buttonUpdateLicense.FlatAppearance.BorderSize = 0;
			this.buttonUpdateLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonUpdateLicense.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonUpdateLicense.FontColorInactive = System.Drawing.Color.Black;
			this.buttonUpdateLicense.FontColorMouseOver = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUpdateLicense.FontColorNormal = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUpdateLicense.FontColorPressed = System.Drawing.Color.FromArgb(17, 174, 255);
			this.buttonUpdateLicense.ForeColor = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonUpdateLicense.IconInactive = null;
			this.buttonUpdateLicense.IconMouseOver = null;
			this.buttonUpdateLicense.IconNormal = null;
			this.buttonUpdateLicense.IconPressed = null;
			this.buttonUpdateLicense.Image = null;
			this.buttonUpdateLicense.ImageInactive = null;
			this.buttonUpdateLicense.ImageMouseOver = null;
			this.buttonUpdateLicense.ImageNormal = HyperQAnalysisRest.Properties.Resources.Update_License_en_SubMenu_Default;
			this.buttonUpdateLicense.ImagePressed = null;
			this.buttonUpdateLicense.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.buttonUpdateLicense.Location = new System.Drawing.Point(0, 37);
			this.buttonUpdateLicense.Margin = new System.Windows.Forms.Padding(0);
			this.buttonUpdateLicense.Name = "buttonUpdateLicense";
			this.buttonUpdateLicense.OffsetPressedContent = true;
			this.buttonUpdateLicense.PressedDisable = 0;
			this.buttonUpdateLicense.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonUpdateLicense.Size = new System.Drawing.Size(146, 37);
			this.buttonUpdateLicense.StretchImage = false;
			this.buttonUpdateLicense.TabIndex = 6;
			this.buttonUpdateLicense.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.buttonUpdateLicense.UseVisualStyleBackColor = true;
			this.buttonUpdateLicense.Click += new System.EventHandler(buttonUpdateLicense_Click);
			this.buttonAbout.BackColor = System.Drawing.Color.Transparent;
			this.buttonAbout.BackgroundImage = HyperQAnalysisRest.Properties.Resources.About_en_SubMenu_Default;
			this.buttonAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.buttonAbout.Cursor = System.Windows.Forms.Cursors.Hand;
			this.buttonAbout.Down = false;
			this.buttonAbout.FlatAppearance.BorderSize = 0;
			this.buttonAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonAbout.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.buttonAbout.FontColorInactive = System.Drawing.Color.Black;
			this.buttonAbout.FontColorMouseOver = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonAbout.FontColorNormal = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonAbout.FontColorPressed = System.Drawing.Color.FromArgb(17, 174, 255);
			this.buttonAbout.ForeColor = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonAbout.IconInactive = null;
			this.buttonAbout.IconMouseOver = null;
			this.buttonAbout.IconNormal = null;
			this.buttonAbout.IconPressed = null;
			this.buttonAbout.Image = null;
			this.buttonAbout.ImageInactive = null;
			this.buttonAbout.ImageMouseOver = null;
			this.buttonAbout.ImageNormal = HyperQAnalysisRest.Properties.Resources.About_en_SubMenu_Default;
			this.buttonAbout.ImagePressed = null;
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
			this.buttonAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.buttonAbout.UseVisualStyleBackColor = true;
			this.buttonAbout.Click += new System.EventHandler(buttonAbout_Click);
			this.buttonUserGuide.BackColor = System.Drawing.Color.Transparent;
			this.buttonUserGuide.BackgroundImage = HyperQAnalysisRest.Properties.Resources.User_Guide_en_SubMenu_Default;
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
			this.buttonUserGuide.ImageNormal = HyperQAnalysisRest.Properties.Resources.User_Guide_en_SubMenu_Default;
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
			base.ClientSize = new System.Drawing.Size(146, 74);
			base.Name = "MenuHelp";
			this.Text = "MenuHelp";
			base.panelBackground.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
