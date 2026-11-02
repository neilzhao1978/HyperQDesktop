namespace Persistence.DataObj.Xml;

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
		DBField field0 = new DBField("Row", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("NumComplex", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("NumBlocks", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
	}
}
