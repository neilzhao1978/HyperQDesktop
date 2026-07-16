namespace Persistence.DataObj.Xml;

public class XmlPatientInfo : XmlDataObject
{
	public XmlPatientInfo()
	{
		_xmlTag = "PatientInfo";
		_typename = "Persistence.DataObj.PatientInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Id", "String", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None, 64);
		_parameters.Add(field0);
		DBField field1 = new DBField("FirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("LastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("BirthDate", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("IsMale", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
		DBField field5 = new DBField("Weight", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field5);
		DBField field6 = new DBField("Height", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field6);
		DBField field7 = new DBField("MedicalHistory", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field7);
	}
}
