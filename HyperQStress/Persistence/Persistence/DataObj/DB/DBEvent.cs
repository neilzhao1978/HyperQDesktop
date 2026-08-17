namespace Persistence.DataObj.DB
{
	public class DBEvent : DBDataObject
	{
		public DBEvent()
		{
			_tableName = "Event";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Type", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item2);
		}
	}
}
