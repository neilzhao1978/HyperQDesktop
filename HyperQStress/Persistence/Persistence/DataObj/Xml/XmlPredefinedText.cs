namespace Persistence.DataObj.Xml
{
	public class XmlPredefinedText : XmlDataObject
	{
		public XmlPredefinedText()
		{
			_xmlTag = "PredefinedText";
			_typename = "Persistence.DataObj.PredefinedText";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField typeField = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(typeField);
			DBField severityField = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(severityField);
			DBField textField = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 512);
			_parameters.Add(textField);
			DBField displayField = new DBField("Display", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(displayField);
		}
	}
}
