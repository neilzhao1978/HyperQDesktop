namespace Persistence.DataObj.Xml;

public class XmlClinicInfo : XmlDataObject
{
	public XmlClinicInfo()
	{
		_xmlTag = "ClinicInfo";
		_typename = "Persistence.DataObj.ClinicInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("Address", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field1);
		DBField field2 = new DBField("PhysicianFirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("PhysicianLastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field3);
	}
}
