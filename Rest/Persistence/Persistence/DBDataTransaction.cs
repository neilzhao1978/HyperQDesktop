using System;
using System.Collections.Generic;
using System.Data;
using log4net;

namespace Persistence;

public class DBDataTransaction
{
	public class TransactionFailed : Exception
	{
		public override string ToString()
		{
			return "Fail in transaction." + base.ToString();
		}
	}

	private static readonly ILog _log = LogManager.GetLogger(typeof(DBDataTransaction));

	private List<IDbCommand> _cmds;

	private List<string> _references;

	public DBDataTransaction()
	{
		_cmds = new List<IDbCommand>();
		_references = new List<string>();
	}

	public void AddCommand(IDbCommand cmd, List<string> objRef)
	{
		_cmds.Add(cmd);
		if (objRef != null)
		{
			_references.AddRange(objRef);
		}
	}

	public bool Commit()
	{
		bool status = true;
		IDbConnection conn = PersistenceLayer.GetInstance().CreateConnection();
		try
		{
			conn.ConnectionString = PersistenceLayer.GetInstance().ConnectionString;
			conn.Open();
			IDbTransaction trans = conn.BeginTransaction();
			try
			{
				Action<IDbCommand> actionCommit = delegate(IDbCommand s)
				{
					s.Connection = conn;
					s.Transaction = trans;
					s.ExecuteNonQuery();
				};
				try
				{
					_cmds.ForEach(actionCommit);
					trans.Commit();
				}
				catch (Exception ex2)
				{
					status = false;
					_log.Error("Error in transaction commit", ex2);
					try
					{
						trans.Rollback();
					}
					catch (Exception ex3)
					{
						_log.Error("Error in transaction rollback", ex3);
					}
					throw new TransactionFailed();
				}
				finally
				{
					conn.Close();
				}
				try
				{
					Action<string> actionRemoveRef = delegate(string s)
					{
						PersistenceLayer.GetInstance().RefAccess.RemoveReference(s);
					};
					if (status)
					{
						_references.ForEach(actionRemoveRef);
					}
				}
				catch (Exception ex)
				{
					_log.Error("Error in transaction reference delete", ex);
					status = false;
				}
			}
			finally
			{
				if (trans != null)
				{
					trans.Dispose();
				}
			}
		}
		catch (Exception ex4)
		{
			_log.Error("Connection open problem", ex4);
		}
		finally
		{
			if (conn != null)
			{
				conn.Dispose();
			}
		}
		_cmds.Clear();
		return status;
	}
}
