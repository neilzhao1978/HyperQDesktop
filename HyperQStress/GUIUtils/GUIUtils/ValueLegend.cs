namespace GUIUtils
{
	public class ValueLegend
	{
		private int _minVal;

		private int _maxVal;

		private double _step;

		private byte[] _rgb = new byte[3];

		private static byte[] COLORS_R = new byte[64]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 16, 32, 48, 64, 80, 96,
			112, 128, 143, 159, 175, 191, 207, 223, 239, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 239, 223, 207, 191,
			175, 159, 143, 128
		};

		private static byte[] COLORS_G = new byte[64]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 16, 32,
			48, 64, 80, 96, 112, 128, 143, 159, 175, 191,
			207, 223, 239, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			239, 223, 207, 191, 175, 159, 143, 128, 112, 96,
			80, 64, 48, 32, 16, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};

		private static byte[] COLORS_B = new byte[64]
		{
			143, 159, 175, 191, 207, 223, 239, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 239, 223, 207, 191, 175, 159,
			143, 128, 112, 96, 80, 64, 48, 32, 16, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};

		public ValueLegend(float min, float max)
		{
			_minVal = (int)min;
			_maxVal = (int)((double)max + 0.5);
			double num = _maxVal - _minVal;
			_step = num / (double)COLORS_R.Length;
		}

		public byte[] GetRGB(float val)
		{
			if (float.IsNaN(val))
			{
				_rgb[0] = COLORS_B[0];
				_rgb[1] = COLORS_G[0];
				_rgb[2] = COLORS_R[0];
			}
			else
			{
				int num = (int)((double)val / _step);
				if (num >= COLORS_R.Length)
				{
					num = COLORS_R.Length - 1;
				}
				if (num < 0)
				{
					num = 0;
				}
				_rgb[0] = COLORS_B[num];
				_rgb[1] = COLORS_G[num];
				_rgb[2] = COLORS_R[num];
			}
			return _rgb;
		}
	}
}
