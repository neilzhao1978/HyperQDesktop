namespace Persistence.DataObj.Xml
{
	public class XmlOptionCategory : XmlDataObject
	{
		public XmlOptionCategory()
		{
			_xmlTag = "OptionCategory";
			_typename = "Persistence.DataObj.OptionCategory";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(nameField);
		}
	}
}
