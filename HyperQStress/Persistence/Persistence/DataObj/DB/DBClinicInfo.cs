namespace Persistence.DataObj.DB
{
	public class DBClinicInfo : DBDataObject
	{
		public DBClinicInfo()
		{
			_tableName = "ClinicInfo";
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
