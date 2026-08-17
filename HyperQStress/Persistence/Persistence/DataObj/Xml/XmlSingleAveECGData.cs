namespace Persistence.DataObj.Xml
{
	public class XmlSingleAveECGData : XmlTestBased
	{
		public XmlSingleAveECGData()
		{
			_xmlTag = "SingleAveECGData";
			_typename = "Persistence.DataObj.SingleAveECGData";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Row", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("NumComplex", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
			_parameters.Add(item3);
			DBField item4 = new DBField("NumBlocks", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
		}
	}
}
