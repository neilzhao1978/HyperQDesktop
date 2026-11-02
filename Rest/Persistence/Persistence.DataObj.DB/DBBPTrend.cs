namespace Persistence.DataObj.DB;

public class DBBPTrend : DBTestBased
{
	public DBBPTrend()
	{
		_tableName = "BPTrend";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Systolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("Diastolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
	}
}
