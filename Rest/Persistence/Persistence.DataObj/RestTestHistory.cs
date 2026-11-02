using System;

namespace Persistence.DataObj;

public class RestTestHistory : BaseDataObject
{
	public static string FIELD_INDEX = "Index";

	public static string FIELD_RAZTHRESHLOD = "RazThreshlod";

	public static string FIELD_MINPOSITIVELEADS = "minPositiveLeads";

	public static string FIELD_MAXQRS = "maxQRS";

	public static string FIELD_POWERLINE = "PowerLine";

	private int _index;

	private float _razThreshold;

	private int _minPositiveLeads;

	private int _maxQRS;

	private int _powerLine;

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

	public float RazThreshold
	{
		get
		{
			return _razThreshold;
		}
		set
		{
			_razThreshold = value;
		}
	}

	public int MinPositiveLeads
	{
		get
		{
			return _minPositiveLeads;
		}
		set
		{
			_minPositiveLeads = value;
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

	public int PowerLine
	{
		get
		{
			return _powerLine;
		}
		set
		{
			_powerLine = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new RestTestHistory();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Index");
		_keys.Add("RazThreshlod");
		_keys.Add("minPositiveLeads");
		_keys.Add("maxQRS");
		_keys.Add("PowerLine");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Index"] = _index;
		_values["RazThreshlod"] = _razThreshold;
		_values["minPositiveLeads"] = _minPositiveLeads;
		_values["maxQRS"] = _maxQRS;
		_values["PowerLine"] = _powerLine;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object index = _values["Index"];
		if (index != DBNull.Value)
		{
			_index = (int)index;
		}
		object razThreshlod = _values["RazThreshlod"];
		if (razThreshlod != DBNull.Value)
		{
			_razThreshold = (float)razThreshlod;
		}
		object minPositiveLeads = _values["minPositiveLeads"];
		if (minPositiveLeads != DBNull.Value)
		{
			_minPositiveLeads = (int)minPositiveLeads;
		}
		object maxQRS = _values["maxQRS"];
		if (maxQRS != DBNull.Value)
		{
			_maxQRS = (int)maxQRS;
		}
		object powerLine = _values["PowerLine"];
		if (powerLine != DBNull.Value)
		{
			_powerLine = (int)powerLine;
		}
	}
}
