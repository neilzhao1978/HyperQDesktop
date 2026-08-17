using System.Drawing;

namespace GUIUtils
{
	public class BSPControlFunctions
	{
		public static Bitmap ConvertToGrayscale(Bitmap source)
		{
			Bitmap bitmap = new Bitmap(source.Width, source.Height);
			for (int i = 0; i < bitmap.Height; i++)
			{
				for (int j = 0; j < bitmap.Width; j++)
				{
					Color pixel = source.GetPixel(j, i);
					int gray = (int)((double)(int)pixel.R * 0.3 + (double)(int)pixel.G * 0.59 + (double)(int)pixel.B * 0.11);
					bitmap.SetPixel(j, i, Color.FromArgb(gray, gray, gray));
				}
			}
			return bitmap;
		}

		public static StringAlignment ConvertToHorAlign(ContentAlignment ca)
		{
			if (ca == ContentAlignment.TopLeft || ca == ContentAlignment.MiddleLeft || ca == ContentAlignment.BottomLeft)
			{
				return StringAlignment.Near;
			}
			if (ca == ContentAlignment.TopRight || ca == ContentAlignment.MiddleRight || ca == ContentAlignment.BottomRight)
			{
				return StringAlignment.Far;
			}
			return StringAlignment.Center;
		}

		public static StringAlignment ConvertToVertAlign(ContentAlignment ca)
		{
			if (ca == ContentAlignment.TopLeft || ca == ContentAlignment.TopCenter || ca == ContentAlignment.TopRight)
			{
				return StringAlignment.Near;
			}
			if (ca == ContentAlignment.BottomLeft || ca == ContentAlignment.BottomCenter || ca == ContentAlignment.BottomRight)
			{
				return StringAlignment.Far;
			}
			return StringAlignment.Center;
		}
	}
}
