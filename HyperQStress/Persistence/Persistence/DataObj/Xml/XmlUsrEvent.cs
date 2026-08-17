namespace Persistence.DataObj.Xml
{
	public class XmlUsrEvent : XmlTestBased
	{
		public XmlUsrEvent()
		{
			_xmlTag = "UsrEvent";
			_typename = "Persistence.DataObj.UsrEvent";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField timestampField = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(timestampField);
			DBField typeField = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(typeField);
			DBField severityField = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(severityField);
			DBField textField = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(textField);
		}
	}
}
