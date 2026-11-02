namespace Persistence.DataObj.DB;

public class DBTestBackup : DBDataObject
{
	public DBTestBackup()
	{
		_tableName = "TestBackup";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("TestId", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("BackupTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
	}
}
