using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CommonUtils;
using Persistence.DataObj;
using log4net;

namespace Persistence
{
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
			string serverIP = iniFile.ReadValue("SQLServer", "IP", MySqlConnectionNetDbProvider.DEFUALT_DB_HOST);
			string dbName = iniFile.ReadValue("SQLServer", "DB", MySqlConnectionNetDbProvider.DEFUALT_DB_NAME);
			_providerFactory = new MySqlConnectionNetDbProvider(serverIP, dbName);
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
				Exception missingTestIdError = new Exception();
				_log.Error(missingTestIdError);
			}
			DBDataObject objectAdapter = GetObjectAdapter(dataObj.GetType());
			bool unusedFlag = false;
			if (dataObj.IsNew)
			{
				return objectAdapter.Insert(dataObj);
			}
			return objectAdapter.Update(dataObj);
		}

		public bool Update(BaseDataObject dataObj, DBDataTransaction transaction)
		{
			DBDataObject objectAdapter = GetObjectAdapter(dataObj.GetType());
			bool unusedFlag = false;
			if (dataObj.IsNew)
			{
				return objectAdapter.Insert(dataObj, transaction);
			}
			return objectAdapter.Update(dataObj, transaction);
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
			DBDataObject objectAdapter = GetObjectAdapter(dataType);
			BaseDataObject dataObjAdaptor = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
			if (objectAdapter != null)
			{
				if (dataObjAdaptor == null)
				{
					dataObjAdaptor = (BaseDataObject)Activator.CreateInstance(dataType);
					_dataObjectAdaptors[dataType.Name] = dataObjAdaptor;
				}
				return objectAdapter.Select(null, dataObjAdaptor, out itemList);
			}
			itemList = null;
			return false;
		}

		public BaseDataObject Find(Type dataType, string guid)
		{
			if (Find(dataType, BaseDataObject.FIELD_UNIQUEID, guid, out var foundItems) && foundItems.Count > 0)
			{
				return (BaseDataObject)foundItems[0];
			}
			return null;
		}

		public BaseDataObject Find(Type dataType, string field, object value)
		{
			if (Find(dataType, field, value, out var foundItems) && foundItems.Count > 0)
			{
				return (BaseDataObject)foundItems[0];
			}
			return null;
		}

		public BaseDataObject Find(Type dataType, string[] fields, object[] values)
		{
			if (Find(dataType, fields, values, SelectCriteria.Joins.and, out var foundItems) && foundItems.Count > 0)
			{
				return (BaseDataObject)foundItems[0];
			}
			return null;
		}

		public bool Find(Type dataType, string field, object value, out ArrayList array)
		{
			SelectCriteria selectCriteria = new SelectCriteria();
			selectCriteria.AddCriteria(field, SelectCriteria.Operators.Equal, value);
			return Find(dataType, selectCriteria, out array);
		}

		public bool Find(Type dataType, string[] fields, object[] values, SelectCriteria.Joins joinMode, out ArrayList array)
		{
			SelectCriteria selectCriteria = new SelectCriteria();
			for (int i = 0; i < fields.Length; i++)
			{
				selectCriteria.AddCriteria(joinMode, fields[i], SelectCriteria.Operators.Equal, values[i]);
			}
			return Find(dataType, selectCriteria, out array);
		}

		public bool Find(Type dataType, SelectCriteria criteria, out ArrayList array)
		{
			DBDataObject objectAdapter = GetObjectAdapter(dataType);
			BaseDataObject dataObjAdaptor = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
			if (objectAdapter == null)
			{
				array = null;
				return false;
			}
			if (dataObjAdaptor == null)
			{
				dataObjAdaptor = (BaseDataObject)Activator.CreateInstance(dataType);
				_dataObjectAdaptors[dataType.Name] = dataObjAdaptor;
			}
			return objectAdapter.Select(criteria, dataObjAdaptor, out array);
		}

		public bool LightFind(Type dataType, string field, object value, out ArrayList array)
		{
			SelectCriteria selectCriteria = new SelectCriteria();
			selectCriteria.AddCriteria(field, SelectCriteria.Operators.Equal, value);
			return LightFind(dataType, selectCriteria, out array);
		}

		public BaseDataObject LightFind(Type dataType, string field, object value)
		{
			if (LightFind(dataType, field, value, out var foundItems) && foundItems.Count > 0)
			{
				return (BaseDataObject)foundItems[0];
			}
			return null;
		}

		public bool LightFind(Type dataType, SelectCriteria criteria, out ArrayList array)
		{
			DBDataObject objectAdapter = GetObjectAdapter(dataType);
			BaseDataObject dataObjAdaptor = (BaseDataObject)_dataObjectAdaptors[dataType.Name];
			if (objectAdapter == null)
			{
				array = null;
				return false;
			}
			if (dataObjAdaptor == null)
			{
				dataObjAdaptor = (BaseDataObject)Activator.CreateInstance(dataType);
				_dataObjectAdaptors[dataType.Name] = dataObjAdaptor;
			}
			return objectAdapter.LightSelect(criteria, dataObjAdaptor, out array);
		}

		public bool DeleteTest(string testID, DBDataTransaction transaction)
		{
			bool success = true;
			ClassNameList classNameList = new ClassNameList();
			try
			{
				for (int i = 0; i < classNameList.ClassList.Count; i++)
				{
					Type type = Type.GetType(classNameList.ClassList[i]);
					if (!type.BaseType.FullName.Equals("Persistence.DataObj.TestBased") || !GetInstance().LightFind(type, TestBased.FIELD_TESTID, testID, out var testObjects))
					{
						continue;
					}
					IEnumerator enumerator = testObjects.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (transaction != null)
						{
							((BaseDataObject)enumerator.Current).Delete(transaction);
						}
						else
						{
							((BaseDataObject)enumerator.Current).Delete();
						}
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in delete sequence.", exception);
				success = false;
			}
			return success;
		}

		public bool CalcVal(Type dataType, SelectCriteria criteria, SelectFunc func, out ArrayList array)
		{
			DBDataObject objectAdapter = GetObjectAdapter(dataType);
			if (objectAdapter == null)
			{
				array = null;
				return false;
			}
			return objectAdapter.SelectVal(criteria, func, out array);
		}

		public bool UpdateDatabaseSchema(ClassNameList classList)
		{
			List<string> tableNames = new List<string>();
			using (IDbConnection dbConnection = CreateConnection())
			{
				dbConnection.ConnectionString = ConnectionString;
				dbConnection.Open();
				IDbCommand dbCommand = CreateCommand();
				dbCommand.CommandText = "SHOW TABLES";
				dbCommand.Connection = dbConnection;
				using (IDataReader dataReader = dbCommand.ExecuteReader())
				{
					while (dataReader.Read())
					{
						string tableName = dataReader.GetString(0);
						tableNames.Add(tableName.ToUpper());
					}
				}
				dbConnection.Close();
			}
			for (int i = 0; i < classList.ClassList.Count; i++)
			{
				int dotIndex = classList.ClassList[i].LastIndexOf('.');
				string classNamespace = classList.ClassList[i].Substring(0, dotIndex);
				string className = classList.ClassList[i].Substring(dotIndex + 1);
				if (!ExistString(tableNames, className.ToUpper()))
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
			StringBuilder sqlStr = new StringBuilder();
			sqlStr.AppendFormat("Create table {0} (", className);
			List<string> indexList = new List<string>();
			DBField[] fields = GetObjectAdapter(className, classNamespace).GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				AddFieldToCreate(fields[i], ref sqlStr, ref indexList);
				sqlStr.Append(", ");
			}
			sqlStr.Remove(sqlStr.Length - 2, 2);
			sqlStr.Append(")");
			using (IDbConnection dbConnection = CreateConnection())
			{
				dbConnection.ConnectionString = _connectionString;
				dbConnection.Open();
				using (IDbCommand dbCommand = CreateCommand())
				{
					dbCommand.CommandText = sqlStr.ToString();
					dbCommand.Connection = dbConnection;
					try
					{
						if (dbCommand.ExecuteNonQuery() == -1)
						{
							return false;
						}
					}
					catch (Exception createTableEx)
					{
						_log.Error(createTableEx);
						return false;
					}
				}
				dbConnection.Close();
			}
			if (indexList.Count != 0)
			{
				for (int j = 0; j < indexList.Count; j++)
				{
					StringBuilder indexSqlStr = new StringBuilder();
					indexSqlStr.AppendFormat("CREATE INDEX {0} on {1} (", "IDX_" + className + "_" + indexList[j], className);
					indexSqlStr.AppendFormat("{0}", indexList[j]);
					indexSqlStr.AppendFormat(")");
					using (IDbConnection indexConnection = CreateConnection())
					{
						indexConnection.ConnectionString = _connectionString;
						indexConnection.Open();
						using (IDbCommand indexCommand = CreateCommand())
						{
							indexCommand.CommandText = indexSqlStr.ToString();
							indexCommand.Connection = indexConnection;
							try
							{
								int rowsAffected = indexCommand.ExecuteNonQuery();
								indexConnection.Close();
								if (rowsAffected == -1)
								{
									return false;
								}
							}
							catch (Exception createIndexEx)
							{
								_log.Error(createIndexEx);
								return false;
							}
						}
					}
				}
			}
			return true;
		}

		private bool CheckTableDefintion(string className, string classNamespace)
		{
			StringBuilder selectSqlStr = new StringBuilder();
			selectSqlStr.AppendFormat("SELECT * FROM {0}", className);
			DataTable schemaTable;
			using (IDbConnection dbConnection = CreateConnection())
			{
				dbConnection.ConnectionString = _connectionString;
				dbConnection.Open();
				using (IDbCommand dbCommand = CreateCommand())
				{
					dbCommand.CommandText = selectSqlStr.ToString();
					dbCommand.Connection = dbConnection;
					using (IDataReader dataReader = dbCommand.ExecuteReader())
					{
						schemaTable = dataReader.GetSchemaTable();
						dataReader.Close();
					}
				}
				dbConnection.Close();
			}
			DBField[] fields = GetObjectAdapter(className, classNamespace).GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				if (!CheckAndUpdateField(className, fields[i], schemaTable))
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
			DataRow columnRow = null;
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (columnRow != null)
				{
					break;
				}
				if (string.Compare((string)dataTable.Rows[i]["ColumnName"], field.FieldName) == 0)
				{
					columnRow = dataTable.Rows[i];
				}
			}
			if (columnRow == null)
			{
				AddColumnToTable(tableName, field);
			}
			else
			{
				CheckColumnDefinition(tableName, field, columnRow);
			}
			return true;
		}

		private bool AddColumnToTable(string tableName, DBField field)
		{
			StringBuilder sqlStr = new StringBuilder();
			sqlStr.AppendFormat("Alter table {0} add ", tableName);
			List<string> indexList = new List<string>();
			AddFieldToCreate(field, ref sqlStr, ref indexList);
			using (IDbConnection dbConnection = CreateConnection())
			{
				dbConnection.ConnectionString = _connectionString;
				dbConnection.Open();
				using (IDbCommand dbCommand = CreateCommand())
				{
					dbCommand.CommandText = sqlStr.ToString();
					dbCommand.Connection = dbConnection;
					try
					{
						int rowsAffected = dbCommand.ExecuteNonQuery();
						dbConnection.Close();
						if (rowsAffected == -1)
						{
							return false;
						}
					}
					catch (Exception alterEx)
					{
						_log.Error(alterEx);
						return false;
					}
				}
			}
			if (indexList.Count > 0)
			{
				StringBuilder indexSqlStr = new StringBuilder();
				indexSqlStr.AppendFormat("Create Index {0} on {1} ({2})", field.FieldName + "_idx", tableName, field.FieldName);
				using (IDbConnection indexConnection = CreateConnection())
				{
					indexConnection.ConnectionString = _connectionString;
					indexConnection.Open();
					using (IDbCommand indexCommand = CreateCommand())
					{
						indexCommand.CommandText = indexSqlStr.ToString();
						indexCommand.Connection = indexConnection;
						try
						{
							int indexRowsAffected = indexCommand.ExecuteNonQuery();
							indexConnection.Close();
							if (indexRowsAffected == -1)
							{
								return false;
							}
						}
						catch (Exception indexEx)
						{
							_log.Error(indexEx);
							return false;
						}
					}
				}
			}
			return true;
		}

		private bool CheckColumnDefinition(string tableName, DBField field, DataRow row)
		{
			if (string.Compare(GetDbType(((Type)row["DataType"]).Name), field.ValueType) != 0)
			{
				StringBuilder errorMsg = new StringBuilder();
				errorMsg.AppendFormat("Error in type definiton.\n Database type {0} is not the same as DBclass definition {1}.\n", ((Type)row["DataType"]).Name, field.ValueType);
				errorMsg.AppendFormat("in arrtibute {0} of table {1}.", field.FieldName, tableName);
				_log.Error(errorMsg.ToString());
			}
			return true;
		}

		private bool CheckIndexList(string tableName, DBField[] fields)
		{
			List<string> indexedColumns = new List<string>(fields.Length);
			string commandText = "Show index from " + tableName;
			using (IDbConnection dbConnection = CreateConnection())
			{
				dbConnection.ConnectionString = _connectionString;
				dbConnection.Open();
				using (IDbCommand dbCommand = CreateCommand())
				{
					dbCommand.CommandText = commandText;
					dbCommand.Connection = dbConnection;
					try
					{
						using (IDataReader dataReader = dbCommand.ExecuteReader())
						{
							while (dataReader.Read())
							{
								indexedColumns.Add((string)dataReader["column_name"]);
							}
							dataReader.Close();
						}
						dbConnection.Close();
					}
					catch (Exception showIndexEx)
					{
						_log.Error(showIndexEx);
						return false;
					}
				}
			}
			for (int i = 0; i < fields.Length; i++)
			{
				if (!fields[i].IndexKey || ExistString(indexedColumns, fields[i].FieldName))
				{
					continue;
				}
				StringBuilder indexSqlStr = new StringBuilder();
				indexSqlStr.AppendFormat("CREATE INDEX {0} on {1} (", "IDX_" + tableName + "_" + fields[i].FieldName, tableName);
				indexSqlStr.AppendFormat("{0}", fields[i].FieldName);
				indexSqlStr.AppendFormat(")");
				using (IDbConnection indexConnection = CreateConnection())
				{
					indexConnection.ConnectionString = _connectionString;
					indexConnection.Open();
					using (IDbCommand indexCommand = CreateCommand())
					{
						indexCommand.CommandText = indexSqlStr.ToString();
						indexCommand.Connection = indexConnection;
						try
						{
							int rowsAffected = indexCommand.ExecuteNonQuery();
							indexConnection.Close();
							if (rowsAffected == -1)
							{
								return false;
							}
						}
						catch (Exception createIndexEx)
						{
							_log.Error(createIndexEx);
							return false;
						}
					}
				}
			}
			return true;
		}

		private DBDataObject GetObjectAdapter(string dataTypeName, string dataNamespace)
		{
			DBDataObject dbAdaptor = (DBDataObject)_dbObjectAdaptors[dataTypeName];
			if (dbAdaptor == null)
			{
				string dbNamespace = dataNamespace + ".DB";
				string dbClassName = "DB" + dataTypeName;
				dbAdaptor = (DBDataObject)Activator.CreateInstance(Type.GetType(dbNamespace + "." + dbClassName));
				_dbObjectAdaptors[dataTypeName] = dbAdaptor;
			}
			return dbAdaptor;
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
}
