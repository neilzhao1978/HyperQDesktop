using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CommonUtils;
using Persistence.DataObj;
using log4net;

namespace Persistence;

public class PersistenceLayer
{
	private static readonly ILog _log = LogManager.GetLogger(typeof(PersistenceLayer));

	public static string CONFIG_INI_FILE = "../config/config.ini";

	private static PersistenceLayer _persistence;

	private readonly Hashtable _dbObjectAdaptors;

	private readonly Hashtable _dataObjectAdaptors;

	private readonly DatabaseProvider _providerFactory;

	private string _connectionString;

	private ReferenceAccess _refAccess;

	private string _rootDir;

	private int _depth;

	private int _itemsPerDir;

	public ReferenceAccess RefAccess
	{
		get
		{
			return _refAccess;
		}
		set
		{
			_refAccess = value;
		}
	}

	public string ConnectionString
	{
		get
		{
			return _connectionString;
		}
		set
		{
			_connectionString = value;
		}
	}

	public static PersistenceLayer GetInstance()
	{
		if (_persistence == null)
		{
			_persistence = new PersistenceLayer();
		}
		return _persistence;
	}

	private PersistenceLayer()
	{
		_dbObjectAdaptors = new Hashtable();
		_dataObjectAdaptors = new Hashtable();
		IniFile iniFile = new IniFile(CONFIG_INI_FILE);
		string server = iniFile.ReadValue("SQLServer", "IP", MySqlConnectionNetDbProvider.DEFUALT_DB_HOST);
		string dbname = iniFile.ReadValue("SQLServer", "DB", MySqlConnectionNetDbProvider.DEFUALT_DB_NAME);
		_providerFactory = new MySqlConnectionNetDbProvider(server, dbname);
		_connectionString = _providerFactory.ConnectionString;
		_refAccess = null;
		_rootDir = iniFile.ReadValue("Files", "RootDir", "C:\\BSPFileData");
		_depth = Convert.ToInt32(iniFile.ReadValue("Files", "DirDepth", "3"));
		_itemsPerDir = Convert.ToInt32(iniFile.ReadValue("Files", "ItemsPerDir", "200"));
	}

	public void Init()
	{
		if (_refAccess == null)
		{
			if (_providerFactory.ServerAccess == DatabaseProvider.Access.local)
			{
				_refAccess = new LocalReferenceAccess(_rootDir, _depth, _itemsPerDir);
			}
			else
			{
				_refAccess = new ServerReferenceAccess(_rootDir, _depth, _itemsPerDir);
			}
		}
	}

	public IDbConnection CreateConnection()
	{
		return _providerFactory.CreateConnection();
	}

	public IDbCommand CreateCommand()
	{
		return _providerFactory.CreateCommand();
	}

	public bool Update(BaseDataObject dataObj)
	{
		if (dataObj is TestBased && ((TestBased)dataObj).TestID == null)
		{
			Exception ex = new Exception();
			_log.Error(ex);
		}
		DBDataObject dbObj = GetObjectAdapter(dataObj.GetType());
		bool succ = false;
		if (dataObj.IsNew)
		{
			return dbObj.Insert(dataObj);
		}
		return dbObj.Update(dataObj);
	}

	public bool Update(BaseDataObject dataObj, DBDataTransaction transaction)
	{
		DBDataObject dbObj = GetObjectAdapter(dataObj.GetType());
		bool succ = false;
		if (dataObj.IsNew)
		{
			return dbObj.Insert(dataObj, transaction);
		}
		return dbObj.Update(dataObj, transaction);
	}

	public bool Delete(BaseDataObject dataObj)
	{
		return GetObjectAdapter(dataObj.GetType()).Delete(dataObj);
	}

	public bool Delete(BaseDataObject dataObj, DBDataTransaction transaction)
	{
		return GetObjectAdapter(dataObj.GetType()).Delete(dataObj, transaction);
	}

	public bool Find(Type dataType, out ArrayList itemList)
	{
		DBDataObject dbObj = GetObjectAdapter(dataType);
		BaseDataObject dataObj = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
		if (dbObj != null)
		{
			if (dataObj == null)
			{
				dataObj = (BaseDataObject)Activator.CreateInstance(dataType);
				_dataObjectAdaptors[dataType.Name] = dataObj;
			}
			return dbObj.Select(null, dataObj, out itemList);
		}
		itemList = null;
		return false;
	}

	public BaseDataObject Find(Type dataType, string guid)
	{
		if (Find(dataType, BaseDataObject.FIELD_UNIQUEID, guid, out var itemList) && itemList.Count > 0)
		{
			return (BaseDataObject)itemList[0];
		}
		return null;
	}

	public BaseDataObject Find(Type dataType, string field, object value)
	{
		if (Find(dataType, field, value, out var itemList) && itemList.Count > 0)
		{
			return (BaseDataObject)itemList[0];
		}
		return null;
	}

	public BaseDataObject Find(Type dataType, string[] fields, object[] values)
	{
		if (Find(dataType, fields, values, SelectCriteria.Joins.and, out var itemList) && itemList.Count > 0)
		{
			return (BaseDataObject)itemList[0];
		}
		return null;
	}

	public bool Find(Type dataType, string field, object value, out ArrayList array)
	{
		SelectCriteria criteria = new SelectCriteria();
		criteria.AddCriteria(field, SelectCriteria.Operators.Equal, value);
		return Find(dataType, criteria, out array);
	}

	public bool Find(Type dataType, string[] fields, object[] values, SelectCriteria.Joins joinMode, out ArrayList array)
	{
		SelectCriteria criteria = new SelectCriteria();
		for (int i = 0; i < fields.Length; i++)
		{
			criteria.AddCriteria(joinMode, fields[i], SelectCriteria.Operators.Equal, values[i]);
		}
		return Find(dataType, criteria, out array);
	}

	public bool Find(Type dataType, SelectCriteria criteria, out ArrayList array)
	{
		DBDataObject dbObj = GetObjectAdapter(dataType);
		BaseDataObject dataObj = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
		if (dbObj == null)
		{
			array = null;
			return false;
		}
		if (dataObj == null)
		{
			dataObj = (BaseDataObject)Activator.CreateInstance(dataType);
			_dataObjectAdaptors[dataType.Name] = dataObj;
		}
		return dbObj.Select(criteria, dataObj, out array);
	}

	public bool LightFind(Type dataType, string field, object value, out ArrayList array)
	{
		SelectCriteria criteria = new SelectCriteria();
		criteria.AddCriteria(field, SelectCriteria.Operators.Equal, value);
		return LightFind(dataType, criteria, out array);
	}

	public BaseDataObject LightFind(Type dataType, string field, object value)
	{
		if (LightFind(dataType, field, value, out var list) && list.Count > 0)
		{
			return (BaseDataObject)list[0];
		}
		return null;
	}

	public bool LightFind(Type dataType, SelectCriteria criteria, out ArrayList array)
	{
		DBDataObject dbObj = GetObjectAdapter(dataType);
		BaseDataObject dataObj = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
		if (dbObj == null)
		{
			array = null;
			return false;
		}
		if (dataObj == null)
		{
			dataObj = (BaseDataObject)Activator.CreateInstance(dataType);
			_dataObjectAdaptors[dataType.Name] = dataObj;
		}
		return dbObj.LightSelect(criteria, dataObj, out array);
	}

	public bool DeleteTest(string testID, DBDataTransaction transaction)
	{
		bool succ = true;
		ClassNameList classNameList = new ClassNameList();
		try
		{
			for (int classNum = 0; classNum < classNameList.ClassList.Count; classNum++)
			{
				Type classType = Type.GetType(classNameList.ClassList[classNum]);
				if (!classType.BaseType.FullName.Equals("Persistence.DataObj.TestBased") || !GetInstance().LightFind(classType, TestBased.FIELD_TESTID, testID, out var itemList))
				{
					continue;
				}
				IEnumerator iter = itemList.GetEnumerator();
				while (iter.MoveNext())
				{
					if (transaction != null)
					{
						((BaseDataObject)iter.Current).Delete(transaction);
					}
					else
					{
						((BaseDataObject)iter.Current).Delete();
					}
				}
			}
		}
		catch (Exception ex)
		{
			_log.Error("Error in delete sequence.", ex);
			succ = false;
		}
		return succ;
	}

	public bool CalcVal(Type dataType, SelectCriteria criteria, SelectFunc func, out ArrayList array)
	{
		DBDataObject dbObj = GetObjectAdapter(dataType);
		if (dbObj == null)
		{
			array = null;
			return false;
		}
		return dbObj.SelectVal(criteria, func, out array);
	}

	public bool UpdateDatabaseSchema(ClassNameList classList)
	{
		List<string> classNamesFromDb = new List<string>();
		using (IDbConnection conn = CreateConnection())
		{
			conn.ConnectionString = ConnectionString;
			conn.Open();
			IDbCommand dbCommand = CreateCommand();
			dbCommand.CommandText = "SHOW TABLES";
			dbCommand.Connection = conn;
			using (IDataReader reader = dbCommand.ExecuteReader())
			{
				while (reader.Read())
				{
					string tblname = reader.GetString(0);
					classNamesFromDb.Add(tblname.ToUpper());
				}
			}
			conn.Close();
		}
		for (int i = 0; i < classList.ClassList.Count; i++)
		{
			int lastDotPos = classList.ClassList[i].LastIndexOf('.');
			string classNamespace = classList.ClassList[i].Substring(0, lastDotPos);
			string className = classList.ClassList[i].Substring(lastDotPos + 1);
			if (!ExistString(classNamesFromDb, className.ToUpper()))
			{
				if (!CreateTable(className, classNamespace))
				{
					return false;
				}
			}
			else if (!CheckTableDefintion(className, classNamespace))
			{
				return false;
			}
		}
		return true;
	}

	private void AddFieldToCreate(DBField field, ref StringBuilder sqlStr, ref List<string> indexList)
	{
		sqlStr.Append(field.FieldName);
		if (string.Compare(field.ValueType, "String") == 0)
		{
			sqlStr.Append(" VARCHAR");
		}
		else
		{
			sqlStr.AppendFormat(" {0}", field.ValueType);
		}
		if (field.Length > 1)
		{
			sqlStr.AppendFormat("({0})", field.Length);
		}
		if (field.PrimaryKey)
		{
			sqlStr.Append(" PRIMARY KEY");
		}
		else if (field.IndexKey)
		{
			sqlStr.Append(" NOT NULL");
			indexList.Add(field.FieldName);
		}
	}

	private bool CreateTable(string className, string classNamespace)
	{
		StringBuilder sqlCreateTable = new StringBuilder();
		sqlCreateTable.AppendFormat("Create table {0} (", className);
		List<string> indexList = new List<string>();
		DBField[] fields = GetObjectAdapter(className, classNamespace).GetFields();
		for (int j = 0; j < fields.Length; j++)
		{
			AddFieldToCreate(fields[j], ref sqlCreateTable, ref indexList);
			sqlCreateTable.Append(", ");
		}
		sqlCreateTable.Remove(sqlCreateTable.Length - 2, 2);
		sqlCreateTable.Append(")");
		using (IDbConnection conn = CreateConnection())
		{
			conn.ConnectionString = _connectionString;
			conn.Open();
			using (IDbCommand createTableCmd = CreateCommand())
			{
				createTableCmd.CommandText = sqlCreateTable.ToString();
				createTableCmd.Connection = conn;
				try
				{
					if (createTableCmd.ExecuteNonQuery() == -1)
					{
						return false;
					}
				}
				catch (Exception ex2)
				{
					_log.Error(ex2);
					return false;
				}
			}
			conn.Close();
		}
		if (indexList.Count != 0)
		{
			for (int i = 0; i < indexList.Count; i++)
			{
				StringBuilder sqlCreateIndex = new StringBuilder();
				sqlCreateIndex.AppendFormat("CREATE INDEX {0} on {1} (", "IDX_" + className + "_" + indexList[i], className);
				sqlCreateIndex.AppendFormat("{0}", indexList[i]);
				sqlCreateIndex.AppendFormat(")");
				using IDbConnection conn2 = CreateConnection();
				conn2.ConnectionString = _connectionString;
				conn2.Open();
				using IDbCommand createIdxCmd = CreateCommand();
				createIdxCmd.CommandText = sqlCreateIndex.ToString();
				createIdxCmd.Connection = conn2;
				try
				{
					int num = createIdxCmd.ExecuteNonQuery();
					conn2.Close();
					if (num == -1)
					{
						return false;
					}
				}
				catch (Exception ex)
				{
					_log.Error(ex);
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckTableDefintion(string className, string classNamespace)
	{
		StringBuilder strQuery = new StringBuilder();
		strQuery.AppendFormat("SELECT * FROM {0}", className);
		DataTable dataTable;
		using (IDbConnection conn = CreateConnection())
		{
			conn.ConnectionString = _connectionString;
			conn.Open();
			using (IDbCommand cmd = CreateCommand())
			{
				cmd.CommandText = strQuery.ToString();
				cmd.Connection = conn;
				using IDataReader rdr = cmd.ExecuteReader();
				dataTable = rdr.GetSchemaTable();
				rdr.Close();
			}
			conn.Close();
		}
		DBField[] fields = GetObjectAdapter(className, classNamespace).GetFields();
		for (int i = 0; i < fields.Length; i++)
		{
			if (!CheckAndUpdateField(className, fields[i], dataTable))
			{
				return false;
			}
		}
		if (!CheckIndexList(className, fields))
		{
			return false;
		}
		return true;
	}

	private bool CheckAndUpdateField(string tableName, DBField field, DataTable dataTable)
	{
		DataRow row = null;
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			if (row != null)
			{
				break;
			}
			if (string.Compare((string)dataTable.Rows[i]["ColumnName"], field.FieldName) == 0)
			{
				row = dataTable.Rows[i];
			}
		}
		if (row == null)
		{
			AddColumnToTable(tableName, field);
		}
		else
		{
			CheckColumnDefinition(tableName, field, row);
		}
		return true;
	}

	private bool AddColumnToTable(string tableName, DBField field)
	{
		StringBuilder sqlAlter = new StringBuilder();
		sqlAlter.AppendFormat("Alter table {0} add ", tableName);
		List<string> index = new List<string>();
		AddFieldToCreate(field, ref sqlAlter, ref index);
		using (IDbConnection dbConnection = CreateConnection())
		{
			dbConnection.ConnectionString = _connectionString;
			dbConnection.Open();
			using IDbCommand dbCommand = CreateCommand();
			dbCommand.CommandText = sqlAlter.ToString();
			dbCommand.Connection = dbConnection;
			try
			{
				int num = dbCommand.ExecuteNonQuery();
				dbConnection.Close();
				if (num == -1)
				{
					return false;
				}
			}
			catch (Exception e2)
			{
				_log.Error(e2);
				return false;
			}
		}
		if (index.Count > 0)
		{
			StringBuilder sqlIndexQuery = new StringBuilder();
			sqlIndexQuery.AppendFormat("Create Index {0} on {1} ({2})", field.FieldName + "_idx", tableName, field.FieldName);
			using IDbConnection conn = CreateConnection();
			conn.ConnectionString = _connectionString;
			conn.Open();
			using IDbCommand cmd = CreateCommand();
			cmd.CommandText = sqlIndexQuery.ToString();
			cmd.Connection = conn;
			try
			{
				int num2 = cmd.ExecuteNonQuery();
				conn.Close();
				if (num2 == -1)
				{
					return false;
				}
			}
			catch (Exception e)
			{
				_log.Error(e);
				return false;
			}
		}
		return true;
	}

	private bool CheckColumnDefinition(string tableName, DBField field, DataRow row)
	{
		if (string.Compare(GetDbType(((Type)row["DataType"]).Name), field.ValueType) != 0)
		{
			StringBuilder errMsg = new StringBuilder();
			errMsg.AppendFormat("Error in type definiton.\n Database type {0} is not the same as DBclass definition {1}.\n", ((Type)row["DataType"]).Name, field.ValueType);
			errMsg.AppendFormat("in arrtibute {0} of table {1}.", field.FieldName, tableName);
			_log.Error(errMsg.ToString());
		}
		return true;
	}

	private bool CheckIndexList(string tableName, DBField[] fields)
	{
		List<string> keyList = new List<string>(fields.Length);
		string sqlShowIndexes = "Show index from " + tableName;
		using (IDbConnection conn = CreateConnection())
		{
			conn.ConnectionString = _connectionString;
			conn.Open();
			using IDbCommand cmd = CreateCommand();
			cmd.CommandText = sqlShowIndexes;
			cmd.Connection = conn;
			try
			{
				using (IDataReader rdr = cmd.ExecuteReader())
				{
					while (rdr.Read())
					{
						keyList.Add((string)rdr["column_name"]);
					}
					rdr.Close();
				}
				conn.Close();
			}
			catch (Exception e)
			{
				_log.Error(e);
				return false;
			}
		}
		for (int i = 0; i < fields.Length; i++)
		{
			if (!fields[i].IndexKey || ExistString(keyList, fields[i].FieldName))
			{
				continue;
			}
			StringBuilder sqlCreateIndex = new StringBuilder();
			sqlCreateIndex.AppendFormat("CREATE INDEX {0} on {1} (", "IDX_" + tableName + "_" + fields[i].FieldName, tableName);
			sqlCreateIndex.AppendFormat("{0}", fields[i].FieldName);
			sqlCreateIndex.AppendFormat(")");
			using IDbConnection conn2 = CreateConnection();
			conn2.ConnectionString = _connectionString;
			conn2.Open();
			using IDbCommand createIdxCmd = CreateCommand();
			createIdxCmd.CommandText = sqlCreateIndex.ToString();
			createIdxCmd.Connection = conn2;
			try
			{
				int num = createIdxCmd.ExecuteNonQuery();
				conn2.Close();
				if (num == -1)
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				return false;
			}
		}
		return true;
	}

	private DBDataObject GetObjectAdapter(string dataTypeName, string dataNamespace)
	{
		DBDataObject dbObj = (DBDataObject)_dbObjectAdaptors[dataTypeName];
		if (dbObj == null)
		{
			string text = dataNamespace + ".DB";
			string typeName = "DB" + dataTypeName;
			dbObj = (DBDataObject)Activator.CreateInstance(Type.GetType(text + "." + typeName));
			_dbObjectAdaptors[dataTypeName] = dbObj;
		}
		return dbObj;
	}

	private DBDataObject GetObjectAdapter(Type dataType)
	{
		return GetObjectAdapter(dataType.Name, dataType.Namespace);
	}

	public static bool ExistString(List<string> list, string str)
	{
		return list.Exists((string s) => string.Compare(s, str) == 0);
	}

	private static string GetDbType(string fieldType)
	{
		if (string.Compare(fieldType, "String") == 0)
		{
			return "String";
		}
		if (string.Compare(fieldType, "bool") == 0)
		{
			return "BOOLEAN";
		}
		if (string.Compare(fieldType, "Boolean") == 0)
		{
			return "BOOLEAN";
		}
		if (string.Compare(fieldType, "SByte") == 0)
		{
			return "BOOLEAN";
		}
		if (string.Compare(fieldType, "Char") == 0)
		{
			return "TINYINT";
		}
		if (string.Compare(fieldType, "Int16") == 0)
		{
			return "SMALLINT";
		}
		if (string.Compare(fieldType, "Int32") == 0)
		{
			return "INTEGER";
		}
		if (string.Compare(fieldType, "Int64") == 0)
		{
			return "BIGINT";
		}
		if (string.Compare(fieldType, "float") == 0)
		{
			return "FLOAT";
		}
		if (string.Compare(fieldType, "Single") == 0)
		{
			return "FLOAT";
		}
		if (string.Compare(fieldType, "double") == 0)
		{
			return "DOUBLE";
		}
		if (string.Compare(fieldType, "DateTime") == 0)
		{
			return "DATETIME";
		}
		if (string.Compare(fieldType, "Date") == 0)
		{
			return "DATE";
		}
		return "String";
	}
}
