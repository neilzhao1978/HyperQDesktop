using System;

namespace Persistence.DataObj;

public class StressTestHistory : BaseDataObject
{
	public static string FIELD_INDEX = "Index";

	public static string FIELD_ABS_REDUCTION = "AbsReduction";

	public static string FIELD_REL_REDUCTION = "RelReduction";

	public static string FIELD_MAX_QRS = "MaxQRS";

	public static string FIELD_MIN_POS_LEADS = "MinPosLeads";

	public static string FIELD_MIN_VALID_LEADS = "MinValidLeads";

	public static string FIELD_ON_SET = "OnSet";

	public static string FIELD_OFF_SET = "OffSet";

	public static string FIELD_POWER_LINE_FILTER = "PowerLineFilter";

	private int _index;

	private float _absReduction;

	private int _relReduction;

	private int _maxQRS;

	private int _minPosLeads;

	private int _minValidLeads;

	private int _onSet;

	private int _offSet;

	private int _powerLineFilter;

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
		}
	}

	public int MinPosLeads
	{
		get
		{
			return _minPosLeads;
		}
		set
		{
			_minPosLeads = value;
		}
	}

	public int MinValidLeads
	{
		get
		{
			return _minValidLeads;
		}
		set
		{
			_minValidLeads = value;
		}
	}

	public int PowerLineFilter
	{
		get
		{
			return _powerLineFilter;
		}
		set
		{
			_powerLineFilter = value;
		}
	}

	public float AbsReduction
	{
		get
		{
			return _absReduction;
		}
		set
		{
			_absReduction = value;
		}
	}

	public int RelReduction
	{
		get
		{
			return _relReduction;
		}
		set
		{
			_relReduction = value;
		}
	}

	public int MaxQRS
	{
		get
		{
			return _maxQRS;
		}
		set
		{
			_maxQRS = value;
		}
	}

	public int OnSet
	{
		get
		{
			return _onSet;
		}
		set
		{
			_onSet = value;
		}
	}

	public int OffSet
	{
		get
		{
			return _offSet;
		}
		set
		{
			_offSet = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new StressTestHistory();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Index");
		_keys.Add("AbsReduction");
		_keys.Add("RelReduction");
		_keys.Add("MaxQRS");
		_keys.Add("MinPosLeads");
		_keys.Add("MinValidLeads");
		_keys.Add("OnSet");
		_keys.Add("OffSet");
		_keys.Add("PowerLineFilter");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Index"] = _index;
		_values["AbsReduction"] = _absReduction;
		_values["RelReduction"] = _relReduction;
		_values["MaxQRS"] = _maxQRS;
		_values["MinPosLeads"] = _minPosLeads;
		_values["MinValidLeads"] = _minValidLeads;
		_values["OnSet"] = _onSet;
		_values["OffSet"] = _offSet;
		_values["PowerLineFilter"] = _powerLineFilter;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object index = _values["Index"];
		if (index != DBNull.Value)
		{
			_index = (int)index;
		}
		object absReduction = _values["AbsReduction"];
		if (absReduction != DBNull.Value)
		{
			_absReduction = (float)absReduction;
		}
		object relReduction = _values["RelReduction"];
		if (relReduction != DBNull.Value)
		{
			_relReduction = (int)relReduction;
		}
		object maxQRS = _values["MaxQRS"];
		if (maxQRS != DBNull.Value)
		{
			_maxQRS = (int)maxQRS;
		}
		object minPosLeads = _values["MinPosLeads"];
		if (minPosLeads != DBNull.Value)
		{
			_minPosLeads = (int)minPosLeads;
		}
		object minValidLeads = _values["MinValidLeads"];
		if (minValidLeads != DBNull.Value)
		{
			_minValidLeads = (int)minValidLeads;
		}
		object onSet = _values["OnSet"];
		if (onSet != DBNull.Value)
		{
			_onSet = (int)onSet;
		}
		object offSet = _values["OffSet"];
		if (offSet != DBNull.Value)
		{
			_offSet = (int)offSet;
		}
		object powerLineFilter = _values["PowerLineFilter"];
		if (powerLineFilter != DBNull.Value)
		{
			_powerLineFilter = (int)powerLineFilter;
		}
	}
}
