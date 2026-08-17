namespace Persistence.DataObj.DB
{
	public class DBLongAveECGData : DBTestBased
	{
		public DBLongAveECGData()
		{
			_tableName = "LongAveECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField segmentField = new DBField("Segment", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(segmentField);
			DBField dataField = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(dataField);
		}
	}
}
