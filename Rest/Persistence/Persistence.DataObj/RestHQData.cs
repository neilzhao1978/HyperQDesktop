using System;

namespace Persistence.DataObj;

public class RestHQData : TestBased
{
	public static string FIELD_ECGHFDATA = "ECGHFData";

	public static string FIELD_ENVELOPEDATA = "EnvelopeData";

	public static string FIELD_RAZDATA = "RAZData";

	public static string FIELD_NUMOFSAMPLES = "NumOfSamples";

	public static string FIELD_ICMIRELDATA = "ICMIRelData";

	public static string FIELD_ICMIABSDATA = "ICMIAbsData";

	public static string FIELD_ICMINOISEDATA = "ICMINoiseData";

	public static string FIELD_ICMIMINNOISEINDX = "ICMIMinNoiseIndx";

	public static string FIELD_ICMICLASSTYPE = "ICMIClassType";

	public static string FIELD_ICMIDIAGCODE = "ICMIDiagCode";

	private float[] _eCGHFData;

	private float[] _envelopeData;

	private float[] _rAZData;

	private int _numOfSamples;

	private float[] _iCMIRelData;

	private float[] _iCMIAbsData;

	private float[] _iCMINoiseData;

	private int[] _iCMIMinNoiseIndx;

	private int[] _iCMIClassType;

	private int _iCMIDiagCode;

	public float[] ECGHFData
	{
		get
		{
			return _eCGHFData;
		}
		set
		{
			_eCGHFData = value;
		}
	}

	public float[] EnvelopeData
	{
		get
		{
			return _envelopeData;
		}
		set
		{
			_envelopeData = value;
		}
	}

	public float[] RAZData
	{
		get
		{
			return _rAZData;
		}
		set
		{
			_rAZData = value;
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

	public float[] ICMIRelData
	{
		get
		{
			return _iCMIRelData;
		}
		set
		{
			_iCMIRelData = value;
		}
	}

	public float[] ICMIAbsData
	{
		get
		{
			return _iCMIAbsData;
		}
		set
		{
			_iCMIAbsData = value;
		}
	}

	public float[] ICMINoiseData
	{
		get
		{
			return _iCMINoiseData;
		}
		set
		{
			_iCMINoiseData = value;
		}
	}

	public int[] ICMIMinNoiseIndx
	{
		get
		{
			return _iCMIMinNoiseIndx;
		}
		set
		{
			_iCMIMinNoiseIndx = value;
		}
	}

	public int[] ICMIClassType
	{
		get
		{
			return _iCMIClassType;
		}
		set
		{
			_iCMIClassType = value;
		}
	}

	public int ICMIDiagCode
	{
		get
		{
			return _iCMIDiagCode;
		}
		set
		{
			_iCMIDiagCode = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new RestHQData();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("ECGHFData");
		_keys.Add("EnvelopeData");
		_keys.Add("RAZData");
		_keys.Add("NumOfSamples");
		_keys.Add("ICMIRelData");
		_keys.Add("ICMIAbsData");
		_keys.Add("ICMINoiseData");
		_keys.Add("ICMIMinNoiseIndx");
		_keys.Add("ICMIClassType");
		_keys.Add("ICMIDiagCode");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["ECGHFData"] = _eCGHFData;
		_values["EnvelopeData"] = _envelopeData;
		_values["RAZData"] = _rAZData;
		_values["NumOfSamples"] = _numOfSamples;
		_values["ICMIRelData"] = _iCMIRelData;
		_values["ICMIAbsData"] = _iCMIAbsData;
		_values["ICMINoiseData"] = _iCMINoiseData;
		_values["ICMIMinNoiseIndx"] = _iCMIMinNoiseIndx;
		_values["ICMIClassType"] = _iCMIClassType;
		_values["ICMIDiagCode"] = _iCMIDiagCode;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object eCGHFData = _values["ECGHFData"];
		if (eCGHFData != DBNull.Value)
		{
			_eCGHFData = (float[])eCGHFData;
		}
		object envelopeData = _values["EnvelopeData"];
		if (envelopeData != DBNull.Value)
		{
			_envelopeData = (float[])envelopeData;
		}
		object rAZData = _values["RAZData"];
		if (rAZData != DBNull.Value)
		{
			_rAZData = (float[])rAZData;
		}
		object numOfSamples = _values["NumOfSamples"];
		if (numOfSamples != DBNull.Value)
		{
			_numOfSamples = (int)numOfSamples;
		}
		object iCMIRelData = _values["ICMIRelData"];
		if (iCMIRelData != DBNull.Value)
		{
			_iCMIRelData = (float[])iCMIRelData;
		}
		object iCMIAbsData = _values["ICMIAbsData"];
		if (iCMIAbsData != DBNull.Value)
		{
			_iCMIAbsData = (float[])iCMIAbsData;
		}
		object iCMINoiseData = _values["ICMINoiseData"];
		if (iCMINoiseData != DBNull.Value)
		{
			_iCMINoiseData = (float[])iCMINoiseData;
		}
		object iCMIMinNoiseIndx = _values["ICMIMinNoiseIndx"];
		if (iCMIMinNoiseIndx != DBNull.Value)
		{
			_iCMIMinNoiseIndx = (int[])iCMIMinNoiseIndx;
		}
		object iCMIClassType = _values["ICMIClassType"];
		if (iCMIClassType != DBNull.Value)
		{
			_iCMIClassType = (int[])iCMIClassType;
		}
		object iCMIDiagCode = _values["ICMIDiagCode"];
		if (iCMIDiagCode != DBNull.Value)
		{
			_iCMIDiagCode = (int)iCMIDiagCode;
		}
	}
}
