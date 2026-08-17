using System.Data;
using System.Data.Common;

namespace Persistence
{
	internal class MySqlOleDbProvider : DatabaseProvider
	{
		private static readonly string _oleDbConnectionString = "Provider=MySQLProv;Data Source=hqstress;Location=127.0.0.1;User ID=root;Password=s1sma";

		private readonly DbProviderFactory _providerFactory;

		public MySqlOleDbProvider()
		{
			base.ConnectionString = _oleDbConnectionString;
			_providerFactory = DbProviderFactories.GetFactory("System.Data.OleDb");
		}

		public override IDbCommand CreateCommand()
		{
			return _providerFactory.CreateCommand();
		}

		public override IDbConnection CreateConnection()
		{
			return _providerFactory.CreateConnection();
		}
	}
}
