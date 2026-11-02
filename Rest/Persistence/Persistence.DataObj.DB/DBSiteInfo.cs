namespace Persistence.DataObj.DB;

public class DBSiteInfo : DBDataObject
{
	public DBSiteInfo()
	{
		_tableName = "SiteInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("SiteName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field0);
		DBField field1 = new DBField("SiteAddress", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field1);
		DBField field2 = new DBField("StationId", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
	}
}
