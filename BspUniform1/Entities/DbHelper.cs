using Dapper;
using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Diagnostics;
using System.Configuration;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BspUniform1
{
    public class DbHelper
    {
        // 定义一个静态变量来保存类的实例
        private static DbHelper helper;
        public SqliteConnection Connection { get; set; }

        private const int MaxPool = 10;//最大连接数
        private const int MinPool = 5;//最小连接数
        private const bool Asyn_Process = false;//设置异步访问数据库
                                                //在单个连接上得到和管理多个、仅向前引用和只读的结果集(ADO.NET2.0)
        private const bool Mars = true;
        private const int Conn_Timeout = 15;//设置连接等待时间
        private const int Conn_Lifetime = 15;//设置连接的生命周期

        public string DbFilePath { get; set; }
        private static String PASS_WORD = "ZYSW@2021";
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        // 定义私有构造函数，使外界不能创建该类实例
        private DbHelper()
        {
            DbFilePath = System.Environment.CurrentDirectory + "\\" + Setting.DB_FILE_NAME;
        }



        /// <summary>
        /// 定义公有方法提供一个全局访问点,同时你也可以定义公有属性来提供全局访问点
        /// </summary>
        /// <returns></returns>
        public static DbHelper GetInstance()
        {
            // 如果类的实例不存在则创建，否则直接返回
            if (helper == null)
            {
                helper = new DbHelper();
            }
            return helper;
        }

        public void init(string dbFile)
        {
            if(Connection!=null && Connection.State == ConnectionState.Open)
            {
                return;
            }
            string baseConnectionString = GetConnString();
            var connectionString = new SqliteConnectionStringBuilder(baseConnectionString)
            {
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = PASS_WORD
            }.ToString();
            SQLitePCL.Batteries.Init();
            Connection = new SqliteConnection(connectionString);
            Connection.Open();
        }

        public LicenseInfo GetLicenseInfo()
        {
            bool connectionClosed = Connection.State == System.Data.ConnectionState.Closed;
            if (connectionClosed)
            {
                Connection.Open();
            }
            LicenseInfo LicenseInfo = Connection.Query<LicenseInfo>("select * from LicenseInfo").AsList()[0];
            Connection.Close();
            return LicenseInfo;
        }
        
        public long UpdateLicenseInfo(int addTotalLicenseCount,string verCode="")
        {
            bool connectionClosed = Connection.State == System.Data.ConnectionState.Closed;
            if (connectionClosed)
            {
                Connection.Open();
            }
            SqliteTransaction sqliteTransaction = Connection.BeginTransaction();
            string sql = @"SELECT * FROM LicenseInfo";
            List<LicenseInfo> LicenseInfoList = Connection.Query<LicenseInfo>(sql).AsList();
            LicenseInfo licenseInfoTemp = new LicenseInfo{ Id="1",Total=0,Left=0, UpdateTime=DateTime.Now, VerCode="" };
            if (LicenseInfoList.Count > 0)
            {
                licenseInfoTemp = Connection.Query<LicenseInfo>(sql).AsList()[0];
            }
            licenseInfoTemp.Id = "1";
            licenseInfoTemp.Total += addTotalLicenseCount;
            licenseInfoTemp.UpdateTime = DateTime.Now;
            licenseInfoTemp.VerCode = verCode;
            int rtn = 0;
            if (string.IsNullOrEmpty(verCode))
            {
                rtn = Connection.Execute("update LicenseInfo set Total=@Total, UpdateTime=@UpdateTime where Id=@Id", licenseInfoTemp);
            }
            else
            {
                rtn = Connection.Execute("update LicenseInfo set Total=@Total, UpdateTime=@UpdateTime,VerCode=@VerCode  where Id=@Id", licenseInfoTemp);
            }
            sqliteTransaction.Commit();
            Connection.Close();

            return rtn;
        }

        private string calcVerCode(LicenseInfo oldLicenseInfo)
        {
            throw new NotImplementedException();
        }

        /*
        public long UpdateUsageInfo(UsageInfo usageInfo)
        {
            if (fsql == null)
            {
                return -1;
            }
            return fsql.Insert<UsageInfo>().AppendData(usageInfo).ExecuteIdentity();
        }
        */
        public UserInfo getUserInfo(string name, string password)
        {
            bool connectionClosed = Connection.State == System.Data.ConnectionState.Closed;
            if (connectionClosed)
            {
                Connection.Open();
            }

            string sql = @"SELECT * FROM UserInfo where Name=@Name and Password=@Password";
            List<UserInfo> userinfos = Connection.Query<UserInfo>(sql, new UserInfo { Name = name, Password = password }).AsList();
            if(userinfos==null|| userinfos.Count ==0)
            {
                return null;
            }
            UserInfo userInfo = userinfos[0];
            Connection.Close();

            return userInfo;

            //return connection.Select<UserInfo>(1).Where(b => b.Name == name && b.Password == password).First();
        }

        private string GetConnString()
        {
           // DbFilePath = System.Environment.CurrentDirectory + "\\" + Setting.DB_FILE_NAME;
            return "Data Source=" + DbFilePath + ";";
            //+ "Version = 3;"
            //+ "MaxPoolSize=" + MaxPool + ";"
            //+ "MinPoolSize=" + MinPool + ";"
            //+ "ConnectTimeout=" + Conn_Timeout + ";"
            //+ "ConnectionLifetime=" + Conn_Lifetime + ";"
            //+ "AsynchronousProcessing=" + Asyn_Process + ";";
            //+"MultipleActiveResultSets="+Mars+";";
        }

    }
}
