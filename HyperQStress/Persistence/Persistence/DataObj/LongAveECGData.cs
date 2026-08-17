using System;

namespace Persistence.DataObj
{
	public class LongAveECGData : TestBased
	{
		public static string FIELD_SEGMENT = "Segment";

		public static string FIELD_DATA = "Data";

		private int _segment;

		private float[] _data;

		public int Segment
		{
			get
			{
				return _segment;
			}
			set
			{
				_segment = value;
			}
		}

		public float[] Data
		{
			get
			{
				return _data;
			}
			set
			{
				_data = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new LongAveECGData();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Segment");
			_keys.Add("Data");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Segment"] = _segment;
			_values["Data"] = _data;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Segment"];
			if (obj != DBNull.Value)
			{
				_segment = (int)obj;
			}
			object obj2 = _values["Data"];
			if (obj2 != DBNull.Value)
			{
				_data = (float[])obj2;
			}
		}
	}
}
