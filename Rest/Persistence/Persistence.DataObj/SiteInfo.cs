using System;

namespace Persistence.DataObj;

public class SiteInfo : BaseDataObject
{
	public static string FIELD_SITENAME = "SiteName";

	public static string FIELD_SITEADDRESS = "SiteAddress";

	public static string FIELD_STATIONID = "StationId";

	private string _siteName;

	private string _siteAddress;

	private int _stationId;

	public string SiteName
	{
		get
		{
			return _siteName;
		}
		set
		{
			_siteName = value;
		}
	}

	public string SiteAddress
	{
		get
		{
			return _siteAddress;
		}
		set
		{
			_siteAddress = value;
		}
	}

	public int StationId
	{
		get
		{
			return _stationId;
		}
		set
		{
			_stationId = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new SiteInfo();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("SiteName");
		_keys.Add("SiteAddress");
		_keys.Add("StationId");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["SiteName"] = _siteName;
		_values["SiteAddress"] = _siteAddress;
		_values["StationId"] = _stationId;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object siteName = _values["SiteName"];
		if (siteName != DBNull.Value)
		{
			_siteName = (string)siteName;
		}
		object siteAddress = _values["SiteAddress"];
		if (siteAddress != DBNull.Value)
		{
			_siteAddress = (string)siteAddress;
		}
		object stationId = _values["StationId"];
		if (stationId != DBNull.Value)
		{
			_stationId = (int)stationId;
		}
	}
}
