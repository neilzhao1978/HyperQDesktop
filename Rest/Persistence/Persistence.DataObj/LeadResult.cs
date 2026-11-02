using System;

namespace Persistence.DataObj;

public class LeadResult : BaseDataObject
{
	public static string FIELD_NAME = "Name";

	public static string FIELD_RAZ = "RAZ";

	private string _name;

	private float _RAZ;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public float RAZ
	{
		get
		{
			return _RAZ;
		}
		set
		{
			_RAZ = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new LeadResult();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Name");
		_keys.Add("RAZ");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Name"] = _name;
		_values["RAZ"] = _RAZ;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object name = _values["Name"];
		if (name != DBNull.Value)
		{
			_name = (string)name;
		}
		object raz = _values["RAZ"];
		if (raz != DBNull.Value)
		{
			_RAZ = (float)raz;
		}
	}
}
