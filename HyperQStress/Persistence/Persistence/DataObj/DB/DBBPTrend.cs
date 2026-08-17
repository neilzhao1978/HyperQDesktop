namespace Persistence.DataObj.DB
{
	public class DBBPTrend : DBTestBased
	{
		public DBBPTrend()
		{
			_tableName = "BPTrend";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField systolicField = new DBField("Systolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(systolicField);
			DBField diastolicField = new DBField("Diastolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(diastolicField);
			DBField timestampField = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(timestampField);
		}
	}
}
