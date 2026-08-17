using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPNumericUpDown : NumericUpDown
	{
		private readonly Image _imageUpNormal = Resource.up_btn;

		private readonly Image _imageUpPressed = Resource.up_btn_p;

		private readonly Image _imageUpMouseOver = Resource.up_btn_mo;

		private readonly Image _imageDownNormal = Resource.down_btn;

		private readonly Image _imageDownPressed = Resource.down_btn_p;

		private readonly Image _imageDownMouseOver = Resource.down_btn_mo;

		private readonly PictureBox _upButtonBox;

		private readonly PictureBox _downButtonBox;

		public BSPNumericUpDown()
		{
			_upButtonBox = new PictureBox();
			_upButtonBox.Parent = this;
			_upButtonBox.Location = new Point(base.Size.Width - _imageUpNormal.Width - 1, 2);
			_upButtonBox.Size = _imageUpNormal.Size;
			_upButtonBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			_upButtonBox.BringToFront();
			_upButtonBox.BackgroundImage = _imageUpNormal;
			_upButtonBox.BackgroundImageLayout = ImageLayout.Stretch;
			_upButtonBox.MouseEnter += OnUpButtonMouseEnter;
			_upButtonBox.MouseLeave += OnUpButtonMouseLeave;
			_upButtonBox.MouseDown += OnUpButtonMouseDown;
			_upButtonBox.Click += OnUpButtonClick;
			_upButtonBox.DoubleClick += OnUpButtonClick;
			_downButtonBox = new PictureBox();
			_downButtonBox.Parent = this;
			_downButtonBox.Location = new Point(_upButtonBox.Location.X, _upButtonBox.Location.Y + _upButtonBox.Size.Height - 1);
			_downButtonBox.Size = _imageDownNormal.Size;
			_downButtonBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			_downButtonBox.BringToFront();
			_downButtonBox.BackgroundImage = _imageDownNormal;
			_downButtonBox.BackgroundImageLayout = ImageLayout.Stretch;
			_downButtonBox.MouseEnter += OnDownButtonMouseEnter;
			_downButtonBox.MouseLeave += OnDownButtonMouseLeave;
			_downButtonBox.MouseDown += OnDownButtonMouseDown;
			_downButtonBox.MouseClick += OnDownButtonClick;
			_downButtonBox.DoubleClick += OnDownButtonClick;
		}

		private void OnUpButtonMouseDown(object sender, MouseEventArgs e)
		{
			_upButtonBox.BackgroundImage = _imageUpPressed;
		}

		private void OnUpButtonClick(object sender, EventArgs e)
		{
			base.Value++;
		}

		private void OnUpButtonMouseLeave(object sender, EventArgs e)
		{
			_upButtonBox.BackgroundImage = _imageUpNormal;
		}

		private void OnUpButtonMouseEnter(object sender, EventArgs e)
		{
			_upButtonBox.BackgroundImage = _imageUpMouseOver;
		}

		private void OnDownButtonMouseDown(object sender, MouseEventArgs e)
		{
			_downButtonBox.BackgroundImage = _imageDownPressed;
		}

		private void OnDownButtonClick(object sender, EventArgs e)
		{
			base.Value--;
		}

		private void OnDownButtonMouseLeave(object sender, EventArgs e)
		{
			_downButtonBox.BackgroundImage = _imageDownNormal;
		}

		private void OnDownButtonMouseEnter(object sender, EventArgs e)
		{
			_downButtonBox.BackgroundImage = _imageDownMouseOver;
		}
	}
}
