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
			DBField idField = new DBField("Id", "String", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(idField);
			DBField firstNameField = new DBField("FirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(firstNameField);
			DBField lastNameField = new DBField("LastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(lastNameField);
			DBField birthDateField = new DBField("BirthDate", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(birthDateField);
			DBField isMaleField = new DBField("IsMale", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(isMaleField);
			DBField weightField = new DBField("Weight", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(weightField);
			DBField heightField = new DBField("Height", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(heightField);
			DBField medicalHistoryField = new DBField("MedicalHistory", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(medicalHistoryField);
		}
	}
}
