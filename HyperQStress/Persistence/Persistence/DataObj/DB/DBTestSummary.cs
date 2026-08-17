namespace Persistence.DataObj.DB
{
	public class DBTestSummary : DBTestBased
	{
		public DBTestSummary()
		{
			_tableName = "TestSummary";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField descriptionField = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(descriptionField);
		}
	}
}
