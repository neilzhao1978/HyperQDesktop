namespace Persistence.DataObj.Xml
{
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
			DBField item = new DBField("Id", "String", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(item);
			DBField item2 = new DBField("FirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("LastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item3);
			DBField item4 = new DBField("BirthDate", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
			DBField item5 = new DBField("IsMale", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("Weight", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item6);
			DBField item7 = new DBField("Height", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item7);
			DBField item8 = new DBField("MedicalHistory", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item8);
		}
	}
}
