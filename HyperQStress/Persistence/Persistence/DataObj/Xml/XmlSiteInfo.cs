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
			DBField siteNameField = new DBField("SiteName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(siteNameField);
			DBField siteAddressField = new DBField("SiteAddress", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(siteAddressField);
			DBField stationIdField = new DBField("StationId", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(stationIdField);
		}
	}
}
