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
			float xF = Convert.ToSingle(x);
			float yF = Convert.ToSingle(y);
			float widthF = Convert.ToSingle(width);
			float heightF = Convert.ToSingle(height);
			float radiusF = Convert.ToSingle(radius);
			FillRoundRectangle(brush, xF, yF, widthF, heightF, radiusF);
		}

		public void FillRoundRectangle(Brush brush, float x, float y, float width, float height, float radius)
		{
			RectangleF baseRect = new RectangleF(x, y, width, height);
			GraphicsPath roundedRect = GetRoundedRect(baseRect, radius);
			Graphics.FillPath(brush, roundedRect);
		}

		public void DrawRoundRectangle(Pen pen, int x, int y, int width, int height, int radius)
		{
			float xF = Convert.ToSingle(x);
			float yF = Convert.ToSingle(y);
			float widthF = Convert.ToSingle(width);
			float heightF = Convert.ToSingle(height);
			float radiusF = Convert.ToSingle(radius);
			DrawRoundRectangle(pen, xF, yF, widthF, heightF, radiusF);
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
				GraphicsPath rectPath = new GraphicsPath();
				rectPath.AddRectangle(baseRect);
				rectPath.CloseFigure();
				return rectPath;
			}
			if ((double)radius >= (double)Math.Min(baseRect.Width, baseRect.Height) / 2.0)
			{
				return GetCapsule(baseRect);
			}
			float diameter = radius * 2f;
			RectangleF rect = new RectangleF(size: new SizeF(diameter, diameter), location: baseRect.Location);
			GraphicsPath roundedPath = new GraphicsPath();
			roundedPath.AddArc(rect, 180f, 90f);
			rect.X = baseRect.Right - diameter;
			roundedPath.AddArc(rect, 270f, 90f);
			rect.Y = baseRect.Bottom - diameter;
			roundedPath.AddArc(rect, 0f, 90f);
			rect.X = baseRect.Left;
			roundedPath.AddArc(rect, 90f, 90f);
			roundedPath.CloseFigure();
			return roundedPath;
		}

		private static GraphicsPath GetCapsule(RectangleF baseRect)
		{
			GraphicsPath capsulePath = new GraphicsPath();
			try
			{
				if (baseRect.Width > baseRect.Height)
				{
					float height = baseRect.Height;
					RectangleF rect = new RectangleF(size: new SizeF(height, height), location: baseRect.Location);
					capsulePath.AddArc(rect, 90f, 180f);
					rect.X = baseRect.Right - height;
					capsulePath.AddArc(rect, 270f, 180f);
				}
				else if (baseRect.Width < baseRect.Height)
				{
					float height = baseRect.Width;
					RectangleF rect = new RectangleF(size: new SizeF(height, height), location: baseRect.Location);
					capsulePath.AddArc(rect, 180f, 180f);
					rect.Y = baseRect.Bottom - height;
					capsulePath.AddArc(rect, 0f, 180f);
				}
				else
				{
					capsulePath.AddEllipse(baseRect);
				}
			}
			catch (Exception ex)
			{
				capsulePath.AddEllipse(baseRect);
				_log.Error(ex);
			}
			finally
			{
				capsulePath.CloseFigure();
			}
			return capsulePath;
		}

		private void DrawVerticalLines(int iniX, Pen pen, RectangleF rect, float stepX)
		{
			int lineCount = (int)((rect.Width - (float)iniX) / stepX + 1f);
			PointF[] points = new PointF[2 * lineCount];
			for (int i = 0; i < points.Length; i++)
			{
				points[i].X = (float)iniX + (float)(i / 2) * stepX;
				points[i].Y = rect.Height * (float)((i + 1) / 2 % 2);
			}
			_graphics.DrawLines(pen, points);
		}

		private void DrawHorizontalLines(Pen pen, RectangleF rect, float stepY)
		{
			int lineCount = (int)(rect.Height / 2f / stepY) * 2 + 1;
			PointF[] points = new PointF[2 * lineCount];
			float startY = (float)((double)(rect.Height / 2f) - (double)stepY * Math.Truncate(rect.Height / 2f / stepY));
			for (int i = 0; i < points.Length; i++)
			{
				points[i].X = rect.Width * (float)((i + 1) / 2 % 2);
				points[i].Y = startY + (float)(i / 2) * stepY;
			}
			_graphics.DrawLines(pen, points);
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
			float halfBorder = ((float)borderWidth - 1f) / 2f;
			RectangleF borderRect = new RectangleF((float)rect.Left + halfBorder, (float)rect.Top + halfBorder, rect.Width - borderWidth, rect.Height - borderWidth);
			DrawRoundRectangle(new Pen(borderColor, borderWidth), borderRect.Left, borderRect.Top, borderRect.Width, borderRect.Height, 8f);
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
