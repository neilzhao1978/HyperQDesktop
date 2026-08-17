using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace HyperQAnalysis.Utils
{
	public static class ControlExtensions
	{
		public static T Clone<T>(this T controlToClone) where T : Control
		{
			PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
			T val = Activator.CreateInstance<T>();
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (propertyInfo.CanWrite && propertyInfo.Name != "WindowTarget")
				{
					propertyInfo.SetValue(val, propertyInfo.GetValue(controlToClone, null), null);
				}
			}
			return val;
		}

		public static Label CopyLabel(this Label label)
		{
			return new Label
			{
				Location = label.Location,
				Width = label.Width,
				Height = label.Height,
				Margin = label.Margin,
				Text = label.Text
			};
		}

		public static void TruncateText(this Label label)
		{
			if (label.Overflows())
			{
				label.Text += "...";
				while (label.Overflows())
				{
					label.Text = label.Text.Remove(label.Text.Length - 4, 1);
				}
			}
		}

		public static bool Overflows(this Label label)
		{
			return label.Width < TextRenderer.MeasureText(label.Text, new Font(label.Font.FontFamily, label.Font.Size, label.Font.Style)).Width;
		}
	}
}
