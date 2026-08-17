namespace Persistence.DataObj.Xml
{
	public class XmlPhysicianInfo : XmlDataObject
	{
		public XmlPhysicianInfo()
		{
			_xmlTag = "PhysicianInfo";
			_typename = "Persistence.DataObj.PhysicianInfo";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField idField = new DBField("Id", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(idField);
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(nameField);
		}
	}
}
