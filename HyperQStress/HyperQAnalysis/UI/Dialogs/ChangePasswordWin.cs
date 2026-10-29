using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using HyperQAnalysis.Utils;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class ChangePasswordWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(PwdWin));
		private BSPMessageBox.MessageBoxIcon _icon;
		private IContainer components;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private Label label12;
		private ToolTip toolTip1;
		private BSPLabel oldPasswordLabel;
		private TextBox oldPassword;
		private Label restrictions;
		private BSPLabel newPasswordLabel;
		private TextBox newPassword;
		private BSPLabel reenterPasswordLabel;
		private TextBox reenterPassword;
		public string NewPassword => newPassword.Text;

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

		public ChangePasswordWin()
		{
			InitializeComponent();
			oldPassword.MaxLength = 20;
			oldPassword.Focus();
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.Field(oldPasswordLabel, oldPassword);
			layout.Field(newPasswordLabel, newPassword);
			layout.Field(reenterPasswordLabel, reenterPassword);
			layout.Hint(restrictions);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish();
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.ChangePassword;
			newPasswordLabel.Text = Texts.NewPassword;
			oldPasswordLabel.Text = Texts.OldPassword;
			reenterPasswordLabel.Text = Texts.ReenterPassword;
			OKbutton.Text = Texts.OK;
			buttonCancel.Text = Texts.Cancel;
			restrictions.Text = string.Format(Texts.PasswordRestrictions, 8, oldPassword.MaxLength);
		}

		private void LoginWin_Load(object sender, EventArgs e)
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

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			if (!BSPAppSettings.MatchLogin(oldPassword.Text))
			{
				BSPMessageBox.Show(Texts.WrongPassword, Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else if (newPassword.Text != reenterPassword.Text)
			{
				BSPMessageBox.Show(Texts.PasswordsDoNotMatch, Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else if (newPassword.Text == "" || reenterPassword.Text == "")
			{
				BSPMessageBox.Show(Texts.PleaseEnterNewPassword, Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else if (newPassword.Text.Length > 20)
			{
				BSPMessageBox.Show(string.Format(Texts.NewPasswordLong, 20), Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else if (newPassword.Text.Length < 8)
			{
				BSPMessageBox.Show(string.Format(Texts.NewPasswordShort, 8), Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else if (!TextUtils.ValidatePasswordRestrictions(newPassword.Text))
			{
				BSPMessageBox.Show(Texts.OnlyLettersNumbersAndSpecialChars, Texts.ChangePassword, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
			else
			{
				base.DialogResult = DialogResult.OK;
				Close();
			}
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		private void textBox_Enter(object sender, EventArgs e)
		{
			(sender as TextBox).SelectAll();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.ChangePasswordWin));
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.label12 = new System.Windows.Forms.Label();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.oldPasswordLabel = new GUIUtils.BSPLabel();
			this.newPasswordLabel = new GUIUtils.BSPLabel();
			this.reenterPasswordLabel = new GUIUtils.BSPLabel();
			this.oldPassword = new System.Windows.Forms.TextBox();
			this.restrictions = new System.Windows.Forms.Label();
			this.newPassword = new System.Windows.Forms.TextBox();
			this.reenterPassword = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			this.panelBackButtons.SuspendLayout();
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
			this.OKbutton.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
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
			this.OKbutton.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.OKbutton.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.OKbutton.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.OKbutton.Name = "OKbutton";
			this.OKbutton.OffsetPressedContent = true;
			this.OKbutton.PressedDisable = 0;
			this.OKbutton.Shape = GUIUtils.BtnShape.Rectangle;
			this.OKbutton.StretchImage = false;
			this.OKbutton.UseVisualStyleBackColor = false;
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			resources.ApplyResources(this.buttonCancel, "buttonCancel");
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
			this.buttonCancel.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.OffsetPressedContent = true;
			this.buttonCancel.PressedDisable = 0;
			this.buttonCancel.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonCancel.StretchImage = false;
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			this.label12.BackColor = System.Drawing.Color.Transparent;
			resources.ApplyResources(this.label12, "label12");
			this.label12.ForeColor = System.Drawing.Color.FromArgb(62, 101, 129);
			this.label12.Name = "label12";
			this.oldPasswordLabel.AntiAlias = true;
			this.oldPasswordLabel.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			resources.ApplyResources(this.oldPasswordLabel, "oldPasswordLabel");
			this.oldPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.oldPasswordLabel.ImagePosition = (System.Drawing.PointF)resources.GetObject("oldPasswordLabel.ImagePosition");
			this.oldPasswordLabel.Name = "oldPasswordLabel";
			this.toolTip1.SetToolTip(this.oldPasswordLabel, resources.GetString("oldPasswordLabel.ToolTip"));
			this.newPasswordLabel.AntiAlias = true;
			this.newPasswordLabel.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			resources.ApplyResources(this.newPasswordLabel, "newPasswordLabel");
			this.newPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.newPasswordLabel.ImagePosition = (System.Drawing.PointF)resources.GetObject("newPasswordLabel.ImagePosition");
			this.newPasswordLabel.Name = "newPasswordLabel";
			this.toolTip1.SetToolTip(this.newPasswordLabel, resources.GetString("newPasswordLabel.ToolTip"));
			this.reenterPasswordLabel.AntiAlias = true;
			this.reenterPasswordLabel.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			resources.ApplyResources(this.reenterPasswordLabel, "reenterPasswordLabel");
			this.reenterPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.reenterPasswordLabel.ImagePosition = (System.Drawing.PointF)resources.GetObject("reenterPasswordLabel.ImagePosition");
			this.reenterPasswordLabel.Name = "reenterPasswordLabel";
			this.toolTip1.SetToolTip(this.reenterPasswordLabel, resources.GetString("reenterPasswordLabel.ToolTip"));
			resources.ApplyResources(this.oldPassword, "oldPassword");
			this.oldPassword.Name = "oldPassword";
			this.oldPassword.TextChanged += new System.EventHandler(textBox1_TextChanged);
			this.oldPassword.Enter += new System.EventHandler(textBox_Enter);
			resources.ApplyResources(this.restrictions, "restrictions");
			this.restrictions.BackColor = System.Drawing.Color.FromArgb(227, 230, 231);
			this.restrictions.ForeColor = System.Drawing.Color.Gray;
			this.restrictions.Name = "restrictions";
			resources.ApplyResources(this.newPassword, "newPassword");
			this.newPassword.Name = "newPassword";
			this.newPassword.TextChanged += new System.EventHandler(textBox1_TextChanged);
			this.newPassword.Enter += new System.EventHandler(textBox_Enter);
			resources.ApplyResources(this.reenterPassword, "reenterPassword");
			this.reenterPassword.Name = "reenterPassword";
			this.reenterPassword.TextChanged += new System.EventHandler(textBox1_TextChanged);
			this.reenterPassword.Enter += new System.EventHandler(textBox_Enter);
			base.AcceptButton = this.OKbutton;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.restrictions);
			base.Controls.Add(this.reenterPassword);
			base.Controls.Add(this.reenterPasswordLabel);
			base.Controls.Add(this.newPassword);
			base.Controls.Add(this.newPasswordLabel);
			base.Controls.Add(this.oldPassword);
			base.Controls.Add(this.oldPasswordLabel);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.label12);
			base.Name = "ChangePasswordWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(LoginWin_Load);
			base.Controls.SetChildIndex(this.label12, 0);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.oldPasswordLabel, 0);
			base.Controls.SetChildIndex(this.oldPassword, 0);
			base.Controls.SetChildIndex(this.newPasswordLabel, 0);
			base.Controls.SetChildIndex(this.newPassword, 0);
			base.Controls.SetChildIndex(this.reenterPasswordLabel, 0);
			base.Controls.SetChildIndex(this.reenterPassword, 0);
			base.Controls.SetChildIndex(this.restrictions, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			this.panelBackButtons.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
