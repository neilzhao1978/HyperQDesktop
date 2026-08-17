namespace Persistence.DataObj.Xml
{
	public class XmlTestSummary : XmlTestBased
	{
		public XmlTestSummary()
		{
			_xmlTag = "TestSummary";
			_typename = "Persistence.DataObj.TestSummary";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField descriptionField = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(descriptionField);
		}
	}
}
