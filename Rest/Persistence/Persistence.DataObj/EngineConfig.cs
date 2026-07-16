using System;

namespace Persistence.DataObj;

public class EngineConfig : BaseDataObject
{
	public static string FIELD_CONFIGID = "ConfigID";

	public static string FIELD_OPTIONNAME = "OptionName";

	public static string FIELD_OPTIONVALUE = "OptionValue";

	private int _configID;

	private string _optionName;

	private float _optionValue;

	public int ConfigID
	{
		get
		{
			return _configID;
		}
		set
		{
			_configID = value;
		}
	}

	public string OptionName
	{
		get
		{
			return _optionName;
		}
		set
		{
			_optionName = value;
		}
	}

	public float OptionValue
	{
		get
		{
			return _optionValue;
		}
		set
		{
			_optionValue = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new EngineConfig();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("ConfigID");
		_keys.Add("OptionName");
		_keys.Add("OptionValue");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["ConfigID"] = _configID;
		_values["OptionName"] = _optionName;
		_values["OptionValue"] = _optionValue;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object configID = _values["ConfigID"];
		if (configID != DBNull.Value)
		{
			_configID = (int)configID;
		}
		object optionName = _values["OptionName"];
		if (optionName != DBNull.Value)
		{
			_optionName = (string)optionName;
		}
		object optionValue = _values["OptionValue"];
		if (optionValue != DBNull.Value)
		{
			_optionValue = (float)optionValue;
		}
	}
}
