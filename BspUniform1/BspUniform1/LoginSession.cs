using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Xml.Linq;

namespace BspUniform1
{
    /// <summary>
    /// Records who is logged in. A successful login adds a row to the login_log table of
    /// user.db and publishes the session for the analyzers, whose print plugins put the
    /// user's signature on the report; when the launcher exits, the row gets its logout time
    /// and the session is removed. The session lives where every analyzer folder can find it,
    /// elevated or not:
    ///   %ProgramData%\BSP\HyperQ\Login\session.xml
    ///       &lt;LoginSession version="1" user="…" role="…" loginTime="…" machine="…"
    ///                     processId="…" processStart="…" signature="signature.png" /&gt;
    ///   %ProgramData%\BSP\HyperQ\Login\signature.png - a copy of the user's 用户签名图片
    ///       (UserImages\, see UserImageStore); signature="" when the user has none.
    ///       A JPEG saved by an earlier version is published as signature.jpg.
    /// The reader is PrintPlugin's LoginSession (HyperQStress and Rest); it ignores a session
    /// whose launcher process is gone, so a crash leaves nothing that signs reports.
    /// </summary>
    internal static class LoginSession
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(LoginSession));

        private const string SESSION_FILE = "session.xml";
        private const string SIGNATURE_JPEG = "signature.jpg";
        private const string SIGNATURE_PNG = "signature.png";
        private const string TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";

        internal static string SessionDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BSP", "HyperQ", "Login");

        // The login_log row of this session; 0 when it could not be written.
        private static long _logId;

        /// <summary>After a successful login: log it and publish the session.</summary>
        internal static void Start(User user)
        {
            RecordLogin(user);
            Publish(user);
        }

        /// <summary>The logged-in user's signature changed (user editor): publish it again.</summary>
        internal static void Refresh(User user)
        {
            Publish(user);
        }

        /// <summary>When the launcher exits: the logout time, and the session is withdrawn.</summary>
        internal static void End()
        {
            RecordLogout();
            Withdraw();
        }

        // ---------------------------------------------------------- login_log in user.db ---

        private static void RecordLogin(User user)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=" + DbConn.DBFile))
                {
                    connection.Open();
                    EnsureLoginLogTable(connection);
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO login_log(用户名, 角色, 登录时间, 退出时间, 计算机) "
                            + "VALUES (@name, @role, @loginTime, '', @machine); SELECT last_insert_rowid();";
                        cmd.Parameters.AddWithValue("@name", user.TelNum ?? "");
                        cmd.Parameters.AddWithValue("@role", user.Role ?? "");
                        cmd.Parameters.AddWithValue("@loginTime", DateTime.Now.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@machine", Environment.MachineName);
                        _logId = Convert.ToInt64(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("Could not record the login of '" + user.TelNum + "' in " + DbConn.DBFile, ex);
            }
        }

        private static void RecordLogout()
        {
            if (_logId <= 0) return;
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=" + DbConn.DBFile))
                {
                    connection.Open();
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "UPDATE login_log SET 退出时间 = @logoutTime WHERE id = @id";
                        cmd.Parameters.AddWithValue("@logoutTime", DateTime.Now.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@id", _logId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("Could not record the logout in " + DbConn.DBFile, ex);
            }
        }

        // One row per login; 退出时间 stays empty for a session that ended in a crash.
        private static void EnsureLoginLogTable(SQLiteConnection connection)
        {
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS login_log("
                    + "id INTEGER PRIMARY KEY AUTOINCREMENT, 用户名 varchar(64), 角色 varchar(16), "
                    + "登录时间 TEXT, 退出时间 TEXT, 计算机 TEXT)";
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------- the session for the analyzers ---

        private static void Publish(User user)
        {
            string directory = SessionDirectory;
            try
            {
                Directory.CreateDirectory(directory);
                // Never leave the previous user's signature behind.
                File.Delete(Path.Combine(directory, SIGNATURE_JPEG));
                File.Delete(Path.Combine(directory, SIGNATURE_PNG));
                string signatureName = CopySignature(user, directory);
                bool hasSignature = signatureName.Length > 0;

                DateTime processStart;
                using (Process self = Process.GetCurrentProcess())
                {
                    processStart = self.StartTime.ToUniversalTime();
                }
                XElement session = new XElement("LoginSession",
                    new XAttribute("version", 1),
                    new XAttribute("user", user.TelNum ?? ""),
                    new XAttribute("role", user.Role ?? ""),
                    new XAttribute("loginTime", DateTime.Now.ToString("o", CultureInfo.InvariantCulture)),
                    new XAttribute("machine", Environment.MachineName),
                    new XAttribute("processId", Process.GetCurrentProcess().Id),
                    new XAttribute("processStart", processStart.ToString("o", CultureInfo.InvariantCulture)),
                    new XAttribute("signature", signatureName));

                // Written aside and moved in, so an analyzer never reads half a file.
                string sessionFile = Path.Combine(directory, SESSION_FILE);
                string temp = sessionFile + ".tmp";
                new XDocument(session).Save(temp);
                if (File.Exists(sessionFile))
                {
                    File.Replace(temp, sessionFile, null);
                }
                else
                {
                    File.Move(temp, sessionFile);
                }
                _log.Info("Login session published to " + sessionFile + (hasSignature ? " with the user's signature" : " without a signature"));
            }
            catch (Exception ex)
            {
                _log.Error("Could not publish the login session in " + directory + "; reports will not be signed", ex);
            }
        }

        // The user's 用户签名图片, checked as the user editor checks it, copied for the
        // analyzers; the copy's file name, empty when the user has none or it cannot be read.
        private static string CopySignature(User user, string directory)
        {
            if (string.IsNullOrWhiteSpace(user.ImagePath)) return "";
            string source = new UserImageStore(DbConn.DBFile).ResolvePath(user.ImagePath);
            try
            {
                byte[] image = UserImageStore.ReadStored(source);
                string name = UserImageStore.IsPng(image) ? SIGNATURE_PNG : SIGNATURE_JPEG;
                File.WriteAllBytes(Path.Combine(directory, name), image);
                return name;
            }
            catch (Exception ex)
            {
                _log.Warn("Signature image " + source + " of '" + user.TelNum + "' cannot be used", ex);
                return "";
            }
        }

        private static void Withdraw()
        {
            try
            {
                File.Delete(Path.Combine(SessionDirectory, SESSION_FILE));
                File.Delete(Path.Combine(SessionDirectory, SIGNATURE_JPEG));
                File.Delete(Path.Combine(SessionDirectory, SIGNATURE_PNG));
                _log.Info("Login session withdrawn");
            }
            catch (Exception ex)
            {
                _log.Warn("Could not remove the login session in " + SessionDirectory, ex);
            }
        }
    }
}
