using System.Data;
using MySql.Data.MySqlClient;

namespace Persistence
{
	internal class MySqlConnectionNetDbProvider : DatabaseProvider
	{
		public static string DEFUALT_DB_NAME = "hqstress";

		public static string DEFUALT_DB_HOST = "127.0.0.1";

		private static readonly string _mySqlConnectionString = "server=SERVER_IP;user id=root; password=s1sma; database=DB_NAME;Min Pool Size=3; charset=utf8";

		public MySqlConnectionNetDbProvider(string serverIP, string dbName)
		{
			base.ConnectionString = _mySqlConnectionString.Replace("SERVER_IP", serverIP);
			base.ConnectionString = base.ConnectionString.Replace("DB_NAME", dbName);
		}

		public override IDbCommand CreateCommand()
		{
			return new MySqlCommand();
		}

		public override IDbConnection CreateConnection()
		{
			return new MySqlConnection();
		}
	}
}
