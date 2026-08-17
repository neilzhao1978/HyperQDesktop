using System.Data;

namespace Persistence
{
	internal abstract class DatabaseProvider
	{
		public enum Access
		{
			local,
			remote
		}

		private string _connectionString;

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

		public Access ServerAccess
		{
			get
			{
				if (_connectionString.Contains("127.0.0.1") || _connectionString.Contains("localhost"))
				{
					return Access.local;
				}
				return Access.remote;
			}
		}

		public abstract IDbConnection CreateConnection();

		public abstract IDbCommand CreateCommand();
	}
}
