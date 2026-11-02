namespace Persistence.DataObj.DB;

public class DBPhysicianInfo : DBDataObject
{
	public DBPhysicianInfo()
	{
		_tableName = "PhysicianInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Id", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
		_parameters.Add(field0);
		DBField field1 = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field1);
	}
}
