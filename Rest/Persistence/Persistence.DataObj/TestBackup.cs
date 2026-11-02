using System;

namespace Persistence.DataObj;

public class TestBackup : BaseDataObject
{
	public static string FIELD_TESTID = "TestId";

	public static string FIELD_BACKUPTIME = "BackupTime";

	private string _testId;

	private DateTime _backupTime;

	public string TestId
	{
		get
		{
			return _testId;
		}
		set
		{
			_testId = value;
		}
	}

	public DateTime BackupTime
	{
		get
		{
			return _backupTime;
		}
		set
		{
			_backupTime = value;
		}
	}

	public override BaseDataObject CreateInstance()
	{
		return new TestBackup();
	}

	protected override void UpdateKeys()
	{
		base.UpdateKeys();
		_keys.Add("TestId");
		_keys.Add("BackupTime");
	}

	protected override void UpdateValues()
	{
		base.UpdateValues();
		_values["TestId"] = _testId;
		_values["BackupTime"] = _backupTime;
	}

	public override void UpdateProperties()
	{
		base.UpdateProperties();
		object testId = _values["TestId"];
		if (testId != DBNull.Value)
		{
			_testId = (string)testId;
		}
		object backupTime = _values["BackupTime"];
		if (backupTime != DBNull.Value)
		{
			_backupTime = (DateTime)backupTime;
		}
	}
}
