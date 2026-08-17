using System;
using System.Collections.Generic;
using System.Data;
using log4net;

namespace Persistence
{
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
			bool success = true;
			IDbConnection conn = PersistenceLayer.GetInstance().CreateConnection();
			try
			{
				conn.ConnectionString = PersistenceLayer.GetInstance().ConnectionString;
				conn.Open();
				IDbTransaction trans = conn.BeginTransaction();
				try
				{
					Action<IDbCommand> action = delegate(IDbCommand s)
					{
						s.Connection = conn;
						s.Transaction = trans;
						s.ExecuteNonQuery();
					};
					try
					{
						_cmds.ForEach(action);
						trans.Commit();
					}
					catch (Exception exception)
					{
						success = false;
						_log.Error("Error in transaction commit", exception);
						try
						{
							trans.Rollback();
						}
						catch (Exception exception2)
						{
							_log.Error("Error in transaction rollback", exception2);
						}
						throw new TransactionFailed();
					}
					finally
					{
						conn.Close();
					}
					try
					{
						Action<string> action2 = delegate(string s)
						{
							PersistenceLayer.GetInstance().RefAccess.RemoveReference(s);
						};
						if (success)
						{
							_references.ForEach(action2);
						}
					}
					catch (Exception exception3)
					{
						_log.Error("Error in transaction reference delete", exception3);
						success = false;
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
			catch (Exception exception4)
			{
				_log.Error("Connection open problem", exception4);
			}
			finally
			{
				if (conn != null)
				{
					conn.Dispose();
				}
			}
			_cmds.Clear();
			return success;
		}
	}
}
