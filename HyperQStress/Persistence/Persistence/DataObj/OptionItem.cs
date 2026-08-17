using System;

namespace Persistence.DataObj
{
	public class OptionItem : BaseDataObject
	{
		public static string FIELD_CATEGORY = "Category";
		public static string FIELD_NAME = "Name";
		public static string FIELD_DISPLAY = "Display";
		public static string FIELD_TYPE = "Type";
		public static string FIELD_VALUE = "Value";
		public static string FIELD_DEFVALUE = "DefValue";
		public static string FIELD_VALIDATION = "Validation";
		public static string FIELD_DEPENDENCIES = "Dependencies";
		private string _category;
		private string _name;
		private string _display;
		private string _type;
		private string _value;
		private string _defValue;
		private string _validation;
		private string _dependencies;

		public string Category
		{
			get
			{
				return _category;
			}
			set
			{
				_category = value;
			}
		}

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

		public string Display
		{
			get
			{
				return _display;
			}
			set
			{
				_display = value;
			}
		}

		public string Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public string Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
			}
		}

		public string DefValue
		{
			get
			{
				return _defValue;
			}
			set
			{
				_defValue = value;
			}
		}

		public string Validation
		{
			get
			{
				return _validation;
			}
			set
			{
				_validation = value;
			}
		}

		public string Dependencies
		{
			get
			{
				return _dependencies;
			}
			set
			{
				_dependencies = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new OptionItem();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Category");
			_keys.Add("Name");
			_keys.Add("Display");
			_keys.Add("Type");
			_keys.Add("Value");
			_keys.Add("DefValue");
			_keys.Add("Validation");
			_keys.Add("Dependencies");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Category"] = _category;
			_values["Name"] = _name;
			_values["Display"] = _display;
			_values["Type"] = _type;
			_values["Value"] = _value;
			_values["DefValue"] = _defValue;
			_values["Validation"] = _validation;
			_values["Dependencies"] = _dependencies;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object categoryValue = _values["Category"];
			if (categoryValue != DBNull.Value)
			{
				_category = (string)categoryValue;
			}
			object nameValue = _values["Name"];
			if (nameValue != DBNull.Value)
			{
				_name = (string)nameValue;
			}
			object displayValue = _values["Display"];
			if (displayValue != DBNull.Value)
			{
				_display = (string)displayValue;
			}
			object typeValue = _values["Type"];
			if (typeValue != DBNull.Value)
			{
				_type = (string)typeValue;
			}
			object valueValue = _values["Value"];
			if (valueValue != DBNull.Value)
			{
				_value = (string)valueValue;
			}
			object defValueValue = _values["DefValue"];
			if (defValueValue != DBNull.Value)
			{
				_defValue = (string)defValueValue;
			}
			object validationValue = _values["Validation"];
			if (validationValue != DBNull.Value)
			{
				_validation = (string)validationValue;
			}
			object dependenciesValue = _values["Dependencies"];
			if (dependenciesValue != DBNull.Value)
			{
				_dependencies = (string)dependenciesValue;
			}
		}
	}
}
