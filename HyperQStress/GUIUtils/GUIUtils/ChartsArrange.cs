using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class ChartsArrange
	{
		public static void Arrange(Control[] charts, bool[] chartShowed, Point distr, Size backSpace, Padding margin, Size interSpace, bool showLong)
		{
			if (charts.Length < chartShowed.Length)
			{
				return;
			}
			for (int i = 0; i < chartShowed.Length; i++)
			{
				Control obj = charts[i];
				obj.Visible &= chartShowed[i];
			}
			int num = 0;
			for (int j = 0; j < chartShowed.Length; j++)
			{
				if (chartShowed[j])
				{
					num++;
				}
			}
			if (num != distr.X * distr.Y)
			{
				return;
			}
			int num2 = (backSpace.Width - margin.Left - margin.Right - interSpace.Width * (distr.X - 1)) / distr.X;
			int num3 = (backSpace.Height - margin.Top - margin.Bottom - interSpace.Height * (distr.Y - 1 + (showLong ? 1 : 0))) / (distr.Y + (showLong ? 1 : 0));
			num = 0;
			for (int k = 0; k < distr.X; k++)
			{
				int left = margin.Left + (interSpace.Width + num2) * k;
				for (int l = 0; l < distr.Y; l++)
				{
					int top = margin.Top + (interSpace.Height + num3) * l;
					for (; !chartShowed[num]; num++)
					{
					}
					charts[num].Left = left;
					charts[num].Top = top;
					charts[num].Size = new Size(num2, num3);
					num++;
				}
			}
			if (charts.Length > chartShowed.Length)
			{
				charts[charts.Length - 1].Visible = showLong;
				if (showLong)
				{
					charts[charts.Length - 1].Left = margin.Left;
					charts[charts.Length - 1].Top = margin.Top + (interSpace.Height + num3) * distr.Y;
					charts[charts.Length - 1].Size = new Size(backSpace.Width - margin.Left - margin.Right, num3);
				}
			}
			for (int m = 0; m < chartShowed.Length; m++)
			{
				charts[m].Visible = chartShowed[m];
			}
		}
	}
}
