namespace Persistence.DataObj.Xml
{
	public class XmlLongAveECGData : XmlTestBased
	{
		public XmlLongAveECGData()
		{
			_xmlTag = "LongAveECGData";
			_typename = "Persistence.DataObj.LongAveECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Segment", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item2);
		}
	}
}
