using System.Drawing;

namespace GUIUtils.BSPChart
{
	public class Background
	{
		public static Color BACKGROUND_COLOR = Color.FromArgb(255, 255, 255);

		protected Color _color = BACKGROUND_COLOR;

		public Color Color
		{
			get
			{
				return _color;
			}
			set
			{
				_color = value;
			}
		}

		public virtual void Draw(Graphics g, Rectangle viewRect)
		{
			g.Clear(_color);
		}
	}
}
