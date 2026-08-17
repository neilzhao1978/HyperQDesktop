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
			DBField item = new DBField("Systolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("Diastolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
		}
	}
}
