using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GUIUtils
{
	internal class GraphicsHelper
	{
		private static Pen GetSolidPen(Color color)
		{
			return new Pen(new SolidBrush(color), 1f);
		}

		public static void DrawRoundedRectangle(Graphics graphics, Rectangle bounds, int cornerRadius, Color penColor, Color fillColor)
		{
			DrawRoundedRectangle(graphics, bounds, cornerRadius, GetSolidPen(penColor), fillColor);
		}

		public static void DrawRoundedRectangle(Graphics graphics, Rectangle bounds, int cornerRadius, Pen drawPen, Color fillColor)
		{
			int penInset = Convert.ToInt32(Math.Ceiling(drawPen.Width));
			bounds = Rectangle.Inflate(bounds, -penInset, -penInset);
			LineCap endCap = (drawPen.StartCap = LineCap.Round);
			drawPen.EndCap = endCap;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(bounds.X, bounds.Y, cornerRadius, cornerRadius, 180f, 90f);
			graphicsPath.AddArc(bounds.X + bounds.Width - cornerRadius, bounds.Y, cornerRadius, cornerRadius, 270f, 90f);
			graphicsPath.AddArc(bounds.X + bounds.Width - cornerRadius, bounds.Y + bounds.Height - cornerRadius, cornerRadius, cornerRadius, 0f, 90f);
			graphicsPath.AddArc(bounds.X, bounds.Y + bounds.Height - cornerRadius, cornerRadius, cornerRadius, 90f, 90f);
			graphicsPath.CloseAllFigures();
			graphics.FillPath(new SolidBrush(fillColor), graphicsPath);
			graphics.DrawPath(drawPen, graphicsPath);
		}

		public static void PutPixel(Graphics g, int x, int y, Color color)
		{
			Bitmap bitmap = new Bitmap(1, 1);
			bitmap.SetPixel(0, 0, color);
			g.DrawImageUnscaled(bitmap, x, y);
		}
	}
}
