using System;

namespace Persistence.DataObj;

public class ProtocolInfo : BaseDataObject
{
	public static string FIELD_NAME = "Name";

	public static string FIELD_DEVICETYPE = "DeviceType";

	private string _name;

	private int _deviceType;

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

	public int DeviceType
	{
		get
		{
			return _deviceType;
		}
		set
		{
			_deviceType = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new ProtocolInfo();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Name");
		_keys.Add("DeviceType");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Name"] = _name;
		_values["DeviceType"] = _deviceType;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object name = _values["Name"];
		if (name != DBNull.Value)
		{
			_name = (string)name;
		}
		object deviceType = _values["DeviceType"];
		if (deviceType != DBNull.Value)
		{
			_deviceType = (int)deviceType;
		}
	}
}
