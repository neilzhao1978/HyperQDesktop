namespace Persistence.DataObj.Xml
{
	public class XmlSiteInfo : XmlDataObject
	{
		public XmlSiteInfo()
		{
			_xmlTag = "SiteInfo";
			_typename = "Persistence.DataObj.SiteInfo";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("SiteName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item);
			DBField item2 = new DBField("SiteAddress", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item2);
			DBField item3 = new DBField("StationId", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
		}
	}
}
