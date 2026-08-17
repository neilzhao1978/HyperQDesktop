namespace Persistence.DataObj.DB
{
	public class DBAveECGHeader : DBTestBased
	{
		public DBAveECGHeader()
		{
			_tableName = "AveECGHeader";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField singleSamplesField = new DBField("SingleSamplesPerBlock", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(singleSamplesField);
			DBField singlePeakField = new DBField("SinglePeakLocation", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(singlePeakField);
			DBField longPeakField = new DBField("LongPeakLocation", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(longPeakField);
			DBField longSamplesField = new DBField("LongSamplesPerBlock", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(longSamplesField);
			DBField roiPos1Field = new DBField("ROIPos1", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(roiPos1Field);
			DBField roiPos2Field = new DBField("ROIPos2", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(roiPos2Field);
			DBField restDataField = new DBField("RestData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(restDataField);
			DBField restIndexField = new DBField("RestIndex", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
			_parameters.Add(restIndexField);
		}
	}
}
