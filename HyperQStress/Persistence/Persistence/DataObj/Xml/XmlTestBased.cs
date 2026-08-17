namespace Persistence.DataObj.Xml
{
	public class XmlTestBased : XmlDataObject
	{
		public XmlTestBased()
		{
			_xmlTag = "TestBased";
			_typename = "Persistence.DataObj.TestBased";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField testIDField = new DBField("TestID", "String", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(testIDField);
		}
	}
}
