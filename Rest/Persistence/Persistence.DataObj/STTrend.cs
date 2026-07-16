using System;

namespace Persistence.DataObj;

public class STTrend : TestBased
{
	public static string FIELD_VALDATA = "ValData";

	public static string FIELD_SLOPEDATA = "SlopeData";

	public static string FIELD_STDDATA = "StdData";

	public static string FIELD_TWAVE = "TWave";

	public static string FIELD_NUMOFSAMPLES = "NumOfSamples";

	public static string FIELD_JMEASURE = "JMeasure";

	private float[] _valData;

	private float[] _slopeData;

	private float[] _stdData;

	private short[] _tWave;

	private int _numOfSamples;

	private int _jMeasure;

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

	public float[] SlopeData
	{
		get
		{
			return _slopeData;
		}
		set
		{
			_slopeData = value;
		}
	}

	public float[] StdData
	{
		get
		{
			return _stdData;
		}
		set
		{
			_stdData = value;
		}
	}

	public short[] TWave
	{
		get
		{
			return _tWave;
		}
		set
		{
			_tWave = value;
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

	public int JMeasure
	{
		get
		{
			return _jMeasure;
		}
		set
		{
			_jMeasure = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new STTrend();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("ValData");
		_keys.Add("SlopeData");
		_keys.Add("StdData");
		_keys.Add("TWave");
		_keys.Add("NumOfSamples");
		_keys.Add("JMeasure");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["ValData"] = _valData;
		_values["SlopeData"] = _slopeData;
		_values["StdData"] = _stdData;
		_values["TWave"] = _tWave;
		_values["NumOfSamples"] = _numOfSamples;
		_values["JMeasure"] = _jMeasure;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object valData = _values["ValData"];
		if (valData != DBNull.Value)
		{
			_valData = (float[])valData;
		}
		object slopeData = _values["SlopeData"];
		if (slopeData != DBNull.Value)
		{
			_slopeData = (float[])slopeData;
		}
		object stdData = _values["StdData"];
		if (stdData != DBNull.Value)
		{
			_stdData = (float[])stdData;
		}
		object tWave = _values["TWave"];
		if (tWave != DBNull.Value)
		{
			_tWave = (short[])tWave;
		}
		object numOfSamples = _values["NumOfSamples"];
		if (numOfSamples != DBNull.Value)
		{
			_numOfSamples = (int)numOfSamples;
		}
		object jMeasure = _values["JMeasure"];
		if (jMeasure != DBNull.Value)
		{
			_jMeasure = (int)jMeasure;
		}
	}
}
