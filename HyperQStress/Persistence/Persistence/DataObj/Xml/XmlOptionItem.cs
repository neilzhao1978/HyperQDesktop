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
			DBField categoryField = new DBField("Category", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(categoryField);
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(nameField);
			DBField displayField = new DBField("Display", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(displayField);
			DBField typeField = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
			_parameters.Add(typeField);
			DBField valueField = new DBField("Value", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(valueField);
			DBField defValueField = new DBField("DefValue", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(defValueField);
			DBField validationField = new DBField("Validation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
			_parameters.Add(validationField);
			DBField dependenciesField = new DBField("Dependencies", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(dependenciesField);
		}
	}
}
