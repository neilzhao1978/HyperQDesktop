using System;

namespace Persistence.DataObj
{
	public class ProtocolStage : BaseDataObject
	{
		public static string FIELD_PROTOCOLID = "ProtocolID";

		public static string FIELD_STAGETYPE = "StageType";

		public static string FIELD_NUMBER = "Number";

		public static string FIELD_SPEED = "Speed";

		public static string FIELD_GRADE = "Grade";

		public static string FIELD_DURATION = "Duration";

		public static string FIELD_BPMEASURE = "BPMeasure";

		public static string FIELD_BPREPEAT = "BPRepeat";

		public static string FIELD_PRINTFIRST = "PrintFirst";

		public static string FIELD_PRINTREPEAT = "PrintRepeat";

		private string _protocolID;

		private int _stageType;

		private int _number;

		private float _speed;

		private float _grade;

		private string _duration;

		private string _bPMeasure;

		private string _bPRepeat;

		private string _printFirst;

		private string _printRepeat;

		public string ProtocolID
		{
			get
			{
				return _protocolID;
			}
			set
			{
				_protocolID = value;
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

		public int Number
		{
			get
			{
				return _number;
			}
			set
			{
				_number = value;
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

		public string Duration
		{
			get
			{
				return _duration;
			}
			set
			{
				_duration = value;
			}
		}

		public string BPMeasure
		{
			get
			{
				return _bPMeasure;
			}
			set
			{
				_bPMeasure = value;
			}
		}

		public string BPRepeat
		{
			get
			{
				return _bPRepeat;
			}
			set
			{
				_bPRepeat = value;
			}
		}

		public string PrintFirst
		{
			get
			{
				return _printFirst;
			}
			set
			{
				_printFirst = value;
			}
		}

		public string PrintRepeat
		{
			get
			{
				return _printRepeat;
			}
			set
			{
				_printRepeat = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new ProtocolStage();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("ProtocolID");
			_keys.Add("StageType");
			_keys.Add("Number");
			_keys.Add("Speed");
			_keys.Add("Grade");
			_keys.Add("Duration");
			_keys.Add("BPMeasure");
			_keys.Add("BPRepeat");
			_keys.Add("PrintFirst");
			_keys.Add("PrintRepeat");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["ProtocolID"] = _protocolID;
			_values["StageType"] = _stageType;
			_values["Number"] = _number;
			_values["Speed"] = _speed;
			_values["Grade"] = _grade;
			_values["Duration"] = _duration;
			_values["BPMeasure"] = _bPMeasure;
			_values["BPRepeat"] = _bPRepeat;
			_values["PrintFirst"] = _printFirst;
			_values["PrintRepeat"] = _printRepeat;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["ProtocolID"];
			if (obj != DBNull.Value)
			{
				_protocolID = (string)obj;
			}
			object obj2 = _values["StageType"];
			if (obj2 != DBNull.Value)
			{
				_stageType = (int)obj2;
			}
			object obj3 = _values["Number"];
			if (obj3 != DBNull.Value)
			{
				_number = (int)obj3;
			}
			object obj4 = _values["Speed"];
			if (obj4 != DBNull.Value)
			{
				_speed = (float)obj4;
			}
			object obj5 = _values["Grade"];
			if (obj5 != DBNull.Value)
			{
				_grade = (float)obj5;
			}
			object obj6 = _values["Duration"];
			if (obj6 != DBNull.Value)
			{
				_duration = (string)obj6;
			}
			object obj7 = _values["BPMeasure"];
			if (obj7 != DBNull.Value)
			{
				_bPMeasure = (string)obj7;
			}
			object obj8 = _values["BPRepeat"];
			if (obj8 != DBNull.Value)
			{
				_bPRepeat = (string)obj8;
			}
			object obj9 = _values["PrintFirst"];
			if (obj9 != DBNull.Value)
			{
				_printFirst = (string)obj9;
			}
			object obj10 = _values["PrintRepeat"];
			if (obj10 != DBNull.Value)
			{
				_printRepeat = (string)obj10;
			}
		}
	}
}
