using GemBox.Spreadsheet;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Xml.Linq;

namespace PrintPlugin
{
    // Who is logged in to the launcher (BspUniform1), and that user's signature. The launcher
    // writes the session when a user logs in and removes it when it exits (BspUniform1's
    // LoginSession):
    //   %ProgramData%\BSP\HyperQ\Login\session.xml
    //       <LoginSession version="1" user="…" role="…" loginTime="…" machine="…"
    //                     processId="…" processStart="…" signature="signature.png" />
    //   %ProgramData%\BSP\HyperQ\Login\signature.png - a copy of the user's 用户签名图片, with a
    //       transparent background (a JPEG saved by an earlier version is signature.jpg);
    //       the signature attribute is empty when the user has none.
    // A session whose launcher is no longer running (crashed, killed) is ignored, so a stale
    // file never signs a report. The Stress and Rest plugins carry the same file.
    internal sealed class LoginSession
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(LoginSession));

        internal const string LauncherProcessName = "BspUniform1";
        internal const string SessionFileName = "session.xml";

        internal static string SessionDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BSP", "HyperQ", "Login");

        internal string UserName { get; private set; }
        internal string Role { get; private set; }
        internal DateTime LoginTime { get; private set; }

        /// <summary>The user's signature (the bytes of a PNG or a JPEG); null when the user has none.</summary>
        internal byte[] SignatureImage { get; private set; }

        /// <summary>
        /// The launcher's current login; null when nobody is logged in, the launcher is not
        /// running or the session cannot be read.
        /// </summary>
        internal static LoginSession ReadCurrent()
        {
            string file = Path.Combine(SessionDirectory, SessionFileName);
            try
            {
                if (!File.Exists(file))
                {
                    _log.Info("No launcher login session (" + file + "); reports are printed without a signature");
                    return null;
                }
                XElement root = XDocument.Load(file).Root;
                int processId;
                int.TryParse((string)root.Attribute("processId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out processId);
                DateTime processStart;
                bool hasStart = DateTime.TryParse((string)root.Attribute("processStart"), CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out processStart);
                if (!IsLauncherRunning(processId, hasStart ? processStart.ToUniversalTime() : (DateTime?)null))
                {
                    _log.Warn("Launcher login session " + file + " is stale (launcher process " + processId + " is gone); ignored");
                    return null;
                }

                DateTime loginTime;
                DateTime.TryParse((string)root.Attribute("loginTime"), CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out loginTime);
                LoginSession session = new LoginSession
                {
                    UserName = (string)root.Attribute("user") ?? string.Empty,
                    Role = (string)root.Attribute("role") ?? string.Empty,
                    LoginTime = loginTime
                };
                string signature = (string)root.Attribute("signature");
                if (!string.IsNullOrEmpty(signature))
                {
                    // Only a file inside the session folder, whatever the attribute says.
                    string signatureFile = Path.Combine(SessionDirectory, Path.GetFileName(signature));
                    if (File.Exists(signatureFile))
                    {
                        session.SignatureImage = File.ReadAllBytes(signatureFile);
                    }
                    else
                    {
                        _log.Warn("Signature " + signatureFile + " of the login session is missing");
                    }
                }
                _log.Info("Launcher login: user '" + session.UserName + "', role " + session.Role
                    + (session.SignatureImage != null ? ", with signature" : ", no signature"));
                return session;
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the launcher login session " + file, ex);
                return null;
            }
        }

        // The launcher that wrote the session is still running: same process id, the
        // launcher's name, and - where Windows lets us read it - the same start time, so a
        // reused process id does not count.
        private static bool IsLauncherRunning(int processId, DateTime? processStartUtc)
        {
            if (processId <= 0) return false;
            try
            {
                using (Process process = Process.GetProcessById(processId))
                {
                    if (!string.Equals(process.ProcessName, LauncherProcessName, StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                    if (processStartUtc.HasValue)
                    {
                        try
                        {
                            return Math.Abs((process.StartTime.ToUniversalTime() - processStartUtc.Value).TotalSeconds) < 2;
                        }
                        catch (Win32Exception) { }             // an elevated launcher, read by a normal process
                        catch (InvalidOperationException) { }
                    }
                    return true;
                }
            }
            catch (ArgumentException)
            {
                return false;   // no such process
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        /// <summary>The signature as an image for the form; null when there is none or it is unreadable.</summary>
        internal Image CreateSignatureImage()
        {
            if (SignatureImage == null) return null;
            try
            {
                using (MemoryStream stream = new MemoryStream(SignatureImage, false))
                using (Image picture = Image.FromStream(stream))
                {
                    return new Bitmap(picture);
                }
            }
            catch (Exception ex)
            {
                _log.Warn("The login session's signature is not a readable image", ex);
                return null;
            }
        }
    }

    // The signature on the printed report: in the value cell of 检查医生 (merged N:O in the
    // current templates), scaled to fit and centred vertically.
    internal static class ReportSignature
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ReportSignature));

        // A row lower than this is raised to it, or the signature would be unreadably small.
        // Both report templates fit the sheet to one page, so the page scales a little
        // instead of breaking.
        private const double MINIMUM_ROW_HEIGHT = 36;   // points
        private const double INSET = 2;                 // points, inside the cell's borders

        /// <summary>
        /// Places the signature in the cell (or the merged range it starts); false when there
        /// is no cell, no signature, or it could not be placed - the caller then writes the
        /// doctor's name as text.
        /// </summary>
        internal static bool Place(ExcelWorksheet ws, string cell, byte[] image)
        {
            if (string.IsNullOrEmpty(cell) || image == null || image.Length == 0) return false;
            try
            {
                double aspect;
                using (MemoryStream stream = new MemoryStream(image, false))
                using (Image picture = Image.FromStream(stream))
                {
                    aspect = picture.Width / (double)picture.Height;
                }

                CellRange range = ws.Cells[cell].MergedRange ?? ws.Cells.GetSubrange(cell, cell);
                double boxWidth = 0;
                for (int column = range.FirstColumnIndex; column <= range.LastColumnIndex; column++)
                {
                    boxWidth += ws.Columns[column].GetWidth(LengthUnit.Point);
                }
                ExcelRow row = ws.Rows[range.FirstRowIndex];
                if (row.GetHeight(LengthUnit.Point) < MINIMUM_ROW_HEIGHT)
                {
                    row.SetHeight(MINIMUM_ROW_HEIGHT, LengthUnit.Point);
                }
                double rowHeight = row.GetHeight(LengthUnit.Point);
                boxWidth -= 2 * INSET;
                double boxHeight = rowHeight - 2 * INSET;

                double width = boxWidth;
                double height = width / aspect;
                if (height > boxHeight)
                {
                    height = boxHeight;
                    width = height * aspect;
                }
                AnchorCell anchor = new AnchorCell(ws.Columns[range.FirstColumnIndex], row,
                    INSET, (rowHeight - height) / 2, LengthUnit.Point);
                ExcelPictureFormat format = IsPng(image) ? ExcelPictureFormat.Png : ExcelPictureFormat.Jpeg;
                ws.Pictures.Add(new MemoryStream(image, false), format, anchor, width, height, LengthUnit.Point);
                return true;
            }
            catch (Exception ex)
            {
                _log.Warn("Could not place the signature at " + cell + "; the doctor's name is printed instead", ex);
                return false;
            }
        }

        private static bool IsPng(byte[] image)
        {
            return image.Length > 4 && image[0] == 0x89 && image[1] == 0x50 && image[2] == 0x4E && image[3] == 0x47;
        }
    }
}
