namespace Persistence.DataObj.DB
{
	public class DBSingleAveECGData : DBTestBased
	{
		public DBSingleAveECGData()
		{
			_tableName = "SingleAveECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField rowField = new DBField("Row", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(rowField);
			DBField dataField = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(dataField);
			DBField numComplexField = new DBField("NumComplex", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
			_parameters.Add(numComplexField);
			DBField numBlocksField = new DBField("NumBlocks", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numBlocksField);
		}
	}
}
