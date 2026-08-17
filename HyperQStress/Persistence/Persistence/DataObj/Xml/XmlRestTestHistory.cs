namespace Persistence.DataObj.Xml
{
	public class XmlRestTestHistory : XmlDataObject
	{
		public XmlRestTestHistory()
		{
			_xmlTag = "RestTestHistory";
			_typename = "Persistence.DataObj.RestTestHistory";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField indexField = new DBField("Index", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(indexField);
			DBField razThreshlodField = new DBField("RazThreshlod", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(razThreshlodField);
			DBField minPositiveLeadsField = new DBField("minPositiveLeads", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(minPositiveLeadsField);
			DBField maxQRSField = new DBField("maxQRS", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(maxQRSField);
			DBField powerLineField = new DBField("PowerLine", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(powerLineField);
		}
	}
}
