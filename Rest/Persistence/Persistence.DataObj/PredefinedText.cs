using System;

namespace Persistence.DataObj;

public class PredefinedText : BaseDataObject
{
	public static string FIELD_TYPE = "Type";

	public static string FIELD_SEVERITY = "Severity";

	public static string FIELD_TEXT = "Text";

	public static string FIELD_DISPLAY = "Display";

	private string _type;

	private int _severity;

	private string _text;

	private bool _display;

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

	public bool Display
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

	public override BaseDataObject CreateInstance()
	{
		return new PredefinedText();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Type");
		_keys.Add("Severity");
		_keys.Add("Text");
		_keys.Add("Display");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Type"] = _type;
		_values["Severity"] = _severity;
		_values["Text"] = _text;
		_values["Display"] = _display;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object type = _values["Type"];
		if (type != DBNull.Value)
		{
			_type = (string)type;
		}
		object severity = _values["Severity"];
		if (severity != DBNull.Value)
		{
			_severity = (int)severity;
		}
		object text = _values["Text"];
		if (text != DBNull.Value)
		{
			_text = (string)text;
		}
		object display = _values["Display"];
		if (display != DBNull.Value)
		{
			_display = Convert.ToBoolean(display);
		}
	}
}
