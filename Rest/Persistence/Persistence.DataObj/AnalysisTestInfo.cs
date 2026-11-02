using System;

namespace Persistence.DataObj;

public class AnalysisTestInfo : BaseDataObject
{
	public static string FIELD_PROTOCOL = "Protocol";

	public static string FIELD_STARTTIME = "StartTime";

	public static string FIELD_ENDTIME = "EndTime";

	public static string FIELD_STARTSTRESS = "StartStress";

	public static string FIELD_STARTRECOVERY = "StartRecovery";

	public static string FIELD_QRSPOS1 = "QRSPos1";

	public static string FIELD_QRSPOS2 = "QRSPos2";

	public static string FIELD_TESTTYPE = "TestType";

	private string _protocol;

	private DateTime _startTime;

	private DateTime _endTime;

	private int _startStress;

	private int _startRecovery;

	private int _qRSPos1;

	private int _qRSPos2;

	private string _testType;

	public string Protocol
	{
		get
		{
			return _protocol;
		}
		set
		{
			_protocol = value;
		}
	}

	public string TestType
	{
		get
		{
			return _testType;
		}
		set
		{
			_testType = value;
		}
	}

	public DateTime StartTime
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

	public DateTime EndTime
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

	public int StartStress
	{
		get
		{
			return _startStress;
		}
		set
		{
			_startStress = value;
		}
	}

	public int StartRecovery
	{
		get
		{
			return _startRecovery;
		}
		set
		{
			_startRecovery = value;
		}
	}

	public int QRSPos1
	{
		get
		{
			return _qRSPos1;
		}
		set
		{
			_qRSPos1 = value;
		}
	}

	public int QRSPos2
	{
		get
		{
			return _qRSPos2;
		}
		set
		{
			_qRSPos2 = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new AnalysisTestInfo();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("Protocol");
		_keys.Add("StartTime");
		_keys.Add("EndTime");
		_keys.Add("StartStress");
		_keys.Add("StartRecovery");
		_keys.Add("QRSPos1");
		_keys.Add("QRSPos2");
		_keys.Add("TestType");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["Protocol"] = _protocol;
		_values["StartTime"] = _startTime;
		_values["EndTime"] = _endTime;
		_values["StartStress"] = _startStress;
		_values["StartRecovery"] = _startRecovery;
		_values["QRSPos1"] = _qRSPos1;
		_values["QRSPos2"] = _qRSPos2;
		_values["TestType"] = _testType;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object protocol = _values["Protocol"];
		if (protocol != DBNull.Value)
		{
			_protocol = (string)protocol;
		}
		object startTime = _values["StartTime"];
		if (startTime != DBNull.Value)
		{
			_startTime = (DateTime)startTime;
		}
		object endTime = _values["EndTime"];
		if (endTime != DBNull.Value)
		{
			_endTime = (DateTime)endTime;
		}
		object startStress = _values["StartStress"];
		if (startStress != DBNull.Value)
		{
			_startStress = (int)startStress;
		}
		object startRecovery = _values["StartRecovery"];
		if (startRecovery != DBNull.Value)
		{
			_startRecovery = (int)startRecovery;
		}
		object qRSPos1 = _values["QRSPos1"];
		if (qRSPos1 != DBNull.Value)
		{
			_qRSPos1 = (int)qRSPos1;
		}
		object qRSPos2 = _values["QRSPos2"];
		if (qRSPos2 != DBNull.Value)
		{
			_qRSPos2 = (int)qRSPos2;
		}
		object testType = _values["TestType"];
		if (testType != DBNull.Value)
		{
			_testType = (string)testType;
		}
	}
}
