using System.IO;
using System.Text;

namespace CommonUtils
{
	public class FloatWriter
	{
		public static string Get(float[] fs)
		{
			StringBuilder valuesBuilder = new StringBuilder();
			foreach (float floatValue in fs)
			{
				valuesBuilder.Append(floatValue);
			}
			return valuesBuilder.ToString();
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
			int numberCount = 0;
			for (int i = 0; i < fs.Length; i++)
			{
				if (!float.IsNaN(fs[i]))
				{
					numberCount++;
				}
			}
			return numberCount;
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
			StringBuilder contentBuilder = new StringBuilder();
			int valueCount = 0;
			for (int i = 0; i < fs.Length; i++)
			{
				float floatValue = fs[i];
				string valueText = (float.IsNaN(floatValue) ? "NaN" : floatValue.ToString());
				contentBuilder.Append(valueText + delimiter);
				valueCount++;
			}
			File.WriteAllText(filename, contentBuilder.ToString());
		}
	}
}
