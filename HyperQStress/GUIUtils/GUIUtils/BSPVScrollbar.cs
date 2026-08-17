using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPVScrollbar : UserControl
	{
		public static int BUTTON_MIN_SIZE = 4;
		protected DataGridView _dataGrid;
		protected bool _isDragging;
		protected int _clickOffsetY;
		protected int _numRows;
		protected double _stepPixels;
		protected double _sumSteps;
		private IContainer components;
		private BSPImageButton buttonScrollUp;
		private BSPImageButton buttonScrollDown;
		private Panel panelbar;
		private BSPImageButton buttonScroll;

		public BSPVScrollbar()
		{
			InitializeComponent();
		}

		public void UpdateDataGrid(DataGridView dataGrid)
		{
			_dataGrid = dataGrid;
		}

		public void UpdateSize(int height, int rowdeltaPixels, int unVisibleRows, int numRows)
		{
			_numRows = numRows;
			base.Height = height;
			panelbar.Height = base.Size.Height - buttonScrollDown.Height - buttonScrollUp.Height;
			buttonScrollDown.Top = height - buttonScrollDown.Height;
			int barHeight = panelbar.Height - rowdeltaPixels;
			if (barHeight < BUTTON_MIN_SIZE)
			{
				barHeight = BUTTON_MIN_SIZE;
			}
			_stepPixels = (double)(panelbar.Height - barHeight) / (double)unVisibleRows;
			buttonScroll.Height = barHeight;
			buttonScroll.Top = 0;
		}

		public void UpdateSelectedRow(int rowIndex)
		{
			int top = (int)((double)rowIndex * _stepPixels);
			top = Math.Max(top, 0);
			top = Math.Min(top, panelbar.Height - buttonScroll.Height);
			buttonScroll.Top = top;
			panelbar.Refresh();
		}

		protected override void OnPaddingChanged(EventArgs e)
		{
			base.OnPaddingChanged(e);
		}

		private void buttonScroll_MouseDown(object sender, MouseEventArgs e)
		{
			_isDragging = true;
			_clickOffsetY = e.Y;
		}

		private void buttonScroll_MouseUp(object sender, MouseEventArgs e)
		{
			if (_isDragging)
			{
				_isDragging = false;
			}
		}

		private void buttonScroll_MouseMove(object sender, MouseEventArgs e)
		{
			if (_isDragging)
			{
				int top = e.Y + buttonScroll.Top - _clickOffsetY;
				if (top < 0)
				{
					top = 0;
				}
				else if (top > panelbar.Height - buttonScroll.Height)
				{
					top = panelbar.Height - buttonScroll.Height;
				}
				int rowIndex = (int)Math.Ceiling((double)top / _stepPixels);
				rowIndex = Math.Min(rowIndex, _numRows - 1);
				if (rowIndex >= 0)
				{
					_dataGrid.FirstDisplayedScrollingRowIndex = rowIndex;
				}
			}
		}

		private void panelbar_MouseClick(object sender, MouseEventArgs e)
		{
			int halfHeight = buttonScroll.Height / 2;
			int top = e.Y - halfHeight;
			if (top < 0)
			{
				top = 0;
			}
			else if (top > panelbar.Height - buttonScroll.Height)
			{
				top = panelbar.Height - buttonScroll.Height;
			}
			int rowIndex = (int)((double)top / _stepPixels);
			rowIndex = Math.Min(rowIndex, _numRows - 1);
			_dataGrid.FirstDisplayedScrollingRowIndex = rowIndex;
			buttonScroll.Top = top;
			buttonScroll.Refresh();
		}

		private void buttonScrollUp_Click(object sender, EventArgs e)
		{
			if (_dataGrid.FirstDisplayedScrollingRowIndex > 0)
			{
				_dataGrid.FirstDisplayedScrollingRowIndex--;
			}
		}

		private void buttonScrollDown_Click(object sender, EventArgs e)
		{
			if (_dataGrid.FirstDisplayedScrollingRowIndex < _numRows)
			{
				_dataGrid.FirstDisplayedScrollingRowIndex++;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.BSPVScrollbar));
			this.panelbar = new System.Windows.Forms.Panel();
			this.buttonScroll = new GUIUtils.BSPImageButton();
			this.buttonScrollDown = new GUIUtils.BSPImageButton();
			this.buttonScrollUp = new GUIUtils.BSPImageButton();
			this.panelbar.SuspendLayout();
			base.SuspendLayout();
			this.panelbar.BackColor = System.Drawing.Color.Transparent;
			this.panelbar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.panelbar.Controls.Add(this.buttonScroll);
			this.panelbar.Location = new System.Drawing.Point(1, 20);
			this.panelbar.Name = "panelbar";
			this.panelbar.Size = new System.Drawing.Size(14, 308);
			this.panelbar.TabIndex = 162;
			this.panelbar.MouseClick += new System.Windows.Forms.MouseEventHandler(panelbar_MouseClick);
			this.buttonScroll.BackColor = System.Drawing.Color.Transparent;
			this.buttonScroll.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonScroll.BackgroundImage");
			this.buttonScroll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonScroll.Down = false;
			this.buttonScroll.FlatAppearance.BorderSize = 0;
			this.buttonScroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonScroll.FontColorInactive = System.Drawing.Color.Black;
			this.buttonScroll.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonScroll.FontColorNormal = System.Drawing.Color.Black;
			this.buttonScroll.FontColorPressed = System.Drawing.Color.Black;
			this.buttonScroll.ForeColor = System.Drawing.Color.Black;
			this.buttonScroll.Image = null;
			this.buttonScroll.ImageInactive = null;
			this.buttonScroll.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonScroll.ImageMouseOver");
			this.buttonScroll.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonScroll.ImageNormal");
			this.buttonScroll.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonScroll.ImagePressed");
			this.buttonScroll.Location = new System.Drawing.Point(0, 25);
			this.buttonScroll.Name = "buttonScroll";
			this.buttonScroll.OffsetPressedContent = true;
			this.buttonScroll.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonScroll.Size = new System.Drawing.Size(14, 50);
			this.buttonScroll.StretchImage = false;
			this.buttonScroll.TabIndex = 162;
			this.buttonScroll.UseVisualStyleBackColor = true;
			this.buttonScroll.MouseDown += new System.Windows.Forms.MouseEventHandler(buttonScroll_MouseDown);
			this.buttonScroll.MouseMove += new System.Windows.Forms.MouseEventHandler(buttonScroll_MouseMove);
			this.buttonScroll.MouseUp += new System.Windows.Forms.MouseEventHandler(buttonScroll_MouseUp);
			this.buttonScrollDown.BackColor = System.Drawing.Color.Transparent;
			this.buttonScrollDown.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonScrollDown.BackgroundImage");
			this.buttonScrollDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonScrollDown.Down = false;
			this.buttonScrollDown.FlatAppearance.BorderSize = 0;
			this.buttonScrollDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonScrollDown.FontColorInactive = System.Drawing.Color.Black;
			this.buttonScrollDown.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonScrollDown.FontColorNormal = System.Drawing.Color.Black;
			this.buttonScrollDown.FontColorPressed = System.Drawing.Color.Black;
			this.buttonScrollDown.ForeColor = System.Drawing.Color.Black;
			this.buttonScrollDown.Image = null;
			this.buttonScrollDown.ImageInactive = null;
			this.buttonScrollDown.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonScrollDown.ImageMouseOver");
			this.buttonScrollDown.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonScrollDown.ImageNormal");
			this.buttonScrollDown.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonScrollDown.ImagePressed");
			this.buttonScrollDown.Location = new System.Drawing.Point(1, 334);
			this.buttonScrollDown.Name = "buttonScrollDown";
			this.buttonScrollDown.OffsetPressedContent = true;
			this.buttonScrollDown.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonScrollDown.Size = new System.Drawing.Size(14, 20);
			this.buttonScrollDown.StretchImage = true;
			this.buttonScrollDown.TabIndex = 160;
			this.buttonScrollDown.UseVisualStyleBackColor = true;
			this.buttonScrollDown.Click += new System.EventHandler(buttonScrollDown_Click);
			this.buttonScrollUp.BackColor = System.Drawing.Color.Transparent;
			this.buttonScrollUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("buttonScrollUp.BackgroundImage");
			this.buttonScrollUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.buttonScrollUp.Down = false;
			this.buttonScrollUp.FlatAppearance.BorderSize = 0;
			this.buttonScrollUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonScrollUp.FontColorInactive = System.Drawing.Color.Black;
			this.buttonScrollUp.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonScrollUp.FontColorNormal = System.Drawing.Color.Black;
			this.buttonScrollUp.FontColorPressed = System.Drawing.Color.Black;
			this.buttonScrollUp.ForeColor = System.Drawing.Color.Black;
			this.buttonScrollUp.Image = null;
			this.buttonScrollUp.ImageInactive = null;
			this.buttonScrollUp.ImageMouseOver = (System.Drawing.Image)resources.GetObject("buttonScrollUp.ImageMouseOver");
			this.buttonScrollUp.ImageNormal = (System.Drawing.Image)resources.GetObject("buttonScrollUp.ImageNormal");
			this.buttonScrollUp.ImagePressed = (System.Drawing.Image)resources.GetObject("buttonScrollUp.ImagePressed");
			this.buttonScrollUp.Location = new System.Drawing.Point(1, 1);
			this.buttonScrollUp.Name = "buttonScrollUp";
			this.buttonScrollUp.OffsetPressedContent = true;
			this.buttonScrollUp.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonScrollUp.Size = new System.Drawing.Size(14, 20);
			this.buttonScrollUp.StretchImage = true;
			this.buttonScrollUp.TabIndex = 156;
			this.buttonScrollUp.UseVisualStyleBackColor = true;
			this.buttonScrollUp.Click += new System.EventHandler(buttonScrollUp_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
			this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.Controls.Add(this.buttonScrollDown);
			base.Controls.Add(this.panelbar);
			base.Controls.Add(this.buttonScrollUp);
			base.Name = "BSPVScrollbar";
			base.Size = new System.Drawing.Size(16, 350);
			this.panelbar.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
