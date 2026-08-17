namespace Persistence.DataObj.Xml
{
	public class XmlBPTrend : XmlTestBased
	{
		public XmlBPTrend()
		{
			_xmlTag = "BPTrend";
			_typename = "Persistence.DataObj.BPTrend";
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
