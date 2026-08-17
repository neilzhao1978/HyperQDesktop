using System.Drawing;

namespace GUIUtils.BSPChart
{
	public class SmallAveECGChart : AveECGChart
	{
		public static Color BORDER_COLOR = Color.Black;

		public SmallAveECGChart()
		{
			base.Background.BorderWidth = 1;
			base.Background.BorderRounded = false;
			base.Background.BorderColor = BORDER_COLOR;
		}
	}
}
