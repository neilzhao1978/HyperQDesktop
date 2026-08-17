namespace Persistence.DataObj.Xml
{
	public class XmlEngineConfig : XmlDataObject
	{
		public XmlEngineConfig()
		{
			_xmlTag = "EngineConfig";
			_typename = "Persistence.DataObj.EngineConfig";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("ConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("OptionName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("OptionValue", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
		}
	}
}
