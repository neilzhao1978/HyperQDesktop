namespace Persistence.DataObj.Xml
{
	public class XmlFetalECGData : XmlTestBased
	{
		public XmlFetalECGData()
		{
			_xmlTag = "FetalECGData";
			_typename = "Persistence.DataObj.FetalECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField dataField = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(dataField);
			DBField segmentField = new DBField("Segment", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(segmentField);
			DBField startTimeField = new DBField("StartTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startTimeField);
			DBField endTimeField = new DBField("EndTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(endTimeField);
			DBField numOfSamplesField = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numOfSamplesField);
		}
	}
}
