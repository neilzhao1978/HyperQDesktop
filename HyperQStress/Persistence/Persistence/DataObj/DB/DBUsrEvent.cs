namespace Persistence.DataObj.DB
{
	public class DBUsrEvent : DBTestBased
	{
		public DBUsrEvent()
		{
			_tableName = "UsrEvent";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
			DBField item4 = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item4);
		}
	}
}
