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
			DBField item = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item);
			DBField item2 = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 512);
			_parameters.Add(item3);
			DBField item4 = new DBField("Display", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
		}
	}
}
