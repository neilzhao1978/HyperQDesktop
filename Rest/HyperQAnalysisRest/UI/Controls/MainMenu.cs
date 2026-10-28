using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using HyperQAnalysisRest;

namespace HyperQAnalysis.UI.Controls
{
	public class MainMenu : UserControl
	{
		private Hashtable printButtonImages;
		private Hashtable openButtonImages;
		private Hashtable historyButtonImages;
		private Hashtable settingsButtonImages;
		private Hashtable helpButtonImages;
		private Hashtable exitButtonImages;
		private IContainer components;
		private PictureBox exitButton;
		private PictureBox helpButton;
		private PictureBox settingsButton;
		private PictureBox openTestButton;
		private PictureBox historyButton;
		private PictureBox printButton;
		public event EventHandler ExitClicked;
		public event EventHandler SettingsClicked;
		public event EventHandler HelpClicked;
		public event EventHandler HistoryClicked;
		public event EventHandler PrintClicked;
		public event EventHandler OpenClicked;

		public MainMenu()
		{
			InitializeComponent();
			LoadResources();
		}

		public void LoadResources()
		{
			printButtonImages = new Hashtable();
			openButtonImages = new Hashtable();
			historyButtonImages = new Hashtable();
			settingsButtonImages = new Hashtable();
			helpButtonImages = new Hashtable();
			exitButtonImages = new Hashtable();
			printButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.PrintMenuItem(ButtonImages.State.Hover));
			printButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.PrintMenuItem(ButtonImages.State.Clicked));
			printButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.PrintMenuItem(ButtonImages.State.Default));
			openButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.OpenTestMenuItem(ButtonImages.State.Hover));
			openButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.OpenTestMenuItem(ButtonImages.State.Clicked));
			openButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.OpenTestMenuItem(ButtonImages.State.Default));
			historyButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.HistoryMenuItem(ButtonImages.State.Hover));
			historyButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.HistoryMenuItem(ButtonImages.State.Clicked));
			historyButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.HistoryMenuItem(ButtonImages.State.Default));
			settingsButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.SettingsMenuItem(ButtonImages.State.Hover));
			settingsButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.SettingsMenuItem(ButtonImages.State.Clicked));
			settingsButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.SettingsMenuItem(ButtonImages.State.Default));
			helpButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.HelpMenuItem(ButtonImages.State.Hover));
			helpButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.HelpMenuItem(ButtonImages.State.Clicked));
			helpButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.HelpMenuItem(ButtonImages.State.Default));
			exitButtonImages[ButtonImages.State.Hover] = ResourcesUtils.GetImageByName(ButtonImages.ExitMenuItem(ButtonImages.State.Hover));
			exitButtonImages[ButtonImages.State.Clicked] = ResourcesUtils.GetImageByName(ButtonImages.ExitMenuItem(ButtonImages.State.Clicked));
			exitButtonImages[ButtonImages.State.Default] = ResourcesUtils.GetImageByName(ButtonImages.ExitMenuItem(ButtonImages.State.Default));
			printButton.Image = (Bitmap)printButtonImages[ButtonImages.State.Default];
			openTestButton.Image = (Bitmap)openButtonImages[ButtonImages.State.Default];
			historyButton.Image = (Bitmap)historyButtonImages[ButtonImages.State.Default];
			settingsButton.Image = (Bitmap)settingsButtonImages[ButtonImages.State.Default];
			helpButton.Image = (Bitmap)helpButtonImages[ButtonImages.State.Default];
			exitButton.Image = (Bitmap)exitButtonImages[ButtonImages.State.Default];
		}

		private void printButton_MouseEnter(object sender, EventArgs e)
		{
			printButton.Image = (Bitmap)printButtonImages[ButtonImages.State.Hover];
		}

		private void printButton_MouseLeave(object sender, EventArgs e)
		{
			printButton.Image = (Bitmap)printButtonImages[ButtonImages.State.Default];
		}

		private void openTestButton_MouseEnter(object sender, EventArgs e)
		{
			openTestButton.Image = (Bitmap)openButtonImages[ButtonImages.State.Hover];
		}

		private void openTestButton_MouseLeave(object sender, EventArgs e)
		{
			openTestButton.Image = (Bitmap)openButtonImages[ButtonImages.State.Default];
		}

		private void historyButton_MouseEnter(object sender, EventArgs e)
		{
			if (isEnabled((Control)sender))
			{
				historyButton.Image = (Bitmap)historyButtonImages[ButtonImages.State.Hover];
			}
		}

		private void historyButton_MouseLeave(object sender, EventArgs e)
		{
			if (isEnabled((Control)sender))
			{
				historyButton.Image = (Bitmap)historyButtonImages[ButtonImages.State.Default];
			}
		}

		private void settingsButton_MouseEnter(object sender, EventArgs e)
		{
			settingsButton.Image = (Bitmap)settingsButtonImages[ButtonImages.State.Hover];
		}

		private void settingsButton_MouseLeave(object sender, EventArgs e)
		{
			settingsButton.Image = (Bitmap)settingsButtonImages[ButtonImages.State.Default];
		}

		private void helpButton_MouseEnter(object sender, EventArgs e)
		{
			helpButton.Image = (Bitmap)helpButtonImages[ButtonImages.State.Hover];
		}

		private void helpButton_MouseLeave(object sender, EventArgs e)
		{
			helpButton.Image = (Bitmap)helpButtonImages[ButtonImages.State.Default];
		}

		private void exitButton_MouseEnter(object sender, EventArgs e)
		{
			exitButton.Image = (Bitmap)exitButtonImages[ButtonImages.State.Hover];
		}

		private void exitButton_MouseLeave(object sender, EventArgs e)
		{
			exitButton.Image = (Bitmap)exitButtonImages[ButtonImages.State.Default];
		}

		private bool isEnabled(Control control)
		{
			return control.Cursor == Cursors.Hand;
		}

		public void DisableHistory()
		{
			historyButton.Cursor = Cursors.Default;
		}

		public void EnableHistory()
		{
			historyButton.Cursor = Cursors.Hand;
		}

		private void helpButton_MouseDown(object sender, MouseEventArgs e)
		{
			helpButton.Image = (Bitmap)helpButtonImages[ButtonImages.State.Clicked];
		}

		private void exitButton_MouseDown(object sender, MouseEventArgs e)
		{
			exitButton.Image = (Bitmap)exitButtonImages[ButtonImages.State.Clicked];
		}

		private void settingsButton_MouseDown(object sender, MouseEventArgs e)
		{
			settingsButton.Image = (Bitmap)settingsButtonImages[ButtonImages.State.Clicked];
		}

		private void historyButton_MouseDown(object sender, MouseEventArgs e)
		{
			if (isEnabled((Control)sender))
			{
				historyButton.Image = (Bitmap)historyButtonImages[ButtonImages.State.Default];
			}
		}

		private void openTestButton_MouseDown(object sender, MouseEventArgs e)
		{
			openTestButton.Image = (Bitmap)openButtonImages[ButtonImages.State.Clicked];
		}

		private void printButton_MouseDown(object sender, MouseEventArgs e)
		{
			printButton.Image = (Bitmap)printButtonImages[ButtonImages.State.Clicked];
		}

		private void exitButton_Click(object sender, EventArgs e)
		{
			if (this.ExitClicked != null)
			{
				this.ExitClicked(sender, e);
			}
		}

		private void helpButton_Click(object sender, EventArgs e)
		{
			if (this.HelpClicked != null)
			{
				this.HelpClicked(sender, e);
			}
		}

		private void settingsButton_Click(object sender, EventArgs e)
		{
			if (this.SettingsClicked != null)
			{
				this.SettingsClicked(sender, e);
			}
		}

		private void historyButton_Click(object sender, EventArgs e)
		{
			if (this.HistoryClicked != null)
			{
				this.HistoryClicked(sender, e);
			}
		}

		private void openTestButton_Click(object sender, EventArgs e)
		{
			if (this.OpenClicked != null)
			{
				this.OpenClicked(sender, e);
			}
		}

		private void printButton_Click(object sender, EventArgs e)
		{
			if (this.PrintClicked != null)
			{
				this.PrintClicked(sender, e);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Controls.MainMenu));
			this.exitButton = new System.Windows.Forms.PictureBox();
			this.helpButton = new System.Windows.Forms.PictureBox();
			this.settingsButton = new System.Windows.Forms.PictureBox();
			this.openTestButton = new System.Windows.Forms.PictureBox();
			this.printButton = new System.Windows.Forms.PictureBox();
			this.historyButton = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.exitButton).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.helpButton).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.settingsButton).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.openTestButton).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.printButton).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.historyButton).BeginInit();
			base.SuspendLayout();
			this.exitButton.BackColor = System.Drawing.Color.Transparent;
			this.exitButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.exitButton.Image = (System.Drawing.Image)resources.GetObject("exitButton.Image");
			this.exitButton.Location = new System.Drawing.Point(584, 0);
			this.exitButton.Margin = new System.Windows.Forms.Padding(0);
			this.exitButton.Name = "exitButton";
			this.exitButton.Size = new System.Drawing.Size(146, 37);
			this.exitButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.exitButton.TabIndex = 5;
			this.exitButton.TabStop = false;
			this.exitButton.Click += new System.EventHandler(exitButton_Click);
			this.exitButton.MouseDown += new System.Windows.Forms.MouseEventHandler(exitButton_MouseDown);
			this.exitButton.MouseEnter += new System.EventHandler(exitButton_MouseEnter);
			this.exitButton.MouseLeave += new System.EventHandler(exitButton_MouseLeave);
			this.helpButton.BackColor = System.Drawing.Color.Transparent;
			this.helpButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.helpButton.Image = (System.Drawing.Image)resources.GetObject("helpButton.Image");
			this.helpButton.InitialImage = null;
			this.helpButton.Location = new System.Drawing.Point(438, 0);
			this.helpButton.Margin = new System.Windows.Forms.Padding(0);
			this.helpButton.Name = "helpButton";
			this.helpButton.Size = new System.Drawing.Size(146, 37);
			this.helpButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.helpButton.TabIndex = 4;
			this.helpButton.TabStop = false;
			this.helpButton.Click += new System.EventHandler(helpButton_Click);
			this.helpButton.MouseDown += new System.Windows.Forms.MouseEventHandler(helpButton_MouseDown);
			this.helpButton.MouseEnter += new System.EventHandler(helpButton_MouseEnter);
			this.helpButton.MouseLeave += new System.EventHandler(helpButton_MouseLeave);
			this.settingsButton.BackColor = System.Drawing.Color.Transparent;
			this.settingsButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.settingsButton.Image = (System.Drawing.Image)resources.GetObject("settingsButton.Image");
			this.settingsButton.Location = new System.Drawing.Point(292, 0);
			this.settingsButton.Margin = new System.Windows.Forms.Padding(0);
			this.settingsButton.Name = "settingsButton";
			this.settingsButton.Size = new System.Drawing.Size(146, 37);
			this.settingsButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.settingsButton.TabIndex = 3;
			this.settingsButton.TabStop = false;
			this.settingsButton.Click += new System.EventHandler(settingsButton_Click);
			this.settingsButton.MouseDown += new System.Windows.Forms.MouseEventHandler(settingsButton_MouseDown);
			this.settingsButton.MouseEnter += new System.EventHandler(settingsButton_MouseEnter);
			this.settingsButton.MouseLeave += new System.EventHandler(settingsButton_MouseLeave);
			this.openTestButton.BackColor = System.Drawing.Color.Transparent;
			this.openTestButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.openTestButton.Image = (System.Drawing.Image)resources.GetObject("openTestButton.Image");
			this.openTestButton.Location = new System.Drawing.Point(146, 0);
			this.openTestButton.Margin = new System.Windows.Forms.Padding(0);
			this.openTestButton.Name = "openTestButton";
			this.openTestButton.Size = new System.Drawing.Size(146, 37);
			this.openTestButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.openTestButton.TabIndex = 2;
			this.openTestButton.TabStop = false;
			this.openTestButton.Click += new System.EventHandler(openTestButton_Click);
			this.openTestButton.MouseDown += new System.Windows.Forms.MouseEventHandler(openTestButton_MouseDown);
			this.openTestButton.MouseEnter += new System.EventHandler(openTestButton_MouseEnter);
			this.openTestButton.MouseLeave += new System.EventHandler(openTestButton_MouseLeave);
			this.printButton.BackColor = System.Drawing.Color.Transparent;
			this.printButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.printButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.printButton.Image = (System.Drawing.Image)resources.GetObject("printButton.Image");
			this.printButton.Location = new System.Drawing.Point(0, 0);
			this.printButton.Margin = new System.Windows.Forms.Padding(0);
			this.printButton.Name = "printButton";
			this.printButton.Size = new System.Drawing.Size(146, 37);
			this.printButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.printButton.TabIndex = 1;
			this.printButton.TabStop = false;
			this.printButton.Click += new System.EventHandler(printButton_Click);
			this.printButton.MouseDown += new System.Windows.Forms.MouseEventHandler(printButton_MouseDown);
			this.printButton.MouseEnter += new System.EventHandler(printButton_MouseEnter);
			this.printButton.MouseLeave += new System.EventHandler(printButton_MouseLeave);
			this.historyButton.BackColor = System.Drawing.Color.Transparent;
			this.historyButton.Cursor = System.Windows.Forms.Cursors.Hand;
			this.historyButton.Image = (System.Drawing.Image)resources.GetObject("historyButton.Image");
			this.historyButton.Location = new System.Drawing.Point(292, 0);
			this.historyButton.Margin = new System.Windows.Forms.Padding(0);
			this.historyButton.Name = "historyButton";
			this.historyButton.Size = new System.Drawing.Size(146, 37);
			this.historyButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.historyButton.TabIndex = 0;
			this.historyButton.TabStop = false;
			this.historyButton.Visible = false;
			this.historyButton.Click += new System.EventHandler(historyButton_Click);
			this.historyButton.MouseDown += new System.Windows.Forms.MouseEventHandler(historyButton_MouseDown);
			this.historyButton.MouseEnter += new System.EventHandler(historyButton_MouseEnter);
			this.historyButton.MouseLeave += new System.EventHandler(historyButton_MouseLeave);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.Controls.Add(this.helpButton);
			base.Controls.Add(this.exitButton);
			base.Controls.Add(this.settingsButton);
			base.Controls.Add(this.openTestButton);
			base.Controls.Add(this.printButton);
			base.Controls.Add(this.historyButton);
			base.Name = "MainMenu";
			base.Size = new System.Drawing.Size(730, 37);
			((System.ComponentModel.ISupportInitialize)this.exitButton).EndInit();
			((System.ComponentModel.ISupportInitialize)this.helpButton).EndInit();
			((System.ComponentModel.ISupportInitialize)this.settingsButton).EndInit();
			((System.ComponentModel.ISupportInitialize)this.openTestButton).EndInit();
			((System.ComponentModel.ISupportInitialize)this.printButton).EndInit();
			((System.ComponentModel.ISupportInitialize)this.historyButton).EndInit();
			base.ResumeLayout(false);
		}
	}
}
