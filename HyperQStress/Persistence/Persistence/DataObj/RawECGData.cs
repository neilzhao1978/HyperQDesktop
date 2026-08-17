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
			object dataValue = _values["Data"];
			if (dataValue != DBNull.Value)
			{
				_data = (float[])dataValue;
			}
			object pacemakerIndicatorValue = _values["PacemakerIndicator"];
			if (pacemakerIndicatorValue != DBNull.Value)
			{
				_pacemakerIndicator = (short[])pacemakerIndicatorValue;
			}
			object segmentValue = _values["Segment"];
			if (segmentValue != DBNull.Value)
			{
				_segment = (int)segmentValue;
			}
			object startTimeValue = _values["StartTime"];
			if (startTimeValue != DBNull.Value)
			{
				_startTime = (int)startTimeValue;
			}
			object endTimeValue = _values["EndTime"];
			if (endTimeValue != DBNull.Value)
			{
				_endTime = (int)endTimeValue;
			}
			object numOfSamplesValue = _values["NumOfSamples"];
			if (numOfSamplesValue != DBNull.Value)
			{
				_numOfSamples = (int)numOfSamplesValue;
			}
		}
	}
}
