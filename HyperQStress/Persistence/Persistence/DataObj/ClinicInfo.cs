using System;

namespace Persistence.DataObj
{
	public class ClinicInfo : BaseDataObject
	{
		public static string FIELD_NAME = "Name";
		public static string FIELD_ADDRESS = "Address";
		public static string FIELD_PHYSICIANFIRSTNAME = "PhysicianFirstName";
		public static string FIELD_PHYSICIANLASTNAME = "PhysicianLastName";
		private string _name;
		private string _address;
		private string _physicianFirstName;
		private string _physicianLastName;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public string Address
		{
			get
			{
				return _address;
			}
			set
			{
				_address = value;
			}
		}

		public string PhysicianFirstName
		{
			get
			{
				return _physicianFirstName;
			}
			set
			{
				_physicianFirstName = value;
			}
		}

		public string PhysicianLastName
		{
			get
			{
				return _physicianLastName;
			}
			set
			{
				_physicianLastName = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new ClinicInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Name");
			_keys.Add("Address");
			_keys.Add("PhysicianFirstName");
			_keys.Add("PhysicianLastName");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Name"] = _name;
			_values["Address"] = _address;
			_values["PhysicianFirstName"] = _physicianFirstName;
			_values["PhysicianLastName"] = _physicianLastName;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object nameValue = _values["Name"];
			if (nameValue != DBNull.Value)
			{
				_name = (string)nameValue;
			}
			object addressValue = _values["Address"];
			if (addressValue != DBNull.Value)
			{
				_address = (string)addressValue;
			}
			object physicianFirstNameValue = _values["PhysicianFirstName"];
			if (physicianFirstNameValue != DBNull.Value)
			{
				_physicianFirstName = (string)physicianFirstNameValue;
			}
			object physicianLastNameValue = _values["PhysicianLastName"];
			if (physicianLastNameValue != DBNull.Value)
			{
				_physicianLastName = (string)physicianLastNameValue;
			}
		}
	}
}
