using System;

namespace Persistence.DataObj
{
	public class TestSummary : TestBased
	{
		public static string FIELD_DESCRIPTION = "Description";
		private string _description;

		public string Description
		{
			get
			{
				return _description;
			}
			set
			{
				_description = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new TestSummary();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Description");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Description"] = _description;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object descriptionValue = _values["Description"];
			if (descriptionValue != DBNull.Value)
			{
				_description = (string)descriptionValue;
			}
		}
	}
}
