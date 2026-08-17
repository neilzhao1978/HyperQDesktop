namespace Persistence.DataObj.Xml
{
	public class XmlAveECGHeader : XmlTestBased
	{
		public XmlAveECGHeader()
		{
			_xmlTag = "AveECGHeader";
			_typename = "Persistence.DataObj.AveECGHeader";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField singleSamplesPerBlockField = new DBField("SingleSamplesPerBlock", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(singleSamplesPerBlockField);
			DBField singlePeakLocationField = new DBField("SinglePeakLocation", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(singlePeakLocationField);
			DBField longPeakLocationField = new DBField("LongPeakLocation", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(longPeakLocationField);
			DBField longSamplesPerBlockField = new DBField("LongSamplesPerBlock", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(longSamplesPerBlockField);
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
