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
				Control chart = charts[i];
				chart.Visible &= chartShowed[i];
			}
			int index = 0;
			for (int j = 0; j < chartShowed.Length; j++)
			{
				if (chartShowed[j])
				{
					index++;
				}
			}
			if (index != distr.X * distr.Y)
			{
				return;
			}
			int chartWidth = (backSpace.Width - margin.Left - margin.Right - interSpace.Width * (distr.X - 1)) / distr.X;
			int chartHeight = (backSpace.Height - margin.Top - margin.Bottom - interSpace.Height * (distr.Y - 1 + (showLong ? 1 : 0))) / (distr.Y + (showLong ? 1 : 0));
			index = 0;
			for (int k = 0; k < distr.X; k++)
			{
				int left = margin.Left + (interSpace.Width + chartWidth) * k;
				for (int l = 0; l < distr.Y; l++)
				{
					int top = margin.Top + (interSpace.Height + chartHeight) * l;
					for (; !chartShowed[index]; index++)
					{
					}
					charts[index].Left = left;
					charts[index].Top = top;
					charts[index].Size = new Size(chartWidth, chartHeight);
					index++;
				}
			}
			if (charts.Length > chartShowed.Length)
			{
				charts[charts.Length - 1].Visible = showLong;
				if (showLong)
				{
					charts[charts.Length - 1].Left = margin.Left;
					charts[charts.Length - 1].Top = margin.Top + (interSpace.Height + chartHeight) * distr.Y;
					charts[charts.Length - 1].Size = new Size(backSpace.Width - margin.Left - margin.Right, chartHeight);
				}
			}
			for (int m = 0; m < chartShowed.Length; m++)
			{
				charts[m].Visible = chartShowed[m];
			}
		}
	}
}
