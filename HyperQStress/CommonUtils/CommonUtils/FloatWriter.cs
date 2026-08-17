using System.IO;
using System.Text;

namespace CommonUtils
{
	public class FloatWriter
	{
		public static string Get(float[] fs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (float value in fs)
			{
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		public static bool IsAllNaN(float[] fs)
		{
			for (int i = 0; i < fs.Length; i++)
			{
				if (!float.IsNaN(fs[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static int CountNumbers(float[] fs)
		{
			int num = 0;
			for (int i = 0; i < fs.Length; i++)
			{
				if (!float.IsNaN(fs[i]))
				{
					num++;
				}
			}
			return num;
		}

		public static void Write(string filename, float[] fs)
		{
			Write(filename, '|', fs, 1000);
		}

		public static void Write(string filename, float[] fs, int lineBreak)
		{
			Write(filename, '|', fs, lineBreak);
		}

		public static void Write(string filename, char delimiter, float[] fs, int lineBreak)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < fs.Length; i++)
			{
				float f = fs[i];
				string text = (float.IsNaN(f) ? "NaN" : f.ToString());
				stringBuilder.Append(text + delimiter);
				num++;
			}
			File.WriteAllText(filename, stringBuilder.ToString());
		}
	}
}
