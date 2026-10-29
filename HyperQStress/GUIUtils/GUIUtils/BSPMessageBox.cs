using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPMessageBox : BSPBaseForm
	{
		public enum MessageBoxButtons
		{
			None,
			OKCancel,
			OK,
			YesNo,
			YesNoCancel
		}

		public enum MessageBoxIcon
		{
			None,
			Info,
			Warning,
			Error
		}

		private static BSPMessageBox _newMessageBox;
		private static FormStartPosition _msgBoxPosition;
		private DialogResult _dialogRes;
		private MessageBoxButtons _selectedButtons;
		private Point _draggingStartPoint = new Point(0, 0);
		private IContainer components;
		private PictureBox pictureMsgType;
		private Panel panelButtons;
		private Label lblMessage;
		private BSPImageButton buttonYes;
		private BSPImageButton buttonCancel;
		private BSPImageButton buttonNo;

		public BSPMessageBox()
		{
			InitializeComponent();
			LayoutDialog();
		}

		// A Windows message box: the icon left of the text, the buttons on the right of the bar.
		private void LayoutDialog()
		{
			base.TransparencyKey = Color.Empty;
			DialogLayout layout = new DialogLayout(this);
			pictureMsgType.SizeMode = PictureBoxSizeMode.Zoom;
			pictureMsgType.Size = new Size(32, 32);
			lblMessage.MaximumSize = new Size(480, 0);
			layout.Line(pictureMsgType, lblMessage).Margin = new Padding(0, 4, 0, 4);
			pictureMsgType.Margin = new Padding(0, 0, 12, 0);
			layout.Buttons(buttonYes, buttonNo, buttonCancel);
			layout.Finish();
		}

		public static void SetPosition(FormStartPosition location)
		{
			_msgBoxPosition = location;
		}

		public static DialogResult Show(string txtMessage)
		{
			return Show(txtMessage, "");
		}

		public static DialogResult Show(string txtMessage, string txtTitle)
		{
			return Show(txtMessage, txtTitle, MessageBoxButtons.None, MessageBoxIcon.None);
		}

		public static DialogResult Show(string txtMessage, string txtTitle, MessageBoxButtons buttons)
		{
			return Show(txtMessage, txtTitle, buttons, MessageBoxIcon.None);
		}

		public static DialogResult Show(string txtMessage, string txtTitle, MessageBoxIcon icon, string[] buttonTitles)
		{
			_newMessageBox = new BSPMessageBox();
			_newMessageBox.StartPosition = _msgBoxPosition;
			if (txtTitle == null)
			{
				txtTitle = string.Empty;
			}
			if (txtMessage == null)
			{
				txtMessage = string.Empty;
			}
			if (txtTitle.Length > 80)
			{
				txtTitle = txtTitle.Substring(0, 50) + "...";
			}
			_newMessageBox.labelTitle.Text = txtTitle;
			_newMessageBox.CheckResize(txtMessage);
			_newMessageBox.lblMessage.Text = txtMessage;
			switch (icon)
			{
			case MessageBoxIcon.Info:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Information.ToBitmap();
				break;
			case MessageBoxIcon.Warning:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Warning.ToBitmap();
				break;
			case MessageBoxIcon.Error:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Error.ToBitmap();
				break;
			}
			if (buttonTitles != null && buttonTitles.Length != 0)
			{
				_newMessageBox._selectedButtons = MessageBoxButtons.OKCancel;
				if (buttonTitles != null && buttonTitles.Length == 1)
				{
					_newMessageBox.buttonYes.Left = 108;
					_newMessageBox.buttonYes.Text = buttonTitles[0];
					_newMessageBox.buttonCancel.Visible = false;
					_newMessageBox.buttonNo.Visible = false;
				}
				else if (buttonTitles != null && buttonTitles.Length >= 2)
				{
					_newMessageBox.buttonYes.Left = 66;
					_newMessageBox.buttonYes.Text = buttonTitles[0];
					_newMessageBox.buttonCancel.Left = 157;
					_newMessageBox.buttonCancel.Text = buttonTitles[1];
					_newMessageBox.buttonNo.Visible = false;
				}
				_newMessageBox.buttonYes.Focus();
			}
			_newMessageBox.buttonYes.Select();
			_newMessageBox.buttonYes.SetState(CompState.MouseOver);
			_newMessageBox.Focus();
			_newMessageBox.BringToFront();
			_newMessageBox.TopMost = true;
			_newMessageBox.buttonClose.Left = _newMessageBox.Width - 30;
			_newMessageBox.ShowDialog();
			return _newMessageBox._dialogRes;
		}

		public static DialogResult Show(string txtMessage, string txtTitle, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			_newMessageBox = new BSPMessageBox();
			_newMessageBox.StartPosition = _msgBoxPosition;
			if (txtTitle == null)
			{
				txtTitle = string.Empty;
			}
			if (txtMessage == null)
			{
				txtMessage = string.Empty;
			}
			if (txtTitle.Length > 80)
			{
				txtTitle = txtTitle.Substring(0, 50) + "...";
			}
			_newMessageBox.labelTitle.Text = txtTitle;
			_newMessageBox.CheckResize(txtMessage);
			_newMessageBox.lblMessage.Text = txtMessage;
			switch (icon)
			{
			case MessageBoxIcon.Info:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Information.ToBitmap();
				break;
			case MessageBoxIcon.Warning:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Warning.ToBitmap();
				break;
			case MessageBoxIcon.Error:
				_newMessageBox.pictureMsgType.Image = SystemIcons.Error.ToBitmap();
				break;
			}
			if (buttons != 0)
			{
				_newMessageBox._selectedButtons = buttons;
				switch (buttons)
				{
				case MessageBoxButtons.OK:
					_newMessageBox.buttonYes.Left = 108;
					_newMessageBox.buttonYes.Text = Resource.LabelOK;
					_newMessageBox.buttonCancel.Visible = false;
					_newMessageBox.buttonNo.Visible = false;
					break;
				case MessageBoxButtons.OKCancel:
					_newMessageBox.buttonYes.Left = 66;
					_newMessageBox.buttonYes.Text = Resource.LabelOK;
					_newMessageBox.buttonCancel.Left = 157;
					_newMessageBox.buttonNo.Visible = false;
					break;
				case MessageBoxButtons.YesNo:
					_newMessageBox.buttonYes.Left = 66;
					_newMessageBox.buttonNo.Left = 157;
					_newMessageBox.buttonCancel.Visible = false;
					break;
				default:
					_ = 4;
					break;
				}
				_newMessageBox.buttonYes.Focus();
			}
			_newMessageBox.buttonYes.Select();
			_newMessageBox.buttonYes.SetState(CompState.MouseOver);
			_newMessageBox.Focus();
			_newMessageBox.BringToFront();
			_newMessageBox.TopMost = true;
			_newMessageBox.buttonClose.Left = _newMessageBox.Width - 30;
			_newMessageBox.ShowDialog();
			return _newMessageBox._dialogRes;
		}

		private bool CheckResize(string txtMessage)
		{
			bool resized = false;
			Size size = _newMessageBox.MeasureString(txtMessage, 900, _newMessageBox.lblMessage.Font);
			int extraWidth = size.Width - (base.Width - 240);
			if (extraWidth > 0)
			{
				resized = true;
				base.Width += extraWidth;
				panelButtons.Left += extraWidth / 2;
				buttonClose.Left += (int)(0.98 * (double)extraWidth);
				labelTitle.Left += (int)(0.02 * (double)extraWidth);
			}
			Size minLineSize = _newMessageBox.MeasureString("A", 10, _newMessageBox.lblMessage.Font);
			int extraHeight = size.Height - minLineSize.Height;
			if (extraHeight > 0)
			{
				resized = true;
				base.Height += extraHeight;
				buttonClose.Top += (int)(0.05 * (double)extraHeight);
				labelTitle.Top += (int)(0.05 * (double)extraHeight);
				panelButtons.Top += (int)(0.9 * (double)extraHeight);
			}
			return resized;
		}

		private Size MeasureString(string str, int maxWidth, Font font)
		{
			Graphics graphics = CreateGraphics();
			SizeF textSize = graphics.MeasureString(str, font, maxWidth);
			graphics.Dispose();
			return new Size((int)Math.Ceiling(textSize.Width), (int)Math.Ceiling(textSize.Height));
		}

		protected override void BSPBaseForm_MouseDown(object sender, MouseEventArgs e)
		{
			_isDragging = true;
			_draggingStartPoint.X = e.X;
			_draggingStartPoint.Y = e.Y;
		}

		protected override void BSPBaseForm_MouseUp(object sender, MouseEventArgs e)
		{
			_isDragging = false;
		}

		protected override void BSPBaseForm_MouseMove(object sender, MouseEventArgs e)
		{
			if (_isDragging)
			{
				base.Left += e.X - _draggingStartPoint.X;
				base.Top += e.Y - _draggingStartPoint.Y;
			}
		}

		private void BSPMessageBox_Paint(object sender, PaintEventArgs e)
		{
		}

		private void buttonYes_Click(object sender, EventArgs e)
		{
			if (_selectedButtons == MessageBoxButtons.OK || _selectedButtons == MessageBoxButtons.OKCancel)
			{
				_dialogRes = DialogResult.OK;
			}
			else
			{
				_dialogRes = DialogResult.Yes;
			}
			_newMessageBox.Close();
		}

		private void buttonNo_Click(object sender, EventArgs e)
		{
			_dialogRes = DialogResult.No;
			_newMessageBox.Close();
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			_dialogRes = DialogResult.Cancel;
			_newMessageBox.Close();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.BSPMessageBox));
			this.pictureMsgType = new System.Windows.Forms.PictureBox();
			this.panelButtons = new System.Windows.Forms.Panel();
			this.buttonYes = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.buttonNo = new GUIUtils.BSPImageButton();
			this.lblMessage = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureMsgType).BeginInit();
			this.panelButtons.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(base.labelTitle, "labelTitle");
			componentResourceManager.ApplyResources(base.pictureBackground, "pictureBackground");
			base.pictureBackground.Controls.Add(this.lblMessage);
			base.pictureBackground.Controls.Add(this.pictureMsgType);
			base.pictureBackground.Controls.SetChildIndex(this.pictureMsgType, 0);
			base.pictureBackground.Controls.SetChildIndex(this.lblMessage, 0);
			base.pictureBackground.Controls.SetChildIndex(base.labelTitle, 0);
			base.pictureBackground.Controls.SetChildIndex(base.buttonClose, 0);
			base.buttonClose.FlatAppearance.BorderSize = 0;
			componentResourceManager.ApplyResources(base.buttonClose, "buttonClose");
			this.pictureMsgType.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.pictureMsgType, "pictureMsgType");
			this.pictureMsgType.Name = "pictureMsgType";
			this.pictureMsgType.TabStop = false;
			this.panelButtons.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.panelButtons, "panelButtons");
			this.panelButtons.Controls.Add(this.buttonYes);
			this.panelButtons.Controls.Add(this.buttonCancel);
			this.panelButtons.Controls.Add(this.buttonNo);
			this.panelButtons.Name = "panelButtons";
			componentResourceManager.ApplyResources(this.buttonYes, "buttonYes");
			this.buttonYes.BackColor = System.Drawing.Color.Transparent;
			this.buttonYes.BackgroundImage = GUIUtils.Resource._902_btn_opencancel;
			this.buttonYes.Down = false;
			this.buttonYes.FlatAppearance.BorderSize = 0;
			this.buttonYes.FontColorInactive = System.Drawing.Color.Black;
			this.buttonYes.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonYes.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonYes.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonYes.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonYes.IconInactive = null;
			this.buttonYes.IconMouseOver = null;
			this.buttonYes.IconNormal = null;
			this.buttonYes.IconPressed = null;
			this.buttonYes.Image = null;
			this.buttonYes.ImageInactive = null;
			this.buttonYes.ImageMouseOver = GUIUtils.Resource._902_btn_opencancel_MO;
			this.buttonYes.ImageNormal = GUIUtils.Resource._902_btn_opencancel;
			this.buttonYes.ImagePressed = GUIUtils.Resource._902_btn_opencancel_P;
			this.buttonYes.Name = "buttonYes";
			this.buttonYes.OffsetPressedContent = true;
			this.buttonYes.PressedDisable = 0;
			this.buttonYes.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonYes.StretchImage = false;
			this.buttonYes.UseVisualStyleBackColor = false;
			this.buttonYes.Click += new System.EventHandler(buttonYes_Click);
			componentResourceManager.ApplyResources(this.buttonCancel, "buttonCancel");
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = GUIUtils.Resource._902_btn_opencancel;
			this.buttonCancel.Down = false;
			this.buttonCancel.FlatAppearance.BorderSize = 0;
			this.buttonCancel.FontColorInactive = System.Drawing.Color.Black;
			this.buttonCancel.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonCancel.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.IconInactive = null;
			this.buttonCancel.IconMouseOver = null;
			this.buttonCancel.IconNormal = null;
			this.buttonCancel.IconPressed = null;
			this.buttonCancel.Image = null;
			this.buttonCancel.ImageInactive = null;
			this.buttonCancel.ImageMouseOver = GUIUtils.Resource._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = GUIUtils.Resource._902_btn_opencancel;
			this.buttonCancel.ImagePressed = GUIUtils.Resource._902_btn_opencancel_P;
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.OffsetPressedContent = true;
			this.buttonCancel.PressedDisable = 0;
			this.buttonCancel.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonCancel.StretchImage = false;
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			componentResourceManager.ApplyResources(this.buttonNo, "buttonNo");
			this.buttonNo.BackColor = System.Drawing.Color.Transparent;
			this.buttonNo.BackgroundImage = GUIUtils.Resource._902_btn_opencancel;
			this.buttonNo.Down = false;
			this.buttonNo.FlatAppearance.BorderSize = 0;
			this.buttonNo.FontColorInactive = System.Drawing.Color.Black;
			this.buttonNo.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonNo.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonNo.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonNo.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonNo.IconInactive = null;
			this.buttonNo.IconMouseOver = null;
			this.buttonNo.IconNormal = null;
			this.buttonNo.IconPressed = null;
			this.buttonNo.Image = null;
			this.buttonNo.ImageInactive = null;
			this.buttonNo.ImageMouseOver = GUIUtils.Resource._902_btn_opencancel_MO;
			this.buttonNo.ImageNormal = GUIUtils.Resource._902_btn_opencancel;
			this.buttonNo.ImagePressed = GUIUtils.Resource._902_btn_opencancel_P;
			this.buttonNo.Name = "buttonNo";
			this.buttonNo.OffsetPressedContent = true;
			this.buttonNo.PressedDisable = 0;
			this.buttonNo.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonNo.StretchImage = false;
			this.buttonNo.UseVisualStyleBackColor = false;
			this.buttonNo.Click += new System.EventHandler(buttonNo_Click);
			componentResourceManager.ApplyResources(this.lblMessage, "lblMessage");
			this.lblMessage.BackColor = System.Drawing.Color.Transparent;
			this.lblMessage.Name = "lblMessage";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
			base.Controls.Add(this.panelButtons);
			base.Name = "BSPMessageBox";
			base.ShowInTaskbar = false;
			base.TransparencyKey = System.Drawing.Color.FromArgb(242, 247, 252);
			base.Paint += new System.Windows.Forms.PaintEventHandler(BSPMessageBox_Paint);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelButtons, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureMsgType).EndInit();
			this.panelButtons.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
