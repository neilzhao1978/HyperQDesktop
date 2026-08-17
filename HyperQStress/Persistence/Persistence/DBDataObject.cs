using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using log4net;

namespace Persistence
{
	public abstract class DBDataObject
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(DBDataObject));

		protected string _tableName;

		protected PersistenceLayer _factory;

		protected List<DBField> _parameters;

		public string TableName
		{
			get
			{
				return _tableName;
			}
			set
			{
				_tableName = value;
			}
		}

		public DBDataObject()
		{
			_factory = PersistenceLayer.GetInstance();
			_parameters = new List<DBField>();
			UpdateParameters();
		}

		protected virtual void UpdateParameters()
		{
			DBField item = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
		}

		public bool Update(BaseDataObject dataObj)
		{
			dataObj.Modified = DateTime.Now;
			using (IDbConnection dbConnection = _factory.CreateConnection())
			{
				dbConnection.ConnectionString = _factory.ConnectionString;
				dbConnection.Open();
				if (!CreateUpdateCommand(dataObj, out var cmd))
				{
					return false;
				}
				cmd.Connection = dbConnection;
				try
				{
					return cmd.ExecuteNonQuery() != -1;
				}
				catch (Exception message)
				{
					_log.Error(message);
					return false;
				}
				finally
				{
					dbConnection.Close();
				}
			}
		}

		public bool Update(BaseDataObject dataObj, DBDataTransaction transaction)
		{
			List<string> list = new List<string>();
			Hashtable values = dataObj.GetValues();
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.IsReference)
				{
					list.Add((string)values[dBField.FieldName + "_ref"]);
				}
			}
			if (!CreateUpdateCommand(dataObj, out var cmd, deleteRef: false))
			{
				return false;
			}
			transaction.AddCommand(cmd, list);
			return true;
		}

		public bool Insert(BaseDataObject dataObj)
		{
			using (IDbConnection dbConnection = _factory.CreateConnection())
			{
				dbConnection.ConnectionString = _factory.ConnectionString;
				dbConnection.Open();
				if (!CreateInsertCommand(dataObj, out var cmd))
				{
					return false;
				}
				cmd.Connection = dbConnection;
				try
				{
					int num = cmd.ExecuteNonQuery();
					if (num != -1)
					{
						dataObj.IsNew = false;
					}
					return num != -1;
				}
				catch (Exception message)
				{
					_log.Error(message);
					return false;
				}
				finally
				{
					dbConnection.Close();
				}
			}
		}

		public bool Insert(BaseDataObject dataObj, DBDataTransaction transaction)
		{
			if (!CreateInsertCommand(dataObj, out var cmd))
			{
				return false;
			}
			transaction.AddCommand(cmd, null);
			return true;
		}

		public bool Delete(BaseDataObject dataObj)
		{
			using (IDbConnection dbConnection = _factory.CreateConnection())
			{
				dbConnection.ConnectionString = _factory.ConnectionString;
				dbConnection.Open();
				List<string> refList = new List<string>();
				IDbCommand dbCommand = CreateDeleteCommand(dataObj, ref refList);
				dbCommand.Connection = dbConnection;
				try
				{
					if (dbCommand.ExecuteNonQuery() == -1)
					{
						bool result = true;
						for (int i = 0; i < refList.Count; i++)
						{
							if (!_factory.RefAccess.RemoveReference(refList[i]))
							{
								result = false;
							}
						}
						return result;
					}
					return false;
				}
				catch (Exception message)
				{
					_log.Error(message);
					return false;
				}
				finally
				{
					dbConnection.Close();
				}
			}
		}

		public bool Delete(BaseDataObject dataObj, DBDataTransaction transaction)
		{
			List<string> refList = new List<string>();
			IDbCommand cmd;
			if ((cmd = CreateDeleteCommand(dataObj, ref refList)) == null)
			{
				return false;
			}
			transaction.AddCommand(cmd, refList);
			return true;
		}

		public bool Select(SelectCriteria criteria, BaseDataObject dataObj, out ArrayList itemList)
		{
			return Select(criteria, dataObj, out itemList, withReferences: true);
		}

		public bool LightSelect(SelectCriteria criteria, BaseDataObject dataObj, out ArrayList itemList)
		{
			return Select(criteria, dataObj, out itemList, withReferences: false);
		}

		public bool Select(SelectCriteria criteria, BaseDataObject dataObj, out ArrayList itemList, bool withReferences)
		{
			itemList = new ArrayList();
			bool result = true;
			Hashtable hashtable = new Hashtable();
			for (int i = 0; i < _parameters.Count; i++)
			{
				if (_parameters[i].IsReference)
				{
					hashtable.Add(_parameters[i].FieldName, _parameters[i].RefSaveType);
				}
			}
			using (IDbConnection dbConnection = _factory.CreateConnection())
			{
				dbConnection.ConnectionString = _factory.ConnectionString;
				dbConnection.Open();
				IDbCommand dbCommand = CreateSelectCommand(criteria);
				dbCommand.Connection = dbConnection;
				try
				{
					using (IDataReader dataReader = dbCommand.ExecuteReader())
					{
						while (dataReader.Read())
						{
							BaseDataObject baseDataObject = dataObj.CreateInstance();
							ArrayList keys = baseDataObject.GetKeys();
							Hashtable values = baseDataObject.GetValues();
							IEnumerator enumerator = keys.GetEnumerator();
							while (enumerator.MoveNext())
							{
								try
								{
									if (hashtable[enumerator.Current] != null)
									{
										object obj = dataReader[(string)enumerator.Current];
										if (obj == DBNull.Value)
										{
											continue;
										}
										string text = (string)obj;
										values[(string)enumerator.Current + "_ref"] = text;
										if (withReferences)
										{
											object obj2 = _factory.RefAccess.LoadItem(text, (DBField.SaveType)hashtable[enumerator.Current]);
											if (obj2 == null)
											{
												return false;
											}
											values[enumerator.Current] = obj2;
										}
										continue;
									}
									values[enumerator.Current] = dataReader[(string)enumerator.Current];
								}
								catch (Exception message)
								{
									_log.Error(message);
									values[enumerator.Current] = null;
									result = false;
								}
							}
							baseDataObject.UpdateProperties();
							baseDataObject.IsNew = false;
							itemList.Add(baseDataObject);
						}
					}
				}
				catch (Exception message2)
				{
					_log.Error(message2);
					result = false;
				}
				finally
				{
					dbConnection.Close();
				}
			}
			return result;
		}

		public bool SelectVal(SelectCriteria criteria, SelectFunc func, out ArrayList itemList)
		{
			itemList = new ArrayList();
			using (IDbConnection dbConnection = _factory.CreateConnection())
			{
				dbConnection.ConnectionString = _factory.ConnectionString;
				dbConnection.Open();
				IDbCommand dbCommand = CreateSelectCommand(criteria, func);
				dbCommand.Connection = dbConnection;
				try
				{
					using (IDataReader dataReader = dbCommand.ExecuteReader())
					{
						while (dataReader.Read())
						{
							if (dataReader[0] == DBNull.Value)
							{
								itemList.Add(null);
							}
							else
							{
								itemList.Add(dataReader[0]);
							}
						}
					}
				}
				catch (Exception message)
				{
					_log.Error(message);
					return false;
				}
			}
			return true;
		}

		public DBField[] GetFields()
		{
			int count = _parameters.Count;
			if (count == 0)
			{
				return null;
			}
			DBField[] array = new DBField[count];
			for (int i = 0; i < _parameters.Count; i++)
			{
				array[i] = _parameters[i];
			}
			return array;
		}

		protected bool CreateInsertCommand(BaseDataObject dataObject, out IDbCommand cmd)
		{
			cmd = _factory.CreateCommand();
			Hashtable values = dataObject.GetValues();
			StringBuilder stringBuilder = new StringBuilder("Insert into " + TableName + " (");
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				stringBuilder.Append(dBField.FieldName);
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append(") values (");
			IEnumerator enumerator2 = _parameters.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				DBField dBField2 = (DBField)enumerator2.Current;
				if (!dBField2.IsReference)
				{
					object obj = values[dBField2.FieldName];
					if (obj == null)
					{
						stringBuilder.Append("null");
					}
					else if (dBField2.ValueType.Equals("String"))
					{
						stringBuilder.Append("'");
						string text = ((string)obj).Replace("\\", "\\\\");
						text = text.Replace("'", "\\'");
						stringBuilder.Append(text.ToString());
						stringBuilder.Append("'");
					}
					else if (dBField2.ValueType.Equals("DATETIME"))
					{
						stringBuilder.Append("'");
						stringBuilder.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { obj });
						stringBuilder.Append("'");
					}
					else
					{
						stringBuilder.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { obj });
					}
				}
				else
				{
					string text2 = _factory.RefAccess.SaveItem(TableName, dBField2.FieldName, values[dBField2.FieldName], dBField2.RefSaveType, null);
					if (text2 == null)
					{
						stringBuilder.Append("null");
					}
					else
					{
						stringBuilder.Append("'");
						string text3 = text2.Replace("\\", "\\\\");
						stringBuilder.Append(text3.ToString());
						stringBuilder.Append("'");
						string key = dBField2.FieldName + "_ref";
						if (values[key] == null)
						{
							values.Add(key, text2);
						}
						else
						{
							values[key] = text2;
						}
					}
				}
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append(")");
			cmd.CommandText = stringBuilder.ToString();
			return true;
		}

		protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd, bool deleteRef)
		{
			cmd = _factory.CreateCommand();
			Hashtable values = dataObject.GetValues();
			StringBuilder stringBuilder = new StringBuilder("Update " + TableName + " set ");
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.FieldName.Equals("UniqueId"))
				{
					continue;
				}
				stringBuilder.Append(dBField.FieldName);
				stringBuilder.Append(" = ");
				if (!dBField.IsReference)
				{
					object obj = values[dBField.FieldName];
					if (obj == null)
					{
						stringBuilder.Append("null");
					}
					else if (dBField.ValueType.Equals("String"))
					{
						stringBuilder.Append("'");
						string text = ((string)obj).Replace("\\", "\\\\");
						text = text.Replace("'", "\\'");
						stringBuilder.Append(text.ToString());
						stringBuilder.Append("'");
					}
					else if (dBField.ValueType.Equals("DATETIME"))
					{
						stringBuilder.Append("'");
						stringBuilder.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { obj });
						stringBuilder.Append("'");
					}
					else
					{
						stringBuilder.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { obj });
					}
				}
				else
				{
					string fileName = (string)values[dBField.FieldName + "_ref"];
					string text2 = _factory.RefAccess.SaveItem(TableName, dBField.FieldName, values[dBField.FieldName], dBField.RefSaveType, fileName);
					if (text2 == null)
					{
						stringBuilder.Append("null");
					}
					else
					{
						values[dBField.FieldName + "_ref"] = text2;
						stringBuilder.Append("'");
						string text3 = text2.Replace("\\", "\\\\");
						stringBuilder.Append(text3.ToString());
						stringBuilder.Append("'");
					}
				}
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.AppendFormat(" where UniqueId = '{0}'", values["UniqueId"].ToString());
			cmd.CommandText = stringBuilder.ToString();
			return true;
		}

		protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd)
		{
			return CreateUpdateCommand(dataObject, out cmd, deleteRef: true);
		}

		protected IDbCommand CreateSelectCommand(SelectCriteria criteria)
		{
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder stringBuilder = new StringBuilder("Select * from " + TableName);
			if (criteria != null && criteria.ToString().Length > 0)
			{
				stringBuilder.AppendFormat(criteria.ToString());
			}
			dbCommand.CommandText = stringBuilder.ToString();
			return dbCommand;
		}

		protected IDbCommand CreateSelectCommand(SelectCriteria criteria, SelectFunc func)
		{
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder stringBuilder = new StringBuilder("Select " + func.GetClause() + " from " + TableName);
			if (criteria != null && criteria.ToString().Length > 0)
			{
				stringBuilder.AppendFormat(criteria.ToString());
			}
			dbCommand.CommandText = stringBuilder.ToString();
			return dbCommand;
		}

		protected IDbCommand CreateDeleteCommand(BaseDataObject dataObject, ref List<string> refList)
		{
			Hashtable values = dataObject.GetValues();
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.IsReference)
				{
					string item = (string)values[dBField.FieldName + "_ref"];
					refList.Add(item);
				}
			}
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder stringBuilder = new StringBuilder("Delete from " + TableName + " where ");
			stringBuilder.AppendFormat("UniqueId = '{0}'", dataObject.GetValues()["UniqueId"].ToString());
			dbCommand.CommandText = stringBuilder.ToString();
			return dbCommand;
		}
	}
}
