using System;

namespace Persistence.DataObj;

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
		object singleSamplesPerBlock = _values["SingleSamplesPerBlock"];
		if (singleSamplesPerBlock != DBNull.Value)
		{
			_singleSamplesPerBlock = (int)singleSamplesPerBlock;
		}
		object singlePeakLocation = _values["SinglePeakLocation"];
		if (singlePeakLocation != DBNull.Value)
		{
			_singlePeakLocation = (int)singlePeakLocation;
		}
		object longPeakLocation = _values["LongPeakLocation"];
		if (longPeakLocation != DBNull.Value)
		{
			_longPeakLocation = (int)longPeakLocation;
		}
		object longSamplesPerBlock = _values["LongSamplesPerBlock"];
		if (longSamplesPerBlock != DBNull.Value)
		{
			_longSamplesPerBlock = (int)longSamplesPerBlock;
		}
		object rOIPos1 = _values["ROIPos1"];
		if (rOIPos1 != DBNull.Value)
		{
			_rOIPos1 = (int)rOIPos1;
		}
		object rOIPos2 = _values["ROIPos2"];
		if (rOIPos2 != DBNull.Value)
		{
			_rOIPos2 = (int)rOIPos2;
		}
		object restData = _values["RestData"];
		if (restData != DBNull.Value)
		{
			_restData = (float[])restData;
		}
		object restIndex = _values["RestIndex"];
		if (restIndex != DBNull.Value)
		{
			_restIndex = (int[])restIndex;
		}
	}
}
