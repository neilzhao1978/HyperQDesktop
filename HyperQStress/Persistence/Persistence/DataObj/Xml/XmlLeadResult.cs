namespace Persistence.DataObj.Xml
{
	public class XmlLeadResult : XmlDataObject
	{
		public XmlLeadResult()
		{
			_xmlTag = "LeadResult";
			_typename = "Persistence.DataObj.LeadResult";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField nameField = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(nameField);
			DBField signalQualityField = new DBField("SignalQuality", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(signalQualityField);
			DBField absDecreaseField = new DBField("AbsDecrease", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(absDecreaseField);
			DBField relDecreaseField = new DBField("RelDecrease", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(relDecreaseField);
		}
	}
}
