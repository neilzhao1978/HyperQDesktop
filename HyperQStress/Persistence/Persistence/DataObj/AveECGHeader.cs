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
			object singleSamplesValue = _values["SingleSamplesPerBlock"];
			if (singleSamplesValue != DBNull.Value)
			{
				_singleSamplesPerBlock = (int)singleSamplesValue;
			}
			object singlePeakValue = _values["SinglePeakLocation"];
			if (singlePeakValue != DBNull.Value)
			{
				_singlePeakLocation = (int)singlePeakValue;
			}
			object longPeakValue = _values["LongPeakLocation"];
			if (longPeakValue != DBNull.Value)
			{
				_longPeakLocation = (int)longPeakValue;
			}
			object longSamplesValue = _values["LongSamplesPerBlock"];
			if (longSamplesValue != DBNull.Value)
			{
				_longSamplesPerBlock = (int)longSamplesValue;
			}
			object roiPos1Value = _values["ROIPos1"];
			if (roiPos1Value != DBNull.Value)
			{
				_rOIPos1 = (int)roiPos1Value;
			}
			object roiPos2Value = _values["ROIPos2"];
			if (roiPos2Value != DBNull.Value)
			{
				_rOIPos2 = (int)roiPos2Value;
			}
			object restDataValue = _values["RestData"];
			if (restDataValue != DBNull.Value)
			{
				_restData = (float[])restDataValue;
			}
			object restIndexValue = _values["RestIndex"];
			if (restIndexValue != DBNull.Value)
			{
				_restIndex = (int[])restIndexValue;
			}
		}
	}
}
