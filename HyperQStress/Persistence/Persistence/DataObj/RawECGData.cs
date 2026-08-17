using System;

namespace Persistence.DataObj
{
	public class RawECGData : TestBased
	{
		public static string FIELD_DATA = "Data";

		public static string FIELD_PACEMAKERINDICATOR = "PacemakerIndicator";

		public static string FIELD_SEGMENT = "Segment";

		public static string FIELD_STARTTIME = "StartTime";

		public static string FIELD_ENDTIME = "EndTime";

		public static string FIELD_NUMOFSAMPLES = "NumOfSamples";

		private float[] _data;

		private short[] _pacemakerIndicator;

		private int _segment;

		private int _startTime;

		private int _endTime;

		private int _numOfSamples;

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

		public short[] PacemakerIndicator
		{
			get
			{
				return _pacemakerIndicator;
			}
			set
			{
				_pacemakerIndicator = value;
			}
		}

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

		public int StartTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				_startTime = value;
			}
		}

		public int EndTime
		{
			get
			{
				return _endTime;
			}
			set
			{
				_endTime = value;
			}
		}

		public int NumOfSamples
		{
			get
			{
				return _numOfSamples;
			}
			set
			{
				_numOfSamples = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new RawECGData();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Data");
			_keys.Add("PacemakerIndicator");
			_keys.Add("Segment");
			_keys.Add("StartTime");
			_keys.Add("EndTime");
			_keys.Add("NumOfSamples");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Data"] = _data;
			_values["PacemakerIndicator"] = _pacemakerIndicator;
			_values["Segment"] = _segment;
			_values["StartTime"] = _startTime;
			_values["EndTime"] = _endTime;
			_values["NumOfSamples"] = _numOfSamples;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Data"];
			if (obj != DBNull.Value)
			{
				_data = (float[])obj;
			}
			object obj2 = _values["PacemakerIndicator"];
			if (obj2 != DBNull.Value)
			{
				_pacemakerIndicator = (short[])obj2;
			}
			object obj3 = _values["Segment"];
			if (obj3 != DBNull.Value)
			{
				_segment = (int)obj3;
			}
			object obj4 = _values["StartTime"];
			if (obj4 != DBNull.Value)
			{
				_startTime = (int)obj4;
			}
			object obj5 = _values["EndTime"];
			if (obj5 != DBNull.Value)
			{
				_endTime = (int)obj5;
			}
			object obj6 = _values["NumOfSamples"];
			if (obj6 != DBNull.Value)
			{
				_numOfSamples = (int)obj6;
			}
		}
	}
}
