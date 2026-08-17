using System;

namespace Persistence.DataObj
{
	public class TestBased : BaseDataObject
	{
		public static string FIELD_TESTID = "TestID";
		private string _testID;

		public string TestID
		{
			get
			{
				return _testID;
			}
			set
			{
				_testID = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new TestBased();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("TestID");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["TestID"] = _testID;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object testIDValue = _values["TestID"];
			if (testIDValue != DBNull.Value)
			{
				_testID = (string)testIDValue;
			}
		}
	}
}
