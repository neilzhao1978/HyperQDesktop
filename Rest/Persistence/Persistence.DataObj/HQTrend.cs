using System;

namespace Persistence.DataObj;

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
		object valData = _values["ValData"];
		if (valData != DBNull.Value)
		{
			_valData = (float[])valData;
		}
		object noiseLevelData = _values["NoiseLevelData"];
		if (noiseLevelData != DBNull.Value)
		{
			_noiseLevelData = (float[])noiseLevelData;
		}
		object numOfSamples = _values["NumOfSamples"];
		if (numOfSamples != DBNull.Value)
		{
			_numOfSamples = (int)numOfSamples;
		}
		object mapDataI = _values["MapDataI"];
		if (mapDataI != DBNull.Value)
		{
			_mapDataI = (float[])mapDataI;
		}
		object mapDataII = _values["MapDataII"];
		if (mapDataII != DBNull.Value)
		{
			_mapDataII = (float[])mapDataII;
		}
		object mapDataIII = _values["MapDataIII"];
		if (mapDataIII != DBNull.Value)
		{
			_mapDataIII = (float[])mapDataIII;
		}
		object mapDataaVR = _values["MapDataaVR"];
		if (mapDataaVR != DBNull.Value)
		{
			_mapDataaVR = (float[])mapDataaVR;
		}
		object mapDataaVL = _values["MapDataaVL"];
		if (mapDataaVL != DBNull.Value)
		{
			_mapDataaVL = (float[])mapDataaVL;
		}
		object mapDataaVF = _values["MapDataaVF"];
		if (mapDataaVF != DBNull.Value)
		{
			_mapDataaVF = (float[])mapDataaVF;
		}
		object mapDataV1 = _values["MapDataV1"];
		if (mapDataV1 != DBNull.Value)
		{
			_mapDataV1 = (float[])mapDataV1;
		}
		object mapDataV2 = _values["MapDataV2"];
		if (mapDataV2 != DBNull.Value)
		{
			_mapDataV2 = (float[])mapDataV2;
		}
		object mapDataV3 = _values["MapDataV3"];
		if (mapDataV3 != DBNull.Value)
		{
			_mapDataV3 = (float[])mapDataV3;
		}
		object mapDataV4 = _values["MapDataV4"];
		if (mapDataV4 != DBNull.Value)
		{
			_mapDataV4 = (float[])mapDataV4;
		}
		object mapDataV5 = _values["MapDataV5"];
		if (mapDataV5 != DBNull.Value)
		{
			_mapDataV5 = (float[])mapDataV5;
		}
		object mapDataV6 = _values["MapDataV6"];
		if (mapDataV6 != DBNull.Value)
		{
			_mapDataV6 = (float[])mapDataV6;
		}
		object mapDataNumSamples = _values["MapDataNumSamples"];
		if (mapDataNumSamples != DBNull.Value)
		{
			_mapDataNumSamples = (int)mapDataNumSamples;
		}
	}
}
