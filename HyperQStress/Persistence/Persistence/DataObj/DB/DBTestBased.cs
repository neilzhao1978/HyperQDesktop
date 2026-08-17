namespace Persistence.DataObj.DB
{
	public class DBTestBased : DBDataObject
	{
		public DBTestBased()
		{
			_tableName = "TestBased";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField testIDField = new DBField("TestID", "String", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(testIDField);
		}
	}
}
