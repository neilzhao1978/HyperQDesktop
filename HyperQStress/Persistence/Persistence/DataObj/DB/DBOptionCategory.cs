namespace Persistence.DataObj.DB
{
	public class DBOptionCategory : DBDataObject
	{
		public DBOptionCategory()
		{
			_tableName = "OptionCategory";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(nameField);
		}
	}
}
