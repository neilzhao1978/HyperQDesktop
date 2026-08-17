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
			DBField item = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item);
			DBField item2 = new DBField("Address", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(item2);
			DBField item3 = new DBField("PhysicianFirstName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item3);
			DBField item4 = new DBField("PhysicianLastName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item4);
		}
	}
}
