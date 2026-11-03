using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HyperQAnalysisRest.Printouts
{
	/// <summary>
	/// Lays out the summary page's patient block as a table, like the main window's patient
	/// panel: rows of caption/value label pairs, every row sharing the same column boundaries.
	/// PrintForm draws a label as plain text at its location, whatever the label's size, so only
	/// locations are set; the column widths come from the measured texts, and the spare width is
	/// shared out evenly. A row with a single pair (检查结果) runs across the whole width and does
	/// not count towards the columns. The same file is in the Stress analyzer.
	/// </summary>
	internal static class InfoGrid
	{
		private const float CAPTION_GAP = 4f;
		private const float COLUMN_GAP = 16f;
		private const float MIN_VALUE_WIDTH = 40f;
		private const string COLON = "：";

		/// <summary>
		/// Keeps the value's column at least as wide as <paramref name="characters"/> digits,
		/// whatever the label holds now: for values whose length is not known when the page
		/// is laid out (门诊号, 住院号, 病床号 come from the HIS / ENS).
		/// </summary>
		public static void Reserve(Label value, int characters)
		{
			value.Tag = new string('8', characters);
		}

		/// <summary>"年龄: " and "医院名称" both become "年龄：" / "医院名称：".</summary>
		public static string Caption(string text)
		{
			string caption = (text ?? string.Empty).Trim().TrimEnd(':', '：').Trim();
			return (caption.Length > 0) ? (caption + COLON) : string.Empty;
		}

		/// <param name="rows">Each row: caption, value, caption, value, ...</param>
		public static void Arrange(int left, int right, int top, int rowHeight, params Label[][] rows)
		{
			int columns = Math.Max(1, rows.Where((Label[] row) => row.Length > 2).Select((Label[] row) => row.Length / 2).DefaultIfEmpty(1).Max());
			float[] captionWidths = new float[columns];
			float[] valueWidths = Enumerable.Repeat(MIN_VALUE_WIDTH, columns).ToArray();
			using (Bitmap bitmap = new Bitmap(1, 1))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					foreach (Label[] row in rows)
					{
						for (int i = 0; i < row.Length / 2 && i < columns; i++)
						{
							captionWidths[i] = Math.Max(captionWidths[i], Measure(graphics, row[i * 2]));
							if (row.Length > 2)
							{
								valueWidths[i] = Math.Max(valueWidths[i], Measure(graphics, row[i * 2 + 1]));
							}
						}
					}
				}
			}
			float[] columnWidths = new float[columns];
			for (int j = 0; j < columns; j++)
			{
				columnWidths[j] = captionWidths[j] + CAPTION_GAP + valueWidths[j] + COLUMN_GAP;
			}
			float spare = (float)(right - left) - columnWidths.Sum();
			for (int k = 0; k < columns; k++)
			{
				columnWidths[k] += spare / (float)columns;
			}
			int y = top;
			foreach (Label[] row in rows)
			{
				float x = left;
				for (int l = 0; l < row.Length / 2 && l < columns; l++)
				{
					row[l * 2].Location = new Point((int)x, y);
					row[l * 2 + 1].Location = new Point((int)(x + captionWidths[l] + CAPTION_GAP), y);
					x += columnWidths[l];
				}
				y += rowHeight;
			}
		}

		// In the printer's units (1/100 inch), which is what the label locations are drawn in;
		// at least the width Reserve asked for.
		private static float Measure(Graphics graphics, Label label)
		{
			float width = MeasureText(graphics, label.Text, label.Font);
			if (label.Tag is string reserved)
			{
				width = Math.Max(width, MeasureText(graphics, reserved, label.Font));
			}
			return width;
		}

		private static float MeasureText(Graphics graphics, string text, Font font)
		{
			if (string.IsNullOrEmpty(text))
			{
				return 0f;
			}
			return graphics.MeasureString(text, font).Width * 100f / graphics.DpiX;
		}
	}
}
