namespace Persistence.DataObj.Xml;

internal class XmlLeadResult : XmlDataObject
{
	public XmlLeadResult()
	{
		_xmlTag = "LeadResult";
		_typename = "Persistence.DataObj.LeadResult";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("RAZ", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
	}
}
