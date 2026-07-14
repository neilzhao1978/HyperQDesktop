using System;

namespace GUIUtils.BSPChart;

public class XAxis : Axis
{
	public XAxis(int parentSize)
		: base(parentSize)
	{
		base.Min = 0f;
		base.Max = 100f;
	}

	public override float Scale(float value)
	{
		return (float)_location + (value - _min) * _scaleFactor;
	}

	public float InvertScale(float value)
	{
		float val = value - (float)_location;
		val = Math.Max(val, 0f);
		return val / _scaleFactor + _min;
	}
}
