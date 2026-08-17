namespace Persistence.DataObj.Xml
{
	public class XmlUsrEventType : XmlDataObject
	{
		public XmlUsrEventType()
		{
			_xmlTag = "UsrEventType";
			_typename = "Persistence.DataObj.UsrEventType";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(item);
			DBField item2 = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item2);
		}
	}
}
