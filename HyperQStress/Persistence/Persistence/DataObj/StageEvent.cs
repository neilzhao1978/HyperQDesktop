using System;

namespace Persistence.DataObj
{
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
			object startTimeValue = _values["StartTime"];
			if (startTimeValue != DBNull.Value)
			{
				_startTime = (int)startTimeValue;
			}
			object endTimeValue = _values["EndTime"];
			if (endTimeValue != DBNull.Value)
			{
				_endTime = (int)endTimeValue;
			}
			object totalStageTimeValue = _values["TotalStageTime"];
			if (totalStageTimeValue != DBNull.Value)
			{
				_totalStageTime = (int)totalStageTimeValue;
			}
			object stageTypeValue = _values["StageType"];
			if (stageTypeValue != DBNull.Value)
			{
				_stageType = (int)stageTypeValue;
			}
			object speedValue = _values["Speed"];
			if (speedValue != DBNull.Value)
			{
				_speed = (float)speedValue;
			}
			object gradeValue = _values["Grade"];
			if (gradeValue != DBNull.Value)
			{
				_grade = (float)gradeValue;
			}
			object definedTimeValue = _values["DefinedTime"];
			if (definedTimeValue != DBNull.Value)
			{
				_definedTime = (int)definedTimeValue;
			}
			object isManualValue = _values["IsManual"];
			if (isManualValue != DBNull.Value)
			{
				_isManual = Convert.ToBoolean(isManualValue);
			}
			object stageNumValue = _values["StageNum"];
			if (stageNumValue != DBNull.Value)
			{
				_stageNum = (int)stageNumValue;
			}
			object orderNumValue = _values["OrderNum"];
			if (orderNumValue != DBNull.Value)
			{
				_orderNum = (int)orderNumValue;
			}
		}
	}
}
