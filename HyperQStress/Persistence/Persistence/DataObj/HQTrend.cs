using System;

namespace Persistence.DataObj
{
	public class HQTrend : TestBased
	{
		public static string FIELD_VALDATA = "ValData";
		public static string FIELD_NOISELEVELDATA = "NoiseLevelData";
		public static string FIELD_NUMOFSAMPLES = "NumOfSamples";
		public static string FIELD_MAPDATAI = "MapDataI";
		public static string FIELD_MAPDATAII = "MapDataII";
		public static string FIELD_MAPDATAIII = "MapDataIII";
		public static string FIELD_MAPDATAAVR = "MapDataaVR";
		public static string FIELD_MAPDATAAVL = "MapDataaVL";
		public static string FIELD_MAPDATAAVF = "MapDataaVF";
		public static string FIELD_MAPDATAV1 = "MapDataV1";
		public static string FIELD_MAPDATAV2 = "MapDataV2";
		public static string FIELD_MAPDATAV3 = "MapDataV3";
		public static string FIELD_MAPDATAV4 = "MapDataV4";
		public static string FIELD_MAPDATAV5 = "MapDataV5";
		public static string FIELD_MAPDATAV6 = "MapDataV6";
		public static string FIELD_MAPDATANUMSAMPLES = "MapDataNumSamples";
		private float[] _valData;
		private float[] _noiseLevelData;
		private int _numOfSamples;
		private float[] _mapDataI;
		private float[] _mapDataII;
		private float[] _mapDataIII;
		private float[] _mapDataaVR;
		private float[] _mapDataaVL;
		private float[] _mapDataaVF;
		private float[] _mapDataV1;
		private float[] _mapDataV2;
		private float[] _mapDataV3;
		private float[] _mapDataV4;
		private float[] _mapDataV5;
		private float[] _mapDataV6;
		private int _mapDataNumSamples;

		public float[] ValData
		{
			get
			{
				return _valData;
			}
			set
			{
				_valData = value;
			}
		}

		public float[] NoiseLevelData
		{
			get
			{
				return _noiseLevelData;
			}
			set
			{
				_noiseLevelData = value;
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

		public float[] MapDataI
		{
			get
			{
				return _mapDataI;
			}
			set
			{
				_mapDataI = value;
			}
		}

		public float[] MapDataII
		{
			get
			{
				return _mapDataII;
			}
			set
			{
				_mapDataII = value;
			}
		}

		public float[] MapDataIII
		{
			get
			{
				return _mapDataIII;
			}
			set
			{
				_mapDataIII = value;
			}
		}

		public float[] MapDataaVR
		{
			get
			{
				return _mapDataaVR;
			}
			set
			{
				_mapDataaVR = value;
			}
		}

		public float[] MapDataaVL
		{
			get
			{
				return _mapDataaVL;
			}
			set
			{
				_mapDataaVL = value;
			}
		}

		public float[] MapDataaVF
		{
			get
			{
				return _mapDataaVF;
			}
			set
			{
				_mapDataaVF = value;
			}
		}

		public float[] MapDataV1
		{
			get
			{
				return _mapDataV1;
			}
			set
			{
				_mapDataV1 = value;
			}
		}

		public float[] MapDataV2
		{
			get
			{
				return _mapDataV2;
			}
			set
			{
				_mapDataV2 = value;
			}
		}

		public float[] MapDataV3
		{
			get
			{
				return _mapDataV3;
			}
			set
			{
				_mapDataV3 = value;
			}
		}

		public float[] MapDataV4
		{
			get
			{
				return _mapDataV4;
			}
			set
			{
				_mapDataV4 = value;
			}
		}

		public float[] MapDataV5
		{
			get
			{
				return _mapDataV5;
			}
			set
			{
				_mapDataV5 = value;
			}
		}

		public float[] MapDataV6
		{
			get
			{
				return _mapDataV6;
			}
			set
			{
				_mapDataV6 = value;
			}
		}

		public int MapDataNumSamples
		{
			get
			{
				return _mapDataNumSamples;
			}
			set
			{
				_mapDataNumSamples = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new HQTrend();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("ValData");
			_keys.Add("NoiseLevelData");
			_keys.Add("NumOfSamples");
			_keys.Add("MapDataI");
			_keys.Add("MapDataII");
			_keys.Add("MapDataIII");
			_keys.Add("MapDataaVR");
			_keys.Add("MapDataaVL");
			_keys.Add("MapDataaVF");
			_keys.Add("MapDataV1");
			_keys.Add("MapDataV2");
			_keys.Add("MapDataV3");
			_keys.Add("MapDataV4");
			_keys.Add("MapDataV5");
			_keys.Add("MapDataV6");
			_keys.Add("MapDataNumSamples");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["ValData"] = _valData;
			_values["NoiseLevelData"] = _noiseLevelData;
			_values["NumOfSamples"] = _numOfSamples;
			_values["MapDataI"] = _mapDataI;
			_values["MapDataII"] = _mapDataII;
			_values["MapDataIII"] = _mapDataIII;
			_values["MapDataaVR"] = _mapDataaVR;
			_values["MapDataaVL"] = _mapDataaVL;
			_values["MapDataaVF"] = _mapDataaVF;
			_values["MapDataV1"] = _mapDataV1;
			_values["MapDataV2"] = _mapDataV2;
			_values["MapDataV3"] = _mapDataV3;
			_values["MapDataV4"] = _mapDataV4;
			_values["MapDataV5"] = _mapDataV5;
			_values["MapDataV6"] = _mapDataV6;
			_values["MapDataNumSamples"] = _mapDataNumSamples;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object valDataValue = _values["ValData"];
			if (valDataValue != DBNull.Value)
			{
				_valData = (float[])valDataValue;
			}
			object noiseLevelDataValue = _values["NoiseLevelData"];
			if (noiseLevelDataValue != DBNull.Value)
			{
				_noiseLevelData = (float[])noiseLevelDataValue;
			}
			object numOfSamplesValue = _values["NumOfSamples"];
			if (numOfSamplesValue != DBNull.Value)
			{
				_numOfSamples = (int)numOfSamplesValue;
			}
			object mapDataIValue = _values["MapDataI"];
			if (mapDataIValue != DBNull.Value)
			{
				_mapDataI = (float[])mapDataIValue;
			}
			object mapDataIIValue = _values["MapDataII"];
			if (mapDataIIValue != DBNull.Value)
			{
				_mapDataII = (float[])mapDataIIValue;
			}
			object mapDataIIIValue = _values["MapDataIII"];
			if (mapDataIIIValue != DBNull.Value)
			{
				_mapDataIII = (float[])mapDataIIIValue;
			}
			object mapDataaVRValue = _values["MapDataaVR"];
			if (mapDataaVRValue != DBNull.Value)
			{
				_mapDataaVR = (float[])mapDataaVRValue;
			}
			object mapDataaVLValue = _values["MapDataaVL"];
			if (mapDataaVLValue != DBNull.Value)
			{
				_mapDataaVL = (float[])mapDataaVLValue;
			}
			object mapDataaVFValue = _values["MapDataaVF"];
			if (mapDataaVFValue != DBNull.Value)
			{
				_mapDataaVF = (float[])mapDataaVFValue;
			}
			object mapDataV1Value = _values["MapDataV1"];
			if (mapDataV1Value != DBNull.Value)
			{
				_mapDataV1 = (float[])mapDataV1Value;
			}
			object mapDataV2Value = _values["MapDataV2"];
			if (mapDataV2Value != DBNull.Value)
			{
				_mapDataV2 = (float[])mapDataV2Value;
			}
			object mapDataV3Value = _values["MapDataV3"];
			if (mapDataV3Value != DBNull.Value)
			{
				_mapDataV3 = (float[])mapDataV3Value;
			}
			object mapDataV4Value = _values["MapDataV4"];
			if (mapDataV4Value != DBNull.Value)
			{
				_mapDataV4 = (float[])mapDataV4Value;
			}
			object mapDataV5Value = _values["MapDataV5"];
			if (mapDataV5Value != DBNull.Value)
			{
				_mapDataV5 = (float[])mapDataV5Value;
			}
			object mapDataV6Value = _values["MapDataV6"];
			if (mapDataV6Value != DBNull.Value)
			{
				_mapDataV6 = (float[])mapDataV6Value;
			}
			object mapDataNumSamplesValue = _values["MapDataNumSamples"];
			if (mapDataNumSamplesValue != DBNull.Value)
			{
				_mapDataNumSamples = (int)mapDataNumSamplesValue;
			}
		}
	}
}
