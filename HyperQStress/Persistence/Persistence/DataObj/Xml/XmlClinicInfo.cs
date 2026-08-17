namespace Persistence.DataObj.Xml
{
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
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(nameField);
			DBField addressField = new DBField("Address", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(addressField);
			DBField physicianFirstNameField = new DBField("PhysicianFirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(physicianFirstNameField);
			DBField physicianLastNameField = new DBField("PhysicianLastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(physicianLastNameField);
		}
	}
}
