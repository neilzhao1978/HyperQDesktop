using System;

namespace Persistence.DataObj;

public class StageEvent : TestBased
{
	public static string FIELD_STARTTIME = "StartTime";

	public static string FIELD_ENDTIME = "EndTime";

	public static string FIELD_TOTALSTAGETIME = "TotalStageTime";

	public static string FIELD_STAGETYPE = "StageType";

	public static string FIELD_SPEED = "Speed";

	public static string FIELD_GRADE = "Grade";

	public static string FIELD_DEFINEDTIME = "DefinedTime";

	public static string FIELD_ISMANUAL = "IsManual";

	public static string FIELD_STAGENUM = "StageNum";

	public static string FIELD_ORDERNUM = "OrderNum";

	private int _startTime;

	private int _endTime;

	private int _totalStageTime;

	private int _stageType;

	private float _speed;

	private float _grade;

	private int _definedTime;

	private bool _isManual;

	private int _stageNum;

	private int _orderNum;

	public int StartTime
	{
		get
		{
			return _startTime;
		}
		set
		{
			_startTime = value;
		}
	}

	public int EndTime
	{
		get
		{
			return _endTime;
		}
		set
		{
			_endTime = value;
		}
	}

	public int TotalStageTime
	{
		get
		{
			return _totalStageTime;
		}
		set
		{
			_totalStageTime = value;
		}
	}

	public int StageType
	{
		get
		{
			return _stageType;
		}
		set
		{
			_stageType = value;
		}
	}

	public float Speed
	{
		get
		{
			return _speed;
		}
		set
		{
			_speed = value;
		}
	}

	public float Grade
	{
		get
		{
			return _grade;
		}
		set
		{
			_grade = value;
		}
	}

	public int DefinedTime
	{
		get
		{
			return _definedTime;
		}
		set
		{
			_definedTime = value;
		}
	}

	public bool IsManual
	{
		get
		{
			return _isManual;
		}
		set
		{
			_isManual = value;
		}
	}

	public int StageNum
	{
		get
		{
			return _stageNum;
		}
		set
		{
			_stageNum = value;
		}
	}

	public int OrderNum
	{
		get
		{
			return _orderNum;
		}
		set
		{
			_orderNum = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new StageEvent();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("StartTime");
		_keys.Add("EndTime");
		_keys.Add("TotalStageTime");
		_keys.Add("StageType");
		_keys.Add("Speed");
		_keys.Add("Grade");
		_keys.Add("DefinedTime");
		_keys.Add("IsManual");
		_keys.Add("StageNum");
		_keys.Add("OrderNum");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["StartTime"] = _startTime;
		_values["EndTime"] = _endTime;
		_values["TotalStageTime"] = _totalStageTime;
		_values["StageType"] = _stageType;
		_values["Speed"] = _speed;
		_values["Grade"] = _grade;
		_values["DefinedTime"] = _definedTime;
		_values["IsManual"] = _isManual;
		_values["StageNum"] = _stageNum;
		_values["OrderNum"] = _orderNum;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object startTime = _values["StartTime"];
		if (startTime != DBNull.Value)
		{
			_startTime = (int)startTime;
		}
		object endTime = _values["EndTime"];
		if (endTime != DBNull.Value)
		{
			_endTime = (int)endTime;
		}
		object totalStageTime = _values["TotalStageTime"];
		if (totalStageTime != DBNull.Value)
		{
			_totalStageTime = (int)totalStageTime;
		}
		object stageType = _values["StageType"];
		if (stageType != DBNull.Value)
		{
			_stageType = (int)stageType;
		}
		object speed = _values["Speed"];
		if (speed != DBNull.Value)
		{
			_speed = (float)speed;
		}
		object grade = _values["Grade"];
		if (grade != DBNull.Value)
		{
			_grade = (float)grade;
		}
		object definedTime = _values["DefinedTime"];
		if (definedTime != DBNull.Value)
		{
			_definedTime = (int)definedTime;
		}
		object isManual = _values["IsManual"];
		if (isManual != DBNull.Value)
		{
			_isManual = Convert.ToBoolean(isManual);
		}
		object stageNum = _values["StageNum"];
		if (stageNum != DBNull.Value)
		{
			_stageNum = (int)stageNum;
		}
		object orderNum = _values["OrderNum"];
		if (orderNum != DBNull.Value)
		{
			_orderNum = (int)orderNum;
		}
	}
}
