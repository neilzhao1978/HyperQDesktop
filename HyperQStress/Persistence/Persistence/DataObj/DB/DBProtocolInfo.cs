namespace Persistence.DataObj.DB
{
	public class DBProtocolInfo : DBDataObject
	{
		public DBProtocolInfo()
		{
			_tableName = "ProtocolInfo";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(nameField);
			DBField deviceTypeField = new DBField("DeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(deviceTypeField);
		}
	}
}
