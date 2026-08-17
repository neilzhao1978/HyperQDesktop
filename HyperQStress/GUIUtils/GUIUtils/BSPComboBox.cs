using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPComboBox : ComboBox
	{
		private readonly Image _imageNormal = Resource.comboBox_btn;

		private readonly Image _imagePressed = Resource.comboBox_btn_p;

		private readonly Image _imageMouseOver = Resource.comboBox_btn_mo;

		private readonly PictureBox _buttonBox;

		private int _initIndex = -1;

		private bool _modified;

		public bool Modified
		{
			get
			{
				return _modified;
			}
			set
			{
				_modified = value;
			}
		}

		public BSPComboBox()
		{
			base.SelectedIndexChanged += OnSelectedIndexChanged;
			BackColor = Color.White;
			_buttonBox = new PictureBox();
			_buttonBox.Parent = this;
			_buttonBox.Location = new Point(base.Size.Width - _imageNormal.Width - 6, base.ClientRectangle.Y - 2);
			_buttonBox.Size = _imageNormal.Size;
			_buttonBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			_buttonBox.BringToFront();
			_buttonBox.BackgroundImage = _imageNormal;
			_buttonBox.BackgroundImageLayout = ImageLayout.Stretch;
			_buttonBox.MouseEnter += OnMouseEnter;
			_buttonBox.MouseLeave += OnMouseLeave;
			_buttonBox.MouseDown += OnMouseDown;
			_buttonBox.Click += OnClick;
		}

		private void OnMouseDown(object sender, MouseEventArgs e)
		{
			_buttonBox.BackgroundImage = _imagePressed;
		}

		private void OnClick(object sender, EventArgs e)
		{
			base.DroppedDown = true;
		}

		private void OnMouseLeave(object sender, EventArgs e)
		{
			_buttonBox.BackgroundImage = _imageNormal;
		}

		private void OnMouseEnter(object sender, EventArgs e)
		{
			_buttonBox.BackgroundImage = _imageMouseOver;
		}

		private void OnSelectedIndexChanged(object sender, EventArgs e)
		{
			_modified = false;
			if (_initIndex == -1)
			{
				_initIndex = SelectedIndex;
			}
			else if (SelectedIndex != _initIndex)
			{
				_modified = true;
				_initIndex = SelectedIndex;
			}
		}
	}
}
