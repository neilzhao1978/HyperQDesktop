namespace Persistence.DataObj.Xml
{
	public class XmlOptionItem : XmlDataObject
	{
		public XmlOptionItem()
		{
			_xmlTag = "OptionItem";
			_typename = "Persistence.DataObj.OptionItem";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Category", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(item);
			DBField item2 = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(item2);
			DBField item3 = new DBField("Display", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(item3);
			DBField item4 = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(item4);
			DBField item5 = new DBField("Value", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(item5);
			DBField item6 = new DBField("DefValue", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(item6);
			DBField item7 = new DBField("Validation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(item7);
			DBField item8 = new DBField("Dependencies", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item8);
		}
	}
}
