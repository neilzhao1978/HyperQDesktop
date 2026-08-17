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
			DBField uniqueIdField = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
			_parameters.Add(uniqueIdField);
			DBField createdField = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(createdField);
			DBField modifiedField = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(modifiedField);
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
			List<string> refList = new List<string>();
			Hashtable values = dataObj.GetValues();
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.IsReference)
				{
					refList.Add((string)values[dBField.FieldName + "_ref"]);
				}
			}
			if (!CreateUpdateCommand(dataObj, out var cmd, deleteRef: false))
			{
				return false;
			}
			transaction.AddCommand(cmd, refList);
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
					int rowsAffected = cmd.ExecuteNonQuery();
					if (rowsAffected != -1)
					{
						dataObj.IsNew = false;
					}
					return rowsAffected != -1;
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
						bool success = true;
						for (int i = 0; i < refList.Count; i++)
						{
							if (!_factory.RefAccess.RemoveReference(refList[i]))
							{
								success = false;
							}
						}
						return success;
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
			bool success = true;
			Hashtable refSaveTypes = new Hashtable();
			for (int i = 0; i < _parameters.Count; i++)
			{
				if (_parameters[i].IsReference)
				{
					refSaveTypes.Add(_parameters[i].FieldName, _parameters[i].RefSaveType);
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
									if (refSaveTypes[enumerator.Current] != null)
									{
										object rawValue = dataReader[(string)enumerator.Current];
										if (rawValue == DBNull.Value)
										{
											continue;
										}
										string refId = (string)rawValue;
										values[(string)enumerator.Current + "_ref"] = refId;
										if (withReferences)
										{
											object loadedItem = _factory.RefAccess.LoadItem(refId, (DBField.SaveType)refSaveTypes[enumerator.Current]);
											if (loadedItem == null)
											{
												return false;
											}
											values[enumerator.Current] = loadedItem;
										}
										continue;
									}
									values[enumerator.Current] = dataReader[(string)enumerator.Current];
								}
								catch (Exception message)
								{
									_log.Error(message);
									values[enumerator.Current] = null;
									success = false;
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
					success = false;
				}
				finally
				{
					dbConnection.Close();
				}
			}
			return success;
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
			DBField[] fields = new DBField[count];
			for (int i = 0; i < _parameters.Count; i++)
			{
				fields[i] = _parameters[i];
			}
			return fields;
		}

		protected bool CreateInsertCommand(BaseDataObject dataObject, out IDbCommand cmd)
		{
			cmd = _factory.CreateCommand();
			Hashtable values = dataObject.GetValues();
			StringBuilder sql = new StringBuilder("Insert into " + TableName + " (");
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				sql.Append(dBField.FieldName);
				sql.Append(",");
			}
			sql.Remove(sql.Length - 1, 1);
			sql.Append(") values (");
			IEnumerator enumerator2 = _parameters.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				DBField dBField2 = (DBField)enumerator2.Current;
				if (!dBField2.IsReference)
				{
					object fieldValue = values[dBField2.FieldName];
					if (fieldValue == null)
					{
						sql.Append("null");
					}
					else if (dBField2.ValueType.Equals("String"))
					{
						sql.Append("'");
						string escaped = ((string)fieldValue).Replace("\\", "\\\\");
						escaped = escaped.Replace("'", "\\'");
						sql.Append(escaped.ToString());
						sql.Append("'");
					}
					else if (dBField2.ValueType.Equals("DATETIME"))
					{
						sql.Append("'");
						sql.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { fieldValue });
						sql.Append("'");
					}
					else
					{
						sql.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { fieldValue });
					}
				}
				else
				{
					string refId = _factory.RefAccess.SaveItem(TableName, dBField2.FieldName, values[dBField2.FieldName], dBField2.RefSaveType, null);
					if (refId == null)
					{
						sql.Append("null");
					}
					else
					{
						sql.Append("'");
						string escapedRef = refId.Replace("\\", "\\\\");
						sql.Append(escapedRef.ToString());
						sql.Append("'");
						string key = dBField2.FieldName + "_ref";
						if (values[key] == null)
						{
							values.Add(key, refId);
						}
						else
						{
							values[key] = refId;
						}
					}
				}
				sql.Append(",");
			}
			sql.Remove(sql.Length - 1, 1);
			sql.Append(")");
			cmd.CommandText = sql.ToString();
			return true;
		}

		protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd, bool deleteRef)
		{
			cmd = _factory.CreateCommand();
			Hashtable values = dataObject.GetValues();
			StringBuilder sql = new StringBuilder("Update " + TableName + " set ");
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.FieldName.Equals("UniqueId"))
				{
					continue;
				}
				sql.Append(dBField.FieldName);
				sql.Append(" = ");
				if (!dBField.IsReference)
				{
					object fieldValue = values[dBField.FieldName];
					if (fieldValue == null)
					{
						sql.Append("null");
					}
					else if (dBField.ValueType.Equals("String"))
					{
						sql.Append("'");
						string escaped = ((string)fieldValue).Replace("\\", "\\\\");
						escaped = escaped.Replace("'", "\\'");
						sql.Append(escaped.ToString());
						sql.Append("'");
					}
					else if (dBField.ValueType.Equals("DATETIME"))
					{
						sql.Append("'");
						sql.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { fieldValue });
						sql.Append("'");
					}
					else
					{
						sql.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { fieldValue });
					}
				}
				else
				{
					string fileName = (string)values[dBField.FieldName + "_ref"];
					string refId = _factory.RefAccess.SaveItem(TableName, dBField.FieldName, values[dBField.FieldName], dBField.RefSaveType, fileName);
					if (refId == null)
					{
						sql.Append("null");
					}
					else
					{
						values[dBField.FieldName + "_ref"] = refId;
						sql.Append("'");
						string escapedRef = refId.Replace("\\", "\\\\");
						sql.Append(escapedRef.ToString());
						sql.Append("'");
					}
				}
				sql.Append(",");
			}
			sql.Remove(sql.Length - 1, 1);
			sql.AppendFormat(" where UniqueId = '{0}'", values["UniqueId"].ToString());
			cmd.CommandText = sql.ToString();
			return true;
		}

		protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd)
		{
			return CreateUpdateCommand(dataObject, out cmd, deleteRef: true);
		}

		protected IDbCommand CreateSelectCommand(SelectCriteria criteria)
		{
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder sql = new StringBuilder("Select * from " + TableName);
			if (criteria != null && criteria.ToString().Length > 0)
			{
				sql.AppendFormat(criteria.ToString());
			}
			dbCommand.CommandText = sql.ToString();
			return dbCommand;
		}

		protected IDbCommand CreateSelectCommand(SelectCriteria criteria, SelectFunc func)
		{
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder sql = new StringBuilder("Select " + func.GetClause() + " from " + TableName);
			if (criteria != null && criteria.ToString().Length > 0)
			{
				sql.AppendFormat(criteria.ToString());
			}
			dbCommand.CommandText = sql.ToString();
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
					string refId = (string)values[dBField.FieldName + "_ref"];
					refList.Add(refId);
				}
			}
			IDbCommand dbCommand = _factory.CreateCommand();
			StringBuilder sql = new StringBuilder("Delete from " + TableName + " where ");
			sql.AppendFormat("UniqueId = '{0}'", dataObject.GetValues()["UniqueId"].ToString());
			dbCommand.CommandText = sql.ToString();
			return dbCommand;
		}
	}
}
