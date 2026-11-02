
namespace LicenseServer
{
    using Microsoft.Extensions.Logging;
    using Npgsql;
    using NPOI.OpenXmlFormats.Dml;
    using System;
    using System.Configuration;
    using System.Diagnostics;
    using System.Text;
    using System.Windows.Forms;
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.Run(new LicenseToolWindow());
        }
    }
}