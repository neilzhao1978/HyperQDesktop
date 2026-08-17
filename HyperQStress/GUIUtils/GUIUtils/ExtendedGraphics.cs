using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using log4net;

namespace GUIUtils
{
	public class ExtendedGraphics
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ExtendedGraphics));

		private Graphics _graphics;

		public Graphics Graphics
		{
			get
			{
				return _graphics;
			}
			set
			{
				_graphics = value;
			}
		}

		public ExtendedGraphics(Graphics graphics)
		{
			Graphics = graphics;
		}

		public void FillRoundRectangle(Brush brush, int x, int y, int width, int height, int radius)
		{
			float x2 = Convert.ToSingle(x);
			float y2 = Convert.ToSingle(y);
			float width2 = Convert.ToSingle(width);
			float height2 = Convert.ToSingle(height);
			float radius2 = Convert.ToSingle(radius);
			FillRoundRectangle(brush, x2, y2, width2, height2, radius2);
		}

		public void FillRoundRectangle(Brush brush, float x, float y, float width, float height, float radius)
		{
			RectangleF baseRect = new RectangleF(x, y, width, height);
			GraphicsPath roundedRect = GetRoundedRect(baseRect, radius);
			Graphics.FillPath(brush, roundedRect);
		}

		public void DrawRoundRectangle(Pen pen, int x, int y, int width, int height, int radius)
		{
			float x2 = Convert.ToSingle(x);
			float y2 = Convert.ToSingle(y);
			float width2 = Convert.ToSingle(width);
			float height2 = Convert.ToSingle(height);
			float radius2 = Convert.ToSingle(radius);
			DrawRoundRectangle(pen, x2, y2, width2, height2, radius2);
		}

		public void DrawRoundRectangle(Pen pen, float x, float y, float width, float height, float radius)
		{
			RectangleF baseRect = new RectangleF(x, y, width, height);
			GraphicsPath roundedRect = GetRoundedRect(baseRect, radius);
			Graphics.DrawPath(pen, roundedRect);
		}

		public GraphicsPath GetRoundedRect(RectangleF baseRect, float radius)
		{
			if (radius <= 0f)
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddRectangle(baseRect);
				graphicsPath.CloseFigure();
				return graphicsPath;
			}
			if ((double)radius >= (double)Math.Min(baseRect.Width, baseRect.Height) / 2.0)
			{
				return GetCapsule(baseRect);
			}
			float num = radius * 2f;
			RectangleF rect = new RectangleF(size: new SizeF(num, num), location: baseRect.Location);
			GraphicsPath graphicsPath2 = new GraphicsPath();
			graphicsPath2.AddArc(rect, 180f, 90f);
			rect.X = baseRect.Right - num;
			graphicsPath2.AddArc(rect, 270f, 90f);
			rect.Y = baseRect.Bottom - num;
			graphicsPath2.AddArc(rect, 0f, 90f);
			rect.X = baseRect.Left;
			graphicsPath2.AddArc(rect, 90f, 90f);
			graphicsPath2.CloseFigure();
			return graphicsPath2;
		}

		private static GraphicsPath GetCapsule(RectangleF baseRect)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			try
			{
				if (baseRect.Width > baseRect.Height)
				{
					float height = baseRect.Height;
					RectangleF rect = new RectangleF(size: new SizeF(height, height), location: baseRect.Location);
					graphicsPath.AddArc(rect, 90f, 180f);
					rect.X = baseRect.Right - height;
					graphicsPath.AddArc(rect, 270f, 180f);
				}
				else if (baseRect.Width < baseRect.Height)
				{
					float height = baseRect.Width;
					RectangleF rect = new RectangleF(size: new SizeF(height, height), location: baseRect.Location);
					graphicsPath.AddArc(rect, 180f, 180f);
					rect.Y = baseRect.Bottom - height;
					graphicsPath.AddArc(rect, 0f, 180f);
				}
				else
				{
					graphicsPath.AddEllipse(baseRect);
				}
			}
			catch (Exception message)
			{
				graphicsPath.AddEllipse(baseRect);
				_log.Error(message);
			}
			finally
			{
				graphicsPath.CloseFigure();
			}
			return graphicsPath;
		}

		private void DrawVerticalLines(int iniX, Pen pen, RectangleF rect, float stepX)
		{
			int num = (int)((rect.Width - (float)iniX) / stepX + 1f);
			PointF[] array = new PointF[2 * num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].X = (float)iniX + (float)(i / 2) * stepX;
				array[i].Y = rect.Height * (float)((i + 1) / 2 % 2);
			}
			_graphics.DrawLines(pen, array);
		}

		private void DrawHorizontalLines(Pen pen, RectangleF rect, float stepY)
		{
			int num = (int)(rect.Height / 2f / stepY) * 2 + 1;
			PointF[] array = new PointF[2 * num];
			float num2 = (float)((double)(rect.Height / 2f) - (double)stepY * Math.Truncate(rect.Height / 2f / stepY));
			for (int i = 0; i < array.Length; i++)
			{
				array[i].X = rect.Width * (float)((i + 1) / 2 % 2);
				array[i].Y = num2 + (float)(i / 2) * stepY;
			}
			_graphics.DrawLines(pen, array);
		}

		public void DrawRoundedECGGrid(Color backgroudColor, Color borderColor, int borderWidth, Color majorAxisColor, Color minorAxisColor, Rectangle rect, PointF resolution)
		{
			borderWidth = Math.Max(borderWidth, 1);
			_graphics.FillRectangle(new SolidBrush(Color.Transparent), rect);
			_graphics.SmoothingMode = SmoothingMode.HighQuality;
			_graphics.SetClip(GetRoundedRect(rect, 12f));
			_graphics.FillRectangle(new SolidBrush(backgroudColor), rect);
			DrawVerticalLines(borderWidth - 1, new Pen(minorAxisColor, 1f), rect, resolution.X);
			DrawHorizontalLines(new Pen(minorAxisColor, 1f), rect, resolution.Y);
			_graphics.SmoothingMode = SmoothingMode.None;
			DrawVerticalLines(borderWidth - 1, new Pen(majorAxisColor, 1f), rect, 5f * resolution.X);
			DrawHorizontalLines(new Pen(majorAxisColor, 1f), rect, 5f * resolution.Y);
			_graphics.ResetClip();
			_graphics.SmoothingMode = SmoothingMode.AntiAlias;
			float num = ((float)borderWidth - 1f) / 2f;
			RectangleF rectangleF = new RectangleF((float)rect.Left + num, (float)rect.Top + num, rect.Width - borderWidth, rect.Height - borderWidth);
			DrawRoundRectangle(new Pen(borderColor, borderWidth), rectangleF.Left, rectangleF.Top, rectangleF.Width, rectangleF.Height, 8f);
		}

		public void DrawECGGrid(Color backgroudColor, Color borderColor, int borderWidth, Color majorAxisColor, Color minorAxisColor, Rectangle rect, PointF resolution)
		{
			_graphics.FillRectangle(new SolidBrush(backgroudColor), rect);
			_graphics.SmoothingMode = SmoothingMode.AntiAlias;
			DrawVerticalLines(borderWidth, new Pen(minorAxisColor, 1f), rect, resolution.X);
			DrawHorizontalLines(new Pen(minorAxisColor, 1f), rect, resolution.Y);
			_graphics.SmoothingMode = SmoothingMode.None;
			DrawVerticalLines(borderWidth, new Pen(majorAxisColor, 1f), rect, 5f * resolution.X);
			DrawHorizontalLines(new Pen(majorAxisColor, 1f), rect, 5f * resolution.Y);
			_graphics.DrawRectangle(new Pen(borderColor, borderWidth), 0, 0, rect.Width - 1, rect.Height - 1);
		}
	}
}
