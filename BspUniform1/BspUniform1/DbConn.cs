using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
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

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(DbConn));

        // Default account written into a new user database (matches the product's default admin).
        private const string DEFAULT_ADMIN_NAME = "admin";
        private const string DEFAULT_ADMIN_PASSWORD = "zysw";
        private const string DEFAULT_ADMIN_ROLE = "admin";

        /// <summary>
        /// Makes sure the local user database the login reads exists: an unencrypted SQLite
        /// file next to the exe with the table user(用户名, 密码, 角色). A missing or empty
        /// file (a new installation - the package ships none) gets the table and the default
        /// admin account. A file that is not plain SQLite - the old SQLCipher-encrypted
        /// user.db, which this launcher cannot read - is left untouched and reported, so no
        /// existing accounts are overwritten. Returns false only in that last case.
        /// </summary>
        public static bool EnsureUserTable()
        {
            string file = DBFile;
            try
            {
                if (File.Exists(file) && new FileInfo(file).Length > 0 && !IsPlainSqlite(file))
                {
                    _log.Error("User database " + file + " is not a plain SQLite file (encrypted or damaged); login cannot read it");
                    System.Windows.Forms.MessageBox.Show(
                        "本地用户数据库无法读取（文件已加密或已损坏）：\n" + file +
                        "\n\n请备份并删除该文件后重新启动程序，系统将自动创建默认管理员账号。",
                        "用户数据库错误");
                    return false;
                }

                using (SQLiteConnection connection = new SQLiteConnection("Data Source=" + file))
                {
                    connection.Open();
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'user'";
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            // An older table: users log in with 登录名 now, which starts as their 用户名.
                            UserManagementData.EnsureImagePathColumn(connection);
                            UserManagementData.EnsureLoginNameColumn(connection);
                            return true;
                        }
                        cmd.CommandText = "CREATE TABLE user(用户名 varchar(64) primary key,密码 varchar(16), 角色 varchar(16), "
                            + "ImagePath TEXT NOT NULL DEFAULT '', 登录名 TEXT NOT NULL DEFAULT '' )";
                        cmd.ExecuteNonQuery();
                        cmd.CommandText = "INSERT INTO user(用户名, 登录名, 密码, 角色) VALUES (@name, @name, @password, @role)";
                        cmd.Parameters.AddWithValue("@name", DEFAULT_ADMIN_NAME);
                        cmd.Parameters.AddWithValue("@password", DEFAULT_ADMIN_PASSWORD);
                        cmd.Parameters.AddWithValue("@role", DEFAULT_ADMIN_ROLE);
                        cmd.ExecuteNonQuery();
                    }
                    UserManagementData.EnsureLoginNameColumn(connection);   // the unique index
                }
                _log.Warn("Created the user database " + file + " with the default account '" + DEFAULT_ADMIN_NAME + "'");
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("Could not prepare the user database " + file, ex);
                return false;
            }
        }

        // A plain SQLite 3 file starts with "SQLite format 3\0"; an encrypted one does not.
        private static bool IsPlainSqlite(string file)
        {
            byte[] header = new byte[16];
            using (FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                if (stream.Read(header, 0, header.Length) < header.Length)
                {
                    return false;
                }
            }
            return Encoding.ASCII.GetString(header) == "SQLite format 3\0";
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
