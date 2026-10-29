using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class LoginWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(PwdWin));
		private string _PwdID;
		private BSPMessageBox.MessageBoxIcon _icon;
		private IContainer components;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private Label label12;
		private ToolTip toolTip1;
		private BSPLabel bspLabel4;
		private TextBox password;
		private Label placeholder;
		private BSPLabel bspLabel1;
		private TextBox username;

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

		public LoginWin()
		{
			InitializeComponent();
			password.MaxLength = 20;
			password.Focus();
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.Field(bspLabel1, username);
			layout.Field(bspLabel4, password);
			layout.Hint(placeholder);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish();
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.Login;
			bspLabel1.Text = Texts.AccountNumber;
			bspLabel4.Text = Texts.EnterPassword;
			OKbutton.Text = Texts.OK;
			buttonCancel.Text = Texts.Cancel;
			placeholder.Text = string.Format(Texts.UpToXCharacters, password.MaxLength);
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
			if (BSPAppSettings.MatchLogin(username.Text, password.Text))
			{
				base.DialogResult = DialogResult.OK;
				Close();
			}
			else
			{
				BSPMessageBox.Show(Texts.LoginFailed, Texts.Login, BSPMessageBox.MessageBoxIcon.Error, new string[1] { Texts.OK });
			}
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.LoginWin));
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.label12 = new System.Windows.Forms.Label();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.bspLabel4 = new GUIUtils.BSPLabel();
			this.bspLabel1 = new GUIUtils.BSPLabel();
			this.password = new System.Windows.Forms.TextBox();
			this.placeholder = new System.Windows.Forms.Label();
			this.username = new System.Windows.Forms.TextBox();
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
			this.bspLabel4.AntiAlias = true;
			this.bspLabel4.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			resources.ApplyResources(this.bspLabel4, "bspLabel4");
			this.bspLabel4.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel4.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel4.ImagePosition");
			this.bspLabel4.Name = "bspLabel4";
			this.toolTip1.SetToolTip(this.bspLabel4, resources.GetString("bspLabel4.ToolTip"));
			this.bspLabel1.AntiAlias = true;
			this.bspLabel1.BackColor = System.Drawing.Color.FromArgb(229, 232, 234);
			resources.ApplyResources(this.bspLabel1, "bspLabel1");
			this.bspLabel1.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel1.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel1.ImagePosition");
			this.bspLabel1.Name = "bspLabel1";
			this.toolTip1.SetToolTip(this.bspLabel1, resources.GetString("bspLabel1.ToolTip"));
			resources.ApplyResources(this.password, "password");
			this.password.Name = "password";
			this.password.TextChanged += new System.EventHandler(textBox1_TextChanged);
			resources.ApplyResources(this.placeholder, "placeholder");
			this.placeholder.BackColor = System.Drawing.Color.FromArgb(227, 230, 231);
			this.placeholder.ForeColor = System.Drawing.Color.Gray;
			this.placeholder.Name = "placeholder";
			resources.ApplyResources(this.username, "username");
			this.username.Name = "username";
			base.AcceptButton = this.OKbutton;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.username);
			base.Controls.Add(this.bspLabel1);
			base.Controls.Add(this.placeholder);
			base.Controls.Add(this.password);
			base.Controls.Add(this.bspLabel4);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.label12);
			base.Name = "LoginWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(LoginWin_Load);
			base.Controls.SetChildIndex(this.label12, 0);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.bspLabel4, 0);
			base.Controls.SetChildIndex(this.password, 0);
			base.Controls.SetChildIndex(this.placeholder, 0);
			base.Controls.SetChildIndex(this.bspLabel1, 0);
			base.Controls.SetChildIndex(this.username, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			this.panelBackButtons.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
