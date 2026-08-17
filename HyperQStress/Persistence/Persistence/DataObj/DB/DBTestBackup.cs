namespace Persistence.DataObj.DB
{
	public class DBTestBackup : DBDataObject
	{
		public DBTestBackup()
		{
			_tableName = "TestBackup";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("TestId", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("BackupTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
		}
	}
}
