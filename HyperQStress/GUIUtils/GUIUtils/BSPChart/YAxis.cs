namespace GUIUtils.BSPChart
{
	public class YAxis : Axis
	{
		public YAxis(int parentSize)
			: base(parentSize)
		{
			base.Min = 0f;
			base.Max = 40f;
		}

		public override float Scale(float value)
		{
			return (float)(base.Size + _location) - (value - _min) * _scaleFactor;
		}
	}
}
