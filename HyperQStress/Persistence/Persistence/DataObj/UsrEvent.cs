using System;

namespace Persistence.DataObj
{
	public class UsrEvent : TestBased
	{
		public static string FIELD_TIMESTAMP = "Timestamp";

		public static string FIELD_TYPE = "Type";

		public static string FIELD_SEVERITY = "Severity";

		public static string FIELD_TEXT = "Text";

		private int _timestamp;

		private string _type;

		private int _severity;

		private string _text;

		public int Timestamp
		{
			get
			{
				return _timestamp;
			}
			set
			{
				_timestamp = value;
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

		public int Severity
		{
			get
			{
				return _severity;
			}
			set
			{
				_severity = value;
			}
		}

		public string Text
		{
			get
			{
				return _text;
			}
			set
			{
				_text = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new UsrEvent();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Timestamp");
			_keys.Add("Type");
			_keys.Add("Severity");
			_keys.Add("Text");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Timestamp"] = _timestamp;
			_values["Type"] = _type;
			_values["Severity"] = _severity;
			_values["Text"] = _text;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Timestamp"];
			if (obj != DBNull.Value)
			{
				_timestamp = (int)obj;
			}
			object obj2 = _values["Type"];
			if (obj2 != DBNull.Value)
			{
				_type = (string)obj2;
			}
			object obj3 = _values["Severity"];
			if (obj3 != DBNull.Value)
			{
				_severity = (int)obj3;
			}
			object obj4 = _values["Text"];
			if (obj4 != DBNull.Value)
			{
				_text = (string)obj4;
			}
		}
	}
}
