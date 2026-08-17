namespace Persistence.DataObj.Xml
{
	public class XmlRawECGData : XmlTestBased
	{
		public XmlRawECGData()
		{
			_xmlTag = "RawECGData";
			_typename = "Persistence.DataObj.RawECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
			DBField item2 = new DBField("PacemakerIndicator", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Short, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("Segment", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
			DBField item4 = new DBField("StartTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
			DBField item5 = new DBField("EndTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item6);
		}
	}
}
