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
			object obj = _values["ValData"];
			if (obj != DBNull.Value)
			{
				_valData = (float[])obj;
			}
			object obj2 = _values["NoiseLevelData"];
			if (obj2 != DBNull.Value)
			{
				_noiseLevelData = (float[])obj2;
			}
			object obj3 = _values["NumOfSamples"];
			if (obj3 != DBNull.Value)
			{
				_numOfSamples = (int)obj3;
			}
			object obj4 = _values["MapDataI"];
			if (obj4 != DBNull.Value)
			{
				_mapDataI = (float[])obj4;
			}
			object obj5 = _values["MapDataII"];
			if (obj5 != DBNull.Value)
			{
				_mapDataII = (float[])obj5;
			}
			object obj6 = _values["MapDataIII"];
			if (obj6 != DBNull.Value)
			{
				_mapDataIII = (float[])obj6;
			}
			object obj7 = _values["MapDataaVR"];
			if (obj7 != DBNull.Value)
			{
				_mapDataaVR = (float[])obj7;
			}
			object obj8 = _values["MapDataaVL"];
			if (obj8 != DBNull.Value)
			{
				_mapDataaVL = (float[])obj8;
			}
			object obj9 = _values["MapDataaVF"];
			if (obj9 != DBNull.Value)
			{
				_mapDataaVF = (float[])obj9;
			}
			object obj10 = _values["MapDataV1"];
			if (obj10 != DBNull.Value)
			{
				_mapDataV1 = (float[])obj10;
			}
			object obj11 = _values["MapDataV2"];
			if (obj11 != DBNull.Value)
			{
				_mapDataV2 = (float[])obj11;
			}
			object obj12 = _values["MapDataV3"];
			if (obj12 != DBNull.Value)
			{
				_mapDataV3 = (float[])obj12;
			}
			object obj13 = _values["MapDataV4"];
			if (obj13 != DBNull.Value)
			{
				_mapDataV4 = (float[])obj13;
			}
			object obj14 = _values["MapDataV5"];
			if (obj14 != DBNull.Value)
			{
				_mapDataV5 = (float[])obj14;
			}
			object obj15 = _values["MapDataV6"];
			if (obj15 != DBNull.Value)
			{
				_mapDataV6 = (float[])obj15;
			}
			object obj16 = _values["MapDataNumSamples"];
			if (obj16 != DBNull.Value)
			{
				_mapDataNumSamples = (int)obj16;
			}
		}
	}
}
