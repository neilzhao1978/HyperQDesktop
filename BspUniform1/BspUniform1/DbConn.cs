using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1
{
    class DbConn
    {
        //usingSystem.Data;
        //usingSystem.Data.SqlClient;
        private const int MaxPool = 10;//最大连接数
        private const int MinPool = 5;//最小连接数
        private const bool Asyn_Process = false;//设置异步访问数据库
                                               //在单个连接上得到和管理多个、仅向前引用和只读的结果集(ADO.NET2.0)
        private const bool Mars = true;
        private const int Conn_Timeout = 15;//设置连接等待时间
        private const int Conn_Lifetime = 15;//设置连接的生命周期
        private string ConnString = "";//连接字符串
        private SQLiteConnection sqlDrConn = null;//连接对象

        private static String PASS_WORD = "ZYSW@2021";

        private SQLiteConnectionStringBuilder connectionStringBuilder = null;

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        static public string DBFile
        {
            get
            {
                return System.Windows.Forms.Application.StartupPath + @".\user.db";
            }
        }

        private DbConn() {
            ConnString = GetConnString();
            connectionStringBuilder = new SQLiteConnectionStringBuilder();
            connectionStringBuilder.Password = PASS_WORD;
            connectionStringBuilder.DataSource = ConnString;
            sqlDrConn = new SQLiteConnection();
            sqlDrConn.ConnectionString = connectionStringBuilder.ToString();
        }
        private static DbConn instance = null;
        public static DbConn GetInstance()
        {
            if (instance == null)
            {
                instance = new DbConn();
            }
            return instance;
        }
        public SQLiteConnection getConnection()
        {
            if (sqlDrConn.State == ConnectionState.Open)
            {
                sqlDrConn.Close();
            }
    
            sqlDrConn.Open();
            return sqlDrConn;
        }

        private string GetConnString()
        {
            string dbPath = DbConn.DBFile;
            return "Data Source=" + dbPath + ";"
            + "Version = 3;" 
            + "MaxPoolSize=" + MaxPool + ";"
            + "MinPoolSize=" + MinPool + ";"
            + "ConnectTimeout=" + Conn_Timeout + ";"
            + "ConnectionLifetime=" + Conn_Lifetime + ";"
            + "AsynchronousProcessing=" + Asyn_Process + ";";
            //+"MultipleActiveResultSets="+Mars+";";
        }
    }
}
