using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using log4net;

namespace Persistence;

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
		DBField field0 = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
	}

	public bool Update(BaseDataObject dataObj)
	{
		dataObj.Modified = DateTime.Now;
		using IDbConnection conn = _factory.CreateConnection();
		conn.ConnectionString = _factory.ConnectionString;
		conn.Open();
		if (!CreateUpdateCommand(dataObj, out var cmd))
		{
			return false;
		}
		cmd.Connection = conn;
		try
		{
			return cmd.ExecuteNonQuery() != -1;
		}
		catch (Exception ex)
		{
			_log.Error(ex);
			return false;
		}
		finally
		{
			conn.Close();
		}
	}

	public bool Update(BaseDataObject dataObj, DBDataTransaction transaction)
	{
		List<string> oldRefList = new List<string>();
		Hashtable values = dataObj.GetValues();
		IEnumerator iter = _parameters.GetEnumerator();
		while (iter.MoveNext())
		{
			DBField field = (DBField)iter.Current;
			if (field.IsReference)
			{
				oldRefList.Add((string)values[field.FieldName + "_ref"]);
			}
		}
		if (!CreateUpdateCommand(dataObj, out var cmd, deleteRef: false))
		{
			return false;
		}
		transaction.AddCommand(cmd, oldRefList);
		return true;
	}

	public bool Insert(BaseDataObject dataObj)
	{
		using IDbConnection conn = _factory.CreateConnection();
		conn.ConnectionString = _factory.ConnectionString;
		conn.Open();
		if (!CreateInsertCommand(dataObj, out var cmd))
		{
			return false;
		}
		cmd.Connection = conn;
		try
		{
			int num = cmd.ExecuteNonQuery();
			if (num != -1)
			{
				dataObj.IsNew = false;
			}
			return num != -1;
		}
		catch (Exception ex)
		{
			_log.Error(ex);
			return false;
		}
		finally
		{
			conn.Close();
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
		using IDbConnection conn = _factory.CreateConnection();
		conn.ConnectionString = _factory.ConnectionString;
		conn.Open();
		List<string> referenceList = new List<string>();
		IDbCommand cmd = CreateDeleteCommand(dataObj, ref referenceList);
		cmd.Connection = conn;
		try
		{
			if (cmd.ExecuteNonQuery() == -1)
			{
				bool removeOk = true;
				for (int i = 0; i < referenceList.Count; i++)
				{
					if (!_factory.RefAccess.RemoveReference(referenceList[i]))
					{
						removeOk = false;
					}
				}
				return removeOk;
			}
			return false;
		}
		catch (Exception ex)
		{
			_log.Error(ex);
			return false;
		}
		finally
		{
			conn.Close();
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
		Hashtable fileParams = new Hashtable();
		for (int i = 0; i < _parameters.Count; i++)
		{
			if (_parameters[i].IsReference)
			{
				fileParams.Add(_parameters[i].FieldName, _parameters[i].RefSaveType);
			}
		}
		using (IDbConnection conn = _factory.CreateConnection())
		{
			conn.ConnectionString = _factory.ConnectionString;
			conn.Open();
			IDbCommand cmd = CreateSelectCommand(criteria);
			cmd.Connection = conn;
			try
			{
				using IDataReader reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					BaseDataObject obj = dataObj.CreateInstance();
					ArrayList keys = obj.GetKeys();
					Hashtable values = obj.GetValues();
					IEnumerator iter = keys.GetEnumerator();
					while (iter.MoveNext())
					{
						try
						{
							if (fileParams[iter.Current] != null)
							{
								object objref = reader[(string)iter.Current];
								if (objref == DBNull.Value)
								{
									continue;
								}
								string reference = (string)objref;
								values[(string)iter.Current + "_ref"] = reference;
								if (withReferences)
								{
									object arr = _factory.RefAccess.LoadItem(reference, (DBField.SaveType)fileParams[iter.Current]);
									if (arr == null)
									{
										return false;
									}
									values[iter.Current] = arr;
								}
								continue;
							}
							values[iter.Current] = reader[(string)iter.Current];
						}
						catch (Exception e)
						{
							_log.Error(e);
							values[iter.Current] = null;
							success = false;
						}
					}
					obj.UpdateProperties();
					obj.IsNew = false;
					itemList.Add(obj);
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				success = false;
			}
			finally
			{
				conn.Close();
			}
		}
		return success;
	}

	public bool SelectVal(SelectCriteria criteria, SelectFunc func, out ArrayList itemList)
	{
		itemList = new ArrayList();
		using (IDbConnection conn = _factory.CreateConnection())
		{
			conn.ConnectionString = _factory.ConnectionString;
			conn.Open();
			IDbCommand cmd = CreateSelectCommand(criteria, func);
			cmd.Connection = conn;
			try
			{
				using IDataReader reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					if (reader[0] == DBNull.Value)
					{
						itemList.Add(null);
					}
					else
					{
						itemList.Add(reader[0]);
					}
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

	public DBField[] GetFields()
	{
		int fieldNum = _parameters.Count;
		if (fieldNum == 0)
		{
			return null;
		}
		DBField[] fields = new DBField[fieldNum];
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
		StringBuilder cmdStr = new StringBuilder("Insert into " + TableName + " (");
		IEnumerator iter2 = _parameters.GetEnumerator();
		while (iter2.MoveNext())
		{
			DBField field2 = (DBField)iter2.Current;
			cmdStr.Append(field2.FieldName);
			cmdStr.Append(",");
		}
		cmdStr.Remove(cmdStr.Length - 1, 1);
		cmdStr.Append(") values (");
		IEnumerator iter = _parameters.GetEnumerator();
		while (iter.MoveNext())
		{
			DBField field = (DBField)iter.Current;
			if (!field.IsReference)
			{
				object val = values[field.FieldName];
				if (val == null)
				{
					cmdStr.Append("null");
				}
				else if (field.ValueType.Equals("String"))
				{
					cmdStr.Append("'");
					string strVal = ((string)val).Replace("\\", "\\\\");
					strVal = strVal.Replace("'", "\\'");
					cmdStr.Append(strVal.ToString());
					cmdStr.Append("'");
				}
				else if (field.ValueType.Equals("DATETIME"))
				{
					cmdStr.Append("'");
					cmdStr.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { val });
					cmdStr.Append("'");
				}
				else
				{
					cmdStr.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { val });
				}
			}
			else
			{
				string reference = _factory.RefAccess.SaveItem(TableName, field.FieldName, values[field.FieldName], field.RefSaveType, null);
				if (reference == null)
				{
					cmdStr.Append("null");
				}
				else
				{
					cmdStr.Append("'");
					string strReference = reference.Replace("\\", "\\\\");
					cmdStr.Append(strReference.ToString());
					cmdStr.Append("'");
					string key = field.FieldName + "_ref";
					if (values[key] == null)
					{
						values.Add(key, reference);
					}
					else
					{
						values[key] = reference;
					}
				}
			}
			cmdStr.Append(",");
		}
		cmdStr.Remove(cmdStr.Length - 1, 1);
		cmdStr.Append(")");
		cmd.CommandText = cmdStr.ToString();
		return true;
	}

	protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd, bool deleteRef)
	{
		cmd = _factory.CreateCommand();
		Hashtable values = dataObject.GetValues();
		StringBuilder cmdStr = new StringBuilder("Update " + TableName + " set ");
		IEnumerator iter = _parameters.GetEnumerator();
		while (iter.MoveNext())
		{
			DBField field = (DBField)iter.Current;
			if (field.FieldName.Equals("UniqueId"))
			{
				continue;
			}
			cmdStr.Append(field.FieldName);
			cmdStr.Append(" = ");
			if (!field.IsReference)
			{
				object val = values[field.FieldName];
				if (val == null)
				{
					cmdStr.Append("null");
				}
				else if (field.ValueType.Equals("String"))
				{
					cmdStr.Append("'");
					string strVal = ((string)val).Replace("\\", "\\\\");
					strVal = strVal.Replace("'", "\\'");
					cmdStr.Append(strVal.ToString());
					cmdStr.Append("'");
				}
				else if (field.ValueType.Equals("DATETIME"))
				{
					cmdStr.Append("'");
					cmdStr.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0:yyyy-MM-dd HH:mm:ss}", new object[1] { val });
					cmdStr.Append("'");
				}
				else
				{
					cmdStr.AppendFormat(SaveLocalization.SAVED_CULTURE, "{0}", new object[1] { val });
				}
			}
			else
			{
				string oldReference = (string)values[field.FieldName + "_ref"];
				string reference = _factory.RefAccess.SaveItem(TableName, field.FieldName, values[field.FieldName], field.RefSaveType, oldReference);
				if (reference == null)
				{
					cmdStr.Append("null");
				}
				else
				{
					values[field.FieldName + "_ref"] = reference;
					cmdStr.Append("'");
					string strReference = reference.Replace("\\", "\\\\");
					cmdStr.Append(strReference.ToString());
					cmdStr.Append("'");
				}
			}
			cmdStr.Append(",");
		}
		cmdStr.Remove(cmdStr.Length - 1, 1);
		cmdStr.AppendFormat(" where UniqueId = '{0}'", values["UniqueId"].ToString());
		cmd.CommandText = cmdStr.ToString();
		return true;
	}

	protected bool CreateUpdateCommand(BaseDataObject dataObject, out IDbCommand cmd)
	{
		return CreateUpdateCommand(dataObject, out cmd, deleteRef: true);
	}

	protected IDbCommand CreateSelectCommand(SelectCriteria criteria)
	{
		IDbCommand cmd = _factory.CreateCommand();
		StringBuilder cmdStr = new StringBuilder("Select * from " + TableName);
		if (criteria != null && criteria.ToString().Length > 0)
		{
			cmdStr.AppendFormat(criteria.ToString());
		}
		cmd.CommandText = cmdStr.ToString();
		return cmd;
	}

	protected IDbCommand CreateSelectCommand(SelectCriteria criteria, SelectFunc func)
	{
		IDbCommand cmd = _factory.CreateCommand();
		StringBuilder cmdStr = new StringBuilder("Select " + func.GetClause() + " from " + TableName);
		if (criteria != null && criteria.ToString().Length > 0)
		{
			cmdStr.AppendFormat(criteria.ToString());
		}
		cmd.CommandText = cmdStr.ToString();
		return cmd;
	}

	protected IDbCommand CreateDeleteCommand(BaseDataObject dataObject, ref List<string> refList)
	{
		Hashtable values = dataObject.GetValues();
		IEnumerator iter = _parameters.GetEnumerator();
		while (iter.MoveNext())
		{
			DBField field = (DBField)iter.Current;
			if (field.IsReference)
			{
				string reference = (string)values[field.FieldName + "_ref"];
				refList.Add(reference);
			}
		}
		IDbCommand dbCommand = _factory.CreateCommand();
		StringBuilder cmdStr = new StringBuilder("Delete from " + TableName + " where ");
		cmdStr.AppendFormat("UniqueId = '{0}'", dataObject.GetValues()["UniqueId"].ToString());
		dbCommand.CommandText = cmdStr.ToString();
		return dbCommand;
	}
}
