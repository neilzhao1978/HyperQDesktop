using System;

namespace Persistence.DataObj
{
	public class AveECGHeader : TestBased
	{
		public static string FIELD_SINGLESAMPLESPERBLOCK = "SingleSamplesPerBlock";

		public static string FIELD_SINGLEPEAKLOCATION = "SinglePeakLocation";

		public static string FIELD_LONGPEAKLOCATION = "LongPeakLocation";

		public static string FIELD_LONGSAMPLESPERBLOCK = "LongSamplesPerBlock";

		public static string FIELD_ROIPOS1 = "ROIPos1";

		public static string FIELD_ROIPOS2 = "ROIPos2";

		public static string FIELD_RESTDATA = "RestData";

		public static string FIELD_RESTINDEX = "RestIndex";

		private int _singleSamplesPerBlock;

		private int _singlePeakLocation;

		private int _longPeakLocation;

		private int _longSamplesPerBlock;

		private int _rOIPos1;

		private int _rOIPos2;

		private float[] _restData;

		private int[] _restIndex;

		public int SingleSamplesPerBlock
		{
			get
			{
				return _singleSamplesPerBlock;
			}
			set
			{
				_singleSamplesPerBlock = value;
			}
		}

		public int SinglePeakLocation
		{
			get
			{
				return _singlePeakLocation;
			}
			set
			{
				_singlePeakLocation = value;
			}
		}

		public int LongPeakLocation
		{
			get
			{
				return _longPeakLocation;
			}
			set
			{
				_longPeakLocation = value;
			}
		}

		public int LongSamplesPerBlock
		{
			get
			{
				return _longSamplesPerBlock;
			}
			set
			{
				_longSamplesPerBlock = value;
			}
		}

		public int ROIPos1
		{
			get
			{
				return _rOIPos1;
			}
			set
			{
				_rOIPos1 = value;
			}
		}

		public int ROIPos2
		{
			get
			{
				return _rOIPos2;
			}
			set
			{
				_rOIPos2 = value;
			}
		}

		public float[] RestData
		{
			get
			{
				return _restData;
			}
			set
			{
				_restData = value;
			}
		}

		public int[] RestIndex
		{
			get
			{
				return _restIndex;
			}
			set
			{
				_restIndex = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new AveECGHeader();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("SingleSamplesPerBlock");
			_keys.Add("SinglePeakLocation");
			_keys.Add("LongPeakLocation");
			_keys.Add("LongSamplesPerBlock");
			_keys.Add("ROIPos1");
			_keys.Add("ROIPos2");
			_keys.Add("RestData");
			_keys.Add("RestIndex");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["SingleSamplesPerBlock"] = _singleSamplesPerBlock;
			_values["SinglePeakLocation"] = _singlePeakLocation;
			_values["LongPeakLocation"] = _longPeakLocation;
			_values["LongSamplesPerBlock"] = _longSamplesPerBlock;
			_values["ROIPos1"] = _rOIPos1;
			_values["ROIPos2"] = _rOIPos2;
			_values["RestData"] = _restData;
			_values["RestIndex"] = _restIndex;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["SingleSamplesPerBlock"];
			if (obj != DBNull.Value)
			{
				_singleSamplesPerBlock = (int)obj;
			}
			object obj2 = _values["SinglePeakLocation"];
			if (obj2 != DBNull.Value)
			{
				_singlePeakLocation = (int)obj2;
			}
			object obj3 = _values["LongPeakLocation"];
			if (obj3 != DBNull.Value)
			{
				_longPeakLocation = (int)obj3;
			}
			object obj4 = _values["LongSamplesPerBlock"];
			if (obj4 != DBNull.Value)
			{
				_longSamplesPerBlock = (int)obj4;
			}
			object obj5 = _values["ROIPos1"];
			if (obj5 != DBNull.Value)
			{
				_rOIPos1 = (int)obj5;
			}
			object obj6 = _values["ROIPos2"];
			if (obj6 != DBNull.Value)
			{
				_rOIPos2 = (int)obj6;
			}
			object obj7 = _values["RestData"];
			if (obj7 != DBNull.Value)
			{
				_restData = (float[])obj7;
			}
			object obj8 = _values["RestIndex"];
			if (obj8 != DBNull.Value)
			{
				_restIndex = (int[])obj8;
			}
		}
	}
}
