using System.ComponentModel;

namespace GUIUtils
{
	public class ButtonWithData : BSPImageButton
	{
		private object _data;

		private IContainer components;

		public object Data
		{
			get
			{
				return _data;
			}
			set
			{
				_data = value;
			}
		}

		public ButtonWithData()
		{
			InitializeComponent();
			_data = null;
		}

		public ButtonWithData(IContainer container)
		{
			container.Add(this);
			InitializeComponent();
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
		}
	}
}
