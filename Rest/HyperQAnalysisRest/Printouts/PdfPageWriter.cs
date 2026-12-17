using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace HyperQAnalysisRest.Printouts
{
	// 保存PDF without a printer driver: the pages of a print job, recorded by a
	// PreviewPrintController, are drawn onto white bitmaps and written straight into a PDF
	// file (one lossless, Flate-compressed RGB image per page, sized to the page). No spooler,
	// no "Microsoft Print to PDF" job, no waiting for the file to appear.
	// The same file in Stress and Rest (apart from the namespace).
	public static class PdfPageWriter
	{
		// The report table pages are drawn at 200 DPI (PrintPlugin\ReportPages), so the PDF uses
		// the same resolution: the table pages keep their detail and nothing is upscaled.
		public const int DPI = 200;

		// Draws every recorded page and writes the PDF. PhysicalSize is in 1/100 inch.
		public static void Write(PreviewPageInfo[] pages, string path)
		{
			if (pages == null || pages.Length == 0)
			{
				throw new InvalidOperationException("The print job produced no pages");
			}
			List<PdfImagePage> rendered = new List<PdfImagePage>();
			foreach (PreviewPageInfo page in pages)
			{
				rendered.Add(Render(page));
			}
			WritePdf(rendered, path);
		}

		private static PdfImagePage Render(PreviewPageInfo page)
		{
			Size physical = page.PhysicalSize;
			if (physical.Width <= 0 || physical.Height <= 0)
			{
				// No size from the controller: A4 in the image's orientation.
				bool landscape = page.Image.Width > page.Image.Height;
				physical = landscape ? new Size(1169, 827) : new Size(827, 1169);
			}
			int width = Math.Max(1, (int)Math.Round(physical.Width * DPI / 100.0));
			int height = Math.Max(1, (int)Math.Round(physical.Height * DPI / 100.0));
			byte[] rgb;
			using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb))
			{
				bitmap.SetResolution(DPI, DPI);
				using (Graphics g = Graphics.FromImage(bitmap))
				{
					g.Clear(Color.White);
					g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
					g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
					g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
					g.DrawImage(page.Image, new Rectangle(0, 0, width, height));
				}
				rgb = ToRgb(bitmap);
			}
			return new PdfImagePage
			{
				PixelWidth = width,
				PixelHeight = height,
				// PDF points: 1/72 inch.
				PointWidth = physical.Width * 72.0 / 100.0,
				PointHeight = physical.Height * 72.0 / 100.0,
				Data = Deflate(rgb)
			};
		}

		// Rows of R, G, B bytes, top to bottom, as a PDF DeviceRGB image expects.
		private static byte[] ToRgb(Bitmap bitmap)
		{
			int width = bitmap.Width;
			int height = bitmap.Height;
			BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
			try
			{
				byte[] row = new byte[Math.Abs(data.Stride)];
				byte[] rgb = new byte[width * height * 3];
				for (int y = 0; y < height; y++)
				{
					System.Runtime.InteropServices.Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length);
					int o = y * width * 3;
					for (int x = 0; x < width; x++)
					{
						// GDI+ stores B, G, R.
						rgb[o + x * 3] = row[x * 3 + 2];
						rgb[o + x * 3 + 1] = row[x * 3 + 1];
						rgb[o + x * 3 + 2] = row[x * 3];
					}
				}
				return rgb;
			}
			finally
			{
				bitmap.UnlockBits(data);
			}
		}

		// A zlib stream (what PDF's FlateDecode reads): header, deflate data, Adler-32.
		private static byte[] Deflate(byte[] data)
		{
			using (MemoryStream output = new MemoryStream())
			{
				output.WriteByte(0x78);
				output.WriteByte(0x9C);
				using (DeflateStream deflate = new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true))
				{
					deflate.Write(data, 0, data.Length);
				}
				uint a = 1, b = 0;
				const uint MOD = 65521;
				int i = 0;
				while (i < data.Length)
				{
					int end = Math.Min(i + 5552, data.Length);
					for (; i < end; i++)
					{
						a += data[i];
						b += a;
					}
					a %= MOD;
					b %= MOD;
				}
				uint adler = (b << 16) | a;
				output.WriteByte((byte)(adler >> 24));
				output.WriteByte((byte)(adler >> 16));
				output.WriteByte((byte)(adler >> 8));
				output.WriteByte((byte)adler);
				return output.ToArray();
			}
		}

		// Objects: 1 catalog, 2 page tree, then per page: page, content stream, image.
		private static void WritePdf(List<PdfImagePage> pages, string path)
		{
			string temp = path + "." + System.Diagnostics.Process.GetCurrentProcess().Id + ".tmp";
			try
			{
				using (FileStream file = new FileStream(temp, FileMode.Create, FileAccess.Write))
			{
				List<long> offsets = new List<long>();
				Action<string> text = s =>
				{
					byte[] bytes = Encoding.ASCII.GetBytes(s);
					file.Write(bytes, 0, bytes.Length);
				};
				Action<int> begin = id =>
				{
					while (offsets.Count < id) offsets.Add(0);
					offsets[id - 1] = file.Position;
					text(id + " 0 obj\n");
				};
				text("%PDF-1.4\n");
				// Binary marker comment, so transfer tools treat the file as binary.
				file.Write(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A }, 0, 6);

				int objectCount = 2 + pages.Count * 3;
				begin(1);
				text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
				StringBuilder kids = new StringBuilder();
				for (int i = 0; i < pages.Count; i++)
				{
					kids.Append(3 + i * 3).Append(" 0 R ");
				}
				begin(2);
				text("<< /Type /Pages /Kids [" + kids.ToString().TrimEnd() + "] /Count " + pages.Count + " >>\nendobj\n");
				for (int i = 0; i < pages.Count; i++)
				{
					PdfImagePage page = pages[i];
					int pageId = 3 + i * 3;
					string w = Number(page.PointWidth);
					string h = Number(page.PointHeight);
					begin(pageId);
					text("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + w + " " + h + "] /Resources << /XObject << /Im0 " + (pageId + 2) + " 0 R >> >> /Contents " + (pageId + 1) + " 0 R >>\nendobj\n");
					byte[] content = Encoding.ASCII.GetBytes("q " + w + " 0 0 " + h + " 0 0 cm /Im0 Do Q\n");
					begin(pageId + 1);
					text("<< /Length " + content.Length + " >>\nstream\n");
					file.Write(content, 0, content.Length);
					text("endstream\nendobj\n");
					begin(pageId + 2);
					text("<< /Type /XObject /Subtype /Image /Width " + page.PixelWidth + " /Height " + page.PixelHeight + " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /FlateDecode /Length " + page.Data.Length + " >>\nstream\n");
					file.Write(page.Data, 0, page.Data.Length);
					text("\nendstream\nendobj\n");
				}
				long xref = file.Position;
				text("xref\n0 " + (objectCount + 1) + "\n0000000000 65535 f \n");
				foreach (long offset in offsets)
				{
					text(offset.ToString("D10", CultureInfo.InvariantCulture) + " 00000 n \n");
				}
				text("trailer\n<< /Size " + (objectCount + 1) + " /Root 1 0 R >>\nstartxref\n" + xref.ToString(CultureInfo.InvariantCulture) + "\n%%EOF\n");
				}
				ReplaceFile(temp, path);
			}
			catch
			{
				try
				{
					if (File.Exists(temp))
					{
						File.Delete(temp);
					}
				}
				catch
				{
				}
				throw;
			}
		}

		private static void ReplaceFile(string tempFile, string targetFile)
		{
			int attempt = 0;
			while (true)
			{
				try
				{
					if (File.Exists(targetFile))
					{
						File.Replace(tempFile, targetFile, null);
					}
					else
					{
						File.Move(tempFile, targetFile);
					}
					return;
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
					attempt++;
					if (attempt > 10)
					{
						throw;
					}
					System.Threading.Thread.Sleep(500);
				}
			}
		}

		private static string Number(double value)
		{
			return value.ToString("0.###", CultureInfo.InvariantCulture);
		}

		private class PdfImagePage
		{
			public int PixelWidth;
			public int PixelHeight;
			public double PointWidth;
			public double PointHeight;
			public byte[] Data;
		}
	}
}
